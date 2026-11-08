# Annexe — messages sans descripteur récupéré

Généré le 2026-11-08. **Ne pas éditer.**

Ces **56** messages existent dans `RGame.Generated` mais
n'ont pas de `.recovered.proto`. Leur contrat binaire (numéros de
champ, types C#, présence) est **prouvé** par le code généré ; les noms
proto sont **dérivés** et marqués `†`.

Deux fichiers de descripteurs n'ont jamais été récupérés :
`common_service_data_pb.proto` (55 messages `CommonPb`) et
`bi_server_common_pb.proto` (`BusinessIntelligencePb.DispatchBase`).

### `DispatchBase`

- **Fichier C#** : `BusinessIntelligencePb/DispatchBase.cs`
- **Descripteur** : aucun descripteur récupéré — noms proto dérivés du C# et marqués `†`
- **Usage client** : interne / hors enveloppe consumer
- **Champs** : 2

| # | Champ C# | Nom proto | Type proto | Type C# | Label | oneof |
|---:|---|---|---|---|---|---|
| 1 | `LogName` | `log_name †` | `string` | `string` | singulier | — |
| 2 | `Dataset` | `dataset †` | `string` | `string` | singulier | — |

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

### `ProvingGroundsManagementConfig`

- **Fichier C#** : `CommonPb/ProvingGroundsManagementConfig.cs`
- **Descripteur** : aucun descripteur récupéré — noms proto dérivés du C# et marqués `†`
- **Usage client** : interne / hors enveloppe consumer
- **Champs** : 1

| # | Champ C# | Nom proto | Type proto | Type C# | Label | oneof |
|---:|---|---|---|---|---|---|
| 1 | `AbGroups` | `ab_groups †` | `ABTestingGroupProvingGrounds` | `RepeatedField<ABTestingGroupProvingGrounds>` | répété | — |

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

### `ServiceGeneralSettingsConfig`

- **Fichier C#** : `CommonPb/ServiceGeneralSettingsConfig.cs`
- **Descripteur** : aucun descripteur récupéré — noms proto dérivés du C# et marqués `†`
- **Usage client** : interne / hors enveloppe consumer
- **Champs** : 1

| # | Champ C# | Nom proto | Type proto | Type C# | Label | oneof |
|---:|---|---|---|---|---|---|
| 1 | `ServiceEventTimeOffsetSeconds` | `service_event_time_offset_seconds †` | `int64` | `long` | singulier | — |

### `SocialLinkConfig`

- **Fichier C#** : `CommonPb/SocialLinkConfig.cs`
- **Descripteur** : aucun descripteur récupéré — noms proto dérivés du C# et marqués `†`
- **Usage client** : interne / hors enveloppe consumer
- **Champs** : 1

| # | Champ C# | Nom proto | Type proto | Type C# | Label | oneof |
|---:|---|---|---|---|---|---|
| 1 | `RewardConfig` | `reward_config †` | `SocialLinkRewardConfig` | `SocialLinkRewardConfig` | singulier | — |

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

### `SoftCurrencyGrantBundleSize`

- **Fichier C#** : `CommonPb/SoftCurrencyGrantBundleSize.cs`
- **Descripteur** : aucun descripteur récupéré — noms proto dérivés du C# et marqués `†`
- **Usage client** : interne / hors enveloppe consumer
- **Champs** : 2

| # | Champ C# | Nom proto | Type proto | Type C# | Label | oneof |
|---:|---|---|---|---|---|---|
| 1 | `EntitlementId` | `entitlement_id †` | `uint32` | `uint` | singulier | — |
| 2 | `BundledAmount` | `bundled_amount †` | `uint32` | `uint` | singulier | — |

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

### `UnreleasedGameDataConfig`

- **Fichier C#** : `CommonPb/UnreleasedGameDataConfig.cs`
- **Descripteur** : aucun descripteur récupéré — noms proto dérivés du C# et marqués `†`
- **Usage client** : interne / hors enveloppe consumer
- **Champs** : 1

| # | Champ C# | Nom proto | Type proto | Type C# | Label | oneof |
|---:|---|---|---|---|---|---|
| 1 | `Units` | `units †` | `uint32` | `RepeatedField<UInt32>` | répété | — |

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
