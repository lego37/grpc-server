# services/05 — Composants UI, Accessors et utilitaires (64)

**Namespace** : `Uncapped.UI`. **État** : **complet**. **Types** : 64
(23 composants + 12 accessors + 29 divers).

---

## Composants UI (23)

| Composant | Champs clés (offset) | Méthodes |
|---|---|---|
| `UIAudioComponent` | `_audioManager`@`0x20`, `_audio`@`0x28` | `Play()` |
| `UIBoundButtonHotkeyText` | `_hotkeyText`@`0x38`, `_signalRouter`@`0x40`, `_bindButtonToInputAction`@`0x48` | `Initialize`, `Release` |
| `UIButtonAudioComponent` | `_audioManager`@`0x20`, `_type`@`0x28`, `_channel`@`0x2C`, `_event`@`0x30`, `_selectable`@`0x38` | — |
| `UICanvasOverride` | `_canvas`@`0x20`, `_graphicRaycaster`@`0x28`, `_sortingOrder`@`0x30`, `_additionalCanvasShaderChannels`@`0x34`, `_blockingMask`@`0x38` | `LateUpdate`, `UpdateCanvas(bool)` |
| `UIContainerAudioComponent` | `_audioManager`@`0x20`, `_type`@`0x28`, `_channel`@`0x2C`, `_event`@`0x30`, `_uiContainer`@`0x38` | — |
| `UICropImage` | `_image`@`0x20`, `_aspectRatioFitter`@`0x28` | `get/set_CroppedSprite` |
| `UIDragAndDropAudioComponent` | `_audioManager`@`0x20`, `_type`@`0x28`, `_channel`@`0x2C`, `_event`@`0x30`, `_dragAndDropVM`@`0x38` | — |
| `UIDragRotatePreview` | `_graphic`@`0x20`, `_menuSceneManager`@`0x28`, `_lastDragPosition`@`0x30`, `_rotationsPerWidth`@`0x38` | — |
| `UIEventConfigAttribute` | — | attribut |
| `UIFriendVMContainer` | — | conteneur de VMs |
| `UIGameCompletedContent` | `_gameCompleteWinUIView`@`0x40`, `_gameCompleteLossUIView`@`0x48`, `_simulation`@`0x80`, `_matchData`@`0xA0` | coroutines `Coroutine_DisplayPopup`, `Coroutine_EndSimulation` |
| `UIInputFieldSelectBehaviour` | `_playerInputHandler`@`0x38` | — |
| `UIMatchMakingSetting` | `_queueCountText`@`0x38` … `_serviceManager`@`0x68` | `Create`, `Inject`, `Update` |
| `UIMenuScreenInputBlocker` | `_enableBlocking`@`0x50` | `SetEnableBlocking(bool)` |
| `UIMouseScrollHandler` | `ScrollUp`@`0x20`, `ScrollDown`@`0x28`, `_coroutineHandle`@`0x30` | co. `CheckScroll` |
| `UIObjectGetter<T>` | `UIObjectRef` | `Helper(SignalRouter)` |
| `UIOnEnableAudioComponent` | `_audioManager`@`0x20`, `_audio`@`0x28`, `_playOnCreate`@`0x30` | `OnEnable` |
| `UIProgressionRewardItemVMContainer` | — | conteneur de VMs |
| `UIQuitButton` | — | `Quit()` |
| `UIReleaseTrigger` | `Release`@`0x20` | — |
| `UIRestartFTUEButton` | `_signalRouter`@`0x38` | `RestartSerializedCallback` |
| `UIShowTooltip` | `_view`@`0x20`, `_enableHover`@`0x28` | `OnPointerEnter/Exit` |
| `UIUnityCallbackEventConfig` | `_callback`@`0x10` | — |
| `UIGameScreenInput` | `_screen`@`0x20`, `_pointerEventData`@`0x30`, `_raycastResultsTemp`@`0x38`, `_cameraController`@`0x40` | `get_UnitSelectionBox`, `IsPointerOutsideCameraViewport`, `IsPointerOverUI`, `IsPointerOverUIObject` |

## Accessors d'écran (12)

`EditDeckBackAccessor`, `EditDeckButtonAccessor`, `EditDeckPracticeAccessor`,
`EditDeckScreenAccessor`, `PracticeVAIButtonAccessor`,
`ProvingGroundsButtonAccessor`, `ProvingGroundsScreenAccessor`,
`ProvingGroundsScreenBackAccessor`, `RecommendedDeckContainerAccessor`,
`SelectUnitsScreenAccessor`, `UIIntelligenceBarAccessor`,
`UnitOverviewTabAccessor`.

