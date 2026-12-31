# Annexe — namespace `BusinessIntelligencePb`

Généré le 2026-11-08 depuis l'inventaire C#. **Ne pas éditer.**

- Messages : **32**
- Énumérations : **7**
- Énumérations oneof : **1**
- Services : **0**
- Types d'infrastructure (gRPC) : **7**

## Messages

### `ABetterChoiceExperiment`

- **Fichier C#** : `BusinessIntelligencePb/ABetterChoiceExperiment.cs`
- **Descripteur** : `bi_server_front_pb.proto` (package `business_intelligence_pb`) — apparié par tags
- **Usage client** : interne / hors enveloppe consumer
- **Champs** : 3

| # | Champ C# | Nom proto | Type proto | Type C# | Label | oneof |
|---:|---|---|---|---|---|---|
| 1 | `IId` | `i_id` | `int64` | `long` | singulier | — |
| 2 | `SParamName` | `s_param_name` | `string` | `string` | singulier | — |
| 3 | `SParamValue` | `s_param_value` | `string` | `string` | singulier | — |

### `ABetterChoiceExperiments`

- **Fichier C#** : `BusinessIntelligencePb/ABetterChoiceExperiments.cs`
- **Descripteur** : `bi_server_front_pb.proto` (package `business_intelligence_pb`) — apparié par tags
- **Usage client** : interne / hors enveloppe consumer
- **Champs** : 1

| # | Champ C# | Nom proto | Type proto | Type C# | Label | oneof |
|---:|---|---|---|---|---|---|
| 1 | `AExperiments` | `a_experiments` | `business_intelligence_pb.ABetterChoiceExperiment` | `RepeatedField<ABetterChoiceExperiment>` | répété | — |

### `ABExposureTable`

- **Fichier C#** : `BusinessIntelligencePb/ABExposureTable.cs`
- **Descripteur** : `bi_server_front_pb.proto` (package `business_intelligence_pb`) — apparié par tags
- **Usage client** : interne / hors enveloppe consumer
- **Champs** : 2

| # | Champ C# | Nom proto | Type proto | Type C# | Label | oneof |
|---:|---|---|---|---|---|---|
| 1 | `SSteamId` | `s_steam_id` | `string` | `string` | singulier | — |
| 2 | `SGroupId` | `s_group_id` | `string` | `string` | singulier | — |

### `AccountCreationTable`

- **Fichier C#** : `BusinessIntelligencePb/AccountCreationTable.cs`
- **Descripteur** : `bi_server_account_pb.proto` (package `business_intelligence_pb`) — apparié par tags
- **Usage client** : interne / hors enveloppe consumer
- **Champs** : 1

| # | Champ C# | Nom proto | Type proto | Type C# | Label | oneof |
|---:|---|---|---|---|---|---|
| 1 | `SPlayerName` | `s_player_name` | `string` | `string` | singulier | — |

### `BattlepassEventTable`

- **Fichier C#** : `BusinessIntelligencePb/BattlepassEventTable.cs`
- **Descripteur** : `bi_server_reward_pb.proto` (package `business_intelligence_pb`) — apparié par tags
- **Usage client** : interne / hors enveloppe consumer
- **Champs** : 10

| # | Champ C# | Nom proto | Type proto | Type C# | Label | oneof |
|---:|---|---|---|---|---|---|
| 1 | `SGameId` | `s_game_id` | `string` | `string` | singulier | — |
| 2 | `STransactionId` | `s_transaction_id` | `string` | `string` | singulier | — |
| 3 | `ISeasonId` | `i_season_id` | `uint32` | `uint` | singulier | — |
| 4 | `IProgressionFreeId` | `i_progression_free_id` | `uint32` | `uint` | singulier | — |
| 5 | `IProgressionPaidId` | `i_progression_paid_id` | `uint32` | `uint` | singulier | — |
| 6 | `NPreviousXp` | `n_previous_xp` | `uint64` | `ulong` | singulier | — |
| 7 | `NGameXp` | `n_game_xp` | `uint64` | `ulong` | singulier | — |
| 8 | `NCurrentXp` | `n_current_xp` | `uint64` | `ulong` | singulier | — |
| 9 | `AFreeRewardIds` | `a_free_reward_ids` | `uint32` | `RepeatedField<UInt32>` | répété | — |
| 10 | `APaidRewardIds` | `a_paid_reward_ids` | `uint32` | `RepeatedField<UInt32>` | répété | — |

### `BIClientTelemetryNotification`

- **Fichier C#** : `BusinessIntelligencePb/BIClientTelemetryNotification.cs`
- **Descripteur** : `bi_client_telemetry_pb.proto` (package `business_intelligence_pb`) — apparié par tags
- **Usage client** : interne / hors enveloppe consumer
- **Champs** : 9

| # | Champ C# | Nom proto | Type proto | Type C# | Label | oneof |
|---:|---|---|---|---|---|---|
| 1 | `SampleClientTelemetry` | `sample_client_telemetry` | `business_intelligence_pb.SampleClientTelemetryEventTable` | `SampleClientTelemetryEventTable` | singulier | bi_client_messages |
| 2 | `ClientWalletTelemetry` | `client_wallet_telemetry` | `business_intelligence_pb.ClientWalletEventTable` | `ClientWalletEventTable` | singulier | bi_client_messages |
| 3 | `ClientFtueTelemetry` | `client_ftue_telemetry` | `business_intelligence_pb.ClientFTUEEventTable` | `ClientFTUEEventTable` | singulier | bi_client_messages |
| 4 | `ClientWalletBalanceTelemetry` | `client_wallet_balance_telemetry` | `business_intelligence_pb.ClientWalletBalanceTable` | `ClientWalletBalanceTable` | singulier | bi_client_messages |
| 5 | `ClientErrorEventTelemetry` | `client_error_event_telemetry` | `business_intelligence_pb.ClientErrorEventTable` | `ClientErrorEventTable` | singulier | bi_client_messages |
| 6 | `ClientShopErrorTelemetry` | `client_shop_error_telemetry` | `business_intelligence_pb.ClientShopErrorEventTable` | `ClientShopErrorEventTable` | singulier | bi_client_messages |
| 7 | `ClientOptionTelemetry` | `client_option_telemetry` | `business_intelligence_pb.ClientOptionModifiedEventTable` | `ClientOptionModifiedEventTable` | singulier | bi_client_messages |
| 9 | `ClientDeckModifiedTelemetry` | `client_deck_modified_telemetry` | `business_intelligence_pb.ClientDeckModifiedTable` | `ClientDeckModifiedTable` | singulier | bi_client_messages |
| 10 | `ClientCosmeticsModifiedTelemetry` | `client_cosmetics_modified_telemetry` | `business_intelligence_pb.ClientCosmeticsModifiedTable` | `ClientCosmeticsModifiedTable` | singulier | bi_client_messages |

