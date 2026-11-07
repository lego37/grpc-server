# fonctions/02 — Valeurs et prédicats

**Rôle** : prouver chaque calculateur, prédicat et modificateur.
**État** : **complet**.

---

## 1. `EntityConfig.GetAttributeValue` — `0x183E6DD90`

```asm
mov r8, [rcx+0x50]        ; Attributes
xorps xmm0, xmm0          ; valeur par défaut = 0
boucle sur [r8+0x20 + i*8] :
    rdx = Attributes[i]
    cmp [rdx+0x10], edx   ; type == demandé ?
    je  -> movss xmm0, [rdx+0x14] ; value
ret                       ; 0 si non trouvé
```

## 2. `TryGetAttributeValue` — `0x183E6DDF0`

Identique, écrit `[r8] = value` et renvoie `true` ; sinon `[r8] = 0` + `false`.

## 3. `IsValidInBuildReleaseForSlot` — `0x183E6DE60`

```asm
mov eax, [rdi+0x5c]       ; DeckSlotFlags
and eax, ebx              ; & slotType
cmp eax, ebx
je  -> résolution StaticTables par UnitType
sinon return false
```

## 4. `EntityConfigAttributeFieldValue.GetValue` — `0x183B8D130`

`_attributeType` (`[rcx+0x10]`) puis boucle `Attributes` (`[rdx+0x50]`),
`cmp [rdx2+0x10], r10d`, retourne `[rdx2+0x14]`, sinon `0`.

## 5. `EntityConfigAttackRangeFieldValue.GetValue` — `0x183B8D100`

```asm
mov rax, [rdx+0x78]       ; AttackConfig
mov rax, [rax+0x10]       ; TargetAbilityConstraint
movss xmm0, [rax+0x20]    ; Range
ret
```

## 6. `EntityConfigAttackDpsFieldValue.GetValue` — `0x183B8C930`

```text
Select(Abilities, Func<AbilityConfig, AttackAbilityConfig>)   // +0x80
Where(..., Func<AttackAbilityConfig, bool>)
Sum(...) -> float
```

Preuve : tokens `TypeInfo:Func<AbilityConfig, AttackAbilityConfig>`
(`0x186B036A8`), `TypeInfo:Func<AttackAbilityConfig, bool>` (`0x186B036A0`),
accès `[r14+0x80]` (`Abilities`).

## 7. Prédicats

| Prédicat | VA | Cœur |
|---|---|---|
| `AlwaysFails` | `0x1806D5BA0` | `xor al,al; ret` |
| `HasLabel` | `0x183B8C740` | `cmp _passCriteria,1` + boucle sur `_labels` |
| `CanTargetLabel` | `0x183B8C500` | `PassesFilter(_mustTargetLabels)` + `!Passes(_cannot)` |
| `DoesSplashDamage` | `0x183B8C6D0` | `cmp [rdx+0x10],7` puis `value > 0` |
| `DoesBonusDamageToLabel` | `0x183B8C620` | `GetDamageModifiersToLabel` + `(flat+base)*mult > base` |

## 8. Modificateurs

| Modificateur | VA | Cœur |
|---|---|---|
| `ConditionalValueMultiplier` | `0x183B8D1A0` | `if condition.PassesCondition -> mulss xmm6,[rbx+0x18]` |
| `PerCostValueModifier` | `0x183B8D220` | `total = primary+secondary` ; `divss xmm6, eax` |
| `PerSupplyValueModifier` | `0x183B8D3B0` | `supply = [rbx+0x18]` ; `divss xmm6, xmm1` |
| `OverrideUnitRange` | `0x183B8D9A0` | `IntKey.op_Equality(UnitType,_unitType)` → `_overrideRange` |

## 9. Réimplémentation

Voir [`../10_valeurs_calculees_et_predicats.md`](../10_valeurs_calculees_et_predicats.md) §6.

## 10. Preuves

| Affirmation | Niveau | Preuve |
|---|---|---|
| attribut : 0 si absent | prouvé | `0x183E6DD90` |
| portée = `TargetAbilityConstraint.Range` | prouvé | `0x183B8D100` |
| splash = `AttrSplashDamageRadius` > 0 | prouvé | `0x183B8C6D0` |
| per-cost/per-supply | prouvé | `0x183B8D220`/`0x183B8D3B0` |

**État** : complet.

---

## 11. Voir aussi

- [`../services/02_valeurs_et_predicats.md`](../services/02_valeurs_et_predicats.md)
- [`../10_valeurs_calculees_et_predicats.md`](../10_valeurs_calculees_et_predicats.md)