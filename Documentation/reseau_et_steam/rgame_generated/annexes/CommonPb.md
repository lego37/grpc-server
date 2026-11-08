# Annexe — namespace `CommonPb`

Généré le 2026-11-08 depuis l'inventaire C#. **Ne pas éditer.**

- Messages : **211**
- Énumérations : **35**
- Énumérations oneof : **2**
- Services : **0**
- Types d'infrastructure (gRPC) : **11**

## Messages

### `ABetterChoiceExperiment`

- **Fichier C#** : `CommonPb/ABetterChoiceExperiment.cs`
- **Descripteur** : `common_pb.proto` (package `common_pb`) — apparié par tags
- **Usage client** : interne / hors enveloppe consumer
- **Champs** : 3

| # | Champ C# | Nom proto | Type proto | Type C# | Label | oneof |
|---:|---|---|---|---|---|---|
| 1 | `Id` | `id` | `int64` | `long` | singulier | — |
| 2 | `ParameterName` | `parameter_name` | `string` | `string` | singulier | — |
| 3 | `ParameterValue` | `parameter_value` | `string` | `string` | singulier | — |

### `ABTestingBotConfig`

- **Fichier C#** : `CommonPb/ABTestingBotConfig.cs`
- **Descripteur** : aucun descripteur récupéré — noms proto dérivés du C# et marqués `†`
- **Usage client** : interne / hors enveloppe consumer
- **Champs** : 2

| # | Champ C# | Nom proto | Type proto | Type C# | Label | oneof |
|---:|---|---|---|---|---|---|
| 1 | `PostPgConfig` | `post_pg_config †` | `ABTestingPostPGBotConfig` | `ABTestingPostPGBotConfig` | singulier | — |
| 2 | `InPgConfig` | `in_pg_config †` | `ABTestingInPGBotConfig` | `ABTestingInPGBotConfig` | singulier | — |

### `ABTestingBotDifficultyAdjustment`

- **Fichier C#** : `CommonPb/ABTestingBotDifficultyAdjustment.cs`
- **Descripteur** : aucun descripteur récupéré — noms proto dérivés du C# et marqués `†`
- **Usage client** : interne / hors enveloppe consumer
- **Champs** : 5

| # | Champ C# | Nom proto | Type proto | Type C# | Label | oneof |
|---:|---|---|---|---|---|---|
| 1 | `WinThreshold` | `win_threshold †` | `int32` | `int` | singulier | — |
| 2 | `NumConsecutiveWins` | `num_consecutive_wins †` | `uint32` | `uint` | singulier | — |
| 3 | `WinAdjustmentValue` | `win_adjustment_value †` | `int32` | `int` | singulier | — |
| 4 | `NumConsecutiveLosses` | `num_consecutive_losses †` | `uint32` | `uint` | singulier | — |
| 5 | `LossAdjustmentValue` | `loss_adjustment_value †` | `int32` | `int` | singulier | — |

### `ABTestingBotDifficultyConfigGroup`

- **Fichier C#** : `CommonPb/ABTestingBotDifficultyConfigGroup.cs`
- **Descripteur** : aucun descripteur récupéré — noms proto dérivés du C# et marqués `†`
- **Usage client** : interne / hors enveloppe consumer
- **Champs** : 1

| # | Champ C# | Nom proto | Type proto | Type C# | Label | oneof |
|---:|---|---|---|---|---|---|
| 1 | `DifficultyAdjustmentsByGameMode` | `difficulty_adjustments_by_game_mode †` | `ABTestingPGBotDifficultyAdjustmentByGameMode` | `RepeatedField<ABTestingPGBotDifficultyAdjustmentByGameMode>` | répété | — |

### `ABTestingGroupProvingGrounds`

- **Fichier C#** : `CommonPb/ABTestingGroupProvingGrounds.cs`
- **Descripteur** : aucun descripteur récupéré — noms proto dérivés du C# et marqués `†`
- **Usage client** : interne / hors enveloppe consumer
- **Champs** : 1

| # | Champ C# | Nom proto | Type proto | Type C# | Label | oneof |
|---:|---|---|---|---|---|---|
| 1 | `ProgressionId` | `progression_id †` | `uint32` | `uint` | singulier | — |

### `ABTestingGroupQuestIds`

- **Fichier C#** : `CommonPb/ABTestingGroupQuestIds.cs`
- **Descripteur** : aucun descripteur récupéré — noms proto dérivés du C# et marqués `†`
- **Usage client** : interne / hors enveloppe consumer
- **Champs** : 1

| # | Champ C# | Nom proto | Type proto | Type C# | Label | oneof |
|---:|---|---|---|---|---|---|
| 1 | `QuestIds` | `quest_ids †` | `uint32` | `RepeatedField<UInt32>` | répété | — |

### `ABTestingInPGBotConfig`

- **Fichier C#** : `CommonPb/ABTestingInPGBotConfig.cs`
- **Descripteur** : aucun descripteur récupéré — noms proto dérivés du C# et marqués `†`
- **Usage client** : interne / hors enveloppe consumer
- **Champs** : 1

| # | Champ C# | Nom proto | Type proto | Type C# | Label | oneof |
|---:|---|---|---|---|---|---|
| 1 | `DifficultyConfigGroups` | `difficulty_config_groups †` | `ABTestingBotDifficultyConfigGroup` | `RepeatedField<ABTestingBotDifficultyConfigGroup>` | répété | — |

### `ABTestingLosingBotProbabilityValues`

- **Fichier C#** : `CommonPb/ABTestingLosingBotProbabilityValues.cs`
- **Descripteur** : aucun descripteur récupéré — noms proto dérivés du C# et marqués `†`
- **Usage client** : interne / hors enveloppe consumer
- **Champs** : 1

| # | Champ C# | Nom proto | Type proto | Type C# | Label | oneof |
|---:|---|---|---|---|---|---|
| 1 | `Values` | `values †` | `ABTestingProbabilityValue` | `RepeatedField<ABTestingProbabilityValue>` | répété | — |

### `ABTestingPGBotDifficultyAdjustmentByGameMode`

- **Fichier C#** : `CommonPb/ABTestingPGBotDifficultyAdjustmentByGameMode.cs`
- **Descripteur** : aucun descripteur récupéré — noms proto dérivés du C# et marqués `†`
- **Usage client** : interne / hors enveloppe consumer
- **Champs** : 2

| # | Champ C# | Nom proto | Type proto | Type C# | Label | oneof |
|---:|---|---|---|---|---|---|
| 1 | `GameMode` | `game_mode †` | `GameMode` | `GameMode` | singulier | — |
| 2 | `DifficultyAdjustments` | `difficulty_adjustments †` | `ABTestingBotDifficultyAdjustment` | `RepeatedField<ABTestingBotDifficultyAdjustment>` | répété | — |

### `ABTestingPostPGBotConfig`

- **Fichier C#** : `CommonPb/ABTestingPostPGBotConfig.cs`
- **Descripteur** : aucun descripteur récupéré — noms proto dérivés du C# et marqués `†`
- **Usage client** : interne / hors enveloppe consumer
- **Champs** : 1

| # | Champ C# | Nom proto | Type proto | Type C# | Label | oneof |
|---:|---|---|---|---|---|---|
| 1 | `LosingBotProbs` | `losing_bot_probs †` | `ABTestingLosingBotProbabilityValues` | `RepeatedField<ABTestingLosingBotProbabilityValues>` | répété | — |

### `ABTestingProbabilityValue`

- **Fichier C#** : `CommonPb/ABTestingProbabilityValue.cs`
- **Descripteur** : aucun descripteur récupéré — noms proto dérivés du C# et marqués `†`
- **Usage client** : interne / hors enveloppe consumer
- **Champs** : 3

| # | Champ C# | Nom proto | Type proto | Type C# | Label | oneof |
|---:|---|---|---|---|---|---|
| 1 | `Value` | `value †` | `double` | `double` | singulier | — |
| 2 | `MinRating` | `min_rating †` | `int32` | `int` | singulier | — |
| 3 | `MaxRating` | `max_rating †` | `int32` | `int` | singulier | — |

### `AccountData`

- **Fichier C#** : `CommonPb/AccountData.cs`
- **Descripteur** : `common_data_pb.proto` (package `common_pb`) — apparié par tags
- **Usage client** : interne / hors enveloppe consumer
- **Champs** : 5

| # | Champ C# | Nom proto | Type proto | Type C# | Label | oneof |
|---:|---|---|---|---|---|---|
| 1 | `FeatureFlags` | `feature_flags` | `uint64` | `ulong` | singulier | — |
| 2 | `GameHistory` | `game_history` | `common_pb.RecentGameHistory` | `RecentGameHistory` | singulier | — |
| 3 | `Ratings` | `ratings` | `common_pb.RatingsData` | `RatingsData` | singulier | — |
| 4 | `AiDifficultyLevel` | `ai_difficulty_level` | `int32` | `int` | singulier | — |
| 5 | `SurveysCompleted` | `surveys_completed` | `common_pb.SurveysCompleted` | `SurveysCompleted` | singulier | — |

### `AccountSocialLinkData`

- **Fichier C#** : `CommonPb/AccountSocialLinkData.cs`
- **Descripteur** : `common_social_link_server_pb.proto` (package `common_pb`) — apparié par tags
- **Usage client** : interne / hors enveloppe consumer
- **Champs** : 4

| # | Champ C# | Nom proto | Type proto | Type C# | Label | oneof |
|---:|---|---|---|---|---|---|
| 1 | `SocialLinkType` | `social_link_type` | `common_pb.SocialLinkTypeFlag` | `SocialLinkTypeFlag` | singulier | — |
| 2 | `LinkedAccountId` | `linked_account_id` | `string` | `string` | singulier | — |
| 3 | `AccessToken` | `access_token` | `string` | `string` | singulier | — |
| 4 | `RefreshToken` | `refresh_token` | `string` | `string` | singulier | — |

### `AICharacter`

- **Fichier C#** : `CommonPb/AICharacter.cs`
- **Descripteur** : aucun descripteur récupéré — noms proto dérivés du C# et marqués `†`
- **Usage client** : interne / hors enveloppe consumer
- **Champs** : 2

| # | Champ C# | Nom proto | Type proto | Type C# | Label | oneof |
|---:|---|---|---|---|---|---|
| 1 | `Id` | `id †` | `uint32` | `uint` | singulier | — |
| 2 | `CharacterDef` | `character_def †` | `AICharacterDefinition` | `AICharacterDefinition` | singulier | — |

### `AICharacterDefinition`

- **Fichier C#** : `CommonPb/AICharacterDefinition.cs`
- **Descripteur** : aucun descripteur récupéré — noms proto dérivés du C# et marqués `†`
- **Usage client** : interne / hors enveloppe consumer
- **Champs** : 3

| # | Champ C# | Nom proto | Type proto | Type C# | Label | oneof |
|---:|---|---|---|---|---|---|
| 1 | `NameLocKeyId` | `name_loc_key_id †` | `int64` | `long` | singulier | — |
| 2 | `Deck` | `deck †` | `Deck` | `Deck` | singulier | — |
| 3 | `Cosmetic` | `cosmetic †` | `AICosmetic` | `AICosmetic` | singulier | — |

### `AICheatModifier`

- **Fichier C#** : `CommonPb/AICheatModifier.cs`
- **Descripteur** : aucun descripteur récupéré — noms proto dérivés du C# et marqués `†`
- **Usage client** : interne / hors enveloppe consumer
- **Champs** : 3

| # | Champ C# | Nom proto | Type proto | Type C# | Label | oneof |
|---:|---|---|---|---|---|---|
| 1 | `ResourceMultiplier` | `resource_multiplier †` | `int64` | `long` | singulier | — |
| 2 | `ArmyDamageMultiplier` | `army_damage_multiplier †` | `int64` | `long` | singulier | — |
| 3 | `ArmyHealthMultiplier` | `army_health_multiplier †` | `int64` | `long` | singulier | — |

### `AICheatModifierByDifficultyLevel`

- **Fichier C#** : `CommonPb/AICheatModifierByDifficultyLevel.cs`
- **Descripteur** : aucun descripteur récupéré — noms proto dérivés du C# et marqués `†`
- **Usage client** : interne / hors enveloppe consumer
- **Champs** : 2

| # | Champ C# | Nom proto | Type proto | Type C# | Label | oneof |
|---:|---|---|---|---|---|---|
| 1 | `DifficultyLevel` | `difficulty_level †` | `int32` | `int` | singulier | — |
| 3 | `CheatModifier` | `cheat_modifier †` | `AICheatModifier` | `AICheatModifier` | singulier | — |

### `AICheatModifierByRating`

- **Fichier C#** : `CommonPb/AICheatModifierByRating.cs`
- **Descripteur** : aucun descripteur récupéré — noms proto dérivés du C# et marqués `†`
- **Usage client** : interne / hors enveloppe consumer
- **Champs** : 2

| # | Champ C# | Nom proto | Type proto | Type C# | Label | oneof |
|---:|---|---|---|---|---|---|
| 1 | `Rating` | `rating †` | `AIRating` | `AIRating` | singulier | — |
| 2 | `CheatModifier` | `cheat_modifier †` | `AICheatModifier` | `AICheatModifier` | singulier | — |

### `AIConfig`

- **Fichier C#** : `CommonPb/AIConfig.cs`
- **Descripteur** : aucun descripteur récupéré — noms proto dérivés du C# et marqués `†`
- **Usage client** : interne / hors enveloppe consumer
- **Champs** : 6

| # | Champ C# | Nom proto | Type proto | Type C# | Label | oneof |
|---:|---|---|---|---|---|---|
| 1 | `LosingAi` | `losing_ai †` | `bool` | `bool` | singulier | — |
| 2 | `AiProfileId` | `ai_profile_id †` | `uint32` | `uint` | singulier | — |
| 3 | `AiProfileRating` | `ai_profile_rating †` | `AIRating` | `AIRating` | singulier | — |
| 4 | `Decks` | `decks †` | `AIDeck` | `RepeatedField<AIDeck>` | répété | — |
| 5 | `CheatModifiersByRating` | `cheat_modifiers_by_rating †` | `AICheatModifierByRating` | `RepeatedField<AICheatModifierByRating>` | répété | — |
| 6 | `CheatModifiersByDifficultyLevel` | `cheat_modifiers_by_difficulty_level †` | `map<int32, AICheatModifier>` | `MapField<Int32, AICheatModifier>` | map | — |

### `AIConfigsByGameMode`

- **Fichier C#** : `CommonPb/AIConfigsByGameMode.cs`
- **Descripteur** : aucun descripteur récupéré — noms proto dérivés du C# et marqués `†`
- **Usage client** : interne / hors enveloppe consumer
- **Champs** : 4

| # | Champ C# | Nom proto | Type proto | Type C# | Label | oneof |
|---:|---|---|---|---|---|---|
| 1 | `GameMode` | `game_mode †` | `GameMode` | `GameMode` | singulier | — |
| 2 | `OpponentAiProfilesByWeight` | `opponent_ai_profiles_by_weight †` | `AIProfileByWeight` | `RepeatedField<AIProfileByWeight>` | répété | — |
| 3 | `TeammateAiProfilesByWeight` | `teammate_ai_profiles_by_weight †` | `AIProfileByWeight` | `RepeatedField<AIProfileByWeight>` | répété | — |
| 4 | `PgProfilesByWins` | `pg_profiles_by_wins †` | `map<uint32, AIConfig>` | `MapField<UInt32, AIConfig>` | map | — |

### `AICosmetic`

- **Fichier C#** : `CommonPb/AICosmetic.cs`
- **Descripteur** : aucun descripteur récupéré — noms proto dérivés du C# et marqués `†`
- **Usage client** : interne / hors enveloppe consumer
- **Champs** : 2

| # | Champ C# | Nom proto | Type proto | Type C# | Label | oneof |
|---:|---|---|---|---|---|---|
| 1 | `BannerId` | `banner_id †` | `uint32` | `uint` | singulier | — |
| 2 | `PortraitId` | `portrait_id †` | `uint32` | `uint` | singulier | — |

### `AICosmeticCollection`

- **Fichier C#** : `CommonPb/AICosmeticCollection.cs`
- **Descripteur** : aucun descripteur récupéré — noms proto dérivés du C# et marqués `†`
- **Usage client** : interne / hors enveloppe consumer
- **Champs** : 12

| # | Champ C# | Nom proto | Type proto | Type C# | Label | oneof |
|---:|---|---|---|---|---|---|
| 1 | `BannerIds` | `banner_ids †` | `uint32` | `RepeatedField<UInt32>` | répété | — |
| 2 | `PortraitIds` | `portrait_ids †` | `uint32` | `RepeatedField<UInt32>` | répété | — |
| 3 | `CoreSkinIds` | `core_skin_ids †` | `uint32` | `RepeatedField<UInt32>` | répété | — |
| 4 | `ArmyColorIds` | `army_color_ids †` | `uint32` | `RepeatedField<UInt32>` | répété | — |
| 5 | `ExpansionSkinIds` | `expansion_skin_ids †` | `uint32` | `RepeatedField<UInt32>` | répété | — |
| 6 | `WorkerSkinIds` | `worker_skin_ids †` | `uint32` | `RepeatedField<UInt32>` | répété | — |
| 7 | `FatalitySkinIds` | `fatality_skin_ids †` | `uint32` | `RepeatedField<UInt32>` | répété | — |
| 8 | `SprayIds` | `spray_ids †` | `uint32` | `RepeatedField<UInt32>` | répété | — |
| 9 | `EmoteIntroIds` | `emote_intro_ids †` | `uint32` | `RepeatedField<UInt32>` | répété | — |
| 10 | `EmoteLoseIds` | `emote_lose_ids †` | `uint32` | `RepeatedField<UInt32>` | répété | — |
| 11 | `EmoteWinIds` | `emote_win_ids †` | `uint32` | `RepeatedField<UInt32>` | répété | — |
| 12 | `EmoteWellPlayedIds` | `emote_well_played_ids †` | `uint32` | `RepeatedField<UInt32>` | répété | — |

### `AIDeck`

- **Fichier C#** : `CommonPb/AIDeck.cs`
- **Descripteur** : aucun descripteur récupéré — noms proto dérivés du C# et marqués `†`
- **Usage client** : interne / hors enveloppe consumer
- **Champs** : 2

| # | Champ C# | Nom proto | Type proto | Type C# | Label | oneof |
|---:|---|---|---|---|---|---|
| 1 | `Deck` | `deck †` | `Deck` | `Deck` | singulier | — |
| 2 | `CharacterPresetId` | `character_preset_id †` | `uint32` | `uint` | singulier | — |

### `AIManagementConfig`

- **Fichier C#** : `CommonPb/AIManagementConfig.cs`
- **Descripteur** : aucun descripteur récupéré — noms proto dérivés du C# et marqués `†`
- **Usage client** : interne / hors enveloppe consumer
- **Champs** : 5

| # | Champ C# | Nom proto | Type proto | Type C# | Label | oneof |
|---:|---|---|---|---|---|---|
| 1 | `ConfigsByGameMode` | `configs_by_game_mode †` | `AIConfigsByGameMode` | `RepeatedField<AIConfigsByGameMode>` | répété | — |
| 2 | `NameConfig` | `name_config †` | `AIPlayerNameConfig` | `AIPlayerNameConfig` | singulier | — |
| 3 | `CharacterPresets` | `character_presets †` | `AICharacter` | `RepeatedField<AICharacter>` | répété | — |
| 4 | `RandomizeCosmeticOptions` | `randomize_cosmetic_options †` | `AICosmeticCollection` | `AICosmeticCollection` | singulier | — |
| 6 | `AbTestBotConfig` | `ab_test_bot_config †` | `ABTestingBotConfig` | `ABTestingBotConfig` | singulier | — |

### `AIPlayerInfo`

- **Fichier C#** : `CommonPb/AIPlayerInfo.cs`
- **Descripteur** : `common_data_pb.proto` (package `common_pb`) — apparié par tags
- **Usage client** : interne / hors enveloppe consumer
- **Champs** : 6

| # | Champ C# | Nom proto | Type proto | Type C# | Label | oneof |
|---:|---|---|---|---|---|---|
| 1 | `AiProfileId` | `ai_profile_id` | `uint32` | `uint` | singulier | — |
| 2 | `IsLosingAi` | `is_losing_ai` | `bool` | `bool` | singulier | — |
| 3 | `AiReason` | `ai_reason` | `int32` | `int` | singulier | — |
| 4 | `AiMmr` | `ai_mmr` | `double` | `double` | singulier | — |
| 5 | `AiVariance` | `ai_variance` | `double` | `double` | singulier | — |
| 6 | `AiCheatModifier` | `ai_cheat_modifier` | `common_pb.AICheatModifier` | `AICheatModifier` | singulier | — |

### `AIPlayerMatchmakingContext`

- **Fichier C#** : `CommonPb/AIPlayerMatchmakingContext.cs`
- **Descripteur** : `common_matchmaking_pb.proto` (package `common_pb`) — apparié par tags
- **Usage client** : interne / hors enveloppe consumer
- **Champs** : 2

| # | Champ C# | Nom proto | Type proto | Type C# | Label | oneof |
|---:|---|---|---|---|---|---|
| 1 | `AiPlayerGameHandle` | `ai_player_game_handle` | `common_pb.PlayerGameHandle` | `PlayerGameHandle` | singulier | — |
| 2 | `AiPlayerInfo` | `ai_player_info` | `common_pb.AIPlayerInfo` | `AIPlayerInfo` | singulier | — |

### `AIPlayerNameConfig`

- **Fichier C#** : `CommonPb/AIPlayerNameConfig.cs`
- **Descripteur** : aucun descripteur récupéré — noms proto dérivés du C# et marqués `†`
- **Usage client** : interne / hors enveloppe consumer
- **Champs** : 2

| # | Champ C# | Nom proto | Type proto | Type C# | Label | oneof |
|---:|---|---|---|---|---|---|
| 1 | `AiNames` | `ai_names †` | `PlayerName` | `RepeatedField<PlayerName>` | répété | — |
| 2 | `CategoryWeights` | `category_weights †` | `PlayerNameCategoryWeightsByRegion` | `RepeatedField<PlayerNameCategoryWeightsByRegion>` | répété | — |

### `AIProfileByWeight`

- **Fichier C#** : `CommonPb/AIProfileByWeight.cs`
- **Descripteur** : aucun descripteur récupéré — noms proto dérivés du C# et marqués `†`
- **Usage client** : interne / hors enveloppe consumer
- **Champs** : 2

| # | Champ C# | Nom proto | Type proto | Type C# | Label | oneof |
|---:|---|---|---|---|---|---|
| 1 | `AiProfile` | `ai_profile †` | `AIConfig` | `AIConfig` | singulier | — |
| 2 | `Weight` | `weight †` | `uint32` | `uint` | singulier | — |

### `AIRating`

- **Fichier C#** : `CommonPb/AIRating.cs`
- **Descripteur** : aucun descripteur récupéré — noms proto dérivés du C# et marqués `†`
- **Usage client** : interne / hors enveloppe consumer
- **Champs** : 2

| # | Champ C# | Nom proto | Type proto | Type C# | Label | oneof |
|---:|---|---|---|---|---|---|
| 1 | `Mmr` | `mmr †` | `double` | `double` | singulier | — |
| 2 | `Variance` | `variance †` | `double` | `double` | singulier | — |

### `AIS_EnabledConf`

- **Fichier C#** : `CommonPb/AIS_EnabledConf.cs`
- **Descripteur** : `common_data_pb.proto` (package `common_pb`) — apparié par tags
- **Usage client** : interne / hors enveloppe consumer
- **Champs** : 4

| # | Champ C# | Nom proto | Type proto | Type C# | Label | oneof |
|---:|---|---|---|---|---|---|
| 1 | `TimeLimit` | `time_limit` | `bool` | `bool` | singulier | — |
| 2 | `PayLimit` | `pay_limit` | `bool` | `bool` | singulier | — |
| 3 | `TrackingReport` | `tracking_report` | `bool` | `bool` | singulier | — |
| 4 | `SocialAuthZ` | `social_auth_z` | `bool` | `bool` | singulier | — |

### `AIS_GameTrackingReport`

- **Fichier C#** : `CommonPb/AIS_GameTrackingReport.cs`
- **Descripteur** : `common_data_pb.proto` (package `common_pb`) — apparié par tags
- **Usage client** : interne / hors enveloppe consumer
- **Champs** : 4

| # | Champ C# | Nom proto | Type proto | Type C# | Label | oneof |
|---:|---|---|---|---|---|---|
| 1 | `TotalPlaySeconds` | `total_play_seconds` | `int64` | `long` | singulier | — |
| 2 | `TotalRecharge` | `total_recharge` | `int64` | `long` | singulier | — |
| 3 | `StartTime` | `start_time` | `int64` | `long` | singulier | — |
| 4 | `EndTime` | `end_time` | `int64` | `long` | singulier | — |

### `AIS_Instructions`

- **Fichier C#** : `CommonPb/AIS_Instructions.cs`
- **Descripteur** : `common_data_pb.proto` (package `common_pb`) — apparié par tags
- **Usage client** : interne / hors enveloppe consumer
- **Champs** : 3

| # | Champ C# | Nom proto | Type proto | Type C# | Label | oneof |
|---:|---|---|---|---|---|---|
| 1 | `Type` | `type` | `common_pb.AIS_FactType` | `AIS_FactType` | singulier | — |
| 2 | `Url` | `url` | `string` | `string` | singulier | — |
| 3 | `Modal` | `modal` | `bool` | `bool` | singulier | — |

