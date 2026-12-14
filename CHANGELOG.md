## 0.4.5 — 2026-12-14

## 0.4.8

- Urgent hotfix for the repeated client join crash in 0.4.7: completely remove its native input components and external MonoScript references, and remove the server RPC adapter.
- Restore the exact 0.4.6 runtime sources and original client script schema. The separate V/Shift+V controls are unavailable; use the previous single load/unload control or Alt+right-click on foot.
- Retain 0.4.7 initial visual snapshot replay, independent paint and the existing lift trajectory.
- Reinstate strict bundle regressions: original script table and component schemas, no additional MonoScripts and no native archive dependencies. Native client connection remains to be confirmed in game.


## 0.4.7

- Replay the initial AnimatedStates snapshot through the existing native WorldObject callback, restoring the loaded pose, visibility and independent paint after reconnect/restart without waiting for a state delta.
- Restore native separate pickup/setdown controls and Shift grid modifier. Native input components now reference installed Eco MonoScripts externally rather than embedding cloned definitions, and both components live on the integrated VehicleAttachment module.
- Keep the 0.4.5/0.4.6 lift trajectory unchanged.
- Analyze the new exit crash: access violation in lib_burst_generated.dll, preceded by ChunkBuilderState/CollectChunkCubesJob. This differs from the earlier script loading crash; attribution to Sanctuary is not established.


## 0.4.6

- Hotfix for the 0.4.5 client connection crash: remove newly imported native client input components and the RPC adapter; restore the previous single load/unload control.
- Preserve the 0.4.5 restart, lift motion, highlight, engine-lock and rear-plate fixes.
- Enforce original client script definitions/table in bundle regression tests. Real Eco client confirmation remains required.


- Restauration de la pose chargée et resynchronisation du modèle après chargement des inventaires sauvegardés, pour les cinq conteneurs.
- Raccord continu des bras abaissés sur toute l’approche et interpolation linéaire entre les poses ; durée de levage conservée.
- Commandes natives séparées pour charger, déposer et inverser la pose libre/sur grille avec Maj, sans modifier les transactions de marchandises.
- Verrou du contrôleur de conduite pendant la manutention, moteur conservé ; pas de remontée dans le camion pendant le mouvement.
- Surbrillance dans le tick courant, notification explicite au client et sélection dès l’approche à portée.
- Plaque fixée contre la traverse arrière mesurée ; géométrie de surbrillance corrigée, police sans empattement, avances proportionnelles et retours à la ligne.
- Pose libre de la citerne possible ; sol, place disponible et droits revérifiés avant la dépose.
- Recettes, capacités, conservation et zones de peinture inchangées.
## 0.4.4 — 2026-12-13

- Conteneurs : suppression de toutes les boîtes de vitesses, du concasseur et des lames de scie.
- Circuits avancés supprimés sauf les huit du frigorifique.
- Plaques d’acier : 160 pour l’universel, 200 pour chacun des quatre spécialisés.
- Réfrigérateur, réservoir en acier et autres ingrédients conservés. Recette du camion strictement inchangée.
- Compilation Eco 14.3 et audit des recettes ; bundle 0.4.3 réutilisé sans changement ni nouvelle validation serveur/client.

## 0.4.3 — 2026-12-13

- Nom « Sanctuary semi-remorque » et gabarit dans l’infobulle.
- Rayon physique des huit roues aligné sur le pneu visible ; collisions du conteneur porteur suspendues pendant le levage.
- Bras abaissés de 20 degrés supplémentaires à vide, raccord progressif à la trajectoire native ; paliers inférieurs natifs et supports affinés.
- Plaque arrière reliée aux 200 caractères de l’onglet Texte, sans nouveau script client.
- Frigorifique : fibres végétales, coton, lin, varech, récoltes Crop et fleurs ; capacité et conservation inchangées.
- Zones de peinture du camion et couleurs indépendantes des conteneurs conservées.

