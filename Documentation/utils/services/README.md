# Fiches de service — `utils`

Une fiche par service/module, au format du
[contrat de documentation](../../LEDGER/00_contrat_de_documentation.md) :
identité, rôle et frontière, cartographie, flux, dépendances, points d'entrée,
contraintes, exemples techniques, recettes, preuves et état.

| # | Fiche | Types couverts | État |
|---|---|---|---|
| 01 | [Tableaux et listes](01_array_et_listes.md) | `ArrayExtensions`, `ListExtensions` | complet |
| 02 | [Bounds et géométrie](02_bounds_et_geometrie.md) | `BoundsExtensions`, `GeometryUtilityExtensions`, `HitTestData` | complet |
| 03 | [Énumérables](03_enumerables.md) | `EnumerableExtensions`, `RefLinqOfTypeParam<T>` (marqueur) | complet |
| 04 | [GameObject / Transform](04_gameobject.md) | `GameObjectExtensions` | complet |
| 05 | [Maths, hachage et CRC](05_mathf_et_hash.md) | `MathfExtensions` (+ `CRC32`) | complet |
| 06 | [Sérialisation JSON et clone](06_serialisation_json_deepclone.md) | `JsonArrayHelper` (+ `Wrapper<T>`), `DeepCloneHelper` | complet |
| 07 | [RefLinq et Timeline](07_reflinq_et_timeline.md) | `RefLinqExtensions`, `TimelineExtensions` | complet |
| 08 | [Listeners](08_listeners.md) | `IListenerStack<T>`, `AbstractListenerStack<T>`, `RGameListenerSet`, `RGameMainListenerStack` | complet |
| 09 | [Profilage](09_profilertimings.md) | `ProfilerTimings` + 5 types imbriqués | complet (voir pièges §5) |
| 10 | [Débogage IA floue](10_fuzzy_debug.md) | 14 types `Uncapped.FuzzyLogicAI.Debug` | complet (voir pièges §5) |
| 11 | [Cosmétiques, joueurs et jobs](11_cosmetic_pb_jobs.md) | `CommonPbExtensions`, `CosmeticAssetExtensions`, `JobExtension` | complet (voir pièges §5) |
| 12 | [Éditeur `Folder`](12_folder_editor.md) | `Folder.*`, `FolderInternal.Utils` | complet |

Les fiches `fonctions/` détaillent les algorithmes individuels
([`../fonctions/`](../fonctions/README.md)).