### `Alliance`

- **Fichier C#** : `CommonPb/Alliance.cs`
- **Descripteur** : `common_game_pb.proto` (package `common_pb`) — apparié par tags
- **Usage client** : interne / hors enveloppe consumer
- **Champs** : 2

| # | Champ C# | Nom proto | Type proto | Type C# | Label | oneof |
|---:|---|---|---|---|---|---|
| 1 | `AllianceId` | `alliance_id` | `uint32` | `uint` | singulier | — |
| 2 | `ArmyIds` | `army_ids` | `uint32` | `RepeatedField<UInt32>` | répété | — |

### `AnalyticsPlayerEmote`

- **Fichier C#** : `CommonPb/AnalyticsPlayerEmote.cs`
- **Descripteur** : `common_data_pb.proto` (package `common_pb`) — apparié par tags
- **Usage client** : interne / hors enveloppe consumer
- **Champs** : 2

| # | Champ C# | Nom proto | Type proto | Type C# | Label | oneof |
|---:|---|---|---|---|---|---|
| 1 | `IId` | `i_id` | `uint32` | `uint` | singulier | — |
| 2 | `ATime` | `a_time` | `int64` | `RepeatedField<Int64>` | répété | — |

### `AnalyticsPlayerIntelligenceBarAction`

- **Fichier C#** : `CommonPb/AnalyticsPlayerIntelligenceBarAction.cs`
- **Descripteur** : `common_data_pb.proto` (package `common_pb`) — apparié par tags
- **Usage client** : interne / hors enveloppe consumer
- **Champs** : 2

| # | Champ C# | Nom proto | Type proto | Type C# | Label | oneof |
|---:|---|---|---|---|---|---|
| 1 | `IActionType` | `i_action_type` | `common_pb.IntelligenceBarAction` | `IntelligenceBarAction` | singulier | — |
| 2 | `ATime` | `a_time` | `int64` | `RepeatedField<Int64>` | répété | — |

### `AnalyticsPlayerPing`

- **Fichier C#** : `CommonPb/AnalyticsPlayerPing.cs`
- **Descripteur** : `common_data_pb.proto` (package `common_pb`) — apparié par tags
- **Usage client** : interne / hors enveloppe consumer
- **Champs** : 2

| # | Champ C# | Nom proto | Type proto | Type C# | Label | oneof |
|---:|---|---|---|---|---|---|
| 1 | `IType` | `i_type` | `uint32` | `uint` | singulier | — |
| 2 | `ATime` | `a_time` | `int64` | `RepeatedField<Int64>` | répété | — |

### `AnalyticsPlayerSpray`

- **Fichier C#** : `CommonPb/AnalyticsPlayerSpray.cs`
- **Descripteur** : `common_data_pb.proto` (package `common_pb`) — apparié par tags
- **Usage client** : interne / hors enveloppe consumer
- **Champs** : 2

| # | Champ C# | Nom proto | Type proto | Type C# | Label | oneof |
|---:|---|---|---|---|---|---|
| 1 | `IId` | `i_id` | `uint32` | `uint` | singulier | — |
| 2 | `ATime` | `a_time` | `int64` | `RepeatedField<Int64>` | répété | — |

### `AnalyticsUIActions`

- **Fichier C#** : `CommonPb/AnalyticsUIActions.cs`
- **Descripteur** : `common_data_pb.proto` (package `common_pb`) — apparié par tags
- **Usage client** : interne / hors enveloppe consumer
- **Champs** : 4

| # | Champ C# | Nom proto | Type proto | Type C# | Label | oneof |
|---:|---|---|---|---|---|---|
| 1 | `JPings` | `j_pings` | `common_pb.AnalyticsPlayerPing` | `RepeatedField<AnalyticsPlayerPing>` | répété | — |
| 2 | `JSprays` | `j_sprays` | `common_pb.AnalyticsPlayerSpray` | `RepeatedField<AnalyticsPlayerSpray>` | répété | — |
| 3 | `JEmotes` | `j_emotes` | `common_pb.AnalyticsPlayerEmote` | `RepeatedField<AnalyticsPlayerEmote>` | répété | — |
| 4 | `JIntelBarActions` | `j_intel_bar_actions` | `common_pb.AnalyticsPlayerIntelligenceBarAction` | `RepeatedField<AnalyticsPlayerIntelligenceBarAction>` | répété | — |

### `AppRequestInfo`

- **Fichier C#** : `CommonPb/AppRequestInfo.cs`
- **Descripteur** : `common_pb.proto` (package `common_pb`) — apparié par tags
- **Usage client** : interne / hors enveloppe consumer
- **Champs** : 3

| # | Champ C# | Nom proto | Type proto | Type C# | Label | oneof |
|---:|---|---|---|---|---|---|
| 1 | `AppName` | `app_name` | `string` | `string` | singulier | — |
| 2 | `AppNamespace` | `app_namespace` | `string` | `string` | singulier | — |
| 3 | `AppIp` | `app_ip` | `string` | `string` | singulier | — |

### `ArmyGameAnalyticsTracker`

- **Fichier C#** : `CommonPb/ArmyGameAnalyticsTracker.cs`
- **Descripteur** : `common_data_pb.proto` (package `common_pb`) — apparié par tags
- **Usage client** : interne / hors enveloppe consumer
- **Champs** : 1

| # | Champ C# | Nom proto | Type proto | Type C# | Label | oneof |
|---:|---|---|---|---|---|---|
| 1 | `Stats` | `stats` | `common_pb.GameAnalyticsStatSource` | `RepeatedField<GameAnalyticsStatSource>` | répété | — |

### `ArmyStatTracker`

- **Fichier C#** : `CommonPb/ArmyStatTracker.cs`
- **Descripteur** : `common_data_pb.proto` (package `common_pb`) — apparié par tags
- **Usage client** : interne / hors enveloppe consumer
- **Champs** : 1

| # | Champ C# | Nom proto | Type proto | Type C# | Label | oneof |
|---:|---|---|---|---|---|---|
| 1 | `Stats` | `stats` | `common_pb.StatSource` | `RepeatedField<StatSource>` | répété | — |

### `ArmyTimestamps`

- **Fichier C#** : `CommonPb/ArmyTimestamps.cs`
- **Descripteur** : `common_data_pb.proto` (package `common_pb`) — apparié par tags
- **Usage client** : interne / hors enveloppe consumer
- **Champs** : 3

| # | Champ C# | Nom proto | Type proto | Type C# | Label | oneof |
|---:|---|---|---|---|---|---|
| 1 | `ExpansionTimestamps` | `expansion_timestamps` | `common_pb.ExpansionTimestamp` | `RepeatedField<ExpansionTimestamp>` | répété | — |
| 2 | `TechTimestamps` | `tech_timestamps` | `common_pb.TechTimestamp` | `RepeatedField<TechTimestamp>` | répété | — |
| 3 | `DestroyedExpansionTimestamps` | `destroyed_expansion_timestamps` | `common_pb.ExpansionTimestamp` | `RepeatedField<ExpansionTimestamp>` | répété | — |

### `BattlePassConfig`

- **Fichier C#** : `CommonPb/BattlePassConfig.cs`
- **Descripteur** : aucun descripteur récupéré — noms proto dérivés du C# et marqués `†`
- **Usage client** : interne / hors enveloppe consumer
- **Champs** : 3

| # | Champ C# | Nom proto | Type proto | Type C# | Label | oneof |
|---:|---|---|---|---|---|---|
| 1 | `BattlePassFreeProgressionId` | `battle_pass_free_progression_id †` | `uint32` | `uint` | singulier | — |
| 2 | `BattlePassPaidProgressionId` | `battle_pass_paid_progression_id †` | `uint32` | `uint` | singulier | — |
| 3 | `BattlePassEntitlementId` | `battle_pass_entitlement_id †` | `uint32` | `uint` | singulier | — |

### `BattlePassRuntimeState`

- **Fichier C#** : `CommonPb/BattlePassRuntimeState.cs`
- **Descripteur** : `common_reward_pb.proto` (package `common_pb`) — apparié par tags
- **Usage client** : interne / hors enveloppe consumer
- **Champs** : 3

| # | Champ C# | Nom proto | Type proto | Type C# | Label | oneof |
|---:|---|---|---|---|---|---|
| 1 | `BattlePassFree` | `battle_pass_free` | `common_pb.ProgressionRuntimeState` | `ProgressionRuntimeState` | singulier | — |
| 2 | `BattlePassPaid` | `battle_pass_paid` | `common_pb.ProgressionRuntimeState` | `ProgressionRuntimeState` | singulier | — |
| 3 | `BattlePassEntitlementId` | `battle_pass_entitlement_id` | `uint32` | `uint` | singulier | — |

### `BattlePassState`

- **Fichier C#** : `CommonPb/BattlePassState.cs`
- **Descripteur** : `common_reward_pb.proto` (package `common_pb`) — apparié par tags
- **Usage client** : interne / hors enveloppe consumer
- **Champs** : 2

| # | Champ C# | Nom proto | Type proto | Type C# | Label | oneof |
|---:|---|---|---|---|---|---|
| 1 | `BattlePassFree` | `battle_pass_free` | `common_pb.ProgressionState` | `ProgressionState` | singulier | — |
| 2 | `BattlePassPaid` | `battle_pass_paid` | `common_pb.ProgressionState` | `ProgressionState` | singulier | — |

### `BICommonFields`

- **Fichier C#** : `CommonPb/BICommonFields.cs`
- **Descripteur** : `common_data_pb.proto` (package `common_pb`) — apparié par tags
- **Usage client** : interne / hors enveloppe consumer
- **Champs** : 10

| # | Champ C# | Nom proto | Type proto | Type C# | Label | oneof |
|---:|---|---|---|---|---|---|
| 1 | `NSteamId` | `n_steam_id` | `uint64` | `ulong` | singulier | — |
| 2 | `IRegion` | `i_region` | `common_pb.Region` | `Region` | singulier | — |
| 3 | `SClientBuildId` | `s_client_build_id` | `string` | `string` | singulier | — |
| 4 | `SServerBuildId` | `s_server_build_id` | `string` | `string` | singulier | — |
| 5 | `SDeviceId` | `s_device_id` | `string` | `string` | singulier | — |
| 6 | `SDeviceModel` | `s_device_model` | `string` | `string` | singulier | — |
| 7 | `SCountry` | `s_country` | `string` | `string` | singulier | — |
| 8 | `SSteamCountry` | `s_steam_country` | `string` | `string` | singulier | — |
| 9 | `SLanguage` | `s_language` | `string` | `string` | singulier | — |
| 10 | `SSessionId` | `s_session_id` | `string` | `string` | singulier | — |

### `ClientConfig`

- **Fichier C#** : `CommonPb/ClientConfig.cs`
- **Descripteur** : `common_pb.proto` (package `common_pb`) — apparié par tags
- **Usage client** : interne / hors enveloppe consumer
- **Champs** : 7

| # | Champ C# | Nom proto | Type proto | Type C# | Label | oneof |
|---:|---|---|---|---|---|---|
| 1 | `FrontApiVersion` | `front_api_version` | `common_pb.VersionConfig` | `VersionConfig` | singulier | — |
| 2 | `GameApiVersion` | `game_api_version` | `common_pb.VersionConfig` | `VersionConfig` | singulier | — |
| 3 | `ClientBuild` | `client_build` | `common_pb.VersionBuild` | `VersionBuild` | singulier | — |
| 4 | `DllProfile` | `dll_profile` | `common_pb.DllProfile` | `DllProfile` | singulier | — |
| 5 | `DeviceProfile` | `device_profile` | `common_pb.DeviceProfile` | `DeviceProfile` | singulier | — |
| 6 | `Locale` | `locale` | `string` | `string` | singulier | — |
| 7 | `UnifiedBuildVersion` | `unified_build_version` | `common_pb.VersionConfig` | `VersionConfig` | singulier | — |

### `ClientStatTracker`

- **Fichier C#** : `CommonPb/ClientStatTracker.cs`
- **Descripteur** : `common_data_pb.proto` (package `common_pb`) — apparié par tags
- **Usage client** : interne / hors enveloppe consumer
- **Champs** : 3

| # | Champ C# | Nom proto | Type proto | Type C# | Label | oneof |
|---:|---|---|---|---|---|---|
| 1 | `AvgRttMs` | `avg_rtt_ms` | `uint32` | `uint` | singulier | — |
| 2 | `AvgFps` | `avg_fps` | `uint32` | `uint` | singulier | — |
| 3 | `UiActions` | `ui_actions` | `common_pb.AnalyticsUIActions` | `AnalyticsUIActions` | singulier | — |

### `ConnectedHandshakeNotification`

- **Fichier C#** : `CommonPb/ConnectedHandshakeNotification.cs`
- **Descripteur** : `common_server_pb.proto` (package `common_pb`) — apparié par tags
- **Usage client** : interne / hors enveloppe consumer
- **Champs** : 1

| # | Champ C# | Nom proto | Type proto | Type C# | Label | oneof |
|---:|---|---|---|---|---|---|
| 1 | `ServiceHandle` | `service_handle` | `common_pb.ServiceHandle` | `ServiceHandle` | singulier | — |

### `Cosmetic`

- **Fichier C#** : `CommonPb/Cosmetic.cs`
- **Descripteur** : `common_pb.proto` (package `common_pb`) — apparié par tags
- **Usage client** : interne / hors enveloppe consumer
- **Champs** : 1

| # | Champ C# | Nom proto | Type proto | Type C# | Label | oneof |
|---:|---|---|---|---|---|---|
| 1 | `Id` | `id` | `int32` | `int` | singulier | — |

### `CosmeticLoadout`

- **Fichier C#** : `CommonPb/CosmeticLoadout.cs`
- **Descripteur** : `common_data_pb.proto` (package `common_pb`) — apparié par tags
- **Usage client** : interne / hors enveloppe consumer
- **Champs** : 12

| # | Champ C# | Nom proto | Type proto | Type C# | Label | oneof |
|---:|---|---|---|---|---|---|
| 1 | `Fatality` | `fatality` | `common_pb.Cosmetic` | `Cosmetic` | singulier | — |
| 2 | `ArmyColor` | `army_color` | `common_pb.Cosmetic` | `Cosmetic` | singulier | — |
| 3 | `HqSkin` | `hq_skin` | `common_pb.Cosmetic` | `Cosmetic` | singulier | — |
| 4 | `ExpansionSkin` | `expansion_skin` | `common_pb.Cosmetic` | `Cosmetic` | singulier | — |
| 5 | `WorkerSkin` | `worker_skin` | `common_pb.Cosmetic` | `Cosmetic` | singulier | — |
| 6 | `Portrait` | `portrait` | `common_pb.Cosmetic` | `Cosmetic` | singulier | — |
| 7 | `Banner` | `banner` | `common_pb.Cosmetic` | `Cosmetic` | singulier | — |
| 8 | `Emote1` | `emote_1` | `common_pb.Cosmetic` | `Cosmetic` | singulier | — |
| 9 | `Emote2` | `emote_2` | `common_pb.Cosmetic` | `Cosmetic` | singulier | — |
| 10 | `Emote3` | `emote_3` | `common_pb.Cosmetic` | `Cosmetic` | singulier | — |
| 11 | `Emote4` | `emote_4` | `common_pb.Cosmetic` | `Cosmetic` | singulier | — |
| 12 | `Spray` | `spray` | `common_pb.Cosmetic` | `Cosmetic` | singulier | — |

### `Country`

- **Fichier C#** : `CommonPb/Country.cs`
- **Descripteur** : `common_pb.proto` (package `common_pb`) — apparié par tags
- **Usage client** : interne / hors enveloppe consumer
- **Champs** : 1

| # | Champ C# | Nom proto | Type proto | Type C# | Label | oneof |
|---:|---|---|---|---|---|---|
| 1 | `CountryCode` | `country_code` | `string` | `string` | singulier | — |

### `Criterion`

- **Fichier C#** : `CommonPb/Criterion.cs`
- **Descripteur** : `common_reward_pb.proto` (package `common_pb`) — apparié par tags
- **Usage client** : interne / hors enveloppe consumer
- **Champs** : 3

| # | Champ C# | Nom proto | Type proto | Type C# | Label | oneof |
|---:|---|---|---|---|---|---|
| 1 | `Stat` | `stat` | `common_pb.CriterionStat` | `CriterionStat` | singulier | — |
| 2 | `Operator` | `operator` | `common_pb.CriterionOperator` | `CriterionOperator` | singulier | — |
| 3 | `Value` | `value` | `uint64` | `ulong` | singulier | — |

### `CriterionStat`

- **Fichier C#** : `CommonPb/CriterionStat.cs`
- **Descripteur** : `common_reward_pb.proto` (package `common_pb`) — apparié par tags
- **Usage client** : interne / hors enveloppe consumer
- **Champs** : 1

| # | Champ C# | Nom proto | Type proto | Type C# | Label | oneof |
|---:|---|---|---|---|---|---|
| 1 | `StatType` | `stat_type` | `common_pb.CriterionStatType` | `CriterionStatType` | singulier | — |

### `CurrentDeckRequest`

- **Fichier C#** : `CommonPb/CurrentDeckRequest.cs`
- **Descripteur** : `common_matchmaking_pb.proto` (package `common_pb`) — apparié par tags
- **Usage client** : interne / hors enveloppe consumer
- **Champs** : 1

| # | Champ C# | Nom proto | Type proto | Type C# | Label | oneof |
|---:|---|---|---|---|---|---|
| 1 | `PlayerHandle` | `player_handle` | `common_pb.PlayerHandle` | `PlayerHandle` | singulier | — |

### `CurrentDeckResponse`

- **Fichier C#** : `CommonPb/CurrentDeckResponse.cs`
- **Descripteur** : `common_matchmaking_pb.proto` (package `common_pb`) — apparié par tags
- **Usage client** : interne / hors enveloppe consumer
- **Champs** : 4

| # | Champ C# | Nom proto | Type proto | Type C# | Label | oneof |
|---:|---|---|---|---|---|---|
| 1 | `PlayerHandle` | `player_handle` | `common_pb.PlayerHandle` | `PlayerHandle` | singulier | — |
| 2 | `PlayerDeck` | `player_deck` | `common_pb.Deck` | `Deck` | singulier | — |
| 3 | `BannerId` | `banner_id` | `uint32` | `uint` | singulier | — |
| 4 | `PortraitId` | `portrait_id` | `uint32` | `uint` | singulier | — |

### `DailyLoginReward`

- **Fichier C#** : `CommonPb/DailyLoginReward.cs`
- **Descripteur** : `common_data_pb.proto` (package `common_pb`) — apparié par tags
- **Usage client** : interne / hors enveloppe consumer
- **Champs** : 2

| # | Champ C# | Nom proto | Type proto | Type C# | Label | oneof |
|---:|---|---|---|---|---|---|
| 1 | `Key` | `key` | `common_pb.DailyLoginRewardTrackKey` | `DailyLoginRewardTrackKey` | singulier | — |
| 2 | `RewardState` | `reward_state` | `common_pb.DailyLoginRewardItemState` | `DailyLoginRewardItemState` | singulier | — |

### `DailyLoginRewardItemConfig`

- **Fichier C#** : `CommonPb/DailyLoginRewardItemConfig.cs`
- **Descripteur** : `common_reward_pb.proto` (package `common_pb`) — apparié par tags
- **Usage client** : interne / hors enveloppe consumer
- **Champs** : 2

| # | Champ C# | Nom proto | Type proto | Type C# | Label | oneof |
|---:|---|---|---|---|---|---|
| 1 | `Id` | `id` | `uint32` | `uint` | singulier | — |
| 2 | `Reward` | `reward` | `common_pb.Reward` | `Reward` | singulier | — |

### `DailyLoginRewardItemState`

- **Fichier C#** : `CommonPb/DailyLoginRewardItemState.cs`
- **Descripteur** : `common_reward_pb.proto` (package `common_pb`) — apparié par tags
- **Usage client** : interne / hors enveloppe consumer
- **Champs** : 5

| # | Champ C# | Nom proto | Type proto | Type C# | Label | oneof |
|---:|---|---|---|---|---|---|
| 1 | `Id` | `id` | `uint32` | `uint` | singulier | — |
| 2 | `State` | `state` | `common_pb.RewardState` | `RewardState` | singulier | — |
| 3 | `GrantedReward` | `granted_reward` | `common_pb.Reward` | `Reward` | singulier | — |
| 4 | `SteamRequestId` | `steam_request_id` | `uint64` | `ulong` | singulier | — |
| 5 | `UnixTimeSeconds` | `unix_time_seconds` | `int64` | `long` | singulier | — |

### `DailyLoginRewardTrackConfig`

- **Fichier C#** : `CommonPb/DailyLoginRewardTrackConfig.cs`
- **Descripteur** : `common_reward_pb.proto` (package `common_pb`) — apparié par tags
- **Usage client** : interne / hors enveloppe consumer
- **Champs** : 2

| # | Champ C# | Nom proto | Type proto | Type C# | Label | oneof |
|---:|---|---|---|---|---|---|
| 1 | `Id` | `id` | `uint32` | `uint` | singulier | — |
| 2 | `Items` | `items` | `common_pb.DailyLoginRewardItemConfig` | `RepeatedField<DailyLoginRewardItemConfig>` | répété | — |

### `DailyLoginRewardTrackKey`

- **Fichier C#** : `CommonPb/DailyLoginRewardTrackKey.cs`
- **Descripteur** : `common_reward_pb.proto` (package `common_pb`) — apparié par tags
- **Usage client** : interne / hors enveloppe consumer
- **Champs** : 1

| # | Champ C# | Nom proto | Type proto | Type C# | Label | oneof |
|---:|---|---|---|---|---|---|
| 1 | `TrackId` | `track_id` | `uint32` | `uint` | singulier | — |

### `DailyLoginRewardTrackRuntimeState`

- **Fichier C#** : `CommonPb/DailyLoginRewardTrackRuntimeState.cs`
- **Descripteur** : `common_reward_pb.proto` (package `common_pb`) — apparié par tags
- **Usage client** : interne / hors enveloppe consumer
- **Champs** : 2

| # | Champ C# | Nom proto | Type proto | Type C# | Label | oneof |
|---:|---|---|---|---|---|---|
| 1 | `DailyLoginRewardTrackConfig` | `daily_login_reward_track_config` | `common_pb.DailyLoginRewardTrackConfig` | `DailyLoginRewardTrackConfig` | singulier | — |
| 2 | `DailyLoginRewardTrackState` | `daily_login_reward_track_state` | `common_pb.DailyLoginRewardTrackState` | `DailyLoginRewardTrackState` | singulier | — |

### `DailyLoginRewardTrackState`

- **Fichier C#** : `CommonPb/DailyLoginRewardTrackState.cs`
- **Descripteur** : `common_reward_pb.proto` (package `common_pb`) — apparié par tags
- **Usage client** : interne / hors enveloppe consumer
- **Champs** : 3

| # | Champ C# | Nom proto | Type proto | Type C# | Label | oneof |
|---:|---|---|---|---|---|---|
| 1 | `Key` | `key` | `common_pb.DailyLoginRewardTrackKey` | `DailyLoginRewardTrackKey` | singulier | — |
| 2 | `Items` | `items` | `common_pb.DailyLoginRewardItemState` | `RepeatedField<DailyLoginRewardItemState>` | répété | — |
| 3 | `UnixTimeSeconds` | `unix_time_seconds` | `int64` | `long` | singulier | — |

### `DailyQuestProgression`

- **Fichier C#** : `CommonPb/DailyQuestProgression.cs`
- **Descripteur** : `common_reward_pb.proto` (package `common_pb`) — apparié par tags
- **Usage client** : interne / hors enveloppe consumer
- **Champs** : 1

| # | Champ C# | Nom proto | Type proto | Type C# | Label | oneof |
|---:|---|---|---|---|---|---|
| 1 | `Quest` | `quest` | `common_pb.QuestStateAndStatSource` | `QuestStateAndStatSource` | singulier | — |

### `DailyQuestsConfig`

- **Fichier C#** : `CommonPb/DailyQuestsConfig.cs`
- **Descripteur** : aucun descripteur récupéré — noms proto dérivés du C# et marqués `†`
- **Usage client** : interne / hors enveloppe consumer
- **Champs** : 2

| # | Champ C# | Nom proto | Type proto | Type C# | Label | oneof |
|---:|---|---|---|---|---|---|
| 1 | `AbGroups` | `ab_groups †` | `ABTestingGroupQuestIds` | `RepeatedField<ABTestingGroupQuestIds>` | répété | — |
| 2 | `UnixTimeStartSeconds` | `unix_time_start_seconds †` | `int64` | `long` | singulier | — |

### `DailyQuestsManagementConfig`

- **Fichier C#** : `CommonPb/DailyQuestsManagementConfig.cs`
- **Descripteur** : aucun descripteur récupéré — noms proto dérivés du C# et marqués `†`
- **Usage client** : interne / hors enveloppe consumer
- **Champs** : 1

| # | Champ C# | Nom proto | Type proto | Type C# | Label | oneof |
|---:|---|---|---|---|---|---|
| 1 | `DailyQuests` | `daily_quests †` | `DailyQuestsConfig` | `RepeatedField<DailyQuestsConfig>` | répété | — |

### `DebugResetFulfilledTwitchDropsCommand`

- **Fichier C#** : `CommonPb/DebugResetFulfilledTwitchDropsCommand.cs`
- **Descripteur** : `common_debug_server_pb.proto` (package `common_pb`) — apparié par tags
- **Usage client** : interne / hors enveloppe consumer
- **Champs** : 2

