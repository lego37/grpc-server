# fonctions/03 — Exigences d'état

**Rôle** : prouver les évaluations d'état.
**État** : **complet**.

---

## 1. `FromToStateRequirement.Evaluate` — `0x183BD9BA0`

```csharp
bool IEvaluateContext.Evaluate(EventContext context)
{
    var owner = context.EventOwner;                    // IEventOwner 0x186AEE180
    if (!owner...) return false;
    var entity = owner.EventOwnerEntity;               // 0x1804DBA70
    return entity.PrevState == From                  // get_PrevState 0x183C6F1E0, +0x10
        && entity.State     == To;                   // get_State     0x183C6F130, +0x14
}
```

Champs : `From`@`0x10`, `To`@`0x14`.

## 2. `ToStateRequirement.Evaluate` — `0x183BE4A60`

```csharp
bool IEvaluateContext.Evaluate(EventContext context)
{
    var owner = context.EventOwner;
    var entity = owner.EventOwnerEntity;
    return entity.State == State;                    // get_State 0x183C6F130, +0x10
}
```

Champ : `State`@`0x10`.

## 3. `StateLabelRequirement.Evaluate` — `0x183BE3F20`

```csharp
bool IEvaluateContext.Evaluate(EventContext context)
{
    var owner = context.EventOwner;
    var entity = owner.EventOwnerEntity;
    var prereq = Prereq;                             // EntityStatePrereq +0x10
    // AnyState (+0x10) court-circuite la comparaison d'état
    bool stateOk = prereq.AnyState
        ? true
        : (entity.State     == prereq.State         // +0x18
           && (!prereq.HasTransitionOrFrom(entity)));  // From +0x14
    if (!stateOk) return false;
    return CheckCurrentSimFrameLabelRequirement(sim, pres, entityId,
               null, PresentationLabelFilter);       // 0x183BD0D30
}
```

Champs : `Prereq`@`0x10`, `PresentationLabelFilter`@`0x18`.

## 4. `LabelFilterPrereq.Evaluate` — `0x183BDB120`

```csharp
bool Evaluate(EventContext context)
{
    if (!CheckLabelTriggerCondition(context, LabelFilter,
                                    PresentationLabelFilter))  // 0x183BD0EE0
        return false;
    return CheckCurrentSimFrameLabelRequirement(...);           // 0x183BD0D30
}
```

Champs : `LabelFilter`@`0x10`, `PresentationLabelFilter`@`0x18`.
`LabelFilterPrereq` compose aussi son `IEventRequirement.Name` depuis les
labels requis/exclus (`<>9__13_0..3`).

## 5. `EventRequirementElement.MeetRequirement` — `0x183E1CFB0`

```csharp
public bool MeetRequirement(EventContext context)
{
    return Requirement.Evaluate(context)                  // IEvaluateContext
        && EvaluateRequirement(Conditions, context);      // 0x183BD1650
}
```

## 6. Réimplémentation

```csharp
[Serializable]
public class FromToStateRequirement : IEventRequirement, IStateRequirement
{
    public EntityState From;      // 0x10
    public EntityState To;        // 0x14

    public bool Evaluate(EventContext ctx)
    {
        var e = ctx.EventOwner.EventOwnerEntity;
        return e.PrevState == From && e.State == To;
    }

    string IEventRequirement.Name => "FromToState";
    public EntityState FromState => From;
    public EntityState ToState => To;
    public bool HasStateTransition => true;
}
```

## 7. Preuves

| Affirmation | Niveau | Preuve |
|---|---|---|
| `FromToState` compare `From`+`To` | prouvé | `0x183BD9BA0` |
| `ToState` compare `State` | prouvé | `0x183BE4A60` |
| `StateLabel` prérequis + labels | prouvé | `0x183BE3F20` |
| `MeetRequirement` | prouvé | `0x183E1CFB0` |

**État** : complet.

---

## 8. Voir aussi

- [`../12_exigences_evenement.md`](../12_exigences_evenement.md)
- [`../services/03_exigences.md`](../services/03_exigences.md)