### `BIGameAnalyticsStat`

- **Fichier C#** : `BusinessIntelligencePb/BIGameAnalyticsStat.cs`
- **Descripteur** : `bi_server_game_pb.proto` (package `business_intelligence_pb`) — apparié par tags
- **Usage client** : interne / hors enveloppe consumer
- **Champs** : 3

| # | Champ C# | Nom proto | Type proto | Type C# | Label | oneof |
|---:|---|---|---|---|---|---|
| 1 | `IStat` | `i_stat` | `common_pb.GameAnalyticsStatType` | `GameAnalyticsStatType` | singulier | — |
| 2 | `ISubIndexId` | `i_sub_index_id` | `uint32` | `uint` | singulier | — |
| 3 | `NValue` | `n_value` | `uint64` | `ulong` | singulier | — |

### `BIGameAnalyticsStats`

- **Fichier C#** : `BusinessIntelligencePb/BIGameAnalyticsStats.cs`
- **Descripteur** : `bi_server_game_pb.proto` (package `business_intelligence_pb`) — apparié par tags
- **Usage client** : interne / hors enveloppe consumer
- **Champs** : 1

| # | Champ C# | Nom proto | Type proto | Type C# | Label | oneof |
|---:|---|---|---|---|---|---|
| 1 | `JStats` | `j_stats` | `business_intelligence_pb.BIGameAnalyticsStat` | `RepeatedField<BIGameAnalyticsStat>` | répété | — |

### `BIPlayerCheatModifiers`

- **Fichier C#** : `BusinessIntelligencePb/BIPlayerCheatModifiers.cs`
- **Descripteur** : `bi_server_game_pb.proto` (package `business_intelligence_pb`) — apparié par tags
- **Usage client** : interne / hors enveloppe consumer
- **Champs** : 3

| # | Champ C# | Nom proto | Type proto | Type C# | Label | oneof |
|---:|---|---|---|---|---|---|
| 1 | `FResourceMultiplier` | `f_resource_multiplier` | `double` | `double` | singulier | — |
| 2 | `FHealthMultiplier` | `f_health_multiplier` | `double` | `double` | singulier | — |
| 3 | `FDamageMultiplier` | `f_damage_multiplier` | `double` | `double` | singulier | — |

### `BIPlayerGameStatistics`

- **Fichier C#** : `BusinessIntelligencePb/BIPlayerGameStatistics.cs`
- **Descripteur** : `bi_server_game_pb.proto` (package `business_intelligence_pb`) — apparié par tags
- **Usage client** : interne / hors enveloppe consumer
- **Champs** : 33

| # | Champ C# | Nom proto | Type proto | Type C# | Label | oneof |
|---:|---|---|---|---|---|---|
| 1 | `NRedResourceGathered` | `n_red_resource_gathered` | `uint64` | `ulong` | singulier | — |
| 2 | `NRedResourceSpent` | `n_red_resource_spent` | `uint64` | `ulong` | singulier | — |
| 3 | `NRedResourceEnd` | `n_red_resource_end` | `uint64` | `ulong` | singulier | — |
| 4 | `NBlueResourceGathered` | `n_blue_resource_gathered` | `uint64` | `ulong` | singulier | — |
| 5 | `NBlueResourceSpent` | `n_blue_resource_spent` | `uint64` | `ulong` | singulier | — |
| 6 | `NBlueResourceEnd` | `n_blue_resource_end` | `uint64` | `ulong` | singulier | — |
| 7 | `NHighestArmySupply` | `n_highest_army_supply` | `uint64` | `ulong` | singulier | — |
| 8 | `NHighestTeamArmySupply` | `n_highest_team_army_supply` | `uint64` | `ulong` | singulier | — |
| 9 | `NArmySupplyEnd` | `n_army_supply_end` | `uint64` | `ulong` | singulier | — |
| 10 | `NExpansionsBuilt` | `n_expansions_built` | `uint64` | `ulong` | singulier | — |
| 11 | `NExpansionsDestroyed` | `n_expansions_destroyed` | `uint64` | `ulong` | singulier | — |
| 12 | `NExpansionsLost` | `n_expansions_lost` | `uint64` | `ulong` | singulier | — |
| 13 | `AExpansionCreatedTimes` | `a_expansion_created_times` | `uint64` | `RepeatedField<UInt64>` | répété | — |
| 14 | `AExpansionDestroyedTimes` | `a_expansion_destroyed_times` | `uint64` | `RepeatedField<UInt64>` | répété | — |
| 15 | `NWorkersKilled` | `n_workers_killed` | `uint64` | `ulong` | singulier | — |
| 16 | `NWorkersLost` | `n_workers_lost` | `uint64` | `ulong` | singulier | — |
| 17 | `NUnitsBuilt` | `n_units_built` | `uint64` | `ulong` | singulier | — |
| 18 | `NUnitsKilled` | `n_units_killed` | `uint64` | `ulong` | singulier | — |
| 19 | `NUnitsLost` | `n_units_lost` | `uint64` | `ulong` | singulier | — |
| 20 | `TsFoundry` | `ts_foundry` | `uint64` | `ulong` | singulier | — |
| 21 | `TsStarforge` | `ts_starforge` | `uint64` | `ulong` | singulier | — |
| 22 | `TsAdvFoundry` | `ts_adv_foundry` | `uint64` | `ulong` | singulier | — |
| 23 | `TsAdvStarforge` | `ts_adv_starforge` | `uint64` | `ulong` | singulier | — |
| 24 | `IApm` | `i_apm` | `uint32` | `uint` | singulier | — |
| 25 | `IEapm` | `i_eapm` | `uint32` | `uint` | singulier | — |
| 26 | `IRttMs` | `i_rtt_ms` | `uint32` | `uint` | singulier | — |
| 27 | `IFps` | `i_fps` | `uint32` | `uint` | singulier | — |
| 28 | `BConcede` | `b_concede` | `bool` | `bool` | singulier | — |
| 29 | `JUnitsBuilt` | `j_units_built` | `business_intelligence_pb.BIGameAnalyticsStats` | `BIGameAnalyticsStats` | singulier | — |
| 30 | `JUnitsKilled` | `j_units_killed` | `business_intelligence_pb.BIGameAnalyticsStats` | `BIGameAnalyticsStats` | singulier | — |
| 31 | `JUnitsLost` | `j_units_lost` | `business_intelligence_pb.BIGameAnalyticsStats` | `BIGameAnalyticsStats` | singulier | — |
| 32 | `JAbilityUse` | `j_ability_use` | `business_intelligence_pb.BIGameAnalyticsStats` | `BIGameAnalyticsStats` | singulier | — |
| 33 | `JUiActions` | `j_ui_actions` | `common_pb.AnalyticsUIActions` | `AnalyticsUIActions` | singulier | — |