| # | Champ C# | Nom proto | Type proto | Type C# | Label | oneof |
|---:|---|---|---|---|---|---|
| 1 | `PlayerHandle` | `player_handle` | `common_pb.PlayerHandle` | `PlayerHandle` | singulier | — |
| 2 | `LinkedTwitchAccountId` | `linked_twitch_account_id` | `string` | `string` | singulier | — |

### `Deck`

- **Fichier C#** : `CommonPb/Deck.cs`
- **Descripteur** : `common_game_pb.proto` (package `common_pb`) — apparié par tags
- **Usage client** : interne / hors enveloppe consumer
- **Champs** : 3

| # | Champ C# | Nom proto | Type proto | Type C# | Label | oneof |
|---:|---|---|---|---|---|---|
| 1 | `Units` | `units` | `uint32` | `RepeatedField<UInt32>` | répété | — |
| 2 | `ActiveAbilityGroups` | `active_ability_groups` | `uint32` | `RepeatedField<UInt32>` | répété | — |
| 3 | `Entitlements` | `entitlements` | `common_pb.Entitlement` | `RepeatedField<Entitlement>` | répété | — |

### `DeviceProfile`

- **Fichier C#** : `CommonPb/DeviceProfile.cs`
- **Descripteur** : `common_pb.proto` (package `common_pb`) — apparié par tags
- **Usage client** : interne / hors enveloppe consumer
- **Champs** : 2

| # | Champ C# | Nom proto | Type proto | Type C# | Label | oneof |
|---:|---|---|---|---|---|---|
| 1 | `DeviceId` | `device_id` | `string` | `string` | singulier | — |
| 2 | `DeviceModel` | `device_model` | `string` | `string` | singulier | — |

### `DevLoginData`

- **Fichier C#** : `CommonPb/DevLoginData.cs`
- **Descripteur** : `common_data_pb.proto` (package `common_pb`) — apparié par tags
- **Usage client** : interne / hors enveloppe consumer
- **Champs** : 1

| # | Champ C# | Nom proto | Type proto | Type C# | Label | oneof |
|---:|---|---|---|---|---|---|
| 1 | `DeleteAccountBeforeLogin` | `delete_account_before_login` | `bool` | `bool` | singulier | — |

### `DisconnectNotification`

- **Fichier C#** : `CommonPb/DisconnectNotification.cs`
- **Descripteur** : `common_data_pb.proto` (package `common_pb`) — apparié par tags
- **Usage client** : interne / hors enveloppe consumer
- **Champs** : 0

Message sans champ : marqueur de notification ou de réponse.

### `DllProfile`

- **Fichier C#** : `CommonPb/DllProfile.cs`
- **Descripteur** : `common_pb.proto` (package `common_pb`) — apparié par tags
- **Usage client** : interne / hors enveloppe consumer
- **Champs** : 1

| # | Champ C# | Nom proto | Type proto | Type C# | Label | oneof |
|---:|---|---|---|---|---|---|
| 1 | `ClientDllProfile` | `client_dll_profile` | `string` | `string` | singulier | — |

### `EndOfGameGamePlayedReward`

- **Fichier C#** : `CommonPb/EndOfGameGamePlayedReward.cs`
- **Descripteur** : `common_data_pb.proto` (package `common_pb`) — apparié par tags
- **Usage client** : interne / hors enveloppe consumer
- **Champs** : 1

| # | Champ C# | Nom proto | Type proto | Type C# | Label | oneof |
|---:|---|---|---|---|---|---|
| 1 | `GamePlayedReward` | `game_played_reward` | `common_pb.GamePlayedRecord` | `GamePlayedRecord` | singulier | — |

### `EndOfGameProgressionReward`

- **Fichier C#** : `CommonPb/EndOfGameProgressionReward.cs`
- **Descripteur** : `common_data_pb.proto` (package `common_pb`) — apparié par tags
- **Usage client** : interne / hors enveloppe consumer
- **Champs** : 2

| # | Champ C# | Nom proto | Type proto | Type C# | Label | oneof |
|---:|---|---|---|---|---|---|
| 1 | `Key` | `key` | `common_pb.ProgressionKey` | `ProgressionKey` | singulier | — |
| 2 | `RewardState` | `reward_state` | `common_pb.ProgressionItemState` | `ProgressionItemState` | singulier | — |

### `EndOfGameQuestReward`

- **Fichier C#** : `CommonPb/EndOfGameQuestReward.cs`
- **Descripteur** : `common_data_pb.proto` (package `common_pb`) — apparié par tags
- **Usage client** : interne / hors enveloppe consumer
- **Champs** : 3

| # | Champ C# | Nom proto | Type proto | Type C# | Label | oneof |
|---:|---|---|---|---|---|---|
| 1 | `Key` | `key` | `common_pb.QuestKey` | `QuestKey` | singulier | — |
| 2 | `InstanceId` | `instance_id` | `int64` | `long` | singulier | — |
| 3 | `RewardState` | `reward_state` | `common_pb.QuestItemState` | `QuestItemState` | singulier | — |

### `EndOfGameRequest`

- **Fichier C#** : `CommonPb/EndOfGameRequest.cs`
- **Descripteur** : `common_data_pb.proto` (package `common_pb`) — apparié par tags
- **Usage client** : interne / hors enveloppe consumer
- **Champs** : 18

| # | Champ C# | Nom proto | Type proto | Type C# | Label | oneof |
|---:|---|---|---|---|---|---|
| 1 | `WinningAllianceId` | `winning_alliance_id` | `uint32` | `uint` | singulier | — |
| 2 | `FinalChecksum` | `final_checksum` | `uint64` | `ulong` | singulier | — |
| 3 | `FrameGameEnded` | `frame_game_ended` | `uint32` | `uint` | singulier | — |
| 4 | `GameHandle` | `game_handle` | `common_pb.GameHandle` | `GameHandle` | singulier | — |
| 5 | `BuildVersion` | `build_version` | `common_pb.VersionBuild` | `VersionBuild` | singulier | — |
| 6 | `Players` | `players` | `common_pb.GamePlayerInfo` | `RepeatedField<GamePlayerInfo>` | répété | — |
| 7 | `UpdateRating` | `update_rating` | `bool` | `bool` | singulier | — |
| 8 | `GameLength` | `game_length` | `uint32` | `uint` | singulier | — |
| 9 | `Region` | `region` | `common_pb.Region` | `Region` | singulier | — |
| 10 | `GameMode` | `game_mode` | `common_pb.GameMode` | `GameMode` | singulier | — |
| 11 | `GameStartTimeS` | `game_start_time_s` | `int64` | `long` | singulier | — |
| 12 | `GameEndTimeS` | `game_end_time_s` | `int64` | `long` | singulier | — |
| 13 | `GameStats` | `game_stats` | `common_pb.GameStatTracker` | `GameStatTracker` | singulier | — |
| 14 | `GameAnalyticsStats` | `game_analytics_stats` | `common_pb.GameAnalyticsStatTracker` | `GameAnalyticsStatTracker` | singulier | — |
| 15 | `ClientStats` | `client_stats` | `common_pb.ClientStatTracker` | `ClientStatTracker` | singulier | — |
| 16 | `MsPerFrame` | `ms_per_frame` | `uint32` | `uint` | singulier | — |
| 17 | `IsSuddenDeath` | `is_sudden_death` | `bool` | `bool` | singulier | — |
| 18 | `WasZombieGame` | `was_zombie_game` | `bool` | `bool` | singulier | — |

### `EndOfGameResponse`

- **Fichier C#** : `CommonPb/EndOfGameResponse.cs`
- **Descripteur** : `common_data_pb.proto` (package `common_pb`) — apparié par tags
- **Usage client** : interne / hors enveloppe consumer
- **Champs** : 6

| # | Champ C# | Nom proto | Type proto | Type C# | Label | oneof |
|---:|---|---|---|---|---|---|
| 1 | `Progression` | `progression` | `common_pb.PlayerProgression` | `PlayerProgression` | singulier | — |
| 2 | `NewRewards` | `new_rewards` | `common_pb.GrantedNewReward` | `RepeatedField<GrantedNewReward>` | répété | — |
| 3 | `FeatureFlags` | `feature_flags` | `uint64` | `ulong` | singulier | — |
| 4 | `PlayerRatings` | `player_ratings` | `common_pb.MatchmakingRating` | `RepeatedField<MatchmakingRating>` | répété | — |
| 5 | `GameMode` | `game_mode` | `common_pb.GameMode` | `GameMode` | singulier | — |
| 6 | `WinningAllianceId` | `winning_alliance_id` | `uint32` | `uint` | singulier | — |

### `Entitlement`

- **Fichier C#** : `CommonPb/Entitlement.cs`
- **Descripteur** : `common_game_pb.proto` (package `common_pb`) — apparié par tags
- **Usage client** : interne / hors enveloppe consumer
- **Champs** : 2

| # | Champ C# | Nom proto | Type proto | Type C# | Label | oneof |
|---:|---|---|---|---|---|---|
| 1 | `InventoryServiceId` | `inventory_service_id` | `uint32` | `uint` | singulier | — |
| 3 | `CosmeticAssetKeys` | `cosmetic_asset_keys` | `uint32` | `RepeatedField<UInt32>` | répété | — |

### `EnvironmentConfig`

- **Fichier C#** : `CommonPb/EnvironmentConfig.cs`
- **Descripteur** : `common_pb.proto` (package `common_pb`) — apparié par tags
- **Usage client** : interne / hors enveloppe consumer
- **Champs** : 5

| # | Champ C# | Nom proto | Type proto | Type C# | Label | oneof |
|---:|---|---|---|---|---|---|
| 1 | `Name` | `name` | `string` | `string` | singulier | — |
| 2 | `FrontConfig` | `front_config` | `common_pb.ServerConfig` | `ServerConfig` | singulier | — |
| 3 | `Parties` | `parties` | `common_pb.ServerConfig` | `RepeatedField<ServerConfig>` | répété | — |
| 4 | `Character` | `character` | `string` | `string` | singulier | — |
| 5 | `Vip` | `vip` | `bool` | `bool` | singulier | — |

### `ExpansionTimestamp`

- **Fichier C#** : `CommonPb/ExpansionTimestamp.cs`
- **Descripteur** : `common_data_pb.proto` (package `common_pb`) — apparié par tags
- **Usage client** : interne / hors enveloppe consumer
- **Champs** : 2

| # | Champ C# | Nom proto | Type proto | Type C# | Label | oneof |
|---:|---|---|---|---|---|---|
| 1 | `Order` | `order` | `int32` | `int` | singulier | — |
| 2 | `Frame` | `frame` | `int32` | `int` | singulier | — |

### `ForceMatchmakingBatch`

- **Fichier C#** : `CommonPb/ForceMatchmakingBatch.cs`
- **Descripteur** : `common_matchmaking_pb.proto` (package `common_pb`) — apparié par tags
- **Usage client** : interne / hors enveloppe consumer
- **Champs** : 0

Message sans champ : marqueur de notification ou de réponse.

### `FreeUnitRotationConfig`

- **Fichier C#** : `CommonPb/FreeUnitRotationConfig.cs`
- **Descripteur** : aucun descripteur récupéré — noms proto dérivés du C# et marqués `†`
- **Usage client** : interne / hors enveloppe consumer
- **Champs** : 2

| # | Champ C# | Nom proto | Type proto | Type C# | Label | oneof |
|---:|---|---|---|---|---|---|
| 1 | `UnitList` | `unit_list †` | `uint32` | `RepeatedField<UInt32>` | répété | — |
| 2 | `UnixTimeStartSeconds` | `unix_time_start_seconds †` | `int64` | `long` | singulier | — |

### `FreeUnitRotationManagementConfig`

- **Fichier C#** : `CommonPb/FreeUnitRotationManagementConfig.cs`
- **Descripteur** : aucun descripteur récupéré — noms proto dérivés du C# et marqués `†`
- **Usage client** : interne / hors enveloppe consumer
- **Champs** : 1

| # | Champ C# | Nom proto | Type proto | Type C# | Label | oneof |
|---:|---|---|---|---|---|---|
| 1 | `FreeRotationList` | `free_rotation_list †` | `FreeUnitRotationConfig` | `RepeatedField<FreeUnitRotationConfig>` | répété | — |

### `GameAnalyticsStat`

- **Fichier C#** : `CommonPb/GameAnalyticsStat.cs`
- **Descripteur** : `common_reward_pb.proto` (package `common_pb`) — apparié par tags
- **Usage client** : interne / hors enveloppe consumer
- **Champs** : 2

| # | Champ C# | Nom proto | Type proto | Type C# | Label | oneof |
|---:|---|---|---|---|---|---|
| 1 | `StatType` | `stat_type` | `common_pb.GameAnalyticsStatType` | `GameAnalyticsStatType` | singulier | — |
| 2 | `SubIndexId` | `sub_index_id` | `uint32` | `uint` | singulier | — |

### `GameAnalyticsStatSource`

- **Fichier C#** : `CommonPb/GameAnalyticsStatSource.cs`
- **Descripteur** : `common_reward_pb.proto` (package `common_pb`) — apparié par tags
- **Usage client** : interne / hors enveloppe consumer
- **Champs** : 2

| # | Champ C# | Nom proto | Type proto | Type C# | Label | oneof |
|---:|---|---|---|---|---|---|
| 1 | `Stat` | `stat` | `common_pb.GameAnalyticsStat` | `GameAnalyticsStat` | singulier | — |
| 2 | `Value` | `value` | `uint64` | `ulong` | singulier | — |

### `GameAnalyticsStatTracker`

- **Fichier C#** : `CommonPb/GameAnalyticsStatTracker.cs`
- **Descripteur** : `common_data_pb.proto` (package `common_pb`) — apparié par tags
- **Usage client** : interne / hors enveloppe consumer
- **Champs** : 3

| # | Champ C# | Nom proto | Type proto | Type C# | Label | oneof |
|---:|---|---|---|---|---|---|
| 1 | `ArmyStatTrackers` | `army_stat_trackers` | `common_pb.ArmyGameAnalyticsTracker` | `RepeatedField<ArmyGameAnalyticsTracker>` | répété | — |
| 2 | `ArmyTimestamps` | `army_timestamps` | `common_pb.ArmyTimestamps` | `RepeatedField<ArmyTimestamps>` | répété | — |
| 3 | `ArmyConceded` | `army_conceded` | `bool` | `RepeatedField<Boolean>` | répété | — |

### `GameConfigParameters`

- **Fichier C#** : `CommonPb/GameConfigParameters.cs`
- **Descripteur** : `common_game_pb.proto` (package `common_pb`) — apparié par tags
- **Usage client** : interne / hors enveloppe consumer
- **Champs** : 3

| # | Champ C# | Nom proto | Type proto | Type C# | Label | oneof |
|---:|---|---|---|---|---|---|
| 1 | `GameApiVersion` | `game_api_version` | `common_pb.VersionConfig` | `VersionConfig` | singulier | — |
| 2 | `BuildVersion` | `build_version` | `common_pb.VersionBuild` | `VersionBuild` | singulier | — |
| 3 | `DllProfile` | `dll_profile` | `common_pb.DllProfile` | `DllProfile` | singulier | — |

### `GameConnectionInfo`

- **Fichier C#** : `CommonPb/GameConnectionInfo.cs`
- **Descripteur** : `common_game_pb.proto` (package `common_pb`) — apparié par tags
- **Usage client** : interne / hors enveloppe consumer
- **Champs** : 6

| # | Champ C# | Nom proto | Type proto | Type C# | Label | oneof |
|---:|---|---|---|---|---|---|
| 1 | `Address` | `address` | `string` | `string` | singulier | — |
| 2 | `Port` | `port` | `int32` | `int` | singulier | — |
| 3 | `GameHandle` | `game_handle` | `common_pb.GameHandle` | `GameHandle` | singulier | — |
| 4 | `SpectateTargetHandle` | `spectate_target_handle` | `common_pb.PlayerHandle` | `PlayerHandle` | singulier | — |
| 5 | `GameCreationTimeUnixS` | `game_creation_time_unix_s` | `int64` | `long` | singulier | — |
| 6 | `IsSpectator` | `is_spectator` | `bool` | `bool` | singulier | — |

### `GameHandle`

- **Fichier C#** : `CommonPb/GameHandle.cs`
- **Descripteur** : `common_game_pb.proto` (package `common_pb`) — apparié par tags
- **Usage client** : interne / hors enveloppe consumer
- **Champs** : 1

| # | Champ C# | Nom proto | Type proto | Type C# | Label | oneof |
|---:|---|---|---|---|---|---|
| 1 | `GameName` | `game_name` | `string` | `string` | singulier | — |

### `GamePlayedRecord`

- **Fichier C#** : `CommonPb/GamePlayedRecord.cs`
- **Descripteur** : `common_data_pb.proto` (package `common_pb`) — apparié par tags
- **Usage client** : interne / hors enveloppe consumer
- **Champs** : 5

| # | Champ C# | Nom proto | Type proto | Type C# | Label | oneof |
|---:|---|---|---|---|---|---|
| 1 | `UnixTimeSeconds` | `unix_time_seconds` | `int64` | `long` | singulier | — |
| 2 | `GameHandle` | `game_handle` | `common_pb.GameHandle` | `GameHandle` | singulier | — |
| 3 | `Reward` | `reward` | `common_pb.Reward` | `Reward` | singulier | — |
| 4 | `RewardState` | `reward_state` | `common_pb.RewardState` | `RewardState` | singulier | — |
| 5 | `SteamRequestId` | `steam_request_id` | `uint64` | `ulong` | singulier | — |

### `GamePlayerInfo`

- **Fichier C#** : `CommonPb/GamePlayerInfo.cs`
- **Descripteur** : `common_data_pb.proto` (package `common_pb`) — apparié par tags
- **Usage client** : interne / hors enveloppe consumer
- **Champs** : 25

| # | Champ C# | Nom proto | Type proto | Type C# | Label | oneof |
|---:|---|---|---|---|---|---|
| 1 | `PlayerGameHandle` | `player_game_handle` | `common_pb.PlayerGameHandle` | `PlayerGameHandle` | singulier | — |
| 2 | `Deck` | `deck` | `common_pb.Deck` | `Deck` | singulier | — |
| 3 | `AllianceId` | `alliance_id` | `uint32` | `uint` | singulier | — |
| 4 | `ArmyId` | `army_id` | `uint32` | `uint` | singulier | — |
| 5 | `Rating` | `rating` | `common_pb.MatchmakingRating` | `MatchmakingRating` | singulier | — |
| 6 | `Progression` | `progression` | `common_pb.PlayerProgression` | `PlayerProgression` | singulier | — |
| 7 | `FeatureFlags` | `feature_flags` | `uint64` | `ulong` | singulier | — |
| 8 | `RecentGameHistory` | `recent_game_history` | `common_pb.RecentGameHistory` | `RecentGameHistory` | singulier | — |
| 9 | `AiPlayerInfo` | `ai_player_info` | `common_pb.AIPlayerInfo` | `AIPlayerInfo` | singulier | — |
| 10 | `QueuedWith` | `queued_with` | `common_pb.PlayersQueuedTogether` | `PlayersQueuedTogether` | singulier | — |
| 16 | `SentEndOfGameRequest` | `sent_end_of_game_request` | `bool` | `bool` | singulier | — |
| 18 | `FrontHandle` | `front_handle` | `common_pb.ServiceHandle` | `ServiceHandle` | singulier | — |
| 19 | `BattlePassPaidTrackOwned` | `battle_pass_paid_track_owned` | `bool` | `bool` | singulier | — |
| 20 | `ShouldCheckForNewQuests` | `should_check_for_new_quests` | `bool` | `bool` | singulier | — |
| 21 | `PreviousSeasonalXp` | `previous_seasonal_xp` | `uint64` | `ulong` | singulier | — |
| 22 | `EarnedFromMatchXp` | `earned_from_match_xp` | `uint64` | `ulong` | singulier | — |
| 23 | `CurrentSeasonalXp` | `current_seasonal_xp` | `uint64` | `ulong` | singulier | — |
| 24 | `PracticeVsAiInit` | `practice_vs_ai_init` | `common_pb.PracticeVsAIInitiation` | `PracticeVsAIInitiation` | singulier | — |
| 25 | `LastError` | `last_error` | `common_pb.Error` | `Error` | singulier | — |
| 26 | `GrantedRewards` | `granted_rewards` | `common_pb.GrantedNewReward` | `RepeatedField<GrantedNewReward>` | répété | — |
| 27 | `ProgressionLockAcquired` | `progression_lock_acquired` | `bool` | `bool` | singulier | — |
| 28 | `AbTestExperiments` | `ab_test_experiments` | `common_pb.ABetterChoiceExperiment` | `RepeatedField<ABetterChoiceExperiment>` | répété | — |
| 29 | `ClientStats` | `client_stats` | `common_pb.ClientStatTracker` | `ClientStatTracker` | singulier | — |
| 30 | `AiDifficultyLevel` | `ai_difficulty_level` | `int32` | `int` | singulier | — |
| 31 | `BiCommonFields` | `bi_common_fields` | `common_pb.BICommonFields` | `BICommonFields` | singulier | — |

### `GameStatTracker`

- **Fichier C#** : `CommonPb/GameStatTracker.cs`
- **Descripteur** : `common_data_pb.proto` (package `common_pb`) — apparié par tags
- **Usage client** : interne / hors enveloppe consumer
- **Champs** : 1

| # | Champ C# | Nom proto | Type proto | Type C# | Label | oneof |
|---:|---|---|---|---|---|---|
| 1 | `ArmyStatTrackers` | `army_stat_trackers` | `common_pb.ArmyStatTracker` | `RepeatedField<ArmyStatTracker>` | répété | — |

### `GetSocialLinkRewardsRequest`

- **Fichier C#** : `CommonPb/GetSocialLinkRewardsRequest.cs`
- **Descripteur** : `common_social_link_server_pb.proto` (package `common_pb`) — apparié par tags
- **Usage client** : interne / hors enveloppe consumer
- **Champs** : 2

| # | Champ C# | Nom proto | Type proto | Type C# | Label | oneof |
|---:|---|---|---|---|---|---|
| 1 | `PlayerHandle` | `player_handle` | `common_pb.PlayerHandle` | `PlayerHandle` | singulier | — |
| 2 | `AccountSocialLinks` | `account_social_links` | `common_pb.AccountSocialLinkData` | `RepeatedField<AccountSocialLinkData>` | répété | — |

### `GetSocialLinkRewardsResponse`

- **Fichier C#** : `CommonPb/GetSocialLinkRewardsResponse.cs`
- **Descripteur** : `common_social_link_server_pb.proto` (package `common_pb`) — apparié par tags
- **Usage client** : interne / hors enveloppe consumer
- **Champs** : 3

| # | Champ C# | Nom proto | Type proto | Type C# | Label | oneof |
|---:|---|---|---|---|---|---|
| 1 | `ActiveSocialLinks` | `active_social_links` | `uint64` | `ulong` | singulier | — |
| 2 | `UpdatedSocialLinks` | `updated_social_links` | `common_pb.AccountSocialLinkData` | `RepeatedField<AccountSocialLinkData>` | répété | — |
| 3 | `SocialLinkDropLists` | `social_link_drop_lists` | `common_pb.SocialLinkDropList` | `RepeatedField<SocialLinkDropList>` | répété | — |

### `GrantedNewReward`

- **Fichier C#** : `CommonPb/GrantedNewReward.cs`
- **Descripteur** : `common_data_pb.proto` (package `common_pb`) — apparié par tags
- **Usage client** : interne / hors enveloppe consumer
- **Champs** : 5

| # | Champ C# | Nom proto | Type proto | Type C# | Label | oneof |
|---:|---|---|---|---|---|---|
| 10 | `ProgressionReward` | `progression_reward` | `common_pb.EndOfGameProgressionReward` | `EndOfGameProgressionReward` | singulier | Reward |
| 11 | `GamePlayedReward` | `game_played_reward` | `common_pb.EndOfGameGamePlayedReward` | `EndOfGameGamePlayedReward` | singulier | Reward |
| 12 | `QuestReward` | `quest_reward` | `common_pb.EndOfGameQuestReward` | `EndOfGameQuestReward` | singulier | Reward |
| 13 | `DailyLoginReward` | `daily_login_reward` | `common_pb.DailyLoginReward` | `DailyLoginReward` | singulier | Reward |
| 14 | `SocialLinkReward` | `social_link_reward` | `common_pb.SocialLinkReward` | `SocialLinkReward` | singulier | Reward |

### `HandledDrops`

- **Fichier C#** : `CommonPb/HandledDrops.cs`
- **Descripteur** : `common_social_link_server_pb.proto` (package `common_pb`) — apparié par tags
- **Usage client** : interne / hors enveloppe consumer
- **Champs** : 2

| # | Champ C# | Nom proto | Type proto | Type C# | Label | oneof |
|---:|---|---|---|---|---|---|
| 1 | `SocialLinkType` | `social_link_type` | `common_pb.SocialLinkTypeFlag` | `SocialLinkTypeFlag` | singulier | — |
| 2 | `HandledDropIds` | `handled_drop_ids` | `string` | `RepeatedField<String>` | répété | — |

### `JudgeLoginData`

- **Fichier C#** : `CommonPb/JudgeLoginData.cs`
- **Descripteur** : `common_data_pb.proto` (package `common_pb`) — apparié par tags
- **Usage client** : interne / hors enveloppe consumer
- **Champs** : 5

