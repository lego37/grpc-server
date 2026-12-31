# 04 — Points d'entrée et extensions

**Rôle** : où intervenir pour modifier le FTUE, un objectif ou un tutoriel.

---

## 1. Ajouter/modifier une étape FTUE

| Objectif | Point |
|---|---|
| changer un texte/condition d'étape | éditer l'asset `ObjectiveDefinition` (136) |
| ajouter une étape | créer un `ObjectiveDefinition` + le référencer dans le graphe (`Literal` → `ObjectiveDefInput`) |
| changer l'enchaînement | éditer le `StateGraph` `FTUEtutorial` (`FTUEtutorial.asset`) |
| changer la carte/scène | éditer `DefaultFTUETutorialMission.GameScene` |
| changer la musique/SFX | `MissionDefinition.MissionMusic` / `TaskCompleteSFX` |
| changer les couleurs de tâche | `MissionDefinition.TaskPendingColor` / `TaskCompleteColor` |

## 2. Créer une nouvelle mission

1. `MissionDefinition` (asset) : `GameMode`, `GameScene`, `MissionMusic`,
   `TaskCompleteSFX`, couleurs ;
2. `ObjectiveController` (asset) : `UIConvasController`, `MissionDef`,
   `BuildExpansionAbilityGroup`, `FTUEIntroAnnouncerEvent` ;
3. un `StateGraph` (macro / asset) avec les états de la mission ;
4. brancher le `StateMachine` sur le GameObject de scène (`ScriptMachine`) ;
5. `ObjectiveController.Init` puis `StartMission(eventName)`.

Recette : [`06_recettes.md`](06_recettes.md).

## 3. Ajouter une unité de graphe

Hériter de `Unit` (ou `WaitUnit` pour attendre) :

```csharp
[TypeIcon(typeof(CustomEvent))]
[UnitCategory("RGame")]
public class MyObjectiveUnit : Unit
{
    [DoNotSerialize] public ValueInput Target;
    [DoNotSerialize] public ControlInput Enter;
    [DoNotSerialize] public ControlOutput Exit;

    protected override void Definition()
    {
        Target = ValueInput<GameObject>("Target", null);
        Enter = ControlInput("Enter", flow => { Execute(flow); return Exit; });
        Exit = ControlOutput("Exit");
        Succession(Enter, Exit);
    }
    private void Execute(Flow flow) { /* ... */ }
}
```

Pour un nœud **asynchrone**, hériter de `WaitUnit` et implémenter
`protected override IEnumerator Await(Flow flow)` (voir
[`12_unites_visual_scripting.md`](12_unites_visual_scripting.md)).

## 4. Ajouter une méta d'objectif

Implémenter `IObjectiveMeta` (ex. `UIElementFlag`) et l'ajouter à
`ObjectiveDefinition.MetaDataArray`. Les méta sont appliquées à l'entrée de
l'objectif (`ObjectiveOwner.EnterObjective`).

## 5. Ajouter un exécutable (réaction à un événement d'objectif)

Implémenter `IExectuableMeta` (méthode
`Execute(IObjectiveContextProvider, IEventOwner, IGameDependenciesProvider)`)
et l'ajouter à `ObjectiveStartEvent` / `ObjectiveCompleteEvent` /
`ObjectiveOnActivateEvent` / `ObjectiveOnExitEvent` / `ObjectiveSkippedEvent` /
`ObjectiveCanSkipEvent` (`ExecutableMetaList`).

## 6. Ajouter une condition d'objectif

Créer un `Condition` (LOT-11) et l'ajouter à `ObjectiveDefinition.Conditions`
ou à `DynamicObjectiveDefinition.TriggerConditions`.

## 7. Points d'entrée UI

| Élément | Classe |
|---|---|
| titre/description/tâches | `ObjectiveUIController` |
| tip | `UITutorialTipController`, `TutorialTipHighlight` |
| compteur (contres) | `CounterUIController`, `HighlightCounterSquare` |
| clavier flottant | `UIFloatingKeyboardDisplay`, `FloatingKeyboardKeyVM` |
| popups ciblés | `TargetedPopupUITrigger`, `TargetPopupUIDefinition` |
| highlights menu | `HighlightMainMenuButton`, `HighlightDeckEdit`, ... |

## 8. Ne pas faire

- mettre la logique d'enchaînement dans le C# : elle est dans le graphe ;
- modifier un asset `ObjectiveDefinition` sans vérifier ses références
  (`Dependency`, `SkipIfObjectiveComplete`) ;
- oublier `ObjectiveOwner` : les unités échouent sans contexte ;
- confondre `fileID` seul : toujours vérifier le **GUID** (voir `07` §2).

---

## 9. Voir aussi

- [`06_recettes.md`](06_recettes.md)
- [`12_unites_visual_scripting.md`](12_unites_visual_scripting.md)
- [`10_assets_et_graphes.md`](10_assets_et_graphes.md)