### `BIPlayerInfo`

- **Fichier C#** : `BusinessIntelligencePb/BIPlayerInfo.cs`
- **Descripteur** : `bi_server_game_pb.proto` (package `business_intelligence_pb`) — apparié par tags
- **Usage client** : interne / hors enveloppe consumer
- **Champs** : 19

| # | Champ C# | Nom proto | Type proto | Type C# | Label | oneof |
|---:|---|---|---|---|---|---|
| 1 | `NFeatureFlags` | `n_feature_flags` | `uint64` | `ulong` | singulier | — |
| 2 | `IAllianceId` | `i_alliance_id` | `uint32` | `uint` | singulier | — |
| 3 | `IArmyId` | `i_army_id` | `uint32` | `uint` | singulier | — |
| 4 | `IPlacement` | `i_placement` | `uint32` | `uint` | singulier | — |
| 5 | `IGroupId` | `i_group_id` | `uint32` | `uint` | singulier | — |
| 6 | `BIsAi` | `b_is_ai` | `bool` | `bool` | singulier | — |
| 7 | `BInFtue` | `b_in_ftue` | `bool` | `bool` | singulier | — |
| 8 | `BInPg` | `b_in_pg` | `bool` | `bool` | singulier | — |
| 9 | `BInGroup` | `b_in_group` | `bool` | `bool` | singulier | — |
| 10 | `IAiProfileId` | `i_ai_profile_id` | `int32` | `int` | singulier | — |
| 11 | `ADeck` | `a_deck` | `uint32` | `RepeatedField<UInt32>` | répété | — |
| 12 | `ACosmetics` | `a_cosmetics` | `uint32` | `RepeatedField<UInt32>` | répété | — |
| 13 | `JPlayerMmrInfo` | `j_player_mmr_info` | `business_intelligence_pb.BIPlayerMMRInfo` | `BIPlayerMMRInfo` | singulier | — |
| 14 | `BFinishedGame` | `b_finished_game` | `bool` | `bool` | singulier | — |
| 15 | `IPracticeVsAiInit` | `i_practice_vs_ai_init` | `common_pb.PracticeVsAIInitiation` | `PracticeVsAIInitiation` | singulier | — |
| 16 | `JPlayerGameStats` | `j_player_game_stats` | `business_intelligence_pb.BIPlayerGameStatistics` | `BIPlayerGameStatistics` | singulier | — |
| 17 | `IAiFillReason` | `i_ai_fill_reason` | `int32` | `int` | singulier | — |
| 18 | `SDeckHash` | `s_deck_hash` | `string` | `string` | singulier | — |
| 19 | `JPlayerCheatModifiers` | `j_player_cheat_modifiers` | `business_intelligence_pb.BIPlayerCheatModifiers` | `BIPlayerCheatModifiers` | singulier | — |

### `BIPlayerMMRInfo`

- **Fichier C#** : `BusinessIntelligencePb/BIPlayerMMRInfo.cs`
- **Descripteur** : `bi_server_game_pb.proto` (package `business_intelligence_pb`) — apparié par tags
- **Usage client** : interne / hors enveloppe consumer
- **Champs** : 10

| # | Champ C# | Nom proto | Type proto | Type C# | Label | oneof |
|---:|---|---|---|---|---|---|
| 1 | `IPreGameLeague` | `i_pre_game_league` | `common_pb.MatchmakingLeague` | `MatchmakingLeague` | singulier | — |
| 2 | `FPreGameInternalMmr` | `f_pre_game_internal_mmr` | `double` | `double` | singulier | — |
| 3 | `IPreGameExternalMmr` | `i_pre_game_external_mmr` | `int32` | `int` | singulier | — |
| 4 | `FPreGameVariance` | `f_pre_game_variance` | `double` | `double` | singulier | — |
| 5 | `IPreGameLeaderboardRating` | `i_pre_game_leaderboard_rating` | `int32` | `int` | singulier | — |
| 6 | `IPostGameLeague` | `i_post_game_league` | `common_pb.MatchmakingLeague` | `MatchmakingLeague` | singulier | — |
| 7 | `FPostGameInternalMmr` | `f_post_game_internal_mmr` | `double` | `double` | singulier | — |
| 8 | `IPostGameExternalMmr` | `i_post_game_external_mmr` | `int32` | `int` | singulier | — |
| 9 | `FPostGameVariance` | `f_post_game_variance` | `double` | `double` | singulier | — |
| 10 | `IPostGameLeaderboardRating` | `i_post_game_leaderboard_rating` | `int32` | `int` | singulier | — |

