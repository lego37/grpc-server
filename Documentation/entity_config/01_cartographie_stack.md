# 01 — Cartographie de la stack

**Rôle** : inventaire des **89 types** et de leurs dépendances Unity/protobuf.

---

## 1. Enums et structures de référence

### 1.1 `GamePb.AttributeType` (`RGame.Generated/GamePb/AttributeType.cs`)

| Valeur | Nom | Sens |
|---:|---|---|
| 0 | `AttrSpeed` | vitesse |
| 1 | `AttrDamage` | dégâts |
| 2 | `AttrCycleLength` | durée d'un cycle de tir |
| 3 | `AttrRegen` | régénération |
| 4 | `AttrHealth` | points de vie |
| 5 | `AttrSplashDamageMultiplier` | multiplicateur d'éclaboussure |
| 6 | `AttrRegenPercent` | régénération en % |
| 7 | `AttrSplashDamageRadius` | **rayon** d'éclaboussure |
| 8 | `AttrCount` | nombre d'attributs |
| 100–104 | `Attr2V2*` | variantes 2v2 |
| 200 | `AttrFtueHealth` | variante FTUE |

C'est l'index utilisé par `EntityConfig.Attributes` (`GameAttribute[]`) et
`GetAttributeValue(AttributeType)`.

### 1.2 `PassCriteria` (imbriqué dans `EntityConfigHasLabelPredicate`)

| Valeur | Nom |
|---:|---|
| 0 | `RequireAtLeastOneLabel` |
| 1 | `RequireAllLabels` |

### 1.3 `GamePb.FoWPersistenceType`

`None=0`, `Persistent=1`, `PersistentSpawnReveal=2`.

### 1.4 `GamePb.EntityCast`

`Instant=0`, `Placeable=1`, `Passive=2`.

### 1.5 `Sim.DeckSlotFlags` (`[Flags]`)

`DeckSlotNone=0`, `DeckSlotCore=1`, `DeckSlotAdvancedCore=2`,
`DeckSlotFoundry=4`, `DeckSlotAdvancedFoundry=8`, `DeckSlotStarforge=16`,
`DeckSlotAdvancedStarforge=32`, `DeckSlotWild=64`,
`DeckSlotWildAnyFoundry=128`, `DeckSlotWildAnyStarforge=256`.

### 1.6 `Uncapped.UnitPlacementRules` (classe, pas un enum)

`_blockingRadius`@`0x10`, `_validPlacementRadius`@`0x14`,
`_placementNeedsVision`@`0x1C`, `_useGridLockedPlacementRules`@`0x1D`,
`_randomRotationRangeDeg`@`0x20`, `_validColor`@`0x24`,
`_invalidPlacementColor`@`0x28`, `_insufficientResourcesColor`@`0x2C`,
`_previewPrefab`@`0x30`.

---

## 2. Pile technique

```text
UnityEngine (ScriptableObject, SerializeReference, AnimationCurve, GameObject)
      ▲
Google.Protobuf / protobuf-net (MessageParser, CodedInputStream,
      CodedOutputStream, RepeatedField, FieldCodec, UnknownFieldSet)
      ▲
RGame.Generated (GamePb : EntityConfig, GlobalConfig, LabelFilter,
      AttributeType, FoWPersistenceType, EntityCast, ServiceDataConfig…)
      ▲
RGame.Collections (SparseSet, RandomCollection, RefLinqEnumerable,
      FixedCapacityArray, IdRegistry)
      ▲
RGame (Uncapped.) — EntityConfig runtime, valeurs, prédicats,
      IntegerElement/IntTable/IntKey, LabelFilter, définitions, convertisseurs
      ▲
Services : StaticGameData, ClientGlobalConfigDefinition, Cosmetics,
      DynamicGameConfig, FrontServerIntegration, ServiceDataConfig
```

Preuves : `EntityConfig.FromProto` (`0x183E6CB70`) résout `StaticTables`,
`SparseSet`, `GameAttribute[]`, `AbilityConfig[]`, `IntKey<UnitType>` ;
`GlobalConfigFromProto` (`0x183E6F820`) appelle `GenericLabelFilter.FromProto`
(`0x1817D11F0`) ; `GlobalConfigToProto.ToProto` (`0x183DB25E0`) utilise
`GameTimeConversion` (`0x186AD2370`) et `ProtocolUtil` (`0x186AF7928`).

---

## 3. Les 89 types

