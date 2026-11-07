# 06 — `NativeSparseDataSet<T>` (+ `SlowEnumerator<T>`)

**Identité** : `Uncapped.Collections.NativeSparseDataSet<T>`, `RGame.Collections`,
`DiffableCs/RGame.Collections/Uncapped/Collections/NativeSparseDataSet`1.cs`.
**Niveau** : **prouvé (structure)**.

**Adresses** : ctors `0x1821D7F90` (`NativeSparseSet`),
`0x1821D8030` (`NativeSparseSet`, `NativeArray<T>`),
`0x1821D7FC0` (`NativeSparseSet`, `NativeSlice<T>`).
`NativeComponentBuffer<T>` en dérive.

**État** : **complet**.

---

## 1. Rôle et frontière

`NativeSparseDataSet<T>` est l'équivalent non managé de `SparseDataSet<T>` :
`_valuesArray NativeArray<T>` + `_ids NativeSparseSet`. Il est exposé en
lecture par `IReadOnlyNativeSparseDataSet<T>` (`Values : NativeSlice<T>`,
`CopyTo`, `MarshallForJob`, `TryGet`).

Il **possède** : `_valuesArray`, `_valuesSlice`, `_ids`, `_version`.
Il **ne possède pas** : la libération (via `Dispose`), ni la mutation sûre
(`NativeComponentBuffer<T>.CreateReadOnly` pour les jobs).

`SlowEnumerator<T>` (struct nested) énumère `(uint,T)` avec contrôle de version.

---

## 2. Cartographie

| Offset | Champ | Type | Source |
|---:|---|---|---|
| `+0x10` | `_valuesArray` | `NativeArray<T>` (buffer `+0x10`, length `+0x18`) | ctor `0x1821D8030` |
| `+0x20` | `_valuesSlice` | `NativeSlice<T>` (buffer `+0x20`, stride `+0x28`, length `+0x2C`) | ctors `0x1821D7FC0`/`0x1821D8030` |
| `+0x30` | `_ids` | `NativeSparseSet` | ctors |
| `+0x38` | `_version` | `int` | ctors |

> Les offsets sont **prouvés** par les trois constructeurs et par
> `Add`/`AddUnchecked`/`Remove`/`Clear` de l'instanciation concrète
> (`_ids @0x30`, `_valuesArray @0x10`, `_version @0x38`).

`NativeComponentBuffer<T>` (`ComponentBuffers/NativeComponentBuffer`1.cs`) en
dérive et ajoute `CreateMutable()` / `CreateReadOnly()`, qui construisent les
deux vues (l'une mutable, l'autre `ReadOnly` pour les jobs).

---

## 3. Flux d'exécution

### 3.1 Constructeurs — prouvés

```text
NativeSparseDataSet<T>(NativeSparseSet idSet)
    : _ids = idSet ; _valuesArray = default ; _valuesSlice = default

NativeSparseDataSet<T>(NativeSparseSet idSet, NativeArray<T> values)
    : _ids = idSet ; _valuesArray = values ; _valuesSlice = new NativeSlice<T>(values)

NativeSparseDataSet<T>(NativeSparseSet idSet, NativeSlice<T> readOnlyValues)
    : _ids = idSet ; _valuesSlice = readOnlyValues
```

### 3.2 Opérations

| Méthode | Effet |
|---|---|
| `Add(uint id, T value)` | `_ids.Add(id, out index)` puis `_valuesArray[index] = value` |
| `AddUnchecked(uint id, T value)` | idem sans vérification |
| `Remove(uint id)` | `_ids.Lookup` puis `RemoveUnchecked` ; `_version++` |
| `TryGet(uint id)` | `Nullable<T>` si `Lookup == Found` |
| `get_Item(uint id)` | `_valuesArray[_ids.GetIndex(id)]` (lève) |
| `Reslice()` | réajuste `_valuesSlice` sur `_valuesArray` |
| `CopyTo(NativeArray<T>)` / `CopyTo(T[])` | copie les valeurs |
| `MarshallForJob()` | renvoie `NativeSparseSetJobData<T>` |
| `Fill_Unchecked(ReadOnlySpan<uint> ids, NativeSlice<T> values)` | remplissage groupé |
| `Dispose()` | libère `_ids` et `_valuesArray` |

### 3.3 `MarshallForJob`

```text
NativeSparseSetJobData<T> {
    ReadOnly<int>      _sparse;      // _ids._sparse
    NativeSlice<uint>  _dense;       // _ids.ValuesAsSlice
    uint               _valueMask;   // _ids.ValueMask
    NativeSlice<T>     _data;        // _valuesSlice
}
```

`ResolveIndex(item, out index)` rejoue `Lookup` en lecture seule dans le job.

---

## 4. Dépendances

`NativeSparseSet`, `NativeArray<T>`, `NativeSlice<T>`, `ReadOnly<T>`,
`Unity.Jobs` (indirect). `NativeComponentBuffer<T>` en dérive.

---

## 5. Points d'entrée

| Objectif | Point |
|---|---|
| créer un buffer natif | `NativeComponentBuffer<T>.CreateMutable()` / `CreateReadOnly()` |
| vue job | `MarshallForJob()` |
| lecture sûre | `TryGet(id)` |
| recopier | `CopyTo(NativeArray<T>)` |
| libérer | `Dispose()` |

---

## 6. Contraintes

- `Dispose` obligatoire ; `Reslice()` après avoir changé `_valuesArray`.
- `NativeSlice<T>` peut être plus petit que `NativeArray<T>` : `Reslice` le
  réaligne.
- `MarshallForJob` produit des **vues** : ne pas `Dispose` la source avant la
  fin du job.
- pas d'allocation GC ; les valeurs de type référence ne sont pas supportées
  par `NativeArray<T>` (T doit être blittable).

---

## 7. Exemples techniques

```csharp
var ids = new NativeEntityIdSet(2048, 2560);
var values = new NativeArray<float>(2560, Allocator.Persistent);
var data = new NativeSparseDataSet<float>(ids, values);

data.Add(entityId, 42f);
if (data.TryGet(entityId) is float v) { /* ... */ }

NativeSparseSetJobData<float> job = data.MarshallForJob();
// dans un job : job.ResolveIndex(id, out int idx) puis job[idx]

data.Dispose();
values.Dispose();
ids.Dispose();
```

---

## 8. Recettes

**Observer** : `python -u il2cpp_disasm.py 0x1821D7F90 0x1821D8030 0x1821D7FC0`.

**Vérifier `MarshallForJob`** : `python -u _method_index.py --contains MarshallForJob`.

---

## 9. Preuves et état

| Affirmation | Niveau | Preuve |
|---|---|---|
| 3 constructeurs | prouvé | `0x1821D7F90`, `0x1821D8030`, `0x1821D7FC0` |
| `_valuesArray@0x10`, `_valuesSlice@0x20`, `_ids@0x30`, `_version@0x38` | prouvé | ctors + `Add`/`Remove`/`Clear` de l'instanciation concrète |
| messages d'erreur (`internally allocated native array`) | prouvé | `0x1821D83B0`, `0x1821D8460`, `0x1821D87C0` |
| `NativeSparseSetJobData<T>` | prouvé | dump managé |

**État** : complet.