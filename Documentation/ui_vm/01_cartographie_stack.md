# 01 — Cartographie de la stack

**Rôle** : inventaire des **202 types** et de leurs dépendances.

---

## 1. Enums de référence

| Enum | Valeurs (fichier) |
|---|---|
| `BindResultType` | résultat d'un binding de touche (`BindResultType.cs`) |
| `CannotInviteReasonEnum` | raison de non-invitation (`CustomGameInvitePlayerItemVM.cs`) |
| `DamageModifierSign` | signe du modificateur de dégâts |
| `FriendOnlineStatus` | statut en ligne d'un ami |
| `InputDisplayBehaviour` | affichage des decks (`UIIntelligenceBar.cs`) |
| `MatchZeroXpReason` | raison d'un gain 0 XP |
| `MusicFactionFilter` | filtre de faction musicale |
| `PingCastType` / `PingDisplayType` | ping |
| `ProvingGroundsRewardScreenState` / `...SubtitleState` | état d'écran de récompense PG |
| `RatingChangeStatus` | variation de rating (`MatchResultVM.cs`) |
| `ScreenPercentageEnum` | pourcentages d'écran |
| `UIRewardType` | type de récompense |
| `UncappedScreenMode` | mode plein écran maison |
| `UpsamplingMethod` | méthode d'upscale |
| `WaitReason` | raison d'attente (`UILoadingScreen.cs`) |

## 2. Interfaces

`IDamageModifierTextDisplay`, `IModelObserver`, `IPlayerProfile`,
`IResetOptionItem`, `IRevertOptionItem`, `ISeasonStats`.

---

## 3. Pile technique

```text
UnityEngine (MonoBehaviour, ScriptableObject, UnityEngine.UI, TextMeshPro)
      ▲
Doozy UI / Bindy (BindableOperator, ConverterRegistry, UIView, UIContainer)
      ▲
Uncapped (SignalRouter, SignalStream, NavigationStack, IMenu/IGameDependenciesProvider,
      IAudioManager, IModelObserver)
      ▲
Uncapped.UI (ViewModels, Models, SettingModels, Accessors, composants, convertisseurs)
      ▲
Services : MatchDataManager, AccountService, FrontServerIntegration,
      ProvingGroundsRuntime, ServiceManager, StaticGameData, Simulation
```

---

## 4. Les 202 types

