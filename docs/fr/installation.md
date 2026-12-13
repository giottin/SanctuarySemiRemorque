# Installation et cycle de vie

[English](../en/installation.md)

**État de la distribution publique :** la release de sources s’adresse aux développeurs. Le bundle client fonctionnel contient des assets tiers dont la redistribution publique n’est pas établie ; il est volontairement absent. Le ZIP de sources seul n’est pas un mod installable. Utiliser uniquement une archive installable de la bonne version obtenue légalement, ou une reconstruction locale avec les dépendances autorisées. La [page des releases](https://github.com/sanctuaryeco/SanctuarySemiRemorque/releases) distingue les sources et les archives installables.

1. Vérifier que serveur et client Eco sont en **0.14.3.0 beta release-1129**. Les autres versions ne sont pas certifiées.
2. Arrêter le serveur ; sauvegarder le monde, `Mods` et `Configs`.
3. Télécharger une archive **installable** si elle est disponible et que ses droits sont établis. Extraire sur son ordinateur ; ne pas envoyer seulement le ZIP. Une archive de sources ne la remplace pas.
4. Copier son dossier complet `Mods/UserCode/SanctuaryModularTruck` dans `Mods/UserCode` du serveur. Conserver tous les sous-dossiers et le `.unity3d`. Ne pas créer `Mods/Mods`.
5. Ne pas charger en même temps le Semi Truck d’origine ou une deuxième copie : les identifiants de prefabs/classes se recoupent. Elixr et StorageMore ne sont pas requis. Ne copier ni SDK, ni Tests, Tools ou References sur le serveur en service.
6. Aucun Unity, Blender ou SDK à installer sur l’hébergement. Eco compile les `.cs` fournis et transmet les assets clients aux joueurs qui se connectent.
7. Démarrer et vérifier les premières erreurs éventuelles. Poser un camion/conteneur pour initialiser les paramètres, puis arrêter, configurer et redémarrer selon [la configuration](configuration.md).
8. Vérifier camion, cinq recettes, chargement/dépose, couleurs propres, transfert et jonctions sur grille/tuyaux de la citerne dans un monde de test. En conduite : carburant/commandes visibles, grilles de marchandises masquées.
9. Pour mettre à jour : arrêter et sauvegarder, remplacer tout le dossier du mod en conservant `Configs` et les sauvegardes du monde. Lire le changelog et tester avant un monde important.
10. Pour désinstaller : vider et décharger chaque conteneur, vider/déconnecter les citernes et retirer tous les véhicules, objets et piles du mod du monde, des magasins et des inventaires. Arrêter et sauvegarder ; retirer le dossier du mod ; redémarrer une copie du monde. Retirer le code alors que ses objets sont encore sauvegardés peut empêcher le chargement ou perdre du contenu. Conserver sauvegarde et ancienne version jusqu’à vérification.

En cas d’échec, relever la première erreur avec quelques lignes de contexte et les versions. Pour un crash client, transmettre seulement des extraits anonymisés, en privé si nécessaire ; ne pas publier de sauvegarde, identifiant ou dump brut. Un redémarrage du client et du serveur est requis après remplacement du bundle. Les chemins partent de la racine du serveur Eco, quel que soit l’hébergeur.
