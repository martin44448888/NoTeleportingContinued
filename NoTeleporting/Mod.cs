using Colossal.IO.AssetDatabase;
using Colossal.Logging;
using Game;
using Game.Buildings;
using Game.Modding;
using Game.SceneFlow;
using Game.Simulation;
using LeanBusinesses.Systems;
using NoTeleporting.Systems;

namespace NoTeleporting
{
    public class Mod : IMod
    {
        public static ILog log = LogManager.GetLogger($"{nameof(NoTeleporting)}.{nameof(Mod)}").SetShowsErrorsInUI(false);
        private NoTeleportingSettings m_Setting;

        // The patched systems are copies of the vanilla game systems from one exact game version,
        // with Burst code built against that version's data layouts. Running them on any other
        // version can crash the game (1.7.0f1 grew PathfindParameters and PathInformation, and the
        // 1.6.2f1 copies crashed it). So they only replace the vanilla systems on the versions listed
        // here. On any other version the mod leaves the game's own systems running and does nothing.
        // After a game patch: re-port the three Patched*System files from the new decompile,
        // rebuild, test, then add the new version here. Never add a version without re-porting.
        public static readonly string[] kSupportedGameVersions = { "1.7.0f1" };
        public static string RunningGameVersion { get; private set; } = "?";
        public static bool VersionSupported { get; private set; }

        // The patched systems and the vanilla systems they replace. The "No Teleporting enabled" option
        // switches between them while the game runs: on = patched systems run, vanilla ones are off;
        // off = vanilla systems run, patched ones are off. Nothing else depends on these systems, so
        // they can be swapped between frames.
        // "Block online shopping" switches only the buyer system (its one change from vanilla is the
        // online-shopping roll): off = the game's own ResourceBuyerSystem runs (cims may shop online again)
        // while the patched starting-amount systems keep running, so new companies still start empty and
        // send their trucks out right away.
        private static PatchedResourceBuyerSystem s_PatchedBuyer;
        private static PatchedCompanyInitializeSystem s_PatchedCompanyInit;
        private static PatchedResourcesInitializeSystem s_PatchedResourcesInit;
        private static ResourceBuyerSystem s_VanillaBuyer;
        private static Game.Citizens.CompanyInitializeSystem s_VanillaCompanyInit;
        private static ResourcesInitializeSystem s_VanillaResourcesInit;
        private static bool? s_AppliedEnabled;

        private static bool? s_AppliedBlockOnline;

        public static void ApplyEnabled(bool enabled, bool blockOnlineShopping)
        {
            if (s_PatchedBuyer == null || s_VanillaBuyer == null)
                return;
            bool patchedBuyer = enabled && blockOnlineShopping;
            s_PatchedBuyer.Enabled = patchedBuyer;
            s_VanillaBuyer.Enabled = !patchedBuyer;
            s_PatchedCompanyInit.Enabled = enabled;
            s_PatchedResourcesInit.Enabled = enabled;
            s_VanillaCompanyInit.Enabled = !enabled;
            s_VanillaResourcesInit.Enabled = !enabled;
            if (s_AppliedEnabled != enabled || s_AppliedBlockOnline != blockOnlineShopping)
            {
                log.Info(!enabled
                    ? "No Teleporting OFF: vanilla systems running, patched systems off."
                    : patchedBuyer
                        ? "No Teleporting ON: patched systems running, vanilla ResourceBuyer/CompanyInitialize/ResourcesInitialize off (online shopping blocked)."
                        : "No Teleporting ON, online shopping allowed: patched CompanyInitialize/ResourcesInitialize running, vanilla ResourceBuyer running.");
                s_AppliedEnabled = enabled;
                s_AppliedBlockOnline = blockOnlineShopping;
            }
        }

