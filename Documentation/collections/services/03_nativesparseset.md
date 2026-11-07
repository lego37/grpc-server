# 03 — `NativeSparseSet` (+ `NativeEntityIdSet`, `NativeSparseSetJobData`, `IReadOnlyNativeSparseDataSet`, `NativeSliceExtensions`)

**Identité** : `Uncapped.Collections.NativeSparseSet`, `RGame.Collections`,
`DiffableCs/RGame.Collections/Uncapped/Collections/NativeSparseSet.cs`.
**Niveau** : **prouvé**.

**Adresses** : ctor `NativeSparseSet(Int32)` `0x183787520`,
`NativeSparseSet(Int32,Int32,UInt32)` `0x183787550`, `Dispose` `0x1837876B0`,
`AddUnchecked` `0x183787710`, `RemoveUnchecked` `0x183787740`,
`Fill_Unchecked(ReadOnlySpan<UInt32>)` `0x1837877C0`,
`Lookup` `0x183787770`.

**État** : **complet**.

---

## 1. Rôle et frontière

`NativeSparseSet` matérialise l'index sparse **en mémoire non managée Unity**
(`NativeArray<T>`), ce qui le rend compatible jobs/Burst et évite le coût GC.
C'est l'implémentation utilisée par les buffers de frame
(`NativeComponentBuffer<T>` → `NativeSparseDataSet<T>` → `NativeSparseSet`).

