# services/03 — Cycle de vie de partie, session et chargement (16 types)

**Namespace** : `Uncapped.Signals`.
**État** : **complet**.
Listes producteurs/abonnés issues de `_signals_map.tsv` ; VA de la méthode
porteuse. Format : `Classe.Méthode` (`0xVA`).

---

## 1. `ResetSystemsAndManagersSignal`

- **Champs** : vide.
- **Post** : `RGameSingleton.ResetSystemsAndManagers(ResetMode)` (`0x183DE4350`).
- **Add** : `UIUnit3DRenderer.Initialize()` (`0x183D3BA30`),
  `RGameSingleton+RGameTutorial01State.TransitionIn()` (`0x183DEF240`),
  `RGameSingleton+RGameTutorial02State.TransitionIn()` (`0x183DF15F0`).
- **Rmv** : `UIUnit3DRenderer.Release()` (`0x183D3BB60`),
  `RGameTutorial01State.TransitionOut()` (`0x183DF04A0`),
  `RGameTutorial02State.TransitionOut()` (`0x183DF27D0`).
- **Note** : publié par `RGameSingleton` pour demander un reset global aux
  systèmes/managers (voir [`../systems/`](../../systems/README.md)).

## 2. `MapLoadedSignal`

- **Champs** : `Map Map` @0x0.
- **Post** : `MapManager+<InitMap>d__19.MoveNext()` (`0x183DBBFE0`).
- **Add** : `AmbienceManager.Init(IGameDependenciesProvider)` (`0x183B25550`),
  `FogOfWarManager.Init(Simulation, UnitManager, MapManager, SignalRouter, PresentationComponentBuffers)` (`0x183D9E680`).
- **Note** : un seul producteur (fin de `InitMap`), deux abonnés ; publié **une
  fois** par carte.

## 3. `ReadyToPlaySignal`

- **Champs** : vide.
- **Post** : `ObjectiveOwner+<ProcessReady>d__39.MoveNext()` (`0x183D7F9F0`),
  `Replay.<CreateReplayGame>b__62_1()` (`0x183DDEDD0`),
  `Replay.<CreateSpectatorGame>b__63_1()` (`0x183DDEEF0`),
  `GameServerIntegration.SignalReadyToPlay()` (`0x183E53D70`).
- **Add** : `OverlayCanvasController.ICreateHandler.Create()` (`0x183B55480`),
  `GameServerIntegration.Init(...)` (`0x183E4CDB0`).
- **Note** : signal de « feu vert » ; le producteur diffère selon le mode
  (objectifs, replay, spectateur, serveur).

## 4. `LoadedGameUISignal`

- **Champs** : vide.
- **Post** : `UIGameController.OnShowInGameUI(ShowInGameUISignal)` (`0x183B603D0`),
  `UIGameController+<>c__DisplayClass30_0.<OnShowInGameUI>b__0(AsyncOperationHandle<TimelineAsset>)` (`0x183B60D80`).
- **Add** : `RGameSingleton+RGameLoadingGameUIState.TransitionIn()` (`0x183DEE2D0`).
- **Rmv** : `RGameLoadingGameUIState.TransitionOut()` (`0x183DEE570`).
- **Note** : émis par `UIGameController` quand l'UI de partie est chargée ; la
  FSM de chargement l'attend pour sortir de l'état « loading UI ».

## 5. `InGameUICreatedSignal`

- **Champs** : `CommandPanel` @0x0, `MinimapManager` @0x8, `ControlGroupPanel` @0x10.
- **Post** : `UIGameController.OnShowInGameUI(ShowInGameUISignal)` (`0x183B603D0`).
- **Add** : `CommandPanel.ICreateHandler.Create()` (`0x183B3B930`),
  `MinimapRenderer.IInjectGameDependencies.Inject(IGameDependenciesProvider)` (`0x183B4F2C0`),
  `AbilityTooltip.Initialize()` (`0x183B83AF0`),
  `UnitSelector.Init(IGameDependenciesProvider, ServiceManager, CursorManager, UIUnitSelectionBox)` (`0x183BECBB0`),
  `CursorManager.Init(IGameDependenciesProvider, CameraController, UnitSelector)` (`0x183EA7300`).
- **Rmv** : `AbilityTooltip.Release()` (`0x183B83E00`).
- **Note** : transporte les trois panneaux construits ; les abonnés s'en
  servent pour se câbler sans chercher les objets dans la scène.

