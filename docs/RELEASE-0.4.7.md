# Sanctuary Semi-Remorque 0.4.7

> Version remplacée : crash client à la connexion signalé et reproduit lors des essais utilisateur. Utiliser la [0.4.8](RELEASE-0.4.8.md). / Superseded following reported client join crashes. Use [0.4.8](RELEASE-0.4.8.md).

## Français

### Modifications

- **Conteneurs sous le camion après redémarrage :** ajout d’un rappel d’initialisation côté client qui réapplique immédiatement le dictionnaire `AnimatedStates` reçu du serveur. La pose chargée, la visibilité du bon conteneur et ses couleurs ne dépendent plus uniquement d’une modification ultérieure de l’inventaire. Ce raccordement est commun aux cinq conteneurs et s’applique aussi à une reconnexion au monde.
- **Commandes distinctes :** retour des commandes natives de chargement, de dépose et de la variante Maj. Sur la configuration des captures : **A = charger**, **V = déposer**, **Maj + V = déposer sur la grille** lorsque la pose libre est le réglage par défaut. Comme sur le camion benne natif, Maj inverse le réglage de grille et les indications suivent les touches configurées dans Eco.
- **Raccordement des commandes :** les deux composants d’entrée sont réunis sur le module technique intégré. Ils référencent directement les MonoScripts déjà installés avec Eco 14.3 release-1129 ; aucune copie supplémentaire de ces définitions de script n’est embarquée dans le mod. Les actions passent par le transport transactionnel Sanctuary et ses contrôles d’arrêt, d’autorisation, de sol et d’occupation.
- **Animation conservée :** trajectoire, fluidité et durée des bras identiques à la 0.4.6. Aucun changement de recettes, capacités, conservation frigorifique ou zones de peinture.

### Nouveau rapport de crash

Le dump transmis indique une violation d’accès `0xC0000005` dans **lib_burst_generated.dll**. Le log juste avant le crash mentionne **ChunkBuilderState.get_CurrentBuildFlags / CollectChunkCubesJob**, dans la construction des chunks du terrain. Cette pile diffère du crash de chargement des scripts de la 0.4.5. Elle ne permet pas d’attribuer ce nouveau crash à Sanctuary ni d’affirmer qu’il est corrigé par cette version. Les rapports bruts et les sauvegardes personnelles ne sont pas publiés.

### Installation / mise à jour

1. Arrêter le serveur et sauvegarder le monde.
2. Télécharger **Sanctuary-Semi-Remorque-0.4.7.zip** via le lien de l’installateur. Il contient uniquement **Mods/** et **README.txt**.
3. Avec FileZilla, remplacer le dossier complet **Mods/UserCode/SanctuaryModularTruck** par celui de l’archive. Garder une seule version du mod.
4. Redémarrer le serveur, relancer Eco et rejoindre le monde. Le serveur distribue les assets au client.

Les archives automatiques **Source code** de GitHub sont les sources, pas le mod prêt à installer. L’installateur contenant les assets Eco conserve l’accès réservé aux personnes autorisées du dépôt.

### Validation et limites

Compilation des sources contre Eco 14.3 ; 29 contrôles du bundle, 12 tests de logique et redémarrage du serveur isolé : cinq camions chargés et six autres scénarios sauvegardés retrouvés avec leurs ressources, permissions et peintures. Les contrôles du bundle vérifient les définitions de scripts d’origine, les références aux scripts installés et leurs hashes, le rappel initial, les cinq modèles et les états d’animation. Ces vérifications ne remplacent pas une connexion avec le client Eco : le rendu après reboot et les trois raccourcis restent à confirmer en jeu.

## English

### Changes

- **Containers underneath the truck after restart:** added a client initialization callback that immediately reapplies the server’s `AnimatedStates` snapshot. The loaded pose, correct model visibility and independent paint no longer rely solely on a later inventory change. This shared callback covers all five containers and reconnecting clients.
- **Separate controls:** restored native pickup, setdown and Shift-modified setdown controls. With the configuration shown in the reports: **A loads**, **V unloads**, and **Shift + V places on the grid** when free placement is the default setting. As with the native dumpster truck, Shift reverses the grid setting and hints follow Eco’s configured keys.
- **Input wiring:** both input components now live on the integrated technical module. They reference MonoScripts already installed with Eco 14.3 release-1129 instead of embedding duplicate definitions. Requests use Sanctuary’s transactional carrier with parking, authorization, ground and occupancy checks.
- **Animation retained:** arm trajectory, smoothness and duration are unchanged from 0.4.6. Recipes, capacities, refrigeration and paint areas are unchanged.

### New crash report

The supplied dump records an access violation `0xC0000005` in **lib_burst_generated.dll**, preceded by **ChunkBuilderState.get_CurrentBuildFlags / CollectChunkCubesJob** in terrain chunk generation. This differs from the 0.4.5 script-loading crash. It does not establish that Sanctuary caused this new crash or that this release fixes it. Raw personal reports and saves are not published.

### Installation / update

1. Stop the server and back up the world.
2. Download **Sanctuary-Semi-Remorque-0.4.7.zip** through the installer link. It contains only **Mods/** and **README.txt**.
3. Using FileZilla, replace the entire server folder **Mods/UserCode/SanctuaryModularTruck** with the folder from the ZIP. Keep only one version of the mod.
4. Restart the server, restart Eco and reconnect. The server distributes the client assets.

GitHub’s automatic **Source code** archives are not the installable mod. The installer containing Eco assets remains restricted to authorized repository users.

### Validation and limitations

Eco 14.3 source compilation, 29 bundle checks, 12 portable logic checks, and an isolated server restart verifying five loaded trucks plus six other saved scenarios, including cargo, permissions and paint. Bundle checks cover original script definitions, installed script references and hashes, initialization replay, all five models and animation bindings. A real Eco client connection is still needed to confirm restart rendering and all three controls.
