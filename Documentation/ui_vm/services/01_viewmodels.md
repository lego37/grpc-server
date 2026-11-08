# services/01 — ViewModels (20)

**Namespace** : `Uncapped.UI`. **État** : **complet**. **Types** : 20.

Base commune (champs propres à partir de `+0x50`/`+0x58`).

| VM | Champs (offset) | Méthodes notables |
|---|---|---|
| `ABExperimentsVM` | `_accountService`@`0x58`, `_showPracticeVsAIButton`@`0x60` | `Initialize`, `RefreshViewModel`, `get_ShowPracticeVsAIButton` |
| `ActiveBindingHotkeyVM` | `_signalRouter`@`0x58`, `_inputBindManager`@`0x60`, `_bindPromptHotkeyIntKey`@`0x68`, `_isPromptActive`@`0x6C`, `_isInvalidKeybindPromptActive`@`0x6D`, `_invalidInputKeyName`@`0x70` | `DeactivateHotkeyBindPrompt`, `Inject`, co. `DoBindingWhenReady` |
| `ColorVM` | `_colorKey`@`0x50` | `get_ColorKey` |
| `FriendCountVM` | `_steamFriends`@`0x58`, `_frontServerIntegration`@`0x60`, `_friendCountOnline`@`0x68`, `_friendCountPlaying`@`0x6C` | `Initialize` |
| `FriendPagerVM` | — | `RefreshViewModel` |
| `HotkeyBindingItemVM` | `_inputKey`@`0x58`, `_inputActionLocalizationVM`@`0x60`, `_signalRouter`@`0x68`, `_hotkeyInputActionIntKey`@`0x70`, `_hasProperBinding`@`0x74` | `OnHotkeyBindRequested` |
| `HotkeyBindingResultVM` | `_confirmPromptCountDown`@`0x58`, `_signalRouter`@`0x60`, `_countdownHandle`@`0x68`, `_bindResultType`@`0x6C`, `_targetHotkeyDisplayName`@`0x70`, `_targetHotkeyIntKey`@`0x78`, `_conflictHotkeyIntKey`@`0x7C`, flags `@0x80`–`0x83` | co. `StartCountdown` |
| `InGamePlayerProfileVM` | `_deckVM`@`0x58`, `_portraitCosmeticVM`@`0x60`, `_bannerCosmeticVM`@`0x68`, `_playerName`@`0x70`, `_playerRating`@`0x78`, `_clientGlobalConfigDefinition`@`0x80`, `_simulation`@`0x88`, `_provingGrounds`@`0x90` | `Inject` (menu + jeu) |
| `LoadingTooltipVM` | `_loadingTooltips`@`0x50`, `_provingGrounds`@`0x58`, `_localizedTooltip`@`0x60` | `UpdateTooltip` |
| `MatchVSAIButtonVM` | `_gameModeSelection`@`0x50`, `_gameSettingController`@`0x58`, `_serviceManager`@`0x60` | `OnMatch1VSAIMainScreenButtonClicked`, `...DeckEditScreen...` |
| `MenuPlayerVM` | `_name`@`0x58`, `_rating`@`0x60`, `_league`@`0x64`, `_isLocalPlayer`@`0x68`, `_isSteamFriend`@`0x69`, `_bannerVMs`@`0x70`, `_portraitVMs`@`0x78`, `_clientConfig`@`0x80`, `_frontServer`@`0x88`, `_steamFriends`@`0x90` | `RefreshViewModel` |
| `NavigationStackEventListenerVM` | `_navigationStack`@`0x50`, `_isStackEmpty`@`0x58` | `Initialize`, `Release` |
| `OptionPresetEnumDropdownVM` | — | `Initialize`, `Release` |
| `OptionSettingVM<T>` | (générique) | `ResetSetting`, `RevertSetting`, `RequiresClientRestart`, `ShowSettingChangedPrompt` |
| `PostGameRewardItemVM` | `_rewardItem`@`0x58`, `_collected`@`0x60`, `_locked`@`0x61`, `_toolTip`@`0x68` | `RefreshViewModel` |
| `ProvingGroundsButtonVM` | `_progressBar`@`0x58`, `_serviceManager`@`0x60`, `_menuFlowController`@`0x68`, `_currentLevel`@`0x70`, `_maxLevel`@`0x78`, `_isComplete`@`0x80` | `OnProvingGroundsButtonClicked` |
| `ShopMainScreenPreviewElementVM` | `ItemVM`@`0x50`, `OnClick`@`0x58` | `SendItemPreviewClickedSignal` |
| `TimerBoolVM` | `_triedToStartBeforeInitialize`@`0x50`, `_timerHandle`@`0x54`, `SecondsToShow`@`0x58`, `_isActiveValue`@`0x5C` | `TriggerActivation`, `TriggerCompletion` |
| `UISubscriptionVM` | — | — |
| `UnitDamageModifierVM` | `_damageModifierDisplayConfig`@`0x58`, `_baseDamageValue`@`0x60`, `_modifiedDamageValue`@`0x64`, `_modifierSign`@`0x68` | `RefreshViewModel` |
| `PlayerProfileVM` | `_deckVM`@`0x58`, `_1v1VM`@`0x60`, `_2v2VM`@`0x68`, `_2v2ArrangedVM`@`0x70`, `_highestCurrentStatsVM`@`0x78`, `_seasonBadgesVM`@`0x80`, `_highestAllTimeStatsVM`@`0x88`, `_serviceManager`@`0x90`, `_playerName`@`0x98`, `_isSubscribed`@`0xA0`, `_totalWins`@`0xA4`, `_totalSeasonLevels`@`0xA8`, `_timesReachedHighestLeague`@`0xAC` | `get_PlayerName`, `get_IsSubscribed`, `get_TimesReachedHighestLeague` |
| `PageButtonVM<T>` | `_isPageSelected`, `_pageIndex` (générique) | `get/set_IsPageSelected`, `get/set_PageIndex`, `RefreshViewModel` |

---

## Preuves

| Affirmation | Niveau | Preuve |
|---|---|---|
| champs/offsets | prouvé | `_uivm_api.txt` |
| cycle `Initialize`/`Inject`/`RefreshViewModel`/`Release` | prouvé | `_uivm_api.txt` |
| coroutines | prouvé | classes `d__N` |
| injection double | prouvé | `InGamePlayerProfileVM` |

**État** : complet.

---

## Voir aussi

- [`../09_viewmodels.md`](../09_viewmodels.md)