| # | Champ C# | Nom proto | Type proto | Type C# | Label | oneof |
|---:|---|---|---|---|---|---|
| 1 | `Instructions` | `instructions` | `common_pb.AIS_Instructions` | `RepeatedField<AIS_Instructions>` | répété | — |
| 2 | `AisCountry` | `ais_country` | `string` | `string` | singulier | — |
| 3 | `IsAdult` | `is_adult` | `bool` | `bool` | singulier | — |
| 4 | `GameTrackingReport` | `game_tracking_report` | `common_pb.AIS_GameTrackingReport` | `AIS_GameTrackingReport` | singulier | — |
| 5 | `EnabledConfig` | `enabled_config` | `common_pb.AIS_EnabledConf` | `AIS_EnabledConf` | singulier | — |

### `JudgePayRequest`

- **Fichier C#** : `CommonPb/JudgePayRequest.cs`
- **Descripteur** : `common_data_pb.proto` (package `common_pb`) — apparié par tags
- **Usage client** : interne / hors enveloppe consumer
- **Champs** : 2

| # | Champ C# | Nom proto | Type proto | Type C# | Label | oneof |
|---:|---|---|---|---|---|---|
| 1 | `PlayerHandle` | `player_handle` | `common_pb.PlayerHandle` | `PlayerHandle` | singulier | — |
| 2 | `PayAmount` | `pay_amount` | `int32` | `int` | singulier | — |

### `JudgePayResponse`

- **Fichier C#** : `CommonPb/JudgePayResponse.cs`
- **Descripteur** : `common_data_pb.proto` (package `common_pb`) — apparié par tags
- **Usage client** : interne / hors enveloppe consumer
- **Champs** : 1

| # | Champ C# | Nom proto | Type proto | Type C# | Label | oneof |
|---:|---|---|---|---|---|---|
| 1 | `Instructions` | `instructions` | `common_pb.AIS_Instructions` | `RepeatedField<AIS_Instructions>` | répété | — |

### `JudgeTimingNotification`

- **Fichier C#** : `CommonPb/JudgeTimingNotification.cs`
- **Descripteur** : `common_data_pb.proto` (package `common_pb`) — apparié par tags
- **Usage client** : interne / hors enveloppe consumer
- **Champs** : 1

| # | Champ C# | Nom proto | Type proto | Type C# | Label | oneof |
|---:|---|---|---|---|---|---|
| 1 | `Instructions` | `instructions` | `common_pb.AIS_Instructions` | `RepeatedField<AIS_Instructions>` | répété | — |

### `JudgeTimingResponse`

- **Fichier C#** : `CommonPb/JudgeTimingResponse.cs`
- **Descripteur** : `common_data_pb.proto` (package `common_pb`) — apparié par tags
- **Usage client** : interne / hors enveloppe consumer
- **Champs** : 1

| # | Champ C# | Nom proto | Type proto | Type C# | Label | oneof |
|---:|---|---|---|---|---|---|
| 1 | `Instructions` | `instructions` | `common_pb.AIS_Instructions` | `RepeatedField<AIS_Instructions>` | répété | — |

### `LeaveMatchmakingQueue`

- **Fichier C#** : `CommonPb/LeaveMatchmakingQueue.cs`
- **Descripteur** : `common_matchmaking_pb.proto` (package `common_pb`) — apparié par tags
- **Usage client** : interne / hors enveloppe consumer
- **Champs** : 1

| # | Champ C# | Nom proto | Type proto | Type C# | Label | oneof |
|---:|---|---|---|---|---|---|
| 1 | `PlayerHandle` | `player_handle` | `common_pb.PlayerHandle` | `PlayerHandle` | singulier | — |

### `LobbyGameModeConfig`

- **Fichier C#** : `CommonPb/LobbyGameModeConfig.cs`
- **Descripteur** : `common_party_pb.proto` (package `common_pb`) — apparié par tags
- **Usage client** : interne / hors enveloppe consumer
- **Champs** : 3

| # | Champ C# | Nom proto | Type proto | Type C# | Label | oneof |
|---:|---|---|---|---|---|---|
| 1 | `NumPlayers` | `num_players` | `int32` | `int` | singulier | — |
| 2 | `NumAlliances` | `num_alliances` | `int32` | `int` | singulier | — |
| 3 | `MaxSpectators` | `max_spectators` | `int32` | `int` | singulier | — |

### `LobbyMember`

- **Fichier C#** : `CommonPb/LobbyMember.cs`
- **Descripteur** : `common_party_pb.proto` (package `common_pb`) — apparié par tags
- **Usage client** : interne / hors enveloppe consumer
- **Champs** : 9

| # | Champ C# | Nom proto | Type proto | Type C# | Label | oneof |
|---:|---|---|---|---|---|---|
| 1 | `PlayerHandle` | `player_handle` | `common_pb.PlayerHandleWithName` | `PlayerHandleWithName` | singulier | — |
| 2 | `PlayerFrontHandle` | `player_front_handle` | `common_pb.ServiceHandle` | `ServiceHandle` | singulier | — |
| 3 | `IsHost` | `is_host` | `bool` | `bool` | singulier | — |
| 4 | `LobbyRole` | `lobby_role` | `common_pb.LobbyRole` | `LobbyRole` | singulier | — |
| 5 | `RoleSlot` | `role_slot` | `int32` | `int` | singulier | — |
| 6 | `BannerId` | `banner_id` | `uint32` | `uint` | singulier | — |
| 7 | `PortraitId` | `portrait_id` | `uint32` | `uint` | singulier | — |
| 8 | `ExternalRating` | `external_rating` | `int32` | `int` | singulier | — |
| 9 | `League` | `league` | `common_pb.MatchmakingLeague` | `MatchmakingLeague` | singulier | — |

### `LobbyPermissions`

- **Fichier C#** : `CommonPb/LobbyPermissions.cs`
- **Descripteur** : `common_party_pb.proto` (package `common_pb`) — apparié par tags
- **Usage client** : interne / hors enveloppe consumer
- **Champs** : 2

| # | Champ C# | Nom proto | Type proto | Type C# | Label | oneof |
|---:|---|---|---|---|---|---|
| 1 | `Permissions` | `permissions` | `common_pb.RolePermissions` | `RepeatedField<RolePermissions>` | répété | — |
| 2 | `HostPermissions` | `host_permissions` | `common_pb.RolePermissions` | `RolePermissions` | singulier | — |

### `LobbyState`

- **Fichier C#** : `CommonPb/LobbyState.cs`
- **Descripteur** : `common_party_pb.proto` (package `common_pb`) — apparié par tags
- **Usage client** : interne / hors enveloppe consumer
- **Champs** : 6

| # | Champ C# | Nom proto | Type proto | Type C# | Label | oneof |
|---:|---|---|---|---|---|---|
| 1 | `LobbyStatus` | `lobby_status` | `common_pb.LobbyStatus` | `LobbyStatus` | singulier | — |
| 2 | `HostHandle` | `host_handle` | `common_pb.PlayerHandleWithName` | `PlayerHandleWithName` | singulier | — |
| 3 | `Members` | `members` | `common_pb.LobbyMember` | `RepeatedField<LobbyMember>` | répété | — |
| 4 | `GameMode` | `game_mode` | `common_pb.GameMode` | `GameMode` | singulier | — |
| 5 | `Region` | `region` | `common_pb.Region` | `Region` | singulier | — |
| 6 | `GameTryStartExpiryTimeUnixMilliseconds` | `game_try_start_expiry_time_unix_milliseconds` | `int64` | `long` | singulier | — |

### `LockProgressionRequest`

- **Fichier C#** : `CommonPb/LockProgressionRequest.cs`
- **Descripteur** : `common_server_pb.proto` (package `common_pb`) — apparié par tags
- **Usage client** : interne / hors enveloppe consumer
- **Champs** : 1

| # | Champ C# | Nom proto | Type proto | Type C# | Label | oneof |
|---:|---|---|---|---|---|---|
| 1 | `PlayerHandle` | `player_handle` | `common_pb.PlayerHandle` | `PlayerHandle` | singulier | — |

### `LockProgressionResponse`

- **Fichier C#** : `CommonPb/LockProgressionResponse.cs`
- **Descripteur** : `common_server_pb.proto` (package `common_pb`) — apparié par tags
- **Usage client** : interne / hors enveloppe consumer
- **Champs** : 0

Message sans champ : marqueur de notification ou de réponse.

### `MatchmakingContext`

- **Fichier C#** : `CommonPb/MatchmakingContext.cs`
- **Descripteur** : `common_matchmaking_pb.proto` (package `common_pb`) — apparié par tags
- **Usage client** : interne / hors enveloppe consumer
- **Champs** : 2

| # | Champ C# | Nom proto | Type proto | Type C# | Label | oneof |
|---:|---|---|---|---|---|---|
| 1 | `AiPlayers` | `ai_players` | `common_pb.AIPlayerMatchmakingContext` | `RepeatedField<AIPlayerMatchmakingContext>` | répété | — |
| 2 | `Players` | `players` | `common_pb.PlayerMatchmakingContext` | `RepeatedField<PlayerMatchmakingContext>` | répété | — |

### `MatchmakingPartyMember`

- **Fichier C#** : `CommonPb/MatchmakingPartyMember.cs`
- **Descripteur** : `common_matchmaking_pb.proto` (package `common_pb`) — apparié par tags
- **Usage client** : interne / hors enveloppe consumer
- **Champs** : 8

| # | Champ C# | Nom proto | Type proto | Type C# | Label | oneof |
|---:|---|---|---|---|---|---|
| 1 | `PlayerHandle` | `player_handle` | `common_pb.PlayerHandleWithName` | `PlayerHandleWithName` | singulier | — |
| 2 | `Deck` | `deck` | `common_pb.Deck` | `Deck` | singulier | — |
| 3 | `FrontHandle` | `front_handle` | `common_pb.ServiceHandle` | `ServiceHandle` | singulier | — |
| 4 | `Rating` | `rating` | `common_pb.MatchmakingRating` | `MatchmakingRating` | singulier | — |
| 5 | `FeatureFlags` | `feature_flags` | `uint64` | `ulong` | singulier | — |
| 7 | `Experiments` | `experiments` | `common_pb.ABetterChoiceExperiment` | `RepeatedField<ABetterChoiceExperiment>` | répété | — |
| 8 | `AiDifficultyLevel` | `ai_difficulty_level` | `int32` | `int` | singulier | — |
| 9 | `BiCommonFields` | `bi_common_fields` | `common_pb.BICommonFields` | `BICommonFields` | singulier | — |

### `MatchmakingQueueRewardConditions`

- **Fichier C#** : `CommonPb/MatchmakingQueueRewardConditions.cs`
- **Descripteur** : aucun descripteur récupéré — noms proto dérivés du C# et marqués `†`
- **Usage client** : interne / hors enveloppe consumer
- **Champs** : 3

| # | Champ C# | Nom proto | Type proto | Type C# | Label | oneof |
|---:|---|---|---|---|---|---|
| 1 | `QueueType` | `queue_type †` | `GameMode` | `GameMode` | singulier | — |
| 2 | `XpEarnedPerMinute` | `xp_earned_per_minute †` | `double` | `double` | singulier | — |
| 3 | `XpEarnedMax` | `xp_earned_max †` | `double` | `double` | singulier | — |

### `MatchmakingQueueUpdate`

- **Fichier C#** : `CommonPb/MatchmakingQueueUpdate.cs`
- **Descripteur** : `common_matchmaking_pb.proto` (package `common_pb`) — apparié par tags
- **Usage client** : interne / hors enveloppe consumer
- **Champs** : 8

| # | Champ C# | Nom proto | Type proto | Type C# | Label | oneof |
|---:|---|---|---|---|---|---|
| 1 | `InQueue` | `in_queue` | `bool` | `bool` | singulier | — |
| 3 | `MembersInParty` | `members_in_party` | `common_pb.MatchmakingPartyMember` | `RepeatedField<MatchmakingPartyMember>` | répété | — |
| 4 | `RequiredVersion` | `required_version` | `string` | `string` | singulier | — |
| 5 | `RequiredDllProfile` | `required_dll_profile` | `string` | `string` | singulier | — |
| 6 | `GameMode` | `game_mode` | `common_pb.GameMode` | `GameMode` | singulier | — |
| 7 | `GameFound` | `game_found` | `bool` | `bool` | singulier | — |
| 9 | `TimeEnteredQueueUnixMilliseconds` | `time_entered_queue_unix_milliseconds` | `int64` | `long` | singulier | — |
| 10 | `Region` | `region` | `common_pb.Region` | `Region` | singulier | — |

### `MatchmakingQueueUpdateNotification`

- **Fichier C#** : `CommonPb/MatchmakingQueueUpdateNotification.cs`
- **Descripteur** : `common_matchmaking_pb.proto` (package `common_pb`) — apparié par tags
- **Usage client** : interne / hors enveloppe consumer
- **Champs** : 2

| # | Champ C# | Nom proto | Type proto | Type C# | Label | oneof |
|---:|---|---|---|---|---|---|
| 1 | `QueueUpdate` | `queue_update` | `common_pb.MatchmakingQueueUpdate` | `MatchmakingQueueUpdate` | singulier | — |
| 2 | `PlayerHandle` | `player_handle` | `common_pb.PlayerHandle` | `PlayerHandle` | singulier | — |

### `MatchmakingRating`

- **Fichier C#** : `CommonPb/MatchmakingRating.cs`
- **Descripteur** : `common_pb.proto` (package `common_pb`) — apparié par tags
- **Usage client** : interne / hors enveloppe consumer
- **Champs** : 13

| # | Champ C# | Nom proto | Type proto | Type C# | Label | oneof |
|---:|---|---|---|---|---|---|
| 1 | `Mmr` | `mmr` | `double` | `double` | singulier | — |
| 2 | `Variance` | `variance` | `double` | `double` | singulier | — |
| 3 | `ExternalRatingPrev` | `external_rating_prev` | `int32` | `int` | singulier | — |
| 4 | `ExternalRating` | `external_rating` | `int32` | `int` | singulier | — |
| 5 | `MinMmr` | `min_mmr` | `double` | `double` | singulier | — |
| 6 | `GameMode` | `game_mode` | `common_pb.GameMode` | `GameMode` | singulier | — |
| 7 | `CurrentStreak` | `current_streak` | `int32` | `int` | singulier | — |
| 8 | `GamesPlayed` | `games_played` | `int32` | `int` | singulier | — |
| 9 | `GamesWon` | `games_won` | `int32` | `int` | singulier | — |
| 10 | `PlayerHandle` | `player_handle` | `common_pb.PlayerGameHandle` | `PlayerGameHandle` | singulier | — |
| 11 | `LeaguePrev` | `league_prev` | `common_pb.MatchmakingLeague` | `MatchmakingLeague` | singulier | — |
| 12 | `League` | `league` | `common_pb.MatchmakingLeague` | `MatchmakingLeague` | singulier | — |
| 13 | `UpdatedExternalTeamRating` | `updated_external_team_rating` | `int32` | `int` | singulier | — |

### `MatchmakingRegionManagementConfig`

- **Fichier C#** : `CommonPb/MatchmakingRegionManagementConfig.cs`
- **Descripteur** : aucun descripteur récupéré — noms proto dérivés du C# et marqués `†`
- **Usage client** : interne / hors enveloppe consumer
- **Champs** : 1

| # | Champ C# | Nom proto | Type proto | Type C# | Label | oneof |
|---:|---|---|---|---|---|---|
| 1 | `RegionMappings` | `region_mappings †` | `MatchmakingRegionMapping` | `RepeatedField<MatchmakingRegionMapping>` | répété | — |

### `MatchmakingRegionMapping`

- **Fichier C#** : `CommonPb/MatchmakingRegionMapping.cs`
- **Descripteur** : aucun descripteur récupéré — noms proto dérivés du C# et marqués `†`
- **Usage client** : interne / hors enveloppe consumer
- **Champs** : 2

| # | Champ C# | Nom proto | Type proto | Type C# | Label | oneof |
|---:|---|---|---|---|---|---|
| 1 | `Country` | `country †` | `Country` | `Country` | singulier | — |
| 2 | `MatchmakingRegion` | `matchmaking_region †` | `Region` | `Region` | singulier | — |

### `MessageContext`

- **Fichier C#** : `CommonPb/MessageContext.cs`
- **Descripteur** : `common_pb.proto` (package `common_pb`) — apparié par tags
- **Usage client** : interne / hors enveloppe consumer
- **Champs** : 2

| # | Champ C# | Nom proto | Type proto | Type C# | Label | oneof |
|---:|---|---|---|---|---|---|
| 1 | `Id` | `id` | `uint64` | `ulong` | singulier | — |
| 2 | `Metadata` | `metadata` | `map<string, string>` | `MapField<String, String>` | map | — |

### `OnboardingGraduationConditions`

- **Fichier C#** : `CommonPb/OnboardingGraduationConditions.cs`
- **Descripteur** : aucun descripteur récupéré — noms proto dérivés du C# et marqués `†`
- **Usage client** : interne / hors enveloppe consumer
- **Champs** : 3

| # | Champ C# | Nom proto | Type proto | Type C# | Label | oneof |
|---:|---|---|---|---|---|---|
| 1 | `TotalRankedGamesPlayed` | `total_ranked_games_played †` | `uint64` | `ulong` | singulier | — |
| 2 | `ExternalRatingThreshold` | `external_rating_threshold †` | `int32` | `int` | singulier | — |
| 3 | `TotalGamesPlayed` | `total_games_played †` | `uint64` | `ulong` | singulier | — |

### `OnboardingGraduationConditionsConfig`

- **Fichier C#** : `CommonPb/OnboardingGraduationConditionsConfig.cs`
- **Descripteur** : aucun descripteur récupéré — noms proto dérivés du C# et marqués `†`
- **Usage client** : interne / hors enveloppe consumer
- **Champs** : 1

| # | Champ C# | Nom proto | Type proto | Type C# | Label | oneof |
|---:|---|---|---|---|---|---|
| 1 | `OnboardingGraduationConditions` | `onboarding_graduation_conditions †` | `OnboardingGraduationConditions` | `OnboardingGraduationConditions` | singulier | — |

### `PlayerGameHandle`

- **Fichier C#** : `CommonPb/PlayerGameHandle.cs`
- **Descripteur** : `common_pb.proto` (package `common_pb`) — apparié par tags
- **Usage client** : interne / hors enveloppe consumer
- **Champs** : 2

| # | Champ C# | Nom proto | Type proto | Type C# | Label | oneof |
|---:|---|---|---|---|---|---|
| 1 | `PlayerHandleWithName` | `player_handle_with_name` | `common_pb.PlayerHandleWithName` | `PlayerHandleWithName` | singulier | — |
| 2 | `AiProfileId` | `ai_profile_id` | `uint32` | `uint` | singulier | — |

### `PlayerHandle`

- **Fichier C#** : `CommonPb/PlayerHandle.cs`
- **Descripteur** : `common_pb.proto` (package `common_pb`) — apparié par tags
- **Usage client** : interne / hors enveloppe consumer
- **Champs** : 2

| # | Champ C# | Nom proto | Type proto | Type C# | Label | oneof |
|---:|---|---|---|---|---|---|
| 1 | `SteamId` | `steam_id` | `uint64` | `ulong` | singulier | — |
| 2 | `IsAliased` | `is_aliased` | `bool` | `bool` | singulier | — |

### `PlayerHandleWithName`

- **Fichier C#** : `CommonPb/PlayerHandleWithName.cs`
- **Descripteur** : `common_pb.proto` (package `common_pb`) — apparié par tags
- **Usage client** : interne / hors enveloppe consumer
- **Champs** : 4

| # | Champ C# | Nom proto | Type proto | Type C# | Label | oneof |
|---:|---|---|---|---|---|---|
| 1 | `PlayerHandle` | `player_handle` | `common_pb.PlayerHandle` | `PlayerHandle` | singulier | — |
| 2 | `PlayerName` | `player_name` | `string` | `string` | singulier | — |
| 3 | `PlayerNameLocKeyId` | `player_name_loc_key_id` | `int64` | `long` | singulier | — |
| 4 | `FilteredName` | `filtered_name` | `string` | `string` | singulier | — |

### `PlayerMatchmakingContext`

- **Fichier C#** : `CommonPb/PlayerMatchmakingContext.cs`
- **Descripteur** : `common_matchmaking_pb.proto` (package `common_pb`) — apparié par tags
- **Usage client** : interne / hors enveloppe consumer
- **Champs** : 2

| # | Champ C# | Nom proto | Type proto | Type C# | Label | oneof |
|---:|---|---|---|---|---|---|
| 1 | `PlayerGameHandle` | `player_game_handle` | `common_pb.PlayerGameHandle` | `PlayerGameHandle` | singulier | — |
| 2 | `Experiments` | `experiments` | `common_pb.ABetterChoiceExperiment` | `RepeatedField<ABetterChoiceExperiment>` | répété | — |

### `PlayerName`

- **Fichier C#** : `CommonPb/PlayerName.cs`
- **Descripteur** : aucun descripteur récupéré — noms proto dérivés du C# et marqués `†`
- **Usage client** : interne / hors enveloppe consumer
- **Champs** : 2

| # | Champ C# | Nom proto | Type proto | Type C# | Label | oneof |
|---:|---|---|---|---|---|---|
| 1 | `Category` | `category †` | `PlayerNameCategory` | `PlayerNameCategory` | singulier | — |
| 2 | `Name` | `name †` | `string` | `string` | singulier | — |

### `PlayerNameCategoryWeight`

- **Fichier C#** : `CommonPb/PlayerNameCategoryWeight.cs`
- **Descripteur** : aucun descripteur récupéré — noms proto dérivés du C# et marqués `†`
- **Usage client** : interne / hors enveloppe consumer
- **Champs** : 2

| # | Champ C# | Nom proto | Type proto | Type C# | Label | oneof |
|---:|---|---|---|---|---|---|
| 1 | `Category` | `category †` | `PlayerNameCategory` | `PlayerNameCategory` | singulier | — |
| 2 | `Weight` | `weight †` | `uint32` | `uint` | singulier | — |

### `PlayerNameCategoryWeightsByCountryCode`

- **Fichier C#** : `CommonPb/PlayerNameCategoryWeightsByCountryCode.cs`
- **Descripteur** : aucun descripteur récupéré — noms proto dérivés du C# et marqués `†`
- **Usage client** : interne / hors enveloppe consumer
- **Champs** : 2

| # | Champ C# | Nom proto | Type proto | Type C# | Label | oneof |
|---:|---|---|---|---|---|---|
| 1 | `Country` | `country †` | `Country` | `Country` | singulier | — |
| 2 | `Weights` | `weights †` | `PlayerNameCategoryWeight` | `RepeatedField<PlayerNameCategoryWeight>` | répété | — |

### `PlayerNameCategoryWeightsByRegion`

- **Fichier C#** : `CommonPb/PlayerNameCategoryWeightsByRegion.cs`
- **Descripteur** : aucun descripteur récupéré — noms proto dérivés du C# et marqués `†`
- **Usage client** : interne / hors enveloppe consumer
- **Champs** : 2

| # | Champ C# | Nom proto | Type proto | Type C# | Label | oneof |
|---:|---|---|---|---|---|---|
| 1 | `Region` | `region †` | `Region` | `Region` | singulier | — |
| 2 | `Weights` | `weights †` | `PlayerNameCategoryWeight` | `RepeatedField<PlayerNameCategoryWeight>` | répété | — |

### `PlayerProgression`

- **Fichier C#** : `CommonPb/PlayerProgression.cs`
- **Descripteur** : `common_reward_pb.proto` (package `common_pb`) — apparié par tags
- **Usage client** : interne / hors enveloppe consumer
- **Champs** : 6

| # | Champ C# | Nom proto | Type proto | Type C# | Label | oneof |
|---:|---|---|---|---|---|---|
| 1 | `ProvingGrounds` | `proving_grounds` | `common_pb.ProgressionState` | `ProgressionState` | singulier | — |
| 2 | `GlobalStatSource` | `global_stat_source` | `common_pb.StatSourceCollection` | `StatSourceCollection` | singulier | — |
| 3 | `CurrentSeason` | `current_season` | `common_pb.PlayerSeasonalProgression` | `PlayerSeasonalProgression` | singulier | — |
| 4 | `LastPlayedSeason` | `last_played_season` | `common_pb.PlayerSeasonalProgression` | `PlayerSeasonalProgression` | singulier | — |
| 5 | `DailyQuests` | `daily_quests` | `common_pb.DailyQuestProgression` | `RepeatedField<DailyQuestProgression>` | répété | — |
| 6 | `DailyLoginRewardTrack` | `daily_login_reward_track` | `common_pb.DailyLoginRewardTrackState` | `DailyLoginRewardTrackState` | singulier | — |

### `PlayerSeasonalProgression`

- **Fichier C#** : `CommonPb/PlayerSeasonalProgression.cs`
- **Descripteur** : `common_reward_pb.proto` (package `common_pb`) — apparié par tags
- **Usage client** : interne / hors enveloppe consumer
- **Champs** : 4

| # | Champ C# | Nom proto | Type proto | Type C# | Label | oneof |
|---:|---|---|---|---|---|---|
| 1 | `SeasonId` | `season_id` | `uint32` | `uint` | singulier | — |
| 2 | `BattlePass` | `battle_pass` | `common_pb.BattlePassState` | `BattlePassState` | singulier | — |
| 3 | `StatSource` | `stat_source` | `common_pb.StatSourceCollection` | `StatSourceCollection` | singulier | — |
| 4 | `WeeklyQuests` | `weekly_quests` | `common_pb.WeeklyQuestsProgression` | `RepeatedField<WeeklyQuestsProgression>` | répété | — |

