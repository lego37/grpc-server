# 08 — `ComponentArrayBuffer<T>` (+ `Enumerator`, `IReadOnlyComponentArrayBuffer<T>`, `ComponentArrayBufferDebugView<T>`)

**Identité** : `Uncapped.Collections.ComponentBuffers.ComponentArrayBuffer<T>`,
`RGame.Collections`, `DiffableCs/RGame.Collections/Uncapped/Collections/ComponentBuffers/ComponentArrayBuffer`1.cs`.
**Niveau** : **prouvé** (instanciation concrète `ComponentArrayBuffer<StatusEffectData>`).

**Adresses** : `AddValuesAndMapRange` `0x182C1C3B0`, `MapRange` `0x182C1C300`,
`Remove` `0x182C1CCD0`, `TryGetValue` `0x182C1CA00`,
`get_Item` `0x182C1BF50`, `get_Ids` `0x182C1BE80`, `get_IdSet` `0x182C1BF00`,
`get_Count` `0x182C1C1A0`, `get_Values` `0x182C192D0`,
`CopyComponentValues` `0x182C1C1F0`, `Clear` `0x182C1D010`,
`Contains` `0x182C1CC50`, ctor `0x182C1D1C0`.

**État** : **complet**.

---

## 1. Rôle et frontière

`ComponentArrayBuffer<T>` associe à un `entityId` **plusieurs** valeurs `T`
d'une même « catégorie » (commandes, charges d'aptitude, effets de statut).
Il est composé de :

- `_rangeBuffer` (`ComponentBuffer<Range>`) : `entityId → (start, end)` ;
- `_allComponentValues` (`FixedCapacityArray<T>`) : toutes les valeurs
  concaténées.

Il **possède** : la plage par id et le tableau concaténé.
Il **ne possède pas** : la sémantique des `T` (c'est l'appelant), ni l'index
inverse (`ComponentLookup`).

`Enumerator` renvoie `(uint id, ReadOnlyMemory<T> values)`.
`IReadOnlyComponentArrayBuffer<T>` expose `Ids`, `IdSet`, `Item`, `Values`.
`ComponentArrayBufferDebugView<T>` expose `Simple_View`/`Detail_View`.

---

## 2. Cartographie

| Offset | Champ | Type | Source |
|---:|---|---|---|
| `+0x10` | `_rangeBuffer` | `ComponentBuffer<Range>` | ctor `0x182C1D1C0`, `0x182C1CA00` |
| `+0x18` | `_allComponentValues` | `FixedCapacityArray<T>` | ctor `0x182C1D1C0`, `0x182C1CA00` |
| `+0x20` | `_version` | `int` | `0x182C1CCD0`, `0x182C1D010` |

`FixedCapacityArray<T>` (interne, cf. [14_generiques](14_generiques.md)) :
`Count @0x10`, `_data @0x18`.

Constructeurs :

```text
ComponentArrayBuffer<T>()
ComponentArrayBuffer<T>(int capacity)
ComponentArrayBuffer<T>(int rangeCapacity, int allComponentValuesCapacity)
  _rangeBuffer        = new ComponentBuffer<Range>(rangeCapacity)
  _allComponentValues = new FixedCapacityArray<T>(allComponentValuesCapacity)
  _version            = 0
