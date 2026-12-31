# services/02 — Collections et organisers

**Namespace** : `Uncapped.AI`. **État** : **complet**. **Types** : 13.

---

## Collections (4)

| Type | Champ (offset) | Contenu |
|---|---|---|
| `HQRules` | `Rules`@`0x18` | `HQRule[]` |
| `UnitRules` | `Rules`@`0x18` | `UnitRule[]` |
| `UnitAbilityRules` | `Rules`@`0x18` | `UnitAbilityRule[]` |
| `TacticalGroupRules` | `Rules`@`0x18` | `TacticalGroupRule[]` |

Toutes `ScriptableObject` `[CreateAssetMenu]`.

## Organisers (9)

| Type | Champ (offset) | `GetRules` retourne |
|---|---|---|
| `AIProfileObject` | `Rules`@`0x18` (`IRuleOrganizer[]`) | — (conteneur) |
| `AIProfileOrganizer` | `Profile`@`0x10` (`AIProfileObject`) | `Profile.Rules` |
| `HQRuleSingle` | `Rule`@`0x10` (`HQRule`) | ce `HQRule` |
| `HQRuleGroup` | `Rules`@`0x10` (`HQRules`) | `Rules.Rules[]` |
| `HQRuleInlineGroup` | `Rules`@`0x10` (`HQRule[]`) | ces `HQRule[]` |
| `UnitRuleSingle` | `Rule`@`0x10` (`UnitRule`) | ce `UnitRule` |
| `UnitRuleGroup` | `Rules`@`0x10` (`UnitRules`) | `Rules.Rules[]` |
| `UnitAbilityRuleGroup` | `Rules`@`0x10` (`UnitAbilityRules`) | `Rules.Rules[]` |
| `TacticalRuleGroup` | `Rules`@`0x10` (`TacticalGroupRules`) | `Rules.Rules[]` |

`AIProfileObject` est le point d'assemblage :
`[CreateAssetMenu(fileName = "AIProfileObject", menuName =
"Scriptable Objects/AIFuzzyTuning/AIProfileObject")]`.

---

## Comportement prouvé

- `AIProfileOrganizer.GetRules` (`0x183DA65E0`) est un itérateur sur
  `Profile.Rules` (récursif : un organiser peut en contenir d'autres).
- `HQRuleGroup.GetRules` (classe `d__1`) parcourt `Rules.Rules[]`.
- Les organisers sont sérialisés par `[SerializeReference]` : le type concret
  est conservé.
- `AIProfileObject.Rules` (`+0x18`) est le tableau racine.

## Réimplémentation

```csharp
public sealed class HQRuleGroup : IRuleOrganizer
{
    public HQRules Rules;                 // 0x10
    public IEnumerable<IRuleId> GetRules()
    {
        foreach (var r in Rules.Rules) yield return r;
    }
}

public sealed class AIProfileOrganizer : IRuleOrganizer
{
    public AIProfileObject Profile;       // 0x10
    public IEnumerable<IRuleId> GetRules()   // 0x183DA65E0
    {
        foreach (var o in Profile.Rules)
            foreach (var r in o.GetRules())
                yield return r;
    }
}
```

## Preuves

| Affirmation | Niveau | Preuve |
|---|---|---|
| champs/offsets | prouvé | `_ai_api.txt` |
| `AIProfileOrganizer.GetRules` | prouvé | `0x183DA65E0` |
| collections `Rules[]` | prouvé | champs `+0x18` |
| `[SerializeReference]` | prouvé | `AIFuzzyTuning.cs` / `AIProfileObject.cs` |

**État** : complet.

---

## Voir aussi

- [`../10_regles_et_organizers.md`](../10_regles_et_organizers.md)
- [`01_regles_et_rule_sets.md`](01_regles_et_rule_sets.md)