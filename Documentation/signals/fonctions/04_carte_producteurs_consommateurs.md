# fonctions/04 — Carte producteurs / consommateurs (86 signaux)

**Rôle** : table de référence **exhaustive** : pour chaque type de
`Uncapped.Signals`, les méthodes qui **postent**, celles qui **s'abonnent** et
le nombre de **désabonnements**. Chaque nom est une méthode du binaire
`37822` ; les VA sont dans les fiches [`../services/`](../services/README.md).

**Source** : `serveur/analysis/_signals_map.tsv` (scan des `MethodInfo*` de
`il2cpp.json`, voir [`../00_sources_et_preuves.md`](../00_sources_et_preuves.md)).
**État** : **complet**.

---

## 1. Table

| Signal | Post (producteurs) | Add (abonn├®s) | Rmv |
|---|---|---|---|
| `AddPresentationLabelSignal` | Unit.Void TriggerUnitHitsAnother(Unit, Unit, Boolean, IReadOnlySimFrameComponentBuffers) ; HealthSystem.Void Sim_FrameUpdatedEvent(Object, FrameUpdatedEventArgs) ; RepresentativeSystem.Void PromoteToRep(IEventOwner, Boolean) ; RepresentativeSystem.Void Simulation_FrameUpdatedEvent(Object, FrameUpdatedEventArgs) | PresentationLabelsSystem.PresentationLabelsSystem(IGameDependenciesProvider) | 0 |
| `AnyRecommendedDeckSelectedSignal` | DeckRecommendationDialogVM.Void OnAnyRecommendedDeckClicked() | WaitForAnyRecommendedDeckSelected+<Await>d__10.Boolean MoveNext() | 1 |
| `CapacityInitializedSignal` | CapacityComponent.Void Uncapped.Lifecycle.IInitializeHandler.Initialize() | CapacitySystem.CapacitySystem(IGameDependenciesProvider) | 0 |
| `CapacityReleaseSignal` | CapacityComponent.Void Uncapped.Lifecycle.IReleaseHandler.Release() | CapacitySystem.CapacitySystem(IGameDependenciesProvider) | 0 |
| `CinematicFinishedSignal` | VideoPlayerCanvasController.Void ReleaseVideo() | UIMenuTutorialController.Void Init(IGameDependenciesProvider, IMenuDependenciesProvider, GameObject) | 1 |
| `ClearRootedVFXSignal` | ClearAttachedVFXEventConfig.Void Trigger(EventContext) | InstancedVFXSystem.InstancedVFXSystem(IGameDependenciesProvider) | 0 |
| `CosmeticArmyColorsLoadedSignal` | ArmyColorsManager.Void SetArmyColorCosmetic(UInt32, IntKey`1[CosmeticItem]) | UnitManager.Void Init(UnitPresentationFactory, Simulation, StaticGameData, IGameDependenciesProvider) ; MapSystem.MapSystem(IGameDependenciesProvider) | 0 |
| `CountdownFinishedSignal` | ObjectiveController.Void GameIntroCompleted(GameIntroCompletedSignal) ; Simulation+<CheckForCountdownFinish>d__197.Boolean MoveNext() | UIIntelligenceBar.Void Initialize() ; UIInGameContent.Void Initialize() ; CameraController.Void Uncapped.Lifecycle.ICreateHandler.Create() | 2 |
| `CycleLoadingScreenTipSignal` | ÔÇö | OverlayCanvasController.Void Uncapped.Lifecycle.ICreateHandler.Create() | 0 |
| `DebugDrawPopupTextSignal` | ÔÇö | DebugDrawSystem.DebugDrawSystem(IGameDependenciesProvider) | 0 |
| `DragAndDropStartedSignal` | DragAndDropVM.Void OnBeginDrag(DraggableVM, PointerEventData) | UIShowContextMenu.Void Uncapped.Lifecycle.IInitializeHandler.Initialize() | 1 |
| `EmoteSignal` | UIPerformEmoteButton.Void PerformEmote() ; Simulation.Void HandleUICommands(InputActions) | EmoteSystem.EmoteSystem(IGameDependenciesProvider) ; GameServerIntegration.Void Init(FrontServerIntegration, AccountService, SignalRouter, Simulation, Replay, GlobalConfigDefinition, ClientGlobalConfigDefinition, IDeckSelector, ICrashReporter, Cosmetics, CameraController, AIManager, TelemetryDataProvider, UInt32) | 0 |
| `EnterCustomGameLobbySignal` | CustomGameLobbyManager.Void Initialize() | UIPostGameController.Void Initialize() | 1 |
| `ExpansionBuiltSignal` | ExpansionCreatedSystem.Void OnUnitsInitialized(Object, UnitEventArgs) | AlertEventCreator.Void Simulation_GameCreated(Object, GameCreatedEventArgs) ; CommandPanel.Void Uncapped.Lifecycle.ICreateHandler.Create() ; MapSystem.MapSystem(IGameDependenciesProvider) | 1 |
| `GameConnectionActionReceiveDelayed` | GameServerIntegration.Void UpdateConnectionDelayStatus() | UIGameConnectionStatus.Void OnStartJoiningGame() | 1 |
| `GameConnectionActionReceiveRestored` | GameServerIntegration.Void UpdateConnectionDelayStatus() ; GameServerIntegration.Void CleanupGameState(RGameConsts+SimulationShutdownReason, Boolean) | UIGameConnectionStatus.Void OnStartJoiningGame() | 1 |
| `GameConnectionLost` | GameServerIntegration.Void CleanupServiceConnection() | ConcedeFlowUIController.Void Uncapped.Lifecycle.IInitializeHandler.Initialize() ; UIGameConnectionStatus.Void OnStartJoiningGame() | 2 |
| `GameConnectionRestablished` | GameServerIntegration.Void ProcessJoinedGame(Error, JoinedGame) | UIGameConnectionStatus.Void OnStartJoiningGame() | 1 |
| `GameIntroCompletedSignal` | UIInGameContent+<GameIntroCompleted>d__48.Boolean MoveNext() | UIDynamicTutorialController.Void Init(IMenuDependenciesProvider, IGameDependenciesProvider, AsyncOperationHandle`1[UnityEngine.GameObject]) ; ObjectiveController+<Init>d__27.Boolean MoveNext() ; TutorialTargetPopup.Void Init(ObjectiveOwner, IGameDependenciesProvider, IMenuDependenciesProvider, Camera, Canvas) | 3 |
| `GameSpeedChangedSignal` | Replay.Void set_PlaybackSpeed(Single) ; Replay.Void Reset() ; Replay.Void GoLive() ; Replay.Void Pause() ; Replay+SeekingLiveReplayState.Void TransitionIn() ; Replay+SeekingLiveReplayState.FSMStatus Update() ; Replay+SeekingLiveReplayState.Void TransitionOut() ; GameServerIntegration.Void ProcessInputActions(InputActions, Boolean) | InstancedVFXSystem.InstancedVFXSystem(IGameDependenciesProvider) ; MapSystem.MapSystem(IGameDependenciesProvider) ; TimeSystem.TimeSystem(IGameDependenciesProvider) ; RGameSingleton.Void Init() | 0 |
| `HealthComponentInitializedSignal` | HealthComponent.Void Uncapped.Lifecycle.IInitializeHandler.Initialize() | HealthSystem.HealthSystem(IGameDependenciesProvider) | 0 |
| `HealthPresenterInitializedSignal` | HealthTimeline.Void Uncapped.Lifecycle.IInitializeHandler.Initialize() | HealthSystem.HealthSystem(IGameDependenciesProvider) | 0 |
| `HideAbilityTooltipSignal` | ControlGroupButtonAction.Void UnityEngine.EventSystems.IPointerExitHandler.OnPointerExit(PointerEventData) ; SelectHQButton.Void UnityEngine.EventSystems.IPointerExitHandler.OnPointerExit(PointerEventData) ; AbilityButtonAction.Void OnDisable() ; AbilityButtonAction.Void UpdateTooltip() ; AbilityButtonAction.Void OnPointerExit(PointerEventData) | AbilityTooltip.Void Initialize() ; AbilityButtonAction.Void Uncapped.Lifecycle.ICreateHandler.Create() | 1 |
| `HideInGameUISignal` | RGameSingleton+RGameLoadingGameUIState.Void Simulation_SimulationShutdownUIFlow(Object, SimulationShutdownEventArgs) ; RGameSingleton+RGameInGameState.Void TransitionOut() ; RGameSingleton+RGameTutorial01State.Void Simulation_SimulationShutdownUIFlow(Object, SimulationShutdownEventArgs) ; RGameSingleton+RGameTutorial02State.Void Simulation_SimulationShutdownUIFlow(Object, SimulationShutdownEventArgs) ; RGameSingleton+RGameLegacyTutorial02State.Void Simulation_SimulationShutdownUIFlow(Object, SimulationShutdownEventArgs) | UIGameController.Void Uncapped.Lifecycle.ICreateHandler.Create() | 1 |
| `HideLoadingScreenSignal` | VideoPlayerCanvasController.Void OnVideoReadyToPlay(VideoPlayer) ; ObjectiveController+<Init>d__27.Boolean MoveNext() ; RGameSingleton+RGamePredictJoiningGameState.Void TransitionOut() ; RGameSingleton+RGameJoiningGameState.FSMStatus Update() ; RGameSingleton+RGameLoadingGameState.Void Simulation_SimulationShutdownUIFlow(Object, SimulationShutdownEventArgs) ; RGameSingleton+RGameLoadingGameUIState.Void TransitionOut() | AudioManager.Void Init(AudioSourceManager, IGameDependenciesProvider, Simulation) ; OverlayCanvasController.Void Uncapped.Lifecycle.ICreateHandler.Create() | 0 |
| `InGameUICreatedSignal` | UIGameController.Void OnShowInGameUI(ShowInGameUISignal) | CommandPanel.Void Uncapped.Lifecycle.ICreateHandler.Create() ; MinimapRenderer.Void Uncapped.IInjectGameDependencies.Inject(IGameDependenciesProvider) ; AbilityTooltip.Void Initialize() ; UnitSelector.Void Init(IGameDependenciesProvider, ServiceManager, CursorManager, UIUnitSelectionBox) ; CursorManager.Void Init(IGameDependenciesProvider, CameraController, UnitSelector) | 1 |
| `InsufficientResourcesSignal` | PlaceUnitAbilityCaster.CasterInputResult ProcessMapInput(UnitSelectionSet, Vector3, Boolean) ; Simulation.Void CheckForInsufficiencies() ; AbilityButtonAction.Boolean PassesClientPredictedResourceCheck(AbilityConfig, Boolean) | AlertEventCreator.Void Simulation_GameCreated(Object, GameCreatedEventArgs) ; CommandPanel.Void Uncapped.Lifecycle.ICreateHandler.Create() ; UIPlayerFunds.Void Uncapped.Lifecycle.IInitializeHandler.Initialize() | 2 |
| `InvalidUnitPlacementSignal` | PlaceUnitAbilityCaster.CasterInputResult ProcessMapInput(UnitSelectionSet, Vector3, Boolean) | AlertEventCreator.Void Simulation_GameCreated(Object, GameCreatedEventArgs) | 1 |
| `JoiningGameSignal` | FriendVM.Void OnSpectate() ; UIMainMenuEntryPopupFlow.Void OnSucceededToJoinGame(GameData, GameConnectionInfo) ; FrontServerIntegration.Void ProcessCreateGameResponse(CreateGameResponse, Error) ; FrontServerIntegration.Void ProcessMatchmakingGameFound(MatchmakingGameFoundNotification, Error) ; FrontServerIntegration.Void ProcessMessage(FrontClientConsumer) ; FrontServerIntegration.Void ProcessCustomGameCreatedNotification(CustomGameCreatedNotification, Error) | RGameSingleton+RGameMainMenuState.Void TransitionIn() ; RGameSingleton+RGamePredictJoiningGameState.Void TransitionIn() ; RGameSingleton+RGamePostGameState.Void TransitionIn() | 3 |
| `LightRequestSignal` | LightEventConfig.Void Trigger(EventContext) | LightLimiterSystem.LightLimiterSystem(IGameDependenciesProvider) | 0 |
| `LoadedGameUISignal` | UIGameController.Void OnShowInGameUI(ShowInGameUISignal) ; UIGameController+<>c__DisplayClass30_0.Void <OnShowInGameUI>b__0(AsyncOperationHandle`1[UnityEngine.Timeline.TimelineAsset]) | RGameSingleton+RGameLoadingGameUIState.Void TransitionIn() | 1 |
| `LocalArmyChangedSignal` | Simulation.Void OnPlayerJoined(SimPlayer) ; Simulation.Void SetSpectatorArmyId(UInt32) | ConcedeFlowUIController.Void Uncapped.Lifecycle.IInitializeHandler.Initialize() ; ControlGroupPanel.Void Uncapped.Lifecycle.ICreateHandler.Create() ; UnitSelector.Void Init(IGameDependenciesProvider, ServiceManager, CursorManager, UIUnitSelectionBox) ; FundSystem.FundSystem(IGameDependenciesProvider) ; MapSystem.MapSystem(IGameDependenciesProvider) ; SpawnWorkerSystem.SpawnWorkerSystem(IGameDependenciesProvider) ; TimeSystem.TimeSystem(IGameDependenciesProvider) ; UICosmeticAbilities.Void Initialize() ; InGamePlayerProfileDataVM.Void Initialize() ; UIPingController.Void Initialize() ; FogOfWarManager.Void Init(Simulation, UnitManager, MapManager, SignalRouter, PresentationComponentBuffers) ; ArmyColorsManager.Void Init(IGameDependenciesProvider) ; CameraController.Void Uncapped.Lifecycle.ICreateHandler.Create() | 4 |
| `LooseAudioSignal` | UIAudioEventConfig.Void Uncapped.UI.IUIEventConfig.Trigger(UIEventContextData) | AudioManager.Void Init(AudioSourceManager, IGameDependenciesProvider, Simulation) | 0 |
| `LooseVFXSignal` | TracerSystem.Void PlayHit(VisualEffect, Vector3, Vector3, Nullable`1[Int32], Nullable`1[Single]) | InstancedVFXSystem.InstancedVFXSystem(IGameDependenciesProvider) | 0 |
| `MainMenuEntryPopupFlowStateSignal` | UIMainMenuEntryPopupFlow.Void StopPopupFlow() ; UIMainMenuEntryPopupFlow+<EntryPopupFlow>d__32.Boolean MoveNext() ; UIMainMenuEntryPopupFlow+<ProcessUpdateHandle>d__23.Boolean MoveNext() | UIMenuTutorialController.Void Init(IGameDependenciesProvider, IMenuDependenciesProvider, GameObject) ; PlayScreenVM.Void Initialize() | 2 |
| `FlowState` | ÔÇö | ÔÇö | 0 |
| `MapLoadedSignal` | MapManager+<InitMap>d__19.Boolean MoveNext() | AmbienceManager.Void Init(IGameDependenciesProvider) ; FogOfWarManager.Void Init(Simulation, UnitManager, MapManager, SignalRouter, PresentationComponentBuffers) | 0 |
| `PerspectiveArmyColorsChangedSignal` | ArmyColorsManager.Void OnLocalArmyChanged(LocalArmyChangedSignal) | MinimapManager.Void Uncapped.Lifecycle.IInitializeHandler.Initialize() ; UnitManager.Void Init(UnitPresentationFactory, Simulation, StaticGameData, IGameDependenciesProvider) ; HealthSystem.HealthSystem(IGameDependenciesProvider) | 1 |
| `PingStartInputSignal` | CommandPanel.Void OnInsufficientResources(InsufficientResourcesSignal) ; PingButtonVM.Void StartPerformPing() | UnitSelector.Void Init(IGameDependenciesProvider, ServiceManager, CursorManager, UIUnitSelectionBox) ; UIPingController.Void Show() | 1 |
| `PlayCinematicSignal` | UIOptionsMenu.Void OnWatchCinematicButtonClicked() | UIMenuTutorialController.Void Init(IGameDependenciesProvider, IMenuDependenciesProvider, GameObject) ; VideoPlayerCanvasController.Void Uncapped.Lifecycle.ICreateHandler.Create() | 2 |
| `PlayerCanIssueInputCommandsSignal` | Simulation+<CheckForCountdownFinish>d__197.Boolean MoveNext() | PlayerInputHandler.Void Uncapped.Lifecycle.ICreateHandler.Create() | 1 |
| `PlayerMusicSelectionChangedSignal` | IngameMusicTrackVM.Void OnMusicTrackSelectionChanged(Boolean) ; IngameMusicTrackVM.Void ResetMusicSelection() | IngameMusicSelectionVM.Void Initialize() | 1 |
| `PointerEndHoverPlayerDeckUnitSignal` | UIPlayerDeckUnit.Void OnPointerExit(PointerEventData) | UIPlayerDeck.Void Uncapped.Lifecycle.IInitializeHandler.Initialize() ; UIIntelligenceBar.Void Initialize() | 2 |
| `PointerEndHoverUnitDeckSlotSignal` | UnitDeckSlotVM.Void OnPointerExitDeckSlot() | UnitDeckSlotVM.Void Initialize() | 1 |
| `PointerStartHoverPlayerDeckUnitSignal` | UIPlayerDeckUnit.Void OnPointerEnter(PointerEventData) | UIIntelligenceBar.Void Initialize() | 1 |
| `PointerStartHoverUnitDeckSlotSignal` | UnitDeckSlotVM.Void OnPointerEnterDeckSlot() | InGamePlayerProfileDataVM.Void Initialize() ; MatchResultVM.Void Initialize() | 2 |
| `PredictJoiningGameFailedSignal` | CustomGameLobbyManager.Void LeaveLobby(Boolean) ; CustomGameLobbyManager.Void OnLobbyCreated(Error) ; CustomGameLobbyManager.Void OnLobbyClosed(LobbyCloseType) ; CustomGameLobbyManager.Void OnCustomGameCreated(Error) ; CustomGameLobbyManager.Void ValidateActionsAndPredictNewState(List`1[FrontPb.LobbyStateUpdateAction], List`1[FrontPb.LobbyStateUpdateAction]) ; CustomGameLobbyManager.Void PredictEnterGameFailed() | RGameSingleton+RGamePredictJoiningGameState.Void TransitionIn() | 1 |
| `PredictJoiningGameSignal` | CustomGameLobbyManager.Void PredictTryingToEnterGame() | RGameSingleton+RGameMainMenuState.Void TransitionIn() | 1 |
| `PreviewMusicTrackChangedSignal` | IngameMusicTrackVM.Void OnStartPreviewMusicTrack() | IngameMusicSelectionVM.Void Initialize() | 1 |
| `PrewarmVFXSignal` | UnitManager.Void OnUnitFinishLoading(IntKey`1[UnitType]) | InstancedVFXSystem.InstancedVFXSystem(IGameDependenciesProvider) | 0 |
| `QuitFTUESignal` | UIFTUEQuitButton.Void QuitToMainMenu() | ConcedeFlowUIController.Void Uncapped.Lifecycle.IInitializeHandler.Initialize() | 1 |
| `ReadyToPlaySignal` | ObjectiveOwner+<ProcessReady>d__39.Boolean MoveNext() ; Replay.Void <CreateReplayGame>b__62_1() ; Replay.Void <CreateSpectatorGame>b__63_1() ; GameServerIntegration.Void SignalReadyToPlay() | OverlayCanvasController.Void Uncapped.Lifecycle.ICreateHandler.Create() ; GameServerIntegration.Void Init(FrontServerIntegration, AccountService, SignalRouter, Simulation, Replay, GlobalConfigDefinition, ClientGlobalConfigDefinition, IDeckSelector, ICrashReporter, Cosmetics, CameraController, AIManager, TelemetryDataProvider, UInt32) | 0 |
| `RegisterEmoteSignal` | UIEmoteDisplay.Void Initialize() | EmoteSystem.EmoteSystem(IGameDependenciesProvider) | 0 |
| `RegisterKillStreakSignal` | UnitManager.Void OnUnitFinishLoading(IntKey`1[UnitType]) | KillStreakSystem.KillStreakSystem(IGameDependenciesProvider) | 0 |
| `RegisterTimelineSignal` | TimelineEventConfig.Void Trigger(EventContext) | TimelineSystem.TimelineSystem(IGameDependenciesProvider) | 0 |
| `ResetSystemsAndManagersSignal` | RGameSingleton.Void ResetSystemsAndManagers(ResetMode) | UIUnit3DRenderer.Void Initialize() ; RGameSingleton+RGameTutorial01State.Void TransitionIn() ; RGameSingleton+RGameTutorial02State.Void TransitionIn() | 3 |
| `RootedVFXSignal` | InstancedVFXEventConfig.Void Trigger(EventContext) ; TracerSystem.Boolean ProcessState(TracerSystem+TracerState) | InstancedVFXSystem.InstancedVFXSystem(IGameDependenciesProvider) | 0 |
| `SelectedArmyColorUnitSignal` | SelectArmyColorPreviewUnitItemVM.Void OnPerformedAction(InputAction+CallbackContext) ; SelectArmyColorPreviewUnitVM.Void Initialize() ; SelectArmyColorPreviewUnitVM.Void OnSelectNextUnit(Boolean) | SelectArmyColorPreviewUnitVM.Void Initialize() | 1 |
| `SelectedBundleItemChangedSignal` | BundleItemPreviewVM.Void OnItemSelected() ; BundlePreviewVM.Void AutoSelectFirstItem() ; BundlePreviewVM.Void RefreshViewModel() | BundlePreviewVM.Void Initialize() ; ProgressionVM.Void Initialize() | 2 |
| `SelectedProgressionRewardItemChangedSignal` | ProgressionRewardItemVM.Void OnItemSelected() ; ProgressionVM.Void SelectItemByLevel(UInt32, Boolean) | BattlepassFinalRewardVM.Void Initialize() ; ProgressionVM.Void Initialize() | 2 |
| `ShowAbilityTooltipSignal` | AbilityButtonAction.Void UpdateTooltip() | AbilityTooltip.Void Initialize() ; AbilityButtonAction.Void Uncapped.Lifecycle.ICreateHandler.Create() | 1 |
| `ShowAbilityTooltipSignalSimple` | ControlGroupButtonAction.Void OnStringLoadComplete(AsyncOperationHandle`1[System.String]) ; SelectHQButton.Void OnStringLoadComplete(AsyncOperationHandle`1[System.String]) | AbilityTooltip.Void Initialize() ; AbilityButtonAction.Void Uncapped.Lifecycle.ICreateHandler.Create() | 1 |
| `ShowInGameUISignal` | ObjectiveOwner+<ProcessReady>d__39.Boolean MoveNext() ; RGameSingleton.Void Simulation_GamePresentationStartedUIFlow() ; RGameSingleton+RGameTutorial02State.Void Simulation_GamePresentationStartedUIFlow() | UIGameController.Void Uncapped.Lifecycle.ICreateHandler.Create() ; InGameTimelineController.Void Uncapped.Lifecycle.IInitializeHandler.Initialize() | 2 |
| `ShowLoadingScreenSignal` | VideoPlayerCanvasController.Void PlayCinematic(PlayCinematicSignal) ; RGameSingleton+RGamePredictJoiningGameState.Void TransitionIn() ; RGameSingleton+RGameJoiningGameState.Void TransitionIn() ; RGameSingleton+RGameTutorial01State.Void StartFTUE() ; RGameSingleton+RGameTutorial02State.Void HandleDialogContinue(UITutorialBotMatchDialogDismissSignal) | AudioManager.Void Init(AudioSourceManager, IGameDependenciesProvider, Simulation) ; OverlayCanvasController.Void Uncapped.Lifecycle.ICreateHandler.Create() ; UIPostGameController.Void Uncapped.Lifecycle.ICreateHandler.Create() | 0 |
| `SpawnPrefabSignal` | DeathSpawnPrefabEventConfig.Void Trigger(EventContext) | DeathSpawnPrefabSystem.DeathSpawnPrefabSystem(IGameDependenciesProvider) | 0 |
| `SpraySignal` | SprayGroundCaster.CasterInputResult ProcessMapInput(UnitSelectionSet, Vector3, Boolean) ; Simulation.Void HandleUICommands(InputActions) | SpraySystem.SpraySystem(IGameDependenciesProvider) ; GameServerIntegration.Void Init(FrontServerIntegration, AccountService, SignalRouter, Simulation, Replay, GlobalConfigDefinition, ClientGlobalConfigDefinition, IDeckSelector, ICrashReporter, Cosmetics, CameraController, AIManager, TelemetryDataProvider, UInt32) | 0 |
| `SprayStartInputSignal` | UICosmeticAbilities.Void StartPerformSpray() | UnitSelector.Void Init(IGameDependenciesProvider, ServiceManager, CursorManager, UIUnitSelectionBox) | 0 |
| `StartFTUESignal` | UIOptionsMenu.Void OnPlayFTUEButtonClicked() | RGameSingleton+RGameMainMenuState.Void TransitionIn() | 1 |
| `ToggleDynamicResolutionTuningSignal` | ÔÇö | DynamicResolutionSystem.DynamicResolutionSystem(IGameDependenciesProvider) | 0 |
| `UIBackSignal` | NavigationStack.Void OnCancel(Signal) ; SelectDeckUnitVM.Void Back() ; SelectDeckUnitVM.Void OnRemoveButton() ; SelectDeckUnitVM.Void PerformConfirm() ; ShowUIObjectNode.Void OnUIButtonSignal(UIButtonSignalData) | UIBackListenerComponent.Void Initialize() ; ShowUIObjectNode.Void StartListeners() ; HighlightAbilityFromUnitSelect+<Await>d__30.Boolean MoveNext() ; HighlightDeckAbilitySlot+<Await>d__22.Boolean MoveNext() ; HighlightEquipFromUnitSelect+<Await>d__25.Boolean MoveNext() ; HighlightProvingGroundsReward+<Await>d__16.Boolean MoveNext() ; SelectUnitFromUnitSelect+<Await>d__20.Boolean MoveNext() ; WaitForAnyScreenTransition+<Await>d__1.Boolean MoveNext() | 8 |
| `UIHideInGameSelectorSignal` | ConcedeFlowUIController.Void TryShowOptionsConcedeView() ; UICosmeticAbilities.Void TryToggleEmoteSpraySelector() ; UIPerformEmoteButton.Void PerformEmote() ; UIPingController.Void TryTogglePingSelector() | ConcedeFlowUIController.Void Uncapped.Lifecycle.IInitializeHandler.Initialize() ; UICosmeticAbilities.Void Initialize() ; UIPingController.Void Show() | 3 |
| `UIIntelligenceBarVisibilitySignal` | UIIntelligenceBar.Void OnShowDeckUIPeformed(InputAction+CallbackContext) ; UIIntelligenceBar.Void OnShowDeckUICanceled(InputAction+CallbackContext) | GameServerIntegration.Void Init(FrontServerIntegration, AccountService, SignalRouter, Simulation, Replay, GlobalConfigDefinition, ClientGlobalConfigDefinition, IDeckSelector, ICrashReporter, Cosmetics, CameraController, AIManager, TelemetryDataProvider, UInt32) | 0 |
| `UIModalPopupDisplay` | ConcedeFlowUIController.Void ShowConfirmationModal() ; ConcedeFlowUIController.Void HideConfirmationModal() | ObjectiveOwner.Void Init(Camera, IMenuDependenciesProvider, IGameDependenciesProvider, IObjectiveController) | 1 |
| `UIObjectRequestSignal` | ÔÇö | ÔÇö | 0 |
| `UIPostGameFlowEndSignal` | UIPostGameController.Void ProcessUpdate() ; UIPostGameController.Void OnEnterCustomGameLobbySignal(EnterCustomGameLobbySignal) ; MatchPlayerProfileVM.Void ViewProfile() ; RGameSingleton+<ProcessUpdate>d__315.Boolean MoveNext() | RGameMainListenerStack.Void RegisterListeners() | 1 |
| `UIPostGameFlowSignal` | ProvingGroundsMatchResultVM.Void GetReward() ; ProvingGroundsMatchResultVM.Void OnContinue() ; BattlepassPostGameVM.Void OnContinue() ; RewardGrantedDialogVM.Void Continue() ; LeaguePromotionVM.Void OnContinue() ; MatchResultVM.Void OnContinue() ; QuestProgressVM.Void OnContinue() | UIPostGameController+BasePostGameFSMState.Void TransitionIn() | 1 |
| `PostGameScreens` | ÔÇö | ÔÇö | 0 |
| `UIPostGamePGRewardDismissSignal` | ÔÇö | ÔÇö | 0 |
| `UIPostGamePGUnitChoicePopupSignal` | ÔÇö | ÔÇö | 0 |
| `UIPostGamePGUnitChoiceSelectedSignal` | ProvingGroundsUnitChoiceDialogVM.Void OnSelectionConfirm() | ÔÇö | 0 |
| `UIPostGamePopUpDismissSignal` | PostGameLevelUpNoticeVM.Void OnCancel() ; PostGameLevelUpNoticeVM.Void OnOk() | ÔÇö | 0 |
| `UIShopRewardUnlockContinueSignal` | UIShopRewardUnlockVM.Void OnContinueButtonClicked() | ÔÇö | 0 |
| `UIShopRewardUnlockEquipSignal` | UIShopRewardUnlockVM.Void OnEquipButtonClicked() | ÔÇö | 0 |
| `UITutorialBotMatchDialogDismissSignal` | TutorialBotMatchScreenVM.Void OnContinue() | RGameSingleton+RGameTutorial02State.Void ShowTutorial2Dialog() ; RGameSingleton+RGameLegacyTutorial02State.Void ShowBotMatchDialog() | 2 |
| `UnregisterEmoteSignal` | UIEmoteDisplay.Void Release() | EmoteSystem.EmoteSystem(IGameDependenciesProvider) | 0 |
| `ValidatedLightSignal` | LightLimiterSystem.Void LimitEntityLightsBasedOnPriority() | LightSystem.LightSystem(IGameDependenciesProvider) | 0 |

---

## 2. Lecture

- **Post** : `Classe.Méthode(signature)` — l'appel `PostSignal<S>` est dans
  cette méthode.
- **Add** : `Classe.Méthode` — l'appel `AddSignalReceiver<S>` y est.
- **Rmv** : **nombre** d'appelants de `RemoveSignalReceiver<S>` (les noms sont
  dans la fiche de service correspondante).
- `—` : aucun appelant trouvé dans les assemblies scannés
  (`RGame*`, `Assembly-CSharp*`, `DoozyRuntime`, `UI.Compass`, `AutoTranslateUI`).

### 2.1 Signaux à zéro producteur ou zéro abonné

| Cas | Signaux |
|---|---|
| **postés sans abonné** | `UIPostGamePopUpDismissSignal`, `UIPostGamePGUnitChoiceSelectedSignal`, `UIShopRewardUnlockContinueSignal`, `UIShopRewardUnlockEquipSignal` |
| **écoutés sans producteur** | `CycleLoadingScreenTipSignal`, `ToggleDynamicResolutionTuningSignal`, `DebugDrawPopupTextSignal` |
| **absents du binaire** | `UIPostGamePGRewardDismissSignal`, `UIPostGamePGUnitChoicePopupSignal` |

Détail et preuves : [`../services/12_signaux_morts_et_generiques.md`](../services/12_signaux_morts_et_generiques.md).

---

## 3. Topologie (lecture rapide)

| Signal | Producteurs | Abonnés |
|---|---:|---:|
| `LocalArmyChangedSignal` | 2 | **13** |
| `UIBackSignal` | 5 | **8** |
| `GameSpeedChangedSignal` | **8** | 4 |
| `UIPostGameFlowSignal` | **7** | 1 |
| `JoiningGameSignal` | **6** | 3 |
| `HideLoadingScreenSignal` | **6** | 2 |
| `PredictJoiningGameFailedSignal` | **6** | 1 |
| `HideInGameUISignal` | 5 | 1 |
| `HideAbilityTooltipSignal` | 5 | 2 |
| `ShowLoadingScreenSignal` | 5 | 3 |
| `InGameUICreatedSignal` | 1 | 5 |
| `ReadyToPlaySignal` | 4 | 2 |
| `ResetSystemsAndManagersSignal` | 1 | 3 |

**Effet** : les signaux de session/chargement ont beaucoup de producteurs
(plusieurs FSM convergent), les signaux de contexte (`LocalArmyChanged`,
`UIBack`) ont beaucoup d'abonnés.

---

## 4. Voir aussi

- [`../services/README.md`](../services/README.md)
- [`../03_dependances.md`](../03_dependances.md)
- [`../06_recettes.md`](../06_recettes.md) §4 (regénérer la carte)