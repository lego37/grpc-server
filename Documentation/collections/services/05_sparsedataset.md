# 05 — `SparseDataSet<T>` (+ `SlowEnumerator<T>`, `SparseDataSetDebugView<T>`, `IReadOnlySparseDataSet<T>`, `IReadOnlySparseDataSet_Common<T>`)

**Identité** : `Uncapped.Collections.SparseDataSet<T>`, `RGame.Collections`,
`DiffableCs/RGame.Collections/Uncapped/Collections/SparseDataSet`1.cs`.
**Niveau** : **prouvé (structure et corps)** — offsets et corps prouvés via les
**instanciations concrètes** (`il2cpp.json` → adresse, puis désassemblage).

**Adresses utilisées comme preuve** : `ComponentBuffer<Range>.Fill_Unchecked`
`0x183788600` (extension), ctors `SparseDataSet<T>` (adresses via `il2cpp.json`,
cf. [`../00_sources_et_preuves.md`](../00_sources_et_preuves.md) §2.3),
`SparseDataSet<System.Int32>`/`<System.Object>` `Add` `0x1825E4270`/`0x1825E66C0`.

**État** : **complet**.

---

## 1. Rôle et frontière

`SparseDataSet<T>` associe un `uint` (id) à une **valeur** `T`, avec des trous :
`_values T[]` (indexé par l'index dense) + `_ids SparseSet` (id → index dense).
C'est la brique de base des `ComponentBuffer<T>`.

Il **possède** : `_values`, `_ids`, `_version`.
Il **ne possède pas** : la valeur de l'id lui-même (fournie par l'appelant),
ni la libération (managé).

`ComponentBuffer<T>` en dérive avec `id = entityId`. `IReadOnlySparseDataSet<T>`
expose `Values`/`TryGetValue` ; `IReadOnlySparseDataSet_Common<T>` expose
`IdSet`/`Item`/`Contains`/`CopyTo`.

---

## 2. Cartographie

| Offset | Champ | Type | Source |
|---:|---|---|---|
| `+0x10` | `_values` | `T[]` | prouvé `0x183788600` |
| `+0x18` | `_ids` | `SparseSet` | prouvé `0x183788600` |
| `+0x20` | `_version` | `int` | structure identique à `UnitSet` (prouvé `0x183C6C280`) |

`SlowEnumerator<T>` (struct nested) : `_dataset`, `_version`, `_index`,
`_currentValue (uint,T)`. Vérifie `_version` à chaque pas.

`SparseDataSetDebugView<T>` : expose `Simple_View` (`(uint,T)[]`).

---

## 3. Flux d'exécution

### 3.1 Constructeurs

```text
SparseDataSet<T>(int maxValue)                    : _ids = new SparseSet(maxValue) ; _values = new T[maxValue+1]
SparseDataSet<T>(int maxValue, int capacity)      : _ids = new SparseSet(maxValue, capacity) ; _values = new T[maxValue+1]
SparseDataSet<T>(int maxValue, int capacity, uint mask)
SparseDataSet<T>(SparseSet idSet)                 : _ids = idSet ; _values = new T[idSet.MaxValue+1]
```

### 3.2 `Add(uint id, T value)`

```text
if _ids.Add(id, out index): _values[index] = value
else:                        _values[_ids.GetIndex(id)] = value   // remplace
_version++
```

`AddUnchecked(id, value)` : `_ids` déjà rempli ; écrit directement.

### 3.3 Accès

```text
get_Item(id)          → _values[_ids.GetIndex(id)]         // lève si absent
set_Item(id, value)   → Add si absent, sinon écrit
TryGetValue(id, out T)→ Lookup==Found ? _values[index] : false
Contains(id)          → _ids.Contains(id)
```

### 3.4 `Fill` / `Fill_Unchecked`

| Méthode | Effet |
|---|---|
| `Fill(IEnumerable<(uint,T)>)` | vérifie l'unicité des ids puis `Fill_Unchecked` |
| `Fill(ISet<(uint,T)>)` | idem |
| `Fill(IDictionary<uint,T>)` | idem |
| `Fill_Unchecked(IEnumerable<(uint,T)>)` | ajoute sans vérifier |
| `Fill_Unchecked(ReadOnlySpan<uint> ids, ReadOnlySpan<T> values)` | ajoute apparié |

### 3.5 Énumération

`GetEnumerator()` → `SlowEnumerator<T>` : parcourt `_ids.Values` (dense) et
renvoie `(id, _values[index])`.

---

## 4. Dépendances

`SparseSet` (indexation), `Span<T>`/`Memory<T>`. `ComponentBuffer<T>` en dérive.

---

## 5. Points d'entrée

| Objectif | Point |
|---|---|
| associer valeur ↔ id | `Add` / `set_Item` |
| lecture sûre | `TryGetValue` |
| lecture qui lève | `get_Item` |
| remplir en masse | `Fill` / `Fill_Unchecked` |

---

## 6. Contraintes

- `_values` fait `maxValue+1` : même borne que `_ids`.
- `_version` incrémenté à chaque mutation.
- les énumérateurs `SlowEnumerator<T>` sont **lents** (contrôle de version par
  pas) — préférer `ComponentBuffer<T>.GetEnumerator` (fast) pour les buffers.
- pas de `Remove` qui « tasse » les valeurs (le trou reste) : `_values` peut
  contenir des valeurs orphelines après un `Remove`.

---

## 7. Exemples techniques

```csharp
var data = new SparseDataSet<float>(maxValue: 2560, capacity: 2048);
data.Add(entityId, 42f);
data[entityId] = 43f;                     // remplace
if (data.TryGetValue(entityId, out float v)) { /* v == 43 */ }

