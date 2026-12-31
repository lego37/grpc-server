# 02 — `SparseSet` (+ `SparseSetCollisionException`, `SparseSetDebugView`, `ISparseDataSet_Common`)

**Identité** : `Uncapped.Collections.SparseSet`, `RGame.Collections`,
`DiffableCs/RGame.Collections/Uncapped/Collections/SparseSet.cs`.
**Niveau** : **prouvé**.

**Adresses** : ctors `SparseSet(Int32)` `0x183787B80`,
`SparseSet(Int32,Int32,UInt32)` `0x183787BB0`, ctor statique `0x183788540`,
`AddUnchecked` `0x1837882C0`, `RemoveUnchecked` `0x183788320`,
`Fill_Unchecked` `0x183788390`, `Lookup` `0x1837884C0`,
`EncapsulateImmutable(ReadOnlySpan,…)` `0x183787DA0`,
`EncapsulateImmutable(IEnumerable,…)` `0x183788010`.

**État** : **complet**.

---

## 1. Rôle et frontière

`SparseSet` matérialise l'index sparse **en mémoire managée** : deux tableaux
CLR (`uint[] _dense`, `int[] _sparse`). C'est l'implémentation par défaut des
ids d'entités et des collections managees.

Il **possède** : `_dense`, `_sparse`, `Empty` (singleton vide).
Il **ne possède pas** : les valeurs associées (c'est `SparseDataSet<T>`), ni la
version non managée (c'est `NativeSparseSet`).

---

## 2. Cartographie

| Offset | Champ | Type | Source |
|---:|---|---|---|
| `+0x10..+0x20` | (hérités `AbstractSparseSet`) | — | prouvé |
| `+0x28` | `_dense` | `UInt32[]` | prouvé ctor `0x183787BB0` |
| `+0x30` | `_sparse` | `Int32[]` | prouvé ctor `0x183787BB0` |
| `+0x0` (statique) | `Empty` | `SparseSet` | ctor statique `0x183788540` |

`SparseSetCollisionException` (`SparseSetCollisionException.cs`) :

| Offset | Champ | Type |
|---:|---|---|
| `+0x90` | `<NewValue>` | `uint` |
| `+0x94` | `<ExistingValue>` | `uint` |
| `+0x98` | `<SparseIndex>` | `int` |

Ctor `SparseSetCollisionException(UInt32,UInt32,Int32)` `0x183781A70`.

`SparseSetDebugView` : proxy `DebuggerTypeProxy` exposant `Items` (uint[]).

`ISparseDataSet_Common<T>` : interface `Add(uint,T)`, `Remove(uint)`,
`Clear()`, héritée par `SparseDataSet<T>` et `NativeSparseDataSet<T>`
(pas par `SparseSet`).

---

## 3. Flux d'exécution

### 3.1 Constructeurs

```text
SparseSet(maxValue, capacity, valueMask):
    AbstractSparseSet(maxValue, capacity, valueMask)
    _dense  = new UInt32[capacity]        // @0x28
    _sparse = new Int32[maxValue + 1]     // @0x30

SparseSet(maxValue):  SparseSet(maxValue, maxValue+1, 0xFFFFFFFF)
```

**Prouvé** `0x183787BB0` : `mov rcx, TypeInfo:uint[] ; lea rbx,[rdi+0x28] ;
mov rdx, rsi(capacity) ; call NewArray` ; puis `TypeInfo:int[]`,
`lea edx,[rbp+1]` (maxValue+1), `lea rbx,[rdi+0x30]`.

### 3.2 `Lookup` — prouvé `0x1837884C0`

```text
index = -1
sparseIndex = item & ValueMask                      // [rcx+0x1c]
if sparseIndex >= _sparse.Length: return OutOfRange // [rcx+0x30].Length @+0x18
denseIndex = _sparse[sparseIndex]                   // data @+0x20
index = denseIndex
if denseIndex < 0 || denseIndex >= Count: return NotFound
if _dense[denseIndex] == item: return Found
return Collision
```

### 3.3 `AddUnchecked` — prouvé `0x1837882C0`

```text
_dense[Count]              = item
_sparse[item & ValueMask]  = Count
Count++ ; _version++
```

### 3.4 `RemoveUnchecked(item, index)` — prouvé `0x183788320`

```text
Count--
last = _dense[Count]
_dense[index]             = last
_sparse[last & ValueMask] = index
_version++
```

### 3.5 `Fill_Unchecked(ReadOnlySpan<uint>)` — `0x183788390`

```text
_version++
Count = 0
for i in 0..span.Length-1:
    _sparse[span[i] & ValueMask] = i
Count = span.Length
```

### 3.6 `EncapsulateImmutable`

| Surcharge | VA | Effet |
|---|---|---|
| `EncapsulateImmutable(ReadOnlySpan<uint>, valueMask)` | `0x183787DA0` | déduit `maxValue = max(valeurs)`, crée un `SparseSet`, `Add` chaque valeur ; lève si une valeur dépasse |
| `EncapsulateImmutable(IEnumerable<uint>, valueMask)` | `0x183788010` | idem via `Fill` |
| `EncapsulateImmutable(RefLinqEnumerable<…>, valueMask)` | `0x…` | idem, chemin LINQ |

Message : `"SparseSet: value ({0}) being encapsulated is too big!"`.

---

## 4. Dépendances

`AbstractSparseSet` (héritage), `SparseSetCollisionException` (levée par `Add`),
`Array`/`Span<T>`. Aucune dépendance Unity.

---

## 5. Points d'entrée

| Objectif | Point |
|---|---|
| créer un set vide rapide | `SparseSet.Empty` |
| créer depuis une collection | `EncapsulateImmutable` |
| changer la stratégie | surcharger `Lookup`/`AddUnchecked`/`RemoveUnchecked` |
| tracer les collisions | `SparseSetCollisionException` (NewValue/ExistingValue/SparseIndex) |

---

## 6. Contraintes

- `_sparse` fait `maxValue+1` : toute valeur `>= maxValue` mène à
  `OutOfRange` → `ArgumentOutOfRangeException` à l'`Add`.
- `valueMask` par défaut = `0xFFFFFFFF` (pas de collision possible) ; un masque
  plus petit **autorise** plusieurs valeurs distinctes seulement si leurs bits
  masqués diffèrent.
- `Empty` est un singleton immuable (ne pas muter).

---

## 7. Exemples techniques

```csharp
// Construction
var set = new SparseSet(maxValue: 4096, capacity: 2048);
var same = new SparseSet(4096);                  // capacity = 4097, mask = all

// Ajout avec index
int i;
if (set.Add(id, out i)) { /* i = nouvel index dense */ }

// Depuis une collection
IReadOnlySparseSet frozen = SparseSet.EncapsulateImmutable(new uint[] {1,5,9});

// Lecture
ReadOnlySpan<uint> values = set.Values;
uint v = set.Item[i];       // = values[i]
```

---

## 8. Recettes

**Observer** : `python -u il2cpp_disasm.py 0x183787BB0 0x1837884C0 0x1837882C0 0x183788320`.

**Reproduire une collision** : construire `new SparseSet(maxValue:16,
capacity:16, valueMask:0x3)` puis ajouter deux valeurs qui ne diffèrent qu'au
delà du bit 1 (ex. `4` et `8`) → deuxième ajout lève
`SparseSetCollisionException`.

---

## 9. Preuves et état

| Affirmation | Niveau | Preuve |
|---|---|---|
| `_dense@0x28`, `_sparse@0x30` | prouvé | ctor `0x183787BB0` |
| `Lookup` managé | prouvé | `0x1837884C0` |
| `AddUnchecked`/`RemoveUnchecked` | prouvé | `0x1837882C0`, `0x183788320` |
| `EncapsulateImmutable` | prouvé | `0x183787DA0`, `0x183788010` |
| `SparseSetCollisionException` (champs) | prouvé | dump managé + `0x183781A70` |

**État** : complet.

---

## 10. Réimplémentation (code propre)

```csharp
public class SparseSet : AbstractSparseSet
{
    private static readonly SparseSet s_empty = new SparseSet(0, 0, uint.MaxValue);
    public static SparseSet Empty => s_empty;

    private uint[] _dense;    // +0x28
    private int[]  _sparse;   // +0x30

    public SparseSet(int maxValue) : this(maxValue, maxValue + 1, uint.MaxValue) { }

    public SparseSet(int maxValue, int capacity, uint valueMask = uint.MaxValue)
        : base(maxValue, capacity, valueMask)
    {
        _dense  = new uint[capacity];
        _sparse = new int[maxValue + 1];       // -1 = libre
    }

    protected override LookupResult Lookup(uint item, out int index)
    {
        index = -1;
        int sparseIndex = (int)(item & ValueMask);
        if (sparseIndex >= _sparse.Length) return LookupResult.OutOfRange;
        int denseIndex = _sparse[sparseIndex];
        index = denseIndex;
        if (denseIndex < 0 || denseIndex >= Count) return LookupResult.NotFound;
        return _dense[denseIndex] == item ? LookupResult.Found : LookupResult.Collision;
    }

    protected override void AddUnchecked(uint item)
    {
        _dense[Count] = item;
        _sparse[(int)(item & ValueMask)] = Count;
        Count++; _version++;
    }

    protected override void RemoveUnchecked(uint item, int index)
    {
        Count--;
        uint last = _dense[Count];
        _dense[index] = last;
        _sparse[(int)(last & ValueMask)] = index;
        _version++;
    }

    protected override void Fill_Unchecked(ReadOnlySpan<uint> distinctItems)
    {
        _version++;
        Count = 0;
        for (int i = 0; i < distinctItems.Length; i++)
            _sparse[(int)(distinctItems[i] & ValueMask)] = i;
        Count = distinctItems.Length;
    }

    public override ReadOnlySpan<uint> Values => _dense.AsSpan(0, Count);
    public override uint this[int index] => _dense[index];

    public static IReadOnlySparseSet EncapsulateImmutable(ReadOnlySpan<uint> distinctItems,
                                                          uint valueMask = uint.MaxValue)
        => EncapsulateImmutable(distinctItems.ToArray(), valueMask);

    public static IReadOnlySparseSet EncapsulateImmutable(IEnumerable<uint> distinctItems,
                                                          uint valueMask = uint.MaxValue)
    {
        uint[] items = distinctItems.ToArray();
        int max = 0;
        foreach (uint v in items) { if (v > max) max = (int)v; }
        var set = new SparseSet(max, items.Length, valueMask);
        set.Fill(items);
        return set;
    }
}
```

Preuves : `_dense@0x28`/`_sparse@0x30` ctor `0x183787BB0` ; `Lookup`
`0x1837884C0` ; `AddUnchecked` `0x1837882C0` ; `RemoveUnchecked` `0x183788320` ;
`Fill_Unchecked` `0x183788390` ; `EncapsulateImmutable` `0x183787DA0`/
`0x183788010` (alloue `int[maxValue].Length` + `SparseSet`, `Add` ; message
`"SparseSet: value ({0}) being encapsulated is too big!"`).
