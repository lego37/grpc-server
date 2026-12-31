# 01 — Noyau sparse (`Lookup`, `Add`, `GetIndex`, …)

**Rôle** : algorithme exact des méthodes partagées par tous les sparse sets.
**Niveau** : **prouvé**.

| Méthode | VA |
|---|---|
| `AbstractSparseSet.Add(uint, out int)` | `0x183781CE0` |
| `AbstractSparseSet.Add(uint)` | `0x183781CC0` |
| `SparseSet.Lookup` | `0x1837884C0` |
| `NativeSparseSet.Lookup` | `0x183787770` |
| `AbstractSparseSet.GetIndex` | `0x183782430` |
| `AbstractSparseSet.TryFindIndex` | `0x183782500` |
| `AbstractSparseSet.Contains` | `0x183782540` |
| `AbstractSparseSet.Remove(uint, out int)` | `0x1837825E0` |
| `AbstractSparseSet.Remove(uint)` | `0x183782570` |
| `AbstractSparseSet.Clear` | `0x183782420` |
| `SparseSet.AddUnchecked` | `0x1837882C0` |
| `SparseSet.RemoveUnchecked` | `0x183788320` |
| `SparseSet.Fill_Unchecked` | `0x183788390` |
| `NativeSparseSet.AddUnchecked` | `0x183787710` |
| `NativeSparseSet.RemoveUnchecked` | `0x183787740` |
| `NativeSparseSet.Fill_Unchecked` | `0x1837877C0` |

---

## 1. `Lookup(uint item, out int index) : LookupResult`

```text
index = -1
sparseIndex = item & ValueMask
if sparseIndex >= MaxValue:        return OutOfRange   // 1
denseIndex = _sparse[sparseIndex]
index = denseIndex
if denseIndex < 0:                 return NotFound     // 0
if denseIndex >= Count:            return NotFound
if _dense[denseIndex] == item:     return Found        // 3
return Collision                                       // 2
```

Différence `SparseSet`/`NativeSparseSet` : seule l'adresse du buffer
(`_dense.data @+0x20` vs `_dense.m_Buffer`) et de la longueur.

---

## 2. `Add(uint item, out int index) : bool`

```text
r = Lookup(item, out index)
if r == Found:       return false
if r == OutOfRange:  throw ArgumentOutOfRangeException(
                        "{0} exceeds the maximum allowable value '{1}'", item, MaxValue)
if Count >= Capacity:throw InvalidOperationException(
                        "Cannot add {0} to SparseSet as it has already reached its capacity ({1})",
                        item, Capacity)
if r == Collision:
    if ValueMask == 0xFFFFFFFF: goto add
    existing = this[index]                    // valeur dense existante
    if (existing & ValueMask) == (item & ValueMask):
        throw SparseSetCollisionException(item, existing, index)
add:
    index = Count
    AddUnchecked(item)                        // slot vtable 0x358
    return true
```

**Appelants** : `SparseSet.Add`, `UnitSet.Add`, `SparseDataSet` (via `_ids`),
`ComponentLookup.Rebuild` (via `AddUnchecked`), `EntityIdSet`.

---

## 3. `AddUnchecked` / `RemoveUnchecked`

```text
AddUnchecked(item):
    _dense[Count]             = item
    _sparse[item & ValueMask] = Count
    Count++ ; _version++

RemoveUnchecked(item, index):
    Count--
    last = _dense[Count]
    _dense[index]             = last
    _sparse[last & ValueMask] = index
    _version++
```

C'est un **swap-remove** : l'ordre dense n'est pas conservé.

---

## 4. `GetIndex` / `TryFindIndex` / `Contains` / `Remove`

```text
GetIndex(item):     if Lookup(item,out i) != Found: throw KeyNotFoundException(
                        "Item {0} does not existing in sparse set. Consider using "
                        "TryFindIndex() or first check for set.Contains()")
                    return i
TryFindIndex(item): ok = (Lookup(item,out i) == Found); if !ok: i = -1; return ok
Contains(item):     return Lookup(item,out i) == Found
Remove(item,out i): ok = (Lookup(item,out i) == Found); if ok: RemoveUnchecked; return ok
Remove(item):       return Remove(item, out _)
Clear():            Count = 0 ; _version++
```

---

## 5. `Fill` et opérations d'ensembles

| Méthode | Effet |
|---|---|
| `Fill(ISet<uint>)` / `Fill(IEnumerable<uint>)` | vérifie l'unicité (via `BitHelper`) puis `Fill_Unchecked` |
| `Fill(ReadOnlySpan<uint>)` | `Add` chaque valeur |
| `Fill_Unchecked(IEnumerable)` / `Fill_Unchecked(ReadOnlySpan)` | ajout direct |
| `UnionWith(IEnumerable)` / `UnionWith(IReadOnlySparseSet)` | ajoute les items |
| `ExceptWith` | retire les items |
| `IntersectWith` | retire ceux absents de l'autre |
| `SymmetricExceptWith` | XOR ensembliste |
| `ContainsAllElements` | inclusion |
| `CheckUniqueAndMissingElements` | `BitHelper` (`MarkBit`/`IsMarked`) |

`Fill_Unchecked(ReadOnlySpan)` (prouvé managé `0x183788390`, natif `0x1837877C0`) :

```text
_version++ ; Count = 0
copie du span dans _dense
for i in 0..n-1: _sparse[span[i] & ValueMask] = i
Count = n
```

---

## 6. Pièges

- `GetIndex` **lève** (`KeyNotFoundException`) : tester d'abord `Contains`.
- `Add` renvoie `false` sur un id existant **sans** écraser.
- `Remove`/`RemoveUnchecked` = swap-remove → les index changent.
- `_version++` invalide les énumérateurs en cours.
- `Lookup` renvoie `OutOfRange` avant toute autre vérification.

---

## 7. Preuves

| Fait | VA |
|---|---|
| codes 0/1/2/3 | `0x1837884C0`, `0x183787770` |
| exceptions d'`Add` | `0x183781CE0` |
| `GetIndex` lève | `0x183782430` |
| `AddUnchecked`/`RemoveUnchecked`/`Fill_Unchecked` | `0x1837882C0`, `0x183788320`, `0x183788390`, `0x183787710`, `0x183787740`, `0x1837877C0` |

**État** : complet.