## 0.4.2 — 2026-12-13

- Correctif urgent des crashs de clonage client signalés avec la 0.4.1 : retrait des nouveaux composants MaterialEvents et retour aux tables de scripts du camion d’origine.
- Couleurs des conteneurs toujours indépendantes, pilotées par neuf paramètres et courbes Animator natifs.
- Nouvelle vérification interdisant tout MonoScript importé et comparant tous les schémas gérés aux originaux.
- 45 contrôles hors jeu, 159 contrôles serveur, six restaurations, 25 rechargements Unity et 244 poses réussis. Reconnexion dans Eco à confirmer.

## 0.4.1 — 2026-12-13

- Câbles visibles dans la pose chargée ; sept supports fixes relient les bras au châssis. Trois zones de peinture du camion appliquées aux bras.
- Conservation de l’objet de données de peinture du camion : suppression du remplacement automatique qui pouvait déconnecter les notifications natives après la prévisualisation.
- Trois couleurs propres au conteneur, indépendantes du camion et conservées entre chargement, dépose et changement de véhicule. Motifs conservés et restitués au sol ; leur rendu embarqué reste limité aux couleurs unies.
- Aucun inventaire de transport dans le HUD de conduite ; carburant et commandes conservés. Stockages de transport vides masqués dans la fenêtre, conteneur chargé accessible en lecture seule.
- Rafraîchissement du masquage après dépose d’une citerne contenant du liquide.
- 45 contrôles hors jeu, 159 contrôles serveur, six cas relus après redémarrage, 25 rechargements Unity et 244 poses animées. Rendu et conduite avec un joueur Eco à confirmer en bêta.

## 0.4.0 — 2026-12-12

- Levage et dépose animés de 6,27 s, à partir de la trajectoire et des meshes du porteur vanilla ; aucun nouveau script client.
- Quatre attaches structurelles peintes par conteneur ; support animé indépendant pour conserver les proportions des cargaisons.
- Conduite et récupération du camion bloquées pendant la manutention ; descendre du véhicule ne l’interrompt pas.
- Emplacement du conteneur en lecture seule, placé avant le stockage de marchandises pour le HUD natif. Aucun module à fabriquer.
- Transferts, filtres, peinture, liquides et raccordements conservés ; redémarrage pendant l’approche sans transaction en attente.
- Validation interne : 45 contrôles hors jeu, 149 contrôles serveur, six cas relus après redémarrage, 25 rechargements Unity et 244 poses animées. Interaction avec un vrai joueur et synchronisation entre plusieurs clients à confirmer en bêta.

# Historique

## 0.3.12 — finitions visuelles, 12 décembre 2026

- Boîtier frigorifique intérieur en relief, ventilateurs intégrés et grilles fixées au cadre, à l’intérieur et à l’extérieur.
- Caisses légèrement reculées pour dégager le boîtier, sans déformation.
- Repères 3D du camion natif projetés sur l’atlas conservé : garde-boue cohérents, liseré fin autour de la poignée et structure arrière unifiée.
- Sources serveur inchangées depuis la 0.3.11 ; 42 contrôles hors jeu et 25 rechargements Unity du nouveau bundle.

## 0.3.11 — corrections de régression, 11 décembre 2026

- Dépose sur vraie surface solide, hauteur entière et grille horizontale.
- Retour aux maillages et zones de peinture antérieurs ; retrait du changement global de matériau par les phares ; pièces au-dessus des boîtiers orange exclues.
- Support technique masqué et recette supprimée ; véritable emplacement de conteneur accessible dans Stockage avec protections du contenu.
- Terre autorisée avant le filtre des objets de tuyauterie.
- 155 contrôles natifs, six restaurations, 36 contrôles hors jeu et 25 rechargements Unity.

## 0.3.10 — citerne, peinture et groupe froid, 11 décembre 2026

