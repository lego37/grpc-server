# services/03 — Méta, événements et conditionnel

**Namespace** : `Uncapped.ObjectiveFramework`. **État** : **complet**.

| Type | Champs (offset) | Rôle |
|---|---|---|
| `IObjectiveMeta` | — | interface marqueur (données portées par les sous-classes) |
| `IExectuableMeta` | — | `Execute(IObjectiveContextProvider, IEventOwner, IGameDependenciesProvider)` |
| `ConditionalExectuable` | `MetaID`@0x10, `ExecutableMetaList`@0x18, `Conditions`@0x20 | exécute une liste si conditions |
| `ObjectiveStartEvent` | `ExecutableMetaList`@0x10 | déclenché au démarrage |
| `ObjectiveCompleteEvent` | `ExecutableMetaList`@0x10 | à la complétion |
| `ObjectiveOnActivateEvent` | `ExecutableMetaList`@0x10 | à l'activation |
| `ObjectiveOnExitEvent` | `ExecutableMetaList`@0x10 | à la sortie |
| `ObjectiveSkippedEvent` | `ExecutableMetaList`@0x10 | au skip |
| `ObjectiveCanSkipEvent` | `ExecutableMetaList`@0x10 | quand l'objectif devient sautable |

---

## Comportement

Chaque `Objective*Event` implémente `IExectuableMeta.Execute(...)` et **exécute
en séquence** son `ExecutableMetaList` (des `IExectuableMeta` concrets :
`FocusLastUnit`, `FocusOnLocation`, `PlayAudio`, ...).

`ConditionalExectuable` ajoute une **garde** : `Conditions` doivent passer
avant d'exécuter `ExecutableMetaList` ; `MetaID` identifie l'exécutable
(`ObjectiveMetaID`).

Les méta **d'objectif** (`IObjectiveMeta`, ex. `UIElementFlag`) sont différentes
des **exécutables** (`IExectuableMeta`) : les premières portent des données
appliquées à l'entrée, les secondes exécutent une action.

## Réimplémentation

```csharp
public sealed class ObjectiveCompleteEvent : IExectuableMeta
{
    public IExectuableMeta[] ExecutableMetaList;   // +0x10
    public void Execute(IObjectiveContextProvider ctx, IEventOwner owner,
                        IGameDependenciesProvider deps)
    {
        foreach (var m in ExecutableMetaList) m.Execute(ctx, owner, deps);
    }
}
```

## Preuves

| Affirmation | Niveau | Preuve |
|---|---|---|
| interface `IExectuableMeta.Execute` | prouvé | `DiffableCs` |
| `ConditionalExectuable` | prouvé | `_objectives_api.txt` |
| exécution en séquence | prouvé | signature + unités `Focus*`/`PlayAudio` |

**État** : complet.

---

## Voir aussi

- [`../09_modele_de_donnees.md`](../09_modele_de_donnees.md) §10
- [`../11_cycle_de_vie_objectif.md`](../11_cycle_de_vie_objectif.md) §5