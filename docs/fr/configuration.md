# Configuration

[English](../en/configuration.md)

Le mod crée `Configs/SanctuaryModularTruck.eco` lors du premier usage des paramètres chargés à la demande, généralement après pose/utilisation d’un camion ou conteneur. Le premier démarrage seul peut ne pas créer le fichier. Arrêter le serveur avant modification. Les valeurs sont lues une seule fois par processus : redémarrer après modification. Partir du fichier généré, jamais d’une configuration de serveur de développement. L’exemple complet des valeurs par défaut est [ici](../../configs/SanctuaryModularTruck.example.json).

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

Sable, terre, argile et tourbe sont acceptés explicitement dans le minier même si MiningTags est vide. Le frigorifique accepte FoodItem, ColoredFlowerItem, les récoltes Crop, les fibres végétales, les capsules de coton, les tiges de lin et le varech. Ses catégories et les coûts des recettes sont définis dans le code, pas dans des paramètres de configuration supplémentaires.

Les configurations 1 et 2 migrent vers le schéma 3. L’ancien volume par défaut de 3 600 L devient 50 000 L ; les anciennes 120 unités conditionnées deviennent 1 666. Le code ne migre pas un ancien MaxCargoWeightGrams personnalisé vers les deux masses actuelles : les vérifier en mettant à jour une ancienne version. Conserver les réglages personnalisés et les sauvegardes. Réduire une capacité peut bloquer/restreindre le stockage jusqu’au retrait de l’excédent ; ne pas supprimer de marchandises pour appliquer la configuration.
