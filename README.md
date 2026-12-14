# Sanctuary Semi-Remorque

**English · [Français](README.fr.md)**

![Version](https://img.shields.io/badge/version-0.4.5-blue) ![Eco](https://img.shields.io/badge/Eco-14.3%20release--1129-green) [![License](https://img.shields.io/badge/license-MIT-blue)](LICENSE) [![Source checks](https://github.com/sanctuaryeco/SanctuarySemiRemorque/actions/workflows/validate.yml/badge.svg)](https://github.com/sanctuaryeco/SanctuarySemiRemorque/actions/workflows/validate.yml)

An Eco mod for moving full, reusable containers with an integrated loading truck. Sanctuary is the shared identity of these Eco projects: a practical transport extension for players, with configurable capacities and recovery protections for administrators. Version **0.4.5** targets **Eco 0.14.3.0 beta release-1129**.

**This public repository distributes the complete server source, original procedural asset sources and build tools. It does not redistribute the current game-derived client bundle. The source release is not an installable mod ZIP.** See [asset rights](THIRD_PARTY_NOTICES.md) and [releases](https://github.com/sanctuaryeco/SanctuarySemiRemorque/releases).

## Contents

[Features](#features) · [Compatibility](#compatibility) · [Installation](#installation) · [Configuration](#configuration) · [Build from source](#build-from-source) · [Support and contributions](#support-and-contributions) · [Credits and license](#credits-and-license)

## Features

- One **Sanctuary semi-remorque** truck, two seats, liquid fuel and an integrated carrier. No separate loader craft or player-installed carrier module.
- Five placeable containers; load them full or empty while stopped, transport their goods and set them down again. Destination ground and permissions are checked. Free/grid placement uses native controls (Shift inverts the placement setting).
- Native-derived **6.27-second** lifting motion, mechanical arms, four attachment eyes and persistent loaded cables. Driving and truck pickup are blocked during the maneuver; leaving the seat does not stop it. Empty arms fold lower toward the cab.
- Native real-item stockpile visuals driven by mass, with original item proportions. Consumers and own three-area paint data persist through transfers. Truck paint and mounted-container colors are independent; mounted motifs currently render as solid colors.
- Cargo/selection highlighting, protected recovery, integrated fuel controls and no cargo grid while driving. Loaded cargo is accessible in the truck window; empty transport inventories are hidden.
- Rear plate linked to the existing Text tab, up to 200 characters from a Latin/French-accent glyph atlas. A locally licensed font is needed to regenerate it. Unsupported characters display `?`.
- Eight wheel radii aligned to the visible tires; mounted cargo colliders are active only after seating, not during the lift. The cab/rear frame remain rigid, without a separate articulated trailer joint.

| Container | Default capacity | Accepted cargo |
|---|---|---|
| Universal | 40 slots / 30,000 kg | Compatible solid goods |
| Mining | 80 slots / 50,000 kg | Configurable rock/ore tags plus sand, dirt, clay and peat |
| Logging | 80 slots / 50,000 kg | Wood tags excluding processed wood categories |
| Refrigerated | 80 slots / 50,000 kg | Food, crops, flowers, plant fibers, cotton bolls, flax stems and kelp; shelf life ×1.9 |
| Tanker | 16 slots / 50,000 kg; nominal 50,000 L | Native pipe fluids or packaged Liquid Fuel; no artificial conversion/mixing |

The truck item weighs 25 kg in inventory. Its tooltip includes an 8 × 3 × 4 m envelope with deployed arms. The truck requires Industry 4; containers require Industry 5. All are crafted at the Robotic Assembly Line. Container recipes use 160 steel plates for universal and 200 for specialized bodies; advanced circuits remain only in the refrigerated body. See [all ingredients, labor and times](docs/en/recipes.md).

## Compatibility

- Target and available test environment: Eco **0.14.3.0 beta release-1129**; Unity client assets built with **6000.3.6f1**. Other Eco versions are not certified.
- Runtime needs Eco and the matching complete mod source/bundle pair. No Elixr, StorageMore, separate loader mod, Unity editor or Blender is required on a running server.
- Do not install the original Semi Truck simultaneously: identifiers overlap. Coexistence with other transport/storage mods has not been certified.
- Development needs local proprietary references and the original truck package. No game DLL, ModKit/Dev Pack source, RCC implementation, extracted art or glyph font atlas is published here.
- Historical 0.4.3 checks: 47 offline checks, 169 native server checks, six save/restart fixtures, 25 Unity reloads and 244 sampled lift poses. 0.4.5 fixes loaded-pose restoration, arms, controls, highlighting, engine locking and the rear plate. See [the detailed release notes](docs/RELEASE-0.4.5.md). Internal validation does not replace an in-game client test.
- Confirm suspension, full painted-container scenarios and multiplayer behavior in-game. A client joining during a maneuver may start its local animation at the beginning before reaching the final rest pose. Previously overwritten colors cannot be reconstructed automatically.

## Installation

Use the [releases page](https://github.com/sanctuaryeco/SanctuarySemiRemorque/releases), and distinguish **Source** archives from an authorized **installable** build. No public installable bundle is currently supplied while asset rights are unresolved.

With a legitimately obtained matching installable archive: stop/back up the server, extract the archive and copy `Mods/UserCode/SanctuaryModularTruck` into the server’s `Mods/UserCode`. Keep the `.unity3d` and all 16 C# files; do not copy Tests, Tools or References. Restart server/client, inspect startup logs and test on a copied world. Eco distributes client data automatically. Updates replace the whole mod folder while preserving Configs and saves. Before uninstalling, empty/drain/unload and remove every mod object/item from the saved world, then stop/back up and remove the mod.

The [complete administrator guide](docs/en/installation.md) covers download choice, dependencies, configuration, first startup, verification, updating, troubleshooting and safe removal.

## Configuration

`Configs/SanctuaryModularTruck.eco` is generated when the lazy settings are first used. Stop before editing; restart to reload. [All actual parameters, defaults, ranges and migrations](docs/en/configuration.md) and a [complete example](configs/SanctuaryModularTruck.example.json) are provided. Slots, weight limits, stacks, refrigeration, tanker volume and mining/logging tags are configurable. Recipes and refrigerator categories are code changes. Lowering limits must not delete existing goods.

## Build from source

```powershell
git clone https://github.com/sanctuaryeco/SanctuarySemiRemorque.git
cd SanctuarySemiRemorque
python -m pip install -r requirements-dev.txt --target Build/python-libs
./Tools/prepare-local.ps1 -EcoServer '<Eco server directory>' -EcoClient '<Eco client directory>' -SemiTruckArchive '<original Semi Truck ZIP>'
./Tools/compile-server.ps1 -Assemblies ./References/Server143
./Tools/run-core-tests.ps1
```

Use .NET SDK 10.0.401 and Python 3.13; asset development additionally uses Unity 6000.3.6f1, Blender 5.3, the Unity CLI and a locally licensed font. [The developer guide](docs/en/build.md) documents lawful local dependencies, reference extraction, the Unity project, complete asset sequence, packaging, testing and deployment. [Architecture](docs/en/architecture.md) describes the classes and Eco integration. Generated/native assets remain in ignored directories. The current portable asset orchestration is provided for maintenance, without a fresh full-rebuild certification.

CI checks source hygiene, portable core tests and source packaging. Proprietary SDK/Unity inputs prevent a complete hosted game build. Source releases can be created through the manual workflow; installable packaging is blocked until binary redistribution rights are recorded.

## Support and contributions

Use [issues](https://github.com/sanctuaryeco/SanctuarySemiRemorque/issues) for reproducible bugs or feature requests and [pull requests](https://github.com/sanctuaryeco/SanctuarySemiRemorque/pulls) for focused changes. Include mod/server/client versions, reproduction steps and sanitized logs; never publish credentials, full saves or raw dumps. Follow [CONTRIBUTING](CONTRIBUTING.md) and [SECURITY](SECURITY.md). New assets need provenance and a license; saved identifiers and managed client schemas require care.

Related Sanctuary projects: [SanctuaryHalloween](https://github.com/giottin/SanctuaryHalloween) and [SanctuaryTalents](https://github.com/giottin/SanctuaryTalents) (access depends on that repository’s visibility). They are separate projects, not dependencies, and were not recreated or changed for this publication.

## Credits and license

The existing **MIT** license is retained for Sanctuary-authored contributions, with **Lohseph’s 2026 MIT notice** for the original Semi Truck source. [CREDITS](CREDITS.md), [LICENSE](LICENSE) and [THIRD_PARTY_NOTICES](THIRD_PARTY_NOTICES.md) define the scope. Eco art and proprietary tools are not relicensed. Elixr/StorageMore were consulted during earlier development but their code and assets are not included.

## Original model previews

These are renders of Sanctuary’s procedural container models, not Eco gameplay screenshots. Game-derived fittings and the vehicle are intentionally absent from this gallery.

![Universal original model](docs/images/universal.png)

[Mining](docs/images/mining.png) · [Logging](docs/images/logging.png) · [Refrigerated](docs/images/refrigerated.png) · [Tanker](docs/images/tanker.png)
