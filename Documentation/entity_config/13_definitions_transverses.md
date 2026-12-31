# 13 — Définitions transverses (32)

**Rôle** : décrire les définitions de **données** (hors `EntityConfig` et
`GlobalConfig`) : progression, quêtes, saisons, boutique, régions, social,
sondages, services.

> Ce sont des **assets** (`ScriptableObject`) ou des éléments sérialisés. Leur
> **runtime** (exécution des quêtes/social/régions) est LOT-14 ; ici on documente
> les données et leur conversion.

---

## 1. Rotation d'unités

| Type | Base | Champs | Conversion |
|---|---|---|---|
| `FreeUnitRotationDefinition` | class | `StartTime`@`0x10` (`UncappedDateTime`), `_coreUnits`@`0x18`, `_foundryUnits`@`0x20`, `_advancedFoundryUnits`@`0x28`, `_starforgeUnits`@`0x30`, `_advancedStarforgeUnits`@`0x38` (`IntKey<UnitType>[]`) | `ToProto(ServiceDataConfig)` |
| `FreeUnitRotationManagementConfigDefinition` | `ScriptableObject` | `_freeUnitRotations`@`0x18` | `ToProto(ServiceDataConfig)` |

## 2. Combat et deck

| Type | Base | Champs | Conversion |
|---|---|---|---|
| `AttackModifierDefinition` | `ScriptableObject` | `_attackFilter`@`0x18`, `_targetFilter`@`0x20` (`LabelFilter`), `_damageModifierType`@`0x28` (`AttributeModifierType`), `_damageModifierValue`@`0x2C` | — |
| `DeckRecommendationDefinition` | class | `DeckName`@`0x10`, `Deck`@`0x18`, `PlayStyleTip`@`0x20`, `Tips`@`0x28` (`DeckTip[]`) ; const `NUMBER_OF_TIPS = 3` | — |

## 3. Quêtes

| Type | Base | Champs | Conversion |
|---|---|---|---|
| `QuestDefinition` | `ScriptableObject` | `_validGameModes`@`0x18`, `_queueType`@`0x20` (`GameMode`), `_rewards`@`0x28` (`List<Reward>`), `_criteria`@`0x30` (`ProgressionCriteria`) | — |
| `DailyQuestsDefinition` | class | `_startTime`@`0x10`, `_abQuestGroups`@`0x18` (`ABTestingGroupDailyQuestGroup`) | `ToProto(ServiceDataConfig)` |
| `DailyQuestsManagementConfigDefinition` | `ScriptableObject` | `_dailyQuests`@`0x18` | `ToProto(ServiceDataConfig)` |
| `WeeklyQuestsDefinition` | `IComparable<...>` | `_edit`@`0x10`, `_id`@`0x14`, `_startTime`@`0x18`, `_abQuestGroups`@`0x20` | `ToProto(ServiceDataConfig)` |
| `WeeklyQuestsManagementConfigDefinition` | `ScriptableObject` | `_weeklyQuests`@`0x18` ; `GetNextAvailableId` | `ToProto(ServiceDataConfig)` |

## 4. Progression, saisons, battle pass

| Type | Base | Champs | Conversion |
|---|---|---|---|
| `ProgressionDefinition` | `ScriptableObject` | `_items`@`0x18` (`ProgressionRewardItemDefinition[]`) ; `GetNextAvailableId` | — |
| `ProgressionRewardItemDefinition` | `IComparable<...>` | `_edit`@`0x10`, `_id`@`0x14`, `_reward`@`0x18`, `_criteria`@`0x20` | `ToProto()` → `ProgressionItemConfig` |
| `ProgressionManagementConfigDefinition` | `ScriptableObject` | `_provingGrounds`@`0x18`, `_dailyLoginRewardsTrack`@`0x20`, `_onboardingGraduationConditionsConfig`@`0x28`, `_matchmakingQueueRewardConditions`@`0x30`, `_softCurrencyBundleSizes`@`0x38`, `_seasonConfigDefinition`@`0x40`, `_dailyQuestsManagementDefinition`@`0x48` | `ToProto(ServiceDataConfig)` |
| `SeasonDefinition` | `ScriptableObject` | `_battlePass`@`0x18` (`BattlePassDefinition`) | — |
| `SeasonManagementConfigDefinition` | `ScriptableObject` | `_currentSeason`@`0x18`, `_weeklyQuestsManagementDefinition`@`0x20` | `ToProto(ServiceDataConfig)` |
| `BattlePassDefinition` | class | `_freeBattlePass`@`0x10`, `_paidBattlePass`@`0x14` (`IntKey<ProgressionItem>`), `_paidBattlePassEntitlement`@`0x18` (`IntKey<Entitlement>`) | `ToProto()` → `BattlePassConfig` |
| `BattlePassProgressionDefinition` | `ProgressionDefinition` | — | — |

