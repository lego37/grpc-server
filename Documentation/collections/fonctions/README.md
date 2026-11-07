# Fonctions — comportement par méthode

**Rôle** : décrire le comportement **exact** des méthodes transverses de la
pile (algorithmes partagés), avec VA, algorithme, appelants et pièges.

Les méthodes propres à une famille sont aussi décrites dans sa fiche
([`../services/`](../services/README.md)) ; ici on regroupe les **algorithmes
réutilisés**.

| Fiche | Méthodes | VA clés |
|---|---|---|
| [01_sparse_core.md](01_sparse_core.md) | `Lookup`, `Add`, `GetIndex`, `TryFindIndex`, `Contains`, `Remove`, `AddUnchecked`, `RemoveUnchecked`, `Fill*`, opérations d'ensembles | voir fiche |
| [02_entityid.md](02_entityid.md) | `CreateVersionedId`, `GetMaskedId`, `GetVersionNum` | `0x1837863E0`, `0x1832B8EF0`, `0x1832B8EE0` |
| [03_selection.md](03_selection.md) | `GetSelectionLeader`, `PickBestLeader`, `CalculateCentermostUnit`, `FindControlGroupFocusUnit`, `StreamSubsetByAbilityGroup`, `GetUnitsOfType` | voir fiche |
| [04_component_buffers.md](04_component_buffers.md) | `AddValuesAndMapRange`, `MapRange`, `Remove`, `TryGetValue`, `Clear`, `Fill_Unchecked`, `Rebuild`, `Update`, `FlipPerspective`, `Populate*`, `RingBuffer.Pop` | voir fiche |
| [05_constructeurs_et_capacites.md](05_constructeurs_et_capacites.md) | constructeurs des sparse sets/data sets, constantes, `Dispose`, `MarshallForJob` | voir fiche |

---

## Code propre (réimplémentation)

Chaque fiche de service se termine par une section **`Réimplémentation (code
propre)`** qui donne le C# exact de **chaque** méthode du type (et non seulement
son rôle) : voir [`../services/README.md`](../services/README.md) §10 de chaque
fiche. Les algorithmes des fiches `fonctions/` y renvoient.

| Type | Code dans |
|---|---|
| `AbstractSparseSet` (Lookup/Add/Remove/Fill/BitHelper/ops d'ensembles) | [`../services/01_abstractsparseset.md`](../services/01_abstractsparseset.md) §10 |
| `SparseSet` | [`../services/02_sparseset.md`](../services/02_sparseset.md) §10 |
| `NativeSparseSet` (+ `NativeSliceExtensions`, `NativeSparseSetJobData`) | [`../services/03_nativesparseset.md`](../services/03_nativesparseset.md) §10 |
| `EntityIdSet` | [`../services/04_entityidset.md`](../services/04_entityidset.md) §10 |
| `SparseDataSet<T>` | [`../services/05_sparsedataset.md`](../services/05_sparsedataset.md) §10 |
| `NativeSparseDataSet<T>` | [`../services/06_nativesparsedataset.md`](../services/06_nativesparsedataset.md) §10 |
| `ComponentBuffer<T>` / `NativeComponentBuffer<T>` | [`../services/07_componentbuffer.md`](../services/07_componentbuffer.md) §10 |
| `ComponentArrayBuffer<T>` | [`../services/08_componentarraybuffer.md`](../services/08_componentarraybuffer.md) §10 |
| `ComponentLookup` | [`../services/09_componentlookup.md`](../services/09_componentlookup.md) §10 |
| `SimFrameComponentBuffers` (+ extensions, métriques, `EntityComponentBuffers`) | [`../services/10_simframe_buffers.md`](../services/10_simframe_buffers.md) §10 |
| `SimFrameCollection` | [`../services/11_simframecollection.md`](../services/11_simframecollection.md) §10 |
| `UnitSet` | [`../services/12_unitset.md`](../services/12_unitset.md) §10 |
| `UnitSelectionSet` (+ `LedUnitSet`, `Selected*`) | [`../services/13_unitselectionset.md`](../services/13_unitselectionset.md) §10 |
| `RingBuffer`, `FixedCapacityArray`, `Pool`, `PriorityQueue`, `OrderedDictionary`, `ImmutableList`, `IndexSetCollection`, `FastParallelArrayEnumerator` | [`../services/14_generiques.md`](../services/14_generiques.md) §13 |

---

## Conventions

- `VA = 0x180000000 + RVA`.
- **prouvé** : lu dans le désassemblage.
- Un corps générique est prouvé via l'adresse de son instanciation
  (`il2cpp.json` → `find_group.py`), pas par la recherche du nom.

---

## Voir aussi

- [`../01_cartographie_stack.md`](../01_cartographie_stack.md)
- [`../services/README.md`](../services/README.md)
