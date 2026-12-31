# services/07 — Coûts, charges, prérequis et filtres

**Namespace** : `Uncapped` (+ `GamePb` pour les protos). **État** : **complet**.

| Type | Champs (offset) | Rôle |
|---|---|---|
| `ResourceCost` | `_healthPercent`@0x10, `_primaryResource`@0x14, `_secondaryResource`@0x18 | coût |
| `Charges` | `_maxNumberOfCharges`@0x10, `_startingNumberOfCharges`@0x14, `_chargeCooldownTime`@0x18, `_useLifetimeLimit`@0x1C, `_lifetimeRecharges`@0x20 | charges |
| `Prerequisite` | `_requiredFilter`@0x10, `_techBuilding`@0x18, `_techTier`@0x1C | tech |
| `LabelFilter` | hérite `GenericLabelFilter<EntityLabel>` | filtre |
| `GenericLabelFilter` | `RequiredLabels`, `ExcludedLabels`, caches `SparseSet` | filtre générique |
| `UnitPlacementRules` | `_blockingRadius`@0x10, `_validPlacementRadius`@0x14, `_placementNeedsVision`@0x1C, `_useGridLockedPlacementRules`@0x1D, `_randomRotationRangeDeg`@0x20, couleurs@0x24..0x2C, `_previewPrefab`@0x30 | placement |
| `AbilityCostResult` | `HasEnoughPrimaryResource`@0x0, `HasEnoughSecondaryResource`@0x1, `HasEnoughSupply`@0x2 | résultat |
| `SimAbilityChargeExtensions` | — (extension) | charges runtime |

---

## Comportement prouvé

### `ResourceCost`

- `PrimaryResourceMax = SecondaryResourceMax = 10000` ;
- `ToProto()` convertit en `long` ; `FromProto` remplit `+0x10/+0x14/+0x18`.

### `Charges`

- `_maxNumberOfCharges` et `_startingNumberOfCharges` bornés `[0,10]` à
  l'édition ;
- `_chargeCooldownTime` secondes (`[0,1000]`) ;
- `_useLifetimeLimit` + `_lifetimeRecharges` limitent les recharges.

### `Prerequisite`

- `_requiredFilter` (`LabelFilter`) + `_techBuilding`/`_techTier` ;
- `IsNone` : aucun prérequis.

### `LabelFilter`

- `RequiredLabels` / `ExcludedLabels` (`IntKey<TElement>[]`) ;
- `RequiredLabelSet`/`ExcludedLabelSet` : `IReadOnlySparseSet` cachés ;
- `Passes(label)` / `PassesFilter(labels[])` ;
- `FromProto(GamePb.LabelFilter)`.

### `UnitPlacementRules`

- `GetConfirmationColor(isValidPlacement, hasEnoughResources)` ;
- `InitializeFromConfig(UnitPlacementRules fromUnitDefinition, EntityConfig entityConfig)`.

### `SimAbilityChargeExtensions`

Voir [`../12_couts_charges_et_cooldowns.md`](../12_couts_charges_et_cooldowns.md) §4.

---

## Réimplémentation

```csharp
public sealed class ResourceCost
{
    public const int PrimaryResourceMax = 10000;
    public const int SecondaryResourceMax = 10000;
    public float HealthPercent;     // +0x10
    public int PrimaryResource;     // +0x14
    public int SecondaryResource;   // +0x18
}

public sealed class Charges
{
    public int MaxNumberOfCharges;       // +0x10
    public int StartingNumberOfCharges;  // +0x14
    public float ChargeCooldownTime;     // +0x18
    public bool UseLifetimeLimit;        // +0x1C
    public int LifetimeRecharges;        // +0x20
}
```

---

## Preuves

| Affirmation | Niveau | Preuve |
|---|---|---|
| champs/offsets | prouvé | `_abilities_api.txt` |
| bornes d'édition | prouvé | `ResourceCost.cs`, `Charges.cs` |
| `MetCost` | prouvé | `0x183E6BB90` |
| `CanCast(charge)` | prouvé | `0x183E5AE80` |

**État** : complet.

---

## Voir aussi

- [`../12_couts_charges_et_cooldowns.md`](../12_couts_charges_et_cooldowns.md)
- [`../fonctions/04_metcost_et_can_cast.md`](../fonctions/04_metcost_et_can_cast.md)