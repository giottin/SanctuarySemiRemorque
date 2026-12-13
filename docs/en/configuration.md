# Configuration

[Français](../fr/configuration.md)

The mod creates `Configs/SanctuaryModularTruck.eco` when its lazy settings are first used, normally after placing/using a truck or container. First startup alone may not create it. Stop the server before editing it. Settings are loaded once per process; restart after changes. Start from the generated file, not a development server configuration. The complete default example is [here](../../configs/SanctuaryModularTruck.example.json).

| Parameter / Paramètre | Default / Défaut | Effect or allowed range / Effet ou plage |
|---|---|---|
| `ConfigVersion` | 3 | Internal schema; keep 3. / Schéma interne ; conserver 3. |
| `UniversalSlots` | 40 | 1–160 |
| `MiningSlots` | 80 | 1–160 |
| `LoggingSlots` | 80 | 1–160 |
| `RefrigeratedSlots` | 80 | 1–160 |
| `TankerSlots` | 16 | 1–160 |
| `UniversalMaxWeightGrams` | 30000000 | 1,000–100,000,000 g |
| `SpecializedMaxWeightGrams` | 50000000 | 1,000–100,000,000 g |
| `StackMultiplier` | 1 | 1–6; non-tanker stacks / piles hors citerne |
| `RefrigeratedShelfLifeMultiplier` | 1.9 | 1–10; perishable shelf life / conservation des produits périssables |
| `TankerCapacityLiters` | 50000 | 1–100,000 L |
| `TankerPackagedUnits` | 1666 | Legacy compatibility value, validated 1–100,000; does not drive current stack size. / Valeur historique validée de 1 à 100 000 ; ne pilote plus les piles. |
| `MiningTags` | Silica, Excavatable, CrushedRock, Rock, Ore, ConcentratedOre, Coal | Native tag names / noms des tags natifs |
| `LoggingTags` | Wood | Native tag names / noms des tags natifs |
| `LoggingExcludedTags` | Hewn, Lumber, Composites, WoodBoard | Native tag names / noms des tags natifs |

Sand, dirt, clay and peat are explicitly accepted by the mining body even with an empty MiningTags list. The refrigerator accepts FoodItem, ColoredFlowerItem, Crop-tagged harvests, plant fibers, cotton bolls, flax stems and kelp. Refrigerated categories and recipe costs are code, not additional configurable settings.

Configurations 1 and 2 migrate to schema 3. Legacy default tanker capacity 3,600 L becomes 50,000 L; legacy 120 packaged units becomes 1,666. This code does not migrate an old custom MaxCargoWeightGrams into the two current weight settings: review them during an old-version upgrade. Preserve nonstandard settings and backups. Reducing capacity may block/restrict storage until excess cargo is removed; do not delete cargo to apply a configuration.