## 6. `ShowInGameUISignal`

- **Champs** : `PlayGameIntroAnimation` bool @0x0, `WaitForTutorialLoading` bool @0x1.
- **Post** : `ObjectiveOwner+<ProcessReady>d__39.MoveNext()` (`0x183D7F9F0`),
  `RGameSingleton.Simulation_GamePresentationStartedUIFlow()` (`0x183DE9060`),
  `RGameSingleton+RGameTutorial02State.Simulation_GamePresentationStartedUIFlow()` (`0x183DF1EE0`).
- **Add** : `UIGameController.ICreateHandler.Create()` (`0x183B5F900`),
  `InGameTimelineController.IInitializeHandler.Initialize()` (`0x183DFA830`).
- **Rmv** : `UIGameController.IDestroyHandler.Destroy()` (`0x183B5FAE0`),
  `InGameTimelineController.IDestroyHandler.Destroy()` (`0x183DFA940`).

## 7. `HideInGameUISignal`

- **Champs** : vide.
- **Post** : `RGameLoadingGameUIState.Simulation_SimulationShutdownUIFlow(...)` (`0x183DEE740`),
  `RGameInGameState.TransitionOut()` (`0x183DEEA70`),
  `RGameTutorial01State.Simulation_SimulationShutdownUIFlow(...)` (`0x183DEF8A0`),
  `RGameTutorial02State.Simulation_SimulationShutdownUIFlow(...)` (`0x183DF2170`),
  `RGameLegacyTutorial02State.Simulation_SimulationShutdownUIFlow(...)` (`0x183DF3DE0`).
- **Add** : `UIGameController.ICreateHandler.Create()` (`0x183B5F900`).
- **Rmv** : `UIGameController.IDestroyHandler.Destroy()` (`0x183B5FAE0`).

## 8. `UIHideInGameSelectorSignal`

- **Champs** : vide.
- **Post** : `ConcedeFlowUIController.TryShowOptionsConcedeView()` (`0x183B44490`),
  `UICosmeticAbilities.TryToggleEmoteSpraySelector()` (`0x183C80450`),
  `UIPerformEmoteButton.PerformEmote()` (`0x183C81500`),
  `UIPingController.TryTogglePingSelector()` (`0x183C86600`).
- **Add** : `ConcedeFlowUIController.IInitializeHandler.Initialize()` (`0x183B43590`),
  `UICosmeticAbilities.Initialize()` (`0x183C7FF00`),
  `UIPingController.Show()` (`0x183C86790`).
- **Rmv** : `ConcedeFlowUIController.IReleaseHandler.Release()` (`0x183B43E40`),
  `UICosmeticAbilities.Release()` (`0x183C80240`),
  `UIPingController.Hide(bool)` (`0x183C86B10`).
- **Note** : « fermez les autres sélecteurs » ; un sélecteur qui s'ouvre émet ce
  signal, les autres le ferment.

## 9. `PlayerCanIssueInputCommandsSignal`

- **Champs** : vide.
- **Post** : `Simulation+<CheckForCountdownFinish>d__197.MoveNext()` (`0x183E6AE00`).
- **Add** : `PlayerInputHandler.ICreateHandler.Create()` (`0x183B77170`).
- **Rmv** : `PlayerInputHandler.IDestroyHandler.Destroy()` (`0x183B77B20`).
- **Note** : coupé jusqu'à la fin du décompte, puis activé.

## 10. `GameIntroCompletedSignal`

- **Champs** : `TriggerEventName` string @0x0, `ValidGameMode` bool @0x8.
- **Post** : `UIInGameContent+<GameIntroCompleted>d__48.MoveNext()` (`0x183C8D3D0`).
- **Add** : `UIDynamicTutorialController.Init(...)` (`0x183B5C910`),
  `ObjectiveController+<Init>d__27.MoveNext()` (`0x183D73E30`),
  `TutorialTargetPopup.Init(ObjectiveOwner, IGameDependenciesProvider, IMenuDependenciesProvider, Camera, Canvas)` (`0x183D85820`).
- **Rmv** : `UIDynamicTutorialController.CleanUp()` (`0x183B5D750`),
  `ObjectiveController.GameIntroCompleted(GameIntroCompletedSignal)` (`0x183D73B10`),
  `TutorialTargetPopup.CleanUp()` (`0x183D85D70`).