### `PlayerSessionHandle`

- **Fichier C#** : `CommonPb/PlayerSessionHandle.cs`
- **Descripteur** : `common_pb.proto` (package `common_pb`) — apparié par tags
- **Usage client** : interne / hors enveloppe consumer
- **Champs** : 1

| # | Champ C# | Nom proto | Type proto | Type C# | Label | oneof |
|---:|---|---|---|---|---|---|
| 1 | `SessionId` | `session_id` | `string` | `string` | singulier | — |

### `PlayersQueuedTogether`

- **Fichier C#** : `CommonPb/PlayersQueuedTogether.cs`
- **Descripteur** : `common_game_pb.proto` (package `common_pb`) — apparié par tags
- **Usage client** : interne / hors enveloppe consumer
- **Champs** : 1

| # | Champ C# | Nom proto | Type proto | Type C# | Label | oneof |
|---:|---|---|---|---|---|---|
| 1 | `Players` | `players` | `common_pb.PlayerHandle` | `RepeatedField<PlayerHandle>` | répété | — |

### `ProbeConnectionNotification`

- **Fichier C#** : `CommonPb/ProbeConnectionNotification.cs`
- **Descripteur** : `common_server_pb.proto` (package `common_pb`) — apparié par tags
- **Usage client** : interne / hors enveloppe consumer
- **Champs** : 0

Message sans champ : marqueur de notification ou de réponse.

### `ProfileData`

- **Fichier C#** : `CommonPb/ProfileData.cs`
- **Descripteur** : `common_data_pb.proto` (package `common_pb`) — apparié par tags
- **Usage client** : interne / hors enveloppe consumer
- **Champs** : 16

| # | Champ C# | Nom proto | Type proto | Type C# | Label | oneof |
|---:|---|---|---|---|---|---|
| 1 | `Id` | `id` | `common_pb.ProfileId` | `ProfileId` | singulier | — |
| 2 | `Name` | `name` | `string` | `string` | singulier | — |
| 3 | `SteamId` | `steam_id` | `uint64` | `ulong` | singulier | — |
| 4 | `IsAlias` | `is_alias` | `bool` | `bool` | singulier | — |
| 5 | `Decks` | `decks` | `common_pb.Deck` | `RepeatedField<Deck>` | répété | — |
| 7 | `SelectedDeck` | `selected_deck` | `common_pb.Deck` | `Deck` | singulier | — |
| 8 | `LastSession` | `last_session` | `common_pb.ServiceHandle` | `ServiceHandle` | singulier | — |
| 9 | `ProfileLocks` | `profile_locks` | `common_pb.ProfileLocks` | `ProfileLocks` | singulier | — |
| 11 | `IsDeveloper` | `is_developer` | `bool` | `bool` | singulier | — |
| 12 | `Progression` | `progression` | `common_pb.PlayerProgression` | `PlayerProgression` | singulier | — |
| 13 | `MigrationVersion` | `migration_version` | `uint32` | `uint` | singulier | — |
| 14 | `SessionStart` | `session_start` | `common_pb.SessionTime` | `SessionTime` | singulier | — |
| 15 | `SessionEnd` | `session_end` | `common_pb.SessionTime` | `SessionTime` | singulier | — |
| 16 | `AccountData` | `account_data` | `common_pb.AccountData` | `AccountData` | singulier | — |
| 17 | `LastGameInfo` | `last_game_info` | `common_pb.GameConnectionInfo` | `GameConnectionInfo` | singulier | — |
| 18 | `CosmeticLoadout` | `cosmetic_loadout` | `common_pb.CosmeticLoadout` | `CosmeticLoadout` | singulier | — |

### `ProfileId`

- **Fichier C#** : `CommonPb/ProfileId.cs`
- **Descripteur** : `common_data_pb.proto` (package `common_pb`) — apparié par tags
- **Usage client** : interne / hors enveloppe consumer
- **Champs** : 1

| # | Champ C# | Nom proto | Type proto | Type C# | Label | oneof |
|---:|---|---|---|---|---|---|
| 1 | `ProfileId_` | `profile_id` | `string` | `string` | singulier | — |

### `ProfileLocks`

- **Fichier C#** : `CommonPb/ProfileLocks.cs`
- **Descripteur** : `common_data_pb.proto` (package `common_pb`) — apparié par tags
- **Usage client** : interne / hors enveloppe consumer
- **Champs** : 2

| # | Champ C# | Nom proto | Type proto | Type C# | Label | oneof |
|---:|---|---|---|---|---|---|
| 1 | `LoginLockMs` | `login_lock_ms` | `int64` | `long` | singulier | — |
| 2 | `ProgressionLockMs` | `progression_lock_ms` | `int64` | `long` | singulier | — |

### `ProgressionConfig`

- **Fichier C#** : `CommonPb/ProgressionConfig.cs`
- **Descripteur** : `common_reward_pb.proto` (package `common_pb`) — apparié par tags
- **Usage client** : interne / hors enveloppe consumer
- **Champs** : 2

| # | Champ C# | Nom proto | Type proto | Type C# | Label | oneof |
|---:|---|---|---|---|---|---|
| 1 | `Id` | `id` | `uint32` | `uint` | singulier | — |
| 2 | `Items` | `items` | `common_pb.ProgressionItemConfig` | `RepeatedField<ProgressionItemConfig>` | répété | — |

### `ProgressionCriteria`

- **Fichier C#** : `CommonPb/ProgressionCriteria.cs`
- **Descripteur** : `common_reward_pb.proto` (package `common_pb`) — apparié par tags
- **Usage client** : interne / hors enveloppe consumer
- **Champs** : 2

| # | Champ C# | Nom proto | Type proto | Type C# | Label | oneof |
|---:|---|---|---|---|---|---|
| 1 | `Operator` | `operator` | `common_pb.ProgressionOperator` | `ProgressionOperator` | singulier | — |
| 2 | `Criteria` | `criteria` | `common_pb.Criterion` | `RepeatedField<Criterion>` | répété | — |

### `ProgressionItemConfig`

- **Fichier C#** : `CommonPb/ProgressionItemConfig.cs`
- **Descripteur** : `common_reward_pb.proto` (package `common_pb`) — apparié par tags
- **Usage client** : interne / hors enveloppe consumer
- **Champs** : 3

| # | Champ C# | Nom proto | Type proto | Type C# | Label | oneof |
|---:|---|---|---|---|---|---|
| 1 | `Id` | `id` | `uint32` | `uint` | singulier | — |
| 2 | `Reward` | `reward` | `common_pb.Reward` | `Reward` | singulier | — |
| 3 | `Criteria` | `criteria` | `common_pb.ProgressionCriteria` | `ProgressionCriteria` | singulier | — |

### `ProgressionItemState`

- **Fichier C#** : `CommonPb/ProgressionItemState.cs`
- **Descripteur** : `common_reward_pb.proto` (package `common_pb`) — apparié par tags
- **Usage client** : interne / hors enveloppe consumer
- **Champs** : 5

| # | Champ C# | Nom proto | Type proto | Type C# | Label | oneof |
|---:|---|---|---|---|---|---|
| 1 | `Id` | `id` | `uint32` | `uint` | singulier | — |
| 2 | `State` | `state` | `common_pb.RewardState` | `RewardState` | singulier | — |
| 3 | `GrantedReward` | `granted_reward` | `common_pb.Reward` | `Reward` | singulier | — |
| 4 | `SteamRequestId` | `steam_request_id` | `uint64` | `ulong` | singulier | — |
| 5 | `UnixTimeSeconds` | `unix_time_seconds` | `int64` | `long` | singulier | — |

### `ProgressionKey`

- **Fichier C#** : `CommonPb/ProgressionKey.cs`
- **Descripteur** : `common_reward_pb.proto` (package `common_pb`) — apparié par tags
- **Usage client** : interne / hors enveloppe consumer
- **Champs** : 2

| # | Champ C# | Nom proto | Type proto | Type C# | Label | oneof |
|---:|---|---|---|---|---|---|
| 1 | `SeasonId` | `season_id` | `uint32` | `uint` | singulier | — |
| 2 | `ProgressionId` | `progression_id` | `uint32` | `uint` | singulier | — |

### `ProgressionManagementConfig`

- **Fichier C#** : `CommonPb/ProgressionManagementConfig.cs`
- **Descripteur** : aucun descripteur récupéré — noms proto dérivés du C# et marqués `†`
- **Usage client** : interne / hors enveloppe consumer
- **Champs** : 9

| # | Champ C# | Nom proto | Type proto | Type C# | Label | oneof |
|---:|---|---|---|---|---|---|
| 1 | `ProvingGrounds` | `proving_grounds †` | `ProvingGroundsManagementConfig` | `ProvingGroundsManagementConfig` | singulier | — |
| 2 | `SoftCurrencyBundleSizes` | `soft_currency_bundle_sizes †` | `SoftCurrencyGrantBundleSize` | `RepeatedField<SoftCurrencyGrantBundleSize>` | répété | — |
| 3 | `OnboardingGraduationConditionsConfig` | `onboarding_graduation_conditions_config †` | `OnboardingGraduationConditionsConfig` | `OnboardingGraduationConditionsConfig` | singulier | — |
| 4 | `SeasonManagement` | `season_management †` | `SeasonManagementConfig` | `SeasonManagementConfig` | singulier | — |
| 5 | `QueueRewardConditions` | `queue_reward_conditions †` | `MatchmakingQueueRewardConditions` | `RepeatedField<MatchmakingQueueRewardConditions>` | répété | — |
| 6 | `DailyQuestsManagement` | `daily_quests_management †` | `DailyQuestsManagementConfig` | `DailyQuestsManagementConfig` | singulier | — |
| 7 | `QuestConfigs` | `quest_configs †` | `QuestConfig` | `RepeatedField<QuestConfig>` | répété | — |
| 8 | `DailyLoginRewardsTrack` | `daily_login_rewards_track †` | `DailyLoginRewardTrackConfig` | `DailyLoginRewardTrackConfig` | singulier | — |
| 9 | `ProgressionConfigs` | `progression_configs †` | `ProgressionConfig` | `RepeatedField<ProgressionConfig>` | répété | — |

### `ProgressionRuntimeState`

- **Fichier C#** : `CommonPb/ProgressionRuntimeState.cs`
- **Descripteur** : `common_reward_pb.proto` (package `common_pb`) — apparié par tags
- **Usage client** : interne / hors enveloppe consumer
- **Champs** : 3

| # | Champ C# | Nom proto | Type proto | Type C# | Label | oneof |
|---:|---|---|---|---|---|---|
| 1 | `ProgressionConfig` | `progression_config` | `common_pb.ProgressionConfig` | `ProgressionConfig` | singulier | — |
| 2 | `ProgressionState` | `progression_state` | `common_pb.ProgressionState` | `ProgressionState` | singulier | — |
| 3 | `OptionalStatSource` | `optional_stat_source` | `common_pb.StatSourceCollection` | `StatSourceCollection` | singulier | — |

### `ProgressionState`

- **Fichier C#** : `CommonPb/ProgressionState.cs`
- **Descripteur** : `common_reward_pb.proto` (package `common_pb`) — apparié par tags
- **Usage client** : interne / hors enveloppe consumer
- **Champs** : 3

| # | Champ C# | Nom proto | Type proto | Type C# | Label | oneof |
|---:|---|---|---|---|---|---|
| 1 | `Key` | `key` | `common_pb.ProgressionKey` | `ProgressionKey` | singulier | — |
| 2 | `Items` | `items` | `common_pb.ProgressionItemState` | `RepeatedField<ProgressionItemState>` | répété | — |
| 3 | `SourceType` | `source_type` | `common_pb.ProgressionSourceType` | `ProgressionSourceType` | singulier | — |

### `ProvingGroundsManagementConfig`

- **Fichier C#** : `CommonPb/ProvingGroundsManagementConfig.cs`
- **Descripteur** : aucun descripteur récupéré — noms proto dérivés du C# et marqués `†`
- **Usage client** : interne / hors enveloppe consumer
- **Champs** : 1

| # | Champ C# | Nom proto | Type proto | Type C# | Label | oneof |
|---:|---|---|---|---|---|---|
| 1 | `AbGroups` | `ab_groups †` | `ABTestingGroupProvingGrounds` | `RepeatedField<ABTestingGroupProvingGrounds>` | répété | — |

### `QuestConfig`

- **Fichier C#** : `CommonPb/QuestConfig.cs`
- **Descripteur** : `common_reward_pb.proto` (package `common_pb`) — apparié par tags
- **Usage client** : interne / hors enveloppe consumer
- **Champs** : 4

| # | Champ C# | Nom proto | Type proto | Type C# | Label | oneof |
|---:|---|---|---|---|---|---|
| 1 | `Id` | `id` | `uint32` | `uint` | singulier | — |
| 2 | `Reward` | `reward` | `common_pb.Reward` | `RepeatedField<Reward>` | répété | — |
| 3 | `Criteria` | `criteria` | `common_pb.ProgressionCriteria` | `ProgressionCriteria` | singulier | — |
| 4 | `QueueType` | `queue_type` | `common_pb.GameMode` | `GameMode` | singulier | — |

### `QuestItemState`

- **Fichier C#** : `CommonPb/QuestItemState.cs`
- **Descripteur** : `common_reward_pb.proto` (package `common_pb`) — apparié par tags
- **Usage client** : interne / hors enveloppe consumer
- **Champs** : 4

| # | Champ C# | Nom proto | Type proto | Type C# | Label | oneof |
|---:|---|---|---|---|---|---|
| 1 | `State` | `state` | `common_pb.RewardState` | `RewardState` | singulier | — |
| 2 | `GrantedReward` | `granted_reward` | `common_pb.Reward` | `Reward` | singulier | — |
| 3 | `SteamRequestId` | `steam_request_id` | `uint64` | `ulong` | singulier | — |
| 4 | `UnixTimeSeconds` | `unix_time_seconds` | `int64` | `long` | singulier | — |

### `QuestKey`

- **Fichier C#** : `CommonPb/QuestKey.cs`
- **Descripteur** : `common_reward_pb.proto` (package `common_pb`) — apparié par tags
- **Usage client** : interne / hors enveloppe consumer
- **Champs** : 2

| # | Champ C# | Nom proto | Type proto | Type C# | Label | oneof |
|---:|---|---|---|---|---|---|
| 1 | `QuestId` | `quest_id` | `uint32` | `uint` | singulier | — |
| 2 | `QuestType` | `quest_type` | `common_pb.QuestType` | `QuestType` | singulier | — |

### `QuestProgression`

- **Fichier C#** : `CommonPb/QuestProgression.cs`
- **Descripteur** : `common_reward_pb.proto` (package `common_pb`) — apparié par tags
- **Usage client** : interne / hors enveloppe consumer
- **Champs** : 1

| # | Champ C# | Nom proto | Type proto | Type C# | Label | oneof |
|---:|---|---|---|---|---|---|
| 1 | `QuestState` | `quest_state` | `common_pb.QuestRuntimeState` | `QuestRuntimeState` | singulier | — |

### `QuestRuntimeState`

- **Fichier C#** : `CommonPb/QuestRuntimeState.cs`
- **Descripteur** : `common_reward_pb.proto` (package `common_pb`) — apparié par tags
- **Usage client** : interne / hors enveloppe consumer
- **Champs** : 3

| # | Champ C# | Nom proto | Type proto | Type C# | Label | oneof |
|---:|---|---|---|---|---|---|
| 1 | `QuestConfig` | `quest_config` | `common_pb.QuestConfig` | `QuestConfig` | singulier | — |
| 2 | `QuestState` | `quest_state` | `common_pb.QuestState` | `QuestState` | singulier | — |
| 3 | `OptionalStatSource` | `optional_stat_source` | `common_pb.StatSourceCollection` | `StatSourceCollection` | singulier | — |

### `QuestState`

- **Fichier C#** : `CommonPb/QuestState.cs`
- **Descripteur** : `common_reward_pb.proto` (package `common_pb`) — apparié par tags
- **Usage client** : interne / hors enveloppe consumer
- **Champs** : 4

| # | Champ C# | Nom proto | Type proto | Type C# | Label | oneof |
|---:|---|---|---|---|---|---|
| 1 | `InstanceId` | `instance_id` | `int64` | `long` | singulier | — |
| 2 | `Key` | `key` | `common_pb.QuestKey` | `QuestKey` | singulier | — |
| 3 | `Items` | `items` | `common_pb.QuestItemState` | `RepeatedField<QuestItemState>` | répété | — |
| 4 | `SourceType` | `source_type` | `common_pb.ProgressionSourceType` | `ProgressionSourceType` | singulier | — |

### `QuestStateAndStatSource`

- **Fichier C#** : `CommonPb/QuestStateAndStatSource.cs`
- **Descripteur** : `common_reward_pb.proto` (package `common_pb`) — apparié par tags
- **Usage client** : interne / hors enveloppe consumer
- **Champs** : 2

| # | Champ C# | Nom proto | Type proto | Type C# | Label | oneof |
|---:|---|---|---|---|---|---|
| 1 | `State` | `state` | `common_pb.QuestState` | `QuestState` | singulier | — |
| 2 | `StatSource` | `stat_source` | `common_pb.StatSourceCollection` | `StatSourceCollection` | singulier | — |

### `RatingsData`

- **Fichier C#** : `CommonPb/RatingsData.cs`
- **Descripteur** : `common_data_pb.proto` (package `common_pb`) — apparié par tags
- **Usage client** : interne / hors enveloppe consumer
- **Champs** : 3

| # | Champ C# | Nom proto | Type proto | Type C# | Label | oneof |
|---:|---|---|---|---|---|---|
| 1 | `Rating1V1` | `rating_1v1` | `common_pb.MatchmakingRating` | `MatchmakingRating` | singulier | — |
| 2 | `Rating2V2` | `rating_2v2` | `common_pb.MatchmakingRating` | `MatchmakingRating` | singulier | — |
| 3 | `Rating2VAI` | `rating_2vAI` | `common_pb.MatchmakingRating` | `MatchmakingRating` | singulier | — |

### `RecentGameHistory`

- **Fichier C#** : `CommonPb/RecentGameHistory.cs`
- **Descripteur** : `common_data_pb.proto` (package `common_pb`) — apparié par tags
- **Usage client** : interne / hors enveloppe consumer
- **Champs** : 1

| # | Champ C# | Nom proto | Type proto | Type C# | Label | oneof |
|---:|---|---|---|---|---|---|
| 1 | `RecentGames` | `recent_games` | `common_pb.GamePlayedRecord` | `RepeatedField<GamePlayedRecord>` | répété | — |

### `ReconcileProgressionRequest`

- **Fichier C#** : `CommonPb/ReconcileProgressionRequest.cs`
- **Descripteur** : `common_data_pb.proto` (package `common_pb`) — apparié par tags
- **Usage client** : interne / hors enveloppe consumer
- **Champs** : 4

| # | Champ C# | Nom proto | Type proto | Type C# | Label | oneof |
|---:|---|---|---|---|---|---|
| 1 | `PlayerHandle` | `player_handle` | `common_pb.PlayerHandle` | `PlayerHandle` | singulier | — |
| 2 | `FrontHandle` | `front_handle` | `common_pb.ServiceHandle` | `ServiceHandle` | singulier | — |
| 3 | `Region` | `region` | `common_pb.Region` | `Region` | singulier | — |
| 4 | `BiCommonFields` | `bi_common_fields` | `common_pb.BICommonFields` | `BICommonFields` | singulier | — |

### `ReconcileProgressionResponse`

- **Fichier C#** : `CommonPb/ReconcileProgressionResponse.cs`
- **Descripteur** : `common_data_pb.proto` (package `common_pb`) — apparié par tags
- **Usage client** : interne / hors enveloppe consumer
- **Champs** : 3

| # | Champ C# | Nom proto | Type proto | Type C# | Label | oneof |
|---:|---|---|---|---|---|---|
| 1 | `PlayerProgression` | `player_progression` | `common_pb.PlayerProgression` | `PlayerProgression` | singulier | — |
| 2 | `NewRewards` | `new_rewards` | `common_pb.GrantedNewReward` | `RepeatedField<GrantedNewReward>` | répété | — |
| 3 | `FeatureFlags` | `feature_flags` | `uint64` | `ulong` | singulier | — |

### `ReportPayNotification`

- **Fichier C#** : `CommonPb/ReportPayNotification.cs`
- **Descripteur** : `common_data_pb.proto` (package `common_pb`) — apparié par tags
- **Usage client** : interne / hors enveloppe consumer
- **Champs** : 3

| # | Champ C# | Nom proto | Type proto | Type C# | Label | oneof |
|---:|---|---|---|---|---|---|
| 1 | `PlayerHandle` | `player_handle` | `common_pb.PlayerHandle` | `PlayerHandle` | singulier | — |
| 2 | `PayAmount` | `pay_amount` | `int32` | `int` | singulier | — |
| 3 | `PayOrderId` | `pay_order_id` | `uint64` | `ulong` | singulier | — |

### `RestrictedPlayerNameConfig`

- **Fichier C#** : `CommonPb/RestrictedPlayerNameConfig.cs`
- **Descripteur** : aucun descripteur récupéré — noms proto dérivés du C# et marqués `†`
- **Usage client** : interne / hors enveloppe consumer
- **Champs** : 5

| # | Champ C# | Nom proto | Type proto | Type C# | Label | oneof |
|---:|---|---|---|---|---|---|
| 1 | `Names` | `names †` | `PlayerName` | `RepeatedField<PlayerName>` | répété | — |
| 2 | `CategoryWeights` | `category_weights †` | `PlayerNameCategoryWeightsByCountryCode` | `RepeatedField<PlayerNameCategoryWeightsByCountryCode>` | répété | — |
| 3 | `RestrictedRegions` | `restricted_regions †` | `Region` | `RepeatedField<Region>` | répété | — |
| 4 | `RestrictedCountryCodes` | `restricted_country_codes †` | `Country` | `RepeatedField<Country>` | répété | — |
| 5 | `DefaultWeights` | `default_weights †` | `PlayerNameCategoryWeight` | `RepeatedField<PlayerNameCategoryWeight>` | répété | — |

### `RestrictedRegionManagementConfig`

- **Fichier C#** : `CommonPb/RestrictedRegionManagementConfig.cs`
- **Descripteur** : aucun descripteur récupéré — noms proto dérivés du C# et marqués `†`
- **Usage client** : interne / hors enveloppe consumer
- **Champs** : 2

| # | Champ C# | Nom proto | Type proto | Type C# | Label | oneof |
|---:|---|---|---|---|---|---|
| 1 | `NameConfig` | `name_config †` | `RestrictedPlayerNameConfig` | `RestrictedPlayerNameConfig` | singulier | — |
| 2 | `RegionMapping` | `region_mapping †` | `MatchmakingRegionMapping` | `RepeatedField<MatchmakingRegionMapping>` | répété | — |

### `Reward`

- **Fichier C#** : `CommonPb/Reward.cs`
- **Descripteur** : `common_reward_pb.proto` (package `common_pb`) — apparié par tags
- **Usage client** : interne / hors enveloppe consumer
- **Champs** : 4

| # | Champ C# | Nom proto | Type proto | Type C# | Label | oneof |
|---:|---|---|---|---|---|---|
| 1 | `RewardType` | `reward_type` | `common_pb.RewardType` | `RewardType` | singulier | reward_item |
| 5 | `Entitlement` | `entitlement` | `common_pb.RewardItemEntitlementList` | `RewardItemEntitlementList` | singulier | reward_item |
| 6 | `FeatureUnlock` | `feature_unlock` | `common_pb.RewardItemFeatureUnlockList` | `RewardItemFeatureUnlockList` | singulier | reward_item |
| 7 | `Stats` | `stats` | `common_pb.RewardItemStatList` | `RewardItemStatList` | singulier | reward_item |

### `RewardItemEntitlement`

- **Fichier C#** : `CommonPb/RewardItemEntitlement.cs`
- **Descripteur** : `common_reward_pb.proto` (package `common_pb`) — apparié par tags
- **Usage client** : interne / hors enveloppe consumer
- **Champs** : 1

| # | Champ C# | Nom proto | Type proto | Type C# | Label | oneof |
|---:|---|---|---|---|---|---|
| 1 | `Id` | `id` | `uint32` | `uint` | singulier | — |

### `RewardItemEntitlementList`

- **Fichier C#** : `CommonPb/RewardItemEntitlementList.cs`
- **Descripteur** : `common_reward_pb.proto` (package `common_pb`) — apparié par tags
- **Usage client** : interne / hors enveloppe consumer
- **Champs** : 1

| # | Champ C# | Nom proto | Type proto | Type C# | Label | oneof |
|---:|---|---|---|---|---|---|
| 1 | `List` | `list` | `common_pb.RewardItemEntitlement` | `RepeatedField<RewardItemEntitlement>` | répété | — |

### `RewardItemFeatureUnlock`

- **Fichier C#** : `CommonPb/RewardItemFeatureUnlock.cs`
- **Descripteur** : `common_reward_pb.proto` (package `common_pb`) — apparié par tags
- **Usage client** : interne / hors enveloppe consumer
- **Champs** : 1

