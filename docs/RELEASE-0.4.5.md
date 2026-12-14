# Sanctuary Semi-Remorque 0.4.5

## Français

### Télécharger le mod

**[Accéder au téléchargement / Download](https://github.com/sanctuaryeco/SanctuarySemiRemorque/releases/tag/v0.4.5)**

Choisir `Sanctuary-Semi-Remorque-0.4.5.zip`. Il contient uniquement **`Mods/` et `README.txt`**. Les archives automatiques **Source code** de GitHub contiennent le projet de développement et ne sont pas le mod prêt à installer. L’installateur contenant les assets Eco reste réservé aux personnes autorisées du dépôt, comme la version précédente.

### Corrections depuis la 0.4.4

- **Conteneur sous le camion après un redémarrage :** restauration de la pose chargée après le chargement des inventaires sauvegardés. Le modèle et son ancre suivent l’état réel du conteneur embarqué. Correction commune aux cinq conteneurs.
- **Mouvement des bras :** l’abaissement supplémentaire à vide se raccorde progressivement à toute la phase d’approche. Suppression du raccord trop court qui provoquait une première levée suivie d’une pause. Interpolation continue entre les poses échantillonnées ; durée totale conservée à environ 6,27 secondes.
- **Surbrillance :** recherche effectuée dans le tick courant, avec un intervalle minimal de 50 ms, au lieu du tick tardif et de l’intervalle de 250 ms. Notification explicite au client. La sélection apparaît dès l’approche à portée, sans attendre la stabilisation à l’arrêt. Le chargement exige toujours l’arrêt du véhicule.
- **Moteur pendant la manutention :** verrouillage du contrôleur de conduite plutôt que désactivation de l’état « conduisible », qui coupait aussi le moteur. Sortir du véhicule laisse l’animation se terminer. Il faut attendre la fin pour remonter.
- **Commandes séparées :** commande native de chargement, commande native de dépose et variante Maj pour inverser la pose libre/sur grille selon le réglage de placement d’Eco. Sur la configuration montrée dans les captures : **A**, **V**, **Maj + V**. Les raccourcis affichés suivent les touches configurées dans le jeu. Charger ne déclenche plus une dépose lorsque le camion est déjà chargé.
- **Pose des conteneurs :** la citerne n’est plus systématiquement forcée sur la grille. Les cinq conteneurs utilisent la pose libre ou sur grille choisie par les commandes natives ; les vérifications du sol, de l’occupation et des autorisations restent actives.
- **Plaque arrière :** rapprochée du pare-chocs ; correction de la géométrie des lettres qui créait un grand rectangle flottant en surbrillance. Police sans empattement grasse, caractères plus grands et retour à la ligne sur les noms longs. Le rendu utilise toujours un atlas, pas le composant de texte natif du camion de base.

Les recettes, capacités, conservation frigorifique et zones de peinture restent identiques. Les couleurs propres des conteneurs restent indépendantes de celles du camion.

### Installation / mise à jour

1. Arrêter le serveur et sauvegarder le monde ainsi que la configuration du mod.
2. Extraire le ZIP. Avec FileZilla, remplacer entièrement le dossier `Mods/UserCode/SanctuaryModularTruck/` du serveur par celui fourni. Conserver les sauvegardes et `Configs` ; supprimer les anciens fichiers du mod avant la copie pour éviter les doublons.
3. Redémarrer le serveur puis relancer/reconnecter le jeu pour recevoir le nouveau bundle. Aucun téléchargement manuel à installer côté joueur.

Compatibilité : **Eco 14.3 — release-1129**. Ne pas installer le Semi Truck d’origine en parallèle. Aucun Unity, Blender ou SDK nécessaire pour installer le ZIP.

### Vérifications

Compilation Eco 14.3 réussie ; 169 contrôles serveur natifs, 27 contrôles du bundle, 12 tests de concurrence, 244 poses et 25 rechargements Unity. Test réel sauvegarde/arrêt/redémarrage : les cinq conteneurs chargés conservent pose, modèle, contenu et peinture ; les six anciens cas de sauvegarde sont aussi relus avec succès. La plaque est vérifiée par rendu GPU. Les raccourcis en conduite, le son du moteur et la connexion avec un vrai client restent à confirmer en jeu ; les contrôles Unity ne chargent pas les Behaviours du client Eco.

## English

### Download the mod

**[Accéder au téléchargement / Download](https://github.com/sanctuaryeco/SanctuarySemiRemorque/releases/tag/v0.4.5)**

Choose `Sanctuary-Semi-Remorque-0.4.5.zip`. It contains only **`Mods/` and `README.txt`**. GitHub’s automatic **Source code** archives contain the development project, not the ready-to-install mod. As with the previous version, the installer containing Eco assets is restricted to authorized repository users.

### Changes since 0.4.4

- **Container below the truck after a server restart:** restore the loaded animation pose after saved inventories are restored. The displayed body and its anchor follow the actual carried container. Applies to all five container types.
- **Arm movement:** blend the extra lowered empty pose throughout the approach, removing the short initial lift followed by a pause. Continuous interpolation between sampled poses; total lift duration remains approximately 6.27 seconds.
- **Highlight response:** scan during the regular tick with a 50 ms minimum interval instead of the late tick and 250 ms interval, and explicitly notify the client. Show in-range selection during approach without waiting for the truck to settle. Loading still requires a stationary vehicle.
- **Engine during lifting:** lock the driving controller instead of disabling drivability, which also switched off the engine. Leaving the seat does not interrupt the animation. Wait for completion before mounting again.
- **Separate controls:** native pickup, native setdown and Shift to invert free/grid placement according to Eco’s placement setting. With the bindings shown in the screenshots: **A**, **V**, **Shift + V**. Displayed bindings follow the player’s game settings. Pickup no longer unloads an already loaded truck.
- **Container placement:** the tanker is no longer always forced onto the grid. All five bodies use the native free/grid placement selection. Ground, occupancy and authorization checks remain enforced.
- **Rear plate:** moved against the rear bumper; corrected the glyph geometry that caused a large floating highlight rectangle. Bold sans-serif lettering, larger characters and wrapping for long names. Text still uses a baked atlas rather than the base truck’s native text component.

Recipes, capacities, refrigeration and paint areas are unchanged. Container colors remain independent of truck colors.

### Installation / update

1. Stop the server and back up the world and mod configuration.
2. Extract the ZIP. Using FileZilla, replace the server’s entire `Mods/UserCode/SanctuaryModularTruck/` folder with the supplied one. Keep world saves and `Configs`; remove old mod files before copying to prevent duplicates.
3. Restart the server, then restart/reconnect the game to receive the new asset bundle. Players do not need a separate manual installation.

Compatibility: **Eco 14.3 — release-1129**. Do not install the original Semi Truck alongside this mod. No Unity, Blender or SDK installation is required to use the ZIP.

### Verification

Eco 14.3 compilation passed; 169 native server checks, 27 bundle checks, 12 concurrency checks, 244 sampled poses and 25 Unity reload cycles. Real save/stop/restart test: all five loaded container types retain their loaded pose, model, contents and paint; six existing save fixtures also reload successfully. Plate text was checked through GPU rendering. Driving controls, engine audio and a real client connection still require in-game confirmation; Unity validation does not instantiate the Eco client Behaviours.