### `ClientCosmeticsModifiedTable`

- **Fichier C#** : `BusinessIntelligencePb/ClientCosmeticsModifiedTable.cs`
- **Descripteur** : `bi_client_telemetry_pb.proto` (package `business_intelligence_pb`) — apparié par tags
- **Usage client** : interne / hors enveloppe consumer
- **Champs** : 3

| # | Champ C# | Nom proto | Type proto | Type C# | Label | oneof |
|---:|---|---|---|---|---|---|
| 1 | `INewCosmeticId` | `i_new_cosmetic_id` | `uint32` | `uint` | singulier | — |
| 2 | `IOldCosmeticId` | `i_old_cosmetic_id` | `uint32` | `uint` | singulier | — |
| 3 | `ACosmetics` | `a_cosmetics` | `uint32` | `RepeatedField<UInt32>` | répété | — |

### `ClientDeckModifiedTable`

- **Fichier C#** : `BusinessIntelligencePb/ClientDeckModifiedTable.cs`
- **Descripteur** : `bi_client_telemetry_pb.proto` (package `business_intelligence_pb`) — apparié par tags
- **Usage client** : interne / hors enveloppe consumer
- **Champs** : 4

| # | Champ C# | Nom proto | Type proto | Type C# | Label | oneof |
|---:|---|---|---|---|---|---|
| 12 | `IUnitId` | `i_unit_id` | `uint32` | `uint` | singulier | — |
| 13 | `SDeckId` | `s_deck_id` | `string` | `string` | singulier | — |
| 14 | `IAction` | `i_action` | `business_intelligence_pb.BIClientDeckModifiedActionType` | `BIClientDeckModifiedActionType` | singulier | — |
| 15 | `ADeckUnits` | `a_deck_units` | `uint32` | `RepeatedField<UInt32>` | répété | — |

### `ClientErrorEventTable`

- **Fichier C#** : `BusinessIntelligencePb/ClientErrorEventTable.cs`
- **Descripteur** : `bi_client_telemetry_pb.proto` (package `business_intelligence_pb`) — apparié par tags
- **Usage client** : interne / hors enveloppe consumer
- **Champs** : 1

| # | Champ C# | Nom proto | Type proto | Type C# | Label | oneof |
|---:|---|---|---|---|---|---|
| 12 | `IErrorType` | `i_error_type` | `business_intelligence_pb.BIClientErrorType` | `BIClientErrorType` | singulier | — |

### `ClientFTUEEventTable`

- **Fichier C#** : `BusinessIntelligencePb/ClientFTUEEventTable.cs`
- **Descripteur** : `bi_client_telemetry_pb.proto` (package `business_intelligence_pb`) — apparié par tags
- **Usage client** : interne / hors enveloppe consumer
- **Champs** : 5

| # | Champ C# | Nom proto | Type proto | Type C# | Label | oneof |
|---:|---|---|---|---|---|---|
| 12 | `IEventType` | `i_event_type` | `business_intelligence_pb.FTUEEventType` | `FTUEEventType` | singulier | — |
| 13 | `IPgGames` | `i_pg_games` | `int32` | `int` | singulier | — |
| 14 | `IPgWins` | `i_pg_wins` | `int32` | `int` | singulier | — |
| 15 | `IPostPgGames` | `i_post_pg_games` | `int32` | `int` | singulier | — |
| 16 | `IPostPgWins` | `i_post_pg_wins` | `int32` | `int` | singulier | — |

### `ClientOptionModifiedEventTable`

- **Fichier C#** : `BusinessIntelligencePb/ClientOptionModifiedEventTable.cs`
- **Descripteur** : `bi_client_telemetry_pb.proto` (package `business_intelligence_pb`) — apparié par tags
- **Usage client** : interne / hors enveloppe consumer
- **Champs** : 2

| # | Champ C# | Nom proto | Type proto | Type C# | Label | oneof |
|---:|---|---|---|---|---|---|
| 12 | `IOptionType` | `i_option_type` | `business_intelligence_pb.BIClientOptionType` | `BIClientOptionType` | singulier | — |
| 13 | `SOptionValue` | `s_option_value` | `string` | `string` | singulier | — |

### `ClientShopErrorEventTable`

- **Fichier C#** : `BusinessIntelligencePb/ClientShopErrorEventTable.cs`
- **Descripteur** : `bi_client_telemetry_pb.proto` (package `business_intelligence_pb`) — apparié par tags
- **Usage client** : interne / hors enveloppe consumer
- **Champs** : 4

| # | Champ C# | Nom proto | Type proto | Type C# | Label | oneof |
|---:|---|---|---|---|---|---|
| 12 | `IEntitlementId` | `i_entitlement_id` | `uint32` | `uint` | singulier | — |
| 13 | `ICurrencyType` | `i_currency_type` | `common_pb.SteamDigitalCurrencyType` | `SteamDigitalCurrencyType` | singulier | — |
| 14 | `ICurrencyBalance` | `i_currency_balance` | `int32` | `int` | singulier | — |
| 15 | `IErrorType` | `i_error_type` | `business_intelligence_pb.BIClientShopErrorType` | `BIClientShopErrorType` | singulier | — |

### `ClientWalletBalanceTable`

- **Fichier C#** : `BusinessIntelligencePb/ClientWalletBalanceTable.cs`
- **Descripteur** : `bi_client_telemetry_pb.proto` (package `business_intelligence_pb`) — apparié par tags
- **Usage client** : interne / hors enveloppe consumer
- **Champs** : 2

| # | Champ C# | Nom proto | Type proto | Type C# | Label | oneof |
|---:|---|---|---|---|---|---|
| 12 | `ISoftCurrencyBalance` | `i_soft_currency_balance` | `int32` | `int` | singulier | — |
| 13 | `IHardCurrencyBalance` | `i_hard_currency_balance` | `int32` | `int` | singulier | — |

### `ClientWalletEventTable`