| # | Champ C# | Nom proto | Type proto | Type C# | Label | oneof |
|---:|---|---|---|---|---|---|
| 1 | `Feature` | `feature` | `common_pb.FeatureUnlockBit` | `FeatureUnlockBit` | singulier | — |

### `RewardItemFeatureUnlockList`

- **Fichier C#** : `CommonPb/RewardItemFeatureUnlockList.cs`
- **Descripteur** : `common_reward_pb.proto` (package `common_pb`) — apparié par tags
- **Usage client** : interne / hors enveloppe consumer
- **Champs** : 1

| # | Champ C# | Nom proto | Type proto | Type C# | Label | oneof |
|---:|---|---|---|---|---|---|
| 1 | `List` | `list` | `common_pb.RewardItemFeatureUnlock` | `RepeatedField<RewardItemFeatureUnlock>` | répété | — |

### `RewardItemStat`

- **Fichier C#** : `CommonPb/RewardItemStat.cs`
- **Descripteur** : `common_reward_pb.proto` (package `common_pb`) — apparié par tags
- **Usage client** : interne / hors enveloppe consumer
- **Champs** : 1

| # | Champ C# | Nom proto | Type proto | Type C# | Label | oneof |
|---:|---|---|---|---|---|---|
| 1 | `Stat` | `stat` | `common_pb.StatSource` | `StatSource` | singulier | — |

### `RewardItemStatList`

- **Fichier C#** : `CommonPb/RewardItemStatList.cs`
- **Descripteur** : `common_reward_pb.proto` (package `common_pb`) — apparié par tags
- **Usage client** : interne / hors enveloppe consumer
- **Champs** : 1

| # | Champ C# | Nom proto | Type proto | Type C# | Label | oneof |
|---:|---|---|---|---|---|---|
| 1 | `List` | `list` | `common_pb.RewardItemStat` | `RepeatedField<RewardItemStat>` | répété | — |

### `RolePermissions`

- **Fichier C#** : `CommonPb/RolePermissions.cs`
- **Descripteur** : `common_party_pb.proto` (package `common_pb`) — apparié par tags
- **Usage client** : interne / hors enveloppe consumer
- **Champs** : 2

| # | Champ C# | Nom proto | Type proto | Type C# | Label | oneof |
|---:|---|---|---|---|---|---|
| 1 | `Role` | `role` | `common_pb.LobbyRole` | `LobbyRole` | singulier | — |
| 2 | `AllowedActions` | `allowed_actions` | `common_pb.PermissionType` | `RepeatedField<PermissionType>` | répété | — |

### `SaveAccountSurveysCompletedRequest`

- **Fichier C#** : `CommonPb/SaveAccountSurveysCompletedRequest.cs`
- **Descripteur** : `common_server_pb.proto` (package `common_pb`) — apparié par tags
- **Usage client** : interne / hors enveloppe consumer
- **Champs** : 2

| # | Champ C# | Nom proto | Type proto | Type C# | Label | oneof |
|---:|---|---|---|---|---|---|
| 1 | `PlayerHandle` | `player_handle` | `common_pb.PlayerHandle` | `PlayerHandle` | singulier | — |
| 2 | `SurveysCompleted` | `surveys_completed` | `common_pb.SurveysCompleted` | `SurveysCompleted` | singulier | — |

### `SaveAccountSurveysCompletedResponse`

- **Fichier C#** : `CommonPb/SaveAccountSurveysCompletedResponse.cs`
- **Descripteur** : `common_server_pb.proto` (package `common_pb`) — apparié par tags
- **Usage client** : interne / hors enveloppe consumer
- **Champs** : 0

Message sans champ : marqueur de notification ou de réponse.

### `SaveCosmeticLoadoutRequest`

- **Fichier C#** : `CommonPb/SaveCosmeticLoadoutRequest.cs`
- **Descripteur** : `common_data_pb.proto` (package `common_pb`) — apparié par tags
- **Usage client** : interne / hors enveloppe consumer
- **Champs** : 2

| # | Champ C# | Nom proto | Type proto | Type C# | Label | oneof |
|---:|---|---|---|---|---|---|
| 1 | `PlayerHandle` | `player_handle` | `common_pb.PlayerHandle` | `PlayerHandle` | singulier | — |
| 2 | `CosmeticLoadout` | `cosmetic_loadout` | `common_pb.CosmeticLoadout` | `CosmeticLoadout` | singulier | — |

### `SaveCosmeticLoadoutResponse`

- **Fichier C#** : `CommonPb/SaveCosmeticLoadoutResponse.cs`
- **Descripteur** : `common_data_pb.proto` (package `common_pb`) — apparié par tags
- **Usage client** : interne / hors enveloppe consumer
- **Champs** : 0

Message sans champ : marqueur de notification ou de réponse.

### `SeasonConfig`

- **Fichier C#** : `CommonPb/SeasonConfig.cs`
- **Descripteur** : aucun descripteur récupéré — noms proto dérivés du C# et marqués `†`
- **Usage client** : interne / hors enveloppe consumer
- **Champs** : 2

| # | Champ C# | Nom proto | Type proto | Type C# | Label | oneof |
|---:|---|---|---|---|---|---|
| 1 | `SeasonId` | `season_id †` | `uint32` | `uint` | singulier | — |
| 2 | `BattlePass` | `battle_pass †` | `BattlePassConfig` | `BattlePassConfig` | singulier | — |

### `SeasonManagementConfig`

- **Fichier C#** : `CommonPb/SeasonManagementConfig.cs`
- **Descripteur** : aucun descripteur récupéré — noms proto dérivés du C# et marqués `†`
- **Usage client** : interne / hors enveloppe consumer
- **Champs** : 2

| # | Champ C# | Nom proto | Type proto | Type C# | Label | oneof |
|---:|---|---|---|---|---|---|
| 1 | `CurrentSeason` | `current_season †` | `SeasonConfig` | `SeasonConfig` | singulier | — |
| 2 | `WeeklyQuestsManagement` | `weekly_quests_management †` | `WeeklyQuestsManagementConfig` | `WeeklyQuestsManagementConfig` | singulier | — |

### `SeasonRuntimeState`

- **Fichier C#** : `CommonPb/SeasonRuntimeState.cs`
- **Descripteur** : `common_reward_pb.proto` (package `common_pb`) — apparié par tags
- **Usage client** : interne / hors enveloppe consumer
- **Champs** : 4

| # | Champ C# | Nom proto | Type proto | Type C# | Label | oneof |
|---:|---|---|---|---|---|---|
| 1 | `BattlePass` | `battle_pass` | `common_pb.BattlePassRuntimeState` | `BattlePassRuntimeState` | singulier | — |
| 2 | `SeasonId` | `season_id` | `uint32` | `uint` | singulier | — |
| 3 | `SeasonStatSource` | `season_stat_source` | `common_pb.StatSourceCollection` | `StatSourceCollection` | singulier | — |
| 4 | `WeeklyQuests` | `weekly_quests` | `common_pb.WeeklyQuestsRuntimeState` | `RepeatedField<WeeklyQuestsRuntimeState>` | répété | — |

### `ServerConfig`

- **Fichier C#** : `CommonPb/ServerConfig.cs`
- **Descripteur** : `common_pb.proto` (package `common_pb`) — apparié par tags
- **Usage client** : interne / hors enveloppe consumer
- **Champs** : 8

| # | Champ C# | Nom proto | Type proto | Type C# | Label | oneof |
|---:|---|---|---|---|---|---|
| 1 | `Name` | `name` | `string` | `string` | singulier | — |
| 2 | `Address` | `address` | `string` | `string` | singulier | — |
| 3 | `Port` | `port` | `int32` | `int` | singulier | — |
| 4 | `ServiceApiVersion` | `service_api_version` | `common_pb.VersionConfig` | `VersionConfig` | singulier | — |
| 5 | `BuildAllowList` | `build_allow_list` | `common_pb.VersionBuild` | `RepeatedField<VersionBuild>` | répété | — |
| 6 | `MinBuildVersion` | `min_build_version` | `common_pb.VersionBuild` | `VersionBuild` | singulier | — |
| 7 | `ServiceHandle` | `service_handle` | `common_pb.ServiceHandle` | `ServiceHandle` | singulier | — |
| 8 | `Region` | `region` | `common_pb.Region` | `Region` | singulier | — |

### `ServiceDataConfig`

- **Fichier C#** : `CommonPb/ServiceDataConfig.cs`
- **Descripteur** : aucun descripteur récupéré — noms proto dérivés du C# et marqués `†`
- **Usage client** : interne / hors enveloppe consumer
- **Champs** : 8

| # | Champ C# | Nom proto | Type proto | Type C# | Label | oneof |
|---:|---|---|---|---|---|---|
| 1 | `ProgressionConfig` | `progression_config †` | `ProgressionManagementConfig` | `ProgressionManagementConfig` | singulier | — |
| 2 | `FreeUnitRotationConfig` | `free_unit_rotation_config †` | `FreeUnitRotationManagementConfig` | `FreeUnitRotationManagementConfig` | singulier | — |
| 3 | `MatchmakingRegionConfig` | `matchmaking_region_config †` | `MatchmakingRegionManagementConfig` | `MatchmakingRegionManagementConfig` | singulier | — |
| 4 | `AiConfig` | `ai_config †` | `AIManagementConfig` | `AIManagementConfig` | singulier | — |
| 5 | `ServiceGeneralSettingsConfig` | `service_general_settings_config †` | `ServiceGeneralSettingsConfig` | `ServiceGeneralSettingsConfig` | singulier | — |
| 6 | `SocialLinkConfig` | `social_link_config †` | `SocialLinkConfig` | `SocialLinkConfig` | singulier | — |
| 7 | `SurveyConfig` | `survey_config †` | `SurveyManagementConfig` | `SurveyManagementConfig` | singulier | — |
| 8 | `RestrictedRegionConfig` | `restricted_region_config †` | `RestrictedRegionManagementConfig` | `RestrictedRegionManagementConfig` | singulier | — |

### `ServiceEventInformation`

- **Fichier C#** : `CommonPb/ServiceEventInformation.cs`
- **Descripteur** : `common_reward_pb.proto` (package `common_pb`) — apparié par tags
- **Usage client** : interne / hors enveloppe consumer
- **Champs** : 4

| # | Champ C# | Nom proto | Type proto | Type C# | Label | oneof |
|---:|---|---|---|---|---|---|
| 1 | `NextDailyLoginRewardUnixTimeSeconds` | `next_daily_login_reward_unix_time_seconds` | `int64` | `long` | singulier | — |
| 2 | `NextDailyQuestsUnixTimeSeconds` | `next_daily_quests_unix_time_seconds` | `int64` | `long` | singulier | — |
| 3 | `NextSeasonalQuestsUnixTimeSeconds` | `next_seasonal_quests_unix_time_seconds` | `int64` | `long` | singulier | — |
| 4 | `SurveyConfig` | `survey_config` | `common_pb.SurveyConfig` | `SurveyConfig` | singulier | — |

### `ServiceGeneralSettingsConfig`

- **Fichier C#** : `CommonPb/ServiceGeneralSettingsConfig.cs`
- **Descripteur** : aucun descripteur récupéré — noms proto dérivés du C# et marqués `†`
- **Usage client** : interne / hors enveloppe consumer
- **Champs** : 1

| # | Champ C# | Nom proto | Type proto | Type C# | Label | oneof |
|---:|---|---|---|---|---|---|
| 1 | `ServiceEventTimeOffsetSeconds` | `service_event_time_offset_seconds †` | `int64` | `long` | singulier | — |

### `ServiceHandle`

- **Fichier C#** : `CommonPb/ServiceHandle.cs`
- **Descripteur** : `common_pb.proto` (package `common_pb`) — apparié par tags
- **Usage client** : interne / hors enveloppe consumer
- **Champs** : 1

| # | Champ C# | Nom proto | Type proto | Type C# | Label | oneof |
|---:|---|---|---|---|---|---|
| 1 | `Handle` | `handle` | `string` | `string` | singulier | — |

### `SessionTime`

- **Fichier C#** : `CommonPb/SessionTime.cs`
- **Descripteur** : `common_data_pb.proto` (package `common_pb`) — apparié par tags
- **Usage client** : interne / hors enveloppe consumer
- **Champs** : 1

| # | Champ C# | Nom proto | Type proto | Type C# | Label | oneof |
|---:|---|---|---|---|---|---|
| 1 | `SessionTimeMs` | `session_time_ms` | `int64` | `long` | singulier | — |

### `SocialLinkConfig`

- **Fichier C#** : `CommonPb/SocialLinkConfig.cs`
- **Descripteur** : aucun descripteur récupéré — noms proto dérivés du C# et marqués `†`
- **Usage client** : interne / hors enveloppe consumer
- **Champs** : 1

| # | Champ C# | Nom proto | Type proto | Type C# | Label | oneof |
|---:|---|---|---|---|---|---|
| 1 | `RewardConfig` | `reward_config †` | `SocialLinkRewardConfig` | `SocialLinkRewardConfig` | singulier | — |

### `SocialLinkDrop`

- **Fichier C#** : `CommonPb/SocialLinkDrop.cs`
- **Descripteur** : `common_social_link_server_pb.proto` (package `common_pb`) — apparié par tags
- **Usage client** : interne / hors enveloppe consumer
- **Champs** : 2

| # | Champ C# | Nom proto | Type proto | Type C# | Label | oneof |
|---:|---|---|---|---|---|---|
| 1 | `DropId` | `drop_id` | `string` | `string` | singulier | — |
| 2 | `SocialRewardId` | `social_reward_id` | `uint32` | `uint` | singulier | — |

### `SocialLinkDropList`

- **Fichier C#** : `CommonPb/SocialLinkDropList.cs`
- **Descripteur** : `common_social_link_server_pb.proto` (package `common_pb`) — apparié par tags
- **Usage client** : interne / hors enveloppe consumer
- **Champs** : 3

| # | Champ C# | Nom proto | Type proto | Type C# | Label | oneof |
|---:|---|---|---|---|---|---|
| 1 | `SocialLinkType` | `social_link_type` | `common_pb.SocialLinkTypeFlag` | `SocialLinkTypeFlag` | singulier | — |
| 2 | `SocialAccountUserId` | `social_account_user_id` | `string` | `string` | singulier | — |
| 3 | `Drops` | `drops` | `common_pb.SocialLinkDrop` | `RepeatedField<SocialLinkDrop>` | répété | — |

### `SocialLinkReward`

- **Fichier C#** : `CommonPb/SocialLinkReward.cs`
- **Descripteur** : `common_data_pb.proto` (package `common_pb`) — apparié par tags
- **Usage client** : interne / hors enveloppe consumer
- **Champs** : 1

| # | Champ C# | Nom proto | Type proto | Type C# | Label | oneof |
|---:|---|---|---|---|---|---|
| 1 | `RewardState` | `reward_state` | `common_pb.SocialLinkRewardItemState` | `SocialLinkRewardItemState` | singulier | — |

### `SocialLinkRewardConfig`

- **Fichier C#** : `CommonPb/SocialLinkRewardConfig.cs`
- **Descripteur** : aucun descripteur récupéré — noms proto dérivés du C# et marqués `†`
- **Usage client** : interne / hors enveloppe consumer
- **Champs** : 1

| # | Champ C# | Nom proto | Type proto | Type C# | Label | oneof |
|---:|---|---|---|---|---|---|
| 1 | `RewardItems` | `reward_items †` | `SocialLinkRewardItemConfig` | `RepeatedField<SocialLinkRewardItemConfig>` | répété | — |

### `SocialLinkRewardItemConfig`

- **Fichier C#** : `CommonPb/SocialLinkRewardItemConfig.cs`
- **Descripteur** : aucun descripteur récupéré — noms proto dérivés du C# et marqués `†`
- **Usage client** : interne / hors enveloppe consumer
- **Champs** : 2

| # | Champ C# | Nom proto | Type proto | Type C# | Label | oneof |
|---:|---|---|---|---|---|---|
| 1 | `Id` | `id †` | `uint32` | `uint` | singulier | — |
| 2 | `Reward` | `reward †` | `Reward` | `Reward` | singulier | — |

### `SocialLinkRewardItemState`

- **Fichier C#** : `CommonPb/SocialLinkRewardItemState.cs`
- **Descripteur** : `common_reward_pb.proto` (package `common_pb`) — apparié par tags
- **Usage client** : interne / hors enveloppe consumer
- **Champs** : 7

| # | Champ C# | Nom proto | Type proto | Type C# | Label | oneof |
|---:|---|---|---|---|---|---|
| 1 | `SocialLinkType` | `social_link_type` | `common_pb.SocialLinkTypeFlag` | `SocialLinkTypeFlag` | singulier | — |
| 2 | `SocialLinkDropId` | `social_link_drop_id` | `string` | `string` | singulier | — |
| 3 | `Id` | `id` | `uint32` | `uint` | singulier | — |
| 4 | `State` | `state` | `common_pb.RewardState` | `RewardState` | singulier | — |
| 5 | `GrantedReward` | `granted_reward` | `common_pb.Reward` | `Reward` | singulier | — |
| 6 | `SteamRequestId` | `steam_request_id` | `uint64` | `ulong` | singulier | — |
| 7 | `UnixTimeSeconds` | `unix_time_seconds` | `int64` | `long` | singulier | — |

### `SoftCurrencyGrantBundleSize`

- **Fichier C#** : `CommonPb/SoftCurrencyGrantBundleSize.cs`
- **Descripteur** : aucun descripteur récupéré — noms proto dérivés du C# et marqués `†`
- **Usage client** : interne / hors enveloppe consumer
- **Champs** : 2

| # | Champ C# | Nom proto | Type proto | Type C# | Label | oneof |
|---:|---|---|---|---|---|---|
| 1 | `EntitlementId` | `entitlement_id †` | `uint32` | `uint` | singulier | — |
| 2 | `BundledAmount` | `bundled_amount †` | `uint32` | `uint` | singulier | — |

### `StatSource`

- **Fichier C#** : `CommonPb/StatSource.cs`
- **Descripteur** : `common_reward_pb.proto` (package `common_pb`) — apparié par tags
- **Usage client** : interne / hors enveloppe consumer
- **Champs** : 2

| # | Champ C# | Nom proto | Type proto | Type C# | Label | oneof |
|---:|---|---|---|---|---|---|
| 1 | `Stat` | `stat` | `common_pb.CriterionStat` | `CriterionStat` | singulier | — |
| 2 | `Value` | `value` | `uint64` | `ulong` | singulier | — |

### `StatSourceCollection`

- **Fichier C#** : `CommonPb/StatSourceCollection.cs`
- **Descripteur** : `common_reward_pb.proto` (package `common_pb`) — apparié par tags
- **Usage client** : interne / hors enveloppe consumer
- **Champs** : 3

| # | Champ C# | Nom proto | Type proto | Type C# | Label | oneof |
|---:|---|---|---|---|---|---|
| 1 | `SourceType` | `source_type` | `common_pb.ProgressionSourceType` | `ProgressionSourceType` | singulier | — |
| 2 | `SourceKey` | `source_key` | `common_pb.ProgressionKey` | `ProgressionKey` | singulier | — |
| 3 | `Stats` | `stats` | `common_pb.StatSource` | `RepeatedField<StatSource>` | répété | — |

### `SteamItem`

- **Fichier C#** : `CommonPb/SteamItem.cs`
- **Descripteur** : `common_pb.proto` (package `common_pb`) — apparié par tags
- **Usage client** : interne / hors enveloppe consumer
- **Champs** : 6

| # | Champ C# | Nom proto | Type proto | Type C# | Label | oneof |
|---:|---|---|---|---|---|---|
| 1 | `ItemId` | `item_id` | `uint64` | `ulong` | singulier | — |
| 2 | `OriginalItemId` | `original_item_id` | `uint64` | `ulong` | singulier | — |
| 3 | `ItemDefId` | `item_def_id` | `uint64` | `ulong` | singulier | — |
| 4 | `Quantity` | `quantity` | `uint64` | `ulong` | singulier | — |
| 5 | `Acquired` | `acquired` | `uint64` | `ulong` | singulier | — |
| 6 | `StateChangedTimestamp` | `state_changed_timestamp` | `uint64` | `ulong` | singulier | — |

### `SteamLoginRequestData`

- **Fichier C#** : `CommonPb/SteamLoginRequestData.cs`
- **Descripteur** : `common_data_pb.proto` (package `common_pb`) — apparié par tags
- **Usage client** : interne / hors enveloppe consumer
- **Champs** : 8

| # | Champ C# | Nom proto | Type proto | Type C# | Label | oneof |
|---:|---|---|---|---|---|---|
| 1 | `PlayerHandle` | `player_handle` | `common_pb.PlayerHandle` | `PlayerHandle` | singulier | — |
| 2 | `SteamAuthTicket` | `steam_auth_ticket` | `bytes` | `ByteString` | singulier | — |
| 3 | `Deck` | `deck` | `common_pb.Deck` | `Deck` | singulier | — |
| 4 | `ClientConfig` | `client_config` | `common_pb.ClientConfig` | `ClientConfig` | singulier | — |
| 5 | `PlayerName` | `player_name` | `string` | `string` | singulier | — |
| 6 | `Region` | `region` | `common_pb.Region` | `Region` | singulier | — |
| 7 | `Country` | `country` | `common_pb.Country` | `Country` | singulier | — |
| 8 | `LobbyGameDataHash` | `lobby_game_data_hash` | `string` | `string` | singulier | — |

### `SteamLoginResponseData`

- **Fichier C#** : `CommonPb/SteamLoginResponseData.cs`
- **Descripteur** : `common_data_pb.proto` (package `common_pb`) — apparié par tags
- **Usage client** : interne / hors enveloppe consumer
- **Champs** : 2

| # | Champ C# | Nom proto | Type proto | Type C# | Label | oneof |
|---:|---|---|---|---|---|---|
| 2 | `HttpResponseCode` | `http_response_code` | `uint32` | `uint` | singulier | — |
| 3 | `JudgeLoginData` | `judge_login_data` | `common_pb.JudgeLoginData` | `JudgeLoginData` | singulier | — |

### `SurveyCompletedState`

- **Fichier C#** : `CommonPb/SurveyCompletedState.cs`
- **Descripteur** : `common_data_pb.proto` (package `common_pb`) — apparié par tags
- **Usage client** : interne / hors enveloppe consumer
- **Champs** : 4

| # | Champ C# | Nom proto | Type proto | Type C# | Label | oneof |
|---:|---|---|---|---|---|---|
| 1 | `SurveyId` | `survey_id` | `string` | `string` | singulier | — |
| 2 | `SurveyLink` | `survey_link` | `string` | `string` | singulier | — |
| 3 | `UnixTimeSeconds` | `unix_time_seconds` | `int64` | `long` | singulier | — |
| 4 | `Completed` | `completed` | `bool` | `bool` | singulier | — |

### `SurveyConfig`

- **Fichier C#** : `CommonPb/SurveyConfig.cs`
- **Descripteur** : `common_pb.proto` (package `common_pb`) — apparié par tags
- **Usage client** : interne / hors enveloppe consumer
- **Champs** : 4

| # | Champ C# | Nom proto | Type proto | Type C# | Label | oneof |
|---:|---|---|---|---|---|---|
| 1 | `SurveyId` | `survey_id` | `string` | `string` | singulier | — |
| 2 | `SurveyUrl` | `survey_url` | `string` | `string` | singulier | — |
| 3 | `SurveyNumber` | `survey_number` | `common_pb.SurveyNumber` | `SurveyNumber` | singulier | — |
| 4 | `SurveyCriteria` | `survey_criteria` | `common_pb.SurveyCriteria` | `SurveyCriteria` | singulier | — |

### `SurveyCriteria`

- **Fichier C#** : `CommonPb/SurveyCriteria.cs`
- **Descripteur** : `common_pb.proto` (package `common_pb`) — apparié par tags
- **Usage client** : interne / hors enveloppe consumer
- **Champs** : 1

| # | Champ C# | Nom proto | Type proto | Type C# | Label | oneof |
|---:|---|---|---|---|---|---|
| 1 | `ProvingGroundsGamesWon` | `proving_grounds_games_won` | `uint64` | `ulong` | singulier | — |

### `SurveyEnvironmentConfig`

- **Fichier C#** : `CommonPb/SurveyEnvironmentConfig.cs`
- **Descripteur** : aucun descripteur récupéré — noms proto dérivés du C# et marqués `†`
- **Usage client** : interne / hors enveloppe consumer
- **Champs** : 8

| # | Champ C# | Nom proto | Type proto | Type C# | Label | oneof |
|---:|---|---|---|---|---|---|
| 1 | `Survey1A` | `survey1_a †` | `SurveyConfig` | `SurveyConfig` | singulier | — |
| 2 | `Survey1B` | `survey1_b †` | `SurveyConfig` | `SurveyConfig` | singulier | — |
| 3 | `Survey2` | `survey2 †` | `SurveyConfig` | `SurveyConfig` | singulier | — |
| 4 | `Survey3` | `survey3 †` | `SurveyConfig` | `SurveyConfig` | singulier | — |
| 5 | `DaysBetweenSurveys` | `days_between_surveys †` | `int64` | `long` | singulier | — |
| 6 | `GamesWonBeforeShowingFirstSurvey` | `games_won_before_showing_first_survey †` | `uint64` | `ulong` | singulier | — |
| 7 | `GamesWonBeforeShowingFirstSurveyRpb` | `games_won_before_showing_first_survey_rpb †` | `uint64` | `ulong` | singulier | — |
| 8 | `DaysBeforeSurvey1BShown` | `days_before_survey1_b_shown †` | `int64` | `long` | singulier | — |

