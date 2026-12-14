# Architecture et assets

[English](../en/architecture.md)

Le fonctionnement serveur repose sur 16 fichiers C#. Eco les compile dans `Mods/UserCode/SanctuaryModularTruck`. Ne pas renommer à la légère les classes, racines de prefabs ou identifiants de recettes : sauvegardes, données persistantes et recherche des objets clients en dépendent.

| Dossier | Rôle |
|---|---|
| `Source/Vehicles` | SemiTruckObject, SemiTruckItem, caisson universel, interactions du porteur et recettes |
| `Source/CargoModules` | Registre des cinq types, objets/items/recettes spécialisés et occupation/raccords au sol |
| `Source/Components` | Levage, remplissage, stockage, droits, récupération des fluides, surbrillance, peinture propre et texte arrière |
| `Source/Inventory` | Transferts atomiques, filtres d’items/piles par type et protections de récupération/lecture seule |
| `Source/Configuration` | Configuration chargée à la demande, défauts, validation et migrations |
| `AssetsSource/Shaders` | Shaders de peinture et plaque créés pour Sanctuary |
| `Tools/Blender` | Sources procédurales des cinq corps, icônes et projection des masques depuis la référence native |
| `Tools/Unity` | Méthodes de compilation et validation avec composants natifs Unity |
| `UnityProject` | Projet Unity minimal ; assets générés/propriétaires exclusivement locaux |
| `Tests` | Contrôles autonomes du verrou et tests optionnels jeu/bundle |
| `configs`, `docs`, `licenses` | Exemple générique, documentation bilingue et notice MIT d’origine |

`CargoModuleRegistry` associe type, objet, item et limites. `SemiContainerCarrierComponent` est réparti entre le véhicule et les composants : emplacement technique intégré, emplacement distinct du conteneur embarqué en lecture seule et stockage de marchandises. `CargoOperationGate` verrouille camion et cargaison pour empêcher les opérations simultanées. `CargoTransferService` emploie les transactions InventoryChangeSet natives ; des champs de récupération protègent les opérations partielles. Les autorisations sont revérifiées ; les consommateurs du conteneur voyagent dans ses données persistantes, les droits du terrain restent ceux de la destination.

Le levage dure 6,266667 secondes, avec prise/dépose temporisée et blocage natif de conduite. Les états serveur sélectionnent les clips et collisions clients. Les ancres gardent une échelle unitaire. Les citernes conservent identité et quantité réelles du fluide et refusent les mélanges ou connexions incompatibles. Les blocs de stockage représentent les vrais items selon la masse, sans étirement de leurs meshes.

Les données PaintData du camion ne sont pas remplacées continuellement. L’item embarqué conserve ses données persistantes PaintableComponent ; neuf paramètres Animator natifs pilotent ses couleurs RGB. Les motifs restent dans les données et au sol ; le rendu embarqué affiche les couleurs unies. La plaque utilise 200 emplacements de caractères, un atlas produit localement et des paramètres Animator, sans nouveau script client. L’atlas de police lui-même est exclu de Git.

Le bundle assemblé conserve les schémas gérés d’origine et utilise les composants du client installé. L’import MaterialEvents de la 0.4.1 causait des échecs de clonage et a été retiré. Un schéma lisible ne suffit pas à valider un nouveau Behaviour sérialisé : tester le clonage IL2CPP et la connexion réelle. Rayon des roues : 0,361 m ; autres réglages de roues et masse conservés. Le châssis arrière est rigide avec la cabine ; il ne s’agit pas d’une remorque articulée indépendante.

Les géométries, textures, clips natifs et le bundle du camion d’origine sont à obtenir localement et légalement. Aucun assemblage Eco, source ModKit/Dev Pack, code RCC, composant Elixr ou asset StorageMore n’est inclus. Les sorties générées peuvent contenir du contenu tiers et doivent rester ignorées tant que les droits ne sont pas établis.

La 0.4.5 réutilise DumpsterTruckController et DumpsterSetdownControl du client installé pour les touches de chargement, dépose et Maj. Un DumpsterCarrierComponent vide et masqué fournit le contrat de vue natif. Un adaptateur propre à cette version route uniquement ce relais Sanctuary vers les transferts atomiques existants et conserve les délégués RPC des autres véhicules. Cette liaison par réflexion est vérifiée sur le serveur isolé. Le calcul de pose utilise un Animator distinct du levage visible. La pose chargée est resynchronisée après restauration des inventaires et dans les ticks normaux. Le moteur reste actif : le verrou porte sur le contrôleur de conduite.
