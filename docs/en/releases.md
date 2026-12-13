# Future updates

[Français](../fr/releases.md)

1. Change the source on a branch; keep runtime identifiers compatible or document a migration.
2. Update VERSION, publication.json, CHANGELOG and both README/docs language versions. Record the exact Eco target.
3. Run core checks, source compilation and the relevant native/client tests available to you. Distinguish inherited checks from fresh ones.
4. Commit through a reviewed pull request. Create/push a matching vX.Y.Z tag and use the manual release workflow, or create a release with GitHub CLI.
5. Publish the source ZIP and SHA256 with bilingual notes. GitHub’s automatic archives are also source snapshots.
6. An installable ZIP additionally needs a matching full client bundle and established redistribution rights. Keep binary_redistribution_approved false until the evidence is documented; package-public.py blocks it otherwise.
7. Verify the public release/download links from outside the authenticated owner session. Do not upload private build logs or SDKs.
