# 01 — `AbstractSparseSet` (+ `BitHelper`, `LookupResult`, `Enumerator`, `IReadOnlySparseSet`, `IReadOnlySet`)

**Identité** : `Uncapped.Collections.AbstractSparseSet`, assembly `RGame.Collections`,
`DiffableCs/RGame.Collections/Uncapped/Collections/AbstractSparseSet.cs`.
**Niveau** : **prouvé**.

**Adresses clés** : ctor `AbstractSparseSet(Int32)` `0x183781C00`,
ctor `AbstractSparseSet(Int32,Int32,UInt32)` `0x183781C30`,
`Add(uint,out int)` `0x183781CE0`, `Lookup` `0x183787770` (natif) /
`0x1837884C0` (managé), `GetIndex` `0x183782430`,
`TryFindIndex` `0x183782500`, `Contains` `0x183782540`,
`Clear` `0x183782420`, `Remove` `0x183782570`/`0x1837825E0`,
`Fill*` `0x183781F50`/`0x183781F70`/`0x183782190`.

**État** : **complet**.

---

## 1. Rôle et frontière

C'est la **base de tout indice sparse** du jeu : une table qui associe un
`uint` (jamais un index) à un emplacement dense, avec trois paramètres
immuables : `maxValue`, `capacity`, `valueMask`.

Il **possède** : `Count`, `Capacity`, `MaxValue`, `ValueMask`, `_version`, et
l'algorithme `Lookup`/`Add`/`Remove`/opérations d'ensembles.
Il **ne possède pas** : le tableau des valeurs associées (c'est
`SparseDataSet<T>`), ni le stockage dense (c'est `SparseSet`/`NativeSparseSet`,
qui implémentent `AddUnchecked`/`RemoveUnchecked`/`Lookup`).

`AbstractSparseSet` est **abstrait** : on ne l'instancie jamais directement.

---

## 2. Cartographie

### 2.1 Champs (prouvés par le ctor `0x183781C30`)

| Offset | Champ | Type | Sens |
|---:|---|---|---|
| `+0x10` | `<Count>` | `int` | nombre d'éléments présents |
| `+0x14` | `<Capacity>` | `int` | capacité dense maximale |
| `+0x18` | `<MaxValue>` | `int` | borne sur `(item & ValueMask)` |
| `+0x1C` | `<ValueMask>` | `uint` | masque appliqué avant indexation |
| `+0x20` | `_version` | `int` | invalidation d'énumération |

### 2.2 Types imbriqués

| Type | Genre | Rôle |
|---|---|---|
| `BitHelper` | class | vecteur de bits (`_length`, `_array Int32[]`) pour `CheckUniqueAndMissingElements` |
| `LookupResult` | enum | `NotFound=0`, `OutOfRange=1`, `Collision=2`, `Found=3` |
| `Enumerator` | struct | itérateur sur `Values` (`_sparseSet`, `_index`, `_currentValue`, `_version`) |

### 2.3 Interfaces

`IReadOnlySparseSet` (lecture) et `IReadOnlySet<UInt32>` (contrat ensembliste).
`IReadOnlySparseSet` expose : `Capacity`, `Item`, `MaxValue`, `UsesValueMasking`,
`ValueMask`, `Values`, `GetIndex`, `TryFindIndex`, `CopyTo`, `GetEnumerator`.
`IReadOnlySet<T>` expose `Contains`, `IsSubsetOf`, `IsSupersetOf`,
`IsProperSubsetOf`, `IsProperSupersetOf`, `Overlaps`, `SetEquals`.

---

## 3. Flux d'exécution

### 3.1 Constructeur

```text
AbstractSparseSet(maxValue, capacity, valueMask):
    if maxValue < 0: throw ArgumentOutOfRangeException("Max value must be positive", "maxValue")
    Capacity(@0x14)  = capacity
    _version(@0x20)  = 0
    Count(@0x10)     = 0
    MaxValue(@0x18)  = maxValue
    ValueMask(@0x1C) = valueMask
```

`AbstractSparseSet(maxValue)` = `(maxValue, maxValue+1, 0xFFFFFFFF)`.

### 3.2 `Lookup(uint item, out int index)` — prouvé `0x1837884C0`

```text
Lookup(item, out index):
    index = -1
    sparseIndex = item & ValueMask
    if sparseIndex >= MaxValue: return OutOfRange          // 1
    denseIndex = _sparse[sparseIndex]
    index = denseIndex
    if denseIndex < 0: return NotFound                     // 0
    if denseIndex >= Count: return NotFound
    if _dense[denseIndex] == item: return Found            // 3
    return Collision                                       // 2
```

> Les deux `_dense`/`_sparse` sont accédés via les méthodes abstraites de la
> sous-classe (`SparseSet` ou `NativeSparseSet`).

### 3.3 `Add(uint item, out int index)` — prouvé `0x183781CE0`

```text
Add(item, out index):
    r = Lookup(item, out index)
    if r == Found (3):    return false                     // déjà présent
    if r == OutOfRange(1):throw ArgumentOutOfRangeException(
                              "{0} exceeds the maximum allowable value '{1}'", item, MaxValue)
    if Count >= Capacity: throw InvalidOperationException(
                              "Cannot add {0} to SparseSet as it has already reached its capacity ({1})",
                              item, Capacity)
    if r == Collision (2):
        if ValueMask == 0xFFFFFFFF: goto doAdd
        existing = GetDenseValue(index)                    // via slot vtable 0x338
        if (existing & ValueMask) == (item & ValueMask):
            throw SparseSetCollisionException(item, existing, index)
    doAdd:
        index = Count
        AddUnchecked(item)                                 // slot vtable 0x358
        return true
```