Pont mince : `SignalRouter` → écran (émission de signal / navigation).

## Utilitaires et divers (29)

| Type | Rôle |
|---|---|
| `AllUnitsDamageModifierTextDisplay` | texte de modificateur (toutes unités) |
| `AllianceDecks` | decks d'alliance (`PlayerDecks`@`0x10`) |
| `AttackModifierDisplayResult` | résultat d'affichage d'un modificateur (`Pool`, `TargetLabelFilter`@`0x30`) |
| `AttackModifierGroup` | groupe de modificateurs (`_subModifierDisplays`@`0x20`) |
| `BetterContentSizeFitter` | fitter borné (`_sizeMin`@`0x38`, `_sizeMax`@`0x40`) |
| `BuildReleaseExtensions` | `IsReleasedBy(BuildRelease, BuildRelease)` |
| `CheckOverlappingRectTransforms` | `Overlaps()` |
| `DailyLoginRewardItemRuntime` | runtime de récompense de login (`FromProto`, `Observe`) |
| `DamageModifierTextDisplay` | `LocalizedString` de texte de modificateur |
| `EndOfGameGamePlayedRewardRuntime` | runtime de récompense (game played) |
| `EndOfGameProgressionRewardRuntime` | runtime de récompense (progression) |
| `FriendExtension` | extension de `FriendModel` (Statut, Region, League, ...) |
| `HDRPCameraContainer` | registre de caméras HDRP (`AddCamera`/`RemoveCamera`) |
| `HDRPGameOptionsManagedCamera` | caméra managée (`OnEnable`/`OnDisable`) |
| `KRComplianceInjectedMessage` | message de conformité KR (`Type`, `Code`) |
| `LinearInterpolationUtil` | `NormalizeValue`/`DenormalizeValue`/`Remap` |
| `LogInterpolationUtil` | `ConvertToLogScale`/`ConvertFromLogScale` |
| `PointerInputHandler` | `PointerDown` (`Action`) |
| `SeasonStatsRankAscendingComparer` | tri de stats (`Compare`) |
| `SelectableBindReceiver` | `IsSelected` (`Selectable`) |
| `SingleDamageModifierDisplay` | `TextDisplays` + `Traits` |
| `SingleUnitDamageModifierTextDisplay` | `_unit`@`0x10` |
| `SocialLinkRewardItemRuntime` | runtime de récompense sociale |
| `SplitDamageModifierDisplay` | `Displays` (`SingleDamageModifierDisplay[]`) |
| `TMPDropdownEnumBindReceiver` | `TMP_Dropdown` ↔ enum |
| `TMPDropdownStringListBindReceiver` | `TMP_Dropdown` ↔ `List<string>` |
| `ToggleOptionChangedCallback` | délégué `Invoke(bool)` |
| `UncappedConverterRegistry` | registre des convertisseurs Bindy |
| `UnityEventCallbackAttribute` | attribut de callback Unity |
| `DailyLoginRewardTrackRuntime` | runtime de piste de récompenses de login (`FromProto`, `Observe`, `HasRewardItemByEntitlement`) |
| `LoadingTooltip` | astuce de chargement (`Text`@`0x10`, `HotkeyReferences`@`0x18`, `ShowInProvingGround`@`0x20`, `GetLocalizedTooltipString`) |
| `PlaySoundNode` | nœud de flow qui joue un son (`_audioKey`@`0xB0`, `_channelType`@`0xB4`, `_eventType`@`0xB8`, `_audioManager`@`0xC0`, `OnEnter`) |

## Preuves

| Affirmation | Niveau | Preuve |
|---|---|---|
| champs/offsets | prouvé | `_uivm_api.txt` |
| coroutines de fin de partie | prouvé | `Coroutine_EndSimulation` |
| interpolation | prouvé | `0x183D17830` / `0x183D177A0` |
| accessors minces | prouvé | `_uivm_api.txt` |

**État** : complet.

---

## Voir aussi

- [`../12_composants_ui_et_accessors.md`](../12_composants_ui_et_accessors.md)
- [`04_binding_et_convertisseurs.md`](04_binding_et_convertisseurs.md)