- Dépose de citerne centrée sur la grille et orientée à 90 degrés.
- Optiques séparées : leur activation ne remplace plus le matériau peint de cabine.
- Trois zones : garde-boue, structure arrière/liseré, carrosserie de cabine.
- Groupe froid détaillé avec ventilateurs fixes extérieurs et intérieurs ; icône actualisée.
- Compilation et rendu Unity ; essai direct bêta demandé, aucune suite serveur lancée.

## 0.3.9 — matériaux miniers, 11 décembre 2026

- Sable, terre, argile et tourbe explicitement acceptés dans la benne minière au sol et montée, indépendamment des catégories configurées.
- Quatre vérifications natives ajoutées pour contrôle ultérieur avec une liste de tags vide ; modèles inchangés.

## 0.3.8 — icônes, proportions et raccords, 11 décembre 2026

- Sprites complets aux dimensions natives du camion.
- Cargaison sans déformation ; 20 cellules visuelles remplies par masse.
- Valves et panneau abaissés ; instrumentation hors peinture.
- Rafraîchissement de la peinture Area 2 et catalogue des cinq conteneurs.
- 35 contrôles hors jeu, 92 contrôles serveur, six restaurations et 25 cycles Unity.

## 0.3.7 — cargaison, collisions et peinture, 10 décembre 2026

- Huit afficheurs natifs de cargaison explicitement activés ; grille recentrée verticalement sur le dessus du plancher.
- Collisions des pièces visibles à la place du volume plein des caissons.
- Cabine et variantes de phares peignables ; bandeau et finitions distincts, parties basses exclues.
- Sources serveur inchangées depuis la 0.3.6 ; aucun composant client ajouté.

## 0.3.6 — aperçu du camion, peinture et icônes, 10 décembre 2026

- Suppression des composants client MaterialEvents ajoutés et des trois états CargoPaint ; reprise des schémas de composants du camion original pour éviter le chemin de clonage signalé dans le nouveau crash.
- Peinture des modules montés par le camion, copie des couleurs et motifs à la dépose, adoption des couleurs d’un autre camion.
- Même sprite de fond bleu que le camion dans les cinq icônes et leur baker ; suppression du fond encadré hérité.
- Géométries, stockages, capacités, recettes, transport intégré et correctif de découverte conservés.

## 0.3.5 — chargement et nouvelle citerne, 10 décembre 2026

- Analyse du dump avec les symboles publics de la version Unity exacte : accès mémoire invalide dans `tt_cmap4_char_map_binary`, chemin `FontEngine.GetFaceInfo`. Attribution du fichier de police à un mod précis non établie.
- Huit anciennes étiquettes TMP des icônes désactivées, ainsi que leurs afficheurs de noms ; les icônes restent des images complètes.
- Trois meshes de valves et leurs textures embarqués dans le mod ; retrait de la référence au CAB des objets du jeu.
- Citerne élargie, console arrière couvrant les côtés des valves, jauge centrale ; centres des raccords alignés sur les faces des blocs et nouvelle icône du modèle final.
- Métadonnées natives et textures extraites du même bundle client pour éviter les atlas brouillés.
- 33 contrôles hors jeu et 25 cycles de chargement/instanciation/lecture GPU/déchargement dans Unity réussis. Reconnexion complète Eco à confirmer. Sources serveur identiques à la 0.3.4.

## 0.3.4 — démarrage et découverte des recettes, 10 décembre 2026

- Rétablissement de l’association de table de la recette historique du chargeur : Eco ne reçoit plus une liste nulle dans `RecipeFamily.Tables`.
- Transport toujours préinstallé ; l’ancienne recette redevient optionnellement visible pour assurer la compatibilité.
- Test de régression avec Industrie, table et ingrédients découverts ; le défaut est reproduit sur 0.3.3, puis corrigé sur 0.3.4.
- Bundle visuel inchangé par rapport à la 0.3.3 ; ce correctif traite l’arrêt du serveur, sans nouvelle affirmation de stabilité du client Unity.