| Type | Genre | Famille | Champs (offset) |
|---|---|---|---|
| `EditDeckBackAccessor` | class | Accessors d'ecran | — |
| `EditDeckButtonAccessor` | class | Accessors d'ecran | — |
| `EditDeckPracticeAccessor` | class | Accessors d'ecran | — |
| `EditDeckScreenAccessor` | class | Accessors d'ecran | — |
| `PracticeVAIButtonAccessor` | class | Accessors d'ecran | — |
| `ProvingGroundsButtonAccessor` | class | Accessors d'ecran | — |
| `ProvingGroundsScreenAccessor` | class | Accessors d'ecran | — |
| `ProvingGroundsScreenBackAccessor` | class | Accessors d'ecran | — |
| `RecommendedDeckContainerAccessor` | class | Accessors d'ecran | — |
| `SelectUnitsScreenAccessor` | class | Accessors d'ecran | — |
| `UIIntelligenceBarAccessor` | class | Accessors d'ecran | — |
| `UnitOverviewTabAccessor` | class | Accessors d'ecran | — |
| `UIAudioComponent` | class | Composants UI | _audioManager:IAudioManager@0x20 ; _audio:UIAudioEventConfig@0x28 |
| `UIBoundButtonHotkeyText` | class | Composants UI | _hotkeyText:TMP_Text@0x38 ; _signalRouter:SignalRouter@0x40 ; _bindButtonToInputAction:AbstractBindButtonToInputAction@0x48 |
| `UIButtonAudioComponent` | class | Composants UI | _audioManager:IAudioManager@0x20 ; _type:IntKey<UIButtonAudioType>@0x28 ; _channel:AudioChannelType@0x2C ; _event:SoundEventType@0x30 ; _selectable:Selectable@0x38 |
| `UICanvasOverride` | class | Composants UI | _canvas:Canvas@0x20 ; _graphicRaycaster:GraphicRaycaster@0x28 ; _sortingOrder:int@0x30 ; _additionalCanvasShaderChannels:AdditionalCanvasShaderChannels@0x34 ; _blockingMask:LayerMask@0x38 |
| `UIContainerAudioComponent` | class | Composants UI | _audioManager:IAudioManager@0x20 ; _type:IntKey<UIContainerAudioType>@0x28 ; _channel:AudioChannelType@0x2C ; _event:SoundEventType@0x30 ; _uiContainer:UIContainer@0x38 |
| `UICropImage` | class | Composants UI | _image:Image@0x20 ; _aspectRatioFitter:AspectRatioFitter@0x28 |
| `UIDragAndDropAudioComponent` | class | Composants UI | _audioManager:IAudioManager@0x20 ; _type:IntKey<UIDragAndDropAudioType>@0x28 ; _channel:AudioChannelType@0x2C ; _event:SoundEventType@0x30 ; _dragAndDropVM:DragAndDropVM@0x38 |
| `UIDragRotatePreview` | class | Composants UI | _graphic:Graphic@0x20 ; _menuSceneManager:IMenuSceneManager@0x28 ; _lastDragPosition:Vector2@0x30 ; _rotationsPerWidth:float@0x38 |
| `UIEventConfigAttribute` | class | Composants UI | — |
| `UIFriendVMContainer` | class | Composants UI | — |
| `UIGameCompletedContent` | class | Composants UI | isWinner:bool@0x20 ; waitTime:float@0x18 ; _endGamePopupDelayDuration:float@0x38 ; _endGamePopupDisplayTime:float@0x3C ; _gameCompleteWinUIView:AssetReference@0x40 ; _gameCompleteLossUIView:AssetReference@0x48 ; _endGameContinueButton:Button@0x50 ; _fadeOutPopupCoroutine:CoroutineHandle@0x58 ; _endGameCoroutine:CoroutineHandle@0x5C ; _uiViewObject:AsyncOperationHandle<GameObject>@0x60 ; _simulation:Simulation@0x80 ; _serviceManager:ServiceManager@0x88 ; _endGameResponseReceived:bool@0x90 ; _shutdownReason:SimulationShutdownReason@0x94 ; _signalRouter:SignalRouter@0x98 ; _matchData:MatchDataManager@0xA0 |
| `UIGameScreenInput` | class | Composants UI | _screen:GameObject@0x20 ; _pointerEventData:PointerEventData@0x30 ; _raycastResultsTemp:List<RaycastResult>@0x38 ; _cameraController:CameraController@0x40 |
| `UIInputFieldSelectBehaviour` | class | Composants UI | _playerInputHandler:PlayerInputHandler@0x38 |
| `UIMatchMakingSetting` | class | Composants UI | — |
| `UIMenuScreenInputBlocker` | class | Composants UI | _enableBlocking:bool@0x50 |
| `UIMouseScrollHandler` | class | Composants UI | ScrollUp:UnityEvent@0x20 ; ScrollDown:UnityEvent@0x28 ; _coroutineHandle:CoroutineHandle@0x30 |
| `UIObjectGetter` | class | Composants UI | — |
| `UIOnEnableAudioComponent` | class | Composants UI | _audioManager:IAudioManager@0x20 ; _audio:UIAudioEventConfig@0x28 ; _playOnCreate:bool@0x30 |
| `UIProgressionRewardItemVMContainer` | class | Composants UI | — |
| `UIQuitButton` | class | Composants UI | — |
| `UIReleaseTrigger` | class | Composants UI | Release:UnityEvent@0x20 |
| `UIRestartFTUEButton` | class | Composants UI | _signalRouter:SignalRouter@0x38 |
| `UIShowTooltip` | class | Composants UI | _view:UIView@0x20 ; _enableHover:bool@0x28 |
| `UIUnityCallbackEventConfig` | class | Composants UI | _callback:UnityEvent@0x10 |
| `ColorKeyToColorConverter` | class | Convertisseurs Bindy | InvalidColor:Color@0x0 |
| `DoubleToStringConverter` | class | Convertisseurs Bindy | — |
| `EnumArrayToAbstractEnumArrayConverter` | class | Convertisseurs Bindy | — |
| `EnumValueToAbstractEnumConverter` | class | Convertisseurs Bindy | — |
| `LocalizedStringToSingleElementStringArrayConverter` | class | Convertisseurs Bindy | — |
| `StringToSingleElementStringArrayConverter` | class | Convertisseurs Bindy | — |
| `AllUnitsDamageModifierTextDisplay` | class | Divers | _targetRequirementText:LocalizedString@0x10 |
| `AllianceDecks` | class | Divers | PlayerDecks:UIPlayerDeck[]@0x10 |
| `AttackModifierDisplayResult` | class | Divers | Pool:ObjectPool<AttackModifierDisplayResult>@0x0 ; EmptyEntityLabelIterator:ListIterator<IntKey`1<EntityLabel>>@0x8 ; OriginalModifierKey:IntKey<AttackModifier>@0x20 ; DamageModifierType:AttributeModifierType@0x24 ; DamageModifierValue:float@0x28 ; TargetLabelFilter:LabelFilter@0x30 ; _contextualRequirementExclusions:List<IntKey`1<EntityLabel>>@0x38 |
| `AttackModifierGroup` | class | Divers | Pool:ObjectPool<AttackModifierGroup>@0x0 ; EmptySubModifierIterator:ListIterator<AttackModifierDisplayResult>@0x8 ; _subModifierDisplays:List<AttackModifierDisplayResult>@0x20 ; _staticGameDataProvider:IStaticGameDataProvider@0x10 ; _damageModifierDisplayConfig:DamageModifierDisplayConfig@0x18 ; _unitCountersConfig:UnitCounterClientConfig@0x20 ; _unitDisplayModels:Dictionary<IntKey`1<UnitType>, List`1<UnitAttackModifierModel>>@0x28 |
| `BetterContentSizeFitter` | class | Divers | _sizeMin:Vector2@0x38 ; _sizeMax:Vector2@0x40 ; _rectTransform:RectTransform@0x48 |
| `BuildReleaseExtensions` | class | Divers | — |
| `CheckOverlappingRectTransforms` | class | Divers | _rectTransform:RectTransform@0x10 ; _otherRectTransform:RectTransform@0x18 |
| `DailyLoginRewardItemRuntime` | class | Divers | _id:uint@0x10 ; _state:RewardState@0x14 ; _reward:Reward@0x18 ; _lastActioned:DateTime@0x20 ; RuntimeUpdated:Action@0x28 |
| `DailyLoginRewardTrackRuntime` | class | Divers | _key:DailyLoginRewardTrackKey@0x10 ; _rewardItems:List<DailyLoginRewardItemRuntime>@0x18 ; RewardTrackUpdated:Action@0x20 |
| `DamageModifierTextDisplay` | class | Divers | _targetRequirementText:LocalizedString@0x10 ; _tooltipText:LocalizedString@0x18 |
| `EndOfGameGamePlayedRewardRuntime` | class | Divers | _rewardState:RewardState@0x10 ; _reward:Reward@0x18 ; _gameHandle:GameHandle@0x20 ; _lastActioned:DateTime@0x28 |
| `EndOfGameProgressionRewardRuntime` | class | Divers | _key:ProgressionKey@0x10 ; _id:uint@0x18 ; _rewardState:RewardState@0x1C ; _reward:Reward@0x20 ; _lastActioned:DateTime@0x28 |
| `FriendExtension` | class | Divers | AliasedVersion:bool@0x10 ; AliasedFriendModel:FriendModel@0x18 ; IsAliased:bool@0x20 ; PartyStatus:PlayerPartyStatus@0x24 ; Region:Region@0x28 ; PlayerHandle:PlayerHandleWithName@0x30 ; FrontHandle:ServiceHandle@0x38 ; Environment:string@0x40 ; SteamDisplayRichPresence:string@0x48 ; GameConnectionInfo:GameConnectionInfo@0x50 ; BannerId:IntKey<CosmeticItem>@0x58 ; PortraitId:IntKey<CosmeticItem>@0x5C ; GameMode:GameMode@0x60 ; ExternalRating:int@0x64 ; League:MatchmakingLeague@0x68 |
| `HDRPCameraContainer` | class | Divers | HDRPCameras:List<HDAdditionalCameraData>@0x0 |
| `HDRPGameOptionsManagedCamera` | class | Divers | — |
| `InGamePlayerProfileData` | class | Divers | _matchPlayerProfileModels:MatchPlayerProfileModel[]@0x10 |
| `KRComplianceInjectedMessage` | class | Divers | Type:string@0x10 ; Code:int@0x18 |
| `LinearInterpolationUtil` | class | Divers | — |
| `LoadingTooltip` | class | Divers | Text:LocalizedString@0x10 ; HotkeyReferences:List<InputActionReference>@0x18 ; ShowInProvingGround:bool@0x20 |
| `LogInterpolationUtil` | class | Divers | — |
| `PlaySoundNode` | class | Divers | _audioKey:IntKey<PlaySoundNodeAudioType>@0xB0 ; _channelType:AudioChannelType@0xB4 ; _eventType:SoundEventType@0xB8 ; _audioManager:IAudioManager@0xC0 ; _fromPort:FlowPort@0xC8 ; _fromNode:FlowNode@0xD0 |
| `PointerInputHandler` | class | Divers | — |
| `SeasonStatsRankAscendingComparer` | class | Divers | Instance:SeasonStatsRankAscendingComparer@0x0 |
| `SelectableBindReceiver` | class | Divers | _baseEventData:BaseEventData@0x38 ; _isSelected:bool@0x40 |
| `SingleDamageModifierDisplay` | class | Divers | TextDisplays:IDamageModifierTextDisplay[]@0x10 ; Traits:UnitTrait@0x18 |
| `SingleUnitDamageModifierTextDisplay` | class | Divers | _unit:IntKey<UnitType>@0x10 |
| `SocialLinkRewardItemRuntime` | class | Divers | RuntimeItemUpdated:Action@0x20 |
| `SplitDamageModifierDisplay` | class | Divers | Displays:SingleDamageModifierDisplay[]@0x10 |
| `TMPDropdownEnumBindReceiver` | class | Divers | pair:EnumKeyValuePair<LocalizedString>@0x10 ; EnumValueChanged:UnityEvent<Int32>@0x30 ; _selectedEnumValue:Enum@0x38 ; _whitelistDropdownOptions:Enum[]@0x40 ; _tmpDropdown:TMP_Dropdown@0x48 ; _dropdownEnumValues:List<Int32>@0x50 |
| `TMPDropdownStringListBindReceiver` | class | Divers | DropdownValueChanged:UnityEvent<Int32>@0x20 ; _dropdownOptions:List<String>@0x28 ; _currentOption:string@0x30 ; _tmpDropdown:TMP_Dropdown@0x38 |
| `ToggleOptionChangedCallback` | class | Divers | ToggleOptionChanged:ToggleOptionChangedCallback@0x20 |
| `UncappedConverterRegistry` | class | Divers | — |
| `UnityEventCallbackAttribute` | class | Divers | — |
| `BindResultType` | enum | Enums | — |
| `CannotInviteReasonEnum` | enum | Enums | _canInvite:bool@0x58 ; _cannotInviteReason:CannotInviteReasonEnum@0x5C ; _friendVM:FriendVM@0x60 ; _signalRouter:SignalRouter@0x68 ; _frontServer:FrontServerIntegration@0x70 ; _gameSettingsController:IGameSettingController@0x78 ; _customGameLobbyManager:CustomGameLobbyManager@0x80 |
| `DamageModifierSign` | enum | Enums | — |
| `FriendOnlineStatus` | enum | Enums | — |
| `InputDisplayBehaviour` | enum | Enums | _decksContainer:GameObject@0x38 ; _allianceDecks:AllianceDecks[]@0x40 ; _inputBehaviour:InputDisplayBehaviour@0x48 ; _simulation:Simulation@0x50 ; _gameServerIntegration:GameServerIntegration@0x58 ; _playerInputHandler:PlayerInputHandler@0x60 ; _signalRouter:SignalRouter@0x68 ; _unitCountersConfig:UnitCounterClientConfig@0x70 ; _abExperiments:ABetterChoiceExperiments@0x78 ; _matchDataManager:MatchDataManager@0x80 ; _showDecks:bool@0x88 ; _isSimDataDirty:bool@0x89 ; _update:CoroutineHandle@0x8C |
| `MatchZeroXpReason` | enum | Enums | — |
| `MusicFactionFilter` | enum | Enums | — |
| `OptionsTab` | enum | Enums | — |
| `PingCastType` | enum | Enums | — |
| `PingDisplayType` | enum | Enums | — |
| `ProvingGroundsRewardScreenState` | enum | Enums | — |
| `ProvingGroundsRewardSubtitleState` | enum | Enums | _levelProgressBar:ProgressBarVM@0x58 ; _cost:UIPlayerFunds@0x60 ; _unitPreviewVM:UnitPreviewVM@0x68 ; _toggles:UIUnitDetailsToggleField[]@0x70 ; _processingErrorTitle:LocalizedString@0x78 ; _processingErrorText:LocalizedString@0x80 ; _processingErrorButton:LocalizedString@0x88 ; _onAcquireItem:UIEventConfigList@0x90 ; _currentLevel:uint@0x98 ; _nextLevel:uint@0x9C ; _currentWins:ulong@0xA0 ; _requiredWins:ulong@0xA8 ; _showProgressSection:bool@0xB0 ; _rewardItemEntitlementType:EntitlementItemType@0xB4 ; _softCurrencyAmount:uint@0xB8 ; _justAcquired:bool@0xBC ; _inTutorial:bool@0xBD ; _rewardScreenState:ProvingGroundsRewardScreenState@0xC0 ; _subtitleState:ProvingGroundsRewardSubtitleState@0xC4 ; _provingGrounds:ProvingGroundsRuntime@0xC8 ; _cosmetics:Cosmetics@0xD0 ; _menuSceneManager:IMenuSceneManager@0xD8 ; _clientGlobalConfig:ClientGlobalConfigDefinition@0xE0 ; _staticGameDataProvider:IStaticGameDataProvider@0xE8 ; _signalRouter:SignalRouter@0xF0 ; _navigationStack:NavigationStack@0xF8 ; _matchDataManager:MatchDataManager@0x100 ; _audioManager:IAudioManager@0x108 ; _tutorialConfig:TutorialConfig@0x110 ; _rewardItem:ProgressionRewardItemRuntime@0x118 ; _previousLevelWins:ulong@0x120 ; _previousRequiredWins:ulong@0x128 ; _audioOwner:AudioOwner@0x130 |
| `RatingChangeStatus` | enum | Enums | _winnerIconPlayer:GameObject@0x58 ; _winnerIconOpponent:GameObject@0x60 ; _players:MatchPlayerProfileVM[]@0x68 ; _gameModeEnum:GameMode@0x70 ; _isFakePracticeVSAI:bool@0x74 ; _showRating:bool@0x75 ; _showRatingChange:bool@0x76 ; _league:MatchmakingLeague@0x78 ; _rating:int@0x7C ; _ratingChange:int@0x80 ; _ratingChangeType:RatingChangeStatus@0x84 ; _showSCReward:bool@0x88 ; _showSCRewardEarned:bool@0x89 ; _scRewardAmount:int@0x8C ; _scAmountChange:int@0x90 ; _simulation:Simulation@0x98 ; _serviceManager:ServiceManager@0xA0 ; _signalRouter:SignalRouter@0xA8 ; _navigationStack:NavigationStack@0xB0 ; _unitCountersConfig:UnitCounterClientConfig@0xB8 ; _provingGrounds:ProvingGroundsRuntime@0xC0 |
| `ScreenPercentageEnum` | enum | Enums | — |
| `UIRewardType` | enum | Enums | — |
| `UncappedScreenMode` | enum | Enums | — |
| `UpsamplingMethod` | enum | Enums | — |
| `WaitReason` | enum | Enums | _gameMode:GameMode@0x58 ; _isInProvingGrounds:bool@0x5C ; _localizedTip:string@0x60 ; _waitingReason:WaitReason@0x68 ; _frontServer:FrontServerIntegration@0x70 ; _provingGrounds:ProvingGroundsRuntime@0x78 ; _loadingTooltips:LoadingTooltips@0x80 ; _accountService:AccountService@0x88 ; _shouldPickNewTip:bool@0x90 ; _currentTipIndex:int@0x94 |
| `IDamageModifierTextDisplay` | interface | Interfaces | — |
| `IModelObserver` | interface | Interfaces | — |
| `IPlayerProfile` | interface | Interfaces | — |
| `IResetOptionItem` | interface | Interfaces | — |
| `IRevertOptionItem` | interface | Interfaces | — |
| `ISeasonStats` | interface | Interfaces | — |
| `MockPlayerProfile` | class | Mocks | — |
| `MockSeasonStats` | class | Mocks | — |
| `MockShopData` | class | Mocks | — |
| `ActiveBindingHotkeyModel` | class | Models | IsPromptActive:bool@0x10 ; BindPromptHotKeyIntKey:IntKey<InputActionPanelMapping>@0x14 ; PromptVisibilityChanged:Action@0x18 |
| `BundlePreviewModel` | class | Models | _bundledEntitlements:List<ValueTuple`2<IntKey`1<Entitlement>, UInt32>>@0x10 ; _bundledFeatures:List<FeatureUnlockBit>@0x18 |
| `CollectionUnitInfoModel` | class | Models | — |
| `CurrencyPreviewModel` | class | Models | — |
| `DeckTipModel` | class | Models | — |
| `DigitalCurrencyModel` | class | Models | _count:int@0x10 ; _modelChanged:Action@0x18 |
| `EnableAudioInBackgroundModel` | class | Models | — |
| `FeatureLockedDialogModel` | class | Models | — |
| `FocusFireConfirmModel` | class | Models | OnDisableFocusFire:Action@0x10 ; OnEnableFocusFire:Action@0x18 |
| `FriendPagerModel` | class | Models | — |
| `HardCurrencyPurchaseModel` | class | Models | — |
| `HotkeyBindingResultModel` | class | Models | InputActionPanelMappingTable:InputActionPanelMappingTable@0x0 ; TargetInputAction:IntKey<InputActionPanelMapping>@0x10 ; ConflictInputActions:List<IntKey`1<InputActionPanelMapping>>@0x18 ; BindResult:BindResultType@0x20 |
| `IngameMusicTrackModel` | class | Models | — |
| `ItemPurchaseModel` | class | Models | — |
| `LeaguePromotionModel` | class | Models | League:MatchmakingLeague@0x10 |
| `LoadingScreenModel` | class | Models | Signal:ShowLoadingScreenSignal@0x10 |
| `MatchPlayerProfileModel` | class | Models | PlayerName:string@0x10 ; AllianceId:uint@0x18 ; SteamId:ulong@0x20 ; GameMode:GameMode@0x28 ; Rating:int@0x2C ; League:MatchmakingLeague@0x30 ; Portrait:IntKey<CosmeticItem>@0x34 ; Banner:IntKey<CosmeticItem>@0x38 ; PlayerDeck:Deck@0x40 ; IsAlias:bool@0x48 ; IsAi:bool@0x49 ; IsReplay:bool@0x4A |
| `MatchmakingStateModel` | class | Models | _matchmakingFrontEnd:FrontServerIntegration@0x10 ; _signalRouter:SignalRouter@0x18 ; _modelChanged:Action@0x20 |
| `MenuPlayerModel` | class | Models | — |
| `OptionSettingEnumModel` | class | Models | — |
| `OptionSettingRangeModel` | class | Models | _defaultSliderMinValue:float@0x18 ; _defaultSliderMaxValue:float@0x1C |
| `OptionSettingStringListModel` | class | Models | OptionItemLocalizedString:LocalizedString@0x28 |
| `OptionSettingToggleModel` | class | Models | — |
| `PageButtonModel` | class | Models | — |
| `PagerModel` | class | Models | _elements:List<ModelT>@0x0 ; _modelChanged:Action@0x0 |
| `PlayerProfileModel` | class | Models | — |
| `PostGameRewardItemModel` | class | Models | RewardIntKey:IntKey<Entitlement>@0x10 ; Collected:bool@0x14 ; Locked:bool@0x15 ; ToolTip:string@0x18 ; RewardText:string@0x20 |
| `ProgressionPageButtonModel` | class | Models | — |
| `ProgressionRewardItemPagerModel` | class | Models | — |
| `ProvingGroundsMatchResultModel` | class | Models | CurrentRewardLevel:uint@0x10 ; CurrentLevelWins:ulong@0x18 ; WinsTillNextLevel:ulong@0x20 |
| `ProvingGroundsUnitChoiceModel` | class | Models | Unit1:IntKey<UnitType>@0x10 ; Unit2:IntKey<UnitType>@0x14 |
| `QuestProgressModel` | class | Models | DailyQuests:List<QuestRuntimeState>@0x10 ; WeeklyQuests:List<QuestRuntimeState>@0x18 ; QuestFilter:IQuestFilter@0x20 ; MatchTotalXpReward:ulong@0x28 ; IsPlayerAFK:bool@0x30 ; MatchXpBonus:ulong@0x38 |
| `RewardDisplayListModel` | class | Models | Rewards:List<IntKey`1<Entitlement>>@0x10 |
| `RewardGrantedDialogModel` | class | Models | Rewards:List<EndOfGameProgressionReward>@0x10 |
| `SeasonBadgesModel` | class | Models | — |
| `ShopRewardEntitlementModel` | class | Models | EntitlementKey:IntKey<Entitlement>@0x10 ; ItemCount:int@0x14 ; IsSeasonItem:bool@0x18 |
| `UIGameFeatureUnlockModel` | class | Models | — |
| `UnitAttackModifierModel` | class | Models | — |
| `UnitCounterItemModel` | class | Models | — |
| `UnitDamageModifierModel` | class | Models | — |
| `DialogueVolumeSettingModel` | class | Models de reglages | _volumeDecibelMinValue:float@0x30 ; _volumeDecibelMaxValue:float@0x34 ; _transferFunctionCurvature:float@0x38 ; _exposedParameter:string@0x40 ; _audioManager:IAudioManager@0x48 |
| `EnableFocusFireSettingModel` | class | Models de reglages | — |
| `EnvironmentVolumeSettingModel` | class | Models de reglages | _volumeDecibelMinValue:float@0x30 ; _volumeDecibelMaxValue:float@0x34 ; _transferFunctionCurvature:float@0x38 ; _exposedParameter:string@0x40 ; _audioManager:IAudioManager@0x48 |
| `FullScreenModeSettingModel` | class | Models de reglages | — |
| `GraphicQualitySettingModel` | class | Models de reglages | — |
| `GraphicsPresetSettingModel` | class | Models de reglages | _currentPreset:GraphicsPreset@0x28 |
| `InvertMousePanSettingModel` | class | Models de reglages | — |
| `MasterVolumeSettingModel` | class | Models de reglages | _volumeDecibelMinValue:float@0x30 ; _volumeDecibelMaxValue:float@0x34 ; _transferFunctionCurvature:float@0x38 ; _exposedParameter:string@0x40 ; _audioManager:IAudioManager@0x48 |
| `MenuFrameCapSettingModel` | class | Models de reglages | — |
| `MeshQualitySettingModel` | class | Models de reglages | — |
| `MouseSensitivitySettingModel` | class | Models de reglages | _mouseSensitivityMinValue:float@0x30 ; _mouseSensitivityMaxValue:float@0x34 |
| `MusicVolumeSettingModel` | class | Models de reglages | _volumeDecibelMinValue:float@0x30 ; _volumeDecibelMaxValue:float@0x34 ; _transferFunctionCurvature:float@0x38 ; _exposedParameter:string@0x40 ; _audioManager:IAudioManager@0x48 |
| `OptionSettingModel` | class | Models de reglages | OptionSettingChanged:Action@0x10 |
| `RefreshRateSettingModel` | class | Models de reglages | _availableRefreshRateStrings:List<String>@0x30 ; _availableRefreshRates:List<RefreshRate>@0x38 |
| `RegionSettingModel` | class | Models de reglages | serverFlags:ServerFlags@0x20 ; _accountService:AccountService@0x28 |
| `SFXVolumeSettingModel` | class | Models de reglages | _volumeDecibelMinValue:float@0x30 ; _volumeDecibelMaxValue:float@0x34 ; _transferFunctionCurvature:float@0x38 ; _exposedParameter:string@0x40 ; _audioManager:IAudioManager@0x48 |
| `ScreenPercentageSettingModel` | class | Models de reglages | AvailableScreenPercentages:Int32[]@0x0 |
| `ScreenResolutionSettingModel` | class | Models de reglages | _aspectRatioSettings:LockAspectRatioSettings@0x30 ; _availableResolutions:List<Resolution>@0x38 ; _previousScreenResolution:Tuple<Int32, Int32>@0x40 |
| `ShaderQualitySettingModel` | class | Models de reglages | — |
| `ShadowQualitySettingModel` | class | Models de reglages | — |
| `SpeakerConfigurationSettingModel` | class | Models de reglages | _availableConfigSettings:String[]@0x28 |
| `TextureQualitySettingModel` | class | Models de reglages | — |
| `UnitMovementVolumeSettingModel` | class | Models de reglages | _volumeDecibelMinValue:float@0x30 ; _volumeDecibelMaxValue:float@0x34 ; _transferFunctionCurvature:float@0x38 ; _exposedParameter:string@0x40 ; _audioManager:IAudioManager@0x48 |
| `UnitVolumeSettingModel` | class | Models de reglages | _volumeDecibelMinValue:float@0x30 ; _volumeDecibelMaxValue:float@0x34 ; _transferFunctionCurvature:float@0x38 ; _exposedParameter:string@0x40 ; _audioManager:IAudioManager@0x48 |
| `UpscaleMethodSettingModel` | class | Models de reglages | NvidiaPlatformMethods:Enum[]@0x0 ; NonNvidiaPlatformMethods:Enum[]@0x8 |
| `VSyncSettingModel` | class | Models de reglages | — |
| `BindableIntComaprisonOperator` | class | Operateurs de binding | _comparisonOperator:EqualityOperator@0x60 |
| `BindableIntDifferenceOperator` | class | Operateurs de binding | — |
| `BindableIntSumOperator` | class | Operateurs de binding | — |
| `TagTextWithColorOperator` | class | Operateurs de binding | — |
| `AllianceProfileVMs` | struct | Signaux et structs | PlayerVMs:InGamePlayerProfileVM[]@0x0 ; EnemyVMs:InGamePlayerProfileVM[]@0x8 |
| `BattlepassFinalRewardSelectedSignal` | struct | Signaux et structs | — |
| `GameSceneAssetDisplayNamePair` | struct | Signaux et structs | GameSceneAsset:GameSceneSO@0x0 ; MapDisplayName:string@0x8 ; _queueCountText:TextMeshProUGUI@0x38 ; _serverTimeTravelText:TextMeshProUGUI@0x40 ; _abPracticeText:TextMeshProUGUI@0x48 ; _abQuestGroupText:TextMeshProUGUI@0x50 ; _ratingAndVarianceText:TextMeshProUGUI@0x58 ; _gameSceneAssetDisplayNamePairs:GameSceneAssetDisplayNamePair[]@0x60 ; _serviceManager:ServiceManager@0x68 |
| `InvalidKeyBindRequestSignal` | struct | Signaux et structs | KeyControlPath:string@0x0 |
| `RefreshPresetDisplaySignal` | struct | Signaux et structs | NewPreset:GraphicsPreset@0x0 |
| `SelectNextCollectionUnitSignal` | struct | Signaux et structs | — |
| `ShopPreviewElementClickedSignal` | struct | Signaux et structs | Model:EntitlementModel@0x0 |
| `ShopPreviewItemClickedSignal` | struct | Signaux et structs | Model:EntitlementModel@0x0 |
| `ABExperimentsVM` | class | ViewModels | _accountService:AccountService@0x58 ; _showPracticeVsAIButton:bool@0x60 |
| `ActiveBindingHotkeyVM` | class | ViewModels | inputActionIntKey:IntKey<InputActionPanelMapping>@0x18 ; startIndex:int@0x1C ; endIndex:int@0x20 ; doBinding:Action@0x18 ; _signalRouter:SignalRouter@0x58 ; _inputBindManager:InputBindManager@0x60 ; _bindPromptHotkeyIntKey:IntKey<InputActionPanelMapping>@0x68 ; _isPromptActive:bool@0x6C ; _isInvalidKeybindPromptActive:bool@0x6D ; _invalidInputKeyName:string@0x70 |
| `ColorVM` | class | ViewModels | _colorKey:IntKey<ColorType>@0x50 |
| `FriendCountVM` | class | ViewModels | _steamFriends:UncappedSteamFriends@0x58 ; _frontServerIntegration:FrontServerIntegration@0x60 ; _friendCountOnline:int@0x68 ; _friendCountPlaying:int@0x6C |
| `FriendPagerVM` | class | ViewModels | — |
| `HotkeyBindingItemVM` | class | ViewModels | _inputKey:IntKey<InputActionPanelMapping>@0x58 ; _inputActionLocalizationVM:InputActionLocalizationVM@0x60 ; _signalRouter:SignalRouter@0x68 ; _hotkeyInputActionIntKey:IntKey<InputActionPanelMapping>@0x70 ; _hasProperBinding:bool@0x74 |
| `HotkeyBindingResultVM` | class | ViewModels | countdownValue:int@0x18 ; _confirmPromptCountDown:int@0x58 ; _signalRouter:SignalRouter@0x60 ; _countdownHandle:CoroutineHandle@0x68 ; _bindResultType:BindResultType@0x6C ; _targetHotkeyDisplayName:string@0x70 ; _targetHotkeyIntKey:IntKey<InputActionPanelMapping>@0x78 ; _conflictHotkeyIntKey:IntKey<InputActionPanelMapping>@0x7C ; _showBindConfirmation:bool@0x80 ; _showConflictBindConfirmation:bool@0x81 ; _showNonConflictBindConfirmation:bool@0x82 ; _hasUnboundHotkey:bool@0x83 |
| `InGamePlayerProfileVM` | class | ViewModels | _deckVM:DeckVM@0x58 ; _portraitCosmeticVM:CosmeticItemVM@0x60 ; _bannerCosmeticVM:CosmeticItemVM@0x68 ; _playerName:string@0x70 ; _playerRating:string@0x78 ; _clientGlobalConfigDefinition:ClientGlobalConfigDefinition@0x80 ; _simulation:Simulation@0x88 ; _provingGrounds:ProvingGroundsRuntime@0x90 |
| `LoadingTooltipVM` | class | ViewModels | _loadingTooltips:LoadingTooltips@0x50 ; _provingGrounds:ProvingGroundsRuntime@0x58 ; _localizedTooltip:string@0x60 |
| `MatchVSAIButtonVM` | class | ViewModels | _gameModeSelection:GameMode@0x50 ; _gameSettingController:IGameSettingController@0x58 ; _serviceManager:ServiceManager@0x60 |
| `MenuPlayerVM` | class | ViewModels | _name:string@0x58 ; _rating:int@0x60 ; _league:MatchmakingLeague@0x64 ; _isLocalPlayer:bool@0x68 ; _isSteamFriend:bool@0x69 ; _bannerVMs:CosmeticItemVM[]@0x70 ; _portraitVMs:CosmeticItemVM[]@0x78 ; _clientConfig:ClientGlobalConfigDefinition@0x80 ; _frontServer:FrontServerIntegration@0x88 ; _steamFriends:UncappedSteamFriends@0x90 |
| `NavigationStackEventListenerVM` | class | ViewModels | _navigationStack:NavigationStack@0x50 ; _isStackEmpty:bool@0x58 |
| `OptionPresetEnumDropdownVM` | class | ViewModels | — |
| `OptionSettingVM` | class | ViewModels | _optionSettingElement:IntKey<OptionSettingElement>@0x0 ; _pool:IUIObjectPool@0x0 ; _signalRouter:SignalRouter@0x0 ; _optionSettingIntKey:IntKey<OptionSettingElement>@0x0 |
| `PageButtonVM` | class | ViewModels | _isPageSelected:bool@0x0 ; _pageIndex:int@0x0 |
| `PlayerProfileVM` | class | ViewModels | _deckVM:DeckVM@0x58 ; _1v1VM:SeasonStatsVM@0x60 ; _2v2VM:SeasonStatsVM@0x68 ; _2v2ArrangedVM:SeasonStatsVM@0x70 ; _highestCurrentStatsVM:SeasonStatsVM@0x78 ; _seasonBadgesVM:SeasonBadgesVM@0x80 ; _highestAllTimeStatsVM:SeasonStatsVM@0x88 ; _serviceManager:ServiceManager@0x90 ; _playerName:string@0x98 ; _isSubscribed:bool@0xA0 ; _totalWins:int@0xA4 ; _totalSeasonLevels:int@0xA8 ; _timesReachedHighestLeague:int@0xAC |
| `PostGameRewardItemVM` | class | ViewModels | _rewardItem:RewardItemVM@0x58 ; _collected:bool@0x60 ; _locked:bool@0x61 ; _toolTip:string@0x68 |
| `ProvingGroundsButtonVM` | class | ViewModels | _progressBar:ProgressBarVM@0x58 ; _serviceManager:ServiceManager@0x60 ; _menuFlowController:IMenuFlowController@0x68 ; _currentLevel:ulong@0x70 ; _maxLevel:ulong@0x78 ; _isComplete:bool@0x80 |
| `ShopMainScreenPreviewElementVM` | class | ViewModels | ItemVM:EntitlementVM@0x50 ; OnClick:Action<ShopPreviewElementClickedSignal>@0x58 |
| `TimerBoolVM` | class | ViewModels | _triedToStartBeforeInitialize:bool@0x50 ; _timerHandle:CoroutineHandle@0x54 ; SecondsToShow:float@0x58 ; _isActiveValue:bool@0x5C |
| `UISubscriptionVM` | class | ViewModels | — |
| `UnitDamageModifierVM` | class | ViewModels | _damageModifierDisplayConfig:DamageModifierDisplayConfig@0x58 ; _baseDamageValue:float@0x60 ; _modifiedDamageValue:float@0x64 ; _modifierSign:DamageModifierSign@0x68 |

