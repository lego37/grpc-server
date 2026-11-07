# 05 — Constructeurs, capacités et durée de vie

**Rôle** : comportement exact des constructeurs, des capacités par défaut et
de la libération.
**Niveau** : **prouvé**.

| Méthode | VA |
|---|---|
| `AbstractSparseSet(int)` | `0x183781C00` |
| `AbstractSparseSet(int,int,uint)` | `0x183781C30` |
| `SparseSet(int)` | `0x183787B80` |
| `SparseSet(int,int,uint)` | `0x183787BB0` |
| `NativeSparseSet(int)` | `0x183787520` |
| `NativeSparseSet(int,int,uint)` | `0x183787550` |
| `EntityIdSet()` / `(int)` / `(int,int)` | `0x1837863F0` / `0x183786410` / `0x183786420` |
| `NativeSparseDataSet<T>(...)` (×3) | `0x1821D7F90` / `0x1821D8030` / `0x1821D7FC0` |
| `ComponentArrayBuffer<T>(int,int)` | `0x182C1D1C0` |
| `SimFrameCollection(int,bool)` | `0x183789170` |
| `UnitSelectionSet(StaticGameData, IReadOnlySimFrameCollection)` | `0x183C63A70` |
| `NativeSparseSet.Dispose()` | `0x1837876B0` |
| `SimFrameComponentBuffers.Dispose()` | `0x18378AE20` |
| `SimFrameCollection.DisposeFrames()` | `0x183789330` |

---

## 1. Sparse set — base

```text
AbstractSparseSet(maxValue, capacity, valueMask):
    if maxValue < 0: throw ArgumentOutOfRangeException("Max value must be positive", "maxValue")
    Capacity(@0x14)  = capacity
    _version(@0x20)  = 0
    Count(@0x10)     = 0
    MaxValue(@0x18)  = maxValue
    ValueMask(@0x1C) = valueMask
```

- `AbstractSparseSet(maxValue)` → `(maxValue, maxValue+1, 0xFFFFFFFF)`.

## 2. `SparseSet`

```text
SparseSet(maxValue, capacity, valueMask):
    AbstractSparseSet(maxValue, capacity, valueMask)
    _dense  = new UInt32[capacity]        // @0x28
    _sparse = new Int32[maxValue + 1]     // @0x30

SparseSet(maxValue) → SparseSet(maxValue, maxValue+1, 0xFFFFFFFF)
```

## 3. `NativeSparseSet`

```text
NativeSparseSet(maxValue, capacity, valueMask):
    AbstractSparseSet(maxValue, capacity, valueMask)
    _dense  = new NativeArray<UInt32>(capacity, Clear)      // @0x28
    _sparse = new NativeArray<Int32>(maxValue + 1, Clear)   // @0x38

NativeSparseSet(maxValue) → (maxValue, maxValue+1, 0xFFFFFFFF)
```

## 4. `EntityIdSet`

```text
EntityIdSet()                     → (2048, 2560)
EntityIdSet(capacity)             → (capacity, 2560)
EntityIdSet(capacity, maxEntityId)→ SparseSet(maxEntityId, capacity, 0xFFFFF)
```

## 5. `SparseDataSet<T>` / `ComponentBuffer<T>`

```text
SparseDataSet<T>(maxValue):                 _ids = new SparseSet(maxValue) ; _values = new T[maxValue+1]
SparseDataSet<T>(maxValue, capacity):       _ids = new SparseSet(maxValue, capacity) ; _values = new T[maxValue+1]
SparseDataSet<T>(maxValue, capacity, mask): idem avec masque
SparseDataSet<T>(SparseSet idSet):          _ids = idSet ; _values = new T[idSet.MaxValue+1]

ComponentBuffer<T>(capacity)           → SparseDataSet<T>(capacity)
ComponentBuffer<T>(capacity, maxEntityId) → SparseDataSet<T>(maxEntityId, capacity)
```

## 6. `NativeSparseDataSet<T>`

```text
NativeSparseDataSet<T>(NativeSparseSet idSet)              // @0x1821D7F90
NativeSparseDataSet<T>(NativeSparseSet idSet, NativeArray<T> values)   // @0x1821D8030
NativeSparseDataSet<T>(NativeSparseSet idSet, NativeSlice<T> readOnly) // @0x1821D7FC0
```

Champs : `_valuesArray@0x10`, `_valuesSlice@0x20`, `_ids@0x30`, `_version@0x38`.

## 7. `ComponentArrayBuffer<T>`

```text
ComponentArrayBuffer<T>(rangeCapacity, allComponentValuesCapacity):
    _rangeBuffer        = new ComponentBuffer<Range>(rangeCapacity)
    _allComponentValues = new FixedCapacityArray<T>(allComponentValuesCapacity)
    _version            = 0
```

## 8. Capacités et constantes par défaut

| Constante | Valeur |
|---|---:|
| `EntityIdSet.DefaultCapacity` | 2048 |
| `EntityIdSet.DefaultMaxEntityId` | 2560 |
| `EntityIdSet.EntityIdMask` | `0xFFFFF` |
| `EntityIdSet.EntityVersionMask` | `0xFFF00000` |
| `EntityComponentBuffers.InvalidEntityId` | `0xFFFFFFFF` |
| `IndexSetCollection.InvalidSetId` | -1 |
| `IndexSetCollection.InitialSetId` | 0 |
| `PriorityQueue.Arity` | 4 |
| `PriorityQueue.Log2Arity` | 2 |
| `Pool.Init` défauts | `maxObjects=2147483647`, `defaultCapacity=2000`, `collectionCheck=false` |
| `ComponentLookup` (via `Rebuild`) | capacity `2048`, maxEntityId `2560`, mask `0xFFFFF` |

## 9. Durée de vie / libération

| Type | Libération |
|---|---|
| `NativeSparseSet` | `Dispose()` `0x1837876B0` |
| `NativeSparseDataSet<T>` | `Dispose()` (libère `_ids` et `_valuesArray`) |
| `SimFrameComponentBuffers` | `Dispose()` `0x18378AE20` (libère les `NativeArray`) |
| `SimFrameCollection` | `DisposeFrames()` `0x183789330` |
| types managés | GC |

---

## 10. Pièges

- `maxValue < 0` lève à la construction.
- `SparseSet(maxValue)` alloue `maxValue+1` dans `_sparse` : un `maxValue`
  énorme coûte cher.
- `EntityIdSet(capacity, maxEntityId)` : `capacity` = taille dense, `maxEntityId`
  = borne `_sparse`.
- `NativeSparseDataSet<T>.Add`/`Remove` lèvent si le buffer n'est pas
  « internally allocated » (utiliser `CreateMutable()`).
- `Dispose` non appelé = fuite (`NativeArray` non GC).

---

## 11. Preuves

| Fait | VA |
|---|---|
| `AbstractSparseSet` stores | `0x183781C30` |
| `SparseSet` allocations | `0x183787BB0` |
| `NativeSparseSet` allocations | `0x183787550` |
| `EntityIdSet` masque | `0x183786420` |
| `NativeSparseDataSet<T>` champs | `0x1821D7F90`/`0x1821D8030`/`0x1821D7FC0` |
| `SimFrameCollection` ctor | `0x183789170` |

**État** : complet.