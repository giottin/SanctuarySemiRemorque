# Sanctuary Semi-Remorque 0.4.6

## Français

Correctif urgent après le crash client à la connexion avec la 0.4.5. Le serveur pouvait démarrer sans erreur : le plantage se produisait dans Unity/IL2CPP pendant le chargement des objets côté client.

- Retrait des deux composants client natifs ajoutés en 0.4.5 (`DumpsterTruckController` et `DumpsterSetdownControl`) et de leur adaptateur RPC serveur. Ce changement est le suspect principal identifié par comparaison avec la version précédente ; la pile native ne désigne pas à elle seule un composant précis.
- Rétablissement de la commande unique **Charger / déposer le stockage**, comme avant la 0.4.5 (A sur votre configuration). **V et Maj + V ne sont plus proposés dans cette version.** L’interaction Alt + clic droit à pied reste disponible.
- Conservation de la restauration du conteneur après redémarrage, du mouvement continu des bras, de la surbrillance accélérée, du verrouillage de conduite sans couper le moteur et des améliorations de plaque arrière.
- Peintures persistantes et indépendantes, recettes, capacités et fonctions des cinq conteneurs conservées.

### Installation

1. Arrêter le serveur et sauvegarder le monde.
2. Télécharger `Sanctuary-Semi-Remorque-0.4.6.zip` dans l’installateur lié sur cette release. L’archive contient uniquement `Mods/` et `README.txt`.
3. Avec FileZilla, remplacer tout le dossier `Mods/UserCode/SanctuaryModularTruck` du serveur par celui de l’archive. Ne pas conserver une seconde version du mod.
4. Redémarrer le serveur, relancer Eco puis rejoindre le monde. Le serveur transmet les assets au client.

Les archives automatiques **Source code** contiennent les sources, pas le mod prêt à installer. L’installateur contenant les assets Eco conserve l’accès restreint aux personnes autorisées du dépôt.

### Vérification

Compilation des sources contre Eco 14.3, tests de logique portables et contrôles du bundle. Le contrôle de régression impose les MonoScripts et la table de scripts d’origine, sans ajout de composants client. Une connexion réelle au serveur avec le client Eco reste à confirmer ; les tests serveur seuls ne peuvent pas reproduire ce crash natif.

## English

Urgent hotfix for the client crash when joining with 0.4.5. The server could start without errors: Unity/IL2CPP crashed while loading client objects.

- Removed the two native client components introduced in 0.4.5 (`DumpsterTruckController` and `DumpsterSetdownControl`) and their server RPC adapter. They are the main regression suspect; the native stack alone does not identify a specific component.
- Restored the previous single **Load / unload storage** control (A in the reported configuration). **Separate V and Shift + V controls are unavailable in this hotfix.** Alt + right-click on foot remains available.
- Retained loaded-container restoration after restart, continuous arm movement, faster highlighting, driving lock without shutting down the engine, and rear-plate improvements.
- Persistent independent paint, recipes, capacities and all five container functions are unchanged.

### Installation

1. Stop the server and back up the world.
2. Download `Sanctuary-Semi-Remorque-0.4.6.zip` from the installer linked on this release. It contains only `Mods/` and `README.txt`.
3. Using FileZilla, replace the entire server folder `Mods/UserCode/SanctuaryModularTruck` with the folder from the ZIP. Keep only one version of the mod.
4. Restart the server, restart Eco and reconnect. The server distributes the client assets.

GitHub’s automatic **Source code** archives are not the installable mod. The installer containing Eco assets remains restricted to authorized repository users.

### Validation

Eco 14.3 source compilation, portable logic checks and bundle regression checks. Original MonoScripts and the original script table are enforced with no additional client component types. A real Eco client connection still needs confirmation; server-only tests cannot reproduce this native client crash.
