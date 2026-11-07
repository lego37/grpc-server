# fonctions/02 — `ObjectiveOwner` : entrée, sortie, mise à jour

**Rôle** : prouver la séquence d'exécution d'un objectif.

**État** : **complet**.

---

## 1. Séquence

```text
ActivateObjective(def)        0x183D78250
  LoadAsset()                 0x183D78410
  PreEnterCleanUp()           0x183D784B0
  EnterObjective()            0x183D78600 (coroutine d__47)
  ProcessReady()              0x183D77C20
  UpdateActiveTask()          0x183D78DF0 (coroutine d__53)
  ExitObjective(status, skip) 0x183D788C0 (coroutine d__49)
  ObjectiveCleanUp(status)    0x183D786A0
  CleanUpTaskHistory(instant) 0x183D78550 (coroutine d__46)
```

`EnterObjective`/`ExitObjective` sont des **coroutines** : le corps utile est
dans `d__47.MoveNext` (`0x183D7D500`) / `d__49.MoveNext` (`0x183D7E8A0`).

## 2. `EnterObjective` (`d__47.MoveNext` — `0x183D7D500`)

- `Debug.Log("Enter Objective: " + <nom>)` ;
- `ElapsedUnscaledSimTimeSeconds` (`0x183E65040`) pour `_onEnterSimFrame` ;
- applique `MetaDataArray` (`UIElementFlag`, `UseHighlightArrowDirection`) ;
- `ObjectiveUIController.StartFocus(UIFocusContextValues)` (`0x183AEE2E0`) ;
- `Reset()` (`0x183AEC000`) ;
- `RGameObjectiveUIController.DisplayKeyboardOnDefaultBinding(...)` (`0x183D80840`) ;
- log `"rangepreview - fail to load"` si échec du range preview.

## 3. `ExitObjective` (`d__49.MoveNext` — `0x183D7E8A0`)

- `Debug.Log("Exit Objective: {0} reason {1}")` ;
- `ObjectiveCleanUp(status)` (`0x183D786A0`) ;
- `Addressables.ReleaseInstance(...)` du prefab de tâche ;
- `UpdateActiveTask()` (`0x183D78DF0`).

## 4. `UpdateActiveTask` (`d__53.MoveNext` — `0x183D7FBF0`)

- suit la progression de l'objectif actif (conditions, tâches) ;
- met à jour l'UI (`ObjectiveUIController`) ;
- prépare la sortie quand l'objectif est `Complete`/`CanSkip`.

## 5. Preuves

| Affirmation | Niveau | Preuve |
|---|---|---|
| log d'entrée/sortie | prouvé | chaînes `"Enter Objective: "` / `"Exit Objective: {0} reason {1}"` |
| `StartFocus` | prouvé | `0x183AEE2E0` |
| `ObjectiveCleanUp` | prouvé | `0x183D786A0` |
| Release Addressables | prouvé | `0x184588D20` |

**État** : complet.

---

## 6. Voir aussi

- [`../11_cycle_de_vie_objectif.md`](../11_cycle_de_vie_objectif.md)
- [`../services/02_execution_controller_owner.md`](../services/02_execution_controller_owner.md)