- **Fichier C#** : `BusinessIntelligencePb/ClientWalletEventTable.cs`
- **Descripteur** : `bi_client_telemetry_pb.proto` (package `business_intelligence_pb`) — apparié par tags
- **Usage client** : interne / hors enveloppe consumer
- **Champs** : 5

| # | Champ C# | Nom proto | Type proto | Type C# | Label | oneof |
|---:|---|---|---|---|---|---|
| 12 | `ICurrencyType` | `i_currency_type` | `common_pb.SteamDigitalCurrencyType` | `SteamDigitalCurrencyType` | singulier | — |
| 13 | `ICurrencyDelta` | `i_currency_delta` | `int32` | `int` | singulier | — |
| 14 | `IReason` | `i_reason` | `business_intelligence_pb.WalletEventReason` | `WalletEventReason` | singulier | — |
| 15 | `AEntitlements` | `a_entitlements` | `uint32` | `RepeatedField<UInt32>` | répété | — |
| 16 | `IPreviousCurrencyBalance` | `i_previous_currency_balance` | `int32` | `int` | singulier | — |

### `DecksUpdatedTable`

- **Fichier C#** : `BusinessIntelligencePb/DecksUpdatedTable.cs`
- **Descripteur** : `bi_server_account_pb.proto` (package `business_intelligence_pb`) — apparié par tags
- **Usage client** : interne / hors enveloppe consumer
- **Champs** : 1

| # | Champ C# | Nom proto | Type proto | Type C# | Label | oneof |
|---:|---|---|---|---|---|---|
| 1 | `JDecks` | `j_decks` | `string` | `string` | singulier | — |

### `DispatchBase`

- **Fichier C#** : `BusinessIntelligencePb/DispatchBase.cs`
- **Descripteur** : aucun descripteur récupéré — noms proto dérivés du C# et marqués `†`
- **Usage client** : interne / hors enveloppe consumer
- **Champs** : 2

| # | Champ C# | Nom proto | Type proto | Type C# | Label | oneof |
|---:|---|---|---|---|---|---|
| 1 | `LogName` | `log_name †` | `string` | `string` | singulier | — |
| 2 | `Dataset` | `dataset †` | `string` | `string` | singulier | — |

### `EndOfGameEventTable`

- **Fichier C#** : `BusinessIntelligencePb/EndOfGameEventTable.cs`
- **Descripteur** : `bi_server_game_pb.proto` (package `business_intelligence_pb`) — apparié par tags
- **Usage client** : interne / hors enveloppe consumer
- **Champs** : 12

| # | Champ C# | Nom proto | Type proto | Type C# | Label | oneof |
|---:|---|---|---|---|---|---|
| 1 | `IRegion` | `i_region` | `common_pb.Region` | `Region` | singulier | — |
| 2 | `SServerBuildId` | `s_server_build_id` | `string` | `string` | singulier | — |
| 3 | `IGameMode` | `i_game_mode` | `common_pb.GameMode` | `GameMode` | singulier | — |
| 4 | `SGameId` | `s_game_id` | `string` | `string` | singulier | — |
| 5 | `BIsAiFilled` | `b_is_ai_filled` | `bool` | `bool` | singulier | — |
| 6 | `TsGameStart` | `ts_game_start` | `int64` | `long` | singulier | — |
| 7 | `TsGameEnd` | `ts_game_end` | `int64` | `long` | singulier | — |
| 8 | `IGameDurationSeconds` | `i_game_duration_seconds` | `uint32` | `uint` | singulier | — |
| 9 | `IEventDay` | `i_event_day` | `int32` | `int` | singulier | — |
| 10 | `JPlayers` | `j_players` | `string` | `string` | singulier | — |
| 11 | `BIsSuddenDeath` | `b_is_sudden_death` | `bool` | `bool` | singulier | — |
| 12 | `BWasZombieGame` | `b_was_zombie_game` | `bool` | `bool` | singulier | — |

### `EndOfSpectateEventTable`

- **Fichier C#** : `BusinessIntelligencePb/EndOfSpectateEventTable.cs`
- **Descripteur** : `bi_server_game_pb.proto` (package `business_intelligence_pb`) — apparié par tags
- **Usage client** : interne / hors enveloppe consumer
- **Champs** : 8

| # | Champ C# | Nom proto | Type proto | Type C# | Label | oneof |
|---:|---|---|---|---|---|---|
| 1 | `TsSpectateStart` | `ts_spectate_start` | `int64` | `long` | singulier | — |
| 2 | `TsSpectateEnd` | `ts_spectate_end` | `int64` | `long` | singulier | — |
| 3 | `ISpectateDuration` | `i_spectate_duration` | `int32` | `int` | singulier | — |
| 4 | `NSpectatedPlayerId` | `n_spectated_player_id` | `uint64` | `ulong` | singulier | — |
| 5 | `SGameId` | `s_game_id` | `string` | `string` | singulier | — |
| 6 | `SSpectateSessionId` | `s_spectate_session_id` | `string` | `string` | singulier | — |
| 7 | `BGameEnded` | `b_game_ended` | `bool` | `bool` | singulier | — |
| 8 | `BIsDirectFriend` | `b_is_direct_friend` | `bool` | `bool` | singulier | — |

### `EntitlementGrantedTable`

- **Fichier C#** : `BusinessIntelligencePb/EntitlementGrantedTable.cs`
- **Descripteur** : `bi_server_reward_pb.proto` (package `business_intelligence_pb`) — apparié par tags
- **Usage client** : interne / hors enveloppe consumer
- **Champs** : 6

| # | Champ C# | Nom proto | Type proto | Type C# | Label | oneof |
|---:|---|---|---|---|---|---|
| 1 | `NFeatureFlags` | `n_feature_flags` | `uint64` | `ulong` | singulier | — |
| 2 | `NTransactionId` | `n_transaction_id` | `uint64` | `ulong` | singulier | — |
| 3 | `AEntitlements` | `a_entitlements` | `uint32` | `RepeatedField<UInt32>` | répété | — |
| 4 | `ISource` | `i_source` | `common_pb.RewardSourceType` | `RewardSourceType` | singulier | — |
| 5 | `ITrackId` | `i_track_id` | `uint32` | `uint` | singulier | — |
| 6 | `ITrackIndex` | `i_track_index` | `uint32` | `uint` | singulier | — |

