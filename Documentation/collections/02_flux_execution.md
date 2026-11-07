# 02 — Flux d'exécution

**Rôle** : montrer dans quel ordre les collections sont créées, remplies et
lues, et à quoi elles servent à chaque étape.

**Niveau** : **prouvé** (VAs) sauf mention.

---

## 1. Vue d'ensemble du flux

```text
[Boot de partie]  Simulation.CreateGame / SimCreateWorld        (natif, ../HDRP/02)
   │
   ├─ SimFrameCollection(frameCount, overwrite)                0x183789170
   │     └─ new RingBuffer<SimFrameComponentBuffers>(frameCount, overwrite)
   │
   ├─ UnitSelectionSet(staticGameData, simFrames)              0x183C63A70
   │     ├─ _allUnits                         = new LedUnitSet()
   │     ├─ _subsetsByType                    = new Dictionary<IntKey<UnitType>, LedUnitSet>()
   │     ├─ _localSpatialClusterBuffer        = new ComponentBuffer<uint>(...)
   │     ├─ _localSpatialClusterLookup        = new ComponentLookup(_localSpatialClusterBuffer, maxValue)
   │     └─ _simFrames                        = simFrames
   │
   └─ (systèmes) UnitManager crée des UnitSet/EntityIdSet        (../systems/)

[Boucle de présentation]  à chaque frame disponible
   │
   ├─ Simulation expose une SimFrame (flatbuffer)
   ├─ SimFrameComponentBuffers.Update(isPerspectiveFlipped)     0x18378B170
   │      → remplit 30+ buffers depuis le flatbuffer
   ├─ SimFrameCollection.PushFrame(frame)                       0x1837896B0
   │      → _frames.Push(frame)
   └─ les systèmes lisent frame.Current / frame.Previous
          (PositionBuffer, StateBuffer, HealthBuffer, ...)

[Sélection]
   ├─ UnitSelectionSet.Add(entityId)                            0x183C661B0
   ├─ led = GetSelectionLeader()                                0x183C63DF0
   └─ sous-ensembles par type/aptitude                          0x183C65810 / 0x183C658A0

[Reset / fin de partie]
   ├─ ComponentArrayBuffer.Clear / SparseSet.Clear
   ├─ UnitSet.Clear
   └─ SimFrameCollection.DisposeFrames()                        0x183789330
```

---

## 2. Création des conteneurs

### 2.1 Sparse set

**Prouvé** : `AbstractSparseSet(int,int,uint)` `0x183781C30`.

```text
AbstractSparseSet(maxValue, capacity, valueMask):
    if maxValue < 0: throw ArgumentOutOfRangeException("Max value must be positive", "maxValue")
    Capacity(@0x14) = capacity
    _version(@0x20) = 0
    Count(@0x10)    = 0
    MaxValue(@0x18) = maxValue
    ValueMask(@0x1C) = valueMask
```

- `AbstractSparseSet(maxValue)` → `(maxValue, maxValue+1, 0xFFFFFFFF)`.
- `SparseSet(maxValue, capacity, valueMask)` `0x183787BB0` → base puis
  `_dense = new uint[capacity]`, `_sparse = new int[maxValue+1]`.
- `NativeSparseSet(maxValue, capacity, valueMask)` `0x183787550` → base puis
  `_dense = new NativeArray<uint>(capacity)`,
  `_sparse = new NativeArray<int>(maxValue+1)`.
- `EntityIdSet(capacity, maxEntityId)` → `SparseSet(maxEntityId,
  capacity, EntityIdMask)`. Constantes : `2048`, `2560`, `0xFFFFF`.

### 2.2 Sparse data set

`SparseDataSet<T>(int maxValue)` → `_ids = new SparseSet(maxValue)`,
`_values = new T[maxValue+1]`.
`ComponentBuffer<T>(int capacity, int maxEntityId)` → `_ids = new
EntityIdSet(capacity, maxEntityId)`.

`NativeSparseDataSet<T>(NativeSparseSet idSet)` /
`(NativeSparseSet idSet, NativeArray<T> values)` /
`(NativeSparseSet idSet, NativeSlice<T> readOnlyValues)` — prouvés par 3 ctors
à `0x1821D7F90`, `0x1821D8030`, `0x1821D7FC0`.

### 2.3 Buffers de composants

