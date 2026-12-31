# fonctions/05 — Ciblage et placement

**Rôle** : prouver la validation de cible et le calcul de placement.

**État** : **complet**.

---

## 1. `TargetUnitAbilityCaster.TargetPassesRuntimeConstraint` — `0x1837ACFC0`

```asm
mov  rax,[rbx+0x58]        ; _simulation
mov  r8,[rax+0x148]        ; IReadOnlySimFrameCollection
call 0x180014140           ; cast -> IReadOnlySimFrameComponentBuffers
mov  r9d,[rbx+0x50]        ; _targetEntity
call 0x1804CD9F0           ; UnitLabelCache.TryGet(buffers, entity) -> labels
...
mov  rdi,[rdi+0x18]        ; constraint.TargetFilter
mov  r8,[rip+…]            ; TypeInfo LabelFilter
call 0x1817D17C0           ; LabelFilter.Passes(...)
```

**Algorithme** : `constraint.TargetFilter.Passes(labels de la cible)`.

## 2. `TargetUnitAbilityCaster.ProcessPointerInput` — `0x1837AB660`

1. hit-test sur les unités à la position (`_rayHitCache` de `TargetAbilityCaster`) ;
2. rejet de soi si `excludeSelf` (`+0x1C`) ;
3. `TargetPassesRuntimeConstraint` (`0x1837ACFC0`) ;
4. `GetCasters(units, abilityId, excludeSelf)` (`0x1837ACDE0`) ;
5. construit `ExecuteTargetUnitCommand(CastersByType, targetId, queued,
   isFocusFire, isStickyPriorityTarget)`.

## 3. `TargetGroundAbilityCaster.ProcessMapInput` — `0x1837AA690`

1. hit-test sol (`TargetAbilityCaster.HitTestGround` / `HitTestLayer`) ;
2. feedback via `ConfirmationWidgetPool` ;
3. construit `ExecuteTargetGroundCommand(CastersByType, position,
   mapPerspective, queued)`.

## 4. Placement — `PlaceUnitAbilityCaster.ProcessMapInput` — `0x1837A6580`

```text
1. lit les ressources courantes (_currentPrimaryResource/_currentSecondaryResource/
   _currentAvailableSupply) et le cadre de la carte (SimMap)
2. recherche une position valide :
      SearchWidth = 15, _searchOffsets, _filteredPlacementPositions
      obstacles : List<PlacementCircle2> _potentialPlacementObstacles
3. construit un BestPositionResult { BestPosition, NearestExpansion, Center, Radius }
4. applique UnitPlacementRules (rayon, vision, grille, couleur)
5. met a jour le preview (GameObject + materiaux) et renvoie un CasterInputResult
```

`UnitPlacementRules.GetConfirmationColor(isValidPlacement, hasEnoughResources)`
choisit la couleur ; `InvalidUnitPlacementSignal` est posté en cas d'échec
([`../signals/`](../../signals/README.md)).

## 5. Réimplémentation (validation unité)

```csharp
public bool TargetPassesRuntimeConstraint(TargetAbilityConstraintConfig c)
{
    var labels = _unitLabelCache.TryGet(Simulation.CurrentFrame, _targetEntity);
    return c.TargetFilter != null && c.TargetFilter.Passes(labels);
}
```

## 6. Preuves

| Affirmation | Niveau | Preuve |
|---|---|---|
| filtre runtime | prouvé | `0x1837ACFC0` |
| hit-test unité/sol | prouvé | `0x1837AB660` / `0x1837AA690` |
| grille de placement (15) | prouvé | `PlaceUnitAbilityCaster.SearchWidth = 15` |

**État** : complet.

---

## 7. Voir aussi

- [`../11_ciblage_et_filtres.md`](../11_ciblage_et_filtres.md)
- [`../services/05_ciblage_et_contraintes.md`](../services/05_ciblage_et_contraintes.md)