# 11 — Ciblage et filtres

**Rôle** : contraintes de cible, filtres de labels, priorité de ciblage et
placement d'unité.

---

## 1. `TargetAbilityConstraintConfig` (runtime)

| Offset | Champ | Type |
|---:|---|---|
| `+0x10` | `RequiredFilter` | `LabelFilter` |
| `+0x18` | `TargetFilter` | `LabelFilter` |
| `+0x20` | `Range` | float |
| `+0x24` | `ActivatedArmyFilterType` | `ArmyFilterType` |

`FromProto(TargetAbilityConstraint)` (`0x1837B5C70`) :

```text
RequiredFilter.LoadFrom(proto.requiredFilter)          // proto +0x18
TargetFilter.LoadFrom(proto.targetFilter)              // proto +0x20
Range = (float)proto.range * 2^-32                     // constante 0x1864E3F74
ActivatedArmyFilterType = proto.activatedArmyFilter     // proto +0x30
```

## 2. Proto `TargetAbilityConstraint`

| # | Champ | Type |
|---:|---|---|
| 1 | `RequiredFilter` | `LabelFilter` |
| 2 | `TargetFilter` | `LabelFilter` |
| 3 | `Range` | `long` |
| 5 | `ActivatedArmyFilter` | `uint` (`ArmyFilterType`) |

## 3. `ArmyFilterType`

`Any = 0`, `SelfOnly = 1`, `AllyOnly = 2`, `SelfAndAlly = 3`, `Enemy = 4`.

## 4. `LabelFilter` / `GenericLabelFilter<TEntityLabel>`

- `RequiredLabels : IntKey<TElement>[]`, `ExcludedLabels : IntKey<TElement>[]` ;
- `RequiredLabelSet` / `ExcludedLabelSet` : `IReadOnlySparseSet` mis en cache ;
- `Passes(IntKey<TElement>)` / `PassesFilter(IntKey<TElement>[])` ;
- `HasNoLabels` ;
- `FromProto(GamePb.LabelFilter)`.

C'est le mécanisme de filtrage partagé par `Prerequisite`, contraintes de
ciblage, `AttackModifier` et `ModifierConfig`.

## 5. Priorité de ciblage

| Type | Rôle |
|---|---|
| `TargetPriorityFilter` (struct) | `Filter` `LabelFilter` `+0x0`, `LowThreat` bool `+0x8` |
| `TargetPriorityFilterConfig` | `TargetFilters : TargetPriorityFilter[]` `+0x10` |
| `TargetPriorityFilterTable` | catalogue d'assets |
| `TargetPriorityFilterType` | asset `Name` + `TargetFilters[]` |

Proto `TargetPriorityFilter` : `filter` 1, `lowThreat` 2.
Proto `TargetPriorityFilterConfig` : `key` 1, `targetPriorityFilters` 2.

`FromProto` (`0x183E72B10`) remplit la liste et appelle
`TargetPriorityFilter.FromProto` (`0x183E72A00`) pour chaque entrée.

## 6. Validation runtime (caster unité)

`TargetUnitAbilityCaster.TargetPassesRuntimeConstraint(constraint)` —
`0x1837ACFC0` :

```text
labels = UnitLabelCache.TryGet(frame, _targetEntity)         // 0x1804CD9F0
return constraint.TargetFilter.Passes(labels)                // 0x1817D17C0
```

Le caster d'unité combine :
1. hit-test (`ProcessPointerInput` `0x1837AB660`),
2. `excludeSelf` (champ `+0x1C`),
3. `TargetPassesRuntimeConstraint`,
4. `GetCasters(units, abilityId, excludeSelf)` (`0x1837ACDE0`).

## 7. `TargetState`

`[Flags]` : `None = 0`, `BeingTargeted = 1`. Marque une entité actuellement
ciblée (utilisé par l'UI/les systèmes de présentation).

## 8. Placement d'unité

`PlaceUnitAbilityCaster` (`0x1837A2F00` ctor, `0x1837A6580` `ProcessMapInput`) :

- `UnitPlacementRules` (asset) : `BlockingRadius` `+0x10`,
  `ValidPlacementRadius` (`FloatInfiniteOption`) `+0x14`,
  `PlacementNeedsVision` `+0x1C`, `UseGridLockedPlacementRules` `+0x1D`,
  `RandomRotationRangeDeg` `+0x20`, couleurs
  (`ValidColor`/`InvalidPlacementColor`/`InsufficientResourcesColor`) `+0x24..+0x2C`,
  `PreviewPrefab` `+0x30`.
- `PlaceUnitAbilityCaster` maintient un `BestPositionResult`
  (`BestPosition` `Nullable<Vector2>`, `NearestExpansion`, `Center`, `Radius`),
  une grille de recherche (`SearchWidth = 15`), une liste d'obstacles
  (`PlacementCircle2`), et un preview (GameObject + matériaux poolés).
- `ProcessMapInput` : vérifie les règles, calcule la meilleure position, met à
  jour la couleur de confirmation, produit un `CasterInputResult`.

`IUnitPlacementAbility` expose `UnitType`, `ResourceCost`, `SupplyCost`,
`UnitPlacementRules`.

## 9. Alertes et confirmation

| Type | Rôle |
|---|---|
| `ConfirmationColor` | couleur de confirmation (valid/invalid/insufficient) |
| `ConfirmationWidgetPool` | widgets d'alerte (partagé casters) |
| `AlertType` | type d'alerte minimap (`AbilityGroup.MinimapAlertType`) |
| `InvalidUnitPlacementSignal` | signal d'échec de placement ([`../signals/`](../signals/README.md)) |

## 10. Voir aussi

- [`09_modele_de_donnees.md`](09_modele_de_donnees.md)
- [`services/05_ciblage_et_contraintes.md`](services/05_ciblage_et_contraintes.md)
- [`annexes/protos.md`](annexes/protos.md)