```

---

## 3. Flux d'exécution

### 3.1 `AddValuesAndMapRange(uint id, IEnumerable<T> values) : int` — `0x182C1C3B0`

```text
start = _allComponentValues.Count
pour chaque v in values: _allComponentValues.Add(v)
end = _allComponentValues.Count
if _rangeBuffer.Contains(id): _rangeBuffer[id] = new Range(start, end)   // MapRange
else:                         _rangeBuffer.Add(id, new Range(start, end))
return start
```

> Le corps désassemblé (`0x182C1C3B0`) lit `_rangeBuffer @[this+0x10]`, fait
> `Lookup`, lit `_allComponentValues @[this+0x18]` et son `Count @[+0x10]`,
> puis écrit la plage. La branche « existe déjà » réutilise la `Range` lue.

### 3.2 `MapRange(uint id, Range range)` — `0x182C1C300`

Remplace la plage de `id` sans toucher `_allComponentValues`. Utilisé pour
réutiliser des valeurs déjà présentes.

### 3.3 `TryGetValue(uint id, out ReadOnlySpan<T> value)` — `0x182C1CA00`

```text
lookup = _rangeBuffer._ids.Lookup(id, out index)
if lookup != Found: value = default; return false
range = _rangeBuffer._values[index]      // (start,end)
start = range.Start ; end = range.End
data  = _allComponentValues._data        // T[]
value = new ReadOnlySpan<T>(&data[start], end - start)
return true
```

Désassemblage : `_rangeBuffer @[..+0x10]`, `_ids @[rbx+0x18]`,
`_values @[rbx+0x10]` ; `_allComponentValues @[..+0x18]` avec `Count @[+0x10]`
et `_data @[+0x18]` ; `lea rax,[rbp+0x20]` = début du tableau.

### 3.4 `Remove(uint id, bool removeComponentValues)` — `0x182C1CCD0`

```text
lookup = _rangeBuffer._ids.Lookup(id, out index)
if lookup != Found: return false
range = _rangeBuffer._values[index]
if removeComponentValues:
    // décale les valeurs de [range.End, Count) vers range.Start
    Array.Copy(_allComponentValues._data, range.End, _allComponentValues._data,
               range.Start, _allComponentValues.Count - range.End)
    _allComponentValues.Count -= (range.End - range.Start)
_rangeBuffer._ids.RemoveUnchecked(id, index)
_version++
return true
```

### 3.5 `Clear()` — `0x182C1D010`

```text
_rangeBuffer.Clear()
_allComponentValues.Count = 0
Array.Clear(_allComponentValues._data, 0, _allComponentValues._data.Length)
_version++
```

### 3.6 Autres

| Méthode | VA | Effet |
|---|---|---|
| `Contains(id)` | `0x182C1CC50` | `_rangeBuffer._ids.Lookup(id) == Found` |
| `get_Count` | `0x182C1C1A0` | `_rangeBuffer.Count` |
| `get_Ids` | `0x182C1BE80` | `_rangeBuffer.Ids` |
| `get_IdSet` | `0x182C1BF00` | `_rangeBuffer._ids` |
| `get_Item(id)` | `0x182C1BF50` | `_rangeBuffer` puis span des valeurs |
| `get_Values` | `0x182C192D0` | `_allComponentValues` en `ReadOnlySpan<T>` |
| `CopyComponentValues(ReadOnlySpan<T>)` | `0x182C1C1F0` | remplit `_allComponentValues` |
| `GetEnumerator` | `0x25DE000` | itère `(id, ReadOnlyMemory<T>)` |

---

## 4. Dépendances

`ComponentBuffer<Range>` (plage), `FixedCapacityArray<T>` (valeurs),
`Range` (`System`), `ReadOnlyMemory<T>`/`ReadOnlySpan<T>`.
Utilisé par `SimFrameComponentBuffers` pour `Commands`, `AbilityCharges`,
`StatusEffects`.

---

## 5. Points d'entrée

| Objectif | Point |
|---|---|
| ajouter N valeurs | `AddValuesAndMapRange` |
| remplacer la plage | `MapRange` |
| lire N valeurs | `TryGetValue` / `get_Item` |
| retirer | `Remove(id, removeComponentValues)` |
| vider | `Clear` |
| énumérer | `GetEnumerator` |

---

## 6. Contraintes

- `_allComponentValues` a une **capacité fixe** : `Add` lève si dépassée.
- `Range` est un `(Start, End)` **half-open** ? Non : ici `End - Start` est la
  longueur, donc `[Start, End)`.
- `Remove(id, true)` **décale** les valeurs : les spans déjà obtenus sont
  invalidés.
- `_version++` à chaque `Remove`/`Clear` ; l'énumérateur vérifie la version.
- `TryGetValue` renvoie un `ReadOnlySpan<T>` **pointant** sur
  `_allComponentValues._data` : ne pas le conserver après une mutation.

---

## 7. Exemples techniques

```csharp
var commands = new ComponentArrayBuffer<SimCommand>(rangeCapacity: 2048,
                                                     allComponentValuesCapacity: 8192);

