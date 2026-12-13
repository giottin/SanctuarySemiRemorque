# Futures mises à jour

[English](../en/releases.md)

1. Modifier sur une branche ; garder les identifiants compatibles ou documenter une migration.
2. Actualiser VERSION, publication.json, CHANGELOG et les deux langues des README/docs. Indiquer la cible Eco exacte.
3. Exécuter les contrôles autonomes, compiler et faire les tests natifs/client pertinents disponibles. Distinguer vérifications reprises et nouvelles.
4. Fusionner via une pull request relue. Créer/pousser un tag vX.Y.Z correspondant puis utiliser le workflow manuel de release ou le CLI GitHub.
5. Publier ZIP de sources, SHA256 et notes bilingues. Les archives automatiques GitHub sont aussi des instantanés de sources.
6. Un ZIP installable exige aussi le bundle client complet correspondant et les droits établis. Garder binary_redistribution_approved à false tant que la preuve n’est pas documentée ; package-public.py bloque sinon.
7. Vérifier les liens publics depuis une session sans authentification propriétaire. Ne pas publier de log privé ni de SDK.
