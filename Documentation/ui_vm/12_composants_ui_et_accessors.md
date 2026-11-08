# 12 — Composants UI, Accessors, interfaces et signaux

**Rôle** : décrire les composants, les accessors, les interfaces et les signaux.

---

## 1. Composants UI (23)

| Composant | Champs clés (offset) | Méthodes |
|---|---|---|
| `UIAudioComponent` | `_audioManager`@`0x20`, `_audio`@`0x28` | `Play()` |
| `UIOnEnableAudioComponent` | `_audioManager`@`0x20`, `_audio`@`0x28`, `_playOnCreate`@`0x30` | `OnEnable()` |
| `UIButtonAudioComponent` | `_audioManager`@`0x20`, `_type`@`0x28`, `_channel`@`0x2C`, `_event`@`0x30`, `_selectable`@`0x38` | — |
| `UIContainerAudioComponent` | idem, `_uiContainer`@`0x38` | — |
| `UIDragAndDropAudioComponent` | idem, `_dragAndDropVM`@`0x38` | — |
| `UICanvasOverride` | `_canvas`@`0x20`, `_graphicRaycaster`@`0x28`, `_sortingOrder`@`0x30`, `_additionalCanvasShaderChannels`@`0x34`, `_blockingMask`@`0x38` | `LateUpdate()`, `UpdateCanvas(bool)` |
| `UIMouseScrollHandler` | `ScrollUp`@`0x20`, `ScrollDown`@`0x28`, `_coroutineHandle`@`0x30` | coroutine `CheckScroll` |
| `UIShowTooltip` | `_view`@`0x20`, `_enableHover`@`0x28` | `OnPointerEnter/Exit`, `OnDisable` |
| `UIMenuScreenInputBlocker` | `_enableBlocking`@`0x50` | `SetEnableBlocking(bool)` |
| `UICropImage` | `_image`@`0x20`, `_aspectRatioFitter`@`0x28` | `get/set_CroppedSprite` |
| `UIQuitButton` | — | `Quit()` |
| `UIReleaseTrigger` | `Release`@`0x20` (`UnityEvent`) | — |
| `UIRestartFTUEButton` | `_signalRouter`@`0x38` | `RestartSerializedCallback`, `Inject(IGameDependenciesProvider)` |
| `UIBoundButtonHotkeyText` | `_hotkeyText`@`0x38`, `_signalRouter`@`0x40`, `_bindButtonToInputAction`@`0x48` | `Initialize`, `Release` |
| `UIInputFieldSelectBehaviour` | `_playerInputHandler`@`0x38` | — |
| `UIDragRotatePreview` | `_graphic`@`0x20`, `_menuSceneManager`@`0x28`, `_lastDragPosition`@`0x30`, `_rotationsPerWidth`@`0x38` | — |
| `UIGameCompletedContent` | (voir §2) | coroutines `Coroutine_DisplayPopup`, `Coroutine_EndSimulation` |
| `UIMatchMakingSetting` | `_queueCountText`@`0x38` ... `_serviceManager`@`0x68` | `Create`, `Inject`, `Update` |
| `UIIntelligenceBar` (fichier) | `_decksContainer`@`0x38` ... | `FindUnitInPlayerDeck`, `ResetState` |
| `BetterContentSizeFitter` | `_sizeMin`@`0x38`, `_sizeMax`@`0x40`, `_rectTransform`@`0x48` | `SetLayoutHorizontal/Vertical` |
| `CheckOverlappingRectTransforms` | `_rectTransform`@`0x10`, `_otherRectTransform`@`0x18` | `Overlaps()` |
| `UIObjectGetter<T>` | `UIObjectRef` | `Helper(SignalRouter)` |
| `UncappedConverterRegistry`, `UIEventConfigAttribute`, `UnityEventCallbackAttribute`, `UIUnityCallbackEventConfig` | — | registre / attributs |

## 2. `UIGameCompletedContent`

Champs : `isWinner`@`0x20`, `waitTime`@`0x18`,
`_endGamePopupDelayDuration`@`0x38`, `_endGamePopupDisplayTime`@`0x3C`,
`_gameCompleteWinUIView`@`0x40`, `_gameCompleteLossUIView`@`0x48`,
`_endGameContinueButton`@`0x50`, `_fadeOutPopupCoroutine`@`0x58`,
`_endGameCoroutine`@`0x5C`, `_uiViewObject`@`0x60`
(`AsyncOperationHandle<GameObject>`), `_simulation`@`0x80`,
`_serviceManager`@`0x88`, `_endGameResponseReceived`@`0x90`,
`_shutdownReason`@`0x94`, `_signalRouter`@`0x98`, `_matchData`@`0xA0`.

Pilote la fin de partie : `Coroutine_EndSimulation(float)` (arrêt de la
simulation) et `Coroutine_DisplayPopup(bool isWinner)` (UI win/loss).

## 3. Accessors d'écran (12)

Ponts minces `SignalRouter` → écran : `EditDeckBackAccessor`,
`EditDeckButtonAccessor`, `EditDeckPracticeAccessor`, `EditDeckScreenAccessor`,
`PracticeVAIButtonAccessor`, `ProvingGroundsButtonAccessor`,
`ProvingGroundsScreenAccessor`, `ProvingGroundsScreenBackAccessor`,
`RecommendedDeckContainerAccessor`, `SelectUnitsScreenAccessor`,
`UIIntelligenceBarAccessor`, `UnitOverviewTabAccessor`.

## 4. Interfaces (6)

| Interface | Membres |
|---|---|
| `IModelObserver` | `OnModelChanged()`, `OnModelChanged<T0..T2>(...)` |
| `IPlayerProfile` | `TotalWins`, `TotalSeasonLevels`, `Stats1v1/2v2/2v2Arranged`, `PreviousSeasonStats` |
| `ISeasonStats` | `Rank`, `Rating`, `League`, `GameMode`, `Season` |
| `IDamageModifierTextDisplay` | `TargetRequirementText`, `GetTooltipText(...)` |
| `IResetOptionItem` | `ResetSetting()`, `RequiresClientRestart()` |
| `IRevertOptionItem` | `RevertSetting()` |

## 5. Signaux et structs (8)

| Type | Champs (offset) |
|---|---|
| `BattlepassFinalRewardSelectedSignal` | — |
| `InvalidKeyBindRequestSignal` | `KeyControlPath`@`0x0` |
| `RefreshPresetDisplaySignal` | `NewPreset`@`0x0` (`GraphicsPreset`) |
| `SelectNextCollectionUnitSignal` | `CurrentUnit`@`0x0`, `IsPrevious`@`0x4` |
| `ShopPreviewElementClickedSignal` | `Model`@`0x0` |
| `ShopPreviewItemClickedSignal` | `Model`@`0x0` |
| `AllianceProfileVMs` | `PlayerVMs`@`0x0`, `EnemyVMs`@`0x8` |
| `GameSceneAssetDisplayNamePair` | `GameSceneAsset`@`0x0`, `MapDisplayName`@`0x8` |

## 6. Preuves

| Affirmation | Niveau | Preuve |
|---|---|---|
| champs/offsets | prouvé | `_uivm_api.txt` |
| coroutines de fin de partie | prouvé | classes `d__N` (`Coroutine_EndSimulation`) |
| accessors minces | prouvé | `_uivm_api.txt` |
| signatures d'interfaces | prouvé | `_uivm_api.txt` |

**État** : complet.

---

## 7. Voir aussi

- [`services/05_composants_et_accessors.md`](services/05_composants_et_accessors.md)
- [`services/06_enums_interfaces_signaux.md`](services/06_enums_interfaces_signaux.md)
