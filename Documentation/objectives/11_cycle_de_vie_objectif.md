# 11 — Cycle de vie d'un objectif

**Rôle** : décrire l'état d'un objectif, son entrée/sortie, l'évaluation des
conditions et l'application des méta.

---

## 1. Statuts (`ObjectiveStatus`)

| Valeur | Nom | Signification |
|---:|---|---|
| 0 | `Pending` | objectif en cours |
| 1 | `DependencyFailed` | une dépendance n'est pas satisfaite |
| 2 | `CanSkip` | l'objectif peut être ignoré |
| 3 | `Complete` | objectif terminé |

`ObjectiveOwner.GetObjectiveStatus()` (`0x183D77FD0`) retourne l'état courant ;
`ObjectiveUpdateNode.GetStatus(Flow)` (`0x180929E70`) l'expose au graphe.

---

## 2. Champs de `ObjectiveOwner`

| Offset | Champ | Type |
|---:|---|---|
| `+0x10` | `_deps` | `IGameDependenciesProvider` |
| `+0x18` | `_objectiveController` | `IObjectiveController` |
| `+0x20` | `_objectiveUIController` | `ObjectiveUIController` |
| `+0x28` | `_objectiveRuntimeData` | `Dictionary<ObjectiveDefinition,ObjectiveRuntimeData>` |
| `+0x30` | `_objectiveHistory` | `Dictionary<ObjectiveDefinition,AsyncOperationHandle<GameObject>>` |
| `+0x38` | `_activeObjective` | `ObjectiveDefinition` |
| `+0x40` | `_audioOwner` | `AudioOwner` |
| `+0x48`..`+0xA0` | `_rangePreview` / `_hoverObject` / `_uiOnLocation` | handles Addressables |
| `+0xB8` | `_onEnterSimFrame` | int |
| `+0xBC` | `_showRangePreview` | bool |
| `+0xC0` | `_activeAbilityCaster` | `IAbilityCaster` |
| `+0xD0` | `_signalRouter` | `SignalRouter` |
| `+0xD8` | `_gameMode` | `GameMode` |
| `+0xE0` | `_eventHandleManager` | `EventHandleManager` |
| `+0xF0` | `_completedObjectiveMeta` | `HashSet<ObjectiveMetaID>` |
| `+0xFC` | `EventOwnerId` | `Id` |
| `+0x100` | `_eventContext` | `EventContext` |
| `+0x108`..`+0x120` | contextes | `UIFocusContextValues`, `WorldFocusContextValue`, `UIFloatingKeyboardContextValue`, `LocStringArgsContextValue` |

---

## 3. Séquence d'exécution

```text
ActivateObjective(def)          // 0x183D78250
  -> LoadAsset()                // 0x183D78410 (Addressables prefab)
  -> PreEnterCleanUp()          // 0x183D784B0
  -> EnterObjective()           // 0x183D78600 -> coroutine d__47
       - Debug.Log("Enter Objective: " + title)
       - applique MetaDataArray (UIElementFlag, ...)
       - StartFocus(UIFocusContextValues)
       - DisplayKeyboardOnDefaultBinding
  -> ProcessReady()             // 0x183D77C20 (coroutine)
  -> UpdateActiveTask()         // 0x183D78DF0 -> coroutine d__53
       - suit la progression (conditions, tâches)
  -> ExitObjective(status, skip)// 0x183D788C0 -> coroutine d__49
       - Debug.Log("Exit Objective: {0} reason {1}")
       - ObjectiveCleanUp(status) // 0x183D786A0
       - Addressables.ReleaseInstance
  -> CleanUpTaskHistory(instant)// 0x183D78550 -> coroutine d__46
```

Preuves : `_dis_obj_core.txt` / `_dis_obj_flow.txt`.

---

## 4. Conditions

- `ObjectiveOwner.CheckConditions(Condition[])` (`0x183D7B8B0`) évalue ;
- `ObjectiveOwner.PrewarmConditions(Condition[])` (`0x183D7BA70`) préchauffe
  (les conditions peuvent charger des données) ;
- `ObjectiveExtensions.RefreshIContextValue(IContextValue, Condition[],
  EventContext)` met à jour un contexte à partir des conditions ;
- `ObjectiveDefinition.Conditions` et `DynamicObjectiveDefinition.TriggerConditions`
  sont les listes.

Les conditions concrètes sont documentées par LOT-11 ; ici on documente leur
**point d'application**.

---

## 5. Méta

| Méta | Application |
|---|---|
| `UIElementFlag` | appliquée à l'entrée (`EnterObjective`) — affiche/cache objectif, highlight, pointeur, tip, flèches, clavier |
| `ConditionalExectuable` | `MetaID` + `ExecutableMetaList` + `Conditions` : exécute une liste si les conditions passent |
| `Objective*Event` | exécutent `ExecutableMetaList` au démarrage / à la complétion / à l'activation / à la sortie / au skip / au can-skip |
| `ObjectiveMetaID` | identifiant d'asset (clé de `_completedObjectiveMeta`) |

`IExectuableMeta.Execute(IObjectiveContextProvider, IEventOwner,
IGameDependenciesProvider)` est le contrat des exécutables
(`FocusLastUnit`, `FocusOnLocation`, `PlayAudio`, ...).

---

## 6. Méthodes d'assistance (`ObjectiveOwner`)

| Méthode | VA | Rôle |
|---|---|---|
| `ArmyTechUp(armyId, abilityGroup)` | `0x183D7B2A0` | tech up |
| `AttackMove(marker, armyId, perspectiveArmyId)` | `0x183D79200` | attaque-déplacement |
| `AttackMoveUnitsToTarget(...)` | `0x183D797F0` | idem avec liste |
| `BuildExpansion(armyId)` | `0x183D7A250` | expansion |
| `SpawnUnit(unitType, marker, armyId, count)` | `0x183D78E90` | spawn |
| `SetRallyPoint(armyId, marker)` | `0x183D7A610` | rally |
| `SetResources(armyId, primary, secondary)` | — | ressources |
| `SetPlayerInputEnabled(bool)` | `0x183D7B1D0` | input |
| `PanCamera(marker)` / `CameraAtTarget(marker)` | — | caméra |
| `HighlightCounter(side)` / `HideCounterUIHighlight()` | — | compteur |
| `SetShowRangePreview(bool)` | — | preview |
| `EnableReadyButton()` | `0x183D77600` | bouton prêt |
| `PlayObjectiveAudio(container)` | — | audio |

Ces méthodes sont les **points d'appel** des unités de graphe.

---

## 7. Réimplémentation (squelette)

```csharp
public IEnumerator EnterObjective()
{
    Debug.Log("Enter Objective: " + _activeObjective.name);
    _onEnterSimFrame = (int)ElapsedUnscaledSimTimeSeconds;
    ApplyMeta(_activeObjective.MetaDataArray);
    _objectiveUIController.StartFocus(_focusInfo);
    yield return ProcessReady();
    yield return UpdateActiveTask();
}
```

---

## 8. Voir aussi

- [`02_flux_execution.md`](02_flux_execution.md)
- [`09_modele_de_donnees.md`](09_modele_de_donnees.md) §10
- [`fonctions/02_objective_owner_enter_exit.md`](fonctions/02_objective_owner_enter_exit.md)