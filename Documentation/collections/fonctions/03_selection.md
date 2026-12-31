# 03 — Sélection et leader (`UnitSelectionSet`)

**Rôle** : algorithmes de sélection, de choix de leader et de calcul de
centre.
**Niveau** : **prouvé**.

| Méthode | VA |
|---|---|
| `UnitSelectionSet.GetSelectionLeader()` | `0x183C63DF0` |
| `UnitSelectionSet.PickBestLeader()` | `0x183C65CD0` |
| `UnitSelectionSet.CalculateCentermostUnit(ReadOnlySpan<uint>)` | `0x183C650E0` |
| `UnitSelectionSet.FindControlGroupFocusUnit(Vector3)` | `0x183C646A0` |
| `UnitSelectionSet.StreamSubsetByAbilityGroup(AbilityGroup, UnitSelectionSet)` | `0x183C658A0` |
| `UnitSelectionSet.GetUnitsOfType(IntKey<UnitType>)` | `0x183C65810` |
| `UnitSelectionSet.HasPosition(uint)` | `0x183C63D30` |
| `UnitSelectionSet.Add(uint)` | `0x183C661B0` |
| `UnitSelectionSet.Remove(uint)` | `0x183C66610` |
| `UnitSelectionSet.get_Count()` | `0x183C68F00` |

---

## 1. `GetSelectionLeader()` — `0x183C63DF0`

```text
if _recomputeOverallLeader:                 // +0x10
    leader = PickBestLeader()
    _allUnits.Leader = leader               // LedUnitSet.Leader @+0x18
    _backupLeader = _allUnits.Leader        // +0x38
    _recomputeOverallLeader = false

if HasPosition(_allUnits.Leader):   return _allUnits.Leader
if HasPosition(_backupLeader):      return _backupLeader
_backupLeader = PickBestLeader()
return _backupLeader
```

`_recomputeOverallLeader` est mis à `true` par `Add`/`Remove` et les
opérations d'ensembles. Le leader retourné est `0xFFFFFFFF` si aucun candidat
n'a de position.

## 2. `PickBestLeader()` — `0x183C65CD0`

```text
best = 0xFFFFFFFF
bestScore = int.MinValue                    // mov r14d, 0x80000000
pour chaque unité de _allUnits:
    if !HasPosition(entityId): continuer
    cfg   = staticGameData.GetEntityConfig(unit.UnitType)
    score = cfg.LeaderPriority                // = champ EntityConfig+0x20 (prouvé)
    if best == 0xFFFFFFFF or score > bestScore:
        best = entityId ; bestScore = score
return best
```

Le score provient du champ `+0x20` de l'`EntityConfig` de l'unité.

## 3. `CalculateCentermostUnit(ReadOnlySpan<uint>)` — `0x183C650E0`

```text
center = GetCenterPosition(entities)         // 0x183C65450
best = 0xFFFFFFFF
bestDist = +infini                           // 0x1864E4DB0
pour chaque entityId de entities:
    if frame.PositionBuffer.TryGet(entityId) is Vector3 pos:
        d = distance²(pos, center)           // 0x1809ED7E0
        if d < bestDist: bestDist = d ; best = entityId
return best
```

## 4. `FindControlGroupFocusUnit(Vector3)` — `0x183C646A0`

```text
ValidateClusterSubsets()
unité = CalculateCentermostUnit(span des unités du cluster le plus proche de refPosition)
```

Utilise un `CollectionPool<List<uint>, uint>` pour ne pas allouer.

## 5. `StreamSubsetByAbilityGroup(group, destination)` — `0x183C658A0`

```text
destination.Clear()
pour (unitType, abilityId) dans
      SelectedUnitTypesAndAbilitiesEnumerator(this, group):
    set = destination._subsetsByType.TryGet(unitType)
    if set == null:
        set = new LedUnitSet()
        destination._subsetsByType[unitType] = set
    set.UnionWith(unités)            // LedUnitSet
    destination._allUnits.UnionWith(set)
destination._recomputeOverallLeader = true
```

> La destination est **vidée** avant remplissage.

## 6. `GetUnitsOfType(type)` — `0x183C65810`

```text
return new SelectedEntitiesOfType(this, type)     // struct de vue
```

## 7. `HasPosition(uint)` — `0x183C63D30`

Teste si la frame courante (`_simFrames.Current`) a une entrée dans
`PositionBuffer` pour cet id.

## 8. `get_Count()` — `0x183C68F00`

```text
if _lastFrameCountRecalculated != frame courante:
    _typeResolvableCount = compter les unités dont HasType
    _lastFrameCountRecalculated = frame courante
return _typeResolvableCount
```

Si aucune frame : `LogError("Timing error: attempt to access
UnitSelectionSet.Count before obtaining a current sim frame. Are you...")`.

---

## 9. Pièges

- `GetSelectionLeader` peut renvoyer `0xFFFFFFFF`.
- `PickBestLeader` ignore les unités sans position.
- `CalculateCentermostUnit` est en distance **au carré** (pas de `sqrt`).
- `StreamSubsetByAbilityGroup` détruit le contenu de la destination.
- `get_Count` dépend de la frame courante.

---

## 10. Preuves

| Fait | VA |
|---|---|
| leader recompute + backup | `0x183C63DF0` |
| score `EntityConfig+0x20` | `0x183C65CD0` |
| centre via `PositionBuffer` | `0x183C650E0` |
| sous-ensemble par aptitude | `0x183C658A0` |
| messages d'erreur | `0x183C661B0`, `0x183C68F00` |

**État** : complet.