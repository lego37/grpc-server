# 13 — `UnitSelectionSet` (+ `LedUnitSet`, `Selected*`, `IReadOnlyUnitSelectionSet`)

**Identité** : `Uncapped.Collections.UnitSelectionSet`, `RGame`,
`DiffableCs/RGame/Uncapped/Collections/UnitSelectionSet.cs`.
**Niveau** : **prouvé**.

**Adresses** : ctor `0x183C63A70`, `Add` `0x183C661B0`, `Remove` `0x183C66610`,
`Clear` `0x183C66C50`, `UnionWith` `0x183C66EC0`/`0x183C670E0`,
`ExceptWith` `0x183C67560`/`0x183C67780`,
`SymmetricExceptWith` `0x183C67B40`/`0x183C68270`,
`IntersectWith` `0x183C686A0`/`0x183C68B40`, `get_Count` `0x183C68F00`,
`Contains` `0x183C69200`, `GetEnumerator` `0x183C69370`,
`GetSelectionLeader` `0x183C63DF0`, `PickBestLeader` `0x183C65CD0`,
`CalculateCentermostUnit` `0x183C650E0`,
`FindControlGroupFocusUnit` `0x183C646A0`,
`GetUnitsOfType` `0x183C65810`,
`StreamSubsetByAbilityGroup` `0x183C658A0`, `HasPosition` `0x183C63D30`.

**État** : **complet**.

---

## 1. Rôle et frontière

`UnitSelectionSet` est la **sélection riche** du joueur : un ensemble global
(`_allUnits`) et des **sous-ensembles par type d'unité**
(`_subsetsByType`), plus un **leader**. Elle sait dériver des vues par type et
par aptitude, et choisir un leader « optimal ».

Il **possède** : les ensembles, le leader, le buffer de cluster spatial local.
Il **ne possède pas** : les `Unit` elles-mêmes (ce sont des `entityId`), ni
l'input (`SelectionCircleSystem`, HUD).

`LedUnitSet` = `EntityIdSet` + `Leader`. Les `Selected*` sont des **structs
de vue** (énumérateurs) retournés par les méthodes.

---

## 2. Cartographie

### 2.1 `UnitSelectionSet`

| Offset | Champ | Type |
|---:|---|---|
| `+0x10` | `_recomputeOverallLeader` | `bool` |
| `+0x18` | `_allUnits` | `LedUnitSet` |
| `+0x20` | `_subsetsByType` | `Dictionary<IntKey<UnitType>, LedUnitSet>` |
| `+0x28` | `_localSpatialClusterBuffer` | `ComponentBuffer<UInt32>` |
| `+0x30` | `_localSpatialClusterLookup` | `ComponentLookup` |
| `+0x38` | `_backupLeader` | `uint` |
| `+0x40` | `_staticGameData` | `StaticGameData` |
| `+0x48` | `_simFrames` | `IReadOnlySimFrameCollection` |
| `+0x50` | `_typeResolvableCount` | `int` |
| `+0x54` | `_lastFrameCountRecalculated` | `int` |
| `+0x58` | `<OnlyHQSelected>` | `bool` |

### 2.2 `LedUnitSet`

| Offset | Champ | Type |
|---:|---|---|
| `+0x10` | `<Entities>` | `EntityIdSet` |
| `+0x18` | `<Leader>` | `uint` |
| `+0x1C` | `_lastKnownLeaderId` | `uint` |

`LedUnitSet` implémente `ISet<UInt32>` en déléguant à `Entities` et met à jour
`Leader` si l'ancien disparaît (`UpdateLeaderIfMissing`).

### 2.3 Structs de vue

| Struct | Rôle |
|---|---|
| `SelectedEntitiesOfType` | vue « unités d'un `IntKey<UnitType>` » |
| `SelectedEntitiesOfTypeEnumerator` | énumère les ids de ce type |
| `SelectedEntitiesWithAbility` | vue « unités ayant une `AbilityGroup` » |
| `SelectedEntitiesWithAbilityEnumerator` | énumère les ids |
| `SelectedUnitTypes` | vue « types présents » |
| `SelectedUnitTypesEnumerator` | énumère les `IntKey<UnitType>` |
| `SelectedUnitTypeAndAbilities` | vue `(unitType, abilityId)` |
| `SelectedUnitTypesAndAbilitiesEnumerator` | énumère les couples |

`IReadOnlyUnitSelectionSet` expose `GetSelectionLeader`, `GetUnitsOfType`,
`GetUnitsWithAbility`, `GetUnitTypes`, `GetUnitTypesWithAbility`.

---

## 3. Flux d'exécution

### 3.1 Constructeur — `0x183C63A70`

```text
UnitSelectionSet(StaticGameData staticGameData, IReadOnlySimFrameCollection simFrames):
    _allUnits                       = new LedUnitSet()
    _subsetsByType                  = new Dictionary<IntKey<UnitType>, LedUnitSet>()
    _localSpatialClusterBuffer      = new ComponentBuffer<uint>()
    _localSpatialClusterLookup      = new ComponentLookup(_localSpatialClusterBuffer, maxValue)
    _staticGameData                 = staticGameData
    _simFrames                      = simFrames
```