int start = commands.AddValuesAndMapRange(entityId, listOfCommands);
if (commands.TryGetValue(entityId, out ReadOnlySpan<SimCommand> cmds))
{
    foreach (var c in cmds) { /* ... */ }
}

commands.Remove(entityId, removeComponentValues: true);
```

---

## 8. Recettes

**Observer** : `python -u il2cpp_disasm.py 0x182C1C3B0 0x182C1C300 0x182C1CA00 0x182C1CCD0 0x182C1D010`.

**Vérifier le layout** : `TryGetValue` prouve `_rangeBuffer@0x10`,
`_allComponentValues@0x18`, `Count@0x10`, `_data@0x18`.

---

## 9. Preuves et état

| Affirmation | Niveau | Preuve |
|---|---|---|
| 3 champs `+0x10/+0x18/+0x20` | prouvé | `0x182C1D1C0`, `0x182C1CA00`, `0x182C1CCD0` |
| `TryGetValue` → span sur `_data` | prouvé | `0x182C1CA00` |
| `Remove` décale + `_version++` | prouvé | `0x182C1CCD0` |
| `Clear` | prouvé | `0x182C1D010` |
| `AddValuesAndMapRange` | prouvé (corps) | `0x182C1C3B0` |

**État** : complet.

---

## 10. Réimplémentation (code propre)

```csharp
public class ComponentArrayBuffer<T> : IReadOnlyComponentArrayBuffer<T>
{
    internal ComponentBuffer<Range> _rangeBuffer;          // +0x10
    internal FixedCapacityArray<T> _allComponentValues;    // +0x18
    private int _version;                                  // +0x20

    public ComponentArrayBuffer() : this(0, 0) { }
    public ComponentArrayBuffer(int capacity) : this(capacity, capacity) { }

    public ComponentArrayBuffer(int rangeCapacity, int allComponentValuesCapacity)
    {
        _rangeBuffer        = new ComponentBuffer<Range>(rangeCapacity);
        _allComponentValues = new FixedCapacityArray<T>(allComponentValuesCapacity);
    }

    public int Count => _rangeBuffer.Count;                 // nb d'entités
    public ReadOnlySpan<uint> Ids => _rangeBuffer.Ids;
    public IReadOnlySparseSet IdSet => _rangeBuffer.IdSet;
    public ReadOnlySpan<T> Values => _allComponentValues.Span;

    public bool Contains(uint id) => _rangeBuffer.Contains(id);

    public ReadOnlySpan<T> this[in uint id] => TryGetSpan(id);

    /// <summary>Ajoute N valeurs à la suite et mappe id -> [start, end).</summary>
    public int AddValuesAndMapRange(uint id, IEnumerable<T> values)
    {
        int start = _allComponentValues.Count;
        foreach (T v in values) _allComponentValues.Add(v);
        int end = _allComponentValues.Count;

        var range = new Range(start, end);
        if (_rangeBuffer.Contains(id)) _rangeBuffer[id] = range;
        else                           _rangeBuffer.Add(id, range);
        return start;
    }

    /// <summary>Remplace la plage de id sans toucher aux valeurs.</summary>
    public void MapRange(uint id, Range range)
    {
        if (_rangeBuffer.Contains(id)) _rangeBuffer[id] = range;
        else                           _rangeBuffer.Add(id, range);
    }

