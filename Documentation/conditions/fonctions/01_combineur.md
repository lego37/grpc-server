# fonctions/01 — Le combineur AND/OR (`EvaluateRequirement`)

**Rôle** : prouver comment les conditions sont combinées.
**État** : **complet**.

---

## 1. Signature

```csharp
static bool EvaluateRequirement(IEvaluateContextConditional[] conditions,
                                EventContext context);   // 0x183BD1650
```

Utilisée par :

| Appelant | VA | Forme |
|---|---|---|
| `GroupCondition.Evaluate` | `0x183BC31F0` | `jmp 0x183BD1650` |
| `NotCondition.Evaluate` | `0x183BC4140` | `call 0x183BD1650` |
| `EventRequirementElement.MeetRequirement` | `0x183E1CFB0` | `call 0x183BD1650` |

## 2. Comportement prouvé

Le corps :

- lit `TypeInfo:IEvaluateContextConditional` (`0x186B17438`) et
  `TypeInfo:IEvaluateContext` (`0x186B02668`) ;
- parcourt le tableau, appelle `Evaluate` sur chaque élément ;
- `cmp r14d, 2` distingue `LogicOperator.OR` (= 2) ; `AND` (= 1) et `Default`
  (= 0) sont traités comme `AND`.

## 3. Réimplémentation

```csharp
public static bool EvaluateRequirement(
    IEvaluateContextConditional[] conditions, EventContext ctx)
{
    if (conditions == null || conditions.Length == 0)
        return true;                       // neutre

    bool acc = true;
    foreach (var c in conditions)
    {
        bool v = ((IEvaluateContext)c).Evaluate(ctx);
        if (c.LogicOperator == LogicOperator.OR)
            acc = acc || v;
        else                               // AND ou Default
            acc = acc && v;
    }
    return acc;
}
```

`NotCondition` enveloppe son tableau : `return !acc;`.

## 4. Exemple

```text
GroupCondition.Conditions = [ A(AND), B(OR), C(Default) ]
acc0 = true
A : AND -> acc = true && A
B : OR  -> acc = acc || B
C : AND -> acc = acc && C
```

## 5. Preuves

| Affirmation | Niveau | Preuve |
|---|---|---|
| `GroupCondition` = `jmp EvaluateRequirement` | prouvé | `0x183BC31F0` |
| `NotCondition` = `call EvaluateRequirement` | prouvé | `0x183BC4140` |
| `OR` = `cmp r14d, 2` | prouvé | `0x183BD1650` |
| `MeetRequirement` combine aussi | prouvé | `0x183E1CFB0` |

**État** : complet.

---

## 6. Voir aussi

- [`../09_contrat_conditions.md`](../09_contrat_conditions.md)
- [`../services/01_contrat.md`](../services/01_contrat.md)