`ComponentArrayBuffer<T>(rangeCapacity, allComponentValuesCapacity)` :

```text
_rangeBuffer         = new ComponentBuffer<Range>(rangeCapacity)      // @0x10
_allComponentValues  = new FixedCapacityArray<T>(allComponentValuesCapacity) // @0x18
_version             = 0                                              // @0x20
```

**Prouvé** : ctor `0x182C1D1C0` (`_dis_coll_cab2.u8.txt`).

### 2.4 Frame

`SimFrameCollection(frameCount, overwrite)` `0x183789170` :

```text
_frames = new RingBuffer<SimFrameComponentBuffers>(frameCount, overwrite)
RingBuffer._buffer = new SimFrameComponentBuffers[frameCount]
RingBuffer.WillOverwrite = overwrite
```

`Current` = `_frames._buffer[_frames._mostRecent]` (**prouvé** `0x183789110`).
`Previous` = `_buffer[(_mostRecent-1) mod capacity]` (**prouvé** `0x183789090`).
`Count` = `_frames.Count` (**prouvé** `0x1837892D0`).

---

## 3. Remplissage d'une frame

`SimFrameComponentBuffers.Update(bool isPerspectiveFlipped)` `0x18378B170` lit
le flatbuffer `SimFrame` (`_simFrame @0x30`) et appelle, dans l'ordre, une série
de méthodes `Update*Buffer()`. Chacune :

1. lit la table flatbuffer correspondante (`get_ArmyIds()`, `get_Types()`, …) ;
2. crée/ajuste le buffer cible ;
3. copie les entrées.

Séquence observée (**prouvé**, `0x18378B170` → `_collections_methods.txt`) :

```text
UpdateStateBuffer          <- get_States()
UpdateHealthBuffers        <- get_Health()
UpdatePositionBuffer       <- get_Positions()
UpdateRotationBuffer       <- get_Rotations()
UpdateAimingRotationBuffer <- get_AimingRotations()
UpdateVelocityBuffer       <- get_Velocities()
UpdateLabelBuffer          <- get_Labels()
UpdatePresentationLabelBuffer
UpdateArmyBuffer           <- get_ArmyIds()
UpdateTypeBuffer           <- get_Types()
UpdateTargetsBuffer        <- get_Targets()
UpdateActivationData       <- get_Activation()
UpdateSetupBuffers         <- get_SetupTimes()
UpdateSpatialClustersBuffer
UpdateHQDataBuffer         <- get_Hq()
UpdateTechInfoBuffer       <- get_TechInfos()
UpdateCommandsBuffer       <- get_Commands()  + get_Lookup()
UpdateAbilityChargesBuffer <- get_Charges()   + get_Lookup()
UpdateStatusEffectsBuffer  <- get_StatusEffects() + get_Lookup()
UpdateLoadCapacityBuffer
UpdateSelfDestructAuthorizationBuffer
UpdateArmyResourcesBuffer
UpdateResourceBuildingDataBuffer
UpdateHitByData            <- get_HitEvents()
UpdateInsufficienciesBuffer
UpdateBalanceOfPower
UpdateGameState
UpdateSimStatsBuffer
UpdateAttackCycleInfoBuffer
```

Chaque buffer a une **capacité fixe** (réservée par le constructeur) et une
méthode de remplissage dédiée. Les trois méthodes « par plage »
(`PopulatePrimitiveBuffer`, `PopulateVectorBuffer`, `PopulateQuaternionBuffer`)
copient un span d'entities + un tableau de valeurs :

- `PopulateVectorBuffer(NativeComponentBuffer<Vector3> dest, ReadOnlySpan<uint>
  entitySpan, int dataOffset, int dataLength, string bufferName)`
  (**prouvé** `0x18378CB90`) ;
- `PopulateQuaternionBuffer` `0x18378C7D0` ;
- `PopulatePrimitiveBuffer<T>` (générique ; adresse via `il2cpp.json` si besoin,
  cf. [`00_sources_et_preuves.md`](00_sources_et_preuves.md) §2.3).

`FlipPerspective(bool)` `0x18378BE90` : écrit `_isPerspectiveFlipped` (@0x28)
puis relance `UpdatePositionBuffer`, `UpdateVelocityBuffer`,
`UpdateRotationBuffer`, `UpdateAimingRotationBuffer` ; les `Populate*`
appliquent alors un `xorps` (masque de signe) sur les composantes
(**prouvé** `0x18378CB90`, branche `cmp byte [r14+0x28], 0`).