## 5. Récompense de connexion

| Type | Base | Champs | Conversion |
|---|---|---|---|
| `DailyLoginRewardTrackDefinition` | `ScriptableObject` | `_items`@`0x18` ; `GetNextAvailableId` | — |
| `DailyLoginRewardItemDefinition` | `IComparable<...>` | `_edit`@`0x10`, `_id`@`0x14`, `_reward`@`0x18` | `ToProto()` → `DailyLoginRewardItemConfig` |

## 6. Boutique et entités d'achat

| Type | Base | Champs | Conversion |
|---|---|---|---|
| `EntitlementDefinition` | `ScriptableObject` | `_devName`@`0x18`, `_hidden`@`0x20`, `_rarity`@`0x24` (`RarityType`), `_price`@`0x28` (`SteamPrice`), `_itemType`@`0x2C` (`EntitlementType`), `_generator`@`0x30`, `_bundle`@`0x38`, `_exchangeRules`@`0x40` | — |
| `BundleDefinition` | class | `_items`@`0x10` (`BundleItemDescriptor[]`) | `ToJson()` |
| `CosmeticDefinition` | `ScriptableObject` | `_localizedName`@`0x18`, `_localizedDesc`@`0x20`, `_devName`@`0x30`, `Label`@`0x2C`, `Faction`@`0x38`, `Metadata`@`0x40`, `_cachedArmyColors`@`0x48`, `EntitlementKey`@`0x54`, `InGamePreviewFOVOffset`@`0x50` | — (+ `TryGet*AssetReference`) |

## 7. Régions et noms

| Type | Base | Champs | Conversion |
|---|---|---|---|
| `MatchmakingRegionManagementConfigDefinition` | `ScriptableObject` | `_matchmakingRegionMappings`@`0x18` | `ToProto()` → `MatchmakingRegionManagementConfig` |
| `RestrictedRegionManagementConfigDefinition` | `ScriptableObject` | `_nameRestrictedRegions`@`0x18`, `_nameRestrictedCountryCodes`@`0x20`, `_regionMappings`@`0x28`, `_nameCategoryWeightsByCountryCode`@`0x30`, `_nameCategoryDefaultWeights`@`0x38`, `_chineseNames`@`0x40`, `_koreanNames`@`0x48`, `_japaneseNames`@`0x50`, `_thaiNames`@`0x58`, `_englishNames`@`0x60` | `ToProto()` → `RestrictedRegionManagementConfig` |

## 8. Social et sondages

| Type | Base | Champs | Conversion |
|---|---|---|---|
| `SocialLinkConfigDefinition` | `ScriptableObject` | `Items`@`0x18` (`SocialLinkRewardItemDefinition[]`) | `ToProto()` → `SocialLinkConfig` |
| `SocialLinkRewardItemDefinition` | `IComparable<...>` | `_edit`@`0x10`, `Id`@`0x14`, `Reward`@`0x18` | `ToProto()` → `SocialLinkRewardItemConfig` |
| `SurveyConfigDefinition` | class | `_surveyId`@`0x10`, `_surveyURL`@`0x18`, `_surveyNumber`@`0x20` (`SurveyNumber`) | `ToProto()` → `SurveyConfig` |
| `SurveyEnvironmentConfigDefinition` | class | `_survey1A`@`0x10`, `_survey1B`@`0x18`, `_survey2`@`0x20`, `_survey3`@`0x28`, `_gamesWonBeforeShowingFirstSurvey`@`0x30`, `_gamesWonBeforeShowingFirstSurveyRPB`@`0x38`, `_daysBeforeSurvey1BShown`@`0x40`, `_daysBetweenSurveys`@`0x48` | `ToProto()` → `SurveyEnvironmentConfig` |
| `SurveyManagementConfigDefinition` | class | `_development`@`0x10`, `_production`@`0x18` | `ToProto()` → `SurveyManagementConfig` |

