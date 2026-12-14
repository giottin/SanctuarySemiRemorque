# Sanctuary Semi-Remorque 0.4.8

## Français

### Correctif urgent du crash à la connexion

Le nouveau rapport de la 0.4.7 retrouve les mêmes adresses `mono_type_size / il2cpp_runtime_class_init` que le crash à la connexion de la 0.4.5, pendant le chargement des objets. Il diffère du rapport de sortie du jeu impliquant la construction du terrain.

- **Retrait complet des composants client de commandes ajoutés en 0.4.7**, de leurs références externes aux MonoScripts natifs et de l’adaptateur RPC serveur. Le changement de méthode de référencement en 0.4.7 n’a pas résolu leur incompatibilité.
- **Retour aux sources serveur de la 0.4.6**, qui permettait de rejoindre le monde lors des tests rapportés. La commande unique **Charger / déposer le stockage** est rétablie (A sur votre configuration). **V et Maj + V ne sont pas disponibles dans ce correctif.** Alt + clic droit à pied reste disponible.
- **Conservation du rappel visuel initial de la 0.4.7** pour restaurer la pose et les couleurs reçues dans le premier état du camion, après reboot ou reconnexion.
- **Animation conservée**, ainsi que les peintures indépendantes, recettes, capacités et fonctions des cinq conteneurs.

### Validation et limites

Compilation Eco 14.3, 12 tests de logique et 28 contrôles du bundle réussis. Comparaison avec l’installateur 0.4.6 : les 16 sources runtime sont identiques ; sur 5 630 objets, seul le composant natif du camion diffère, uniquement pour les deux propriétés du rappel visuel initial. Les objets d’animation sont inchangés. Les contrôles stricts imposent les MonoScripts, la table de scripts et les schémas de composants d’origine, sans dépendance d’archive native. La validation structurelle de la 0.4.7 n’avait pas détecté le crash du client ; ces contrôles ne sont donc pas présentés comme une connexion réelle réussie. La connexion et l’affichage après reboot restent à confirmer dans Eco.

### Installation / mise à jour

1. Arrêter le serveur et sauvegarder le monde.
2. Télécharger **Sanctuary-Semi-Remorque-0.4.8.zip** via le lien de l’installateur. L’archive contient uniquement **Mods/** et **README.txt**.
3. Avec FileZilla, remplacer le dossier complet **Mods/UserCode/SanctuaryModularTruck** par celui de l’archive. Garder une seule version du mod.
4. Redémarrer le serveur, relancer Eco et rejoindre le monde. Le serveur distribue les assets au client.

Les archives automatiques **Source code** contiennent les sources, pas le mod prêt à installer. L’installateur contenant les assets Eco conserve l’accès réservé aux personnes autorisées du dépôt.

## English

### Urgent client join crash hotfix

The new 0.4.7 report contains the same `mono_type_size / il2cpp_runtime_class_init` addresses as the 0.4.5 join crash, during object loading. It differs from the earlier terrain-generation crash reported on exit.

- **Completely removed the client input components added in 0.4.7**, their external native MonoScript references and the server RPC adapter. Changing their reference strategy in 0.4.7 did not resolve the incompatibility.
- **Restored the 0.4.6 server sources**, which allowed joining in the reported tests. The previous single **Load / unload storage** control is restored (A in the reported configuration). **Separate V and Shift + V controls are unavailable in this hotfix.** Alt + right-click on foot remains available.
- **Retained initial visual snapshot replay from 0.4.7**, for applying the loaded pose and colors received with the truck’s first state after restart/reconnection.
- **Retained the existing animation**, independent paint, recipes, capacities and all five container functions.

### Validation and limitations

Eco 14.3 compilation, 12 portable logic checks and 28 bundle checks passed. Compared with the 0.4.6 installer, all 16 runtime sources are identical; among 5,630 objects, only the native truck component differs, in the two initial visual callback properties. Animation objects are unchanged. Strict regression checks enforce original MonoScripts, script table and component schemas, with no native archive dependencies. The 0.4.7 structural checks missed the actual client crash; these checks are not claimed as a successful real client connection. Joining and restart rendering still require confirmation in Eco.

### Installation / update

1. Stop the server and back up the world.
2. Download **Sanctuary-Semi-Remorque-0.4.8.zip** through the installer link. It contains only **Mods/** and **README.txt**.
3. Using FileZilla, replace the entire server folder **Mods/UserCode/SanctuaryModularTruck** with the folder from the ZIP. Keep only one version of the mod.
4. Restart the server, restart Eco and reconnect. The server distributes the client assets.

GitHub’s automatic **Source code** archives are not the installable mod. The installer containing Eco assets remains restricted to authorized repository users.