| Type | Namespace | Genre | Famille | Champs (offset) |
|---|---|---|---|---|
| `ClientGlobalConfigDefinition` | `Uncapped` | class | Configuration globale | AllArmyColors:AllArmyColors@0x18 ; ProgressBarConfig:GlobalProgressBarConfig@0x20 ; _deathRagdollPercentage:float@0x48 ; _selectionVisualConfig:SelectionVisualConfig@0x50 ; MoveAbilityGroup:AbilityGroup@0x58 ; RallyPointAbilityGroup:AbilityGroup@0x60 ; AttackAbilityGroup:AbilityGroup@0x68 ; TransportAbilityGroup:AbilityGroup@0x70 ; SprayAbilityGroup:AbilityGroup@0x78 ; MissingAbility:LocalizedString@0x80 ; Foundry:AbilityGroup@0x88 ; AdvFoundry:AbilityGroup@0x90 ; StarForge:AbilityGroup@0x98 ; AdvStarForge:AbilityGroup@0xA0 ; EntitlementRarityEnumToColorTransformer:AssetReferenceT<EnumToColorKeyTransformer>@0xA8 ; EntitlementRarityEnumToColorTintTransformer:AssetReferenceT<EnumToColorKeyTransformer>@0xB0 ; PremadeDecks:Deck[]@0xB8 ; PremadeCosmetics:Cosmetics[]@0xC0 ; FatalityCosmeticSlot:IntKey<CosmeticSlot>@0xC8 ; ArmyColorCosmeticSlot:IntKey<CosmeticSlot>@0xCC ; HQSkinCosmeticSlot:IntKey<CosmeticSlot>@0xD0 ; ExpansionSkinCosmeticSlot:IntKey<CosmeticSlot>@0xD4 ; WorkerSkinCosmeticSlot:IntKey<CosmeticSlot>@0xD8 ; PortraitCosmeticSlot:IntKey<CosmeticSlot>@0xDC ; BannerCosmeticSlot:IntKey<CosmeticSlot>@0xE0 ; EmoteCosmeticSlot1:IntKey<CosmeticSlot>@0xE4 ; EmoteCosmeticSlot2:IntKey<CosmeticSlot>@0xE8 ; EmoteCosmeticSlot3:IntKey<CosmeticSlot>@0xEC ; EmoteCosmeticSlot4:IntKey<CosmeticSlot>@0xF0 ; SprayCosmeticSlot:IntKey<CosmeticSlot>@0xF4 ; EmoteCosmeticSlotLabelFilter:CosmeticSlotLabelFilter@0xF8 ; ProvingGrounds:ProvingGroundsDefinition@0x100 ; CurrentSeason:IntKey<SeasonSource>@0x108 ; UnitSlotClientConfig:UnitSlotClientConfigDefinition@0x110 ; UnitCounterClientConfig:UnitCounterClientConfig@0x118 ; DamageModifierDisplayConfig:DamageModifierDisplayConfig@0x120 ; AIName:LocalizedString@0x128 ; EnemyHQMarker:MapMarkerDef@0x130 ; ReconnectingClientConfig:ReconnectingClientConfig@0x138 ; RepresentativeRadius:float@0x140 ; RepresentativeAbilityRequirement:IntKey<Ability>[]@0x148 ; RepresentativeLabel:IntKey<PresentationLabel>@0x150 ; ContinuationRepresentativeLabel:IntKey<PresentationLabel>@0x154 ; StompFurthestThresholdSqrMag:int@0x158 ; UnitSFXLimitThreshold:int@0x15C ; UnitSFXMaxSoundEvents:int@0x160 ; UnitSFXLoopLimitThreshold:int@0x164 ; SpectatorPlaybackSettings:SpectatorPlaybackSettings@0x168 ; SpectatorCameraSettings:SpectatorCameraSettings@0x170 ; GameSystemSettings:GameSystemSettings@0x178 ; TailoredUxConfig:TailoredUXConfiguration@0x180 ; LoadingTooltips:LoadingTooltips@0x188 ; UIRender3DUnitConfig:Render3DUnitConfig@0x190 ; CBTOnlyEntitlements:IntKey<Entitlement>[]@0x198 ; RecommendedDecks:DeckRecommendationDefinition[]@0x1A0 |
| `GlobalConfig` | `Uncapped` | class | Configuration globale | GameLength:int@0x10 ; PregameCountdownLength:int@0x14 ; BalanceOfPowerLength:int@0x18 ; HQUnitType:IntKey<UnitType>@0x1C ; ExpansionBuiltUnitType:IntKey<UnitType>@0x20 ; ExpansionDormantEntityType:IntKey<UnitType>@0x24 ; WorkerEntityType:IntKey<UnitType>@0x28 ; IncludeInSelectAllArmy:LabelFilter@0x30 ; ImmobileFilter:LabelFilter@0x38 ; FlyingFilter:LabelFilter@0x40 ; DeckConfiguration:DeckConfiguration@0x48 ; PingCadenceRules:CadenceRules@0x50 ; PingAdditionalCadenceRules:CadenceRules@0x58 ; SprayCadenceRules:CadenceRules@0x60 ; EmoteCadenceRules:CadenceRules@0x68 ; MaxQueuedCommands:int@0x70 ; ActivationTime:float@0x74 ; SupplyCapacity:int@0x78 ; HideGameClock:bool@0x7C ; IsFtueMode:bool@0x7D ; AIAutoJoin:bool@0x7E ; ShowDynamicTutorial:bool@0x7F ; AllowDualResearch:bool@0x80 |
| `GlobalConfigDefinition` | `Uncapped` | class | Configuration globale | _deckConfiguration:DeckConfiguration@0x18 ; _workerUnitType:IntKey<UnitType>@0x20 ; _hqUnitType:IntKey<UnitType>@0x24 ; _expansionBuiltUnitType:IntKey<UnitType>@0x28 ; _expansionDormantUnitType:IntKey<UnitType>@0x2C ; _unitHitByAttackLabel:IntKey<PresentationLabel>@0x30 ; _delayedCommandTime:float@0x34 ; _pregameCountdownLength:int@0x38 ; _gameLength:int@0x3C ; _surrenderCooldownTime:int@0x40 ; _balanceOfPowerLength:int@0x44 ; _maxQueuedCommands:int@0x48 ; _suddenDeathRules:SuddenDeathRules[]@0x50 ; _pingCadenceRules:CadenceRules@0x58 ; _pingAdditionalCadenceRules:CadenceRules@0x60 ; _sprayCadenceRules:CadenceRules@0x68 ; _emoteCadenceRules:CadenceRules@0x70 ; _outOfCombat:GlobalOutOfCombat@0x78 ; _timeUntilOutOfCombat:float@0x80 ; _workerBuildTime:float@0x84 ; _hqHealthIncreasePerSupply:int@0x88 ; _supplyCapacity:int@0x8C ; _hqResourceBaseMultiplier:float@0x90 ; _primaryFundPerWorkerPerMinute:int@0x94 ; _secondaryFundPerWorkerPerMinute:int@0x98 ; _startingAmountPrimaryResource:int@0x9C ; _startingAmountSecondaryResource:int@0xA0 ; _maxEntityFollowDistance:float@0xA4 ; _minEntityAgroRange:float@0xA8 ; _stickyTargetForgetRange:float@0xAC ; _callForHelpDistance:float@0xB0 ; _fleeDistance:float@0xB4 ; _activationTime:float@0xB8 ; _idleTimeBeforeReturningToOrigin:float@0xBC ; _idleTimeAfterArrivalAcceptingDisplacement:float@0xC0 ; _visionLingerTime:float@0xC4 ; _inheritLabelsToLingerVision:bool@0xC8 ; _flyingHeight:float@0xCC ; _hqShockWaveRadius:float@0xD0 ; _hqShockWaveSpeed:float@0xD4 ; _hqShockWaveDelay:float@0xD8 ; _gameFilters:GameFilters@0xE0 ; _allowDualResearch:bool@0xE8 |
| `AISmokeTestTwoVsTwoArmyToProto` | `Uncapped` | class | Conversion protobuf | _clientGlobalConfig:ClientGlobalConfigDefinition@0x18 ; Deck:Deck[]@0x20 ; AIProfile:IntKey<AIProfile>[]@0x28 |
| `AbilityDefinitionToProto` | `Uncapped` | class | Conversion protobuf | — |
| `ArmyToProto` | `Uncapped` | class | Conversion protobuf | — |
| `BaseToProto` | `Uncapped` | class | Conversion protobuf | — |
| `DevGlobalConfigToProto` | `Uncapped` | class | Conversion protobuf | GameLengthOverride:int@0x18 ; StartingAmountPrimaryResource:int@0x1C ; StartingAmountSecondaryResource:int@0x20 |
| `FTUEArmyToProto` | `Uncapped` | class | Conversion protobuf | _clientGlobalConfig:ClientGlobalConfigDefinition@0x18 ; PlayerDeck:Deck@0x20 ; PlayerCosmetics:Cosmetics@0x28 ; EnemyPlayerName:LocalizedString@0x30 ; EnemyDeck:Deck@0x38 ; EnemyCosmetics:Cosmetics@0x40 |
| `FTUEGlobalConfigToProto` | `Uncapped` | class | Conversion protobuf | GameLengthOverride:int@0x18 ; StartingAmountPrimaryResource:int@0x1C ; StartingAmountSecondaryResource:int@0x20 ; SupplyCapacity:int@0x24 ; HqHealthIncreasePerSupply:int@0x28 ; WorkerBuildTime:int@0x2C ; CallForHelpDistance:int@0x30 ; MaxFollowDistance:int@0x34 |
| `FTUEInitialActionToProto` | `Uncapped` | class | Conversion protobuf | TotalFundTimeInMin:int@0x18 |
| `FTUEOneVsOneArmyToProto` | `Uncapped` | class | Conversion protobuf | _clientGlobalConfig:ClientGlobalConfigDefinition@0x18 ; Deck:Deck@0x20 ; AIName:LocalizedString@0x28 ; EnemyCosmetics:Cosmetics@0x30 ; EnemyDeck:Deck@0x38 ; EnemyAIProfile:IntKey<AIProfile>@0x40 |
| `GameDataConverter` | `Uncapped` | class | Conversion protobuf | GlobalConfigConverter:IToProtoConverter@0x18 ; AbilityConfigConverter:IToProtoConverter@0x20 ; ArmiesConverter:IToProtoConverter@0x28 ; InitialActionConverter:IToProtoConverter@0x30 |
| `GlobalConfigToProto` | `Uncapped` | class | Conversion protobuf | AiAutoJoin:bool@0x10 ; ShowDynamicTutorial:bool@0x11 ; AllowSkippingPregameCountdown:bool@0x12 ; Player0AlwaysWinBalanceOfPower:bool@0x13 |
| `InitialActionToProto` | `Uncapped` | class | Conversion protobuf | — |
| `OverrideToProto` | `Uncapped` | class | Conversion protobuf | _baseConverter:IToProtoConverter@0x0 |
| `UnitDamageTestToProto` | `Uncapped` | class | Conversion protobuf | AttackerHealthMultipler:float@0x10 |
| `EntityConfig` | `Uncapped` | class | Cœur EntityConfig | UnitType:IntKey<UnitType>@0x10 ; UnitRadius:float@0x14 ; SupplyCost:float@0x18 ; VisionRange:float@0x1C ; LeaderPriority:int@0x20 ; Selectable:bool@0x24 ; Targetable:bool@0x25 ; OverrideActivationTime:float@0x28 ; IsHQ:bool@0x2C ; IsBuiltExpansion:bool@0x2D ; IsWorker:bool@0x2E ; UnitPlacementRules:UnitPlacementRules@0x30 ; ResourceCost:ResourceCost@0x38 ; Prerequisite:Prerequisite@0x40 ; Charges:Charges@0x48 ; Attributes:GameAttribute[]@0x50 ; CastType:AbilityCastType@0x58 ; DeckSlotFlags:DeckSlotFlags@0x5C ; Labels:IntKey<EntityLabel>[]@0x60 ; <LabelSet>k__BackingField:IReadOnlySparseSet@0x68 ; FowPersistence:FoWPersistenceType@0x70 ; AttackConfig:AttackConfig@0x78 ; Abilities:AbilityConfig[]@0x80 ; <CreateUnitAbilityVisual>k__BackingField:IntKey<AbilityPresentationElement>@0x88 |
| `ABTestingBotConfigDefinition` | `Uncapped` | class | Définitions transverses | _postPGConfig:ABTestingPostPGBotConfig@0x18 ; _inPGConfig:ABTestingInPGBotConfig@0x20 |
| `AttackModifierDefinition` | `Uncapped` | class | Définitions transverses | _attackFilter:LabelFilter@0x18 ; _targetFilter:LabelFilter@0x20 ; _damageModifierType:AttributeModifierType@0x28 ; _damageModifierValue:float@0x2C |
| `BattlePassDefinition` | `Uncapped` | class | Définitions transverses | _freeBattlePass:IntKey<ProgressionItem>@0x10 ; _paidBattlePass:IntKey<ProgressionItem>@0x14 ; _paidBattlePassEntitlement:IntKey<Entitlement>@0x18 |
| `BattlePassProgressionDefinition` | `Uncapped` | class | Définitions transverses | — |
| `BundleDefinition` | `Uncapped` | class | Définitions transverses | _items:BundleItemDescriptor[]@0x10 |
| `CosmeticDefinition` | `Uncapped` | class | Définitions transverses | _localizedName:LocalizedString@0x18 ; _localizedDesc:LocalizedString@0x20 ; <ExplicitRarity>k__BackingField:RarityType@0x28 ; Label:IntKey<CosmeticSlotLabel>@0x2C ; _devName:string@0x30 ; Faction:IntKey<FactionType>@0x38 ; Metadata:ICosmeticItemMetadata[]@0x40 ; _cachedArmyColors:CosmeticArmyColors@0x48 ; InGamePreviewFOVOffset:float@0x50 ; EntitlementKey:IntKey<Entitlement>@0x54 |
| `DailyLoginRewardItemDefinition` | `Uncapped` | class | Définitions transverses | _edit:bool@0x10 ; _id:uint@0x14 ; _reward:Reward@0x18 |
| `DailyLoginRewardTrackDefinition` | `Uncapped` | class | Définitions transverses | _items:DailyLoginRewardItemDefinition[]@0x18 |
| `DailyQuestsDefinition` | `Uncapped` | class | Définitions transverses | _startTime:UncappedDateTime@0x10 ; _abQuestGroups:ABTestingGroupDailyQuestGroup@0x18 |
| `DailyQuestsManagementConfigDefinition` | `Uncapped` | class | Définitions transverses | _dailyQuests:DailyQuestsDefinition[]@0x18 |
| `DeckRecommendationDefinition` | `Uncapped` | class | Définitions transverses | DeckName:LocalizedString@0x10 ; Deck:Deck@0x18 ; PlayStyleTip:LocalizedString@0x20 ; Tips:DeckTip[]@0x28 |
| `EntitlementDefinition` | `Uncapped` | class | Définitions transverses | _devName:string@0x18 ; _hidden:bool@0x20 ; _rarity:RarityType@0x24 ; _price:SteamPrice@0x28 ; _itemType:EntitlementType@0x2C ; _generator:GeneratorDefinition@0x30 ; _bundle:BundleDefinition@0x38 ; _exchangeRules:ExchangeRules@0x40 |
| `FreeUnitRotationDefinition` | `Uncapped` | class | Définitions transverses | StartTime:UncappedDateTime@0x10 ; _coreUnits:IntKey<UnitType>[]@0x18 ; _foundryUnits:IntKey<UnitType>[]@0x20 ; _advancedFoundryUnits:IntKey<UnitType>[]@0x28 ; _starforgeUnits:IntKey<UnitType>[]@0x30 ; _advancedStarforgeUnits:IntKey<UnitType>[]@0x38 |
| `FreeUnitRotationManagementConfigDefinition` | `Uncapped` | class | Définitions transverses | _freeUnitRotations:FreeUnitRotationDefinition[]@0x18 |
| `KeyboardTranslationDefinition` | `Uncapped` | class | Définitions transverses | _keyDisplayNamePairs:KeyDisplayNamePair[]@0x18 |
| `MatchmakingRegionManagementConfigDefinition` | `Uncapped` | class | Définitions transverses | _matchmakingRegionMappings:MatchmakingRegionMapping[]@0x18 |
| `ProgressionDefinition` | `Uncapped` | class | Définitions transverses | _items:ProgressionRewardItemDefinition[]@0x18 |
| `ProgressionManagementConfigDefinition` | `Uncapped` | class | Définitions transverses | _provingGrounds:ProvingGroundsManagementConfig@0x18 ; _dailyLoginRewardsTrack:IntKey<DailyLoginRewardTrackItem>@0x20 ; _onboardingGraduationConditionsConfig:OnboardingGraduationConditionsConfig@0x28 ; _matchmakingQueueRewardConditions:MatchmakingQueueRewardConditions[]@0x30 ; _softCurrencyBundleSizes:SoftCurrencyGrantBundleSize[]@0x38 ; _seasonConfigDefinition:SeasonManagementConfigDefinition@0x40 ; _dailyQuestsManagementDefinition:DailyQuestsManagementConfigDefinition@0x48 |
| `ProgressionRewardItemDefinition` | `Uncapped` | class | Définitions transverses | _edit:bool@0x10 ; _id:uint@0x14 ; _reward:Reward@0x18 ; _criteria:ProgressionCriteria@0x20 |
| `QuestDefinition` | `Uncapped` | class | Définitions transverses | _validGameModes:GameMode[]@0x18 ; _queueType:GameMode@0x20 ; _rewards:List<Reward>@0x28 ; _criteria:ProgressionCriteria@0x30 |
| `RestrictedRegionManagementConfigDefinition` | `Uncapped` | class | Définitions transverses | _nameRestrictedRegions:Region[]@0x18 ; _nameRestrictedCountryCodes:String[]@0x20 ; _regionMappings:MatchmakingRegionMapping[]@0x28 ; _nameCategoryWeightsByCountryCode:PlayerNameCategoryWeightsByCountryCode[]@0x30 ; _nameCategoryDefaultWeights:PlayerNameCategoryWeight[]@0x38 ; _chineseNames:String[]@0x40 ; _koreanNames:String[]@0x48 ; _japaneseNames:String[]@0x50 ; _thaiNames:String[]@0x58 ; _englishNames:String[]@0x60 |
| `SeasonDefinition` | `Uncapped` | class | Définitions transverses | _battlePass:BattlePassDefinition@0x18 |
| `SeasonManagementConfigDefinition` | `Uncapped` | class | Définitions transverses | _currentSeason:IntKey<SeasonSource>@0x18 ; _weeklyQuestsManagementDefinition:WeeklyQuestsManagementConfigDefinition@0x20 |
| `ServiceDataConfigDefinition` | `Uncapped` | class | Définitions transverses | _serviceGeneralSettings:ServiceGeneralSettingsDefinition@0x18 ; _surveyManagement:SurveyManagementConfigDefinition@0x20 ; _progressionManagement:ProgressionManagementConfigDefinition@0x28 ; _freeUnitRotationManagement:FreeUnitRotationManagementConfigDefinition@0x30 ; _matchmakingRegionManagement:MatchmakingRegionManagementConfigDefinition@0x38 ; _aiManagement:AIManagementConfigDefinition@0x40 ; _socialLinkConfig:SocialLinkConfigDefinition@0x48 ; _restrictedRegionConfig:RestrictedRegionManagementConfigDefinition@0x50 |
| `ServiceGeneralSettingsDefinition` | `Uncapped` | class | Définitions transverses | ServiceEventTimeOffset:UncappedDateTime@0x10 |
| `SocialLinkConfigDefinition` | `Uncapped` | class | Définitions transverses | Items:SocialLinkRewardItemDefinition[]@0x18 |
| `SocialLinkRewardItemDefinition` | `Uncapped` | class | Définitions transverses | _edit:bool@0x10 ; Id:uint@0x14 ; Reward:Reward@0x18 |
| `SurveyConfigDefinition` | `Uncapped` | class | Définitions transverses | _surveyId:string@0x10 ; _surveyURL:string@0x18 ; _surveyNumber:SurveyNumber@0x20 |
| `SurveyEnvironmentConfigDefinition` | `Uncapped` | class | Définitions transverses | _survey1A:SurveyConfigDefinition@0x10 ; _survey1B:SurveyConfigDefinition@0x18 ; _survey2:SurveyConfigDefinition@0x20 ; _survey3:SurveyConfigDefinition@0x28 ; _gamesWonBeforeShowingFirstSurvey:ulong@0x30 ; _gamesWonBeforeShowingFirstSurveyRPB:ulong@0x38 ; _daysBeforeSurvey1BShown:long@0x40 ; _daysBetweenSurveys:long@0x48 |
| `SurveyManagementConfigDefinition` | `Uncapped` | class | Définitions transverses | _development:SurveyEnvironmentConfigDefinition@0x10 ; _production:SurveyEnvironmentConfigDefinition@0x18 |
| `WeeklyQuestsDefinition` | `Uncapped` | class | Définitions transverses | _edit:bool@0x10 ; _id:uint@0x14 ; _startTime:UncappedDateTime@0x18 ; _abQuestGroups:ABTestingGroupWeeklyQuestGroup@0x20 |
| `WeeklyQuestsManagementConfigDefinition` | `Uncapped` | class | Définitions transverses | _weeklyQuests:WeeklyQuestsDefinition[]@0x18 |
| `CosmeticSlotLabelFilter` | `Uncapped` | class | Filtres de labels | — |
| `EventCollectionLabelFilter` | `Uncapped` | class | Filtres de labels | — |
| `GenericLabelFilter` | `Uncapped` | class | Filtres de labels | RequiredLabels:IntKey<TElement>[]@0x0 ; ExcludedLabels:IntKey<TElement>[]@0x0 ; _requiredLabelSet:IReadOnlySparseSet@0x0 ; _excludedLabelSet:IReadOnlySparseSet@0x0 |
| `LabelFilter` | `Uncapped` | class | Filtres de labels | — |
| `LabelFilterPrereq` | `Uncapped` | class | Filtres de labels | LabelFilter:LabelFilter@0x10 ; PresentationLabelFilter:PresentationLabelFilter@0x18 |
| `PresentationLabelFilter` | `Uncapped` | class | Filtres de labels | — |
| `UnitTypeLabelFilter` | `Uncapped` | class | Filtres de labels | — |
| `IEntityConfigFieldValueCalculator` | `Uncapped` | interface | Interface | — |
| `IEntityConfigPredicate` | `Uncapped` | interface | Interface | — |
| `IEntityConfigRangeModifier` | `Uncapped` | interface | Interface | — |
| `IEntityConfigValueModifier` | `Uncapped` | interface | Interface | — |
| `IGenericLabelFilter` | `Uncapped` | interface | Interface | — |
| `IIntKey` | `Uncapped` | interface | Interface | — |
| `IIntTable` | `Uncapped` | interface | Interface | — |
| `IIntegerElement` | `Uncapped` | interface | Interface | — |
| `IToProtoConverter` | `Uncapped` | interface | Interface | — |
| `EntityConfig` | `GamePb` | class | Protobuf généré | _parser:MessageParser<EntityConfig>@0x0 ; _repeated_abilities_codec:FieldCodec<UInt32>@0x8 ; _repeated_attributes_codec:FieldCodec<EntityAttribute>@0x10 ; _repeated_labels_codec:FieldCodec<UInt32>@0x18 ; _repeated_upgrades_codec:FieldCodec<UnitUpgrade>@0x20 ; _repeated_hardpoints_codec:FieldCodec<Hardpoint>@0x28 ; _repeated_outOfCombatUpgrades_codec:FieldCodec<OutOfCombatUpgrade>@0x30 ; _unknownFields:UnknownFieldSet@0x10 ; entityType_:uint@0x18 ; unitRadius_:long@0x20 ; supplyCost_:long@0x28 ; turnSpeed_:long@0x30 ; visionRange_:long@0x38 ; abilities_:RepeatedField<UInt32>@0x40 ; attributes_:RepeatedField<EntityAttribute>@0x48 ; labels_:RepeatedField<UInt32>@0x50 ; upgrades_:RepeatedField<UnitUpgrade>@0x58 ; hardpoints_:RepeatedField<Hardpoint>@0x60 ; outOfCombatUpgrades_:RepeatedField<OutOfCombatUpgrade>@0x68 ; fowPersistence_:FoWPersistenceType@0x70 ; placementRadius_:long@0x78 ; overrideActivationTime_:long@0x80 ; resourceCost_:ResourceCost@0x88 ; prerequisite_:Prerequisite@0x90 ; charges_:Charges@0x98 ; validPlacementRadius_:long@0xA0 ; deckSlotFlags_:uint@0xA8 ; aimingTurnSpeed_:long@0xB0 ; aimingReturnDelay_:long@0xB8 ; leaderPriority_:long@0xC0 ; selectable_:bool@0xC8 ; targetable_:bool@0xC9 ; placementRandomRotation_:long@0xD0 ; attackConfig_:AttackConfig@0xD8 ; castType_:EntityCast@0xE0 ; placementNeedsVision_:bool@0xE4 ; useGridLockedPlacementRules_:bool@0xE5 |
| `GlobalConfig` | `GamePb` | class | Protobuf généré | _parser:MessageParser<GlobalConfig>@0x0 ; _repeated_suddenDeathRules_codec:FieldCodec<SuddenDeathRules>@0x8 ; _unknownFields:UnknownFieldSet@0x10 ; maxEntityFollowDistance_:long@0x18 ; minEntityAgroRange_:long@0x20 ; callForHelpDistance_:long@0x28 ; activationTime_:long@0x30 ; startingAmountPrimaryResource_:long@0x38 ; startingAmountSecondaryResource_:long@0x40 ; idleTimeBeforeReturningToOrigin_:long@0x48 ; idleTimeAfterArrivalAcceptingDisplacement_:long@0x50 ; visionLingerTime_:long@0x58 ; workerEntityType_:uint@0x60 ; workerBuildTime_:long@0x68 ; supplyCapacity_:long@0x70 ; expansionBuiltEntityType_:uint@0x78 ; expansionDormantEntityType_:uint@0x7C ; flyingHeight_:long@0x80 ; inheritLabelsToLingerVision_:bool@0x88 ; hqFundBaseMultiplier_:long@0x90 ; hqEntityType_:uint@0x98 ; timeUntilOutOfCombat_:long@0xA0 ; outOfCombat_:GlobalOutOfCombat@0xA8 ; fleeDistance_:long@0xB0 ; hqHealthIncreasePerSupply_:long@0xB8 ; gameLength_:long@0xC0 ; deckConfig_:DeckConfig@0xC8 ; balanceOfPowerLength_:long@0xD0 ; suddenDeathRules_:RepeatedField<SuddenDeathRules>@0xD8 ; gameStartShowDecksLength_:long@0xE0 ; gameStartShowDecks_:bool@0xE8 ; delayedCommandTime_:long@0xF0 ; surrenderCooldownTime_:long@0xF8 ; pingCadenceRules_:CadenceRules@0x100 ; gameFilters_:GameFilters@0x108 ; maxQueuedCommands_:int@0x110 ; allowSpawnCheat_:bool@0x114 ; allowBuildAnyArmyExpansion_:bool@0x115 ; hideGameClock_:bool@0x116 ; sprayCadenceRules_:CadenceRules@0x118 ; isFtueMode_:bool@0x120 ; allowResourcesCheat_:bool@0x121 ; aiAutoJoin_:bool@0x122 ; showDynamicTutorial_:bool@0x123 ; player0AlwaysWinBalanceOfPower_:bool@0x124 ; hqShockwaveRadius_:long@0x128 ; hqShockwaveSpeed_:long@0x130 ; hqShockwaveDelay_:long@0x138 ; stickyTargetForgetRange_:long@0x140 ; allowDualResearch_:bool@0x148 ; emoteCadenceRules_:CadenceRules@0x150 ; allowIssueAnyArmyCommand_:bool@0x158 ; pingAdditionalCadenceRules_:CadenceRules@0x160 |
| `LabelFilter` | `GamePb` | class | Protobuf généré | _parser:MessageParser<LabelFilter>@0x0 ; _repeated_requiredLabels_codec:FieldCodec<UInt32>@0x8 ; _repeated_undesirableLabels_codec:FieldCodec<UInt32>@0x10 ; _unknownFields:UnknownFieldSet@0x10 ; requiredLabels_:RepeatedField<UInt32>@0x18 ; undesirableLabels_:RepeatedField<UInt32>@0x20 |
| `EntityConfigPredicateElement` | `Uncapped` | class | Table de prédicats | Name:string@0x18 ; Predicate:IEntityConfigPredicate@0x20 |
| `EntityConfigPredicateTable` | `Uncapped` | class | Table de prédicats | — |
| `IntKey` | `Uncapped` | struct | Tables et clés | InvalidKey:IntKey<TElement>@0x0 ; CustomKey:IntKey<TElement>@0x0 ; _id:uint@0x0 |
| `IntKeyConsts` | `Uncapped` | class | Tables et clés | — |
| `IntKeyTypeSelectorAttribute` | `Uncapped` | class | Tables et clés | — |
| `IntKeyValueDropdownSourceAttribute` | `Uncapped` | class | Tables et clés | <DropdownValuesGetter>k__BackingField:string@0x10 |
| `IntTable` | `Uncapped` | class | Tables et clés | _fastLookUp:Dictionary<UInt32, TElement>@0x0 ; _elements:TElement[]@0x0 |
| `IntegerElement` | `Uncapped` | class | Tables et clés | _edit:bool@0x0 ; _id:uint@0x0 |
| `EntityConfigAlwaysFailsPredicate` | `Uncapped` | class | Valeurs et prédicats | — |
| `EntityConfigAttackDpsFieldValue` | `Uncapped` | class | Valeurs et prédicats | — |
| `EntityConfigAttackRangeFieldValue` | `Uncapped` | class | Valeurs et prédicats | — |
| `EntityConfigAttributeFieldValue` | `Uncapped` | class | Valeurs et prédicats | _attributeType:AttributeType@0x10 |
| `EntityConfigCanTargetLabelPredicate` | `Uncapped` | class | Valeurs et prédicats | _mustTargetLabels:IntKey<EntityLabel>[]@0x10 ; _cannotTargetLabels:IntKey<EntityLabel>[]@0x18 |
| `EntityConfigConditionalValueMultiplier` | `Uncapped` | class | Valeurs et prédicats | _condition:IEntityConfigPredicate@0x10 ; _multiply:float@0x18 |
| `EntityConfigDoesBonusDamageToLabelPredicate` | `Uncapped` | class | Valeurs et prédicats | _bonusDamageLabel:IntKey<EntityLabel>@0x10 |
| `EntityConfigDoesSplashDamagePredicate` | `Uncapped` | class | Valeurs et prédicats | — |
| `EntityConfigHasLabelPredicate` | `Uncapped` | class | Valeurs et prédicats | _passCriteria:PassCriteria@0x10 ; _labels:IntKey<EntityLabel>[]@0x18 |
| `EntityConfigOverrideUnitRange` | `Uncapped` | class | Valeurs et prédicats | _unitType:IntKey<UnitType>@0x10 ; _overrideRange:int@0x14 |
| `EntityConfigPerCostValueModifier` | `Uncapped` | class | Valeurs et prédicats | — |
| `EntityConfigPerSupplyValueModifier` | `Uncapped` | class | Valeurs et prédicats | — |