## 9. Services et divers

| Type | Base | Champs | Conversion |
|---|---|---|---|
| `ServiceDataConfigDefinition` | `ScriptableObject` | `_serviceGeneralSettings`@`0x18`, `_surveyManagement`@`0x20`, `_progressionManagement`@`0x28`, `_freeUnitRotationManagement`@`0x30`, `_matchmakingRegionManagement`@`0x38`, `_aiManagement`@`0x40`, `_socialLinkConfig`@`0x48`, `_restrictedRegionConfig`@`0x50` | `ToProto()` → `ServiceDataConfig` |
| `ServiceGeneralSettingsDefinition` | class | `ServiceEventTimeOffset`@`0x10` (`UncappedDateTime`) | `ToProto()` → `ServiceGeneralSettingsConfig` |
| `KeyboardTranslationDefinition` | `ScriptableObject` | `_keyDisplayNamePairs`@`0x18` (`KeyDisplayNamePair[]`) | — |
| `ABTestingBotConfigDefinition` | `ScriptableObject` | `_postPGConfig`@`0x18`, `_inPGConfig`@`0x20` | `ToProto()` → `ABTestingBotConfig` |

---

## 10. `ServiceDataConfigDefinition` — arbre d'agrégation

```text
ServiceDataConfigDefinition.ToProto()                       0x183E14C20
 ├─ ServiceGeneralSettingsDefinition.ToProto()
 ├─ SurveyManagementConfigDefinition.ToProto()
 ├─ ProgressionManagementConfigDefinition.ToProto(serviceConfig)  0x183E125E0
 │    ├─ ProvingGroundsManagementConfig (via ProvingGroundsDefinition)
 │    ├─ DailyLoginRewardTrackItem
 │    ├─ OnboardingGraduationConditionsConfig
 │    ├─ MatchmakingQueueRewardConditions[]
 │    ├─ SoftCurrencyGrantBundleSize[]
 │    ├─ SeasonManagementConfigDefinition.ToProto(serviceConfig)
 │    │     └─ WeeklyQuestsManagementConfigDefinition.ToProto(serviceConfig)
 │    └─ DailyQuestsManagementConfigDefinition.ToProto(serviceConfig)
 ├─ FreeUnitRotationManagementConfigDefinition.ToProto(serviceConfig)
 ├─ MatchmakingRegionManagementConfigDefinition.ToProto()
 ├─ RestrictedRegionManagementConfigDefinition.ToProto()
 ├─ AIManagementConfigDefinition.ToProto()   (LOT-10)
 └─ SocialLinkConfigDefinition.ToProto()
```

---

## 11. Preuves

| Affirmation | Niveau | Preuve |
|---|---|---|
| champs/offsets | prouvé | `_entityconfig_api.txt` |
| base classes | prouvé | `DiffableCs` (`Select-String class <T>`) |
| signatures `ToProto` | prouvé | `_entityconfig_api.txt` |
| agrégation `ServiceDataConfigDefinition.ToProto` | prouvé | `0x183E14C20` |
| `ProgressionManagementConfigDefinition.ToProto` | prouvé | `0x183E125E0` |

**État** : complet.

---

## 12. Voir aussi

- [`services/08_definitions_transverses.md`](services/08_definitions_transverses.md)
- [`12_conversion_config.md`](12_conversion_config.md)
- [`14_assets_et_chargement.md`](14_assets_et_chargement.md)