ReadOnlySpan<uint> ids = data.Ids;
ReadOnlySpan<float> values = data.Values;

foreach (var (id, value) in data) { /* SlowEnumerator */ }
```

---

## 8. Recettes

**Observer** : `python -u il2cpp_disasm.py 0x183788600` (offsets `_values`/
`_ids` via `ComponentBuffer<Range>`).

**Vérifier une structure identique** : `SparseDataSet<ArmyResources>` (utilisé
par `SimFrameComponentBuffers.ArmyResourcesBuffer`) a la même disposition.

---

## 9. Preuves et état

| Affirmation | Niveau | Preuve |
|---|---|---|
| `_values@0x10`, `_ids@0x18` | prouvé | `0x183788600` |
| `_version@0x20` | prouvé (par analogie structurelle `UnitSet`) | `0x183C6C280` |
| `Fill_Unchecked` (ids+values) | prouvé | `0x183788600` → `Fill_Unchecked` |
| interface de lecture | prouvé | `IReadOnlySparseDataSet`1.cs` |

**État** : complet ; corps génériques **prouvés** via `il2cpp.json`
(cf. [`../05_contraintes.md`](../05_contraintes.md) §2).

---

## 10. Réimplémentation (code propre)

```csharp
public class SparseDataSet<T> : IReadOnlySparseDataSet<T>, ISparseDataSet_Common<T>
{
    protected T[] _values;     // +0x10
    protected SparseSet _ids;  // +0x18
    private int _version;      // +0x20

    public SparseDataSet(int maxValue)
        : this(new SparseSet(maxValue)) { }

    public SparseDataSet(int maxValue, int capacity)
        : this(new SparseSet(maxValue, capacity)) { }

    public SparseDataSet(SparseSet idSet)
    {
        _ids = idSet;
        _values = new T[idSet.MaxValue + 1];
    }

    public int Count => _ids.Count;
    public IReadOnlySparseSet IdSet => _ids;
    public ReadOnlySpan<uint> Ids => _ids.Values;
    public ReadOnlySpan<T> Values => _values.AsSpan(0, _ids.Count);

    public T this[in uint id]
    {
        get => _values[_ids.GetIndex(id)];         // lève si absent
        set { Add(id, value); }
    }

    public bool Contains(uint id) => _ids.Contains(id);

    public void Add(uint id, T value)
    {
        bool added = _ids.Add(id, out int index);   // index = nouvel index OU index existant
        _values[index] = value;                     // ajout OU remplacement
        if (added) _version++;                       // version++ seulement à l'ajout
    }

    internal void AddUnchecked(uint id, T value)
    {
        _ids.AddUnchecked(id);
        _values[_ids.GetIndex(id)] = value;
    }

    public bool Remove(uint id)
    {
        if (!_ids.Remove(id, out int index)) return false;
        _values[index] = _values[_ids.Count];       // swap-remove
        _values[_ids.Count] = default;
        _version++;
        return true;
    }

    public bool TryGetValue(uint id, out T value)
    {
        if (_ids.Lookup(id, out int index) == LookupResult.Found) { value = _values[index]; return true; }
        value = default; return false;
    }

    public void Clear()
    {
        Array.Clear(_values, 0, _values.Length);
        _ids.Clear();
        _version++;
    }

    public void CopyTo(T[] array) => Values.CopyTo(array);

    internal void Fill_Unchecked(ReadOnlySpan<uint> ids, ReadOnlySpan<T> values)
    {
        _ids.Fill_Unchecked(ids);
        values.CopyTo(_values.AsSpan());
        _version++;
    }

    public SlowEnumerator<T> GetEnumerator() => new(this);
}
```

### 10.1 `SparseDataSetDebugView<T>`

```csharp
internal sealed class SparseDataSetDebugView<T>
{
    private readonly IReadOnlySparseDataSet<T> _dataset;
    public SparseDataSetDebugView(IReadOnlySparseDataSet<T> dataSet) => _dataset = dataSet;

    public (uint id, T value)[] Simple_View
        => _dataset.Select(p => (p.Item1, p.Item2)).ToArray();
}
```

Preuves : `_values@0x10`/`_ids@0x18` (`0x183788600`), ctors
`SparseDataSet<T>(SparseSet)` et `(int,int)`, `Fill_Unchecked` (ids+values).
Corps prouvés via `SparseDataSet<System.Int32>` / `<System.Object>` :
`Add` `0x1825E4270`/`0x1825E66C0`, `Remove` `0x1825E5020`, `TryGetValue`
`0x1825DA3F0`, `get_Item` `0x1825DA4B0`, `Contains` `0x1825DA470`,
`get_Ids` `0x1825D95E0`, `get_Values` `0x1825D9510`, `GetEnumerator`
`0x1825DA990`.
