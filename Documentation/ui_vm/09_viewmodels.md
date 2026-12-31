# 09 — Les ViewModels de second plan (20)

**Rôle** : décrire les VMs restants, leurs champs et leur cycle de vie.

Convention : champs propres à partir de `+0x50`/`+0x58`.

---

## 1. `ActiveBindingHotkeyVM`

| Offset | Champ |
|---:|---|
| `0x58` | `_signalRouter` (`SignalRouter`) |
| `0x60` | `_inputBindManager` (`InputBindManager`) |
| `0x68` | `_bindPromptHotkeyIntKey` (`IntKey<InputActionPanelMapping>`) |
| `0x6C` | `_isPromptActive` |
| `0x6D` | `_isInvalidKeybindPromptActive` |
| `0x70` | `_invalidInputKeyName` |

Méthodes : `Initialize`, `Inject(IMenuDependenciesProvider)`,
`RefreshViewModel`, `Release`, `DeactivateHotkeyBindPrompt`,
`get_BindPromptHotkeyIntKey`, `get_IsPromptActive`,
`get_IsInvalidKeybindPromptActive`, `get_InvalidInputKeyName`.
Coroutine `DoBindingWhenReady`.

## 2. `HotkeyBindingItemVM`

Champs : `_inputKey`@`0x58`, `_inputActionLocalizationVM`@`0x60`,
`_signalRouter`@`0x68`, `_hotkeyInputActionIntKey`@`0x70`,
`_hasProperBinding`@`0x74`. Méthodes : `OnHotkeyBindRequested`,
`get_HasProperBinding`, `get_HotkeyInputActionIntKey`.

## 3. `HotkeyBindingResultVM`

Champs : `_confirmPromptCountDown`@`0x58`, `_signalRouter`@`0x60`,
`_countdownHandle`@`0x68`, `_bindResultType`@`0x6C`,
`_targetHotkeyDisplayName`@`0x70`, `_targetHotkeyIntKey`@`0x78`,
`_conflictHotkeyIntKey`@`0x7C`, `_showBindConfirmation`@`0x80`,
`_showConflictBindConfirmation`@`0x81`, `_showNonConflictBindConfirmation`@`0x82`,
`_hasUnboundHotkey`@`0x83`. Coroutine `StartCountdown`.

## 4. `InGamePlayerProfileVM`

Champs : `_deckVM`@`0x58`, `_portraitCosmeticVM`@`0x60`,
`_bannerCosmeticVM`@`0x68`, `_playerName`@`0x70`, `_playerRating`@`0x78`,
`_clientGlobalConfigDefinition`@`0x80`, `_simulation`@`0x88`,
`_provingGrounds`@`0x90`.
Injecte **menu** (`IMenuDependenciesProvider`) **et** jeu
(`IGameDependenciesProvider`). Getters `PlayerDeckVM`, `PlayerName`,
`PlayerRating`.

## 5. `MenuPlayerVM`

Champs : `_name`@`0x58`, `_rating`@`0x60`, `_league`@`0x64`,
`_isLocalPlayer`@`0x68`, `_isSteamFriend`@`0x69`, `_bannerVMs`@`0x70`
(`CosmeticItemVM[]`), `_portraitVMs`@`0x78`, `_clientConfig`@`0x80`,
`_frontServer`@`0x88`, `_steamFriends`@`0x90`.

## 6. `ProvingGroundsButtonVM`

Champs : `_progressBar`@`0x58` (`ProgressBarVM`), `_serviceManager`@`0x60`,
`_menuFlowController`@`0x68`, `_currentLevel`@`0x70`, `_maxLevel`@`0x78`,
`_isComplete`@`0x80`. Méthode `OnProvingGroundsButtonClicked`.

## 7. `FriendCountVM`

Champs : `_steamFriends`@`0x58`, `_frontServerIntegration`@`0x60`,
`_friendCountOnline`@`0x68`, `_friendCountPlaying`@`0x6C`.

## 8. `TimerBoolVM`

Champs : `_triedToStartBeforeInitialize`@`0x50`, `_timerHandle`@`0x54`,
`SecondsToShow`@`0x58`, `_isActiveValue`@`0x5C`.
Méthodes : `TriggerActivation`, `TriggerCompletion`, `get_IsActiveValue`.

## 9. `LoadingTooltipVM`

Champs : `_loadingTooltips`@`0x50`, `_provingGrounds`@`0x58`,
`_localizedTooltip`@`0x60`. Méthode `UpdateTooltip`.

## 10. `NavigationStackEventListenerVM`

Champs : `_navigationStack`@`0x50`, `_isStackEmpty`@`0x58`.
Le VM reflète l'état de la pile de navigation.

## 11. `ABExperimentsVM`

Champs : `_accountService`@`0x58`, `_showPracticeVsAIButton`@`0x60`.

## 12. `MatchVSAIButtonVM`

Champs : `_gameModeSelection`@`0x50`, `_gameSettingController`@`0x58`,
`_serviceManager`@`0x60`. Handlers
`OnMatch1VSAIMainScreenButtonClicked`, `OnMatch1VSAIDeckEditScreenButtonClicked`.

## 13. `UnitDamageModifierVM`

Champs : `_damageModifierDisplayConfig`@`0x58`, `_baseDamageValue`@`0x60`,
`_modifiedDamageValue`@`0x64`, `_modifierSign`@`0x68`.

## 14. `PostGameRewardItemVM`

Champs : `_rewardItem`@`0x58` (`RewardItemVM`), `_collected`@`0x60`,
`_locked`@`0x61`, `_toolTip`@`0x68`.

## 15. `ShopMainScreenPreviewElementVM`

Champs : `ItemVM`@`0x50` (`EntitlementVM`),
`OnClick`@`0x58` (`Action<ShopPreviewElementClickedSignal>`).

## 16. `OptionSettingVM<T>`

Générique (`OptionSettingVM\`1.cs`) ; implémente
`IResetOptionItem`/`IRevertOptionItem` :
`RequiresClientRestart`, `ResetSetting`, `RevertSetting`,
`ShowSettingChangedPrompt`, `get_OptionSettingIntKey`.

## 17. VMs minces

`ColorVM` (`_colorKey`@`0x50`), `FriendPagerVM`, `OptionPresetEnumDropdownVM`,
`UIFriendVMContainer`, `UIProgressionRewardItemVMContainer`,
`UISubscriptionVM` : peu/pas de champs propres, logique dans la base.

---

## 18. Preuves

| Affirmation | Niveau | Preuve |
|---|---|---|
| champs/offsets | prouvé | `_uivm_api.txt` |
| cycle `Initialize`/`Inject`/`RefreshViewModel`/`Release` | prouvé | `_uivm_api.txt` |
| `DoBindingWhenReady` / `StartCountdown` | prouvé | classes `d__N` |
| injections doubles (`InGamePlayerProfileVM`) | prouvé | `_uivm_api.txt` |

**État** : complet.

---

## 19. Voir aussi

- [`02_flux_execution.md`](02_flux_execution.md)
- [`services/01_viewmodels.md`](services/01_viewmodels.md)
