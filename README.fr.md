# Sanctuary Semi-Remorque

**Français · [English](README.md)**

![Version](https://img.shields.io/badge/version-0.4.5-blue) ![Eco](https://img.shields.io/badge/Eco-14.3%20release--1129-green) [![License](https://img.shields.io/badge/license-MIT-blue)](LICENSE) [![Source checks](https://github.com/sanctuaryeco/SanctuarySemiRemorque/actions/workflows/validate.yml/badge.svg)](https://github.com/sanctuaryeco/SanctuarySemiRemorque/actions/workflows/validate.yml)

Un mod Eco pour déplacer des conteneurs pleins et réutilisables avec un camion à chargement intégré. Sanctuary est l’identité commune de ces projets Eco : une extension de transport pour les joueurs, avec capacités configurables et protections de récupération pour les administrateurs. La version **0.4.5** cible **Eco 0.14.3.0 beta release-1129**.

**Ce dépôt public distribue l’intégralité des sources serveur, les sources procédurales originales des assets et les outils. Le bundle client actuel issu des assets du jeu n’est pas redistribué. La release de sources n’est pas un ZIP de mod installable.** Voir [les droits des assets](THIRD_PARTY_NOTICES.md) et [les releases](https://github.com/sanctuaryeco/SanctuarySemiRemorque/releases).

## Sommaire

[Fonctionnalités](#fonctionnalités) · [Compatibilité](#compatibilité) · [Installation](#installation) · [Configuration](#configuration) · [Compilation depuis les sources](#compilation-depuis-les-sources) · [Support et contributions](#support-et-contributions) · [Crédits et licence](#crédits-et-licence)

## Fonctionnalités

- Un **Sanctuary semi-remorque**, deux places, carburant liquide et porteur intégré. Aucun chargeur séparé à fabriquer ni module de portage à installer par le joueur.
- Cinq conteneurs posables : les charger pleins ou vides à l’arrêt, transporter leur contenu puis les déposer. Sol et autorisations de destination sont vérifiés. Pose libre ou sur grille avec les commandes natives (Maj inverse le réglage de placement).
- Levage dérivé du mécanisme natif, de **6,27 secondes**, bras mécaniques, quatre attaches et câbles visibles en position chargée. Conduite et récupération du camion bloquées pendant le mouvement ; sortir du siège ne l’interrompt pas. Les bras vides se replient plus bas vers la cabine.
- Visualisation native des vrais items selon la masse, sans déformer leurs modèles. Les consommateurs et les trois zones propres au conteneur persistent lors des transferts. Peintures camion/conteneur indépendantes ; les motifs embarqués sont actuellement rendus en couleurs unies.
- Surbrillance de sélection, protections de récupération, commandes de carburant intégrées et aucune grille de marchandises en conduite. Le contenu chargé reste accessible dans la fenêtre ; les inventaires de transport vides sont masqués.
- Plaque arrière reliée à l’onglet Texte, jusqu’à 200 caractères d’un atlas latin avec accents français. Une police autorisée localement est nécessaire pour le régénérer. Les caractères non pris en charge deviennent `?`.
- Huit rayons physiques de roues alignés sur les pneus visibles ; collisions embarquées actives après installation sur le châssis, pas pendant le levage. Cabine et arrière restent rigides, sans articulation de remorque indépendante.

| Conteneur | Capacité par défaut | Contenu admis |
|---|---|---|
| Universel | 40 emplacements / 30 000 kg | Marchandises solides compatibles |
| Minier | 80 emplacements / 50 000 kg | Tags roches/minerais configurables, sable, terre, argile et tourbe |
| Forestier | 80 emplacements / 50 000 kg | Tags de bois avec exclusion des catégories transformées |
| Frigorifique | 80 emplacements / 50 000 kg | Aliments, récoltes, fleurs, fibres végétales, coton, tiges de lin et varech ; conservation ×1,9 |
| Citerne | 16 emplacements / 50 000 kg ; volume nominal 50 000 L | Fluides natifs des tuyaux ou carburant conditionné Liquid Fuel ; aucune conversion ni mélange artificiel |

L’item du camion pèse 25 kg en inventaire. Son infobulle indique un gabarit de 8 × 3 × 4 m bras déployés. Le camion demande Industrie 4 ; les conteneurs Industrie 5. Tout se fabrique sur la ligne de montage robotisée. Les recettes des conteneurs demandent 160 plaques d’acier pour l’universel et 200 pour les spécialisés ; seuls les circuits du frigorifique sont conservés. Voir [ingrédients, travail et durées](docs/fr/recipes.md).

## Compatibilité

- Cible et environnement de test disponible : Eco **0.14.3.0 beta release-1129** ; assets clients compilés avec Unity **6000.3.6f1**. Les autres versions d’Eco ne sont pas certifiées.
- En fonctionnement : Eco et la paire complète sources/bundle du mod de même version. Aucun Elixr, StorageMore, chargeur séparé, éditeur Unity ou Blender n’est requis sur le serveur en service.
- Ne pas installer le Semi Truck d’origine en parallèle : les identifiants se recoupent. La cohabitation avec les autres mods de transport/stockage n’a pas été certifiée.
- Le développement demande les références propriétaires locales et le paquet original du camion. Aucun DLL du jeu, source ModKit/Dev Pack, code RCC, art extrait ou atlas de police n’est publié ici.
- Historique 0.4.3 : 47 contrôles hors jeu, 169 contrôles serveur natifs, six cas relus après sauvegarde/redémarrage, 25 rechargements Unity et 244 poses. La 0.4.5 corrige la restauration de la pose chargée, les bras, les commandes, la surbrillance, le moteur et la plaque. Voir [les notes détaillées](docs/RELEASE-0.4.5.md). Une validation interne ne remplace pas le test client en jeu.
- Suspension, scénario complet des conteneurs peints et multijoueur restent à confirmer en jeu. Un client rejoignant pendant le mouvement peut repartir visuellement du début avant la pose finale. Les couleurs écrasées par une ancienne version ne peuvent pas être devinées automatiquement.

## Installation

Utiliser [les releases](https://github.com/sanctuaryeco/SanctuarySemiRemorque/releases) et distinguer **Source** d’une archive **installable** autorisée. Aucun bundle installable public n’est fourni tant que les droits des assets restent incertains.

Avec une archive installable légitime de bonne version : arrêter/sauvegarder le serveur, extraire puis copier `Mods/UserCode/SanctuaryModularTruck` dans `Mods/UserCode` du serveur. Conserver le `.unity3d` et les 16 fichiers C# ; ne copier ni Tests, ni Tools, ni References. Redémarrer serveur/client, contrôler les logs et tester une copie du monde. Eco transmet automatiquement les données clients. Une mise à jour remplace le dossier complet en conservant Configs et les sauvegardes. Avant désinstallation, vider/déconnecter/décharger et retirer tous les objets/items du mod de la sauvegarde, puis arrêter/sauvegarder et retirer le mod.

Le [guide administrateur complet](docs/fr/installation.md) détaille le téléchargement, les dépendances, la configuration, le premier démarrage, la vérification, les mises à jour, les problèmes et le retrait sûr.

## Configuration

`Configs/SanctuaryModularTruck.eco` est créé au premier usage des paramètres. Arrêter avant modification ; redémarrer pour recharger. Voir [tous les paramètres réels, défauts, plages et migrations](docs/fr/configuration.md) et [l’exemple complet](configs/SanctuaryModularTruck.example.json). Emplacements, masses, piles, froid, volume de citerne et tags miniers/forestiers sont configurables. Recettes et catégories frigorifiques se changent dans le code. Une baisse des limites ne doit pas supprimer des marchandises.

## Compilation depuis les sources

```powershell
git clone https://github.com/sanctuaryeco/SanctuarySemiRemorque.git
cd SanctuarySemiRemorque
python -m pip install -r requirements-dev.txt --target Build/python-libs
./Tools/prepare-local.ps1 -EcoServer '<Eco server directory>' -EcoClient '<Eco client directory>' -SemiTruckArchive '<original Semi Truck ZIP>'
./Tools/compile-server.ps1 -Assemblies ./References/Server143
./Tools/run-core-tests.ps1
```

Utiliser SDK .NET 10.0.401 et Python 3.13 ; le travail sur les assets demande aussi Unity 6000.3.6f1, Blender 5.3, le CLI Unity et une police autorisée localement. Le [guide développeur](docs/fr/build.md) explique les dépendances légitimes locales, les références, le projet Unity, la chaîne d’assets, le paquet, les tests et le déploiement. L’[architecture](docs/fr/architecture.md) décrit les classes et l’intégration Eco. Les assets générés/natifs restent dans des dossiers ignorés. L’orchestration portable des assets est fournie pour la maintenance, sans certification d’une reconstruction complète récente.

La CI contrôle l’hygiène du dépôt, les tests autonomes et le paquet de sources. Les références propriétaires et Unity empêchent une compilation complète du jeu sur les runners hébergés. Un workflow manuel peut publier les sources ; le paquet installable reste bloqué tant que les droits binaires ne sont pas établis.

## Support et contributions

Utiliser [les issues](https://github.com/sanctuaryeco/SanctuarySemiRemorque/issues) pour les bugs reproductibles et suggestions, et [les pull requests](https://github.com/sanctuaryeco/SanctuarySemiRemorque/pulls) pour des changements ciblés. Donner versions mod/serveur/client, étapes et extraits anonymisés ; ne jamais publier identifiants, sauvegardes complètes ou dumps bruts. Suivre [CONTRIBUTING](CONTRIBUTING.md) et [SECURITY](SECURITY.md). Tout nouvel asset demande provenance et licence ; identifiants sauvegardés et schémas gérés clients sont sensibles.

Autres projets Sanctuary : [SanctuaryHalloween](https://github.com/giottin/SanctuaryHalloween) et [SanctuaryTalents](https://github.com/giottin/SanctuaryTalents), selon les droits d’accès/visibilité de ce dépôt. Ce sont des projets distincts, pas des dépendances ; ils n’ont été ni recréés ni modifiés pour cette publication.

## Crédits et licence

La licence **MIT** existante est conservée pour les contributions Sanctuary, avec la **notice MIT 2026 de Lohseph** pour le code Semi Truck d’origine. [CREDITS](CREDITS.md), [LICENSE](LICENSE) et [THIRD_PARTY_NOTICES](THIRD_PARTY_NOTICES.md) en définissent le périmètre. L’art Eco et les outils propriétaires ne sont pas relicenciés. Elixr/StorageMore ont été consultés pendant le développement initial ; leur code et leurs assets ne sont pas inclus.

## Aperçus des modèles originaux

Il s’agit de rendus des conteneurs procéduraux Sanctuary, pas de captures du jeu Eco. Les raccords issus du jeu et le véhicule sont volontairement absents de cette galerie.

![Modèle original universel](docs/images/universal.png)

[Minier](docs/images/mining.png) · [Forestier](docs/images/logging.png) · [Frigorifique](docs/images/refrigerated.png) · [Citerne](docs/images/tanker.png)
