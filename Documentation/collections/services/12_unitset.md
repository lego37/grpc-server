# 12 — `UnitSet` (+ `UnitSetDebugView`, `IReadOnlyUnitSet`)

**Identité** : `Uncapped.Collections.UnitSet`, `RGame`,
`DiffableCs/RGame/Uncapped/Collections/UnitSet.cs`.
**Niveau** : **prouvé**.

**Adresses** : `Add(Unit)` `0x183C6C280`, `Contains(Unit)` `0x183C6C330`,
`TryGet` `0x183C6C380`, `Remove(UInt32)` `0x183C6C550`,
`Remove(Unit)` `0x183C6C660`, `Clear` `0x183C6C790`,
`get_Item` `0x1825DF1E0`.

**État** : **complet**.

---

## 1. Rôle et frontière

`UnitSet` est un ensemble d'`Unit` (objets managés) indexé par `entityId`.
Il combine un tableau dense `Unit[] _units` et un `EntityIdSet` qui fait
l'indexation. C'est le conteneur de base du `UnitManager` et de la sélection
simple.

Il **possède** : `_units`, `_entityIds`, `_version`.
Il **ne possède pas** : les données de gameplay d'une `Unit`, ni la sélection
riche (`UnitSelectionSet`).

`UnitSetDebugView` expose `View` (`Unit[]`) au débogueur.
`IReadOnlyUnitSet` expose `AsSpan`, `EntityIds`, `EntitySet`, `get_Item`,
`Contains(uint)`, `TryGet`.

---

## 2. Cartographie

| Offset | Champ | Type | Source |
|---:|---|---|---|
| `+0x10` | `_units` | `Unit[]` | `Add` `0x183C6C280` |
| `+0x18` | `_entityIds` | `EntityIdSet` | `Add` `0x183C6C280` |
| `+0x20` | `_version` | `int` | `Add` `0x183C6C280` |

Constructeurs : `UnitSet()` et `UnitSet(int capacity)` (capacité transmise à
`EntityIdSet`).

Constantes internes d'énumération :
`InvalidOperation_EnumFailedVersion = "Collection was modified; enumeration
operation may not execute"`, `InvalidOperation_EnumOpCantHappen`.

---

## 3. Flux d'exécution

### 3.1 `Add(Unit unit)` — prouvé `0x183C6C280`

```text
if unit == null: throw NullReferenceException
if _entityIds == null: throw NullReferenceException
added = _entityIds.Add(unit.EntityId, out index)   // +0x14C de Unit
_units[index] = unit
if added: _version++
return added
```

Désassemblage : `mov rcx,[rcx+0x18]` (`_entityIds`), `mov edx,[rdx+0x14c]`
(`unit.EntityId`), `call Add(uint,out int)`, `mov r14,[rbx+0x10]` (`_units`),
écriture `_units[index] = unit`, `inc dword [rbx+0x20]` si ajouté.

