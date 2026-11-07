# 03 — Dépendances

**Rôle** : matrice `type → dépend de → fournit à`, et les contrats implicites
(ordre, threading, durée de vie).

**Niveau** : **prouvé** (héritage, signatures, appels) sauf mention.

---

## 1. Hiérarchie d'héritage (prouvée)

```text
AbstractSparseSet
 ├─ SparseSet                       (+ SparseSetCollisionException possible)
 │   └─ EntityIdSet
 └─ NativeSparseSet  (IDisposable)
     └─ NativeEntityIdSet

SparseDataSet<T>
 └─ ComponentBuffer<T>              (= EntityIdSet + T[])

NativeSparseDataSet<T>  (IDisposable)
 └─ NativeComponentBuffer<T>

(rien) SparseSetJobData struct : NativeSparseSetJobData<T>
(rien) RingBuffer<T>, Pool<T>, PriorityQueue<,>, OrderedDictionary<,>,
       ImmutableList<T>, IndexSetCollection, FixedCapacityArray<T>
```

Interfaces principales :

| Interface | Implémentée par | Contrat |
|---|---|---|
| `IReadOnlySparseSet` | `AbstractSparseSet` | `Values`, `Item`, `Capacity`, `MaxValue`, `ValueMask`, `GetIndex`, `TryFindIndex` |
| `IReadOnlySet<T>` | `AbstractSparseSet`, `UnitSet` | `Contains`, `IsSubsetOf`, … |
| `ISparseDataSet_Common<T>` | `SparseDataSet<T>`, `NativeSparseDataSet<T>` | `Add`, `Remove`, `Clear` |
| `IReadOnlySparseDataSet_Common<T>` | idem | `IdSet`, `Item`, `Contains`, `CopyTo` |
| `IReadOnlySparseDataSet<T>` | `SparseDataSet<T>` | `Values`, `TryGetValue` |
| `IReadOnlyNativeSparseDataSet<T>` | `NativeSparseDataSet<T>` | `Values` (`NativeSlice`), `MarshallForJob`, `CopyTo` |
| `IReadOnlyComponentBuffer<T>` | `ComponentBuffer<T>` | `IReadOnlySparseDataSet<T>` |
| `IReadOnlyComponentArrayBuffer<T>` | `ComponentArrayBuffer<T>` | `Ids`, `IdSet`, `Item`, `Values` |
| `IReadOnlySimFrameCollection` | `SimFrameCollection` | `Current`, `Previous` |
| `IReadOnlySimFrameComponentBuffers` | `SimFrameComponentBuffers` | les 30+ buffers |
| `IReadOnlyUnitSet` | `UnitSet` | `AsSpan`, `EntityIds`, `TryGet` |
| `IReadOnlyUnitSelectionSet` | `UnitSelectionSet` | `GetUnitsOfType`, `GetSelectionLeader` |

---

## 2. Dépendances internes (intra-collections)

| Type | Dépend de | Pour quoi |
|---|---|---|
| `SparseDataSet<T>` | `SparseSet` (`_ids`) | indexation des ids |
| `ComponentBuffer<T>` | `SparseDataSet<T>` | héritage |
| `EntityIdSet` | `SparseSet` | héritage + masque 20 bits |
| `NativeSparseDataSet<T>` | `NativeSparseSet` (`_ids`), `NativeArray<T>` | indexation + stockage non managé |
| `NativeComponentBuffer<T>` | `NativeSparseDataSet<T>` | héritage |
| `ComponentArrayBuffer<T>` | `ComponentBuffer<Range>`, `FixedCapacityArray<T>` | plage par id + valeurs concaténées |
| `ComponentLookup` | `EntityIdSet[]`, `IReadOnlyComponentBuffer<uint>` | index inverse |
| `SimFrameComponentBuffers` | tous les buffers typés + `FlatBufferByteBuffer` | une frame |
| `SimFrameCollection` | `RingBuffer<SimFrameComponentBuffers>` | historique de frames |
| `UnitSet` | `EntityIdSet`, `Unit[]` | ensemble d'unités |
| `UnitSelectionSet` | `LedUnitSet`, `Dictionary<IntKey<UnitType>, LedUnitSet>`, `ComponentBuffer<uint>`, `ComponentLookup`, `StaticGameData`, `IReadOnlySimFrameCollection` | sélection + cluster spatial |
| `SimFrameComponentBuffersExtensions` | `IReadOnlySimFrameComponentBuffers`, `IReadOnlySimFrameCollection` | helpers de lecture |
| `EntityComponentBuffers` | 2× `IReadOnlySimFrameComponentBuffers` | vue inter-frame |
| `IndexSetCollection` | `IReadOnlySparseSet` | stockage de sets |

---

## 3. Dépendances amont (types de jeu / moteur)