### `MatchmakingEventTable`

- **Fichier C#** : `BusinessIntelligencePb/MatchmakingEventTable.cs`
- **Descripteur** : `bi_server_matchmaking_pb.proto` (package `business_intelligence_pb`) — apparié par tags
- **Usage client** : interne / hors enveloppe consumer
- **Champs** : 8

| # | Champ C# | Nom proto | Type proto | Type C# | Label | oneof |
|---:|---|---|---|---|---|---|
| 1 | `IRegion` | `i_region` | `common_pb.Region` | `Region` | singulier | — |
| 2 | `SServerBuildId` | `s_server_build_id` | `string` | `string` | singulier | — |
| 3 | `IEventDay` | `i_event_day` | `int32` | `int` | singulier | — |
| 4 | `IGameMode` | `i_game_mode` | `common_pb.GameMode` | `GameMode` | singulier | — |
| 5 | `SGameId` | `s_game_id` | `string` | `string` | singulier | — |
| 6 | `FUtilityScore` | `f_utility_score` | `double` | `double` | singulier | — |
| 7 | `BIsCancelled` | `b_is_cancelled` | `bool` | `bool` | singulier | — |
| 8 | `JPlayers` | `j_players` | `string` | `string` | singulier | — |

### `PlayerMatchmakingInfo`

- **Fichier C#** : `BusinessIntelligencePb/PlayerMatchmakingInfo.cs`
- **Descripteur** : `bi_server_matchmaking_pb.proto` (package `business_intelligence_pb`) — apparié par tags
- **Usage client** : interne / hors enveloppe consumer
- **Champs** : 12

| # | Champ C# | Nom proto | Type proto | Type C# | Label | oneof |
|---:|---|---|---|---|---|---|
| 1 | `BIsAi` | `b_is_ai` | `bool` | `bool` | singulier | — |
| 2 | `IAiProfileId` | `i_ai_profile_id` | `int32` | `int` | singulier | — |
| 3 | `IAlianceId` | `i_aliance_id` | `uint32` | `uint` | singulier | — |
| 4 | `IArmyId` | `i_army_id` | `uint32` | `uint` | singulier | — |
| 5 | `ILeague` | `i_league` | `common_pb.MatchmakingLeague` | `MatchmakingLeague` | singulier | — |
| 6 | `FInternalMmr` | `f_internal_mmr` | `double` | `double` | singulier | — |
| 7 | `IExternalMmr` | `i_external_mmr` | `int32` | `int` | singulier | — |
| 8 | `FVariance` | `f_variance` | `double` | `double` | singulier | — |
| 9 | `ILeaderboardRating` | `i_leaderboard_rating` | `int32` | `int` | singulier | — |
| 10 | `TsEnterQueue` | `ts_enter_queue` | `int64` | `long` | singulier | — |
| 11 | `IQueueDurationS` | `i_queue_duration_s` | `uint32` | `uint` | singulier | — |
| 12 | `IAiReason` | `i_ai_reason` | `common_pb.AIReason` | `AIReason` | singulier | — |

### `QuestClaimedTable`

- **Fichier C#** : `BusinessIntelligencePb/QuestClaimedTable.cs`
- **Descripteur** : `bi_server_reward_pb.proto` (package `business_intelligence_pb`) — apparié par tags
- **Usage client** : interne / hors enveloppe consumer
- **Champs** : 7

| # | Champ C# | Nom proto | Type proto | Type C# | Label | oneof |
|---:|---|---|---|---|---|---|
| 1 | `SGameId` | `s_game_id` | `string` | `string` | singulier | — |
| 2 | `IQuestId` | `i_quest_id` | `uint32` | `uint` | singulier | — |
| 3 | `IInstanceId` | `i_instance_id` | `int64` | `long` | singulier | — |
| 4 | `QuestType` | `quest_type` | `common_pb.QuestType` | `QuestType` | singulier | — |
| 5 | `STransactionId` | `s_transaction_id` | `string` | `string` | singulier | — |
| 6 | `ISeasonId` | `i_season_id` | `uint32` | `uint` | singulier | — |
| 7 | `ICreatedTime` | `i_created_time` | `int64` | `long` | singulier | — |

### `QuestProgressionTable`

- **Fichier C#** : `BusinessIntelligencePb/QuestProgressionTable.cs`
- **Descripteur** : `bi_server_reward_pb.proto` (package `business_intelligence_pb`) — apparié par tags
- **Usage client** : interne / hors enveloppe consumer
- **Champs** : 8

| # | Champ C# | Nom proto | Type proto | Type C# | Label | oneof |
|---:|---|---|---|---|---|---|
| 1 | `SGameId` | `s_game_id` | `string` | `string` | singulier | — |
| 2 | `IQuestId` | `i_quest_id` | `uint32` | `uint` | singulier | — |
| 3 | `IInstanceId` | `i_instance_id` | `int64` | `long` | singulier | — |
| 4 | `QuestType` | `quest_type` | `common_pb.QuestType` | `QuestType` | singulier | — |
| 5 | `STransactionId` | `s_transaction_id` | `string` | `string` | singulier | — |
| 6 | `NProgress` | `n_progress` | `uint64` | `ulong` | singulier | — |
| 7 | `ISeasonId` | `i_season_id` | `uint32` | `uint` | singulier | — |
| 8 | `ICreatedTime` | `i_created_time` | `int64` | `long` | singulier | — |

### `SampleClientTelemetryEventTable`

- **Fichier C#** : `BusinessIntelligencePb/SampleClientTelemetryEventTable.cs`
- **Descripteur** : `bi_client_telemetry_pb.proto` (package `business_intelligence_pb`) — apparié par tags
- **Usage client** : interne / hors enveloppe consumer
- **Champs** : 2

