# services/02 — Valeurs et prédicats

**Namespace** : `Uncapped`. **État** : **complet**. **Types** : 16.

## Interfaces (4)

| Type | Méthode |
|---|---|
| `IEntityConfigFieldValueCalculator` | `float GetValue(EntityConfig)` |
| `IEntityConfigPredicate` | `bool PassesCondition(EntityConfig)` |
| `IEntityConfigValueModifier` | `float ModifyValue(EntityConfig, float)` |
| `IEntityConfigRangeModifier` | `int ModifyRange(EntityConfig, int)` |

## Valeurs calculées (3)

| Type | Champs (offset) | `GetValue` | Comportement |
|---|---|---|---|
| `EntityConfigAttributeFieldValue` | `_attributeType`@`0x10` | `0x183B8D130` | renvoie l'attribut `_attributeType` (0 si absent) |
| `EntityConfigAttackRangeFieldValue` | — | `0x183B8D100` | `AttackConfig.TargetAbilityConstraint.Range` |
| `EntityConfigAttackDpsFieldValue` | — | `0x183B8C930` | agrège les `AttackAbilityConfig` de `Abilities` (projection `0x183B8D080`, filtre `0x18085FFF0`) |

## Prédicats (5)

| Type | Champs (offset) | `PassesCondition` | Comportement |
|---|---|---|---|
| `EntityConfigAlwaysFailsPredicate` | — | `0x1806D5BA0` | **toujours `false`** |
| `EntityConfigCanTargetLabelPredicate` | `_mustTargetLabels`@`0x10`, `_cannotTargetLabels`@`0x18` | `0x183B8C500` | `TargetFilter` doit accepter tous les `_must` et aucun `_cannot` |
| `EntityConfigHasLabelPredicate` | `_passCriteria`@`0x10`, `_labels`@`0x18` | `0x183B8C740` | au moins un / tous les labels |
| `EntityConfigDoesSplashDamagePredicate` | — | `0x183B8C6D0` | `AttrSplashDamageRadius` (`7`) > 0 |
| `EntityConfigDoesBonusDamageToLabelPredicate` | `_bonusDamageLabel`@`0x10` | `0x183B8C620` | dégâts modifiés > dégâts de base |

## Modificateurs (4)

| Type | Champs (offset) | Méthode | Comportement |
|---|---|---|---|
| `EntityConfigConditionalValueMultiplier` | `_condition`@`0x10`, `_multiply`@`0x18` | `0x183B8D1A0` | `value *= _multiply` si condition |
| `EntityConfigPerCostValueModifier` | — | `0x183B8D220` | `value /= (primary+secondary)` |
| `EntityConfigPerSupplyValueModifier` | — | `0x183B8D3B0` | `value /= supplyCost` |
| `EntityConfigOverrideUnitRange` | `_unitType`@`0x10`, `_overrideRange`@`0x14` | `0x183B8D9A0` | si `UnitType == _unitType` → `_overrideRange` |

## Réimplémentation

Voir [`../10_valeurs_calculees_et_predicats.md`](../10_valeurs_calculees_et_predicats.md) §6.

## Preuves

| Affirmation | Niveau | Preuve |
|---|---|---|
| always-fails = false | prouvé | `0x1806D5BA0` |
| splash = `AttrSplashDamageRadius` > 0 | prouvé | `0x183B8C6D0` |
| bonus = dégâts modifiés > base | prouvé | `0x183B8C620` |
| per-cost/per-supply : division + warning | prouvé | `0x183B8D220` / `0x183B8D3B0` |
| conditionnel : `mulss` | prouvé | `0x183B8D1A0` |
| override range par `UnitType` | prouvé | `0x183B8D9A0` |

**État** : complet.

---

## Voir aussi

- [`../10_valeurs_calculees_et_predicats.md`](../10_valeurs_calculees_et_predicats.md)
- [`../fonctions/02_valeurs_et_predicats.md`](../fonctions/02_valeurs_et_predicats.md)