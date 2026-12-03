using System.Collections.Generic;
using Colossal;
using Colossal.IO.AssetDatabase;
using Game.Modding;
using Game.Settings;
using Game.UI;
using Game.UI.Widgets;

namespace NoTeleporting
{
    [FileLocation(nameof(NoTeleporting))]
    [SettingsUIGroupOrder(kGeneral, kProcessorSettings, kServiceCompanies, kServiceBuildings)]
    [SettingsUIShowGroupName(kGeneral, kProcessorSettings, kServiceCompanies, kServiceBuildings)]
    public class NoTeleportingSettings : ModSetting
    {
        public const string kSection = "Main";

        public const string kGeneral = "General";
        public const string kProcessorSettings = "Processing companies";
        public const string kServiceCompanies = "Service companies";
        public const string kServiceBuildings = "City services";

        public NoTeleportingSettings(IMod mod) : base(mod)
        {
            SetDefaults();
        }

        // Switches between the patched systems and the game's own ones while the game runs (see Mod.ApplyEnabled).
        // Greyed out on game versions the mod wasn't ported to (the patched systems aren't loaded there).
        [SettingsUISection(kSection, kGeneral)]
        [SettingsUIDisableByCondition(typeof(NoTeleportingSettings), nameof(NotSupported))]
        public bool ModEnabled { get; set; }

        public bool NotSupported() => !Mod.VersionSupported;

        // Only the shopping part: on = cims always shop in person (the patched buyer system); off = the game's own
        // online shopping, while new companies keep starting with the amounts below. Greyed out while the mod is off.
        [SettingsUISection(kSection, kGeneral)]
        [SettingsUIDisableByCondition(typeof(NoTeleportingSettings), nameof(NotSupportedOrOff))]
        public bool BlockOnlineShopping { get; set; }

        public bool NotSupportedOrOff() => !Mod.VersionSupported || !ModEnabled;

        [SettingsUISlider(min = 0, max = 50000, step = 500, scalarMultiplier = 1, unit = Unit.kWeight)]
        [SettingsUISection(kSection, kProcessorSettings)]
        public int ProcessorStartingResourceAmount { get; set; }

        [SettingsUISlider(min = 0, max = 10000, step = 100, scalarMultiplier = 1, unit = Unit.kWeight)]
        [SettingsUISection(kSection, kProcessorSettings)]
        public int ProcessorStartingOutputResourceAmount { get; set; }

        [SettingsUISlider(min = 0, max = 10000, step = 100, scalarMultiplier = 1, unit = Unit.kWeight)]
        [SettingsUISection(kSection, kServiceCompanies)]
        public int ServiceStartingResourceAmount { get; set; }

        [SettingsUISlider(min = 0, max = 200, step = 1, scalarMultiplier = 1, unit = Unit.kPercentage)]
        [SettingsUISection(kSection, kServiceBuildings)]
        public int ServiceBuildingStartingResourcePercentage { get; set; }

        public override void SetDefaults()
        {
            ModEnabled = true;
            BlockOnlineShopping = true;
            ProcessorStartingResourceAmount = 0;
            // ProcessorStartingOutputResourceAmount = 1000;
            ProcessorStartingOutputResourceAmount = 0;
            ServiceStartingResourceAmount = 0;
            // ServiceBuildingStartingResourcePercentage = 100;
            ServiceBuildingStartingResourcePercentage = 0;
        }
    }

    public class LocaleEN : IDictionarySource
    {
        private readonly NoTeleportingSettings m_Setting;
        public LocaleEN(NoTeleportingSettings setting)
        {
            m_Setting = setting;
        }
        public IEnumerable<KeyValuePair<string, string>> ReadEntries(IList<IDictionaryEntryError> errors, Dictionary<string, int> indexCounts)
        {
            return new Dictionary<string, string>
            {
                { m_Setting.GetSettingsLocaleID(), "No Teleporting" },
                { m_Setting.GetOptionTabLocaleID(NoTeleportingSettings.kSection), "Main" },

                { m_Setting.GetOptionGroupLocaleID(NoTeleportingSettings.kGeneral), "General" },

                { m_Setting.GetOptionLabelLocaleID(nameof(NoTeleportingSettings.ModEnabled)), "No Teleporting enabled" },
                { m_Setting.GetOptionDescLocaleID(nameof(NoTeleportingSettings.ModEnabled)), "On: new companies and city services start with the amounts below, and cims always go to a store in person (no goods teleported home) unless Block online shopping below is off. Off: the game's own behavior, as if the mod weren't installed. Takes effect right away, no reload needed. Companies that already started keep what they have." },

                { m_Setting.GetOptionLabelLocaleID(nameof(NoTeleportingSettings.BlockOnlineShopping)), "Block online shopping" },
                { m_Setting.GetOptionDescLocaleID(nameof(NoTeleportingSettings.BlockOnlineShopping)), "On: cims always go to a store in person; no goods appear at home without a trip (more shopping traffic). Off: cims shop online as in the base game, while new companies still start with the amounts below and send their trucks out right away. Takes effect right away, no reload needed." },

                { m_Setting.GetOptionGroupLocaleID(NoTeleportingSettings.kProcessorSettings), "Industrial companies" },

                { m_Setting.GetOptionLabelLocaleID(nameof(NoTeleportingSettings.ProcessorStartingResourceAmount)), "Starting input resource amount" },
                { m_Setting.GetOptionDescLocaleID(nameof(NoTeleportingSettings.ProcessorStartingResourceAmount)), "The vanilla value is 15 t. Set to 0 to require companies to import resources immediately after spawning." },

                { m_Setting.GetOptionLabelLocaleID(nameof(NoTeleportingSettings.ProcessorStartingOutputResourceAmount)), "Starting output resource amount" },
                { m_Setting.GetOptionDescLocaleID(nameof(NoTeleportingSettings.ProcessorStartingOutputResourceAmount)), "The vanilla value is 1 t." },

                { m_Setting.GetOptionGroupLocaleID(NoTeleportingSettings.kServiceCompanies), "Commercial companies" },

                { m_Setting.GetOptionLabelLocaleID(nameof(NoTeleportingSettings.ServiceStartingResourceAmount)), "Starting resource amount" },
                { m_Setting.GetOptionDescLocaleID(nameof(NoTeleportingSettings.ServiceStartingResourceAmount)), "The vanilla value is 3 t. Set to 0 to require companies to import resources immediately after spawning." },

                { m_Setting.GetOptionGroupLocaleID(NoTeleportingSettings.kServiceBuildings), "City services" },

                { m_Setting.GetOptionLabelLocaleID(nameof(NoTeleportingSettings.ServiceBuildingStartingResourcePercentage)), "Starting resource amount" },
                { m_Setting.GetOptionDescLocaleID(nameof(NoTeleportingSettings.ServiceBuildingStartingResourcePercentage)), "How many percents of the default initial resource amount is given to each city service building." },
            };
        }

        public void Unload()
        {

        }
    }
}