    public bool TryGetValue(uint id, out ReadOnlySpan<T> value)
    {
        if (!_rangeBuffer.TryGetValue(id, out Range r)) { value = default; return false; }
        value = _allComponentValues.Span.Slice(r.Start.Value, r.End.Value - r.Start.Value);
        return true;
    }

    private ReadOnlySpan<T> TryGetSpan(uint id)
    {
        if (!TryGetValue(id, out ReadOnlySpan<T> v))
            throw new KeyNotFoundException();
        return v;
    }

    /// <summary>Retire id ; si removeComponentValues, compacte les valeurs.</summary>
    public bool Remove(uint id, bool removeComponentValues)
    {
        if (!_rangeBuffer.TryGetValue(id, out Range r)) return false;

        int start = r.Start.Value, end = r.End.Value, len = end - start;
        if (removeComponentValues)
        {
            int tail = _allComponentValues.Count - end;
            if (tail > 0)
                Array.Copy(_allComponentValues._data, end,
                           _allComponentValues._data, start, tail);
            Array.Clear(_allComponentValues._data, _allComponentValues.Count - len, len);
            _allComponentValues.Count -= len;
        }
        _rangeBuffer.Remove(id);
        _version++;
        return true;
    }

    public void Clear()
    {
        _rangeBuffer.Clear();
        _allComponentValues.Clear();
        _version++;
    }

    public void CopyComponentValues(ReadOnlySpan<T> allComponentValues)
        => _allComponentValues.CopyFrom(allComponentValues, allowResize: false);

    public int Version => _version;

    public Enumerator GetEnumerator() => new(this);

    public struct Enumerator : IEnumerator<(uint id, ReadOnlyMemory<T> values)>
    {
        private readonly ComponentArrayBuffer<T> _buffer;
        private readonly int _version;
        private int _index;
        private (uint, ReadOnlyMemory<T>) _current;

        internal Enumerator(ComponentArrayBuffer<T> buffer)
        {
            _buffer = buffer;
            _version = buffer._version;
            _index = 0;
            _current = default;
        }

        public bool MoveNext()
        {
            if (_version != _buffer._version)
                throw new InvalidOperationException("Collection was modified; enumeration operation may not execute");
            if (_index >= _buffer.Count) return false;

            uint id = _buffer._rangeBuffer.Ids[_index];
            _buffer.TryGetValue(id, out ReadOnlySpan<T> span);
            _current = (id, span.ToArray());   // ReadOnlyMemory<T>
            _index++;
            return true;
        }

        public (uint id, ReadOnlyMemory<T> values) Current => _current;
        public void Dispose() { }
    }
}
```

Preuves : ctor `0x182C1D1C0`, `TryGetValue` `0x182C1CA00`, `Remove`
`0x182C1CCD0` (décale + `_version++`), `Clear` `0x182C1D010`, `Contains`
`0x182C1CC50`, `get_Count` `0x182C1C1A0`, `get_Ids` `0x182C1BE80`,
`get_IdSet` `0x182C1BF00`, `get_Item` `0x182C1BF50`, `get_Values` `0x182C192D0`,
`CopyComponentValues` `0x182C1C1F0`, `AddValuesAndMapRange` `0x182C1C3B0`,
`MapRange` `0x182C1C300`, `GetEnumerator` `0x25DE000`.

### 10.1 `ComponentArrayBufferDebugView<T>`

```csharp
internal sealed class ComponentArrayBufferDebugView<T>
{
    private readonly ComponentArrayBuffer<T> _buffer;
    public ComponentArrayBufferDebugView(ComponentArrayBuffer<T> b) => _buffer = b;

    [DebuggerBrowsable(DebuggerBrowsableState.Collapsed)]
    public (uint entityId, T[] components)[] Simple_View
    {
        get
        {
            var ids = _buffer.Ids;
            var result = new (uint, T[])[ids.Length];
            for (int i = 0; i < ids.Length; i++)
                result[i] = (ids[i], _buffer[ids[i]].ToArray());
            return result;
        }
    }
}
```