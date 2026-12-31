# services/01 — Jeux de règles et listes partagées

**Namespace** : `Uncapped.AI`. **État** : **complet**. **Types** : 6.

---

## Jeux de règles (4)

| Type | Base | Champs (offset) | `Input` → `Output` |
|---|---|---|---|
| `HQRule` | `ScriptableObject` + `IRuleSet<,>` + `IRuleId` | `Comment`@`0x18`, `RuleInputs`@`0x20`, `SharedRuleInputs`@`0x28`, `Enable`@`0x30`, `CrispOutputs`@`0x38` | `HQFuzzyInput` → `HQDecisionOutputs` |
| `UnitRule` | idem | `Comment`@`0x18`, `RuleInputs`@`0x20`, `Enable`@`0x28`, `CrispOutputs`@`0x30` | `UnitGroupInput` → `UnitMutuallyExclusiveOutput` |
| `UnitAbilityRule` | idem | `Comment`@`0x18`, `RuleInputs`@`0x20`, `Enable`@`0x28`, `CrispOutputs`@`0x30` | `UnitGroupInput` → `UnitGroupAbilityOutput` |
| `TacticalGroupRule` | idem | `Comment`@`0x18`, `RuleInputs`@`0x20`, `SharedRuleInputs`@`0x28`, `Enable`@`0x30`, `CrispOutputs`@`0x38` | `TacticalGroupInput` → `TacticalGroupOutput` |

Tous `[CreateAssetMenu(fileName = "<Type>", menuName =
"Scriptable Objects/AIFuzzyTuning/<Type>")]`.

## Listes partagées (2)

| Type | Base | Contenu |
|---|---|---|
| `HQRuleEntries` | `RulesList<HQFuzzyInput>` | `RuleEntry<HQFuzzyInput>[] RuleInputs` |
| `TacticalGroupRuleEntries` | `RulesList<TacticalGroupInput>` | `RuleEntry<TacticalGroupInput>[] RuleInputs` |

`[CreateAssetMenu(fileName = "HQRuleEntries", menuName =
"Scriptable Objects/AIFuzzyTuning/ShareRules/HQRuleEntries")]`.

---

## Comportement prouvé

- `HQRule.get_Rules` (`0x183DA6D00`) construit une
  `List<RuleEntry<HQFuzzyInput>>` = `RuleInputs` + concat(`SharedRuleInputs`).
- `TacticalGroupRule.get_Rules` (`0x183DA78A0`) idem.
- `UnitRule`/`UnitAbilityRule` n'ont **pas** de `SharedRuleInputs` : `Rules =
  RuleInputs`.
- `get_Id` (`0x183DA6EA0`), `get_FileName` (`0x183DA6EB0`),
  `get_DebugName` (`0x183DA6E50`), `get_Enabled` (`0x18084BFB0`),
  `get_CrispOutputs` (`0x1807295D0`).

## Réimplémentation

Voir [`../10_regles_et_organizers.md`](../10_regles_et_organizers.md) §8.

## Preuves

| Affirmation | Niveau | Preuve |
|---|---|---|
| champs/offsets | prouvé | `_ai_api.txt` |
| `get_Rules` concatène | prouvé | `0x183DA6D00` |
| listes partagées | prouvé | `RulesList<T>` |
| `[CreateAssetMenu]` | prouvé | source |

**État** : complet.

---

## Voir aussi

- [`../10_regles_et_organizers.md`](../10_regles_et_organizers.md)
- [`02_collections_et_organizers.md`](02_collections_et_organizers.md)