| # | Champ C# | Nom proto | Type proto | Type C# | Label | oneof |
|---:|---|---|---|---|---|---|
| 1 | `NSteamId` | `n_steam_id` | `uint64` | `ulong` | singulier | — |
| 2 | `BSampleData` | `b_sample_data` | `bool` | `bool` | singulier | — |

### `SessionEndTable`

- **Fichier C#** : `BusinessIntelligencePb/SessionEndTable.cs`
- **Descripteur** : `bi_server_front_pb.proto` (package `business_intelligence_pb`) — apparié par tags
- **Usage client** : interne / hors enveloppe consumer
- **Champs** : 1

| # | Champ C# | Nom proto | Type proto | Type C# | Label | oneof |
|---:|---|---|---|---|---|---|
| 1 | `ISessionDuration` | `i_session_duration` | `int64` | `long` | singulier | — |

### `SessionStartTable`

- **Fichier C#** : `BusinessIntelligencePb/SessionStartTable.cs`
- **Descripteur** : `bi_server_front_pb.proto` (package `business_intelligence_pb`) — apparié par tags
- **Usage client** : interne / hors enveloppe consumer
- **Champs** : 2

| # | Champ C# | Nom proto | Type proto | Type C# | Label | oneof |
|---:|---|---|---|---|---|---|
| 1 | `AEntitlements` | `a_entitlements` | `uint64` | `RepeatedField<UInt64>` | répété | — |
| 2 | `JExperiments` | `j_experiments` | `string` | `string` | singulier | — |

## Énumérations

### `BIClientDeckModifiedActionType`

- **Fichier C#** : `BIClientDeckModifiedActionType.cs`
- **Descripteur** : `bi_client_telemetry_pb.proto`
- **Valeurs** : 5

| Nombre | Valeur C# | Libellé proto |
|---:|---|---|
| 0 | `Equip` | `BI_CLIENT_DECK_MODIFIED_ACTION_TYPE_EQUIP` |
| 1 | `Swap` | `BI_CLIENT_DECK_MODIFIED_ACTION_TYPE_SWAP` |
| 2 | `Remove` | `BI_CLIENT_DECK_MODIFIED_ACTION_TYPE_REMOVE` |
| 3 | `LoadRecommended` | `BI_CLIENT_DECK_MODIFIED_ACTION_TYPE_LOAD_RECOMMENDED` |
| 4 | `LoadSaved` | `BI_CLIENT_DECK_MODIFIED_ACTION_TYPE_LOAD_SAVED` |

### `BIClientErrorType`

- **Fichier C#** : `BIClientErrorType.cs`
- **Descripteur** : `bi_client_telemetry_pb.proto`
- **Valeurs** : 3

| Nombre | Valeur C# | Libellé proto |
|---:|---|---|
| 0 | `CloudStorageUninitialized` | `BI_CLIENT_ERROR_TYPE_CLOUD_STORAGE_UNINITIALIZED` |
| 1 | `CloudStorageMaxFiles` | `BI_CLIENT_ERROR_TYPE_CLOUD_STORAGE_MAX_FILES` |
| 2 | `CloudStorageInsufficientStorage` | `BI_CLIENT_ERROR_TYPE_CLOUD_STORAGE_INSUFFICIENT_STORAGE` |

### `BIClientOptionType`

- **Fichier C#** : `BIClientOptionType.cs`
- **Descripteur** : `bi_client_telemetry_pb.proto`
- **Valeurs** : 2

| Nombre | Valeur C# | Libellé proto |
|---:|---|---|
| 0 | `FocusFire` | `BI_CLIENT_OPTION_TYPE_FOCUS_FIRE` |
| 1 | `InvertMousePan` | `BI_CLIENT_OPTION_TYPE_INVERT_MOUSE_PAN` |

### `BIClientShopErrorType`

- **Fichier C#** : `BIClientShopErrorType.cs`
- **Descripteur** : `bi_client_telemetry_pb.proto`
- **Valeurs** : 1

| Nombre | Valeur C# | Libellé proto |
|---:|---|---|
| 0 | `CraftFailed` | `BI_CLIENT_SHOP_ERROR_TYPE_CRAFT_FAILED` |

### `BIMessageType`

- **Fichier C#** : `BIMessageType.cs`
- **Descripteur** : `bi_client_telemetry_pb.proto`
- **Valeurs** : 2

| Nombre | Valeur C# | Libellé proto |
|---:|---|---|
| 0 | `Server` | `BI_MESSAGE_TYPE_SERVER` |
| 1 | `Client` | `BI_MESSAGE_TYPE_CLIENT` |

### `FTUEEventType`

- **Fichier C#** : `FTUEEventType.cs`
- **Descripteur** : `bi_client_telemetry_pb.proto`
- **Valeurs** : 16

| Nombre | Valeur C# | Libellé proto |
|---:|---|---|
| 0 | `EnableFocusFire` | `FTUE_EVENT_TYPE_ENABLE_FOCUS_FIRE` |
| 1 | `DisableFocusFire` | `FTUE_EVENT_TYPE_DISABLE_FOCUS_FIRE` |
| 2 | `Tutorial1Start` | `FTUE_EVENT_TYPE_TUTORIAL1_START` |
| 3 | `Tutorial1Complete` | `FTUE_EVENT_TYPE_TUTORIAL1_COMPLETE` |
| 4 | `Tutorial2Start` | `FTUE_EVENT_TYPE_TUTORIAL2_START` |
| 5 | `Tutorial2Complete` | `FTUE_EVENT_TYPE_TUTORIAL2_COMPLETE` |
| 6 | `Tutorial1ReplayStart` | `FTUE_EVENT_TYPE_TUTORIAL1_REPLAY_START` |
| 7 | `Tutorial1ReplayComplete` | `FTUE_EVENT_TYPE_TUTORIAL1_REPLAY_COMPLETE` |
| 8 | `Tutorial2ReplayStart` | `FTUE_EVENT_TYPE_TUTORIAL2_REPLAY_START` |
| 9 | `Tutorial2ReplayComplete` | `FTUE_EVENT_TYPE_TUTORIAL2_REPLAY_COMPLETE` |
| 10 | `PgGameWon` | `FTUE_EVENT_TYPE_PG_GAME_WON` |
| 11 | `PgGameLost` | `FTUE_EVENT_TYPE_PG_GAME_LOST` |
| 12 | `PgComplete` | `FTUE_EVENT_TYPE_PG_COMPLETE` |
| 13 | `PostPgGameWon` | `FTUE_EVENT_TYPE_POST_PG_GAME_WON` |
| 14 | `PostPgGameLost` | `FTUE_EVENT_TYPE_POST_PG_GAME_LOST` |
| 15 | `Graduation` | `FTUE_EVENT_TYPE_GRADUATION` |