> Si `Add` renvoie `false` (id déjà présent), le tableau **est quand même**
> réécrit avec la nouvelle `Unit` (l'id existant garde son index).

### 3.2 `Remove(uint entityId)` — prouvé `0x183C6C550`

```text
if _entityIds.Lookup(entityId, out index) != Found: return false
_entityIds.RemoveUnchecked(entityId, index)
last = _units[_entityIds.Count]          // dernier élément après retrait
_units[index] = last
Array.Clear(_units, _entityIds.Count, 1)
_version++
return true
```

C'est un **swap-remove** : l'ordre n'est pas conservé.

### 3.3 `TryGet(uint entityId, out Unit unit)` — `0x183C6C380`

```text
if _entityIds.Lookup(entityId, out index) != Found:
    unit = null; return false
unit = _units[index]
return unit != null
```

### 3.4 `get_Item(uint entityId)` — `0x1825DF1E0`

```text
index = _entityIds.GetIndex(entityId)     // lève KeyNotFoundException si absent
return _units[index]
```

### 3.5 `Clear()` — `0x183C6C790`

```text
Array.Clear(_units, 0, _units.Length)
_entityIds.Clear()
_version++
```

### 3.6 `Contains(uint)` / `Contains(Unit)`

`Contains(uint)` = `_entityIds.Contains(id)` ; `Contains(Unit)` =
`Contains(unit.EntityId)`.

### 3.7 Opérations d'ensembles

`UnionWith`, `IntersectWith`, `ExceptWith`, `SymmetricExceptWith`,
`IsSubsetOf`, `IsSupersetOf`, `Overlaps`, `SetEquals` : implémentations
managées sur `_entityIds`, avec des variantes `UnitSet` (rapides) et
`IEnumerable<Unit>`.

---

## 4. Dépendances

`EntityIdSet` (index), `Unit` (champ `EntityId` @`+0x14C`), `Array`.

---

## 5. Points d'entrée

| Objectif | Point |
|---|---|
| ajouter une unité | `Add(Unit)` |
| retirer | `Remove(uint)` / `Remove(Unit)` |
| lire par id | `get_Item` (lève) / `TryGet` (sûr) |
| lire le span | `AsSpan` |
| lire les ids | `EntityIds` |
| vider | `Clear` |

---

## 6. Contraintes

- l'ordre des `Unit` n'est **pas** stable (swap-remove).
- `get_Item` lève `KeyNotFoundException` si l'id est absent.
- `_version++` à chaque mutation réussie.
- une `Unit` déjà présente est **remplacée** (même id, nouvel objet).
- pas de thread-safety.

---

## 7. Exemples techniques

```csharp
var units = new UnitSet(capacity: 2048);
units.Add(unit);

if (units.TryGet(entityId, out Unit u)) { /* ... */ }

ReadOnlySpan<Unit> span = units.AsSpan;
ReadOnlySpan<uint> ids  = units.EntityIds;

units.Remove(entityId);
```

---

## 8. Recettes

**Observer** : `python -u il2cpp_disasm.py 0x183C6C280 0x183C6C380 0x183C6C550 0x183C6C790`.

**Reproduire** : ajouter 2 unités, retirer la première, vérifier que le dernier
élément a pris sa place (swap-remove).

---

## 9. Preuves et état

| Affirmation | Niveau | Preuve |
|---|---|---|
| `_units@0x10`, `_entityIds@0x18`, `_version@0x20` | prouvé | `0x183C6C280` |
| `Add` = `_entityIds.Add` + `_units[index]` | prouvé | `0x183C6C280` |
| `Remove` = swap-remove | prouvé | `0x183C6C550` |
| `get_Item` lève | prouvé | `0x1825DF1E0` → `0x183782430` |
| `TryGet` sûr | prouvé | `0x183C6C380` |

**État** : complet.

---

## 10. Réimplémentation (code propre)

### 10.1 `Add` / `Remove`

```csharp
public bool Add(Unit unit)
{
    bool added = _entityIds.Add(unit.EntityId, out int index);
    _units[index] = unit;                 // écrit même si l'id existait déjà
    if (added) _version++;
    return added;
}

public bool Remove(uint entityId)
{
    if (_entityIds.Lookup(entityId, out int index) != LookupResult.Found) return false;

    _entityIds.RemoveUnchecked(entityId, index);
    // swap-remove dans _units
    _units[index] = _units[_entityIds.Count];
    Array.Clear(_units, _entityIds.Count, 1);
    _version++;
    return true;
}

public bool Remove(Unit unit) => Remove(unit.EntityId);
```

### 10.2 `TryGet` / `Contains` / `get_Item` / `Clear`

```csharp
public bool TryGet(uint entityId, out Unit unit)
{
    if (_entityIds.Lookup(entityId, out int index) != LookupResult.Found)
    { unit = null; return false; }
    unit = _units[index];
    return unit != null;
}

public bool Contains(uint entityId) => _entityIds.Contains(entityId);
public bool Contains(Unit unit)     => Contains(unit.EntityId);

public Unit this[in uint entityId]
{
    get
    {
        int index = _entityIds.GetIndex(entityId);   // lève KeyNotFoundException si absent
        return _units[index];
    }
}

public void Clear()
{
    Array.Clear(_units, 0, _units.Length);
    _entityIds.Clear();
    _version++;
}
```

### 10.3 Vues

```csharp
public ReadOnlySpan<Unit>   AsSpan    => _units.AsSpan(0, _entityIds.Count);
public ReadOnlySpan<uint>   EntityIds => _entityIds.Values;
public IReadOnlySet<uint>   EntitySet => _entityIds;
public int Count => _entityIds.Count;
```

### 10.4 Opérations d'ensembles (versions `uint`)

Délèguent à `_entityIds` :

```csharp
public void UnionWith(IEnumerable<uint> other)       => _entityIds.UnionWith(other);
public void IntersectWith(IEnumerable<uint> other)   => _entityIds.IntersectWith(other);
public void ExceptWith(IEnumerable<uint> other)      => _entityIds.ExceptWith(other);
public void SymmetricExceptWith(IEnumerable<uint> o) => _entityIds.SymmetricExceptWith(o);
public bool IsSubsetOf(IEnumerable<uint> other)      => _entityIds.IsSubsetOf(other);
public bool IsSupersetOf(IEnumerable<uint> other)    => _entityIds.IsSupersetOf(other);
public bool Overlaps(IEnumerable<uint> other)        => _entityIds.Overlaps(other);
public bool SetEquals(IEnumerable<uint> other)       => _entityIds.SetEquals(other);
public void CopyTo(uint[] array, int arrayIndex)     => _entityIds.CopyTo(array, arrayIndex);
```

### 10.5 Opérations d'ensembles (versions `Unit`)

Mappent `Unit → EntityId` ; les variantes `UnitSet` sont plus rapides que les
`IEnumerable<Unit>`.

```csharp
public void UnionWith(UnitSet other)
{
    foreach (Unit u in other)
    {
        bool added = _entityIds.Add(u.EntityId, out int index);
        _units[index] = u;
        if (added) _version++;
    }
}

public void ExceptWith(UnitSet other)
{
    foreach (Unit u in other) Remove(u.EntityId);
}

public void IntersectWith(IEnumerable<Unit> other)
{
    var keep = new HashSet<uint>();
    foreach (Unit u in other) keep.Add(u.EntityId);
    for (int i = _entityIds.Count - 1; i >= 0; i--)
        if (!keep.Contains(_entityIds.Values[i]))
            Remove(_entityIds.Values[i]);
    // le binaire compacte ensuite _units (Array.Clear des slots libérés)
}

public void SymmetricExceptWith(IEnumerable<Unit> other)
{
    foreach (Unit u in other)
        if (!Remove(u.EntityId)) Add(u);
}

public bool IsSubsetOf(UnitSet other)
{
    if (Count > other.Count) return false;
    foreach (Unit u in this)
        if (!other.Contains(u.EntityId)) return false;
    return true;
}

public bool IsSupersetOf(UnitSet other) => other.IsSubsetOf(this);

public bool Overlaps(UnitSet other)
{
    foreach (Unit u in this)
        if (other.Contains(u.EntityId)) return true;
    return false;
}

public bool SetEquals(UnitSet other)
{
    if (Count != other.Count) return false;
    foreach (Unit u in this)
        if (!other.Contains(u.EntityId)) return false;
    return true;
}
```

**Preuves** : `UnionWith(Unit)` `0x183C6C7E0`, `ExceptWith(Unit)` `0x183C6CB10`,
`IntersectWith(Unit)` `0x183C6CCE0` (utilise `Array.Clear`), `SymmetricExceptWith`
`0x183C6DC40`/`0x183C6DD80`, `IsSubsetOf` `0x183C6D3C0`/`0x183C6D3F0`,
`IsSupersetOf` `0x183C6D5E0`/`0x183C6D610`, `Overlaps` `0x183C6D800`/`0x183C6D830`,
`SetEquals` `0x183C6DA20`/`0x183C6DA50`. Les variantes `IEnumerable<Unit>` de
ces opérations **sélectionnent `EntityId`** (`Select(u => u.EntityId)`, visible
comme un appel de délégué `Func<Unit,uint>`) puis délèguent aux versions `uint`.

### 10.6 `Enumerator`

```csharp
public struct Enumerator : IEnumerator<Unit>
{
    private readonly UnitSet _set;
    private readonly int _version;
    private int _index;
    private Unit _current;

    public bool MoveNext()
    {
        if (_version != _set._version) throw new InvalidOperationException(
            "Collection was modified; enumeration operation may not execute");
        if (++_index >= _set.Count) return false;
        _current = _set.AsSpan[_index];
        return true;
    }

    public Unit Current => _current;
    public void Dispose() { }
}
```

### 10.7 `UnitSetDebugView`

```csharp
internal sealed class UnitSetDebugView
{
    private readonly IReadOnlyUnitSet _unitset;
    public UnitSetDebugView(IReadOnlyUnitSet unitset) => _unitset = unitset;

    [DebuggerBrowsable(DebuggerBrowsableState.RootHidden)]
    public Unit[] View => _unitset.AsSpan.ToArray();
}
```