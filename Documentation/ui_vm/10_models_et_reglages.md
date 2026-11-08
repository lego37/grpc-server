# 10 — Models, mocks et models de réglages

**Rôle** : décrire les models de données et les models de réglages.

---

## 1. Models de données (38 + 3 mocks)

| Type | Champs (offset) | Rôle |
|---|---|---|
| `MatchmakingStateModel` | `_matchmakingFrontEnd`@`0x10`, `_signalRouter`@`0x18`, `_modelChanged`@`0x20` | état matchmaking (observable) |
| `MatchPlayerProfileModel` | `PlayerName`@`0x10`, `AllianceId`@`0x18`, `SteamId`@`0x20`, `GameMode`@`0x28`, `Rating`@`0x2C`, `League`@`0x30`, `Portrait`@`0x34`, `Banner`@`0x38`, `PlayerDeck`@`0x40`, `IsAlias`@`0x48`, `IsAi`@`0x49`, `IsReplay`@`0x4A` | profil de match |
| `PlayerProfileModel` | `MostPlayedDeck`@`0x10`, `PlayerProfile`@`0x18` | profil |
| `MenuPlayerModel` | `PlayerHandle`@`0x10`, `BannerId`@`0x18`, `PortraitId`@`0x1C`, `Rating`@`0x20`, `League`@`0x24` | joueur de menu |
| `DigitalCurrencyModel` | `_count`@`0x10`, `_modelChanged`@`0x18` | monnaie (observable) |
| `BundlePreviewModel` | `_bundledEntitlements`@`0x10`, `_bundledFeatures`@`0x18` | aperçu bundle |
| `CurrencyPreviewModel` | `CurrencyIntKey`@`0x10`, `CurrencyAmount`@`0x14` | monnaie d'aperçu |
| `ItemPurchaseModel` | `Item`@`0x10`, `CurrencyType`@`0x14`, `Amount`@`0x18` | achat |
| `HardCurrencyPurchaseModel` | (ctor `IntKey<Entitlement>`) | achat monnaie dure |
| `ShopRewardEntitlementModel` | `EntitlementKey`@`0x10`, `ItemCount`@`0x14`, `IsSeasonItem`@`0x18` | récompense shop |
| `RewardDisplayListModel` | `Rewards`@`0x10` | liste de récompenses |
| `RewardGrantedDialogModel` | `Rewards`@`0x10` | dialogue de récompense |
| `PostGameRewardItemModel` | `RewardIntKey`@`0x10`, `Collected`@`0x14`, `Locked`@`0x15`, `ToolTip`@`0x18`, `RewardText`@`0x20` | récompense post-partie |
| `ProvingGroundsMatchResultModel` | `CurrentRewardLevel`@`0x10`, `CurrentLevelWins`@`0x18`, `WinsTillNextLevel`@`0x20` | résultat PG |
| `ProvingGroundsUnitChoiceModel` | `Unit1`@`0x10`, `Unit2`@`0x14` | choix d'unité PG |
| `LeaguePromotionModel` | `League`@`0x10` | promotion de ligue |
| `PageButtonModel` | `PageIndex`@`0x10`, `IsSelected`@`0x14` | bouton de page |
| `ProgressionPageButtonModel` | `ProgressionMainScreenVM`@`0x18` | bouton progression |
| `ProgressionRewardItemPagerModel` | (ctor) | pager |
| `SeasonBadgesModel` | `SeasonStats`@`0x10` | badges de saison |
| `CollectionUnitInfoModel` | `Unit`@`0x10` | info unité de collection |
| `UnitAttackModifierModel` | `DamageModifier`@`0x10`, `DamageModifier2v2`@`0x18`, `IsRoot`@`0x20`, `TargetRequirementText`@`0x28`, `TooltipText`@`0x30`, `UnitTraits`@`0x38` | modificateur d'attaque |
| `UnitDamageModifierModel` | `BaseDamage`@`0x10`, `ModifiedDamage`@`0x14` | dégâts |
| `UnitCounterItemModel` | `UnitType`@`0x10`, `CanClick`@`0x14` | compteur d'unités |
| `UIGameFeatureUnlockModel` | `Feature`@`0x10` | déblocage de feature |
| `DeckTipModel` | `Tips`@`0x10` | astuce de deck |
| `IngameMusicTrackModel` | `Name`@`0x10`, `Faction`@`0x18`, `PreviewAudioContainer`@`0x20`, `MusicAudioContainer`@`0x28`, `IsSelected`@`0x30`, `IsDefaultSelected`@`0x31`, `Length`@`0x34` | piste musicale |
| `ActiveBindingHotkeyModel` | `IsPromptActive`@`0x10`, `BindPromptHotKeyIntKey`@`0x14`, `PromptVisibilityChanged`@`0x18` | bind de touche |
| `HotkeyBindingResultModel` | `TargetInputAction`@`0x10`, `ConflictInputActions`@`0x18`, `BindResult`@`0x20` | résultat de bind |
| `FocusFireConfirmModel` | `OnDisableFocusFire`@`0x10`, `OnEnableFocusFire`@`0x18` | confirmation |
| `FeatureLockedDialogModel` / `FriendPagerModel` | — | dialogues |
| `LoadingScreenModel` | `Signal`@`0x10` | écran de chargement |
| `Options*Model` | `OptionEnumDropdownSavedItem`@`0x18`, ... | voir §2 |
| Mocks | `MockPlayerProfile`, `MockSeasonStats`, `MockShopData` | données de debug |