---

## 5. Groupes de service

| Groupe | Types | Fiche |
|---|---:|---|
| ViewModels | 22 | [services/01_viewmodels.md](services/01_viewmodels.md) |
| Models et mocks | 43 | [services/02_models.md](services/02_models.md) |
| Models de réglages | 26 | [services/03_reglages.md](services/03_reglages.md) |
| Binding et convertisseurs | 10 | [services/04_binding_et_convertisseurs.md](services/04_binding_et_convertisseurs.md) |
| Composants UI, Accessors et utilitaires | 69 | [services/05_composants_et_accessors.md](services/05_composants_et_accessors.md) |
| Enums, interfaces, signaux | 32 | [services/06_enums_interfaces_signaux.md](services/06_enums_interfaces_signaux.md) |
| **Total** | **202** | |

> Le détail exact de chaque type est dans la table §4 et dans chaque fiche.

---

## 6. Points de repère (champs)

| Type | Champs clés | Offsets |
|---|---|---|
| base VM | (hors champs propres) | `+0x50`/`+0x58` |
| `ActiveBindingHotkeyVM` | `_signalRouter` / `_inputBindManager` / `_bindPromptHotkeyIntKey` | `0x58` / `0x60` / `0x68` |
| `MenuPlayerVM` | `_name` / `_rating` / `_league` / `_bannerVMs` / `_portraitVMs` | `0x58` / `0x60` / `0x64` / `0x70` / `0x78` |
| `ProvingGroundsButtonVM` | `_progressBar` / `_serviceManager` / `_currentLevel` / `_maxLevel` | `0x58` / `0x60` / `0x70` / `0x78` |
| `MatchmakingStateModel` | `_matchmakingFrontEnd` / `_signalRouter` / `_modelChanged` | `0x10` / `0x18` / `0x20` |
| `MatchPlayerProfileModel` | `PlayerName` / `SteamId` / `PlayerDeck` / `IsReplay` | `0x10` / `0x20` / `0x40` / `0x4A` |
| `OptionSettingModel` | `OptionSettingChanged` | `0x10` |
| `OptionSettingRangeModel` | `_defaultSliderMinValue` / `_defaultSliderMaxValue` | `0x18` / `0x1C` |
| `*VolumeSettingModel` | `_volumeDecibelMinValue` / `_volumeDecibelMaxValue` / `_transferFunctionCurvature` / `_exposedParameter` / `_audioManager` | `0x30` / `0x34` / `0x38` / `0x40` / `0x48` |
| `BindableIntComaprisonOperator` | `_comparisonOperator` | `0x60` |
| `UIAudioComponent` | `_audioManager` / `_audio` | `0x20` / `0x28` |
| `UICanvasOverride` | `_canvas` / `_graphicRaycaster` / `_sortingOrder` / `_blockingMask` | `0x20` / `0x28` / `0x30` / `0x38` |
| `UIGameCompletedContent` | `_gameCompleteWinUIView` / `_gameCompleteLossUIView` / `_simulation` / `_matchData` | `0x40` / `0x48` / `0x80` / `0xA0` |

---

## 7. Voir aussi

- [`09_viewmodels.md`](09_viewmodels.md)
- [`10_models_et_reglages.md`](10_models_et_reglages.md)
- [`services/README.md`](services/README.md)
