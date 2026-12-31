# services/02 — Exécution : contrôleur et owner

**Namespace** : `Uncapped.ObjectiveFramework`. **État** : **complet**.

| Type | Champs (offset) | Rôle |
|---|---|---|
| `ObjectiveController` | `UIConvasController`@0x18, `MissionDef`@0x20, `_uiControllerHandle`@0x28, `_taskCompleteSFX`@0x48, `_musicPlaybackcontext`@0x68, `_objectiveOwner`@0x70, `_gameDeps`@0x78, `_uiCamera`@0x80, `_stateMachine`@0x88, `_loadingFinished`@0x90, `_processUpdateHandle`@0x94, `BuildExpansionAbilityGroup`@0x98, `FTUEIntroAnnouncerEvent`@0xA0 | contrôleur de mission |
| `ObjectiveOwner` | voir [`../11`](../11_cycle_de_vie_objectif.md) §2 | exécution d'un objectif |
| `MenuObjectiveOwner` | `_gameDeps`@0x10, `_menuDeps`@0x18, `_controller`@0x20, `_audioOwner`@0x28, `_signalRouter`@0x30, `_dynamicGameObject`@0x38, `_dynamicUIObject`@0x40, `_completedObjectiveMeta`@0x48, `EventOwnerId`@0x50, `_eventContext`@0x58, contextes@0x60..0x78 | owner de tutoriel menu |
| `ObjectiveRuntimeData` | `EntryCount`@0x10 | compteur d'entrées |
| `ObjectiveExtensions` | — | `RefreshIContextValue(IContextValue, Condition[], EventContext)` |
| `ObjectiveTaskExtension` | — | `MarkTaskComplete(handle, color)`, `MarkTaskPending(handle, color, text)` |

---

## `ObjectiveController`

- `Init` (`0x183D73570` / MoveNext `0x183D73E30`) : charge l'UI, la mission, la
  musique, le SFX ; instancie `_objectiveOwner` ; s'abonne à
  `GameIntroCompletedSignal` / `ReadyToPlaySignal` (voir signaux).
- `StartMission(eventName)` (`0x183D73AD0`) : si `_loadingFinished`, déclenche
  `_stateMachine` (`+0x88`).
- `ProcessLateUpdate` (`0x183D73730` / `0x183D746D0`) : boucle.
- `GameIntroCompleted` (`0x183D73B10`) : traite la fin d'intro.
- `ForceStart` (`0x183D73C70`) / `FinishedLoading` (`0x183D73D00`).
- `CleanUp` (`0x183D737D0`) / `EndMission` (`0x1806AF170`).

## `MenuObjectiveOwner`

- `Init(menuDeps, gameDeps, UIMenuTutorialController)` ;
- `SpawnObject` / `SpawnUIObject` / `DespawnObject` / `DespawnUIObject` /
  `DespawnAll*` ;
- `MarkMenuTutorialComplete(MainMenuTutorialFlags)` ;
- `EndTutorial()`, `CleanUp()`, `SetPlayerInputEnabled(bool)` ;
- implémente `IEventOwner` (`EventOwnerId`, `TriggerTimelineEvent`).

## `ObjectiveExtensions`

`RefreshIContextValue(contextValue, conditions, eventContext)` : met à jour un
`IContextValue` à partir des conditions (utilisé par les unités UI).

## `ObjectiveTaskExtension`

- `MarkTaskComplete(AsyncOperationHandle<GameObject> task, Color color)` ;
- `MarkTaskPending(..., string text)`.

## Réimplémentation (extrait)

```csharp
public void StartMission(string eventName)
{
    if (!_loadingFinished) return;
    _stateMachine.Trigger(eventName);   // Visual Scripting
}
```

## Preuves

| Affirmation | Niveau | Preuve |
|---|---|---|
| `StartMission` → `_stateMachine` | prouvé | `0x183D73AD0` |
| `EnterObjective`/`ExitObjective` | prouvé | `0x183D78600` / `0x183D788C0` |
| `ObjectiveExtensions.RefreshIContextValue` | prouvé | signature `DiffableCs` |

**État** : complet.

---

## Voir aussi

- [`../02_flux_execution.md`](../02_flux_execution.md)
- [`../11_cycle_de_vie_objectif.md`](../11_cycle_de_vie_objectif.md)
- [`../fonctions/02_objective_owner_enter_exit.md`](../fonctions/02_objective_owner_enter_exit.md)