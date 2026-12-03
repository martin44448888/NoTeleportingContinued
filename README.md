# No Teleporting Continued

A Cities: Skylines II code mod: new companies start with no goods and have to buy them, and cims shop in person instead of having goods teleported home.

This is a continuation of [No Teleporting](https://github.com/fergusq/NoTeleporting) by Fergusq, updated to work on the current game version. All credit for the original idea and code goes to Fergusq.

- **Paradox Mods:** https://mods.paradoxplaza.com/mods/164096/Windows
- **Original mod:** https://mods.paradoxplaza.com/mods/86510/Windows

To play with it, subscribe on Paradox Mods. This repository is the source code.

## What it does

- Industrial companies, commercial companies and city service buildings start with no resources (amounts adjustable in the options), so their trucks head out to buy right away.
- **Block online shopping** (on by default): cims always go to a store in person instead of goods appearing at home.
- **No Teleporting enabled**: switches the whole mod on or off while the game runs, no reload needed.
- **Game version lock**: the patched systems only load on game versions they were ported to. On any other version the mod stays inactive and the game runs as vanilla.
- Nothing is stored in the save; safe to add or remove at any time.

## Under the hood

The mod replaces three game systems with patched copies: `ResourceBuyerSystem`, `Game.Citizens.CompanyInitializeSystem` and `ResourcesInitializeSystem` (see `NoTeleporting/Systems`). The options switch between the patched and vanilla systems between frames (`Mod.ApplyEnabled`).

The patched copies are built against one exact game version's data layouts, so after every game patch they have to be re-ported from the new game code, rebuilt and tested, and the new version added to `Mod.kSupportedGameVersions`. Never add a version without re-porting.

## Changes from the original

- Re-ported the patched systems to game version 1.6.2f1, then 1.7.0f1.
- Added the game version lock.
- Added the live "No Teleporting enabled" and "Block online shopping" options.
- Starting amounts default to 0.

## Building

1. Install the Cities: Skylines II modding toolchain from the game (Options › Modding).
2. Open `NoTeleporting.slnx` in Visual Studio 2022 (17.13 or newer) or later.
3. If the game is not installed in the default location, set `CustomManagedPath` in `NoTeleporting/NoTeleporting.csproj` to your game's `Cities2_Data\Managed` folder.
4. Build. The toolchain copies the build into the game's local `Mods` folder.

## License

GPL-3.0, the same as the original mod. See [LICENSE.txt](LICENSE.txt).

This mod was updated with the assistance of AI.