### `SurveyManagementConfig`

- **Fichier C#** : `CommonPb/SurveyManagementConfig.cs`
- **Descripteur** : aucun descripteur récupéré — noms proto dérivés du C# et marqués `†`
- **Usage client** : interne / hors enveloppe consumer
- **Champs** : 2

| # | Champ C# | Nom proto | Type proto | Type C# | Label | oneof |
|---:|---|---|---|---|---|---|
| 1 | `Development` | `development †` | `SurveyEnvironmentConfig` | `SurveyEnvironmentConfig` | singulier | — |
| 2 | `Production` | `production †` | `SurveyEnvironmentConfig` | `SurveyEnvironmentConfig` | singulier | — |

### `SurveysCompleted`

- **Fichier C#** : `CommonPb/SurveysCompleted.cs`
- **Descripteur** : `common_data_pb.proto` (package `common_pb`) — apparié par tags
- **Usage client** : interne / hors enveloppe consumer
- **Champs** : 3

| # | Champ C# | Nom proto | Type proto | Type C# | Label | oneof |
|---:|---|---|---|---|---|---|
| 1 | `Survey1` | `survey_1` | `common_pb.SurveyCompletedState` | `SurveyCompletedState` | singulier | — |
| 2 | `Survey2` | `survey_2` | `common_pb.SurveyCompletedState` | `SurveyCompletedState` | singulier | — |
| 3 | `Survey3` | `survey_3` | `common_pb.SurveyCompletedState` | `SurveyCompletedState` | singulier | — |

### `TechTimestamp`

- **Fichier C#** : `CommonPb/TechTimestamp.cs`
- **Descripteur** : `common_data_pb.proto` (package `common_pb`) — apparié par tags
- **Usage client** : interne / hors enveloppe consumer
- **Champs** : 3

| # | Champ C# | Nom proto | Type proto | Type C# | Label | oneof |
|---:|---|---|---|---|---|---|
| 1 | `TechBuilding` | `tech_building` | `common_pb.TechBuilding` | `TechBuilding` | singulier | — |
| 2 | `TechTier` | `tech_tier` | `common_pb.TechTier` | `TechTier` | singulier | — |
| 3 | `Frame` | `frame` | `int32` | `int` | singulier | — |

### `UnlockProgressionNotification`

- **Fichier C#** : `CommonPb/UnlockProgressionNotification.cs`
- **Descripteur** : `common_server_pb.proto` (package `common_pb`) — apparié par tags
- **Usage client** : interne / hors enveloppe consumer
- **Champs** : 1

| # | Champ C# | Nom proto | Type proto | Type C# | Label | oneof |
|---:|---|---|---|---|---|---|
| 1 | `PlayerHandle` | `player_handle` | `common_pb.PlayerHandle` | `PlayerHandle` | singulier | — |

### `UnlockSocialAccountLinkNotification`

- **Fichier C#** : `CommonPb/UnlockSocialAccountLinkNotification.cs`
- **Descripteur** : `common_social_link_server_pb.proto` (package `common_pb`) — apparié par tags
- **Usage client** : interne / hors enveloppe consumer
- **Champs** : 1

| # | Champ C# | Nom proto | Type proto | Type C# | Label | oneof |
|---:|---|---|---|---|---|---|
| 1 | `PlayerHandle` | `player_handle` | `common_pb.PlayerHandle` | `PlayerHandle` | singulier | — |

### `UnreleasedGameDataConfig`

- **Fichier C#** : `CommonPb/UnreleasedGameDataConfig.cs`
- **Descripteur** : aucun descripteur récupéré — noms proto dérivés du C# et marqués `†`
- **Usage client** : interne / hors enveloppe consumer
- **Champs** : 1

| # | Champ C# | Nom proto | Type proto | Type C# | Label | oneof |
|---:|---|---|---|---|---|---|
| 1 | `Units` | `units †` | `uint32` | `RepeatedField<UInt32>` | répété | — |

### `ValidateJudgeLoginRequest`

- **Fichier C#** : `CommonPb/ValidateJudgeLoginRequest.cs`
- **Descripteur** : `common_data_pb.proto` (package `common_pb`) — apparié par tags
- **Usage client** : interne / hors enveloppe consumer
- **Champs** : 3

| # | Champ C# | Nom proto | Type proto | Type C# | Label | oneof |
|---:|---|---|---|---|---|---|
| 1 | `PlayerHandle` | `player_handle` | `common_pb.PlayerHandle` | `PlayerHandle` | singulier | — |
| 2 | `Country` | `country` | `common_pb.Country` | `Country` | singulier | — |
| 3 | `Locale` | `locale` | `string` | `string` | singulier | — |

### `ValidateJudgeLoginResponse`

- **Fichier C#** : `CommonPb/ValidateJudgeLoginResponse.cs`
- **Descripteur** : `common_data_pb.proto` (package `common_pb`) — apparié par tags
- **Usage client** : interne / hors enveloppe consumer
- **Champs** : 4

| # | Champ C# | Nom proto | Type proto | Type C# | Label | oneof |
|---:|---|---|---|---|---|---|
| 1 | `AisCountry` | `ais_country` | `string` | `string` | singulier | — |
| 2 | `IsAdult` | `is_adult` | `bool` | `bool` | singulier | — |
| 3 | `EnabledConfig` | `enabled_config` | `common_pb.AIS_EnabledConf` | `AIS_EnabledConf` | singulier | — |
| 4 | `GameTrackingReport` | `game_tracking_report` | `common_pb.AIS_GameTrackingReport` | `AIS_GameTrackingReport` | singulier | — |

### `VersionBuild`

- **Fichier C#** : `CommonPb/VersionBuild.cs`
- **Descripteur** : `common_pb.proto` (package `common_pb`) — apparié par tags
- **Usage client** : interne / hors enveloppe consumer
- **Champs** : 1

| # | Champ C# | Nom proto | Type proto | Type C# | Label | oneof |
|---:|---|---|---|---|---|---|
| 1 | `Build` | `build` | `string` | `string` | singulier | — |

### `VersionConfig`

- **Fichier C#** : `CommonPb/VersionConfig.cs`
- **Descripteur** : `common_pb.proto` (package `common_pb`) — apparié par tags
- **Usage client** : interne / hors enveloppe consumer
- **Champs** : 3

| # | Champ C# | Nom proto | Type proto | Type C# | Label | oneof |
|---:|---|---|---|---|---|---|
| 1 | `Major` | `major` | `int32` | `int` | singulier | — |
| 2 | `Minor` | `minor` | `int32` | `int` | singulier | — |
| 3 | `Patch` | `patch` | `int32` | `int` | singulier | — |

### `VersionResponse`

- **Fichier C#** : `CommonPb/VersionResponse.cs`
- **Descripteur** : `common_pb.proto` (package `common_pb`) — apparié par tags
- **Usage client** : interne / hors enveloppe consumer
- **Champs** : 4

| # | Champ C# | Nom proto | Type proto | Type C# | Label | oneof |
|---:|---|---|---|---|---|---|
| 1 | `ApiVersionOk` | `api_version_ok` | `bool` | `bool` | singulier | — |
| 3 | `BuildVersionOk` | `build_version_ok` | `bool` | `bool` | singulier | — |
| 5 | `ServerApiVersion` | `server_api_version` | `common_pb.VersionConfig` | `VersionConfig` | singulier | — |
| 6 | `ServerAllowedBuildVersions` | `server_allowed_build_versions` | `common_pb.VersionBuild` | `RepeatedField<VersionBuild>` | répété | — |

### `WeeklyQuestsConfig`

- **Fichier C#** : `CommonPb/WeeklyQuestsConfig.cs`
- **Descripteur** : aucun descripteur récupéré — noms proto dérivés du C# et marqués `†`
- **Usage client** : interne / hors enveloppe consumer
- **Champs** : 3

| # | Champ C# | Nom proto | Type proto | Type C# | Label | oneof |
|---:|---|---|---|---|---|---|
| 1 | `AbGroups` | `ab_groups †` | `ABTestingGroupQuestIds` | `RepeatedField<ABTestingGroupQuestIds>` | répété | — |
| 2 | `UnixTimeStartSeconds` | `unix_time_start_seconds †` | `int64` | `long` | singulier | — |
| 3 | `WeeklyId` | `weekly_id †` | `uint32` | `uint` | singulier | — |

### `WeeklyQuestsManagementConfig`

- **Fichier C#** : `CommonPb/WeeklyQuestsManagementConfig.cs`
- **Descripteur** : aucun descripteur récupéré — noms proto dérivés du C# et marqués `†`
- **Usage client** : interne / hors enveloppe consumer
- **Champs** : 1

| # | Champ C# | Nom proto | Type proto | Type C# | Label | oneof |
|---:|---|---|---|---|---|---|
| 1 | `WeeklyQuests` | `weekly_quests †` | `WeeklyQuestsConfig` | `RepeatedField<WeeklyQuestsConfig>` | répété | — |

### `WeeklyQuestsProgression`

- **Fichier C#** : `CommonPb/WeeklyQuestsProgression.cs`
- **Descripteur** : `common_reward_pb.proto` (package `common_pb`) — apparié par tags
- **Usage client** : interne / hors enveloppe consumer
- **Champs** : 2

| # | Champ C# | Nom proto | Type proto | Type C# | Label | oneof |
|---:|---|---|---|---|---|---|
| 1 | `Quests` | `quests` | `common_pb.QuestStateAndStatSource` | `RepeatedField<QuestStateAndStatSource>` | répété | — |
| 2 | `WeeklyId` | `weekly_id` | `uint32` | `uint` | singulier | — |

### `WeeklyQuestsRuntimeState`

- **Fichier C#** : `CommonPb/WeeklyQuestsRuntimeState.cs`
- **Descripteur** : `common_reward_pb.proto` (package `common_pb`) — apparié par tags
- **Usage client** : interne / hors enveloppe consumer
- **Champs** : 1

| # | Champ C# | Nom proto | Type proto | Type C# | Label | oneof |
|---:|---|---|---|---|---|---|
| 1 | `Quests` | `quests` | `common_pb.QuestRuntimeState` | `RepeatedField<QuestRuntimeState>` | répété | — |

## Énumérations

### `ABTestingGroup`

- **Fichier C#** : `ABTestingGroup.cs`
- **Descripteur** : `common_pb.proto`
- **Valeurs** : 3

| Nombre | Valeur C# | Libellé proto |
|---:|---|---|
| 0 | `_0` | `AB_TESTING_GROUP_0` |
| 1 | `_1` | `AB_TESTING_GROUP_1` |
| 2 | `_2` | `AB_TESTING_GROUP_2` |

### `AIReason`

- **Fichier C#** : `AIReason.cs`
- **Descripteur** : `common_server_pb.proto`
- **Valeurs** : 7

| Nombre | Valeur C# | Libellé proto |
|---:|---|---|
| 0 | `None` | `AI_REASON_NONE` |
| 1 | `InPg` | `AI_REASON_IN_PG` |
| 2 | `FirstPostPgGame` | `AI_REASON_FIRST_POST_PG_GAME` |
| 3 | `LosingStreak` | `AI_REASON_LOSING_STREAK` |
| 4 | `FtueWinRateBoost` | `AI_REASON_FTUE_WIN_RATE_BOOST` |
| 5 | `LadderWinRateBoost` | `AI_REASON_LADDER_WIN_RATE_BOOST` |
| 6 | `LongQueueTime` | `AI_REASON_LONG_QUEUE_TIME` |

### `AIS_FactType`

- **Fichier C#** : `AIS_FactType.cs`
- **Descripteur** : `common_data_pb.proto`
- **Valeurs** : 8

| Nombre | Valeur C# | Libellé proto |
|---:|---|---|
| 0 | `None` | `AIS_FACT_TYPE_NONE` |
| 1 | `Alert` | `AIS_FACT_TYPE_ALERT` |
| 2 | `ForceLogout` | `AIS_FACT_TYPE_FORCE_LOGOUT` |
| 3 | `JudgeTimingOutOfTime` | `AIS_FACT_TYPE_JUDGE_TIMING_OUT_OF_TIME` |
| 7 | `JudgePayLimitReached` | `AIS_FACT_TYPE_JUDGE_PAY_LIMIT_REACHED` |
| 11 | `JudgeTimingStart` | `AIS_FACT_TYPE_JUDGE_TIMING_START` |
| 12 | `JudgeTimingHeartbeat` | `AIS_FACT_TYPE_JUDGE_TIMING_HEARTBEAT` |
| 13 | `JudgeTimingEnd` | `AIS_FACT_TYPE_JUDGE_TIMING_END` |

### `AIS_ReportDataStatusType`

- **Fichier C#** : `AIS_ReportDataStatusType.cs`
- **Descripteur** : `common_data_pb.proto`
- **Valeurs** : 3

| Nombre | Valeur C# | Libellé proto |
|---:|---|---|
| 0 | `Disabled` | `AIS_REPORT_DATA_STATUS_TYPE_DISABLED` |
| 1 | `DataCalculating` | `AIS_REPORT_DATA_STATUS_TYPE_DATA_CALCULATING` |
| 2 | `DataCompleted` | `AIS_REPORT_DATA_STATUS_TYPE_DATA_COMPLETED` |

### `AIS_TrackingReportPeriodType`

- **Fichier C#** : `AIS_TrackingReportPeriodType.cs`
- **Descripteur** : `common_data_pb.proto`
- **Valeurs** : 2

| Nombre | Valeur C# | Libellé proto |
|---:|---|---|
| 0 | `Default` | `AIS_TRACKING_REPORT_PERIOD_TYPE_DEFAULT` |
| 1 | `LastMonth` | `AIS_TRACKING_REPORT_PERIOD_TYPE_LAST_MONTH` |

### `BuildRelease`

- **Fichier C#** : `BuildRelease.cs`
- **Descripteur** : `common_pb.proto`
- **Valeurs** : 5

| Nombre | Valeur C# | Libellé proto |
|---:|---|---|
| 0 | `Internal` | `BUILD_RELEASE_INTERNAL` |
| 3 | `Cbt3` | `BUILD_RELEASE_CBT3` |
| 4 | `Nextfest` | `BUILD_RELEASE_NEXTFEST` |
| 5 | `Ob` | `BUILD_RELEASE_OB` |
| 6 | `PostOb` | `BUILD_RELEASE_POST_OB` |

### `CriterionOperator`

- **Fichier C#** : `CriterionOperator.cs`
- **Descripteur** : `common_reward_pb.proto`
- **Valeurs** : 1

| Nombre | Valeur C# | Libellé proto |
|---:|---|---|
| 0 | `EqualToOrGreaterThan` | `CRITERION_OPERATOR_EQUAL_TO_OR_GREATER_THAN` |

### `CriterionStatType`

- **Fichier C#** : `CriterionStatType.cs`
- **Descripteur** : `common_reward_pb.proto`
- **Valeurs** : 21

| Nombre | Valeur C# | Libellé proto |
|---:|---|---|
| 0 | `CriterionStatTotalRankedGamesWon` | `CRITERION_STAT_TOTAL_RANKED_GAMES_WON` |
| 1 | `CriterionStatTotalRankedGamesPlayed` | `CRITERION_STAT_TOTAL_RANKED_GAMES_PLAYED` |
| 2 | `CriterionStatTotalXpEarned` | `CRITERION_STAT_TOTAL_XP_EARNED` |
| 3 | `CriterionStatSimPrimaryResourceGathered` | `CRITERION_STAT_SIM_PRIMARY_RESOURCE_GATHERED` |
| 4 | `CriterionStatSimSecondaryResourceGathered` | `CRITERION_STAT_SIM_SECONDARY_RESOURCE_GATHERED` |
| 5 | `CriterionStatSimFoundry` | `CRITERION_STAT_SIM_FOUNDRY` |
| 6 | `CriterionStatSimAdvancedFoundry` | `CRITERION_STAT_SIM_ADVANCED_FOUNDRY` |
| 7 | `CriterionStatSimStarforge` | `CRITERION_STAT_SIM_STARFORGE` |
| 8 | `CriterionStatSimAdvancedStarforge` | `CRITERION_STAT_SIM_ADVANCED_STARFORGE` |
| 9 | `CriterionStatSimTotalUnitKills` | `CRITERION_STAT_SIM_TOTAL_UNIT_KILLS` |
| 10 | `CriterionStatSimTotalExpansionKills` | `CRITERION_STAT_SIM_TOTAL_EXPANSION_KILLS` |
| 11 | `CriterionStatSimTotalWorkerKills` | `CRITERION_STAT_SIM_TOTAL_WORKER_KILLS` |
| 12 | `CriterionStatSimTotalUnitLosses` | `CRITERION_STAT_SIM_TOTAL_UNIT_LOSSES` |
| 13 | `CriterionStatSimTotalExpansionLosses` | `CRITERION_STAT_SIM_TOTAL_EXPANSION_LOSSES` |
| 14 | `CriterionStatSimTotalWorkerLosses` | `CRITERION_STAT_SIM_TOTAL_WORKER_LOSSES` |
| 15 | `CriterionStatSimTotalUnitsBuilt` | `CRITERION_STAT_SIM_TOTAL_UNITS_BUILT` |
| 16 | `CriterionStatSimTotalExpansionsBuilt` | `CRITERION_STAT_SIM_TOTAL_EXPANSIONS_BUILT` |
| 17 | `CriterionStatSimTotalTechUps` | `CRITERION_STAT_SIM_TOTAL_TECH_UPS` |
| 18 | `CriterionStatTotalPgGamesWonFtueOnly` | `CRITERION_STAT_TOTAL_PG_GAMES_WON_FTUE_ONLY` |
| 19 | `CriterionStatTotalPgGamesPlayedFtueOnly` | `CRITERION_STAT_TOTAL_PG_GAMES_PLAYED_FTUE_ONLY` |
| 20 | `CriterionStatTotalGamesPlayedFtueOnly` | `CRITERION_STAT_TOTAL_GAMES_PLAYED_FTUE_ONLY` |

### `Emotion`

- **Fichier C#** : `Emotion.cs`
- **Descripteur** : `common_pb.proto`
- **Valeurs** : 4

| Nombre | Valeur C# | Libellé proto |
|---:|---|---|
| 0 | `Default` | `DEFAULT` |
| 1 | `Happy` | `HAPPY` |
| 2 | `Mad` | `MAD` |
| 3 | `Special` | `SPECIAL` |

### `Error`

- **Fichier C#** : `Error.cs`
- **Descripteur** : `common_errors_pb.proto`
- **Valeurs** : 9

| Nombre | Valeur C# | Libellé proto |
|---:|---|---|
| 0 | `Ok` | `ERROR_OK` |
| 1 | `Timeout` | `ERROR_TIMEOUT` |
| 2 | `GeneralFailure` | `ERROR_GENERAL_FAILURE` |
| 3 | `Backoff` | `ERROR_BACKOFF` |
| 4 | `UnderMaintenance` | `ERROR_UNDER_MAINTENANCE` |
| 5 | `ServiceDraining` | `ERROR_SERVICE_DRAINING` |
| 6 | `DataLocked` | `ERROR_DATA_LOCKED` |
| 7 | `ConnectionIdle` | `ERROR_CONNECTION_IDLE` |
| 8 | `DuplicateLogin` | `ERROR_DUPLICATE_LOGIN` |

### `FeatureUnlockBit`

- **Fichier C#** : `FeatureUnlockBit.cs`
- **Descripteur** : `common_reward_pb.proto`
- **Valeurs** : 6

| Nombre | Valeur C# | Libellé proto |
|---:|---|---|
| 0 | `ProvingGroundsComplete` | `FEATURE_UNLOCK_BIT_PROVING_GROUNDS_COMPLETE` |
| 1 | `Tutorial01Complete` | `FEATURE_UNLOCK_BIT_TUTORIAL01_COMPLETE` |
| 2 | `Tutorial02Complete` | `FEATURE_UNLOCK_BIT_TUTORIAL02_COMPLETE` |
| 3 | `OnboardingExperienceComplete` | `FEATURE_UNLOCK_BIT_ONBOARDING_EXPERIENCE_COMPLETE` |
| 4 | `VipAccount` | `FEATURE_UNLOCK_BIT_VIP_ACCOUNT` |
| 5 | `RbpAccount` | `FEATURE_UNLOCK_BIT_RBP_ACCOUNT` |

### `GameAnalyticsStatType`

- **Fichier C#** : `GameAnalyticsStatType.cs`
- **Descripteur** : `common_reward_pb.proto`
- **Valeurs** : 10

| Nombre | Valeur C# | Libellé proto |
|---:|---|---|
| 0 | `GameAnalyticsStatTotalArmyActions` | `GAME_ANALYTICS_STAT_TOTAL_ARMY_ACTIONS` |
| 1 | `GameAnalyticsStatMaxArmySupply` | `GAME_ANALYTICS_STAT_MAX_ARMY_SUPPLY` |
| 2 | `GameAnalyticsStatPrimaryResourceSpent` | `GAME_ANALYTICS_STAT_PRIMARY_RESOURCE_SPENT` |
| 3 | `GameAnalyticsStatSecondaryResourceSpent` | `GAME_ANALYTICS_STAT_SECONDARY_RESOURCE_SPENT` |
| 4 | `GameAnalyticsStatFinalArmySupply` | `GAME_ANALYTICS_STAT_FINAL_ARMY_SUPPLY` |
| 5 | `GameAnalyticsStatUnitsBuiltSubindex` | `GAME_ANALYTICS_STAT_UNITS_BUILT_SUBINDEX` |
| 6 | `GameAnalyticsStatUnitsKilledSubindex` | `GAME_ANALYTICS_STAT_UNITS_KILLED_SUBINDEX` |
| 7 | `GameAnalyticsStatUnitsLostSubindex` | `GAME_ANALYTICS_STAT_UNITS_LOST_SUBINDEX` |
| 8 | `GameAnalyticsStatEffectiveArmyActions` | `GAME_ANALYTICS_STAT_EFFECTIVE_ARMY_ACTIONS` |
| 9 | `GameAnalyticsStatAbilityUseSubindex` | `GAME_ANALYTICS_STAT_ABILITY_USE_SUBINDEX` |

### `GameMode`

- **Fichier C#** : `GameMode.cs`
- **Descripteur** : `common_pb.proto`
- **Valeurs** : 7

| Nombre | Valeur C# | Libellé proto |
|---:|---|---|
| 0 | `ModeNone` | `MODE_NONE` |
| 1 | `Mode1V1` | `MODE_1V1` |
| 2 | `Mode2V2` | `MODE_2V2` |
| 3 | `ModeFtue` | `MODE_FTUE` |
| 4 | `Mode1Vai` | `MODE_1VAI` |
| 5 | `Mode2Vai` | `MODE_2VAI` |
| 100 | `ModeTempFtueTutorial2` | `MODE_TEMP_FTUE_TUTORIAL2` |

### `IntelligenceBarAction`

- **Fichier C#** : `IntelligenceBarAction.cs`
- **Descripteur** : `common_data_pb.proto`
- **Valeurs** : 2

| Nombre | Valeur C# | Libellé proto |
|---:|---|---|
| 0 | `Hide` | `INTELLIGENCE_BAR_ACTION_HIDE` |
| 1 | `Show` | `INTELLIGENCE_BAR_ACTION_SHOW` |

### `LobbyRole`

- **Fichier C#** : `LobbyRole.cs`
- **Descripteur** : `common_party_pb.proto`
- **Valeurs** : 3

| Nombre | Valeur C# | Libellé proto |
|---:|---|---|
| 0 | `None` | `LOBBY_ROLE_NONE` |
| 1 | `Player` | `LOBBY_ROLE_PLAYER` |
| 2 | `Spectator` | `LOBBY_ROLE_SPECTATOR` |

### `LobbyStatus`

- **Fichier C#** : `LobbyStatus.cs`
- **Descripteur** : `common_party_pb.proto`
- **Valeurs** : 6

| Nombre | Valeur C# | Libellé proto |
|---:|---|---|
| 0 | `None` | `LOBBY_STATUS_NONE` |
| 1 | `Open` | `LOBBY_STATUS_OPEN` |
| 2 | `Full` | `LOBBY_STATUS_FULL` |
| 3 | `Closed` | `LOBBY_STATUS_CLOSED` |
| 4 | `GameReadyToStart` | `LOBBY_STATUS_GAME_READY_TO_START` |
| 5 | `GameStarting` | `LOBBY_STATUS_GAME_STARTING` |

### `MatchmakingLeague`

- **Fichier C#** : `MatchmakingLeague.cs`
- **Descripteur** : `common_pb.proto`
- **Valeurs** : 9

| Nombre | Valeur C# | Libellé proto |
|---:|---|---|
| 0 | `None` | `MATCHMAKING_LEAGUE_NONE` |
| 1 | `Iron` | `MATCHMAKING_LEAGUE_IRON` |
| 2 | `Bronze` | `MATCHMAKING_LEAGUE_BRONZE` |
| 3 | `Silver` | `MATCHMAKING_LEAGUE_SILVER` |
| 4 | `Gold` | `MATCHMAKING_LEAGUE_GOLD` |
| 5 | `Platinum` | `MATCHMAKING_LEAGUE_PLATINUM` |
| 6 | `Emerald` | `MATCHMAKING_LEAGUE_EMERALD` |
| 7 | `Diamond` | `MATCHMAKING_LEAGUE_DIAMOND` |
| 8 | `Legend` | `MATCHMAKING_LEAGUE_LEGEND` |

### `PartyType`

