# services/02 — Models et mocks (41)

**Namespace** : `Uncapped.UI`. **État** : **complet**. **Types** : 41
(38 models + 3 mocks).

---

## Models de données (38)

| Model | Champs (offset) |
|---|---|
| `ActiveBindingHotkeyModel` | `IsPromptActive`@`0x10`, `BindPromptHotKeyIntKey`@`0x14`, `PromptVisibilityChanged`@`0x18` |
| `BundlePreviewModel` | `_bundledEntitlements`@`0x10`, `_bundledFeatures`@`0x18` |
| `CollectionUnitInfoModel` | `Unit`@`0x10` |
| `CurrencyPreviewModel` | `CurrencyIntKey`@`0x10`, `CurrencyAmount`@`0x14` |
| `DeckTipModel` | `Tips`@`0x10` |
| `DigitalCurrencyModel` | `_count`@`0x10`, `_modelChanged`@`0x18` |
| `EnableAudioInBackgroundModel` | — |
| `FeatureLockedDialogModel` | — |
| `FocusFireConfirmModel` | `OnDisableFocusFire`@`0x10`, `OnEnableFocusFire`@`0x18` |
| `FriendPagerModel` | (ctor `UIElementContainer<FriendVM>`, `List<FriendModel>`) |
| `HardCurrencyPurchaseModel` | (ctor `IntKey<Entitlement>`) |
| `HotkeyBindingResultModel` | `TargetInputAction`@`0x10`, `ConflictInputActions`@`0x18`, `BindResult`@`0x20` |
| `IngameMusicTrackModel` | `Name`@`0x10`, `Faction`@`0x18`, `PreviewAudioContainer`@`0x20`, `MusicAudioContainer`@`0x28`, `IsSelected`@`0x30`, `IsDefaultSelected`@`0x31`, `Length`@`0x34` |
| `ItemPurchaseModel` | `Item`@`0x10`, `CurrencyType`@`0x14`, `Amount`@`0x18` |
| `LeaguePromotionModel` | `League`@`0x10` |
| `LoadingScreenModel` | `Signal`@`0x10` |
| `MatchPlayerProfileModel` | `PlayerName`@`0x10`, `AllianceId`@`0x18`, `SteamId`@`0x20`, `GameMode`@`0x28`, `Rating`@`0x2C`, `League`@`0x30`, `Portrait`@`0x34`, `Banner`@`0x38`, `PlayerDeck`@`0x40`, `IsAlias`@`0x48`, `IsAi`@`0x49`, `IsReplay`@`0x4A` |
| `MatchmakingStateModel` | `_matchmakingFrontEnd`@`0x10`, `_signalRouter`@`0x18`, `_modelChanged`@`0x20` |
| `MenuPlayerModel` | `PlayerHandle`@`0x10`, `BannerId`@`0x18`, `PortraitId`@`0x1C`, `Rating`@`0x20`, `League`@`0x24` |
| `OptionSettingEnumModel` | `OptionEnumDropdownSavedItem`@`0x18`, `WhiteListedEnumValues`@`0x20` |
| `OptionSettingRangeModel` | `_defaultSliderMinValue`@`0x18`, `_defaultSliderMaxValue`@`0x1C`, `OptionSliderMinValue`@`0x20`, `OptionSliderMaxValue`@`0x24`, `OptionSliderSavedValue`@`0x28` |
| `OptionSettingStringListModel` | `OptionStringDropdownItem`@`0x18`, `OptionStringDropdownSavedItem`@`0x20`, `OptionItemLocalizedString`@`0x28` |
| `OptionSettingToggleModel` | `OptionToggleSavedValue`@`0x18`, `ToggleOptionChanged`@`0x20` |
| `PageButtonModel` | `PageIndex`@`0x10`, `IsSelected`@`0x14` |
| `PlayerProfileModel` | `MostPlayedDeck`@`0x10`, `PlayerProfile`@`0x18` |
| `PostGameRewardItemModel` | `RewardIntKey`@`0x10`, `Collected`@`0x14`, `Locked`@`0x15`, `ToolTip`@`0x18`, `RewardText`@`0x20` |
| `ProgressionPageButtonModel` | `ProgressionMainScreenVM`@`0x18` |
| `ProgressionRewardItemPagerModel` | (ctor `UIElementContainer<...>`, `List<...>`) |
| `ProvingGroundsMatchResultModel` | `CurrentRewardLevel`@`0x10`, `CurrentLevelWins`@`0x18`, `WinsTillNextLevel`@`0x20` |
| `ProvingGroundsUnitChoiceModel` | `Unit1`@`0x10`, `Unit2`@`0x14` |
| `RewardDisplayListModel` | `Rewards`@`0x10` |
| `RewardGrantedDialogModel` | `Rewards`@`0x10` |
| `SeasonBadgesModel` | `SeasonStats`@`0x10` |
| `ShopRewardEntitlementModel` | `EntitlementKey`@`0x10`, `ItemCount`@`0x14`, `IsSeasonItem`@`0x18` |
| `UIGameFeatureUnlockModel` | `Feature`@`0x10` |
| `UnitAttackModifierModel` | `DamageModifier`@`0x10`, `DamageModifier2v2`@`0x18`, `IsRoot`@`0x20`, `TargetRequirementText`@`0x28`, `TooltipText`@`0x30`, `UnitTraits`@`0x38` |
| `UnitCounterItemModel` | `UnitType`@`0x10`, `CanClick`@`0x14` |
| `UnitDamageModifierModel` | `BaseDamage`@`0x10`, `ModifiedDamage`@`0x14` |
| `QuestProgressModel` | `DailyQuests`@`0x10`, `WeeklyQuests`@`0x18`, `QuestFilter`@`0x20`, `MatchTotalXpReward`@`0x28`, `IsPlayerAFK`@`0x30`, `MatchXpBonus`@`0x38` |
| `InGamePlayerProfileData` | `_matchPlayerProfileModels`@`0x10` (`MatchPlayerProfileModel[]`) |
| `PagerModel<TModel,TVM>` | `_elements`, `_modelChanged` (générique) |

`OptionSetting*Model` (Enum/Range/StringList/Toggle) sont les models des
options ; la base commune `OptionSettingModel` est dans
[`03_reglages.md`](03_reglages.md).

## Mocks (3)

| Mock | Rôle |
|---|---|
| `MockPlayerProfile` | `IPlayerProfile` factice (`TotalWins`, `Stats1v1/2v2`) |
| `MockSeasonStats` | `ISeasonStats` factice (`Rank`, `Rating`, `League`, `GameMode`, `Season`) |
| `MockShopData` | données de shop factices (`Featured`, `DailyDeals`, `Bundles`) |

## Models observables

`MatchmakingStateModel` et `DigitalCurrencyModel` exposent
`Observe`/`Unobserve` + un callback `_modelChanged`. Les observers implémentent
`IModelObserver`.

## Preuves

| Affirmation | Niveau | Preuve |
|---|---|---|
| champs/offsets | prouvé | `_uivm_api.txt` |
| observabilité | prouvé | `Observe`/`Unobserve` |
| mocks | prouvé | `_uivm_api.txt` |

**État** : complet.

---

## Voir aussi

- [`../10_models_et_reglages.md`](../10_models_et_reglages.md)
- [`03_reglages.md`](03_reglages.md)
