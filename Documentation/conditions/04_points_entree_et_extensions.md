# 04 — Points d'entrée et extensions

**Rôle** : où intervenir pour modifier ou étendre les conditions, exigences et
labels.

---

## 1. Ajouter une condition

Une condition dérive de `Condition` (classe abstraite) ; ses champs publics sont
sérialisés dans l'éditeur.

```csharp
[Serializable]
public sealed class MyCondition : Condition
{
    public uint ArmyId;                 // 0x18
    public IntKey<UnitType> UnitType;   // 0x1C

    public override bool Evaluate(EventContext context)
    {
        // lire le propriétaire de l'événement
        var owner = context.EventOwner;              // get_EventOwner 0x183BD1880
        var sim = context.GameDependencies.Simulation;
        // ... décision ...
        return result;
    }

    public override bool FetchContextValue(IContextValue contextValue, EventContext context)
    {
        return false;
    }
}
```

Puis l'utiliser dans `EventRequirementElement.Conditions` (`Condition[]`,
`+0x28`) et/ou `GroupCondition.Conditions` (`+0x18`).

> La condition doit être dans `Uncapped` et être sérialisable
> (`[Serializable]`/`ScriptableObject`) : `EventRequirementElement` est un asset
> (`IntegerElement<EventRequirementElement, EventRequirementTable>`).

## 2. Combiner des conditions

```csharp
var group = new GroupCondition { Conditions = new Condition[] { a, b, c } };
// a, b, c portent chacun leur LogicOperator (0x10) : AND=1 / OR=2
bool ok = group.Evaluate(ctx);      // -> EvaluateRequirement 0x183BD1650
```

`NotCondition` inverse l'évaluation de son tableau (`+0x18`).

## 3. Ajouter un filtre de label

Un `LabelFilter` est un `GenericLabelFilter<EntityLabel>` : il suffit d'alimenter
`RequiredLabels` / `ExcludedLabels`.

```csharp
var filter = new LabelFilter();
filter.RequiredLabels = new[] { new IntKey<EntityLabel>(10) };
filter.ExcludedLabels = new[] { new IntKey<EntityLabel>(11) };
bool pass = filter.PassesFilter(labelSet);   // GenericLabelFilter<T>
```

`PresentationLabelFilter` est le pendant pour `PresentationLabel`.

## 4. Ajouter une exigence d'événement

Implémenter `IEventRequirement` (`Evaluate` + `Name`) puis, si elle est
suivie par un monitor, `IEventRequirementMonitor` :

```csharp
public sealed class MyRequirement : IEventRequirement
{
    public bool Evaluate(EventContext context) => ...;
    string IEventRequirement.Name => "MyRequirement";
}
```

Voir un `EventRequirementElement` la référer via
`EventRequirementElement.Requirement` (`+0x20`).

## 5. Ajouter une exigence d'état

Implémenter `IStateRequirement` (`FromState`, `ToState`,
`HasStateTransition`) ; combiner avec `ILabelRequirement` pour filtrer les
labels. Exemples : `FromToStateRequirement`, `ToStateRequirement`,
`StateLabelRequirement`.

## 6. Référencer une exigence par table

```csharp
var conditional = new EventRequirementConditional
{
    EventRequirementFromTable = new IntKey<EventRequirementElement>(42), // +0x10
    // ou CustomRequirement (+0x18) si pas de table (key == -1)
    LogicOperator = LogicOperator.AND,
};
var resolved = conditional.ResolveEventRequirement();   // 0x183BDA680
```

## 7. Ajouter un filtre de quête

Implémenter `IQuestFilter.Filter(QuestRuntimeState)` ; enregistrer dans
`QuestFilterManager.GetQuestFilter(QuestFilterType)`.

## 8. Enregistrer les exigences d'un événement

```csharp
var cache = owner.RequirementCache;      // EventTriggerRequirementCache
cache.RegisterRequirementEvents(unitStateEvents, owner);   // classe le par catégorie
cache.MarkAsImmutable();
```

`RegisterRequirementEvents` classe les événements en `_noRequirementEvents`,
`_labelEvents`, `_hitEvents`, `_assetCreationEvents`,
`_armyColorChangedEvents`, `_interactionEvents`, `_streakEvents`,
`_eventsByEntityState`, `_eventsByEntityStateTransitions`.

## 9. Ne pas faire

- **modifier** `LogicOperator` d'une condition sans comprendre le combineur :
  `Default` (0) est traité comme `AND` ;
- supposer qu'une condition renvoie `false` sans contexte : `TargetLabelCondition`
  loggue `"no target input provided..."` et renvoie faux si `IUnitTargetInputData`
  est absent ;
- éditer les types générés (`CachedLabelSet<T>`, `LabelSetCache<T>`) ;
- appeler `Evaluate` hors d'un `EventContext` valide (le propriétaire
  `IEventOwner` est requis) ;
- oublier `FetchContextValue` : les tooltips UI l'utilisent pour la description.

---

## 10. Voir aussi

- [`06_recettes.md`](06_recettes.md)
- [`09_contrat_conditions.md`](09_contrat_conditions.md)
- [`10_conditions_par_domaine.md`](10_conditions_par_domaine.md)
