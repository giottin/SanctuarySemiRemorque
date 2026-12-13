# Contributing / Contribuer

Read [architecture](docs/en/architecture.md), [build](docs/en/build.md) and [third-party notices](THIRD_PARTY_NOTICES.md) first. Use an issue for a bug/idea; fork, branch from main, make a focused change and open a pull request. Explain the player-visible result, validation and save/config impact. Preserve identifiers, transactional recovery and the separation between truck and container paint. Include exact Eco versions and actual test results. No proprietary game assets, SDKs, personal settings or secrets in commits. New contributions use the existing MIT scope; include provenance for every new third-party component. No CLA is required.

Lire l’[architecture](docs/fr/architecture.md), la [compilation](docs/fr/build.md) et les [notices](THIRD_PARTY_NOTICES.md). Créer une issue, forker, partir de main sur une branche ciblée et ouvrir une pull request. Décrire le résultat joueur, les tests et l’effet sur sauvegardes/configuration. Préserver identifiants, récupération transactionnelle et séparation des peintures. Donner versions Eco et résultats réellement obtenus. Aucun asset propriétaire, SDK, réglage personnel ou secret dans Git. Les nouvelles contributions relèvent du périmètre MIT existant ; documenter toute provenance tierce. Aucun CLA demandé.

Minimum portable check / Vérification autonome minimale:

```powershell
./Tools/run-core-tests.ps1
python Tools/audit-publication.py
```

Full Eco/Unity validation requires local authorized dependencies. Never claim these tests ran if only the core suite was executed. / Les tests Eco/Unity demandent les dépendances locales autorisées. Ne pas les annoncer comme exécutés si seuls les tests autonomes l’ont été.