## 11. `CountdownFinishedSignal`

- **Champs** : vide.
- **Post** : `ObjectiveController.GameIntroCompleted(GameIntroCompletedSignal)` (`0x183D73B10`),
  `Simulation+<CheckForCountdownFinish>d__197.MoveNext()` (`0x183E6AE00`).
- **Add** : `UIIntelligenceBar.Initialize()` (`0x183C81AF0`),
  `UIInGameContent.Initialize()` (`0x183C8BC30`),
  `CameraController.ICreateHandler.Create()` (`0x183E9C170`).
- **Rmv** : `UIIntelligenceBar.Release()` (`0x183C81E20`),
  `UIInGameContent.Release()` (`0x183C8C000`).

## 12. `PlayCinematicSignal`

- **Champs** : vide.
- **Post** : `UIOptionsMenu.OnWatchCinematicButtonClicked()` (`0x183D67620`).
- **Add** : `UIMenuTutorialController.Init(...)` (`0x183B86760`),
  `VideoPlayerCanvasController.ICreateHandler.Create()` (`0x183B8E820`).
- **Rmv** : `UIMenuTutorialController.Release()` (`0x183B86EB0`),
  `VideoPlayerCanvasController.IDestroyHandler.Destroy()` (`0x183B8E8D0`).

## 13. `CinematicFinishedSignal` (classe)

- **Champs** : vide.
- **Post** : `VideoPlayerCanvasController.ReleaseVideo()` (`0x183B8F100`).
- **Add** : `UIMenuTutorialController.Init(...)` (`0x183B86760`).
- **Rmv** : `UIMenuTutorialController.Release()` (`0x183B86EB0`).
- **Note** : seul **type référence** des 86 ; `PostSignal` le passe par
  référence (pas de box).

## 14. `MainMenuEntryPopupFlowStateSignal` et `FlowState`

- **Champs** : `State FlowState` @0x0.
- **`FlowState`** (enum imbriqué) : `Started = 0`, `Stopped = 1`.
- **Post** : `UIMainMenuEntryPopupFlow.StopPopupFlow()` (`0x183D08C60`),
  `UIMainMenuEntryPopupFlow+<EntryPopupFlow>d__32.MoveNext()` (`0x183D0A660`),
  `UIMainMenuEntryPopupFlow+<ProcessUpdateHandle>d__23.MoveNext()` (`0x183D0ABB0`).
- **Add** : `UIMenuTutorialController.Init(...)` (`0x183B86760`),
  `PlayScreenVM.Initialize()` (`0x183D26160`).
- **Rmv** : `UIMenuTutorialController.Release()` (`0x183B86EB0`),
  `PlayScreenVM.Release()` (`0x183D26620`).

## 15. `EnterCustomGameLobbySignal`

- **Champs** : vide.
- **Post** : `CustomGameLobbyManager.Initialize()` (`0x183CAA4E0`).
- **Add** : `UIPostGameController.Initialize()` (`0x183B79C50`).
- **Rmv** : `UIPostGameController.Release(bool)` (`0x183B79E40`).

---

## Réimplémentation (code propre)

Ces signaux n'ont pas de corps de méthode à réimplémenter : ce sont des
**messages de données**. Le code propre est la déclaration du type (telle
quelle) + le câblage `PostSignal`/`AddSignalReceiver` aux mêmes points que la
table ci-dessus. Exemple pour `MapLoadedSignal` :

```csharp
public readonly struct MapLoadedSignal { public readonly Map Map; }
// producteur (fin de MapManager.InitMap)
signalRouter.PostSignal(new MapLoadedSignal(loadedMap));
// abonné (AmbienceManager.Init)
signalRouter.AddSignalReceiver<MapLoadedSignal>(OnMapLoaded);
```

---

## Preuves et état

| Affirmation | Niveau | Preuve |
|---|---|---|
| producteurs/abonnés de chaque signal | prouvé | `_signals_map.tsv` (`MethodInfo` de `il2cpp.json`) |
| champs | prouvé | `DiffableCs/…/Signals/*.cs` |
| `CinematicFinishedSignal` est une classe | prouvé | `DiffableCs` |

État : **complet**.

---

## Voir aussi

- [`../../03_dependances.md`](../03_dependances.md)
- [`../fonctions/04_carte_producteurs_consommateurs.md`](../fonctions/04_carte_producteurs_consommateurs.md)
- [`../README.md`](../README.md)