### 3.2 `Add(uint entityId)` — `0x183C661B0`

```text
type = _simFrames.Current.TypeBuffer[entityId]         // IntKey<UnitType>
cfg  = _staticGameData.GetEntityConfig(type)
if type irrésolu:
    LogError("{0} Gameplay Error : Attempted to select an entity {1} whose type
              cannot be resolved from the current ...")
    return false
if cfg.IsHQ et _allUnits contient déjà une unité non-HQ (ou inverse):
    LogWarning("UnitSelectionSet Gameplay Error (1): Selection set contains both
                HQ and non-HQ units which should no...")
_allUnits.Add(entityId)
sub = _subsetsByType[type] (créé si absent)
sub.Add(entityId)
if !_allUnits.Contains(entityId): LogError("{0} Internal Error: Unit '{1}' was
    just added to the '_allUnits' set but already belongs to the
    '_subsetsByType' set!")
_recomputeOverallLeader = true
```

Messages exacts prouvés (`_collections_methods.txt`) :
`"UnitSelectionSet Gameplay Error (1): ..."`,
`"UnitSelectionSet Gameplay Error (2): ..."`,
`"{0} Internal Error: Unit '{1}' was just added to the "`,
`"'_allUnits' set but already belongs to the '_subsetsByType' set!"`,
`"{0} Gameplay Error : Attempted to select an entity {1} whose type cannot be
resolved from the current..."`.

### 3.3 `Remove(uint entityId)` — `0x183C66610`

Symétrique : retire de `_allUnits` et du sous-ensemble de type, vérifie la
cohérence, et met à jour le leader si nécessaire. Messages :
`"{0} Internal Error: Unit '{1}' was just removed from the "`,
`"'{0}' set but there is no entry in '{1}' for units of type '{2}'!"`,
`"'_allUnits' set but doesn't belong in the '_subsetsByType' set!"`.

### 3.4 `GetSelectionLeader()` — prouvé `0x183C63DF0`

```text
if _recomputeOverallLeader (@0x10):
    leader = PickBestLeader()
    _allUnits.Leader (@0x18 + 0x18) = leader
    _backupLeader (@0x38) = _allUnits.Leader
    _recomputeOverallLeader = false

if HasPosition(@0x18 + Leader): return _allUnits.Leader
if HasPosition(_backupLeader):  return _backupLeader
_backupLeader = PickBestLeader()
return _backupLeader
```

`HasPosition(entityId)` `0x183C63D30` teste la présence dans
`PositionBuffer` de la frame courante.

### 3.5 `PickBestLeader()` — prouvé `0x183C65CD0`

```text
best = 0xFFFFFFFF
bestScore = int.MinValue (0x80000000)
pour chaque unité de _allUnits (@0x20 de LedUnitSet ? non : itération sur _allUnits) :
    si !HasPosition(entityId): continuer
    cfg = staticGameData.GetEntityConfig(unit.UnitType)
    score = cfg[+0x20]                       // champ « priorité » (nom non résolu)
    si best == 0xFFFFFFFF ou score > bestScore:
        best = entityId ; bestScore = score
return best
```

Désassemblage : `mov r14d, 0x80000000` (score initial), `call
EntityConfig.GetEntityConfig`, `mov esi, [rax+0x20]`, comparaison `cmp r14d,
esi`, `jge`. Le champ `+0x20` est un entier de priorité ; son nom exact n'est
pas résolu (voir [`../07_pieges_et_limites.md`](../07_pieges_et_limites.md)).

### 3.6 `CalculateCentermostUnit(ReadOnlySpan<uint> entities)` — prouvé `0x183C650E0`

```text
center = GetCenterPosition(entities)            // 0x183C65450
best = 0xFFFFFFFF
bestDist = +infini (0x1864E4DB0)
pour chaque entityId de entities:
    pos = frame.PositionBuffer.TryGet(entityId)
    si pos présente:
        d = distance²(pos, center)              // appel 0x1809ED7E0
        si d < bestDist: bestDist = d ; best = entityId
return best
```

### 3.7 `FindControlGroupFocusUnit(Vector3 refPosition)` — `0x183C646A0`

Utilise `ValidateClusterSubsets` et `CalculateCentermostUnit` sur le
sous-ensemble du cluster le plus proche de `refPosition`, après avoir rempli
un `CollectionPool<List<uint>, uint>`.

### 3.8 `GetUnitsOfType(IntKey<UnitType>)` — prouvé `0x183C65810`

```text
return new SelectedEntitiesOfType(this, unitType)   // struct (this, unitType)
```

### 3.9 `StreamSubsetByAbilityGroup(AbilityGroup, UnitSelectionSet destination)` — prouvé `0x183C658A0`

