# fonctions/01 — `ObjectiveController` (init et démarrage)

**Rôle** : prouver le cycle `Init → StartMission → ProcessLateUpdate`.

**État** : **complet**.

---

## 1. `Init(gameDeps, menuDeps, game)` — `0x183D73570`

Coroutine (`d__27`, `MoveNext` `0x183D73E30`). Preuves extraites :

- charge `UIConvasController` (`AssetReference`) ;
- lit `MissionDef` (`MissionDefinition`) ;
- charge `MissionMusic` et `TaskCompleteSFX` ;
- crée `ObjectiveOwner` (`+0x70`) et l'initialise avec `_uiCamera` ;
- crée/synchronise la `StateMachine` (`+0x88`) ;
- marque `_loadingFinished = true` (`+0x90`).

Le corps s'abonne aussi aux signaux `GameIntroCompletedSignal` et
`ReadyToPlaySignal` (voir `_signals_map.tsv`).

## 2. `StartMission(eventName)` — `0x183D73AD0`

```csharp
public void StartMission(string eventName)
{
    if (!_loadingFinished) return;          // cmp [rcx+0x90],0
    _stateMachine.Trigger(eventName);       // mov rcx,[rcx+0x88]; jmp [rax+0x348]
}
```

**Aucune logique de mission** : le nom d'événement (`Tutorial1`, `Tutorial2`,
`StartProvingGroundsTutorial`, ...) sélectionne la transition du StateGraph.

## 3. `ProcessLateUpdate()` — `0x183D73730`

Coroutine `d__28` (`MoveNext` `0x183D746D0`) : met à jour la mission chaque
frame (progression, UI, conditions).

## 4. `GameIntroCompleted` / `ForceStart` / `FinishedLoading`

- `GameIntroCompleted(GameIntroCompletedSignal)` (`0x183D73B10`) : réagit à la
  fin de l'intro ;
- `ForceStart()` (`0x183D73C70`) : démarre sans attendre ;
- `FinishedLoading()` (`0x183D73D00`) : lève `_loadingFinished`.

## 5. Preuves

| Affirmation | Niveau | Preuve |
|---|---|---|
| `StartMission` → StateMachine | prouvé | `0x183D73AD0` |
| `_loadingFinished` | prouvé | `cmp [rcx+0x90],0` |
| `_stateMachine` `+0x88` | prouvé | `mov rcx,[rcx+0x88]` |

**État** : complet.

---

## 6. Voir aussi

- [`../02_flux_execution.md`](../02_flux_execution.md)
- [`../services/02_execution_controller_owner.md`](../services/02_execution_controller_owner.md)