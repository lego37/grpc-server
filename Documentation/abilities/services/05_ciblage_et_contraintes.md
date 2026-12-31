# services/05 — Ciblage et contraintes

**Namespace** : `Uncapped`. **État** : **complet**.

| Type | Champs (offset) | Rôle |
|---|---|---|
| `TargetAbilityConstraintConfig` | `RequiredFilter`@0x10, `TargetFilter`@0x18, `Range`@0x20, `ActivatedArmyFilterType`@0x24 | contrainte runtime |
| `TargetAbilityConstraintDefinition` | idem (asset) | contrainte authorée |
| `TargetPriorityFilter` | `Filter`@0x0, `LowThreat`@0x8 | priorité |
| `TargetPriorityFilterConfig` | `TargetFilters`@0x10 | liste |
| `TargetPriorityFilterTable` | — | catalogue |
| `TargetPriorityFilterType` | `Name`@0x18, `TargetFilters`@0x20 | asset nommé |
| `TargetState` | enum `[Flags]` | `None=0`, `BeingTargeted=1` |
| `BestPositionResult` | `BestPosition`@0x0, `NearestExpansion`@0xC | résultat de placement |
| `ExecuteTargetGroundCommand` | `CastersByType`@0x10, `Position`@0x18, `Queued`@0x24, `_mapPerspective`@0x28 | commande sol |
| `ExecuteTargetUnitCommand` | `CastersByType`@0x10, `TargetId`@0x18, `Queued`@0x1C, `IsFocusFire`@0x1D, `IsStickyPriorityTarget`@0x1E | commande unité |
| `ITargetAbility` | interface `ExcludesSelf` | cible |
| `ITargetConstrainedAbility` | interface `TargetAbilityConstraint` | contrainte |
| `IUnitPlacementAbility` | interface | placement |
| `IUnitTargetInputData` | interface `Target` | entrée ciblée |

---

## Comportement

- **Filtres** : `LabelFilter` (voir [`07_couts_et_charges.md`](07_couts_et_charges.md))
  teste `RequiredLabels`/`ExcludedLabels`.
- **Proto → config** : `TargetAbilityConstraintConfig.FromProto` (`0x1837B5C70`) —
  `Range = (float)proto.range * 2^-32` ; `ActivatedArmyFilterType` direct.
- **Priorité** : `TargetPriorityFilterConfig.FromProto` (`0x183E72B10`) remplit
  la liste via `TargetPriorityFilter.FromProto` (`0x183E72A00`).
- **Validation unité** : `TargetUnitAbilityCaster.TargetPassesRuntimeConstraint`
  (`0x1837ACFC0`).
- **Placement** : `BestPositionResult` est rempli par
  `PlaceUnitAbilityCaster.ProcessMapInput` (`0x1837A6580`) après recherche sur
  une grille (`SearchWidth = 15`) et filtrage des obstacles.
- **Commandes** : `ExecuteTargetUnitCommand.ToProto` et
  `ExecuteTargetGroundCommand.ToProto` produisent `GamePb.InputAction`
  (voir [`08_commandes_et_entrees.md`](08_commandes_et_entrees.md)).

---

## `ArmyFilterType`

`Any=0`, `SelfOnly=1`, `AllyOnly=2`, `SelfAndAlly=3`, `Enemy=4`.

---

## Réimplémentation

```csharp
public readonly struct TargetAbilityConstraintConfig
{
    public readonly LabelFilter RequiredFilter;   // +0x10
    public readonly LabelFilter TargetFilter;     // +0x18
    public readonly float Range;                  // +0x20
    public readonly ArmyFilterType ActivatedArmyFilterType; // +0x24
}

public bool TargetPassesRuntimeConstraint(TargetAbilityConstraintConfig c)
{
    var labels = _unitLabelCache.TryGet(CurrentFrame, _targetEntity);
    return c.TargetFilter.Passes(labels);
}
```

---

## Preuves

| Affirmation | Niveau | Preuve |
|---|---|---|
| `FromProto` (range × 2^-32) | prouvé | `0x1837B5C70` |
| filtre de priorité | prouvé | `0x183E72B10` |
| validation runtime | prouvé | `0x1837ACFC0` |
| `BestPositionResult` | prouvé | `_abilities_api.txt` + `0x1837A6580` |

**État** : complet.

---

## Voir aussi

- [`../11_ciblage_et_filtres.md`](../11_ciblage_et_filtres.md)
- [`08_commandes_et_entrees.md`](08_commandes_et_entrees.md)
- [`../annexes/protos.md`](../annexes/protos.md)