        public void OnLoad(UpdateSystem updateSystem)
        {
            log.Info(nameof(OnLoad));

            if (GameManager.instance.modManager.TryGetExecutableAsset(this, out var asset))
                log.Info($"Current mod asset at {asset.path}");

            m_Setting = new NoTeleportingSettings(this);
            m_Setting.RegisterInOptionsUI();
            GameManager.instance.localizationManager.AddSource("en-US", new LocaleEN(m_Setting));

            RunningGameVersion = Game.Version.current.shortVersion;
            VersionSupported = System.Array.IndexOf(kSupportedGameVersions, RunningGameVersion) >= 0;
            if (!VersionSupported)
            {
                log.Warn($"Built for game version {string.Join(" / ", kSupportedGameVersions)}, running on {RunningGameVersion}. " +
                         "The patched systems are NOT loaded; the game's own systems run unchanged (vanilla behavior, no crash risk).");
                AssetDatabase.global.LoadSettings(nameof(NoTeleporting), m_Setting, new NoTeleportingSettings(this));
                return;
            }
            log.Info($"Game version {RunningGameVersion} supported; patched systems enabled.");

            try
            {
                log.Debug($"Injecting patched systems into updateSystem...");
                updateSystem.UpdateAt<PatchedResourceBuyerSystem>(SystemUpdatePhase.GameSimulation);
                updateSystem.UpdateAt<PatchedCompanyInitializeSystem>(SystemUpdatePhase.Modification5);
                updateSystem.UpdateAt<PatchedResourcesInitializeSystem>(SystemUpdatePhase.Modification5);
            }
            catch (System.Exception e)
            {
                log.Error($"Failed to inject patched systems into updateSystem");
                log.Error(e.Message);
                return;
            }

            try
            {
                var world = updateSystem.World;
                s_PatchedBuyer = world.GetOrCreateSystemManaged<PatchedResourceBuyerSystem>();
                s_PatchedCompanyInit = world.GetOrCreateSystemManaged<PatchedCompanyInitializeSystem>();
                s_PatchedResourcesInit = world.GetOrCreateSystemManaged<PatchedResourcesInitializeSystem>();
                s_VanillaBuyer = world.GetOrCreateSystemManaged<ResourceBuyerSystem>();
                s_VanillaCompanyInit = world.GetOrCreateSystemManaged<Game.Citizens.CompanyInitializeSystem>();
                s_VanillaResourcesInit = world.GetOrCreateSystemManaged<ResourcesInitializeSystem>();
                // Start with the patched systems on (the default); the saved option is applied below.
                ApplyEnabled(true, true);
                // DEBUG - Not needed if everything works as it should
                // log.Info($"Vanilla CompanyInitializeSystem enabled = {updateSystem.World.GetOrCreateSystemManaged<Game.Citizens.CompanyInitializeSystem>().Enabled}");
            }
            catch (System.Exception e)
            {
                log.Error($"Failed to disable default systems");
                log.Error(e.Message);
                throw e;
            }
            

            void updateSettings(Game.Settings.Setting _setting)
            {
                // DEBUG - Not needed if everything works as it should
                // log.Debug($"Attempting to apply settings values to patched systems...");
                PatchedCompanyInitializeSystem.StartingInputResourceAmount = m_Setting.ProcessorStartingResourceAmount;
                PatchedCompanyInitializeSystem.StartingOutputResourceAmount = m_Setting.ProcessorStartingOutputResourceAmount;
                PatchedCompanyInitializeSystem.StartingServiceResourceAmount = m_Setting.ServiceStartingResourceAmount;
                PatchedResourcesInitializeSystem.ServiceBuildingStartingResourcePercentage = 0.01f * m_Setting.ServiceBuildingStartingResourcePercentage;
                ApplyEnabled(m_Setting.ModEnabled, m_Setting.BlockOnlineShopping);
                // DEBUG - Not needed if everything works as it should
                // log.Debug($"Finished applying settings");
            }

            m_Setting.onSettingsApplied += updateSettings;

            AssetDatabase.global.LoadSettings(nameof(NoTeleporting), m_Setting, new NoTeleportingSettings(this));

            updateSettings(null);
        }

        public void OnDispose()
        {
            log.Info(nameof(OnDispose));
            if (m_Setting != null)
            {
                m_Setting.UnregisterInOptionsUI();
                m_Setting = null;
            }
            s_PatchedBuyer = null; s_PatchedCompanyInit = null; s_PatchedResourcesInit = null;
            s_VanillaBuyer = null; s_VanillaCompanyInit = null; s_VanillaResourcesInit = null;
            s_AppliedEnabled = null;
            s_AppliedBlockOnline = null;
        }
    }
}
