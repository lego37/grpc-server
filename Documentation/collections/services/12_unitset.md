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