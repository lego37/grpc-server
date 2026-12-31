# 02 — Flux d'exécution

**Rôle** : ordre réel du contenu solo, du chargement de la mission à la
sortie d'un objectif, avec les VA.

---

## 1. Vue d'ensemble

```text
[Asset] MissionDefinition (DefaultFTUETutorialMission)
        ObjectiveController (RGame/Content/FTUE/ObjectiveController.asset)
[Entrée en scène FTUE]
  ObjectiveController.Init(gameDeps, menuDeps, game)        (coroutine)
      charge UIConvasController (AssetReference), MissionDef,
      MissionMusic, TaskCompleteSFX
      crée ObjectiveOwner
  ObjectiveOwner.Init(uiCamera, menuDeps, gameDeps, objectiveController)
  ObjectiveController.StartMission(eventName)               0x183D73AD0
      if (!_loadingFinished) return
      _stateMachine.Trigger(eventName)                      [virtuel]
[Graphe Visual Scripting]
  FTUEtutorial (3 états) ou MainMenuTutorial (6 états)
      les unités appellent le C# :
        EnterObjective         -> ObjectiveOwner.EnterObjective()
        ObjectiveUpdateNode    -> ObjectiveOwner.GetObjectiveStatus()
        ExitObjective          -> ObjectiveOwner.ExitObjective(status, skip)
        SetArmyResources / SpawnUnitTypeOnMarker / ArmyBuildExpansion /
        CameraToMapMarker / Highlight* / WaitFor* ...
[Objectif]
  ObjectiveOwner.LoadAsset -> PreEnterCleanUp -> EnterObjective
      -> ProcessReady -> UpdateActiveTask -> ExitObjective
      -> ObjectiveCleanUp(status) -> CleanUpTaskHistory
[UI]
  ObjectiveUIController : titre, description, pointeur, tips, counter
[Fin]
  ObjectiveController.EndMission() / CleanUp()
```

---

## 2. `ObjectiveController`

| Méthode | VA |
|---|---|
| `Init(gameDeps, menuDeps, game)` (coroutine `d__27`) | `0x183D73570` (MoveNext `0x183D73E30`) |
| `ProcessLateUpdate()` (coroutine `d__28`) | `0x183D73730` (MoveNext `0x183D746D0`) |
| `StartMission(eventName)` | `0x183D73AD0` |
| `GameIntroCompleted(GameIntroCompletedSignal)` | `0x183D73B10` |
| `ForceStart()` | `0x183D73C70` |
| `FinishedLoading()` | `0x183D73D00` |
| `CleanUp()` / `EndMission()` | `0x183D737D0` / `0x1806AF170` |

### `StartMission` — `0x183D73AD0` (prouvé)

```asm
cmp  byte ptr [rcx+0x90],0     ; _loadingFinished
je   return
mov  rcx,[rcx+0x88]            ; _stateMachine
mov  rax,[rcx]                 ; vtable
mov  r8,[rax+0x350]
jmp  qword ptr [rax+0x348]     ; Trigger/Start(eventName)
```

**Aucune logique de mission dans le C#** : c'est la `StateMachine` du graphe qui
décide. `_loadingFinished` (`+0x90`) garde la mission tant que `Init` n'est pas
terminée.

### `Init` / `ProcessLateUpdate`

- `Init` : charge l'UI (`UIConvasController`), la `MissionDefinition`, la
  musique et le SFX, s'abonne à `GameIntroCompletedSignal` (voir
  [`../signals/`](../signals/README.md)) ;
- `ProcessLateUpdate` : boucle de mise à jour de la mission (coroutine
  `d__28`).

---

## 3. `ObjectiveOwner`

Champs : `_objectiveRuntimeData` (`Dictionary<ObjectiveDefinition,ObjectiveRuntimeData>` `+0x28`),
`_objectiveHistory` (`+0x30`), `_activeObjective` (`+0x38`),
`_eventContext` (`+0x100`), `_gameMode` (`+0xD8`),
`_completedObjectiveMeta` (`HashSet<ObjectiveMetaID>` `+0xF0`).

