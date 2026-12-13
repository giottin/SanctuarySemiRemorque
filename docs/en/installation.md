# Installation and lifecycle

[Français](../fr/installation.md)

**Public release status:** the source release is for developers. The current working client bundle embeds third-party assets whose public redistribution is not cleared. It is intentionally absent. A source ZIP cannot be installed as a working mod by itself. Use a matching installable artifact only if supplied lawfully or reconstructed locally with authorized dependencies. The [releases page](https://github.com/sanctuaryeco/SanctuarySemiRemorque/releases) explicitly labels source versus installable artifacts.

1. Confirm Eco server and client are **0.14.3.0 beta release-1129**. Other versions are not certified.
2. Stop the server; back up the world, `Mods` and `Configs`.
3. Download an **installable** archive if one is available and its rights are cleared. Extract locally; do not upload only the ZIP. A source archive is not a substitute.
4. Copy its entire `Mods/UserCode/SanctuaryModularTruck` directory into the server’s `Mods/UserCode` directory. Preserve all subfolders and the `.unity3d` file. Do not create nested `Mods/Mods`.
5. Do not load the original Semi Truck or a second copy: prefab and class identifiers overlap. Elixr and StorageMore are not required. Do not copy SDK files, Tests, Tools or References to the live server.
6. No Unity, Blender or SDK installation is needed on the hosting machine. Eco compiles the supplied `.cs` files and sends client assets to connecting players.
7. Start the server; inspect its first compilation errors, if any. Place a truck/container to initialize settings; then stop, configure and restart as described in [configuration](configuration.md).
8. Check the truck, five recipes, load/unload action, own container colors, cargo transfer and tanker grid/pipe connections on a test world. Keep fuel/controls visible and cargo grids hidden while driving.
9. To update, stop and back up first; replace the complete mod directory while preserving `Configs` and world storage. Review the changelog and test before using an important world.
10. To uninstall, first empty and unload every container, drain/disconnect tankers, and remove all mod vehicles/objects and item stacks from the world, shops and inventories. Stop and back up; remove the mod directory; restart a copy of the world. Removing code while saved objects remain can prevent loading or lose content. Keep the backup and old version until verified.

If startup fails, record the first compilation error with nearby lines and version numbers. If the client crashes, include only sanitized excerpts privately if necessary; do not post raw save files, credentials or dumps publicly. A clean client/server restart is required when replacing bundles. Installation paths refer to the Eco server root, regardless of hosting provider.