### `WalletEventReason`

- **Fichier C#** : `WalletEventReason.cs`
- **Descripteur** : `bi_client_telemetry_pb.proto`
- **Valeurs** : 5

| Nombre | Valeur C# | Libellé proto |
|---:|---|---|
| 0 | `GamesPlayedReward` | `WALLET_EVENT_REASON_GAMES_PLAYED_REWARD` |
| 1 | `UnitUnlock` | `WALLET_EVENT_REASON_UNIT_UNLOCK` |
| 2 | `CosmeticUnlock` | `WALLET_EVENT_REASON_COSMETIC_UNLOCK` |
| 3 | `QuestReward` | `WALLET_EVENT_REASON_QUEST_REWARD` |
| 4 | `ProgressionReward` | `WALLET_EVENT_REASON_PROGRESSION_REWARD` |

## Énumérations `oneof`

### `BiClientMessagesOneofCase`

- **Fichier C#** : `BIClientTelemetryNotification.cs`
- **Message** : `BIClientTelemetryNotification`
- **Cas** : 9

| Nombre | Cas |
|---:|---|
| 1 | `SampleClientTelemetry` |
| 2 | `ClientWalletTelemetry` |
| 3 | `ClientFtueTelemetry` |
| 4 | `ClientWalletBalanceTelemetry` |
| 5 | `ClientErrorEventTelemetry` |
| 6 | `ClientShopErrorTelemetry` |
| 7 | `ClientOptionTelemetry` |
| 9 | `ClientDeckModifiedTelemetry` |
| 10 | `ClientCosmeticsModifiedTelemetry` |

## Infrastructure gRPC

Classes générées par `grpc_csharp_plugin` : elles ne transportent pas de données mais portent le contrat (descripteur, base de service, cache de messages).

| Type | Genre | Fichier C# |
|---|---|---|
| `BiClientTelemetryPbReflection` | reflection | `BiClientTelemetryPbReflection.cs` |
| `BiServerAccountPbReflection` | reflection | `BiServerAccountPbReflection.cs` |
| `BiServerCommonPbReflection` | reflection | `BiServerCommonPbReflection.cs` |
| `BiServerFrontPbReflection` | reflection | `BiServerFrontPbReflection.cs` |
| `BiServerGamePbReflection` | reflection | `BiServerGamePbReflection.cs` |
| `BiServerMatchmakingPbReflection` | reflection | `BiServerMatchmakingPbReflection.cs` |
| `BiServerRewardPbReflection` | reflection | `BiServerRewardPbReflection.cs` |

## Inventaire des types

| Type | Genre | Éléments |
|---|---|---:|
| `BIClientDeckModifiedActionType` | enum | 5 |
| `BIClientErrorType` | enum | 3 |
| `BIClientOptionType` | enum | 2 |
| `BIClientShopErrorType` | enum | 1 |
| `BIMessageType` | enum | 2 |
| `FTUEEventType` | enum | 16 |
| `WalletEventReason` | enum | 5 |
| `BiClientMessagesOneofCase` | enum oneof | 9 |
| `ABetterChoiceExperiment` | message | 3 |
| `ABetterChoiceExperiments` | message | 1 |
| `ABExposureTable` | message | 2 |
| `AccountCreationTable` | message | 1 |
| `BattlepassEventTable` | message | 10 |
| `BIClientTelemetryNotification` | message | 9 |
| `BIGameAnalyticsStat` | message | 3 |
| `BIGameAnalyticsStats` | message | 1 |
| `BIPlayerCheatModifiers` | message | 3 |
| `BIPlayerGameStatistics` | message | 33 |
| `BIPlayerInfo` | message | 19 |
| `BIPlayerMMRInfo` | message | 10 |
| `ClientCosmeticsModifiedTable` | message | 3 |
| `ClientDeckModifiedTable` | message | 4 |
| `ClientErrorEventTable` | message | 1 |
| `ClientFTUEEventTable` | message | 5 |
| `ClientOptionModifiedEventTable` | message | 2 |
| `ClientShopErrorEventTable` | message | 4 |
| `ClientWalletBalanceTable` | message | 2 |
| `ClientWalletEventTable` | message | 5 |
| `DecksUpdatedTable` | message | 1 |
| `DispatchBase` | message | 2 |
| `EndOfGameEventTable` | message | 12 |
| `EndOfSpectateEventTable` | message | 8 |
| `EntitlementGrantedTable` | message | 6 |
| `MatchmakingEventTable` | message | 8 |
| `PlayerMatchmakingInfo` | message | 12 |
| `QuestClaimedTable` | message | 7 |
| `QuestProgressionTable` | message | 8 |
| `SampleClientTelemetryEventTable` | message | 2 |
| `SessionEndTable` | message | 1 |
| `SessionStartTable` | message | 2 |
| `BiClientTelemetryPbReflection` | reflection | 0 |
| `BiServerAccountPbReflection` | reflection | 0 |
| `BiServerCommonPbReflection` | reflection | 0 |
| `BiServerFrontPbReflection` | reflection | 0 |
| `BiServerGamePbReflection` | reflection | 0 |
| `BiServerMatchmakingPbReflection` | reflection | 0 |
| `BiServerRewardPbReflection` | reflection | 0 |
