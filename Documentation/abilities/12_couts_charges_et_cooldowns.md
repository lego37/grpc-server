# 12 — Coûts, charges et cooldowns

**Rôle** : prouver et réimplémenter la validation des ressources, des charges,
des prérequis et du cast répété.

---

## 1. `AbilityCostResult` (struct)

| Offset | Champ | Type |
|---:|---|---|
| `+0x0` | `HasEnoughPrimaryResource` | bool |
| `+0x1` | `HasEnoughSecondaryResource` | bool |
| `+0x2` | `HasEnoughSupply` | bool |

## 2. `AbilityConfig.MetCost` — `0x183E6BB90`

```csharp
public bool MetCost(ArmyResources resources, uint armyId, out AbilityCostResult result)
{
    ResourceCost cost = GetResourceCost(armyId);
    result.HasEnoughPrimaryResource   = resources.GetUint(0)   >= cost.PrimaryResource;
    result.HasEnoughSecondaryResource = resources.GetUint(4)   >= cost.SecondaryResource;
    int availableSupply = (int)resources.GetUint(0xC) - (int)resources.GetUint(8);
    result.HasEnoughSupply = availableSupply >= GetSupplyCost(armyId);
    return result.HasEnoughPrimaryResource && result.HasEnoughSecondaryResource; // supply exclue
}
```

Preuves : `GetResourceCost` (appel virtuel `[r8+0x188]/[r8+0x190]`),
`ArmyResources.GetUint` (`0x180AF5C60`) aux décalages `0`, `4`, `0xC`, `8`,
comparaisons `setge` sur `cost+0x14` / `cost+0x18`, `GetSupplyCost`
(`[r8+0x1B8]/[r8+0x1C0]`), `comiss` pour la supply, retour `[r14] && [r14+1]`.

**Piège** : `MetCost == true` **ne garantit pas** la supply ; lire
`result.HasEnoughSupply`.

La surcharge `MetCost(resources, armyId)` (`0x183E6BA80`) réutilise ce calcul.

## 3. `AbilityConfig.CanCast` — `0x183E6BEE0`

`CanCast(frameBuffers, entityId, armyId)` enchaîne :

1. charges : `GetCharges(armyId)` puis lecture de l'état (`SimAbilityCharge`) ;
   si aucune charge (`+0x1C` nul, `+0x10`/`+0x18` vides) → autorisé ;
2. sinon, résout les labels de l'entité (`UnitLabelCache`) et teste le
   prérequis de tech (`TryGetArmyTechInfo` `0x183C6F480`) puis le filtre de
   tech (`[rbx+0x18]`, `setge` sur `[rbx+0x1C]`).

`CanCast(frameBuffers, entityId)` (`0x183E6BCC0`) est la surcharge sans army.

## 4. `SimAbilityChargeExtensions`

`SimAbilityCharge` (flatbuffer) :

| Offset | Champ | Type |
|---:|---|---|
| `+0` | `AbilityId` | uint |
| `+4` | `CurrentCharges` | float |
| `+8` | `MaxCharges` | int |
| `+12` | `AvailableRecharges` | int |
| `+16` | `Cooldown` | float |

`CanCast(charge)` — `0x183E5AE80` :

```csharp
public static bool CanCast(SimAbilityCharge charge)
{
    if (charge.CurrentCharges >= 1.0f) return true;   // 0x1864E44C8 = 1.0f
    if (charge.MaxCharges > 0)        return false;
    return Mathf.Epsilon > GetCooldownRemainingPercentage(charge);
}
```

`GetCooldownRemainingPercentage(charge)` — `0x183E5ADB0` :

```csharp
public static float GetCooldownRemainingPercentage(SimAbilityCharge charge)
{
    if (charge.MaxCharges <= 0) return 0f;            // aucune charge -> pret
    if (charge.Cooldown  <= 0f) return 0f;
    if (charge.MaxCharges <= charge.CurrentCharges) return 0f;
    return 1f - Mathf.Repeat(charge.CurrentCharges, 1f);   // 0x1806A4E14
}
```

## 5. `Charges` (asset)

| Offset | Champ | Contrainte d'édition |
|---:|---|---|
| `+0x10` | `_maxNumberOfCharges` | `[Range(0,10)]` |
| `+0x14` | `_startingNumberOfCharges` | `[Range(0,10)]` |
| `+0x18` | `_chargeCooldownTime` | `[Range(0,1000)]` secondes |
| `+0x1C` | `_useLifetimeLimit` | bool |
| `+0x20` | `_lifetimeRecharges` | `[Range(0,1000)]` |

Proto `Charges` : `maxAmount` 1, `startCount` 2, `cooldown` 3,
`lifetimeMaxRecharges` 4.

## 6. Cast répété

| Type | Champ | Rôle |
|---|---|---|
| `AbilityGroup` | `IsRepeatable` `+0x3C` | maintenir pour répéter |
| `AbilityButtonAction` | `_repeatInvocationDuration` `+0x16C`, `_timeSinceLastRepeat` `+0x168`, `_abilityRepeatTimeElement` `+0x178` | cadence côté UI |
| `AbilityRepeatTimeElement` | `CastType` `+0x18`, `InitialDelay` `+0x1C`, `RepeatCadence` `+0x20` | cadence par type de cast |
| `AbilityCaster` | `IsRepeatCast` `+0x18` | état du caster |
| `IAbilityInputHandler` | `OnAbilityRepeatCastChange` (`0x183BF7110`) | notification |

## 7. Réimplémentation (code propre)

```csharp
public readonly struct AbilityCostResult
{
    public readonly bool HasEnoughPrimaryResource;
    public readonly bool HasEnoughSecondaryResource;
    public readonly bool HasEnoughSupply;
}

public bool MetCost(ArmyResources resources, uint armyId, out AbilityCostResult result)
{
    ResourceCost cost = GetResourceCost(armyId);
    bool primary = resources.Primary >= cost.PrimaryResource;
    bool secondary = resources.Secondary >= cost.SecondaryResource;
    bool supply = resources.AvailableSupply >= GetSupplyCost(armyId);
    result = new AbilityCostResult(primary, secondary, supply);
    return primary && secondary;
}

public static bool CanCast(SimAbilityCharge charge)
{
    if (charge.CurrentCharges >= 1f) return true;
    if (charge.MaxCharges > 0) return false;
    return Mathf.Epsilon > GetCooldownRemainingPercentage(charge);
}
```

## 8. Voir aussi

- [`services/07_couts_et_charges.md`](services/07_couts_et_charges.md)
- [`fonctions/04_metcost_et_can_cast.md`](fonctions/04_metcost_et_can_cast.md)
- [`annexes/flatbuffers.md`](annexes/flatbuffers.md)