| Collection | Dépend de | Nature |
|---|---|---|
| `UnitSet` | `Unit` (champ `EntityId` @`+0x14C`) | lecture d'id |
| `UnitSelectionSet` | `Unit`, `IntKey<UnitType>`, `AbilityGroup`, `EntityConfig`, `StaticGameData` | résolution type/aptitude/score |
| `ComponentLookup` | `IReadOnlyComponentBuffer<uint>` | source des paires `(entityId, value)` |
| `SimFrameComponentBuffers` | `SimFrame` (flatbuffer) + `Uncapped.Flatbuffers` (`EntityIntBuffer`, `EntityHealthBuffer`, …) | source |
| `ComponentArrayBuffer<T>.Fill_Unchecked` | `ArrayRange`, `FlatBuffer` (`GetUint`, `GetShort`) | remplissage depuis `_rangeBuffer` |
| `NativeSparseSet*` | `Unity.Collections.NativeArray` / `NativeSlice` / `ReadOnly` | mémoire non managée |
| `NativeSparseSetJobData<T>` | `Unity.Jobs` | job-friendly |

---

## 4. Dépendances aval (qui consomme ces collections)

| Consommateur | Collection utilisée | Fiche |
|---|---|---|
| 31 systèmes de gameplay | `ComponentBuffer`, `SimFrameComponentBuffers`, `SimFrameCollection`, `UnitSet`, `UnitSelectionSet` | [`../systems/`](../systems/README.md) |
| VFX (`InstancedVFXSystem`, `TracerSystem`) | `SimFrameComponentBuffers` (positions, états) | [`../vfx/`](../vfx/README.md) |
| UI / HUD | `UnitSelectionSet`, `IReadOnlySimFrameComponentBuffers` | [`../ui_menus/`](../ui_menus/README.md) |
| `UnitManager` | `UnitSet`, `EntityIdSet` | [`../systems/`](../systems/README.md) |
| AIManager / fog | buffers de frame | [`../IA_Navigation_Collisions/`](../IA_Navigation_Collisions/README.md) |
| `Simulation` (natif) | fournit `SimFrame` | [`../HDRP/02_simulation_native.md`](../HDRP/02_simulation_native.md) |

---

## 5. Contrats implicites

| Contrat | Où | Conséquence si violé |
|---|---|---|
| `Lookup` renvoie 3 avant toute lecture `_values[index]` | `SparseSet`, `SparseDataSet` | index `-1` → `IndexOutOfRange` |
| `GetIndex` **lève** si l'id est absent | `AbstractSparseSet.GetIndex` `0x183782430` | `KeyNotFoundException` |
| `Add` d'un id existant renvoie `false` (idempotent) | `AbstractSparseSet.Add` | doublon ignoré |
| `Add` au-delà de `Capacity` lève | `AbstractSparseSet.Add` | `InvalidOperationException` |
| `Add` d'une valeur masquée indistinguable lève | `SparseSetCollisionException` | exception |
| `_version++` à chaque mutation | tous les `Add*/Remove*`/`Clear` | les énumérateurs lèvent `InvalidOperation_EnumFailedVersion` |
| `SimFrameComponentBuffers.Update` appelé **avant** tout accès aux buffers | `0x18378B170` | buffers vides |
| `PopFrame`/`TryPopFrame` sur un anneau non vide | `0x183789540`/`0x183789590` | `InvalidOperationException("Ring buffer is empty!")` |
| `Current` = frame le plus récent, `Previous` = précédent, non destructif | `0x183789110`/`0x183789090` | lecture d'une frame fausse |
| accès non managé (`NativeArray`) : `Dispose` obligatoire | `NativeSparseSet.Dispose` `0x1837876B0` | fuite mémoire |
| `UnitSelectionSet.Count` exige une frame courante | `0x183C68F00` | log d'erreur de timing |

---

## 6. Threading

- `SparseSet`, `SparseDataSet<T>`, `ComponentBuffer<T>`, `UnitSet`,
  `SimFrameComponentBuffers` : **thread principal / présentation** uniquement
  (pas de synchronisation dans les corps).
- `NativeSparseSet`, `NativeSparseDataSet<T>`, `NativeSparseSetJobData<T>` :
  conçus pour des **jobs** (`MarshallForJob` renvoie une vue `ReadOnly`
  immuable) ; la variante `NativeComponentBuffer<T>.CreateReadOnly()` est
  destinée aux jobs, `CreateMutable()` au thread simulateur.
- `SimFrameCollection` : `PushFrame`/`PopFrame` appelés par le fil de
  présentation ; les frames poussées sont lues par les systèmes sur le même
  fil.

> **Preuve** : `NativeSparseSetJobData<T>` est `[DefaultMember("Item")]` avec
  des champs `[ReadOnly]` ; `NativeComponentBuffer<T>` expose
  `CreateMutable`/`CreateReadOnly` (dump API).

---

## 7. Voir aussi

- [`01_cartographie_stack.md`](01_cartographie_stack.md)
- [`04_points_entree_et_extensions.md`](04_points_entree_et_extensions.md)
- [`../systems/03_dependances_et_services.md`](../systems/03_dependances_et_services.md)