| Méthode | VA | Rôle |
|---|---|---|
| `LoadAsset()` | `0x183D78410` | charge le prefab de tâche (`Addressables`) |
| `PreEnterCleanUp()` | `0x183D784B0` | nettoyage avant entrée |
| `EnterObjective()` | `0x183D78600` | démarre la coroutine `d__47` |
| `UpdateActiveTask()` | `0x183D78DF0` | coroutine `d__53` |
| `ExitObjective(status, skip)` | `0x183D788C0` | coroutine `d__49` |
| `CleanUpTaskHistory(instant)` | `0x183D78550` | coroutine `d__46` |
| `CheckConditions(Condition[])` | `0x183D7B8B0` | évalue les conditions |
| `PrewarmConditions(Condition[])` | `0x183D7BA70` | préchauffe |
| `GetObjectiveStatus()` | `0x183D77FD0` | statut courant |
| `ActivateObjective(ObjectiveDefinition)` | `0x183D78250` | active un objectif |
| `ProcessLateUpdate()` | `0x183D77710` | boucle |

### `EnterObjective` (coroutine `d__47.MoveNext` — `0x183D7D500`)

Preuves extraites du corps :

- journalise `"Enter Objective: " + <nom>` (`Debug.Log`) ;
- lit `ElapsedTimeContextData` (`get_ElapsedUnscaledSimTimeSeconds`
  `0x183E65040`) pour horodater l'entrée ;
- applique le `UIElementFlag` (`TypeInfo` `0x186AF2BB8`) et
  `UseHighlightArrowDirection` ;
- `ObjectiveUIController.StartFocus(UIFocusContextValues)` (`0x183AEE2E0`) ;
- `Reset()` (`0x183AEC000`) ;
- `RGameObjectiveUIController.DisplayKeyboardOnDefaultBinding(...)` (`0x183D80840`) ;
- journalise error `"rangepreview - fail to load"` si le range preview échoue.

### `ExitObjective` (coroutine `d__49.MoveNext` — `0x183D7E8A0`)

- journalise `"Exit Objective: {0} reason {1}"` (nom + `ObjectiveStatus`) ;
- `ObjectiveCleanUp(status)` (`0x183D786A0`) ;
- `Addressables.ReleaseInstance(...)` du prefab de tâche ;
- rappelle `UpdateActiveTask()` (`0x183D78DF0`).

**Ordre** : `LoadAsset → PreEnterCleanUp → EnterObjective → (ProcessReady) →
UpdateActiveTask → ExitObjective → ObjectiveCleanUp → CleanUpTaskHistory`.

---

## 4. Le graphe

### 4.1 `FTUEtutorial` (StateGraph)

- état `3` (départ) → `15` sur l'événement **`Tutorial1`** ;
- état `3` → `825` sur **`Tutorial2`** ;
- état `15` → `825` sur **`Tutorial2`**.

- état `15` = **202 unités** (séquence FTUE : ressources, constructions,
  upgrades, camera, highlights) ;
- état `825` = **141 unités** (tutoriel combat/contre).

### 4.2 `MainMenuTutorial` (StateGraph)

6 états, transitions : `StartProvingGroundsTutorial`,
`StartDeckBuildingTutorial`, `StartDeckBuildingGuardianShieldTutorial`,
`HighlightPractiveVAI`, `StartDeckRecommendationTutorial`, `EndTutorial`.

### 4.3 Macros

- `ObjectiveStage` : `EnterObjective` → `ObjectiveUpdateNode` → `ExitObjective`
  (séquence de base d'un objectif) ;
- `AttackMissionCommon` : `ConditionCheck` × 2 + sous-graphes.

Détails et unités par état : [`annexes/graphes.md`](annexes/graphes.md).

---

## 5. Statuts et méta

- `ObjectiveStatus` : `Pending=0`, `DependencyFailed=1`, `CanSkip=2`,
  `Complete=3`.
- `ObjectiveDefinition.MetaDataArray` : `IObjectiveMeta[]` (ex. `UIElementFlag`)
  appliqués à l'entrée.
- `ObjectiveDefinition.Conditions` : `Condition[]` évaluées par
  `ObjectiveOwner.CheckConditions` (`0x183D7B8B0`).
- `ObjectiveDefinition.Dependency` / `SkipIfObjectiveComplete` : chaînage.

Détails : [`11_cycle_de_vie_objectif.md`](11_cycle_de_vie_objectif.md).

---

## 6. UI

`ObjectiveUIController` (`0x18070…`+) porte : `Title`, `TaskPrefab`,
`TaskStackTarget`, `ReadyButton`, `Pointer`, `CounterUI`, `TutorialTipController`,
`UIIndicator`. `RGameObjectiveUIController` ajoute le clavier flottant et
l'audio d'intro. Détails : [`13_ui_et_popups.md`](13_ui_et_popups.md).

---

## 7. Voir aussi

- [`11_cycle_de_vie_objectif.md`](11_cycle_de_vie_objectif.md)
- [`12_unites_visual_scripting.md`](12_unites_visual_scripting.md)
- [`fonctions/`](fonctions/README.md)