`Add(uint item)` = `Add(item, out _)` et renvoie le booléen.

### 3.4 `GetIndex` / `TryFindIndex` / `Contains`

```text
GetIndex(item):      if Lookup(item,out i) != Found: throw KeyNotFoundException(
                         "Item {0} does not existing in sparse set. Consider using "
                         "TryFindIndex() or first check for set.Contains()")
                     return i
TryFindIndex(item):  return Lookup(item,out i) == Found
Contains(item):      return Lookup(item,out i) == Found
Clear():             Count = 0; _version++        (0x183782420)
```

> La coquille `does not existing` est **présente dans le binaire**.

### 3.5 Opérations d'ensembles

| Méthode | VA | Algorithme |
|---|---|---|
| `ExceptWith(IEnumerable)` | `0x1837829E0` | si l'argument est un `IReadOnlySparseSet`, délègue `ExceptWith(IReadOnlySparseSet)` `0x183782C10` |
| `UnionWith(IEnumerable)` | `0x183782DA0` | `Add` chaque item ; variante `UnionWith(IReadOnlySparseSet)` `0x183782FA0` |
| `IntersectWith` | `0x1837830F0`/`0x183783420` | retire les items absents de l'autre |
| `SymmetricExceptWith` | `0x183783EA0`/`0x183784100`/`0x183784320` | XOR ensembliste |
| `ContainsAllElements` | `0x1837845A0`/`0x183784890` | test d'inclusion |
| `CheckUniqueAndMissingElements` | `0x1837849F0`/`0x183784D60` | utilise `BitHelper` (`MarkBit`/`IsMarked`) |

### 3.6 `Fill`

| Méthode | VA | Usage |
|---|---|---|
| `Fill(ISet<UInt32>)` | `0x183781F50` | délègue |
| `Fill(IEnumerable<UInt32>)` | `0x183781F70` | vérifie l'unicité puis `Fill_Unchecked` |
| `Fill(ReadOnlySpan<UInt32>)` | `0x183782190` | `Add` chaque valeur |
| `Fill_Unchecked(IEnumerable)` | `0x183782230` | ajout direct (ids supposés distincts) |
| `Fill_Unchecked(ReadOnlySpan)` | abstrait | implémenté par les sous-classes |

### 3.7 `Enumerator`

Itère les `Values` (tableau dense) et vérifie `_version` à chaque pas ; une
mutation pendant l'énumération lève `InvalidOperation_EnumFailedVersion`
(`"Collection was modified; enumeration operation may not execute"`).

---

## 4. Dépendances

`BitHelper` (opérations d'ensembles), `SparseSetCollisionException`
(`SparseSet.cs`), les sous-classes `SparseSet`/`NativeSparseSet` (stockage).
Aucune dépendance Unity hormis `Span<UInt32>`.

---

## 5. Points d'entrée

| Objectif | Point |
|---|---|
| ajouter une entrée | `Add(uint, out int)` `0x183781CE0` |
| tester l'existence sans lever | `TryFindIndex` / `Contains` |
| connaître l'index dense | `GetIndex` (lève) |
| remplir en masse | `Fill` / `Fill_Unchecked` |
| changer la stratégie de stockage | surcharger `Lookup`/`AddUnchecked`/`RemoveUnchecked`/`Fill_Unchecked` |

---

## 6. Contraintes

- `maxValue < 0` → `ArgumentOutOfRangeException`.
- `Count >= Capacity` → `InvalidOperationException`.
- collision de valeur masquée → `SparseSetCollisionException`.
- pas de redimensionnement : `capacity`/`maxValue` sont définitifs.
- toutes les mutations incrémentent `_version`.

---

## 7. Exemples techniques

```csharp
var set = new SparseSet(maxValue: 2560, capacity: 2048);

int index;
if (!set.Add(entityId, out index))
{
    // entityId déjà présent ; index pointe l'emplacement existant
}

if (set.TryFindIndex(entityId, out int i))
    uint value = set.Values[i];       // accès dense

// ne lève pas :
bool has = set.Contains(entityId);

// lève KeyNotFoundException si absent :
int idx = set.GetIndex(entityId);
```

Signatures prouvées :

```csharp
public           bool Add(uint item);
public           bool Add(uint item, out int index);
public abstract  uint get_Item(int index);
public abstract  ReadOnlySpan<UInt32> get_Values();
protected abstract LookupResult Lookup(uint item, out int index);
protected abstract void AddUnchecked(uint item);
protected abstract void RemoveUnchecked(uint item, int index);
protected abstract void Fill_Unchecked(ReadOnlySpan<UInt32> distinctItems);
public           int  GetIndex(uint item);
public           bool TryFindIndex(uint item, out int index);
```

---

## 8. Recettes

**Observer** : `python -u il2cpp_disasm.py 0x183781CE0 0x1837884C0 0x183782430`.

**Reproduire une exception** (runtime) : ajouter une valeur > `MaxValue` via
`Add` → `ArgumentOutOfRangeException`. Voir [`../06_recettes.md`](../06_recettes.md).

---

## 9. Preuves et état

| Affirmation | Niveau | Preuve |
|---|---|---|
| champs et offsets | prouvé | ctor `0x183781C30` |
| `Lookup` 0/1/2/3 | prouvé | `0x1837884C0`, `0x183787770` |
| exceptions d'`Add` | prouvé | `0x183781CE0` |
| `GetIndex` lève `KeyNotFoundException` | prouvé | `0x183782430` |
| `_version++` | prouvé | `0x183781CE0` → `AddUnchecked` |
| `BitHelper` | prouvé | `0x1837849F0` |

**État** : complet.
