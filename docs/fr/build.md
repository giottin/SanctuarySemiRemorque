# Compilation, tests et release

[English](../en/build.md)

Cloner `https://github.com/sanctuaryeco/SanctuarySemiRemorque.git` et entrer dans le dossier. Outils de développement utilisés : SDK .NET 10.0.401, Python 3.13.13, Unity 6000.3.6f1, Blender 5.3, UnityPy 1.25.4 et Pillow 13.0.0. Versions Python fixées dans requirements-dev.txt. Utiliser ses propres client et serveur Eco 14.3 légitimes et correspondants, avec les sources serveur `Mods/__core__`. L’archive Semi Truck 1.0.0 est une dépendance locale supplémentaire pour les assets ; sa notice MIT est conservée, son art issu du jeu n’est pas relicencié. Aucun dépôt public d’origine vérifié n’est indiqué dans l’archive fournie : obtenir le paquet original auprès de son auteur/canal de distribution plutôt qu’un fork sans rapport.

Unity utilise seulement les modules animation, assetbundle et physics du manifest. Cette chaîne ne demande pas de copier les sources ModKit ou RCC dans Unity : les composants sérialisés proviennent du bundle original local. Le ModKit officiel est utile comme documentation, mais doit être obtenu sur le compte Eco officiel s’il est utilisé. Ne livrer aucun stub d’éditeur/client.

```powershell
python -m pip install -r requirements-dev.txt --target Build/python-libs
./Tools/prepare-local.ps1 -EcoServer '<Eco server directory>' -EcoClient '<Eco client directory>' -SemiTruckArchive '<original semitruck-v100-9ash.zip>'
./Tools/compile-server.ps1 -Assemblies ./References/Server143
./Tools/run-core-tests.ps1
# Optional local asset rebuild; needs authorized game files, Unity and Blender:
$env:SANCTUARY_PLATE_FONT = '<locally licensed font file>'
./Tools/rebuild-assets.ps1 -Blender '<blender executable>' -UnityEditor '<Unity editor executable>' -UnityCli '<Unity CLI executable>' -Python python
./Tools/run-tests.ps1 -Python python
python Tools/package-public.py
```


prepare-local extrait les références du serveur autonome et copie les assemblages voisins dans References/Server143, ignoré par Git. Il définit ECO_SERVER_DIR et ECO_CLIENT_DIR dans le processus PowerShell courant ; les redéfinir dans un nouveau terminal. Un SDK/dossier de références existant peut être passé directement à compile-server avec ECO_SERVER_DIR défini. La DLL de validation reste dans Build. Le paquet installable livre les sources C#, pas cette DLL : Eco réalise sa propre compilation/instrumentation au démarrage.

La chaîne d’assets génère les cinq corps Blender originaux et leurs icônes, lit les zones natives locales, compile les corps Unity, prépare/bake le levage, construit le pilote de couleurs et la plaque, puis assemble/valide le bundle. Métadonnées et ressources binaires doivent venir du même bundle client. Cette orchestration portable est fournie pour la maintenance ; une reconstruction complète sur une autre machine n’est pas certifiée et la publication n’a volontairement pas reconstruit les assets du mod jouable. Une autre police autorisée peut modifier le rendu de la plaque. Les fichiers Blender/FBX sont des sorties locales ; leurs sources procédurales sont incluses.

Les tests autonomes ne nécessitent pas Eco. La suite complète demande les métadonnées générées, le camion original local et le bundle assemblé. NativeServerChecks.cs.txt est un harnais : le copier en .cs exclusivement dans un serveur isolé, jamais en production. L’outil deploy-test existant crée un serveur de développement limité à localhost ; le relire avant usage. Le client RCON exige un fichier secret local sous Build, jamais un mot de passe commité. Aucun déploiement de production ni réglage de compte n’est automatisé.

La CI vérifie l’hygiène du dépôt, les tests autonomes et le paquet de sources sur des runners hébergés. Elle ne peut compiler Eco ou ses assets Unity sans références propriétaires et outils installés. Elle ne publie pas de bundle installable. Le workflow manuel de release de sources vérifie version/tag et conservation de MIT. Les archives automatiques de GitHub sont réservées aux développeurs.

package-public.py produit un ZIP de sources à partir des fichiers suivis. --installable exige en plus binary_redistribution_approved=true dans publication.json, un bundle assemblé et une revue des droits. Ce booléen ne prouve aucun droit : conserver d’abord l’autorisation écrite réelle. Un paquet complet contient Mods/UserCode/SanctuaryModularTruck avec 16 fichiers C# et le .unity3d, un seul README.txt avec les étapes et mentions obligatoires. Le tester sur une copie du monde avant déploiement manuel.

Pour une mise à jour Eco : vérifier versions client/serveur et Unity, renouveler les références, revérifier découverte/démarrage, tables de scripts gérés, roues, raccords, tags, blocs stockés, icônes, peinture persistante, couleurs embarquées, caractères, 244 poses, 25 rechargements, fluides et sauvegardes/redémarrage, connexion réelle et synchronisation multijoueur. Ne jamais corriger un écart de type en publiant une DLL propriétaire ou un Behaviour client non validé.

Pour le test de redémarrage 0.4.5, lancer deploy-test.ps1 avec -AutoValidate -Start. Le banc interne tourne avec -nonetwork : aucune connexion de jeu ni RCON. Attendre PASS initial dans SANCTUARY-AUTORUN-RESULT.txt (sauvegarde écrite), arrêter uniquement ce processus isolé puis relancer avec -VerifyRestart -Start. Attendre PASS verify et cinq lignes SMT RESTART PASS. Ne jamais copier NativeServerChecks.cs.txt dans le mod de production. Les outils RCON restent réservés aux serveurs isolés configurés séparément avec réseau activé.