## 0.3.3 — liaison native client, icônes et transport intégré, 10 décembre 2026

- Liaison MaterialEvents vers le MonoScript réel du client ; copie de script issue du projet de référence exclue du bundle.
- Fonds des cinq icônes entièrement bleus ; vue du frigorifique côté refroidissement.
- Ports de citerne issus des véritables meshes et matériaux vanilla, avec poignée de sortie du haut fourneau.
- Transport installé automatiquement sur les camions neufs et ceux dont le support était vide ; recette séparée retirée de la fabrication, identifiants de sauvegarde conservés.
- Masse de base du camion 25 kg, mécanisme intégré sans masse ni récupération gratuite de matériaux.
- 31 contrôles hors jeu, 87 contrôles natifs Eco, six objets restaurés après redémarrage. Instanciation avec référence native et rendu des ports vérifiés dans Unity ; stabilité dans le client complet encore à confirmer.

## 0.3.2 — crash client à la connexion, 10 décembre 2026

- Sérialisation MaterialEvents produite par Unity, tables de scripts remappées et composant orphelin retiré.
- Textures et données de meshes embarquées dans les assets ; suppression des références au CAB de prévisualisation.
- Deux nouveaux contrôles rejettent le bundle 0.3.1. Chargement/instanciation d’un mesh avec ses scripts et lecture GPU des cinq textures vérifiés dans Unity.
- Sources serveur inchangées ; confirmation de connexion au client Eco complet encore attendue.

## 0.3.1 — correctif du retour visuel, 10 décembre 2026

- Rendu Standard courbé mat, retrait du shader graphique importé.
- Icônes FullImage corrigées ; cargaisons avec les blocs et caisses natifs, remplissage selon la masse.
- Trois couleurs du conteneur embarqué indépendantes du camion, contrôle GPU et serveur.
- Contours natifs au marteau et surbrillance du candidat au chargeur.
- Citerne à 16 slots avec migration des anciennes piles ; deux raccords arrière rouge/bleu.
- Limite restante : motifs embarqués incomplets ; confirmation client du correctif encore nécessaire.

## 0.3.0 — correctif bêta, 9 décembre 2026

- Physique Unity activée, colliders au sol/embarqués et repères de placement corrigés.
- Shader natif Eco 14.3 pour la courbure et la peinture à trois zones avec motifs.
- Filtres réappliqués aux inventaires, clic droit libéré et portage sur Alt + clic droit.
- Cargaison 3D à 30 cellules selon la masse ; anciens afficheurs décalés retirés.
- Cinq icônes référencées explicitement ; camion renommé Semi-remorque.
- Universel 30 000 kg, spécialisés 50 000 kg ; cinq recettes Industrie 5, coûts vanilla augmentés.
- 25 contrôles hors jeu, 79 contrôles internes Eco et six objets restaurés après sauvegarde. Validation client sur bêta encore ouverte.

## 0.2.0 — prototype, 9 décembre 2026

- Cinq stockages intégrés au code et au bundle, un chargeur commun.
- Modèles originaux au sol et embarqués, cinq icônes propres, vues de contrôle du camion complet.
- Contenus solides via stockpile natif ; citerne à jauge, fluides et carburants conditionnés séparés.
- Capacités, filtres, conservation et masse configurables ; recettes natives.
- Ramassage natif des stockages pleins et conservation des permissions propres aux objets.
- 21 contrôles hors jeu, 59 contrôles Eco, sauvegarde/redémarrage de six objets synthétiques.
- Contrôles joueur/client/multijoueur et interruption brutale encore ouverts ; aucune version finale annoncée.

## 0.1.0 — développement, 9 décembre 2026

- Audit des trois archives et de l’environnement.
- Base universelle, modèles originaux et outils de reconstruction.
