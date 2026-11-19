# 01 — Cartographie de la stack

**Rôle** : inventaire complet des composants, bibliothèques, modules et types
impliqués par `Uncapped.Collections` et `Uncapped.Collections.ComponentBuffers`,
avec les champs et offsets prouvés.

**Niveau** : **prouvé** (signatures = dump managé ; offsets = dump managé ou
natif, précisé).

---

## 1. Vue d'ensemble (du plus bas au plus haut)

```text
[Unity]        NativeArray<T>, NativeSlice<T>, ReadOnly<T>, Array, Span<T>, Memory<T>
   │
[Uncapped.Collections]
   ├─ indexation entière         AbstractSparseSet (+ BitHelper, LookupResult, Enumerator)
   │                                SparseSet          (+ SparseSetCollisionException, DebugView)
   │                                NativeSparseSet    (+ NativeEntityIdSet, NativeSparseSetJobData)
   │                                EntityIdSet        (ids versionnés)
   │                                IReadOnlySparseSet, ISparseDataSet_Common, IReadOnlySet
   ├─ données indexées           SparseDataSet<T>   (+ SlowEnumerator, DebugView)
   │                                NativeSparseDataSet<T>
   │                                IReadOnlySparseDataSet, IReadOnlySparseDataSet_Common,
   │                                IReadOnlyNativeSparseDataSet
   ├─ génériques                 FixedCapacityArray<T> (+ FixedCapacityArrayView<T>)
   │                                RingBuffer<T>, Pool<T>, PriorityQueue<,> (+ DebugView)
   │                                OrderedDictionary<,> (+ Keys/ValuesCollection/Enumerator)
   │                                ImmutableList<T>, IndexSetCollection
   │                                FastParallelArrayEnumerator<T1,T2>, NativeSliceExtensions
   └─ sélection                  UnitSet (+ DebugView, Enumerator), IReadOnlyUnitSet
                                    UnitSelectionSet (+ LedUnitSet, Selected* , Enumerator),
                                    IReadOnlyUnitSelectionSet

[Uncapped.Collections.ComponentBuffers]
   ├─ par entité                 ComponentBuffer<T>      (= SparseDataSet<T> par entityId)
   │                                NativeComponentBuffer<T> (= NativeSparseDataSet<T>)
   │                                IReadOnlyComponentBuffer<T>
   ├─ par entité + tableau       ComponentArrayBuffer<T> (+ Enumerator, DebugView)
   │                                IReadOnlyComponentArrayBuffer<T>
   │                                ComponentBufferExtensions
   ├─ index inverse              ComponentLookup
   ├─ frame de simulation        SimFrameComponentBuffers (= IReadOnlySimFrameComponentBuffers)
   │                                SimFrameCollection (= IReadOnlySimFrameCollection)
   │                                SimFrameComponentBuffersExtensions
   │                                SimFrameComponentBufferUsageMetrics (+ BufferMetrics)
   │                                EntityComponentBuffers
   └─ données                    HitByEventData, StatusEffectData, SelfDestructAuthorizationData
```

---

## 2. `Uncapped.Collections` — les 56 types

### 2.1 Famille sparse (indexation)

