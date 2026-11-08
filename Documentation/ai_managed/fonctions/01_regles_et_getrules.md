# fonctions/01 — `GetRules` et l'assemblage des règles

**Rôle** : prouver comment un `AIFuzzyTuning` énumère ses règles.
**État** : **complet**.

---

## 1. `IRuleOrganizer.GetRules()` — `0x183DA65E0` (`AIProfileOrganizer`)

```text
retourne un itérateur :
  pour chaque organiser o de Profile.Rules (+0x18) :
      pour chaque rule de o.GetRules() :
          yield rule
```

Preuve : `TypeInfo:_Uncapped_AI_IRuleOrganizer_GetRules_d__1` (`0x186AB1388`)
et `get_CurrentManagedThreadId` (`0x1835F16B0`).

## 2. `HQRule.get_Rules()` — `0x183DA6D00`

```text
list = new List<RuleEntry<HQFuzzyInput>>()       // TypeInfo 0x186AB13C0
liste.AddRange(RuleInputs)                       // +0x20
pour chaque shared de SharedRuleInputs:          // +0x28
    liste.AddRange(shared.RuleInputs)
return liste.ToArray()
```

`TacticalGroupRule.get_Rules` (`0x183DA78A0`) idem.

## 3. `AIFuzzyTuning.GetAllRules()` — `0x1837B7340`

Énumère, dans l'ordre :

```text
foreach r in GetUnitRules()             // 0x1837B73F0
    yield r
foreach r in GetHQRules()               // 0x1837B74A0
    yield r
foreach r in GetUnitGroupAbilityRules() // 0x183B7550
    yield r
foreach r in GetTacticalGroupRules()    // 0x183B7600
    yield r
```

Preuve : `MoveNext` (`0x1837B7B90`) appelle les 4 `Get*Rules` dans cet ordre.

## 4. `AIFuzzyTuning.LookUpRuleById(uint)` — `0x1837B7050`

Parcourt `GetAllRules()` et renvoie le premier `IRuleId` dont `Id` correspond.
Utilise `IEnumerable<IRuleId>`/`IEnumerator<IRuleId>` (`0x186AD19A8`/
`0x186AD1980`).

## 5. Réimplémentation

```csharp
public IEnumerable<IRuleId> GetAllRules()          // 0x1837B7340
{
    foreach (var r in GetUnitRules()) yield return r;
    foreach (var r in GetHQRules()) yield return r;
    foreach (var r in GetUnitGroupAbilityRules()) yield return r;
    foreach (var r in GetTacticalGroupRules()) yield return r;
}

public IRuleId LookUpRuleById(uint id)             // 0x1837B7050
{
    foreach (var r in GetAllRules())
        if (r.Id == id) return r;
    return null;
}
```

## 6. Preuves

| Affirmation | Niveau | Preuve |
|---|---|---|
| `AIProfileOrganizer.GetRules` | prouvé | `0x183DA65E0` |
| `HQRule.get_Rules` concatène | prouvé | `0x183DA6D00` |
| ordre Unit→HQ→UnitAbility→Tactical | prouvé | `0x1837B7B90` |
| `LookUpRuleById` | prouvé | `0x1837B7050` |

**État** : complet.

---

## 7. Voir aussi

- [`../10_regles_et_organizers.md`](../10_regles_et_organizers.md)
- [`../services/02_collections_et_organizers.md`](../services/02_collections_et_organizers.md)