```text
destination.Clear()
foreach ((unitType, abilityId) in
         new SelectedUnitTypesAndAbilitiesEnumerator(this, abilityGroup)):
    set = destination._subsetsByType.TryGet(unitType)
    if set == null:
        set = new LedUnitSet()
        destination._subsetsByType[unitType] = set
    set.Entities.Add(entityId?)                       // via UnionWith
    destination._allUnits.UnionWith(set)
destination._recomputeOverallLeader = true
```

Désassemblage : `Clear()` sur `destination`, construction de
`SelectedUnitTypesAndAbilitiesEnumerator`, `new LedUnitSet()`,
`UnionWith(LedUnitSet)` sur `_allUnits` et sur le sous-ensemble, puis
`_recomputeOverallLeader`.

### 3.10 `get_Count` — prouvé `0x183C68F00`

```text
if _lastFrameCountRecalculated (@0x54) != current frame:
    recalculer _typeResolvableCount (@0x50) en comptant les unités dont HasType
    _lastFrameCountRecalculated = current frame
return _typeResolvableCount
```

Si aucune frame courante : `LogError("Timing error: attempt to access
UnitSelectionSet.Count before obtaining a current sim frame. Are you...")`.

### 3.11 `Clear` / opérations d'ensembles

`Clear` `0x183C66C50` vide `_allUnits` et `_subsetsByType`, invalide les
énumérateurs (`ThrowInvalidOperationException_InvalidOperation_EnumFailedVersion`).
`UnionWith`/`ExceptWith`/`SymmetricExceptWith`/`IntersectWith` existent en
versions `IEnumerable<uint>` et `UnitSelectionSet` (plus rapides, avec
`UpdateLeaderIfMissing`).

---

## 4. Dépendances

`LedUnitSet`, `EntityIdSet`, `Dictionary<IntKey<UnitType>, LedUnitSet>`,
`ComponentBuffer<uint>`, `ComponentLookup`, `StaticGameData` (`GetEntityConfig`),
`IReadOnlySimFrameCollection` (`PositionBuffer`, `TypeBuffer`), `Unit`,
`AbilityGroup`, `IntKey<UnitType>`.

---

## 5. Points d'entrée

| Objectif | Point |
|---|---|
| sélectionner | `Add(entityId)` |
| désélectionner | `Remove(entityId)` |
| vider | `Clear()` |
| leader | `GetSelectionLeader()` |
| unités d'un type | `GetUnitsOfType(type)` |
| unités avec aptitude | `GetUnitsWithAbility(group)` |
| sous-ensemble par aptitude | `StreamSubsetByAbilityGroup(group, dest)` |
| centre d'un groupe | `CalculateCentermostUnit(span)` |
| focus de contrôle | `FindControlGroupFocusUnit(pos)` |
| compter (avec frame) | `get_Count` |

---

## 6. Contraintes

- `Add`/`Remove` exigent une **frame courante** (`TypeBuffer`) et un
  `EntityConfig` résoluble.
- On ne peut **pas** mélanger HQ et non-HQ dans une même sélection.
- `get_Count` exige une frame courante, sinon log d'erreur de timing.
- `_subsetsByType` est un `Dictionary` : l'ordre des types n'est pas stable.
- le leader peut être `0xFFFFFFFF` (aucun candidat avec position).
- `StreamSubsetByAbilityGroup` **vide** la destination avant de la remplir.
- pas de thread-safety.

---

## 7. Exemples techniques

```csharp
var selection = new UnitSelectionSet(staticGameData, simFrames);

selection.Add(entityId);
uint leader = selection.GetSelectionLeader();

foreach (uint id in selection.GetUnitsOfType(hqType)) { /* ... */ }
foreach (uint id in selection.GetUnitsWithAbility(group)) { /* ... */ }

var subset = new UnitSelectionSet(staticGameData, simFrames);
selection.StreamSubsetByAbilityGroup(group, subset);

uint center = selection.CalculateCentermostUnit(spanOfIds);
```

---

## 8. Recettes

**Observer** : `python -u il2cpp_disasm.py 0x183C63DF0 0x183C65CD0 0x183C650E0 0x183C658A0 0x183C661B0 0x183C68F00`.

**Reproduire un leader** : sélectionner 3 unités de scores différents, appeler
`GetSelectionLeader`, vérifier que l'unité de plus grand `EntityConfig+0x20`
est choisie.

---

## 9. Preuves et état

| Affirmation | Niveau | Preuve |
|---|---|---|
| champs et offsets | prouvé | dump managé |
| `GetSelectionLeader` (`_recomputeOverallLeader`, `_backupLeader`) | prouvé | `0x183C63DF0` |
| `PickBestLeader` (score `EntityConfig+0x20`) | prouvé | `0x183C65CD0` |
| `CalculateCentermostUnit` | prouvé | `0x183C650E0` |
| `StreamSubsetByAbilityGroup` | prouvé | `0x183C658A0` |
| messages d'erreur | prouvé | `0x183C661B0`, `0x183C66610`, `0x183C68F00` |
| `LedUnitSet` (`Leader`, `_lastKnownLeaderId`) | prouvé | dump managé |

**État** : complet.