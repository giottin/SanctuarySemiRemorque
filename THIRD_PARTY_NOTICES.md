# Third-party notices and publication boundary / Notices et périmètre public

The existing MIT license covers Sanctuary-authored contributions only; it does not license a complete Eco game asset bundle. / La licence MIT existante couvre les contributions Sanctuary, pas un bundle complet d’assets Eco.

| Element / Élément | Evidence / Preuve | Public repository decision / Décision |
|---|---|---|
| Original Semi Truck server C# by Lohseph | Supplied archive contains a 2026 MIT LICENSE; complete notice in licenses/ | Modified source included with the notice / Sources modifiées incluses avec notice |
| Sanctuary C#, procedural model generators, shaders, docs | Existing project MIT notice; locally authored contributions | Included under existing MIT scope / Inclus sous le périmètre MIT existant |
| Original truck cab, chassis, wheels, materials; native ports, arm/cable meshes and clips | Game content by SLG; upstream LICENSES reports a noncommercial support permission but contains no direct grant that conclusively clears this public artifact | Not included; original/current .unity3d bundles and generated native assets excluded / Exclus |
| Eco assemblies, core/Dev Pack sources and ModKit | Proprietary local dependencies, no public redistribution grant established here | Not included; obtain from the official game/account / Exclus, à obtenir officiellement |
| RCC / BoneCracker vehicle runtime | Commercial third-party implementation present in the game runtime | No implementation or stubs distributed / Aucun code ni stub redistribué |
| Microsoft Consolas glyph atlas and font files | Original local build used a system font; atlas redistribution not cleared in this audit | Neither font nor atlas included; supply a locally licensed font for local generation / Police et atlas exclus |
| Elixr / EM-Trucking | Public README restricts modified public redistribution and excludes open-source asset use, despite an MIT label | No code, asset, bundle or fork content included / Aucun contenu inclus |
| StorageMore by Plex | Supplied archive has no general redistribution grant established in this audit | No code or asset included / Aucun contenu inclus |
| UnityPy, Pillow, Blender, Unity CLI | External tools installed by the developer, under their respective licenses | Not vendored / Non embarqués |

## Sources checked / Sources consultées

- [Elixr README](https://github.com/TheKye/elixr-mods#license): restrictive README terms are not overridden here by assuming that every public asset is MIT. / Le caractère public ne vaut pas autorisation de réutiliser les assets.
- [Eco modding overview](https://wiki.play.eco/en/Modding): server installation and client synchronization. / Installation serveur et transmission au client.
- [Eco asset-reuse guide](https://wiki.play.eco/en/Modding_Eco_beyond_items_and_statues#Reusing_Existing_Assets): distinguishes named prefab reuse from redistributing extracted game art. This community guide is not treated as a replacement for a rights-holder grant. / Distingue la réutilisation par nom et la redistribution ; ce guide communautaire ne remplace pas une autorisation du titulaire.
- [MIT terms](https://opensource.org/license/mit): permissive source licensing with retention of notices. / Licence permissive avec conservation des notices.
- Local original archive and its MIT notice; the original bundled author’s reported SLG support permission was reviewed but not elevated to an unconditional license for raw/public assets. / Archive locale et permission rapportée examinées sans les transformer en licence inconditionnelle.

Review date / Date : **2026-12-13**. If direct written asset permission is obtained, record its scope, owner, redistribution conditions and evidence before enabling a public installable release. MIT source permission and permission to redistribute game art are separate. A local build does not automatically clear its generated assets for upload. / En cas d’autorisation écrite, documenter son périmètre avant une release installable publique. Licence du code et droits des assets sont distincts ; compiler localement ne vaut pas autorisation de publier.