- **Fichier C#** : `PartyType.cs`
- **Descripteur** : `common_party_pb.proto`
- **Valeurs** : 5

| Nombre | Valeur C# | Libellé proto |
|---:|---|---|
| 0 | `None` | `PARTY_TYPE_NONE` |
| 1 | `Group` | `PARTY_TYPE_GROUP` |
| 2 | `Challenge1V1` | `PARTY_TYPE_CHALLENGE_1V1` |
| 3 | `CustomLobby` | `PARTY_TYPE_CUSTOM_LOBBY` |
| 4 | `Debug2Vai` | `PARTY_TYPE_DEBUG_2VAI` |

### `PermissionType`

- **Fichier C#** : `PermissionType.cs`
- **Descripteur** : `common_party_pb.proto`
- **Valeurs** : 7

| Nombre | Valeur C# | Libellé proto |
|---:|---|---|
| 0 | `ChangeMode` | `PERMISSION_TYPE_CHANGE_MODE` |
| 1 | `UpdateMember` | `PERMISSION_TYPE_UPDATE_MEMBER` |
| 2 | `PromoteHost` | `PERMISSION_TYPE_PROMOTE_HOST` |
| 3 | `KickMember` | `PERMISSION_TYPE_KICK_MEMBER` |
| 4 | `Leave` | `PERMISSION_TYPE_LEAVE` |
| 5 | `StartGame` | `PERMISSION_TYPE_START_GAME` |
| 6 | `InvitePlayer` | `PERMISSION_TYPE_INVITE_PLAYER` |

### `PlayerNameCategory`

- **Fichier C#** : `PlayerNameCategory.cs`
- **Descripteur** : `common_pb.proto`
- **Valeurs** : 9

| Nombre | Valeur C# | Libellé proto |
|---:|---|---|
| 0 | `English` | `ENGLISH` |
| 1 | `Chinese` | `CHINESE` |
| 2 | `Korean` | `KOREAN` |
| 3 | `German` | `GERMAN` |
| 4 | `Japanese` | `JAPANESE` |
| 5 | `Russian` | `RUSSIAN` |
| 6 | `Spanish` | `SPANISH` |
| 7 | `French` | `FRENCH` |
| 8 | `Thai` | `THAI` |

### `PlayerPartyStatus`

- **Fichier C#** : `PlayerPartyStatus.cs`
- **Descripteur** : `common_pb.proto`
- **Valeurs** : 4

| Nombre | Valeur C# | Libellé proto |
|---:|---|---|
| 0 | `None` | `PLAYER_PARTY_STATUS_NONE` |
| 1 | `InParty` | `PLAYER_PARTY_STATUS_IN_PARTY` |
| 2 | `FeatureLocked` | `PLAYER_PARTY_STATUS_FEATURE_LOCKED` |
| 3 | `Invitable` | `PLAYER_PARTY_STATUS_INVITABLE` |

### `PracticeVsAIInitiation`

- **Fichier C#** : `PracticeVsAIInitiation.cs`
- **Descripteur** : `common_pb.proto`
- **Valeurs** : 3

| Nombre | Valeur C# | Libellé proto |
|---:|---|---|
| 0 | `None` | `NONE` |
| 1 | `InitiatedFromMainScreenUi` | `INITIATED_FROM_MAIN_SCREEN_UI` |
| 2 | `InitiatedFromDeckEditScreenUi` | `INITIATED_FROM_DECK_EDIT_SCREEN_UI` |

### `ProgressionOperator`

- **Fichier C#** : `ProgressionOperator.cs`
- **Descripteur** : `common_reward_pb.proto`
- **Valeurs** : 2

| Nombre | Valeur C# | Libellé proto |
|---:|---|---|
| 0 | `And` | `PROGRESSION_OPERATOR_AND` |
| 1 | `Or` | `PROGRESSION_OPERATOR_OR` |

### `ProgressionSourceType`

- **Fichier C#** : `ProgressionSourceType.cs`
- **Descripteur** : `common_reward_pb.proto`
- **Valeurs** : 3

| Nombre | Valeur C# | Libellé proto |
|---:|---|---|
| 0 | `Global` | `PROGRESSION_SOURCE_TYPE_GLOBAL` |
| 1 | `Season` | `PROGRESSION_SOURCE_TYPE_SEASON` |
| 2 | `Local` | `PROGRESSION_SOURCE_TYPE_LOCAL` |

### `QuestType`

- **Fichier C#** : `QuestType.cs`
- **Descripteur** : `common_reward_pb.proto`
- **Valeurs** : 2

| Nombre | Valeur C# | Libellé proto |
|---:|---|---|
| 0 | `Daily` | `DAILY` |
| 1 | `Weekly` | `WEEKLY` |

### `Region`

- **Fichier C#** : `Region.cs`
- **Descripteur** : `common_pb.proto`
- **Valeurs** : 3

| Nombre | Valeur C# | Libellé proto |
|---:|---|---|
| 0 | `Us` | `REGION_US` |
| 1 | `Eu` | `REGION_EU` |
| 2 | `Asia` | `REGION_ASIA` |

### `RewardSourceType`

- **Fichier C#** : `RewardSourceType.cs`
- **Descripteur** : `common_server_pb.proto`
- **Valeurs** : 9

| Nombre | Valeur C# | Libellé proto |
|---:|---|---|
| 0 | `None` | `REWARD_SOURCE_TYPE_NONE` |
| 1 | `ProvingGrounds` | `REWARD_SOURCE_TYPE_PROVING_GROUNDS` |
| 2 | `DailyLoginReward` | `REWARD_SOURCE_TYPE_DAILY_LOGIN_REWARD` |
| 3 | `BattlePassFree` | `REWARD_SOURCE_TYPE_BATTLE_PASS_FREE` |
| 4 | `BattlePassPaid` | `REWARD_SOURCE_TYPE_BATTLE_PASS_PAID` |
| 5 | `DailyQuest` | `REWARD_SOURCE_TYPE_DAILY_QUEST` |
| 6 | `WeeklyQuest` | `REWARD_SOURCE_TYPE_WEEKLY_QUEST` |
| 7 | `TwitchDrop` | `REWARD_SOURCE_TYPE_TWITCH_DROP` |
| 8 | `GamePlayed` | `REWARD_SOURCE_TYPE_GAME_PLAYED` |

### `RewardState`

- **Fichier C#** : `RewardState.cs`
- **Descripteur** : `common_reward_pb.proto`
- **Valeurs** : 3

| Nombre | Valeur C# | Libellé proto |
|---:|---|---|
| 0 | `None` | `REWARD_STATE_NONE` |
| 1 | `Pending` | `REWARD_STATE_PENDING` |
| 2 | `Granted` | `REWARD_STATE_GRANTED` |

### `RewardType`

- **Fichier C#** : `RewardType.cs`
- **Descripteur** : `common_reward_pb.proto`
- **Valeurs** : 3

| Nombre | Valeur C# | Libellé proto |
|---:|---|---|
| 0 | `Entitlement` | `REWARD_TYPE_ENTITLEMENT` |
| 1 | `FeatureUnlock` | `REWARD_TYPE_FEATURE_UNLOCK` |
| 2 | `Stat` | `REWARD_TYPE_STAT` |

### `ServiceDeployType`

- **Fichier C#** : `ServiceDeployType.cs`
- **Descripteur** : `common_server_pb.proto`
- **Valeurs** : 5

| Nombre | Valeur C# | Libellé proto |
|---:|---|---|
| 0 | `None` | `SERVICE_DEPLOY_TYPE_NONE` |
| 1 | `Local` | `SERVICE_DEPLOY_TYPE_LOCAL` |
| 2 | `Minikube` | `SERVICE_DEPLOY_TYPE_MINIKUBE` |
| 3 | `Spinnaker` | `SERVICE_DEPLOY_TYPE_SPINNAKER` |
| 4 | `ArgoCd` | `SERVICE_DEPLOY_TYPE_ARGO_CD` |

### `SocialLinkTypeFlag`

- **Fichier C#** : `SocialLinkTypeFlag.cs`
- **Descripteur** : `common_pb.proto`
- **Valeurs** : 2

| Nombre | Valeur C# | Libellé proto |
|---:|---|---|
| 0 | `SocialLinkTypeNone` | `SOCIAL_LINK_TYPE_NONE` |
| 1 | `SocialLinkTypeTwitch` | `SOCIAL_LINK_TYPE_TWITCH` |

### `SteamDigitalCurrencyType`

- **Fichier C#** : `SteamDigitalCurrencyType.cs`
- **Descripteur** : `common_reward_pb.proto`
- **Valeurs** : 3

| Nombre | Valeur C# |
|---:|---|
| 0 | `Invalid` |
| 2 | `UncappedHardCurrency` |
| 3 | `UncappedSoftCurrency` |

### `SurveyNumber`

- **Fichier C#** : `SurveyNumber.cs`
- **Descripteur** : `common_pb.proto`
- **Valeurs** : 5

| Nombre | Valeur C# | Libellé proto |
|---:|---|---|
| 0 | `SurveyNone` | `SURVEY_NUMBER_SURVEY_NONE` |
| 1 | `Survey1A` | `SURVEY_NUMBER_SURVEY_1A` |
| 2 | `Survey1B` | `SURVEY_NUMBER_SURVEY_1B` |
| 3 | `Survey2` | `SURVEY_NUMBER_SURVEY_2` |
| 4 | `Survey3` | `SURVEY_NUMBER_SURVEY_3` |

### `TechBuilding`

- **Fichier C#** : `TechBuilding.cs`
- **Descripteur** : `common_data_pb.proto`
- **Valeurs** : 3

| Nombre | Valeur C# | Libellé proto |
|---:|---|---|
| 0 | `None` | `TECH_BUILDING_NONE` |
| 1 | `Foundry` | `TECH_BUILDING_FOUNDRY` |
| 2 | `Starforge` | `TECH_BUILDING_STARFORGE` |

### `TechTier`

- **Fichier C#** : `TechTier.cs`
- **Descripteur** : `common_data_pb.proto`
- **Valeurs** : 3

| Nombre | Valeur C# | Libellé proto |
|---:|---|---|
| 0 | `None` | `TECH_TIER_NONE` |
| 1 | `Basic` | `TECH_TIER_BASIC` |
| 2 | `Advanced` | `TECH_TIER_ADVANCED` |

## Énumérations `oneof`

### `RewardItemOneofCase`

- **Fichier C#** : `Reward.cs`
- **Message** : `Reward`
- **Cas** : 3

| Nombre | Cas |
|---:|---|
| 5 | `Entitlement` |
| 6 | `FeatureUnlock` |
| 7 | `Stats` |

### `RewardOneofCase`

- **Fichier C#** : `GrantedNewReward.cs`
- **Message** : `GrantedNewReward`
- **Cas** : 5

| Nombre | Cas |
|---:|---|
| 10 | `ProgressionReward` |
| 11 | `GamePlayedReward` |
| 12 | `QuestReward` |
| 13 | `DailyLoginReward` |
| 14 | `SocialLinkReward` |

## Infrastructure gRPC

Classes générées par `grpc_csharp_plugin` : elles ne transportent pas de données mais portent le contrat (descripteur, base de service, cache de messages).

| Type | Genre | Fichier C# |
|---|---|---|
| `CommonDataPbReflection` | reflection | `CommonDataPbReflection.cs` |
| `CommonDebugServerPbReflection` | reflection | `CommonDebugServerPbReflection.cs` |
| `CommonErrorsPbReflection` | reflection | `CommonErrorsPbReflection.cs` |
| `CommonGamePbReflection` | reflection | `CommonGamePbReflection.cs` |
| `CommonMatchmakingPbReflection` | reflection | `CommonMatchmakingPbReflection.cs` |
| `CommonPartyPbReflection` | reflection | `CommonPartyPbReflection.cs` |
| `CommonPbReflection` | reflection | `CommonPbReflection.cs` |
| `CommonRewardPbReflection` | reflection | `CommonRewardPbReflection.cs` |
| `CommonServerPbReflection` | reflection | `CommonServerPbReflection.cs` |
| `CommonServiceDataPbReflection` | reflection | `CommonServiceDataPbReflection.cs` |
| `CommonSocialLinkServerPbReflection` | reflection | `CommonSocialLinkServerPbReflection.cs` |

## Inventaire des types

| Type | Genre | Éléments |
|---|---|---:|
| `ABTestingGroup` | enum | 3 |
| `AIReason` | enum | 7 |
| `AIS_FactType` | enum | 8 |
| `AIS_ReportDataStatusType` | enum | 3 |
| `AIS_TrackingReportPeriodType` | enum | 2 |
| `BuildRelease` | enum | 5 |
| `CriterionOperator` | enum | 1 |
| `CriterionStatType` | enum | 21 |
| `Emotion` | enum | 4 |
| `Error` | enum | 9 |
| `FeatureUnlockBit` | enum | 6 |
| `GameAnalyticsStatType` | enum | 10 |
| `GameMode` | enum | 7 |
| `IntelligenceBarAction` | enum | 2 |
| `LobbyRole` | enum | 3 |
| `LobbyStatus` | enum | 6 |
| `MatchmakingLeague` | enum | 9 |
| `PartyType` | enum | 5 |
| `PermissionType` | enum | 7 |
| `PlayerNameCategory` | enum | 9 |
| `PlayerPartyStatus` | enum | 4 |
| `PracticeVsAIInitiation` | enum | 3 |
| `ProgressionOperator` | enum | 2 |
| `ProgressionSourceType` | enum | 3 |
| `QuestType` | enum | 2 |
| `Region` | enum | 3 |
| `RewardSourceType` | enum | 9 |
| `RewardState` | enum | 3 |
| `RewardType` | enum | 3 |
| `ServiceDeployType` | enum | 5 |
| `SocialLinkTypeFlag` | enum | 2 |
| `SteamDigitalCurrencyType` | enum | 3 |
| `SurveyNumber` | enum | 5 |
| `TechBuilding` | enum | 3 |
| `TechTier` | enum | 3 |
| `RewardItemOneofCase` | enum oneof | 3 |
| `RewardOneofCase` | enum oneof | 5 |
| `ABetterChoiceExperiment` | message | 3 |
| `ABTestingBotConfig` | message | 2 |
| `ABTestingBotDifficultyAdjustment` | message | 5 |
| `ABTestingBotDifficultyConfigGroup` | message | 1 |
| `ABTestingGroupProvingGrounds` | message | 1 |
| `ABTestingGroupQuestIds` | message | 1 |
| `ABTestingInPGBotConfig` | message | 1 |
| `ABTestingLosingBotProbabilityValues` | message | 1 |
| `ABTestingPGBotDifficultyAdjustmentByGameMode` | message | 2 |
| `ABTestingPostPGBotConfig` | message | 1 |
| `ABTestingProbabilityValue` | message | 3 |
| `AccountData` | message | 5 |
| `AccountSocialLinkData` | message | 4 |
| `AICharacter` | message | 2 |
| `AICharacterDefinition` | message | 3 |
| `AICheatModifier` | message | 3 |
| `AICheatModifierByDifficultyLevel` | message | 2 |
| `AICheatModifierByRating` | message | 2 |
| `AIConfig` | message | 6 |
| `AIConfigsByGameMode` | message | 4 |
| `AICosmetic` | message | 2 |
| `AICosmeticCollection` | message | 12 |
| `AIDeck` | message | 2 |
| `AIManagementConfig` | message | 5 |
| `AIPlayerInfo` | message | 6 |
| `AIPlayerMatchmakingContext` | message | 2 |
| `AIPlayerNameConfig` | message | 2 |
| `AIProfileByWeight` | message | 2 |
| `AIRating` | message | 2 |
| `AIS_EnabledConf` | message | 4 |
| `AIS_GameTrackingReport` | message | 4 |
| `AIS_Instructions` | message | 3 |
| `Alliance` | message | 2 |
| `AnalyticsPlayerEmote` | message | 2 |
| `AnalyticsPlayerIntelligenceBarAction` | message | 2 |
| `AnalyticsPlayerPing` | message | 2 |
| `AnalyticsPlayerSpray` | message | 2 |
| `AnalyticsUIActions` | message | 4 |
| `AppRequestInfo` | message | 3 |
| `ArmyGameAnalyticsTracker` | message | 1 |
| `ArmyStatTracker` | message | 1 |
| `ArmyTimestamps` | message | 3 |
| `BattlePassConfig` | message | 3 |
| `BattlePassRuntimeState` | message | 3 |
| `BattlePassState` | message | 2 |
| `BICommonFields` | message | 10 |
| `ClientConfig` | message | 7 |
| `ClientStatTracker` | message | 3 |
| `ConnectedHandshakeNotification` | message | 1 |
| `Cosmetic` | message | 1 |
| `CosmeticLoadout` | message | 12 |
| `Country` | message | 1 |
| `Criterion` | message | 3 |
| `CriterionStat` | message | 1 |
| `CurrentDeckRequest` | message | 1 |
| `CurrentDeckResponse` | message | 4 |
| `DailyLoginReward` | message | 2 |
| `DailyLoginRewardItemConfig` | message | 2 |
| `DailyLoginRewardItemState` | message | 5 |
| `DailyLoginRewardTrackConfig` | message | 2 |
| `DailyLoginRewardTrackKey` | message | 1 |
| `DailyLoginRewardTrackRuntimeState` | message | 2 |
| `DailyLoginRewardTrackState` | message | 3 |
| `DailyQuestProgression` | message | 1 |
| `DailyQuestsConfig` | message | 2 |
| `DailyQuestsManagementConfig` | message | 1 |
| `DebugResetFulfilledTwitchDropsCommand` | message | 2 |
| `Deck` | message | 3 |
| `DeviceProfile` | message | 2 |
| `DevLoginData` | message | 1 |
| `DisconnectNotification` | message | 0 |
| `DllProfile` | message | 1 |
| `EndOfGameGamePlayedReward` | message | 1 |
| `EndOfGameProgressionReward` | message | 2 |
| `EndOfGameQuestReward` | message | 3 |
| `EndOfGameRequest` | message | 18 |
| `EndOfGameResponse` | message | 6 |
| `Entitlement` | message | 2 |
| `EnvironmentConfig` | message | 5 |
| `ExpansionTimestamp` | message | 2 |
| `ForceMatchmakingBatch` | message | 0 |
| `FreeUnitRotationConfig` | message | 2 |
| `FreeUnitRotationManagementConfig` | message | 1 |
| `GameAnalyticsStat` | message | 2 |
| `GameAnalyticsStatSource` | message | 2 |
| `GameAnalyticsStatTracker` | message | 3 |
| `GameConfigParameters` | message | 3 |
| `GameConnectionInfo` | message | 6 |
| `GameHandle` | message | 1 |
| `GamePlayedRecord` | message | 5 |
| `GamePlayerInfo` | message | 25 |
| `GameStatTracker` | message | 1 |
| `GetSocialLinkRewardsRequest` | message | 2 |
| `GetSocialLinkRewardsResponse` | message | 3 |
| `GrantedNewReward` | message | 5 |
| `HandledDrops` | message | 2 |
| `JudgeLoginData` | message | 5 |
| `JudgePayRequest` | message | 2 |
| `JudgePayResponse` | message | 1 |
| `JudgeTimingNotification` | message | 1 |
| `JudgeTimingResponse` | message | 1 |
| `LeaveMatchmakingQueue` | message | 1 |
| `LobbyGameModeConfig` | message | 3 |
| `LobbyMember` | message | 9 |
| `LobbyPermissions` | message | 2 |
| `LobbyState` | message | 6 |
| `LockProgressionRequest` | message | 1 |
| `LockProgressionResponse` | message | 0 |
| `MatchmakingContext` | message | 2 |
| `MatchmakingPartyMember` | message | 8 |
| `MatchmakingQueueRewardConditions` | message | 3 |
| `MatchmakingQueueUpdate` | message | 8 |
| `MatchmakingQueueUpdateNotification` | message | 2 |
| `MatchmakingRating` | message | 13 |
| `MatchmakingRegionManagementConfig` | message | 1 |
| `MatchmakingRegionMapping` | message | 2 |
| `MessageContext` | message | 2 |
| `OnboardingGraduationConditions` | message | 3 |
| `OnboardingGraduationConditionsConfig` | message | 1 |
| `PlayerGameHandle` | message | 2 |
| `PlayerHandle` | message | 2 |
| `PlayerHandleWithName` | message | 4 |
| `PlayerMatchmakingContext` | message | 2 |
| `PlayerName` | message | 2 |
| `PlayerNameCategoryWeight` | message | 2 |
| `PlayerNameCategoryWeightsByCountryCode` | message | 2 |
| `PlayerNameCategoryWeightsByRegion` | message | 2 |
| `PlayerProgression` | message | 6 |
| `PlayerSeasonalProgression` | message | 4 |
| `PlayerSessionHandle` | message | 1 |
| `PlayersQueuedTogether` | message | 1 |
| `ProbeConnectionNotification` | message | 0 |
| `ProfileData` | message | 16 |
| `ProfileId` | message | 1 |
| `ProfileLocks` | message | 2 |
| `ProgressionConfig` | message | 2 |
| `ProgressionCriteria` | message | 2 |
| `ProgressionItemConfig` | message | 3 |
| `ProgressionItemState` | message | 5 |
| `ProgressionKey` | message | 2 |
| `ProgressionManagementConfig` | message | 9 |
| `ProgressionRuntimeState` | message | 3 |
| `ProgressionState` | message | 3 |
| `ProvingGroundsManagementConfig` | message | 1 |
| `QuestConfig` | message | 4 |
| `QuestItemState` | message | 4 |
| `QuestKey` | message | 2 |
| `QuestProgression` | message | 1 |
| `QuestRuntimeState` | message | 3 |
| `QuestState` | message | 4 |
| `QuestStateAndStatSource` | message | 2 |
| `RatingsData` | message | 3 |
| `RecentGameHistory` | message | 1 |
| `ReconcileProgressionRequest` | message | 4 |
| `ReconcileProgressionResponse` | message | 3 |
| `ReportPayNotification` | message | 3 |
| `RestrictedPlayerNameConfig` | message | 5 |
| `RestrictedRegionManagementConfig` | message | 2 |
| `Reward` | message | 4 |
| `RewardItemEntitlement` | message | 1 |
| `RewardItemEntitlementList` | message | 1 |
| `RewardItemFeatureUnlock` | message | 1 |
| `RewardItemFeatureUnlockList` | message | 1 |
| `RewardItemStat` | message | 1 |
| `RewardItemStatList` | message | 1 |
| `RolePermissions` | message | 2 |
| `SaveAccountSurveysCompletedRequest` | message | 2 |
| `SaveAccountSurveysCompletedResponse` | message | 0 |
| `SaveCosmeticLoadoutRequest` | message | 2 |
| `SaveCosmeticLoadoutResponse` | message | 0 |
| `SeasonConfig` | message | 2 |
| `SeasonManagementConfig` | message | 2 |
| `SeasonRuntimeState` | message | 4 |
| `ServerConfig` | message | 8 |
| `ServiceDataConfig` | message | 8 |
| `ServiceEventInformation` | message | 4 |
| `ServiceGeneralSettingsConfig` | message | 1 |
| `ServiceHandle` | message | 1 |
| `SessionTime` | message | 1 |
| `SocialLinkConfig` | message | 1 |
| `SocialLinkDrop` | message | 2 |
| `SocialLinkDropList` | message | 3 |
| `SocialLinkReward` | message | 1 |
| `SocialLinkRewardConfig` | message | 1 |
| `SocialLinkRewardItemConfig` | message | 2 |
| `SocialLinkRewardItemState` | message | 7 |
| `SoftCurrencyGrantBundleSize` | message | 2 |
| `StatSource` | message | 2 |
| `StatSourceCollection` | message | 3 |
| `SteamItem` | message | 6 |
| `SteamLoginRequestData` | message | 8 |
| `SteamLoginResponseData` | message | 2 |
| `SurveyCompletedState` | message | 4 |
| `SurveyConfig` | message | 4 |
| `SurveyCriteria` | message | 1 |
| `SurveyEnvironmentConfig` | message | 8 |
| `SurveyManagementConfig` | message | 2 |
| `SurveysCompleted` | message | 3 |
| `TechTimestamp` | message | 3 |
| `UnlockProgressionNotification` | message | 1 |
| `UnlockSocialAccountLinkNotification` | message | 1 |
| `UnreleasedGameDataConfig` | message | 1 |
| `ValidateJudgeLoginRequest` | message | 3 |
| `ValidateJudgeLoginResponse` | message | 4 |
| `VersionBuild` | message | 1 |
| `VersionConfig` | message | 3 |
| `VersionResponse` | message | 4 |
| `WeeklyQuestsConfig` | message | 3 |
| `WeeklyQuestsManagementConfig` | message | 1 |
| `WeeklyQuestsProgression` | message | 2 |
| `WeeklyQuestsRuntimeState` | message | 1 |
| `CommonDataPbReflection` | reflection | 0 |
| `CommonDebugServerPbReflection` | reflection | 0 |
| `CommonErrorsPbReflection` | reflection | 0 |
| `CommonGamePbReflection` | reflection | 0 |
| `CommonMatchmakingPbReflection` | reflection | 0 |
| `CommonPartyPbReflection` | reflection | 0 |
| `CommonPbReflection` | reflection | 0 |
| `CommonRewardPbReflection` | reflection | 0 |
| `CommonServerPbReflection` | reflection | 0 |
| `CommonServiceDataPbReflection` | reflection | 0 |
| `CommonSocialLinkServerPbReflection` | reflection | 0 |