Runtimes de récompense (observables) : `DailyLoginRewardItemRuntime`
(`FromProto`, `Observe`), `EndOfGameGamePlayedRewardRuntime`,
`EndOfGameProgressionRewardRuntime`, `SocialLinkRewardItemRuntime`.

## 2. Models de réglages (26)

Tous dérivent de `OptionSettingModel` (`OptionSettingChanged`@`0x10`) et suivent
`CreateModel` → `LoadSetting` → `ApplyChange` → `ResetSetting`
(± `RevertSetting`, `SubscribeRelatedEvents`/`UnsubscribeRelatedEvents`).

| Model | Type de valeur | Champs spécifiques |
|---|---|---|
| `MasterVolumeSettingModel` | float | `_volumeDecibelMinValue`@`0x30`, `_volumeDecibelMaxValue`@`0x34`, `_transferFunctionCurvature`@`0x38`, `_exposedParameter`@`0x40`, `_audioManager`@`0x48` |
| `MusicVolumeSettingModel` | float | idem |
| `SFXVolumeSettingModel` | float | idem |
| `DialogueVolumeSettingModel` | float | idem |
| `EnvironmentVolumeSettingModel` | float | idem |
| `UnitVolumeSettingModel` | float | idem |
| `UnitMovementVolumeSettingModel` | float | idem |
| `MouseSensitivitySettingModel` | float | `_mouseSensitivityMinValue`@`0x30`, `_mouseSensitivityMaxValue`@`0x34` |
| `OptionSettingRangeModel` | float | `_defaultSliderMinValue`@`0x18`, `_defaultSliderMaxValue`@`0x1C` |
| `OptionSettingEnumModel` | enum | `OptionEnumDropdownSavedItem`@`0x18`, `WhiteListedEnumValues`@`0x20` |
| `OptionSettingStringListModel` | string | `OptionItemLocalizedString`@`0x28` |
| `OptionSettingToggleModel` | bool | `OptionToggleSavedValue`@`0x18`, `ToggleOptionChanged`@`0x20` |
| `FullScreenModeSettingModel` | int | `UncappedToUnityScreenMode`@`0x183D0F570` |
| `ScreenResolutionSettingModel` | int | `_aspectRatioSettings`@`0x30`, `_availableResolutions`@`0x38`, `_previousScreenResolution`@`0x40` |
| `ScreenPercentageSettingModel` | int | `AvailableScreenPercentages` (static) |
| `RefreshRateSettingModel` | int | `_availableRefreshRateStrings`@`0x30`, `_availableRefreshRates`@`0x38` |
| `GraphicsPresetSettingModel` | int | `_currentPreset`@`0x28` ; `RefreshPresetDisplayValue(signal)` |
| `GraphicQualitySettingModel` / `MeshQualitySettingModel` / `ShaderQualitySettingModel` / `ShadowQualitySettingModel` / `TextureQualitySettingModel` | int | — |
| `VSyncSettingModel` / `UpscaleMethodSettingModel` | int | `NvidiaPlatformMethods`, `NonNvidiaPlatformMethods` |
| `SpeakerConfigurationSettingModel` | int | `_availableConfigSettings`@`0x28` |
| `RegionSettingModel` | int | `serverFlags`@`0x20`, `_accountService`@`0x28` |
| `MenuFrameCapSettingModel` | bool | — |
| `InvertMousePanSettingModel` / `EnableFocusFireSettingModel` / `EnableAudioInBackgroundModel` | bool | — |

## 3. Cycle d'un réglage (prouvé)

```text
CreateModel()   -> valeurs disponibles + défaut
LoadSetting()   -> valeur courante
ApplyChange(v)  -> écrit + OptionSettingChanged
ResetSetting()  -> défaut      (IResetOptionItem)
RevertSetting() -> valeur précédente (IRevertOptionItem)
```

`OptionSettingModel.LoadSetting` (`0x1806AF170`) et `RevertSetting`
(`0x183D19B10`) sont les points communs.

## 4. Preuves

| Affirmation | Niveau | Preuve |
|---|---|---|
| champs/offsets | prouvé | `_uivm_api.txt` |
| cycle des réglages | prouvé | `_uivm_api.txt` |
| `MatchmakingStateModel` observable | prouvé | `Observe`/`Unobserve` |
| `FullScreenMode` conversion | prouvé | `0x183D0F570` |
| `OptionSettingModel.LoadSetting`/`RevertSetting` | prouvé | `0x1806AF170` / `0x183D19B10` |

**État** : complet.

---

## 5. Voir aussi

- [`services/02_models.md`](services/02_models.md)
- [`services/03_reglages.md`](services/03_reglages.md)
