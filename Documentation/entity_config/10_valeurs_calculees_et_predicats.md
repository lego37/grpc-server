# 10 — Valeurs calculées et prédicats

**Rôle** : décrire, preuve à l'appui, chaque calculateur de valeur, prédicat,
modificateur de valeur et modificateur de portée.

---

## 1. Interfaces

```csharp
public interface IEntityConfigFieldValueCalculator   // -> _entityconfig_api.txt
{
    float GetValue(EntityConfig entityConfig);
}
public interface IEntityConfigPredicate
{
    bool PassesCondition(EntityConfig entityConfig);
}
public interface IEntityConfigValueModifier
{
    float ModifyValue(EntityConfig entityConfig, float value);
}
public interface IEntityConfigRangeModifier
{
    int ModifyRange(EntityConfig entityConfig, int range);
}
```

---

## 2. Valeurs calculées (`IEntityConfigFieldValueCalculator`)

### 2.1 `EntityConfigAttributeFieldValue` — `GetValue` `0x183B8D130`

`_attributeType` (`+0x10`) puis recherche dans `entityConfig.Attributes`
(`+0x50`) ; renvoie `value` (`+0x14`) du `GameAttribute` de même `type`
(`+0x10`), sinon `0`.

```text
i = 0
while i < Attributes.Length:
    a = Attributes[i]
    if a._type == this._attributeType: return a._value
    i++
return 0
```

### 2.2 `EntityConfigAttackRangeFieldValue` — `GetValue` `0x183B8D100`

```text
return entityConfig.AttackConfig                 // +0x78
       .TargetAbilityConstraint                   // +0x10
       .Range;                                    // +0x20
```

`TargetAbilityConstraintConfig.Range` est `float`@`0x20`.

### 2.3 `EntityConfigAttackDpsFieldValue` — `GetValue` `0x183B8C930`

Structure prouvée : projette `entityConfig.Abilities` (`+0x80`) avec
`Func<AbilityConfig, AttackAbilityConfig>` puis filtre avec
`Func<AttackAbilityConfig, bool>` et agrège en `float` (LINQ `Select`/`Where`/
`Sum`).

Preuves désassemblées :

| Élément | VA | Comportement |
|---|---|---|
| `GetValue` | `0x183B8C930` | accède `Abilities` (`+0x80`), chaîne LINQ |
| projection `b__0_0` | `0x183B8D080` | `AbilityConfig as AttackAbilityConfig` (`isinst`) |
| filtre `b__0_1` | `0x18085FFF0` | `a != null` (`test rdx,rdx; setne al`) |

L'agrégation finale est un `Sum` LINQ compilé : le désassembleur ne la déroule
pas en `divss`/`mulss` lisibles (délégué générique `0x18083B380`). Le contrat
`IEntityConfigFieldValueCalculator.GetValue` renvoie un `float` de DPS.

```csharp
// reconstruction (structure prouvée, arithmétique compilée LINQ)
public float GetValue(EntityConfig entityConfig)
    => entityConfig.Abilities
        .Select(a => a as AttackAbilityConfig)
        .Where(a => a != null)
        .Sum(a => DpsOf(a));
```

---

## 3. Prédicats (`IEntityConfigPredicate`)

### 3.1 `EntityConfigAlwaysFailsPredicate` — `0x1806D5BA0`

```asm
xor al, al
ret
```

→ renvoie **toujours `false`**.

### 3.2 `EntityConfigHasLabelPredicate` — `0x183B8C740`

Champs : `_passCriteria` (`+0x10`), `_labels` (`+0x18`).

```text
si _labels vide            -> true
targets = entityConfig.Labels            // +0x60
si _passCriteria == 1 (RequireAllLabels):
    tous les _labels doivent être dans targets
sinon (RequireAtLeastOneLabel):
    au moins un _label doit être dans targets
```

Preuve : `cmp ecx,1` (où `ecx = _passCriteria`) + boucle sur `[r15+0x18]`.

### 3.3 `EntityConfigCanTargetLabelPredicate` — `0x183B8C500`

Champs : `_mustTargetLabels` (`+0x10`), `_cannotTargetLabels` (`+0x18`).

```text
filter = entityConfig.AttackConfig                     // +0x78
             .TargetAbilityConstraint                  // +0x10
             .TargetFilter;                            // +0x18 (LabelFilter)
si filter nul                       -> false
si !filter.PassesFilter(_mustTargetLabels) -> false     // 0x1817D15E0
pour chaque label de _cannotTargetLabels:
    si filter.Passes(label)         -> false            // 0x1817D18A0
return true
```

### 3.4 `EntityConfigDoesSplashDamagePredicate` — `0x183B8C6D0`

```text
pour chaque GameAttribute a dans entityConfig.Attributes:   // +0x50
    si a._type == 7 (AttrSplashDamageRadius):
        return a._value > 0
return false
```

Preuve : `cmp dword ptr [rdx+0x10], 7` puis `comiss xmm1, 0` + `seta al`.

### 3.5 `EntityConfigDoesBonusDamageToLabelPredicate` — `0x183B8C620`

Champ : `_bonusDamageLabel` (`+0x10`).

```text
base = valeur du GameAttribute de type 1 (AttrDamage)   // +0x50
mods = StaticGameData.GetDamageModifiersToLabel(        // 0x1837B07A0
           staticData, _bonusDamageLabel, attackUpgrades)
// mods = (float flat, float multiplier)
return (mods.flat + base) * mods.multiplier > base
```