---

## 4. Groupes de service

| Groupe | Types | Fiche |
|---|---:|---|
| Cœur EntityConfig (runtime + proto) | 2 | [services/01_entityconfig_coeur.md](services/01_entityconfig_coeur.md) |
| Valeurs et prédicats (4 interfaces + 12 classes) | 16 | [services/02_valeurs_et_predicats.md](services/02_valeurs_et_predicats.md) |
| Table de prédicats | 2 | [services/03_predicate_table.md](services/03_predicate_table.md) |
| Tables et clés | 9 | [services/04_tables_et_cles.md](services/04_tables_et_cles.md) |
| Filtres de labels | 9 | [services/05_label_filters.md](services/05_label_filters.md) |
| Configuration globale | 4 | [services/06_global_config.md](services/06_global_config.md) |
| Conversion protobuf | 15 | [services/07_conversion_proto.md](services/07_conversion_proto.md) |
| Définitions transverses | 32 | [services/08_definitions_transverses.md](services/08_definitions_transverses.md) |
| **Total** | **89** | |

---

## 5. Points de repère (champs)

| Type | Champs clés | Offsets |
|---|---|---|
| `EntityConfig` (runtime) | `UnitType` / `UnitRadius` / `SupplyCost` / `VisionRange` / `LeaderPriority` / `Selectable` / `Targetable` / `UnitPlacementRules` / `ResourceCost` / `Prerequisite` / `Charges` / `Attributes` / `CastType` / `DeckSlotFlags` / `Labels` / `LabelSet` / `FowPersistence` / `AttackConfig` / `Abilities` | `0x10` / `0x14` / `0x18` / `0x1C` / `0x20` / `0x24` / `0x25` / `0x30` / `0x38` / `0x40` / `0x48` / `0x50` / `0x58` / `0x5C` / `0x60` / `0x68` / `0x70` / `0x78` / `0x80` |
| `GamePb.EntityConfig` | `entityType_` / `unitRadius_` / `supplyCost_` / `turnSpeed_` / `visionRange_` / `abilities_` / `attributes_` / `labels_` / `upgrades_` / `hardpoints_` / `outOfCombatUpgrades_` / `fowPersistence_` / `attackConfig_` | `0x18` / `0x20` / `0x28` / `0x30` / `0x38` / `0x40` / `0x48` / `0x50` / `0x58` / `0x60` / `0x68` / `0x70` / `0xD8` |
| `GamePb.GlobalConfig` | `gameLength_` / `supplyCapacity_` / `workerEntityType_` / `hqEntityType_` / `gameFilters_` | `0xC0` / `0x70` / `0x60` / `0x98` / `0x108` |
| `GlobalConfigDefinition` | `_gameLength` / `_supplyCapacity` / `_workerUnitType` / `_hqUnitType` / `_gameFilters` | `0x3C` / `0x8C` / `0x20` / `0x24` / `0xE0` |
| `GlobalConfig` (runtime) | `GameLength` / `SupplyCapacity` / `WorkerEntityType` / `HQUnitType` / `IncludeInSelectAllArmy` | `0x10` / `0x78` / `0x28` / `0x1C` / `0x30` |
| `IntegerElement` | `_edit` / `_id` | `0x10` / `0x14` |
| `IntKey` | `_id` | `0x0` |
| `IntTable` | `_fastLookUp` / `_elements` | `0x18` / `0x20` |
| `GenericLabelFilter` | `RequiredLabels` / `ExcludedLabels` / `_requiredLabelSet` / `_excludedLabelSet` | `0x0` (générique) |

---

## 6. Voir aussi

- [`09_modele_entityconfig.md`](09_modele_entityconfig.md)
- [`10_valeurs_calculees_et_predicats.md`](10_valeurs_calculees_et_predicats.md)
- [`11_tables_et_integer_element.md`](11_tables_et_integer_element.md)
- [`services/README.md`](services/README.md)