`GatherMetrics()` `0x18378BEE0` remplit un `SimFrameComponentBufferUsageMetrics`
(capacité utilisée / réservée / max rencontré par buffer).

---

## 4. Lecture à l'exécution

### 4.1 Par `Lookup` puis index

```text
found = _ids.Lookup(id, out int index)     // 0/1/2/3
if found == 3: value = _values[index]
```

Utilisé par : `SparseSet.GetIndex` (lève si != 3), `TryFindIndex`, `Contains`,
`Remove`, `UnitSet.get_Item`, `ComponentArrayBuffer` (toutes ses opérations),
`UnitSelectionSet.Add/Remove`.

### 4.2 Par `TryGet` / indexeur

- `SparseDataSet<T>.TryGetValue(id, out T)` → `false` si absent.
- `ComponentBuffer<T>` hérite de `SparseDataSet<T>` (`get_Item`, `TryGetValue`).
- `NativeSparseDataSet<T>.TryGet(id)` renvoie `Nullable<T>`.
- `ComponentArrayBuffer<T>.TryGetValue(id, out ReadOnlySpan<T>)`.

### 4.3 Par énumération

`SparseDataSet<T>.GetEnumerator` → `SlowEnumerator<T>` (contrôle `_version`).
`NativeSparseDataSet<T>.GetEnumerator` → `FastParallelArrayEnumerator<uint,T>`
(parcourt `_ids.Values` et `_valuesArray` en parallèle).
`ComponentArrayBuffer<T>.GetEnumerator` → `(id, ReadOnlyMemory<T>)`.

---

## 5. Sélection

```text
UnitSelectionSet.Add(entityId):
    type = frame.TypeBuffer[entityId]                 // IntKey<UnitType>
    cfg  = staticGameData.GetEntityConfig(type)
    _allUnits.Add(entityId)
    _subsetsByType[type].Add(entityId)
    _recomputeOverallLeader = true
```

`GetSelectionLeader()` (**prouvé** `0x183C63DF0`) :

```text
if _recomputeOverallLeader:
    leader = PickBestLeader()
    _allUnits.Leader = leader
    _backupLeader = leader
    _recomputeOverallLeader = false
if HasPosition(_allUnits.Leader): return _allUnits.Leader
if HasPosition(_backupLeader):    return _backupLeader
_backupLeader = PickBestLeader()
return _backupLeader
```

`PickBestLeader()` (**prouvé** `0x183C65CD0`) parcourt `_allUnits`, garde
l'unité de plus grand score (`EntityConfig +0x20`) parmi celles ayant une
position ; `0xFFFFFFFF` si aucune.

---

## 6. Reset et destruction

| Étape | Méthode | VA | Effet |
|---|---|---|---|
| vider un sparse set | `AbstractSparseSet.Clear` | `0x183782420` | `Count=0`, `_version++` |
| vider un sparse data set | `SparseDataSet<T>.Clear` | (générique) | `_values` réinitialisés + `_ids.Clear` |
| vider un `ComponentArrayBuffer` | `Clear` | `0x182C1D010` | `_rangeBuffer.Clear`, `_allComponentValues.Count=0`, `Array.Clear`, `_version++` |
| vider un `UnitSet` | `Clear` | `0x183C6C790` | `Array.Clear(_units)`, `_entityIds.Clear`, `_version++` |
| libérer une frame | `SimFrameComponentBuffers.Dispose` | `0x18378AE20` | libère les `NativeArray` |
| libérer la collection | `SimFrameCollection.DisposeFrames` | `0x183789330` | itère et dispose chaque frame |

`SimFrameCollection.TryPopFrame(out frame)` (**prouvé** `0x183789590`) :
si `_frames.Count == 0` → `frame = null`, `false` ; sinon `frame =
_frames.Pop()`, `true`.

---

## 7. Voir aussi

- [`03_dependances.md`](03_dependances.md) — le graphe de dépendances.
- [`services/10_simframe_buffers.md`](services/10_simframe_buffers.md) — détail des buffers.
- [`fonctions/04_component_buffers.md`](fonctions/04_component_buffers.md) — algorithmes.