| Type | Genre | Fichier | Rôle |
|---|---|---|---|
| `AbstractSparseSet` | class abstraite | `AbstractSparseSet.cs` | base : `maxValue`, `capacity`, `valueMask`, `Lookup`, `Add`, `Remove`, opérations d'ensembles |
| `BitHelper` | class (nested) | `AbstractSparseSet.cs` | vecteur de bits pour `CheckUniqueAndMissingElements` |
| `LookupResult` | enum (nested) | `AbstractSparseSet.cs` | `NotFound=0`, `OutOfRange=1`, `Collision=2`, `Found=3` |
| `Enumerator` | struct (nested) | `AbstractSparseSet.cs` | itérateur sur `Values` |
| `SparseSet` | class | `SparseSet.cs` | sparse set managé (`_dense uint[]`, `_sparse int[]`) |
| `SparseSetCollisionException` | class | `SparseSetCollisionException.cs` | collision de valeur masquée |
| `SparseSetDebugView` | class | ``SparseSetDebugView`1.cs`` | proxy du débogueur |
| `NativeSparseSet` | class | `NativeSparseSet.cs` | sparse set non managé (`NativeArray`) |
| `NativeEntityIdSet` | class | `NativeEntityIdSet.cs` | `NativeSparseSet` pour entityIds |
| `NativeSparseSetJobData` | struct | ``NativeSparseSetJobData`1.cs`` | vue job (`ReadOnly<int> _sparse`, `NativeSlice<T> _data`) |
| `EntityIdSet` | class | `EntityIdSet.cs` | ids versionnés (20 bits id / 12 bits version) |
| `EntityIdSetDebugView` | class | `EntityIdSetDebugView.cs` | affiche `id`, version |
| `IReadOnlySparseSet` | interface | `IReadOnlySparseSet.cs` | lecture : `Values`, `GetIndex`, `TryFindIndex`, `ValueMask` |
| `IReadOnlySet` | interface | ``IReadOnlySet`1.cs`` | contrat ensembliste |
| `ISparseDataSet_Common` | interface | ``ISparseDataSet_Common`1.cs`` | `Add`, `Remove`, `Clear` |
| `NativeSliceExtensions` | static class | `NativeSliceExtensions.cs` | `CopyFrom`/`CopyTo` `NativeSlice ↔ NativeArray` |

### 2.2 Famille sparse data (id → valeur)

