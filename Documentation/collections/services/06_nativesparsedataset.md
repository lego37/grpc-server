# 06 — `NativeSparseDataSet<T>` (+ `SlowEnumerator<T>`)

**Identité** : `Uncapped.Collections.NativeSparseDataSet<T>`, `RGame.Collections`,
`DiffableCs/RGame.Collections/Uncapped/Collections/NativeSparseDataSet`1.cs`.
**Niveau** : **prouvé (structure et corps)**.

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

---

## 10. Réimplémentation (code propre)

```csharp
public class NativeSparseDataSet<T> : IReadOnlyNativeSparseDataSet<T>, ISparseDataSet_Common<T>, IDisposable
{
    protected NativeArray<T> _valuesArray;   // +0x10
    private NativeSlice<T> _valuesSlice;      // +0x20
    protected NativeSparseSet _ids;           // +0x30
    private int _version;                     // +0x38

    public NativeSparseDataSet(NativeSparseSet idSet)                                   // 0x1821D7F90
        { _ids = idSet; }

    public NativeSparseDataSet(NativeSparseSet idSet, NativeArray<T> values)            // 0x1821D8030
        { _ids = idSet; _valuesArray = values; _valuesSlice = new NativeSlice<T>(values); }

    public NativeSparseDataSet(NativeSparseSet idSet, NativeSlice<T> readOnlyValues)    // 0x1821D7FC0
        { _ids = idSet; _valuesSlice = readOnlyValues; }

    public int Count => _ids.Count;
    public IReadOnlySparseSet IdSet => _ids;
    public ReadOnlySpan<uint> Ids => _ids.Values;
    public NativeSlice<T> Values => _valuesSlice;

    public void Add(uint id, T value)
    {
        if (_valuesArray.Length == 0)
            throw new InvalidOperationException(
                "Add can only be called if the NativeSparseDataSet is using an " +
                "internally allocated native array!");
        if (_ids.Add(id, out int index)) { _valuesArray[index] = value; _version++; }
    }

    public void AddUnchecked(uint id, T value)
    {
        if (_valuesArray.Length == 0)
            throw new InvalidOperationException(
                "AddUnchecked can only be called if the NativeSparseDataSet is using an " +
                "internally allocated native array!");
        _ids.AddUnchecked(id);
        _valuesArray[_ids.GetIndex(id)] = value;
        _version++;
    }

    public bool Remove(uint id)
    {
        if (_valuesArray.Length == 0)
            throw new InvalidOperationException(
                "Remove can only be called if the NativeSparseDataSet is using an " +
                "internally allocated native array!");
        if (_ids.Lookup(id, out int index) != LookupResult.Found) return false;
        _ids.RemoveUnchecked(id, index);
        _valuesArray[index] = _valuesArray[_ids.Count];        // swap-remove
        _version++;
        return true;
    }

    public Nullable<T> TryGet(uint id)
        => _ids.Lookup(id, out int index) == LookupResult.Found
            ? _valuesArray[index] : (Nullable<T>)null;

    public T this[in uint id] => _valuesSlice[_ids.GetIndex(id)];
    public bool Contains(uint id) => _ids.Contains(id);

    public void Clear() { _ids._version++; _ids.Count = 0; _version++; }
    public void Reslice() => _valuesSlice = new NativeSlice<T>(_valuesArray);
    public void CopyTo(NativeArray<T> dst) => _valuesSlice.CopyTo(dst, _ids.Count);
    public void CopyTo(T[] array) => Values.ToArray().CopyTo(array, 0);

    internal void Fill_Unchecked(ReadOnlySpan<uint> ids, NativeSlice<T> values)
    {
        _ids.Fill_Unchecked(ids);
        NativeSlice<T>.Copy(values, 0, _valuesSlice, 0, ids.Length);
        _version++;
    }

    public NativeSparseSetJobData<T> MarshallForJob() => new NativeSparseSetJobData<T>
    {
        _sparse    = new ReadOnly<int>(_ids.SparseArray),
        _dense     = _ids.ValuesAsSlice,
        _valueMask = _ids.ValueMask,
        _data      = _valuesSlice,
    };

    public FastParallelArrayEnumerator<uint, T> GetEnumerator()
        => new(_ids.Values, _valuesSlice);

    public void Dispose()
    {
        _ids.Dispose();
        if (_valuesArray.IsCreated) _valuesArray.Dispose();
    }
}
```

> `T` doit être **blittable** (`NativeArray<T>`).

Preuves : ctors `0x1821D7F90`/`0x1821D8030`/`0x1821D7FC0` ; offsets prouvés ;
messages `0x1821D83B0`/`0x1821D8460`/`0x1821D87C0` ; `Clear` `0x1821D88E0` ;
`Contains` `0x1821D8640` ; `get_Item` `0x1821D8680` ; `TryGet` `0x1821D8700` ;
`get_Count` `0x1821D82F0`. Corps prouvés via `NativeSparseDataSet<System.Single>` :
`Add` `0x1821D96B0` (`_ids.Add(id,out index)`, `_valuesArray[index]=value`,
`_version++` si ajouté), `AddUnchecked` `0x1821D9600` (`_valuesArray[_ids.Count]=value`,
`_ids.AddUnchecked(id)`, `_version++`), `TryGet` `0x1821D97F0` (lecture via
`_valuesSlice`), `MarshallForJob` `0x1821D81C0` (`_sparse`=`_ids._sparse`,
`_dense`=`_ids.ValuesAsSlice`, `_valueMask`=`_ids.ValueMask` `@0x1C`,
`_data`=`_valuesSlice`).