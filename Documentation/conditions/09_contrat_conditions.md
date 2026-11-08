# 09 — Contrat des conditions

**Rôle** : décrire le contrat exact et réimplémentable des conditions.

---

## 1. `IEvaluateContext`

```csharp
public interface IEvaluateContext
{
    bool Evaluate(EventContext context);
}
```

Le contrat **minimal** : toute chose évaluable dans un événement. `EventContext`
porte au moins le propriétaire (`IEventOwner`) et l'accès aux dépendances
(`IGameDependenciesProvider`).

## 2. `IEvaluateContextConditional`

```csharp
public interface IEvaluateContextConditional : IEvaluateContext
{
    LogicOperator LogicOperator { get; }
}
```

Sert au **combineur** : un élément conditionnel peut être combiné en `AND`/`OR`.

## 3. `ICondition<T>`

```csharp
public interface ICondition<T> : ...      // ICondition`1
{
    LogicOperator LogicOperator { get; }
    IComparable<T> Target { get; }
}
```

Variante typée : une condition avec une **cible** comparable (utilisée par les
comparaisons génériques type `IntStreakTarget`).

## 4. `Condition` (abstrait)

```csharp
public abstract class Condition : IEvaluateContextConditional, IEvaluateContext
{
    public LogicOperator LogicOperator;                    // 0x10

    LogicOperator IEvaluateContextConditional.LogicOperator => LogicOperator;

    public abstract bool Evaluate(EventContext context);
    public abstract bool FetchContextValue(IContextValue contextValue,
                                           EventContext context);
}
```

Preuve : `Condition` (`_cond_api`), `LogicOperator` — champ `+0x10`.

- `Evaluate` : décision booléenne.
- `FetchContextValue` : remplissage de valeurs de contexte (UI/tooltip), séparé
  de la décision.
- `LogicOperator` : lu par le combineur.

## 5. Le combineur `EvaluateRequirement` — `0x183BD1650`

```csharp
// reconstruction à partir du désassemblage
static bool EvaluateRequirement(IEvaluateContextConditional[] conditions,
                                EventContext context)
{
    bool acc = true;                       // AND par défaut
    foreach (var c in conditions)
    {
        bool v = ((IEvaluateContext)c).Evaluate(context);
        if (c.LogicOperator == LogicOperator.OR)   // cmp r14d, 2
            acc = acc || v;
        else                                       // AND / Default
            acc = acc && v;
    }
    return acc;
}
```

Preuve : `GroupCondition.Evaluate` (`0x183BC31F0`) `jmp 0x183BD1650`,
`NotCondition.Evaluate` (`0x183BC4140`) `call 0x183BD1650` ; le corps lit
`IEvaluateContextConditional` (`0x186B17438`) et compare `LogicOperator` à `2`.

> Détail : `NotCondition` inverse l'évaluation de ses enfants ; en pratique il
> évalue le tableau puis renvoie `!` du résultat.

## 6. Conditions de label

```csharp
// SelfLabelCondition.Evaluate 0x183BC6E10
bool ok = CheckCurrentSimFrameLabelRequirement(simulation,       // 0x183BD0D30
                                               presentationBuffers,
                                               entityId,
                                               LabelFilter,
                                               PresentationLabelFilter);
```

```csharp
// CheckCurrentSimFrameLabelRequirement 0x183BD0D30
bool CheckCurrentSimFrameLabelRequirement(...)
{
    // lit la frame courante (IReadOnlySimFrameCollection)
    var frame = sim.CurrentFrame;                  // IReadOnlySimFrameComponentBuffers
    var unitLabels = frame.LabelBuffer;            // CachedLabelSet<UnitLabelType>
    var presLabels = frame.PresentationLabelBuffer;// CachedLabelSet<PresentationLabelType>
    return EventCheckUtil.PassesSimFrameLabels(UnitLabelCache,
                                               PresentationLabelCache,
                                               unitLabels, presLabels,
                                               entityId, labelFilter,
                                               presentationLabelFilter); // 0x183BD12B0
}
```

## 7. Conditions par genre (signatures)

| Condition | Champ canevas | `Evaluate` VA |
|---|---|---:|
| `FundCondition` | `PrimeFund`, `SecondaryFund` | `0x183BC2DE0` |
| `SupplyCondition` | `SupplyPercent` | `0x183BC63F0` |
| `GameTimeCondition` | `TimeRange` | `0x183BC3150` |
| `GameModeCondition` | `GameMode` | `0x183BC3020` |
| `WaitTimeCondition` | `Seconds` | `0x183BCF9A0` |
| `AnyTechUpCondition` | `ArmyId`, `MustBeComplete` | `0x183BB DAB0` |
| `TechUpCondition` | `ArmyId`, `UpgradeAbility`, ... | `0x183BC70A0` |
| `TotalOfUnitTypeInPlay` | `ArmyId`, `UnitType`, `Filter`, `RequiredCountNumber` | `0x183BC9160` |
| `UnitTypeProduced` | `UnitType`, `Filter`, `RequiredCountNumber` | `0x183BCC380` |
| `UnitTypeKilled` | `UnitType`, `Filter`, `RequiredCount` | `0x183BCBA20` |
| `InStateCondition` | `IsState` | `0x183BC37C0` |
| `ExitStateCondition` | `ExitState` | `0x183BC2B10` |
| `SelfLabelCondition` | `LabelFilter`, `PresentationLabelFilter` | `0x183BC6E10` |
| `TargetLabelCondition` | `LabelFilter`, `PresentationLabelFilter` | `0x183BC6C50` |
| `ObjectiveCondition` | `Objective` | `0x183BC41F0` |

> `AnyTechUpCondition.Evaluate` VA exacte : `0x183BBDAB0` (RVA `3bbdab0`).

## 8. Réimplémentation minimale

```csharp
[Serializable]
public class MyUnitCountCondition : Condition
{
    public uint ArmyId;                  // 0x18
    public IntKey<UnitType> UnitType;    // 0x1C
    public int RequiredCount = 1;        // 0x20

    public override bool Evaluate(EventContext context)
    {
        var deps = context.EventOwner.GameDependencies;    // IGameDependenciesProvider
        var frame = deps.Simulation.CurrentFrame;
        int n = 0;
        foreach (var entity in frame.AliveEntities(ArmyId))  // reconstruction
            if (entity.UnitType == UnitType) n++;
        return n >= RequiredCount;
    }

    public override bool FetchContextValue(IContextValue value, EventContext ctx)
        => false;
}
```

## 9. Preuves

| Affirmation | Niveau | Preuve |
|---|---|---|
| `Condition` abstrait + `LogicOperator` `+0x10` | prouvé | `_cond_api` |
| `IEvaluateContext.Evaluate(EventContext)` | prouvé | `IEvaluateContext.cs` |
| combineur `0x183BD1650` | prouvé | `_dis_cond_logic.txt` |
| `PassesSimFrameLabels` | prouvé | `0x183BD12B0` |
| VAs des conditions | prouvé | `names_index.tsv` |

**État** : complet.

---

## 10. Voir aussi

- [`10_conditions_par_domaine.md`](10_conditions_par_domaine.md)
- [`02_flux_execution.md`](02_flux_execution.md)