Il **possède** : `_dense` (`NativeArray<UInt32>`), `_sparse`
(`NativeArray<Int32>`), `ValuesAsSlice` (`NativeSlice<UInt32>`).
Il **ne possède pas** : les valeurs (c'est `NativeSparseDataSet<T>`), ni la
libération (`Dispose` doit être appelé).

`NativeEntityIdSet` = `NativeSparseSet` avec la **sémantique entityId** (mêmes
paramètres par défaut que `EntityIdSet`). `NativeSparseSetJobData<T>` est la vue
**job** (`ReadOnly<int> _sparse`, `NativeSlice<UInt32> _dense`,
`NativeSlice<T> _data`, `_valueMask`).

`IReadOnlyNativeSparseDataSet<T>` est l'interface lecture
(`Values : NativeSlice<T>`, `CopyTo`, `MarshallForJob`, `TryGet`).
`NativeSliceExtensions` fournit `CopyFrom`/`CopyTo` entre `NativeSlice<T>` et
`NativeArray<T>`.

---

## 2. Cartographie

| Offset | Champ | Type | Source |
|---:|---|---|---|
| `+0x10..+0x20` | (hérités `AbstractSparseSet`) | — | prouvé |
| `+0x28` | `_dense` | `NativeArray<UInt32>` (buffer `+0x28`, length `+0x30`) | ctor `0x183787550` |
| `+0x38` | `_sparse` | `NativeArray<Int32>` (buffer `+0x38`, length `+0x40`) | ctor `0x183787550` |

`NativeSparseSetJobData<T>` (struct) :

| Offset | Champ | Type |
|---:|---|---|
| `+0x00` | `_sparse` | `ReadOnly<Int32>` |
| `+0x00` | `_dense` | `NativeSlice<UInt32>` |
| `+0x00` | `_valueMask` | `uint` |
| `+0x00` | `_data` | `NativeSlice<T>` |

> Les offsets de la struct ne sont pas fournis par le dump managé (générique) ;
> l'ordre des champs est celui du source. `ResolveIndex(item, out index)` y
> rejoue `Lookup` en lecture seule.

---

## 3. Flux d'exécution

### 3.1 Constructeur — prouvé `0x183787550`

```text
NativeSparseSet(maxValue, capacity, valueMask):
    AbstractSparseSet(maxValue, capacity, valueMask)
    _dense  = new NativeArray<UInt32>(capacity, ...)     // Allocate ReadyToUse puis MemClear
    _sparse = new NativeArray<Int32>(maxValue + 1, ...)
```

### 3.2 `Lookup` — prouvé `0x183787770`

```text
index = -1
sparseIndex = item & ValueMask                       // [rcx+0x1c]
if sparseIndex >= _sparse.Length: return OutOfRange   // _sparse length @+0x40
denseIndex = _sparse[sparseIndex]                     // buffer @+0x38
index = denseIndex
if denseIndex < 0 || denseIndex >= Count: return NotFound
if _dense[denseIndex] == item: return Found           // buffer @+0x28
return Collision
```

### 3.3 `AddUnchecked` / `RemoveUnchecked` — `0x183787710` / `0x183787740`

Identiques aux versions managées, mais sur `_dense.m_Buffer` (`+0x28`) et
`_sparse.m_Buffer` (`+0x38`), avec `Count++` (`+0x10`) et `_version++`
(`+0x20`).

### 3.4 `Fill_Unchecked(ReadOnlySpan<uint>)` — prouvé `0x1837877C0`

```text
_version++
Count = 0
copie du span dans _dense
for i in 0..n-1:
    _sparse[span[i] & ValueMask] = i
Count = n
```

### 3.5 `Dispose` — `0x1837876B0`

Libère `_dense` et `_sparse` (`NativeArray.Dispose`). À appeler une seule fois.

---

## 4. Dépendances

`Unity.Collections` (`NativeArray`, `NativeSlice`, `ReadOnly`), `Unity.Jobs`
(indirect via `MarshallForJob`), `AbstractSparseSet` (héritage).
`NativeSliceExtensions` pour les copies slice ↔ array.

---

## 5. Points d'entrée

| Objectif | Point |
|---|---|
| set non managé | `NativeSparseSet(maxValue[, capacity, valueMask])` |
| set d'entityIds | `NativeEntityIdSet` |
| vue job | `NativeSparseDataSet<T>.MarshallForJob()` |
| libérer | `Dispose()` |
| copier | `NativeSliceExtensions.CopyFrom/CopyTo` |

---

## 6. Contraintes

- `Dispose` **obligatoire** (fuite sinon).
- Le champ length d'un `NativeArray` est à `+0x08` (buffer à `+0x00`) : dans
  `_dense` (`+0x28`), le buffer est à `+0x28` et la longueur à `+0x30` ; dans
  `_sparse` (`+0x38`), buffer `+0x38`, longueur `+0x40`.
- La vue job est `ReadOnly` : elle n'expose ni `Add` ni `Remove`.
- Pas de GC : les valeurs d'un `NativeSparseDataSet<T>` doivent aussi être
  libérées (via le `_valuesArray`).

---

## 7. Exemples techniques

```csharp
// construction + libération
var ids = new NativeEntityIdSet(capacity: 2048, maxEntityId: 2560);
try
{
    var native = new NativeSparseDataSet<Vector3>(ids);
    native.Add(entityId, pos);
    if (native.TryGet(entityId, out Vector3 p)) { /* ... */ }

    // vue job (lecture seule)
    NativeSparseSetJobData<Vector3> job = native.MarshallForJob();
}
finally
{
    ids.Dispose();
}
```

---

## 8. Recettes

**Observer** : `python -u il2cpp_disasm.py 0x183787550 0x183787770 0x183787710 0x1837876B0`.

**Vérifier une frame** : `NativeSparseDataSet<Quaternion>` ctors à
`0x21d7f90`/`0x21d8030`/`0x21d7fc0`.

---

## 9. Preuves et état

| Affirmation | Niveau | Preuve |
|---|---|---|
| `_dense@0x28`, `_sparse@0x38` (NativeArray) | prouvé | ctor `0x183787550`, `Lookup` `0x183787770` |
| `AddUnchecked`/`RemoveUnchecked` | prouvé | `0x183787710`, `0x183787740` |
| `Dispose` | prouvé | `0x1837876B0` |
| `Fill_Unchecked` | prouvé | `0x1837877C0` |
| `NativeSparseSetJobData<T>` (champs) | prouvé | dump managé + `MarshallForJob` |
| `NativeSliceExtensions` | prouvé | dump managé |

**État** : complet.