Preuve : `call 0x1837B07A0` puis `addss xmm0, xmm6` ; `mulss xmm0, [rsp+0x4c]` ;
`comiss xmm0, xmm6` + `seta al`.

---

## 4. Modificateurs de valeur (`IEntityConfigValueModifier`)

### 4.1 `EntityConfigConditionalValueMultiplier` — `0x183B8D1A0`

Champs : `_condition` (`+0x10`), `_multiply` (`+0x18`).

```text
if _condition != null && _condition.PassesCondition(entityConfig):
    value *= _multiply
return value
```

Preuve : `call 0x1804DF100` (invoke du prédicat) puis `mulss xmm6, [rbx+0x18]`.

### 4.2 `EntityConfigPerCostValueModifier` — `0x183B8D220`

```text
cost = entityConfig.ResourceCost                       // +0x38
total = cost._primaryResource (+0x14) + cost._secondaryResource (+0x18)
si total <= 0:
    Debug.LogWarning($"Calculating stat per cost for with invalid resource cost
        of {total} for unit {entityConfig.UnitType}")
    return value                                       // inchangé
return value / total
```

### 4.3 `EntityConfigPerSupplyValueModifier` — `0x183B8D3B0`

```text
supply = entityConfig.SupplyCost                        // +0x18
si supply <= 0:
    Debug.LogWarning($"Calculating stat per cost for with invalid resource supply
        of {supply} for unit {entityConfig.UnitType}")
    return value                                         // inchangé
return value / supply
```

---

## 5. Modificateur de portée (`IEntityConfigRangeModifier`)

### `EntityConfigOverrideUnitRange` — `0x183B8D9A0`

Champs : `_unitType` (`+0x10`), `_overrideRange` (`+0x14`).

```text
si entityConfig.UnitType == _unitType:      // IntKey.op_Equality 0x1818FCC60
    return _overrideRange
return range                                 // inchangé
```

---

## 6. Réimplémentation complète

```csharp
public sealed class EntityConfigAttributeFieldValue : IEntityConfigFieldValueCalculator
{
    [SerializeField] private AttributeType _attributeType;   // 0x10
    public float GetValue(EntityConfig e) => e.GetAttributeValue(_attributeType);
}

public sealed class EntityConfigAttackRangeFieldValue : IEntityConfigFieldValueCalculator
{
    public float GetValue(EntityConfig e)
        => e.AttackConfig.TargetAbilityConstraint.Range;
}

public sealed class EntityConfigHasLabelPredicate : IEntityConfigPredicate
{
    [SerializeField] private PassCriteria _passCriteria;      // 0x10
    [SerializeField] private IntKey<EntityLabel>[] _labels;   // 0x18

    public bool PassesCondition(EntityConfig e)
    {
        if (_labels == null || _labels.Length == 0) return true;
        var targets = e.Labels;                               // 0x60
        if (_passCriteria == PassCriteria.RequireAllLabels)
            return _labels.All(l => System.Array.IndexOf(targets, l) >= 0);
        return _labels.Any(l => System.Array.IndexOf(targets, l) >= 0);
    }
}

public sealed class EntityConfigConditionalValueMultiplier : IEntityConfigValueModifier
{
    [SerializeReference] private IEntityConfigPredicate _condition; // 0x10
    [SerializeField] private float _multiply;                       // 0x18

    public float ModifyValue(EntityConfig e, float value)
        => _condition != null && _condition.PassesCondition(e) ? value * _multiply : value;
}
```

---

## 7. Preuves

| Type | Preuve | Niveau |
|---|---|---|
| `AlwaysFailsPredicate` | `0x1806D5BA0` (`xor al,al; ret`) | prouvé |
| `AttributeFieldValue` | `0x183B8D130` | prouvé |
| `AttackRangeFieldValue` | `0x183B8D100` | prouvé |
| `AttackDpsFieldValue` | `0x183B8C930` (structure) | prouvé (structure) |
| `HasLabelPredicate` | `0x183B8C740` | prouvé |
| `CanTargetLabelPredicate` | `0x183B8C500` | prouvé |
| `DoesSplashDamagePredicate` | `0x183B8C6D0` | prouvé |
| `DoesBonusDamageToLabelPredicate` | `0x183B8C620` | prouvé |
| `ConditionalValueMultiplier` | `0x183B8D1A0` | prouvé |
| `PerCostValueModifier` | `0x183B8D220` | prouvé |
| `PerSupplyValueModifier` | `0x183B8D3B0` | prouvé |
| `OverrideUnitRange` | `0x183B8D9A0` | prouvé |
| `PassCriteria` | `EntityConfigHasLabelPredicate.cs` | prouvé |
| `AttributeType` | `GamePb/AttributeType.cs` | prouvé |

**État** : complet.

---

## 8. Voir aussi

- [`09_modele_entityconfig.md`](09_modele_entityconfig.md)
- [`11_tables_et_integer_element.md`](11_tables_et_integer_element.md)
- [`services/02_valeurs_et_predicats.md`](services/02_valeurs_et_predicats.md)
- [`fonctions/02_valeurs_et_predicats.md`](fonctions/02_valeurs_et_predicats.md)