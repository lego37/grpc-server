# services/01 — Contrat et combineur

**Namespace** : `Uncapped`. **État** : **complet**. **Types** : 19.

---

## Interfaces

| Interface | Membre | VA / preuve |
|---|---|---|
| `IEvaluateContext` | `bool Evaluate(EventContext)` | `IEvaluateContext.cs` |
| `IEvaluateContextConditional` | `LogicOperator` | `IEvaluateContextConditional.cs` |
| `ICondition<T>` | `LogicOperator`, `IComparable<T> Target` | `ICondition`1.cs` |
| `IEventRequirement` | `Name` (+ `Evaluate`) | `IEventRequirement.cs` |
| `IEventRequirementMonitor` | `Requirement`, `IsRepresentativeRequirement`, `MeetRequirement` | `IEventRequirementMonitor.cs` |
| `IStateRequirement` | `FromState`, `ToState`, `HasStateTransition` | `IStateRequirement.cs` |
| `ILabelRequirement` | `LabelFilter`, `PresentationLabelFilter` | `ILabelRequirement.cs` |
| `IStreakRequirement` | `List<IStreakTarget> StreakTargets` | `IStreakRequirement.cs` |
| `IUnitStreakRequirement` | `UnitType TargetUnitType` | `IUnitStreakRequirement.cs` |
| `ITargetRequirement` | `LabelFilter` | `ITargetRequirement.cs` |
| `IGenericLabelFilter` | `bool PassesFilter(IReadOnlySparseSet)` | `IGenericLabelFilter.cs` |
| `IStreakTarget` | (`IComparison<int>`) | `IStreakTarget.cs` |
| `ICastableCondition` | `bool CanCast(Simulation, SimPlayer)` | `ICastableCondition.cs` |
| `IAudioStateCondition` | `bool Compare(PlaybackContext)` | `IAudioStateCondition.cs` |
| `IMenuUIStateCondition` | `EvaluateNextTriggerState`, `UpdateCurrentTriggerState` | `IMenuUIStateCondition.cs` |
| `IQuestFilter` | `bool Filter(QuestRuntimeState)` | `IQuestFilter.cs` |

## Classe de base

```csharp
public abstract class Condition : IEvaluateContextConditional, IEvaluateContext
{
    public LogicOperator LogicOperator;                    // 0x10
    public abstract bool Evaluate(EventContext context);
    public abstract bool FetchContextValue(IContextValue contextValue,
                                           EventContext context);
}
```

## Enums et util

| Type | Valeurs / membre |
|---|---|
| `LogicOperator` | `Default=0`, `AND=1`, `OR=2` |
| `LogicOperatorUtil` | `static string ToString(LogicOperator)` |

## Combineur `EvaluateRequirement` — `0x183BD1650`

Appelé par `GroupCondition.Evaluate` (`0x183BC31F0`) et
`NotCondition.Evaluate` (`0x183BC4140`), et par
`EventRequirementElement.MeetRequirement` (`0x183E1CFB0`). Combine un tableau
de `IEvaluateContextConditional` selon `LogicOperator` (`OR` = `cmp r14d, 2`).

## Réimplémentation

Voir [`../09_contrat_conditions.md`](../09_contrat_conditions.md).

## Preuves

| Affirmation | Niveau | Preuve |
|---|---|---|
| signatures | prouvé | `_cond_api` |
| `Condition` abstrait + `LogicOperator` `0x10` | prouvé | `_cond_api` |
| combineur `0x183BD1650` | prouvé | `_dis_cond_logic.txt` |
| `LogicOperator` | prouvé | `LogicOperator.cs` |

**État** : complet.

---

## Voir aussi

- [`../09_contrat_conditions.md`](../09_contrat_conditions.md)
- [`02_conditions.md`](02_conditions.md)