| Type | Genre | Fichier | Rôle |
|---|---|---|---|
| `SparseDataSet` | class | ``SparseDataSet`1.cs`` | `_values T[]` + `_ids SparseSet` |
| `SlowEnumerator` | struct (nested) | ``SparseDataSet`1.cs`` | énumère `(id, value)` avec contrôle de version |
| `SparseDataSetDebugView` | class | ``SparseDataSetDebugView`1.cs`` | affiche les paires |
| `NativeSparseDataSet` | class | ``NativeSparseDataSet`1.cs`` | `_valuesArray NativeArray<T>` + `_ids NativeSparseSet` |
| `IReadOnlySparseDataSet` | interface | ``IReadOnlySparseDataSet`1.cs`` | `Values`, `TryGetValue` |
| `IReadOnlySparseDataSet_Common` | interface | ``IReadOnlySparseDataSet_Common`1.cs`` | `IdSet`, `Item`, `Contains`, `CopyTo` |
| `IReadOnlyNativeSparseDataSet` | interface | ``IReadOnlyNativeSparseDataSet`1.cs`` | `Values` (`NativeSlice`), `MarshallForJob`, `CopyTo` |

### 2.3 Génériques divers

| Type | Genre | Fichier | Rôle |
|---|---|---|---|
| `FixedCapacityArray` | class | ``FixedCapacityArray`1.cs`` | tableau de capacité fixe (`_data T[]`, `Count`) |
| `FixedCapacityArrayView` | class | ``FixedCapacityArrayView`1.cs`` | proxy `View` pour le débogueur |
| `ImmutableList` | class | ``ImmutableList`1.cs`` | vue `IReadOnlyList<T>` sur une `List<T>` |
| `IndexSetCollection` | class | `IndexSetCollection.cs` | ensemble d'ensembles indexés (`_indexSetStorage`) |
| `OrderedDictionary` | class | ``OrderedDictionary`2.cs`` | dictionnaire avec ordre d'insertion |
| `KeysCollection` | class (nested) | ``OrderedDictionary`2.cs`` | vue `ICollection<TKey>` |
| `ValuesCollection` | class (nested) | ``OrderedDictionary`2.cs`` | vue `ICollection<TValue>` |
| `Enumerator` (×2) | struct (nested) | ``OrderedDictionary`2.cs`` | itérateurs clé/valeur |
| `Pool` | class abstraite | ``Pool`1.cs`` | pool d'objets (`_availableObjects Stack<T>`, `_createdObjectTracker`) |
| `PriorityQueue` | class | ``PriorityQueue`2.cs`` | tas 4-aire (`Arity=4`, `Log2Arity=2`) |
| `UnorderedItemsCollection` | class (nested) | ``PriorityQueue`2.cs`` | vue non ordonnée |
| `Enumerator` | struct (nested) | ``PriorityQueue`2.cs`` | itérateur |
| `PriorityQueueDebugView` | class | ``PriorityQueueDebugView`2.cs`` | proxy du débogueur |
| `RingBuffer` | class | ``RingBuffer`1.cs`` | tampon circulaire |
| `FastParallelArrayEnumerator` | struct | ``FastParallelArrayEnumerator`2.cs`` | énumère 2 spans en parallèle |

### 2.4 Sélection

| Type | Genre | Fichier | Rôle |
|---|---|---|---|
| `UnitSet` | class | `UnitSet.cs` | ensemble d'`Unit` indexé par entityId |
| `UnitSetDebugView` | class | `UnitSetDebugView.cs` | proxy du débogueur |
| `Enumerator` | struct (nested) | `UnitSet.cs` | itérateur |
| `IReadOnlyUnitSet` | interface | `IReadOnlyUnitSet.cs` | `AsSpan`, `EntityIds`, `TryGet` |
| `UnitSelectionSet` | class | `UnitSelectionSet.cs` | sélection riche (sous-ensembles par type, leader) |
| `LedUnitSet` | class (nested) | `UnitSelectionSet.cs` | `LedUnitSet` = `EntityIdSet` + `Leader` |
| `SelectedEntitiesOfType` | struct (nested) | `UnitSelectionSet.cs` | vue « unités d'un type » |
| `SelectedEntitiesOfTypeEnumerator` | struct (nested) | `UnitSelectionSet.cs` | itérateur |
| `SelectedEntitiesWithAbility` | struct (nested) | `UnitSelectionSet.cs` | vue « unités ayant une aptitude » |
| `SelectedEntitiesWithAbilityEnumerator` | struct (nested) | `UnitSelectionSet.cs` | itérateur |
| `SelectedUnitTypeAndAbilities` | struct (nested) | `UnitSelectionSet.cs` | vue `(type, abilityId)` |
| `SelectedUnitTypes` | struct (nested) | `UnitSelectionSet.cs` | vue « types présents » |
| `SelectedUnitTypesEnumerator` | struct (nested) | `UnitSelectionSet.cs` | itérateur |
| `SelectedUnitTypesAndAbilitiesEnumerator` | struct (nested) | `UnitSelectionSet.cs` | itérateur |
| `IReadOnlyUnitSelectionSet` | interface | `IReadOnlyUnitSelectionSet.cs` | `GetUnitsOfType`, `GetSelectionLeader` |

---

## 3. `Uncapped.Collections.ComponentBuffers` — les 21 types

| Type | Genre | Fichier | Rôle |
|---|---|---|---|
| `ComponentBuffer` | class | ``ComponentBuffer`1.cs`` | `SparseDataSet<T>` indexé par entityId |
| `ComponentBufferDebugView` | class | ``ComponentBufferDebugView`1.cs`` | proxy du débogueur |
| `IReadOnlyComponentBuffer` | interface | ``IReadOnlyComponentBuffer`1.cs`` | `IReadOnlySparseDataSet<T>` typé composant |
| `ComponentBufferExtensions` | static class | `ComponentBufferExtensions.cs` | `Fill_Unchecked(ComponentBuffer<Range>, ArrayRange, string)` |
| `ComponentArrayBuffer` | class | ``ComponentArrayBuffer`1.cs`` | id → plusieurs valeurs (via `ComponentBuffer<Range>`) |
| `Enumerator` | struct (nested) | ``ComponentArrayBuffer`1.cs`` | itérateur `(id, ReadOnlyMemory<T>)` |
| `ComponentArrayBufferDebugView` | class | ``ComponentArrayBufferDebugView`1.cs`` | proxy du débogueur |
| `IReadOnlyComponentArrayBuffer` | interface | ``IReadOnlyComponentArrayBuffer`1.cs`` | `Ids`, `IdSet`, `Item`, `Values` |
| `NativeComponentBuffer` | class | ``NativeComponentBuffer`1.cs`` | `NativeSparseDataSet<T>` + `CreateMutable/ReadOnly` |
| `ComponentLookup` | class | `ComponentLookup.cs` | index inverse valeur → `EntityIdSet` |
| `SimFrameComponentBuffers` | class | `SimFrameComponentBuffers.cs` | les 30+ buffers d'une frame |
| `IReadOnlySimFrameComponentBuffers` | interface | `IReadOnlySimFrameComponentBuffers.cs` | accès lecture seule |
| `SimFrameComponentBuffersExtensions` | static class | `SimFrameComponentBuffersExtensions.cs` | helpers (`GetHeadQuartersId`, `TryGetEntityStatus`, …) |
| `SimFrameCollection` | class | `SimFrameCollection.cs` | `RingBuffer<SimFrameComponentBuffers>` |
| `IReadOnlySimFrameCollection` | interface | `IReadOnlySimFrameCollection.cs` | `Current`, `Previous` |
| `SimFrameComponentBufferUsageMetrics` | class | `SimFrameComponentBufferUsageMetrics.cs` | métriques d'occupation |
| `BufferMetrics` | class (nested) | `SimFrameComponentBufferUsageMetrics.cs` | métriques d'un buffer |
| `EntityComponentBuffers` | class | `EntityComponentBuffers.cs` | vue « une entité sur 2 frames » |
| `HitByEventData` | struct | `HitByEventData.cs` | événement d'impact |
| `StatusEffectData` | struct | `StatusEffectData.cs` | état d'un statut |
| `SelfDestructAuthorizationData` | struct | `SelfDestructAuthorizationData.cs` | autorisation d'auto-destruction |

---

## 4. Champs et offsets prouvés

### 4.1 `AbstractSparseSet` (base)

Prouvé par le ctor `0x183781C30` (`_dis_coll_misc3.u8.txt`).

| Offset | Champ | Type |
|---:|---|---|
| `+0x10` | `<Count>` | `int` |
| `+0x14` | `<Capacity>` | `int` |
| `+0x18` | `<MaxValue>` | `int` |
| `+0x1C` | `<ValueMask>` | `uint` (readonly) |
| `+0x20` | `_version` | `int` |

### 4.2 `SparseSet` (dérive de `AbstractSparseSet`)

Prouvé par le ctor `0x183787BB0` et `Lookup` `0x1837884C0`.

| Offset | Champ | Type |
|---:|---|---|
| `+0x28` | `_dense` | `UInt32[]` (les valeurs) |
| `+0x30` | `_sparse` | `Int32[]` (index ou -1) |

### 4.3 `NativeSparseSet` (dérive de `AbstractSparseSet`)

Prouvé par le ctor `0x183787550` et `Lookup` `0x183787770`.

| Offset | Champ | Type |
|---:|---|---|
| `+0x28` | `_dense` | `NativeArray<UInt32>` (buffer `+0x28`, length `+0x30`) |
| `+0x38` | `_sparse` | `NativeArray<Int32>` (buffer `+0x38`, length `+0x40`) |

### 4.4 `EntityIdSet` (dérive de `SparseSet`)

| Offset | Champ | Type |
|---:|---|---|
| (hérités) | `_dense`, `_sparse`, `Count`, `Capacity`, `MaxValue`, `ValueMask`, `_version` | — |

Constantes : `DefaultCapacity = 2048`, `DefaultMaxEntityId = 2560`,
`EntityIdMask = 1048575` (`0xFFFFF`), `EntityVersionMask = 4293918720`
(`0xFFF00000`).

### 4.5 `SparseDataSet<T>`

Prouvé par `ComponentBuffer<Range>.Fill_Unchecked` (`0x183788600`) et
`UnitSet` (même disposition).

| Offset | Champ | Type |
|---:|---|---|
| `+0x10` | `_values` | `T[]` |
| `+0x18` | `_ids` | `SparseSet` |
| `+0x20` | `_version` | `int` |

### 4.6 `NativeSparseDataSet<T>`

Prouvé par les ctors `0x1821D7F90` / `0x1821D8030` / `0x1821D7FC0` et par
`Add`/`Remove`/`Clear` de l'instanciation concrète.

| Offset | Champ | Type |
|---:|---|---|
| `+0x10` | `_valuesArray` | `NativeArray<T>` (buffer `+0x10`, length `+0x18`) |
| `+0x20` | `_valuesSlice` | `NativeSlice<T>` (buffer `+0x20`, stride `+0x28`, length `+0x2C`) |
| `+0x30` | `_ids` | `NativeSparseSet` |
| `+0x38` | `_version` | `int` |

### 4.7 `ComponentBuffer<T>` (= `SparseDataSet<T>`)

Identique à `SparseDataSet<T>` ; aucun champ additionnel.

### 4.8 `ComponentArrayBuffer<T>`

Prouvé par `0x182C1C3B0`, `0x182C1CCD0`, `0x182C1D010`, ctor `0x182C1D1C0`.

| Offset | Champ | Type |
|---:|---|---|
| `+0x10` | `_rangeBuffer` | `ComponentBuffer<Range>` |
| `+0x18` | `_allComponentValues` | `FixedCapacityArray<T>` |
| `+0x20` | `_version` | `int` |

### 4.9 `FixedCapacityArray<T>`

| Offset | Champ | Type |
|---:|---|---|
| `+0x10` | `<Count>` | `int` |
| `+0x18` | `_data` | `T[]` (`Capacity == _data.Length`) |

### 4.10 `RingBuffer<T>`

Prouvé par `Pop` (`0x1804CB580`) et le ctor de `SimFrameCollection` (`0x183789170`).

| Offset | Champ | Type |
|---:|---|---|
| `+0x10` | `_head` | `int` |
| `+0x14` | `_tail` | `int` |
| `+0x18` | `_mostRecent` | `int` |
| `+0x20` | `_buffer` | `T[]` |
| `+0x28` | `<Count>` | `int` |
| `+0x2C` | `<WillOverwrite>` | `bool` (readonly) |

### 4.11 `ComponentLookup`

| Offset | Champ | Type |
|---:|---|---|
| `+0x10` | `_entitiesByValue` | `EntityIdSet[]` (taille `maxValue+1`) |
| `+0x18` | `_componentBuffer` | `IReadOnlyComponentBuffer<UInt32>` |

### 4.12 `SimFrameCollection`

| Offset | Champ | Type |
|---:|---|---|
| `+0x10` | `_frames` | `RingBuffer<SimFrameComponentBuffers>` |

### 4.13 `SimFrameComponentBuffers` (dérive de `FlatBufferByteBuffer`)

Prouvé par le dump managé + `Update` (`0x18378B170`).

| Offset | Champ | Type |
|---:|---|---|
| `+0x28` | `_isPerspectiveFlipped` | `bool` |
| `+0x30` | `_simFrame` | `SimFrame` (flatbuffer) |
| `+0x40` | `<FrameNumber>` | `int` |
| `+0x44` | `<LocalArmyId>` | `uint` |
| `+0x48` | `<LocalAllianceId>` | `uint` |
| `+0x50` | `<ArmyBuffer>` | `NativeComponentBuffer<UInt32>` |
| `+0x58` | `<TypeBuffer>` | `NativeComponentBuffer<UInt32>` |
| `+0x60` | `<StateBuffer>` | `NativeComponentBuffer<EntityState>` |
| `+0x68` | `<HealthBuffer>` | `ComponentBuffer<ValueTuple<int,int>>` |
| `+0x70` | `<TargetsBuffer>` | `NativeComponentBuffer<UInt32>` |
| `+0x78` | `<PositionBuffer>` | `NativeComponentBuffer<Vector3>` |
| `+0x80` | `<RotationBuffer>` | `NativeComponentBuffer<Quaternion>` |
| `+0x88` | `<AimingRotationBuffer>` | `NativeComponentBuffer<Quaternion>` |
| `+0x90` | `<VelocityBuffer>` | `NativeComponentBuffer<Vector3>` |
| `+0x98` | `<LabelBuffer>` | `NativeComponentBuffer<CachedLabelSet<UnitLabelType>>` |
| `+0xA0` | `<ActivationDataBuffer>` | `NativeComponentBuffer<Single>` |
| `+0xA8` | `<HQDataBuffer>` | `ComponentBuffer<HQData>` |
| `+0xB0` | `<TechInfoBuffer>` | `ComponentBuffer<TechInfo>` |
| `+0xB8` | `<CommandsBuffer>` | `ComponentArrayBuffer<SimCommand>` |
| `+0xC0` | `<AbilityChargesBuffer>` | `ComponentArrayBuffer<SimAbilityCharge>` |
| `+0xC8` | `<StatusEffectsBuffer>` | `ComponentArrayBuffer<StatusEffectData>` |
| `+0xD0` | `<LoadCapacityBuffer>` | `ComponentBuffer<LoadCapacity>` |
| `+0xD8` | `_hitByData` | `FixedCapacityArray<HitByEventData>` |
| `+0xE0` | `<BalanceOfPower>` | `BalanceOfPower` |
| `+0xF0` | `<ArmyResourcesBuffer>` | `SparseDataSet<ArmyResources>` |
| `+0xF8` | `<ResourceBuildingBuffer>` | `ComponentBuffer<ResourceBuildingData>` |
| `+0x100` | `<GameState>` | `GameState` |
| `+0x110` | `_insufficiencies` | `FixedCapacityArray<Insufficiency>` |
| `+0x118` | `<SelfDestructAuthorizationBuffer>` | `ComponentBuffer<SelfDestructAuthorizationData>` |
| `+0x120` | `<PresentationLabelBuffer>` | `NativeComponentBuffer<CachedLabelSet<SimPresentationLabelType>>` |
| `+0x128` | `<SimStats>` | `SimStats` |
| `+0x130` | `<SetupElapsedTimeBuffer>` | `NativeComponentBuffer<Single>` |
| `+0x138` | `<SpatialClustersBuffer>` | `NativeComponentBuffer<UInt32>` |
| `+0x140` | `<AttackCycleInfoBuffer>` | `ComponentBuffer<AttackCycleInfo>` |

### 4.14 `UnitSet`

Prouvé par `Add` (`0x183C6C280`) et `Remove` (`0x183C6C550`).

| Offset | Champ | Type |
|---:|---|---|
| `+0x10` | `_units` | `Unit[]` |
| `+0x18` | `_entityIds` | `EntityIdSet` |
| `+0x20` | `_version` | `int` |

### 4.15 `UnitSelectionSet`

Prouvé par le dump managé (offsets fournis) + `get_SelectionLeader` (`0x183C63DF0`).

| Offset | Champ | Type |
|---:|---|---|
| `+0x10` | `_recomputeOverallLeader` | `bool` |
| `+0x18` | `_allUnits` | `LedUnitSet` |
| `+0x20` | `_subsetsByType` | `Dictionary<IntKey<UnitType>, LedUnitSet>` |
| `+0x28` | `_localSpatialClusterBuffer` | `ComponentBuffer<UInt32>` |
| `+0x30` | `_localSpatialClusterLookup` | `ComponentLookup` |
| `+0x38` | `_backupLeader` | `uint` |
| `+0x40` | `_staticGameData` | `StaticGameData` |
| `+0x48` | `_simFrames` | `IReadOnlySimFrameCollection` |
| `+0x50` | `_typeResolvableCount` | `int` |
| `+0x54` | `_lastFrameCountRecalculated` | `int` |
| `+0x58` | `<OnlyHQSelected>` | `bool` |

### 4.16 `LedUnitSet` (nested dans `UnitSelectionSet`)

| Offset | Champ | Type |
|---:|---|---|
| `+0x10` | `<Entities>` | `EntityIdSet` |
| `+0x18` | `<Leader>` | `uint` |
| `+0x1C` | `_lastKnownLeaderId` | `uint` |

### 4.17 `EntityComponentBuffers`

| Offset | Champ | Type |
|---:|---|---|
| `+0x10` | `<EntityId>` | `uint` |
| `+0x18` | `_lastFrameBuffers` | `IReadOnlySimFrameComponentBuffers` |
| `+0x20` | `_currentFrameBuffers` | `IReadOnlySimFrameComponentBuffers` |

### 4.18 Structures de données de buffer

| Struct | Offset | Champ | Type |
|---|---:|---|---|
| `HitByEventData` | `+0x00` | `VictimId` | `uint` |
| | `+0x04` | `HitById` | `uint` |
| | `+0x08` | `SourceType` | `uint` |
| | `+0x0C` | `AbilityId` | `uint` |
| | `+0x10` | `IsProjectileHit` | `bool` |
| | `+0x11` | `IsSplashHit` | `bool` |
| `StatusEffectData` | `+0x00` | `StatusId` | `uint` |
| | `+0x04` | `Progress` | `float` |
| `SelfDestructAuthorizationData` | `+0x00` | `SelfDestructAuthTimeLeft` | `float` |
| | `+0x04` | `Denied` | `bool` |

---

## 5. Modules et bibliothèques amont

| Module | Usage | Où |
|---|---|---|
| `Unity.Collections` | `NativeArray<T>`, `NativeSlice<T>`, `ReadOnly<T>` | `NativeSparseSet`, `NativeSparseDataSet<T>`, `NativeComponentBuffer<T>` |
| `Unity.Jobs` | `NativeSparseSetJobData<T>` (`MarshallForJob`) | jobs systèmes (`../systems/06_jobs`) |
| `System` | `Array`, `Span<T>`, `Memory<T>`, `Range`, `ValueTuple` | toutes les collections |
| `Uncapped.Flatbuffers` | lecture de la frame (`SimFrame`, `EntityIntBuffer`, …) | `SimFrameComponentBuffers` |
| `Uncapped` (`Unit`, `EntityConfig`, `StaticGameData`, `AbilityGroup`, `IntKey<UnitType>`) | sélection et résolution de type | `UnitSet`, `UnitSelectionSet` |
| `Uncapped` (`SimCommand`, `HQData`, `TechInfo`, …) | types de composants | buffers de frame |

---

## 6. Données lues/écrites

| Direction | Donnée | Producteur | Consommateur |
|---|---|---|---|
| entrée | frame flatbuffer (`SimFrame`) | `Simulation` (natif) | `SimFrameComponentBuffers.Update` |
| interne | `_values`/`_dense`/`_sparse` | `Add`/`Remove`/`Fill` | `get_Item`, `TryGet`, `Lookup` |
| interne | `EntityIdSet` (ids versionnés) | `EntityIdSet.CreateVersionedId` | `UnitSet`, `UnitSelectionSet`, `ComponentLookup` |
| sortie | buffers de frame (lecture seule) | `SimFrameComponentBuffers` | systèmes (`../systems/`), UI, VFX |

---

## 7. Voir aussi

- [`services/README.md`](services/README.md) — 14 fiches de détail par service.
- [`02_flux_execution.md`](02_flux_execution.md) — comment tout s'enchaîne.
- [`03_dependances.md`](03_dependances.md) — qui dépend de qui.
