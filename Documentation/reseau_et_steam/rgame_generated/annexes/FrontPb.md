# Annexe — namespace `FrontPb`

Généré le 2026-11-08 depuis l'inventaire C#. **Ne pas éditer.**

- Messages : **93**
- Énumérations : **3**
- Énumérations oneof : **5**
- Services : **1**
- Types d'infrastructure (gRPC) : **5**

## Messages

### `CancelInviteToPartyRequest`

- **Fichier C#** : `FrontPb/CancelInviteToPartyRequest.cs`
- **Descripteur** : `front_party_pb.proto` (package `front_pb`) — apparié par tags
- **Usage client** : envoyé par le client (`*ServerConsumer`)
- **Champs** : 2

| # | Champ C# | Nom proto | Type proto | Type C# | Label | oneof |
|---:|---|---|---|---|---|---|
| 1 | `PlayerHandle` | `player_handle` | `common_pb.PlayerHandle` | `PlayerHandle` | singulier | — |
| 2 | `FrontSender` | `front_sender` | `common_pb.PlayerHandleWithName` | `PlayerHandleWithName` | singulier | — |

### `CancelInviteToPartyResponse`

- **Fichier C#** : `FrontPb/CancelInviteToPartyResponse.cs`
- **Descripteur** : `front_party_pb.proto` (package `front_pb`) — apparié par tags
- **Usage client** : reçu par le client (`*ClientConsumer`)
- **Champs** : 1

| # | Champ C# | Nom proto | Type proto | Type C# | Label | oneof |
|---:|---|---|---|---|---|---|
| 1 | `PlayerHandle` | `player_handle` | `common_pb.PlayerHandle` | `PlayerHandle` | singulier | — |

### `ChangeLobbyGameMode`

- **Fichier C#** : `FrontPb/ChangeLobbyGameMode.cs`
- **Descripteur** : `front_party_pb.proto` (package `front_pb`) — apparié par tags
- **Usage client** : interne / hors enveloppe consumer
- **Champs** : 1

| # | Champ C# | Nom proto | Type proto | Type C# | Label | oneof |
|---:|---|---|---|---|---|---|
| 1 | `NewMode` | `new_mode` | `common_pb.GameMode` | `GameMode` | singulier | — |

### `ClearLastGameConnectionInfoRequest`

- **Fichier C#** : `FrontPb/ClearLastGameConnectionInfoRequest.cs`
- **Descripteur** : `front_pb.proto` (package `front_pb`) — apparié par tags
- **Usage client** : envoyé par le client (`*ServerConsumer`)
- **Champs** : 1

| # | Champ C# | Nom proto | Type proto | Type C# | Label | oneof |
|---:|---|---|---|---|---|---|
| 1 | `GameHandle` | `game_handle` | `common_pb.GameHandle` | `GameHandle` | singulier | — |

### `ClearLastGameConnectionInfoResponse`

- **Fichier C#** : `FrontPb/ClearLastGameConnectionInfoResponse.cs`
- **Descripteur** : `front_pb.proto` (package `front_pb`) — apparié par tags
- **Usage client** : reçu par le client (`*ClientConsumer`)
- **Champs** : 0

Message sans champ : marqueur de notification ou de réponse.

### `ClientCheckVersionRequest`

- **Fichier C#** : `FrontPb/ClientCheckVersionRequest.cs`
- **Descripteur** : `front_pb.proto` (package `front_pb`) — apparié par tags
- **Usage client** : envoyé par le client (`*ServerConsumer`)
- **Champs** : 1

| # | Champ C# | Nom proto | Type proto | Type C# | Label | oneof |
|---:|---|---|---|---|---|---|
| 1 | `ClientConfig` | `client_config` | `common_pb.ClientConfig` | `ClientConfig` | singulier | — |

### `ClientCheckVersionResponse`

- **Fichier C#** : `FrontPb/ClientCheckVersionResponse.cs`
- **Descripteur** : `front_pb.proto` (package `front_pb`) — apparié par tags
- **Usage client** : reçu par le client (`*ClientConsumer`)
- **Champs** : 1

| # | Champ C# | Nom proto | Type proto | Type C# | Label | oneof |
|---:|---|---|---|---|---|---|
| 1 | `FrontVersionResponse` | `front_version_response` | `common_pb.VersionResponse` | `VersionResponse` | singulier | — |

### `CreateLobbyRequest`

- **Fichier C#** : `FrontPb/CreateLobbyRequest.cs`
- **Descripteur** : `front_party_pb.proto` (package `front_pb`) — apparié par tags
- **Usage client** : envoyé par le client (`*ServerConsumer`)
- **Champs** : 8

| # | Champ C# | Nom proto | Type proto | Type C# | Label | oneof |
|---:|---|---|---|---|---|---|
| 1 | `HostPlayer` | `host_player` | `common_pb.PlayerHandleWithName` | `PlayerHandleWithName` | singulier | — |
| 2 | `HostFrontHandle` | `host_front_handle` | `common_pb.ServiceHandle` | `ServiceHandle` | singulier | — |
| 3 | `GameMode` | `game_mode` | `common_pb.GameMode` | `GameMode` | singulier | — |
| 4 | `Region` | `region` | `common_pb.Region` | `Region` | singulier | — |
| 5 | `GameConfigParams` | `game_config_params` | `common_pb.GameConfigParameters` | `GameConfigParameters` | singulier | — |
| 6 | `BannerId` | `banner_id` | `uint32` | `uint` | singulier | — |
| 7 | `PortraitId` | `portrait_id` | `uint32` | `uint` | singulier | — |
| 8 | `Rating` | `rating` | `common_pb.MatchmakingRating` | `MatchmakingRating` | singulier | — |

### `CreateLobbyResponse`

- **Fichier C#** : `FrontPb/CreateLobbyResponse.cs`
- **Descripteur** : `front_party_pb.proto` (package `front_pb`) — apparié par tags
- **Usage client** : reçu par le client (`*ClientConsumer`)
- **Champs** : 1

| # | Champ C# | Nom proto | Type proto | Type C# | Label | oneof |
|---:|---|---|---|---|---|---|
| 1 | `LobbyState` | `lobby_state` | `front_pb.LobbyStateNotification` | `LobbyStateNotification` | singulier | — |

### `CustomGameCreatedNotification`

- **Fichier C#** : `FrontPb/CustomGameCreatedNotification.cs`
- **Descripteur** : `front_pb.proto` (package `front_pb`) — apparié par tags
- **Usage client** : reçu par le client (`*ClientConsumer`)
- **Champs** : 2

| # | Champ C# | Nom proto | Type proto | Type C# | Label | oneof |
|---:|---|---|---|---|---|---|
| 1 | `CreatedGame` | `created_game` | `common_pb.GameConnectionInfo` | `GameConnectionInfo` | singulier | — |
| 2 | `PlayerHandle` | `player_handle` | `common_pb.PlayerHandle` | `PlayerHandle` | singulier | — |

### `DebugAddJudgeTimingCommand`

- **Fichier C#** : `FrontPb/DebugAddJudgeTimingCommand.cs`
- **Descripteur** : `front_debug_pb.proto` (package `front_pb`) — apparié par tags
- **Usage client** : interne / hors enveloppe consumer
- **Champs** : 1

| # | Champ C# | Nom proto | Type proto | Type C# | Label | oneof |
|---:|---|---|---|---|---|---|
| 1 | `DurationSeconds` | `duration_seconds` | `int32` | `int` | singulier | — |

### `DebugClearFeatureFlagsCommand`

- **Fichier C#** : `FrontPb/DebugClearFeatureFlagsCommand.cs`
- **Descripteur** : `front_debug_pb.proto` (package `front_pb`) — apparié par tags
- **Usage client** : interne / hors enveloppe consumer
- **Champs** : 0

Message sans champ : marqueur de notification ou de réponse.

### `DebugClearMatchmakingRatingCommand`

- **Fichier C#** : `FrontPb/DebugClearMatchmakingRatingCommand.cs`
- **Descripteur** : `front_debug_pb.proto` (package `front_pb`) — apparié par tags
- **Usage client** : interne / hors enveloppe consumer
- **Champs** : 1

| # | Champ C# | Nom proto | Type proto | Type C# | Label | oneof |
|---:|---|---|---|---|---|---|
| 1 | `GameMode` | `game_mode` | `common_pb.GameMode` | `GameMode` | singulier | — |

### `DebugClearProgressionCommand`

- **Fichier C#** : `FrontPb/DebugClearProgressionCommand.cs`
- **Descripteur** : `front_debug_pb.proto` (package `front_pb`) — apparié par tags
- **Usage client** : interne / hors enveloppe consumer
- **Champs** : 0

Message sans champ : marqueur de notification ou de réponse.

### `DebugClearSurveyStatusCommand`

- **Fichier C#** : `FrontPb/DebugClearSurveyStatusCommand.cs`
- **Descripteur** : `front_debug_pb.proto` (package `front_pb`) — apparié par tags
- **Usage client** : interne / hors enveloppe consumer
- **Champs** : 0

Message sans champ : marqueur de notification ou de réponse.

### `DebugCommandNotification`

- **Fichier C#** : `FrontPb/DebugCommandNotification.cs`
- **Descripteur** : `front_debug_pb.proto` (package `front_pb`) — apparié par tags
- **Usage client** : envoyé par le client (`*ServerConsumer`)
- **Champs** : 27

| # | Champ C# | Nom proto | Type proto | Type C# | Label | oneof |
|---:|---|---|---|---|---|---|
| 10 | `ClearProgression` | `clear_progression` | `front_pb.DebugClearProgressionCommand` | `DebugClearProgressionCommand` | singulier | debug_command |
| 11 | `ModifyStatSource` | `modify_stat_source` | `front_pb.DebugModifyStatSourceCommand` | `DebugModifyStatSourceCommand` | singulier | debug_command |
| 12 | `ClearFeatureFlags` | `clear_feature_flags` | `front_pb.DebugClearFeatureFlagsCommand` | `DebugClearFeatureFlagsCommand` | singulier | debug_command |
| 13 | `SetFeatureFlag` | `set_feature_flag` | `front_pb.DebugSetFeatureFlagCommand` | `DebugSetFeatureFlagCommand` | singulier | debug_command |
| 14 | `SetExternalRating` | `set_external_rating` | `front_pb.DebugSetExternalRatingCommand` | `DebugSetExternalRatingCommand` | singulier | debug_command |
| 15 | `SetServerTimeTravel` | `set_server_time_travel` | `front_pb.DebugSetServerTimeTravelCommand` | `DebugSetServerTimeTravelCommand` | singulier | debug_command |
| 16 | `ClearMatchmakingRating` | `clear_matchmaking_rating` | `front_pb.DebugClearMatchmakingRatingCommand` | `DebugClearMatchmakingRatingCommand` | singulier | debug_command |
| 17 | `SetMatchmakingRating` | `set_matchmaking_rating` | `front_pb.DebugSetMatchmakingRatingCommand` | `DebugSetMatchmakingRatingCommand` | singulier | debug_command |
| 18 | `ForceGrantQuests` | `force_grant_quests` | `front_pb.DebugForceGrantQuestsCommand` | `DebugForceGrantQuestsCommand` | singulier | debug_command |
| 19 | `ForceAbQuestGroup` | `force_ab_quest_group` | `front_pb.DebugForceABQuestGroupCommand` | `DebugForceABQuestGroupCommand` | singulier | debug_command |
| 20 | `CompleteAllQuests` | `complete_all_quests` | `front_pb.DebugCompleteAllQuestsCommand` | `DebugCompleteAllQuestsCommand` | singulier | debug_command |
| 21 | `ForceAbLosingBotPgProb` | `force_ab_losing_bot_pg_prob` | `front_pb.DebugForceABLosingBotProbabilityInPGCommand` | `DebugForceABLosingBotProbabilityInPGCommand` | singulier | debug_command |
| 22 | `ForceAbLosingBotPostGradGroup` | `force_ab_losing_bot_post_grad_group` | `front_pb.DebugForceABPostGradLosingBotGroupCommand` | `DebugForceABPostGradLosingBotGroupCommand` | singulier | debug_command |
| 23 | `ForceAbLosingBotPostPgGroup` | `force_ab_losing_bot_post_pg_group` | `front_pb.DebugForceABPostPGLosingBotGroupCommand` | `DebugForceABPostPGLosingBotGroupCommand` | singulier | debug_command |
| 24 | `ForceAbFtueGradCondsGroup` | `force_ab_ftue_grad_conds_group` | `front_pb.DebugForceABFTUEGradCondsGroupCommand` | `DebugForceABFTUEGradCondsGroupCommand` | singulier | debug_command |
| 25 | `ForceAbBattlepassXpMultiplier` | `force_ab_battlepass_xp_multiplier` | `front_pb.DebugForceABBattlePassXPMultiplierCommand` | `DebugForceABBattlePassXPMultiplierCommand` | singulier | debug_command |
| 26 | `AddJudgeTiming` | `add_judge_timing` | `front_pb.DebugAddJudgeTimingCommand` | `DebugAddJudgeTimingCommand` | singulier | debug_command |
| 27 | `ForceNextDailyLoginRewardGrant` | `force_next_daily_login_reward_grant` | `front_pb.DebugForceNextDailyLoginRewardGrantCommand` | `DebugForceNextDailyLoginRewardGrantCommand` | singulier | debug_command |
| 28 | `ForceServerBasedDisconnect` | `force_server_based_disconnect` | `front_pb.DebugForceServerBasedDisconnectCommand` | `DebugForceServerBasedDisconnectCommand` | singulier | debug_command |
| 29 | `ForceAbFtueGradConds` | `force_ab_ftue_grad_conds` | `front_pb.DebugForceABFTUEGradCondsCommand` | `DebugForceABFTUEGradCondsCommand` | singulier | debug_command |
| 30 | `ForceAbPostGradLosingBotProb` | `force_ab_post_grad_losing_bot_prob` | `front_pb.DebugForceABPostGradLosingBotProbCommand` | `DebugForceABPostGradLosingBotProbCommand` | singulier | debug_command |
| 31 | `ResetFulfilledTwitchDrops` | `reset_fulfilled_twitch_drops` | `front_pb.DebugResetFulfilledTwitchDropsCommand` | `DebugResetFulfilledTwitchDropsCommand` | singulier | debug_command |
| 32 | `ForceAbPgProgressionGroup` | `force_ab_pg_progression_group` | `front_pb.DebugForceABPGProgressionGroupCommand` | `DebugForceABPGProgressionGroupCommand` | singulier | debug_command |
| 33 | `ForceAbPgBotDifficultyGroup` | `force_ab_pg_bot_difficulty_group` | `front_pb.DebugForceABPGBotDifficultyGroupCommand` | `DebugForceABPGBotDifficultyGroupCommand` | singulier | debug_command |
| 34 | `FakeSocialLinkRewards` | `fake_social_link_rewards` | `front_pb.DebugFakeSocialLinkRewardsCommand` | `DebugFakeSocialLinkRewardsCommand` | singulier | debug_command |
| 35 | `ForceAbShowIntelBarAtStart` | `force_ab_show_intel_bar_at_start` | `front_pb.DebugForceABShowIntelBarAtStartCommand` | `DebugForceABShowIntelBarAtStartCommand` | singulier | debug_command |
| 36 | `ClearSurveyStatus` | `clear_survey_status` | `front_pb.DebugClearSurveyStatusCommand` | `DebugClearSurveyStatusCommand` | singulier | debug_command |

### `DebugCompleteAllQuestsCommand`

- **Fichier C#** : `FrontPb/DebugCompleteAllQuestsCommand.cs`
- **Descripteur** : `front_debug_pb.proto` (package `front_pb`) — apparié par tags
- **Usage client** : interne / hors enveloppe consumer
- **Champs** : 0

Message sans champ : marqueur de notification ou de réponse.

### `DebugFakeSocialLinkRewardsCommand`

- **Fichier C#** : `FrontPb/DebugFakeSocialLinkRewardsCommand.cs`
- **Descripteur** : `front_debug_pb.proto` (package `front_pb`) — apparié par tags
- **Usage client** : interne / hors enveloppe consumer
- **Champs** : 2

| # | Champ C# | Nom proto | Type proto | Type C# | Label | oneof |
|---:|---|---|---|---|---|---|
| 1 | `SocialLinkType` | `social_link_type` | `common_pb.SocialLinkTypeFlag` | `SocialLinkTypeFlag` | singulier | — |
| 2 | `SocialLinkRewardIds` | `social_link_reward_ids` | `uint32` | `RepeatedField<UInt32>` | répété | — |

### `DebugForceABBattlePassXPMultiplierCommand`

- **Fichier C#** : `FrontPb/DebugForceABBattlePassXPMultiplierCommand.cs`
- **Descripteur** : `front_debug_pb.proto` (package `front_pb`) — apparié par tags
- **Usage client** : interne / hors enveloppe consumer
- **Champs** : 1

| # | Champ C# | Nom proto | Type proto | Type C# | Label | oneof |
|---:|---|---|---|---|---|---|
| 1 | `Multiplier` | `multiplier` | `double` | `double` | singulier | — |

### `DebugForceABFTUEGradCondsCommand`

- **Fichier C#** : `FrontPb/DebugForceABFTUEGradCondsCommand.cs`
- **Descripteur** : `front_debug_pb.proto` (package `front_pb`) — apparié par tags
- **Usage client** : interne / hors enveloppe consumer
- **Champs** : 3

| # | Champ C# | Nom proto | Type proto | Type C# | Label | oneof |
|---:|---|---|---|---|---|---|
| 1 | `RankedGames` | `ranked_games` | `int64` | `long` | singulier | — |
| 2 | `TotalGames` | `total_games` | `int64` | `long` | singulier | — |
| 3 | `ExternalRating` | `external_rating` | `int32` | `int` | singulier | — |

### `DebugForceABFTUEGradCondsGroupCommand`

- **Fichier C#** : `FrontPb/DebugForceABFTUEGradCondsGroupCommand.cs`
- **Descripteur** : `front_debug_pb.proto` (package `front_pb`) — apparié par tags
- **Usage client** : interne / hors enveloppe consumer
- **Champs** : 1

| # | Champ C# | Nom proto | Type proto | Type C# | Label | oneof |
|---:|---|---|---|---|---|---|
| 1 | `Group` | `group` | `int64` | `long` | singulier | — |

### `DebugForceABLosingBotProbabilityInPGCommand`

- **Fichier C#** : `FrontPb/DebugForceABLosingBotProbabilityInPGCommand.cs`
- **Descripteur** : `front_debug_pb.proto` (package `front_pb`) — apparié par tags
- **Usage client** : interne / hors enveloppe consumer
- **Champs** : 1

| # | Champ C# | Nom proto | Type proto | Type C# | Label | oneof |
|---:|---|---|---|---|---|---|
| 1 | `Probability` | `probability` | `double` | `double` | singulier | — |

### `DebugForceABPGBotDifficultyGroupCommand`

- **Fichier C#** : `FrontPb/DebugForceABPGBotDifficultyGroupCommand.cs`
- **Descripteur** : `front_debug_pb.proto` (package `front_pb`) — apparié par tags
- **Usage client** : interne / hors enveloppe consumer
- **Champs** : 1

| # | Champ C# | Nom proto | Type proto | Type C# | Label | oneof |
|---:|---|---|---|---|---|---|
| 1 | `Group` | `group` | `int64` | `long` | singulier | — |

### `DebugForceABPGProgressionGroupCommand`

- **Fichier C#** : `FrontPb/DebugForceABPGProgressionGroupCommand.cs`
- **Descripteur** : `front_debug_pb.proto` (package `front_pb`) — apparié par tags
- **Usage client** : interne / hors enveloppe consumer
- **Champs** : 1

| # | Champ C# | Nom proto | Type proto | Type C# | Label | oneof |
|---:|---|---|---|---|---|---|
| 1 | `Group` | `group` | `int64` | `long` | singulier | — |

### `DebugForceABPostGradLosingBotGroupCommand`

- **Fichier C#** : `FrontPb/DebugForceABPostGradLosingBotGroupCommand.cs`
- **Descripteur** : `front_debug_pb.proto` (package `front_pb`) — apparié par tags
- **Usage client** : interne / hors enveloppe consumer
- **Champs** : 1

| # | Champ C# | Nom proto | Type proto | Type C# | Label | oneof |
|---:|---|---|---|---|---|---|
| 1 | `Group` | `group` | `int64` | `long` | singulier | — |

### `DebugForceABPostGradLosingBotProbCommand`

- **Fichier C#** : `FrontPb/DebugForceABPostGradLosingBotProbCommand.cs`
- **Descripteur** : `front_debug_pb.proto` (package `front_pb`) — apparié par tags
- **Usage client** : interne / hors enveloppe consumer
- **Champs** : 2

| # | Champ C# | Nom proto | Type proto | Type C# | Label | oneof |
|---:|---|---|---|---|---|---|
| 1 | `ProbMult` | `prob_mult` | `double` | `double` | singulier | — |
| 2 | `ProbConstant` | `prob_constant` | `double` | `double` | singulier | — |

### `DebugForceABPostPGLosingBotGroupCommand`

- **Fichier C#** : `FrontPb/DebugForceABPostPGLosingBotGroupCommand.cs`
- **Descripteur** : `front_debug_pb.proto` (package `front_pb`) — apparié par tags
- **Usage client** : interne / hors enveloppe consumer
- **Champs** : 1

| # | Champ C# | Nom proto | Type proto | Type C# | Label | oneof |
|---:|---|---|---|---|---|---|
| 1 | `Group` | `group` | `int64` | `long` | singulier | — |

### `DebugForceABQuestGroupCommand`

- **Fichier C#** : `FrontPb/DebugForceABQuestGroupCommand.cs`
- **Descripteur** : `front_debug_pb.proto` (package `front_pb`) — apparié par tags
- **Usage client** : interne / hors enveloppe consumer
- **Champs** : 1

| # | Champ C# | Nom proto | Type proto | Type C# | Label | oneof |
|---:|---|---|---|---|---|---|
| 1 | `QuestGroup` | `quest_group` | `int64` | `long` | singulier | — |

### `DebugForceABShowIntelBarAtStartCommand`

- **Fichier C#** : `FrontPb/DebugForceABShowIntelBarAtStartCommand.cs`
- **Descripteur** : `front_debug_pb.proto` (package `front_pb`) — apparié par tags
- **Usage client** : interne / hors enveloppe consumer
- **Champs** : 1

| # | Champ C# | Nom proto | Type proto | Type C# | Label | oneof |
|---:|---|---|---|---|---|---|
| 1 | `ShowIntelBar` | `show_intel_bar` | `bool` | `bool` | singulier | — |

### `DebugForceGrantQuestsCommand`

- **Fichier C#** : `FrontPb/DebugForceGrantQuestsCommand.cs`
- **Descripteur** : `front_debug_pb.proto` (package `front_pb`) — apparié par tags
- **Usage client** : interne / hors enveloppe consumer
- **Champs** : 1

| # | Champ C# | Nom proto | Type proto | Type C# | Label | oneof |
|---:|---|---|---|---|---|---|
| 1 | `ForceDailyGrantQuestsCount` | `force_daily_grant_quests_count` | `int32` | `int` | singulier | — |

### `DebugForceNextDailyLoginRewardGrantCommand`

- **Fichier C#** : `FrontPb/DebugForceNextDailyLoginRewardGrantCommand.cs`
- **Descripteur** : `front_debug_pb.proto` (package `front_pb`) — apparié par tags
- **Usage client** : interne / hors enveloppe consumer
- **Champs** : 0

Message sans champ : marqueur de notification ou de réponse.

### `DebugForceServerBasedDisconnectCommand`

- **Fichier C#** : `FrontPb/DebugForceServerBasedDisconnectCommand.cs`
- **Descripteur** : `front_debug_pb.proto` (package `front_pb`) — apparié par tags
- **Usage client** : interne / hors enveloppe consumer
- **Champs** : 1

| # | Champ C# | Nom proto | Type proto | Type C# | Label | oneof |
|---:|---|---|---|---|---|---|
| 1 | `Error` | `error` | `common_pb.Error` | `Error` | singulier | — |

### `DebugGameInstanceListNotification`

- **Fichier C#** : `FrontPb/DebugGameInstanceListNotification.cs`
- **Descripteur** : `front_matchmaking_pb.proto` (package `front_pb`) — apparié par tags
- **Usage client** : interne / hors enveloppe consumer
- **Champs** : 1

| # | Champ C# | Nom proto | Type proto | Type C# | Label | oneof |
|---:|---|---|---|---|---|---|
| 1 | `Instances` | `instances` | `common_pb.GameConnectionInfo` | `RepeatedField<GameConnectionInfo>` | répété | — |

### `DebugInfoUpdateNotification`

- **Fichier C#** : `FrontPb/DebugInfoUpdateNotification.cs`
- **Descripteur** : `front_matchmaking_pb.proto` (package `front_pb`) — apparié par tags
- **Usage client** : reçu par le client (`*ClientConsumer`)
- **Champs** : 4

| # | Champ C# | Nom proto | Type proto | Type C# | Label | oneof |
|---:|---|---|---|---|---|---|
| 1 | `Instances` | `instances` | `common_pb.GameConnectionInfo` | `RepeatedField<GameConnectionInfo>` | répété | — |
| 2 | `QueueStates` | `queue_states` | `front_pb.MatchmakingQueueInfo` | `RepeatedField<MatchmakingQueueInfo>` | répété | — |
| 3 | `ConnectedClientCount` | `connected_client_count` | `int32` | `int` | singulier | — |
| 4 | `TimeTravelServerTimeUnixSeconds` | `time_travel_server_time_unix_seconds` | `int64` | `long` | singulier | — |

### `DebugMatchmakingQueueNotification`

- **Fichier C#** : `FrontPb/DebugMatchmakingQueueNotification.cs`
- **Descripteur** : `front_matchmaking_pb.proto` (package `front_pb`) — apparié par tags
- **Usage client** : interne / hors enveloppe consumer
- **Champs** : 1

| # | Champ C# | Nom proto | Type proto | Type C# | Label | oneof |
|---:|---|---|---|---|---|---|
| 1 | `QueueStates` | `queue_states` | `front_pb.MatchmakingQueueInfo` | `RepeatedField<MatchmakingQueueInfo>` | répété | — |

### `DebugModifyStatSourceCommand`

- **Fichier C#** : `FrontPb/DebugModifyStatSourceCommand.cs`
- **Descripteur** : `front_debug_pb.proto` (package `front_pb`) — apparié par tags
- **Usage client** : interne / hors enveloppe consumer
- **Champs** : 4

| # | Champ C# | Nom proto | Type proto | Type C# | Label | oneof |
|---:|---|---|---|---|---|---|
| 1 | `Stat` | `stat` | `common_pb.CriterionStat` | `CriterionStat` | singulier | — |
| 2 | `Value` | `value` | `uint64` | `ulong` | singulier | — |
| 3 | `SourceType` | `source_type` | `common_pb.ProgressionSourceType` | `ProgressionSourceType` | singulier | — |
| 4 | `Action` | `action` | `front_pb.DebugModifyStatType` | `DebugModifyStatType` | singulier | — |

### `DebugResetFulfilledTwitchDropsCommand`

- **Fichier C#** : `FrontPb/DebugResetFulfilledTwitchDropsCommand.cs`
- **Descripteur** : `front_debug_pb.proto` (package `front_pb`) — apparié par tags
- **Usage client** : interne / hors enveloppe consumer
- **Champs** : 0

Message sans champ : marqueur de notification ou de réponse.

### `DebugSetExternalRatingCommand`

- **Fichier C#** : `FrontPb/DebugSetExternalRatingCommand.cs`
- **Descripteur** : `front_debug_pb.proto` (package `front_pb`) — apparié par tags
- **Usage client** : interne / hors enveloppe consumer
- **Champs** : 2

| # | Champ C# | Nom proto | Type proto | Type C# | Label | oneof |
|---:|---|---|---|---|---|---|
| 1 | `ExternalRating` | `external_rating` | `int32` | `int` | singulier | — |
| 2 | `GameMode` | `game_mode` | `common_pb.GameMode` | `GameMode` | singulier | — |

### `DebugSetFeatureFlagCommand`

- **Fichier C#** : `FrontPb/DebugSetFeatureFlagCommand.cs`
- **Descripteur** : `front_debug_pb.proto` (package `front_pb`) — apparié par tags
- **Usage client** : interne / hors enveloppe consumer
- **Champs** : 1

| # | Champ C# | Nom proto | Type proto | Type C# | Label | oneof |
|---:|---|---|---|---|---|---|
| 1 | `FeatureFlag` | `feature_flag` | `common_pb.FeatureUnlockBit` | `FeatureUnlockBit` | singulier | — |

### `DebugSetMatchmakingRatingCommand`

- **Fichier C#** : `FrontPb/DebugSetMatchmakingRatingCommand.cs`
- **Descripteur** : `front_debug_pb.proto` (package `front_pb`) — apparié par tags
- **Usage client** : interne / hors enveloppe consumer
- **Champs** : 3

| # | Champ C# | Nom proto | Type proto | Type C# | Label | oneof |
|---:|---|---|---|---|---|---|
| 1 | `GameMode` | `game_mode` | `common_pb.GameMode` | `GameMode` | singulier | — |
| 2 | `Mmr` | `mmr` | `double` | `double` | singulier | — |
| 3 | `Variance` | `variance` | `double` | `double` | singulier | — |

### `DebugSetServerTimeTravelCommand`

- **Fichier C#** : `FrontPb/DebugSetServerTimeTravelCommand.cs`
- **Descripteur** : `front_debug_pb.proto` (package `front_pb`) — apparié par tags
- **Usage client** : interne / hors enveloppe consumer
- **Champs** : 1

| # | Champ C# | Nom proto | Type proto | Type C# | Label | oneof |
|---:|---|---|---|---|---|---|
| 1 | `UnixSeconds` | `unix_seconds` | `int64` | `long` | singulier | — |

### `DisbandPartyNotification`

- **Fichier C#** : `FrontPb/DisbandPartyNotification.cs`
- **Descripteur** : `front_party_pb.proto` (package `front_pb`) — apparié par tags
- **Usage client** : envoyé par le client (`*ServerConsumer`)
- **Champs** : 1

| # | Champ C# | Nom proto | Type proto | Type C# | Label | oneof |
|---:|---|---|---|---|---|---|
| 1 | `FrontSender` | `front_sender` | `common_pb.PlayerHandleWithName` | `PlayerHandleWithName` | singulier | — |

### `FreeUnitRotationChangedNotification`

- **Fichier C#** : `FrontPb/FreeUnitRotationChangedNotification.cs`
- **Descripteur** : `front_pb.proto` (package `front_pb`) — apparié par tags
- **Usage client** : reçu par le client (`*ClientConsumer`)
- **Champs** : 1

| # | Champ C# | Nom proto | Type proto | Type C# | Label | oneof |
|---:|---|---|---|---|---|---|
| 1 | `FreeUnitRotation` | `free_unit_rotation` | `common_pb.FreeUnitRotationConfig` | `FreeUnitRotationConfig` | singulier | — |

### `FrontClientConsumer`

- **Fichier C#** : `FrontPb/FrontClientConsumer.cs`
- **Descripteur** : `front_pb.proto` (package `front_pb`) — apparié par tags
- **Usage client** : interne / hors enveloppe consumer
- **Champs** : 34

| # | Champ C# | Nom proto | Type proto | Type C# | Label | oneof |
|---:|---|---|---|---|---|---|
| 1 | `MessageContext` | `message_context` | `common_pb.MessageContext` | `MessageContext` | singulier | front_client_messages |
| 2 | `Error` | `error` | `common_pb.Error` | `Error` | singulier | front_client_messages |
| 10 | `VersionResponse` | `version_response` | `front_pb.ClientCheckVersionResponse` | `ClientCheckVersionResponse` | singulier | front_client_messages |
| 11 | `FilteredEnvironmentsResponse` | `filtered_environments_response` | `front_pb.GetFilteredEnvironmentsResponse` | `GetFilteredEnvironmentsResponse` | singulier | front_client_messages |
| 12 | `LoginResponse` | `login_response` | `front_pb.LoginResponse` | `LoginResponse` | singulier | front_client_messages |
| 13 | `DebugInfoUpdate` | `debug_info_update` | `front_pb.DebugInfoUpdateNotification` | `DebugInfoUpdateNotification` | singulier | front_client_messages |
| 14 | `MatchmakingQueueUpdate` | `matchmaking_queue_update` | `common_pb.MatchmakingQueueUpdate` | `MatchmakingQueueUpdate` | singulier | front_client_messages |
| 15 | `CreateGameResponse` | `create_game_response` | `game_pb.CreateGameResponse` | `CreateGameResponse` | singulier | front_client_messages |
| 16 | `MatchmakingGameFoundNotification` | `matchmaking_game_found_notification` | `front_pb.MatchmakingGameFoundNotification` | `MatchmakingGameFoundNotification` | singulier | front_client_messages |
| 17 | `ProfileResponse` | `profile_response` | `front_pb.ProfileResponse` | `ProfileResponse` | singulier | front_client_messages |
| 18 | `SaveDecksResponse` | `save_decks_response` | `front_pb.SaveDecksResponse` | `SaveDecksResponse` | singulier | front_client_messages |
| 19 | `GetGameVersionsResponse` | `get_game_versions_response` | `front_pb.GetGameVersionsResponse` | `GetGameVersionsResponse` | singulier | front_client_messages |
| 20 | `SaveProfileNotification` | `save_profile_notification` | `front_pb.SaveProfileNotification` | `SaveProfileNotification` | singulier | front_client_messages |
| 21 | `InvitePlayerToPartyResponse` | `invite_player_to_party_response` | `front_pb.InvitePlayerToPartyResponse` | `InvitePlayerToPartyResponse` | singulier | front_client_messages |
| 22 | `CancelInviteToPartyResponse` | `cancel_invite_to_party_response` | `front_pb.CancelInviteToPartyResponse` | `CancelInviteToPartyResponse` | singulier | front_client_messages |
| 23 | `PartyInviteUpdateNotification` | `party_invite_update_notification` | `front_pb.PartyInviteUpdateNotification` | `PartyInviteUpdateNotification` | singulier | front_client_messages |
| 24 | `PartyInviteRequestNotification` | `party_invite_request_notification` | `front_pb.PartyInviteRequestNotification` | `PartyInviteRequestNotification` | singulier | front_client_messages |
| 25 | `PartyInviteReplyResponse` | `party_invite_reply_response` | `front_pb.PartyInviteReplyResponse` | `PartyInviteReplyResponse` | singulier | front_client_messages |
| 26 | `PartyDisbandedNotification` | `party_disbanded_notification` | `front_pb.PartyDisbandedNotification` | `PartyDisbandedNotification` | singulier | front_client_messages |
| 27 | `SaveDeckResponse` | `save_deck_response` | `front_pb.SaveDeckResponse` | `SaveDeckResponse` | singulier | front_client_messages |
| 28 | `CustomGameCreatedNotification` | `custom_game_created_notification` | `front_pb.CustomGameCreatedNotification` | `CustomGameCreatedNotification` | singulier | front_client_messages |
| 29 | `CreateLobbyResponse` | `create_lobby_response` | `front_pb.CreateLobbyResponse` | `CreateLobbyResponse` | singulier | front_client_messages |
| 30 | `UpdateLobbyStateResponse` | `update_lobby_state_response` | `front_pb.UpdateLobbyStateResponse` | `UpdateLobbyStateResponse` | singulier | front_client_messages |
| 31 | `LobbyStateNotification` | `lobby_state_notification` | `front_pb.LobbyStateNotification` | `LobbyStateNotification` | singulier | front_client_messages |
| 32 | `LobbyClosedNotification` | `lobby_closed_notification` | `front_pb.LobbyClosedNotification` | `LobbyClosedNotification` | singulier | front_client_messages |
| 33 | `ServiceEventNotification` | `service_event_notification` | `front_pb.ServiceEventNotification` | `ServiceEventNotification` | singulier | front_client_messages |
| 34 | `ReconcileProgressionResponse` | `reconcile_progression_response` | `common_pb.ReconcileProgressionResponse` | `ReconcileProgressionResponse` | singulier | front_client_messages |
| 35 | `FreeUnitRotationChangedNotification` | `free_unit_rotation_changed_notification` | `front_pb.FreeUnitRotationChangedNotification` | `FreeUnitRotationChangedNotification` | singulier | front_client_messages |
| 36 | `SaveCosmeticLoadoutRequest` | `save_cosmetic_loadout_request` | `common_pb.SaveCosmeticLoadoutResponse` | `SaveCosmeticLoadoutResponse` | singulier | front_client_messages |
| 37 | `ClearLastGameConnInfoResponse` | `clear_last_game_conn_info_response` | `front_pb.ClearLastGameConnectionInfoResponse` | `ClearLastGameConnectionInfoResponse` | singulier | front_client_messages |
| 38 | `ValidateJudgeLoginResponse` | `validate_judge_login_response` | `common_pb.ValidateJudgeLoginResponse` | `ValidateJudgeLoginResponse` | singulier | front_client_messages |
| 39 | `JudgePayResponse` | `judge_pay_response` | `common_pb.JudgePayResponse` | `JudgePayResponse` | singulier | front_client_messages |
| 40 | `JudgeTimingNotification` | `judge_timing_notification` | `common_pb.JudgeTimingNotification` | `JudgeTimingNotification` | singulier | front_client_messages |
| 41 | `DisconnectNotification` | `disconnect_notification` | `common_pb.DisconnectNotification` | `DisconnectNotification` | singulier | front_client_messages |

### `FrontServerConsumer`

- **Fichier C#** : `FrontPb/FrontServerConsumer.cs`
- **Descripteur** : `front_pb.proto` (package `front_pb`) — apparié par tags
- **Usage client** : interne / hors enveloppe consumer
- **Champs** : 33

| # | Champ C# | Nom proto | Type proto | Type C# | Label | oneof |
|---:|---|---|---|---|---|---|
| 1 | `MessageContext` | `message_context` | `common_pb.MessageContext` | `MessageContext` | singulier | front_server_messages |
| 10 | `CheckClientVersion` | `check_client_version` | `front_pb.ClientCheckVersionRequest` | `ClientCheckVersionRequest` | singulier | front_server_messages |
| 11 | `GetFilteredEnvironments` | `get_filtered_environments` | `front_pb.GetFilteredEnvironmentsRequest` | `GetFilteredEnvironmentsRequest` | singulier | front_server_messages |
| 12 | `SteamLoginRequest` | `steam_login_request` | `front_pb.SteamLoginRequest` | `SteamLoginRequest` | singulier | front_server_messages |
| 13 | `UpdateDeck` | `update_deck` | `front_pb.UpdateDeck` | `UpdateDeck` | singulier | front_server_messages |
| 14 | `JoinMatchmakingQueue` | `join_matchmaking_queue` | `game_pb.JoinMatchmakingQueue` | `JoinMatchmakingQueue` | singulier | front_server_messages |
| 15 | `LeaveMatchmakingQueue` | `leave_matchmaking_queue` | `common_pb.LeaveMatchmakingQueue` | `LeaveMatchmakingQueue` | singulier | front_server_messages |
| 17 | `CreateGameRequest` | `create_game_request` | `game_pb.CreateGameRequest` | `CreateGameRequest` | singulier | front_server_messages |
| 18 | `ForceMatchmakingBatch` | `force_matchmaking_batch` | `common_pb.ForceMatchmakingBatch` | `ForceMatchmakingBatch` | singulier | front_server_messages |
| 19 | `UpdateInGameStatusNotification` | `update_in_game_status_notification` | `front_pb.UpdateInGameStatusNotification` | `UpdateInGameStatusNotification` | singulier | front_server_messages |
| 20 | `ProfileRequest` | `profile_request` | `front_pb.ProfileRequest` | `ProfileRequest` | singulier | front_server_messages |
| 21 | `SaveDecksRequest` | `save_decks_request` | `front_pb.SaveDecksRequest` | `SaveDecksRequest` | singulier | front_server_messages |
| 22 | `GetGameVersions` | `get_game_versions` | `front_pb.GetGameVersions` | `GetGameVersions` | singulier | front_server_messages |
| 23 | `InvitePlayerToPartyRequest` | `invite_player_to_party_request` | `front_pb.InvitePlayerToPartyRequest` | `InvitePlayerToPartyRequest` | singulier | front_server_messages |
| 24 | `CancelInviteToPartyRequest` | `cancel_invite_to_party_request` | `front_pb.CancelInviteToPartyRequest` | `CancelInviteToPartyRequest` | singulier | front_server_messages |
| 25 | `PartyInviteReplyRequest` | `party_invite_reply_request` | `front_pb.PartyInviteReplyRequest` | `PartyInviteReplyRequest` | singulier | front_server_messages |
| 26 | `JoinMatchmakingQueueAsParty` | `join_matchmaking_queue_as_party` | `game_pb.JoinMatchmakingQueueAsParty` | `JoinMatchmakingQueueAsParty` | singulier | front_server_messages |
| 27 | `DisbandPartyNotification` | `disband_party_notification` | `front_pb.DisbandPartyNotification` | `DisbandPartyNotification` | singulier | front_server_messages |
| 28 | `SaveDeckRequest` | `save_deck_request` | `front_pb.SaveDeckRequest` | `SaveDeckRequest` | singulier | front_server_messages |
| 29 | `SaveSelectedDeckRequest` | `save_selected_deck_request` | `front_pb.SaveSelectedDeckRequest` | `SaveSelectedDeckRequest` | singulier | front_server_messages |
| 30 | `SentRichPresenceJoinRequestNotification` | `sent_rich_presence_join_request_notification` | `front_pb.SentRichPresenceJoinRequestNotification` | `SentRichPresenceJoinRequestNotification` | singulier | front_server_messages |
| 31 | `BiClientTelemetryNotification` | `bi_client_telemetry_notification` | `business_intelligence_pb.BIClientTelemetryNotification` | `BIClientTelemetryNotification` | singulier | front_server_messages |
| 32 | `DebugCommandNotification` | `debug_command_notification` | `front_pb.DebugCommandNotification` | `DebugCommandNotification` | singulier | front_server_messages |
| 33 | `CreateLobbyRequest` | `create_lobby_request` | `front_pb.CreateLobbyRequest` | `CreateLobbyRequest` | singulier | front_server_messages |
| 34 | `UpdateLobbyStateRequest` | `update_lobby_state_request` | `front_pb.UpdateLobbyStateRequest` | `UpdateLobbyStateRequest` | singulier | front_server_messages |
| 35 | `TutorialPartCompleteNotification` | `tutorial_part_complete_notification` | `front_pb.TutorialPartCompleteNotification` | `TutorialPartCompleteNotification` | singulier | front_server_messages |
| 36 | `ReconcileProgressionRequest` | `reconcile_progression_request` | `common_pb.ReconcileProgressionRequest` | `ReconcileProgressionRequest` | singulier | front_server_messages |
| 37 | `SaveCosmeticLoadoutRequest` | `save_cosmetic_loadout_request` | `common_pb.SaveCosmeticLoadoutRequest` | `SaveCosmeticLoadoutRequest` | singulier | front_server_messages |
| 38 | `ClearLastGameConnInfoRequest` | `clear_last_game_conn_info_request` | `front_pb.ClearLastGameConnectionInfoRequest` | `ClearLastGameConnectionInfoRequest` | singulier | front_server_messages |
| 39 | `ValidateJudgeLoginRequest` | `validate_judge_login_request` | `common_pb.ValidateJudgeLoginRequest` | `ValidateJudgeLoginRequest` | singulier | front_server_messages |
| 40 | `JudgePayRequest` | `judge_pay_request` | `common_pb.JudgePayRequest` | `JudgePayRequest` | singulier | front_server_messages |
| 41 | `ReportPayNotification` | `report_pay_notification` | `common_pb.ReportPayNotification` | `ReportPayNotification` | singulier | front_server_messages |
| 42 | `Survey1CriteriaMetNotification` | `survey_1_criteria_met_notification` | `front_pb.Survey1CriteriaMetNotification` | `Survey1CriteriaMetNotification` | singulier | front_server_messages |

### `GetFilteredEnvironmentsRequest`

- **Fichier C#** : `FrontPb/GetFilteredEnvironmentsRequest.cs`
- **Descripteur** : `front_pb.proto` (package `front_pb`) — apparié par tags
- **Usage client** : envoyé par le client (`*ServerConsumer`)
- **Champs** : 1

| # | Champ C# | Nom proto | Type proto | Type C# | Label | oneof |
|---:|---|---|---|---|---|---|
| 1 | `ClientConfig` | `client_config` | `common_pb.ClientConfig` | `ClientConfig` | singulier | — |

### `GetFilteredEnvironmentsResponse`

- **Fichier C#** : `FrontPb/GetFilteredEnvironmentsResponse.cs`
- **Descripteur** : `front_pb.proto` (package `front_pb`) — apparié par tags
- **Usage client** : reçu par le client (`*ClientConsumer`)
- **Champs** : 2

| # | Champ C# | Nom proto | Type proto | Type C# | Label | oneof |
|---:|---|---|---|---|---|---|
| 1 | `AccessibleEnvironments` | `accessible_environments` | `common_pb.EnvironmentConfig` | `RepeatedField<EnvironmentConfig>` | répété | — |
| 2 | `InaccessibleEnvironments` | `inaccessible_environments` | `common_pb.EnvironmentConfig` | `RepeatedField<EnvironmentConfig>` | répété | — |

### `GetGameVersions`

- **Fichier C#** : `FrontPb/GetGameVersions.cs`
- **Descripteur** : `front_pb.proto` (package `front_pb`) — apparié par tags
- **Usage client** : envoyé par le client (`*ServerConsumer`)
- **Champs** : 0

Message sans champ : marqueur de notification ou de réponse.

### `GetGameVersionsResponse`

- **Fichier C#** : `FrontPb/GetGameVersionsResponse.cs`
- **Descripteur** : `front_pb.proto` (package `front_pb`) — apparié par tags
- **Usage client** : reçu par le client (`*ClientConsumer`)
- **Champs** : 1

| # | Champ C# | Nom proto | Type proto | Type C# | Label | oneof |
|---:|---|---|---|---|---|---|
| 1 | `GameVersions` | `game_versions` | `common_pb.VersionConfig` | `RepeatedField<VersionConfig>` | répété | — |

### `InvitePlayerToPartyRequest`

- **Fichier C#** : `FrontPb/InvitePlayerToPartyRequest.cs`
- **Descripteur** : `front_party_pb.proto` (package `front_pb`) — apparié par tags
- **Usage client** : envoyé par le client (`*ServerConsumer`)
- **Champs** : 14

| # | Champ C# | Nom proto | Type proto | Type C# | Label | oneof |
|---:|---|---|---|---|---|---|
| 1 | `PlayerHandle` | `player_handle` | `common_pb.PlayerHandle` | `PlayerHandle` | singulier | — |
| 2 | `FrontHandle` | `front_handle` | `common_pb.ServiceHandle` | `ServiceHandle` | singulier | — |
| 3 | `FrontSender` | `front_sender` | `common_pb.PlayerHandleWithName` | `PlayerHandleWithName` | singulier | — |
| 6 | `RichPresenceJoinRequest` | `rich_presence_join_request` | `bool` | `bool` | singulier | — |
| 7 | `AutomaticAcceptance` | `automatic_acceptance` | `bool` | `bool` | singulier | — |
| 8 | `Region` | `region` | `common_pb.Region` | `Region` | singulier | — |
| 10 | `CustomGameData` | `custom_game_data` | `game_pb.GameData` | `GameData` | singulier | — |
| 11 | `SenderDeck` | `sender_deck` | `common_pb.Deck` | `Deck` | singulier | — |
| 12 | `GameMode` | `game_mode` | `common_pb.GameMode` | `GameMode` | singulier | — |
| 13 | `GameConfigParameters` | `game_config_parameters` | `common_pb.GameConfigParameters` | `GameConfigParameters` | singulier | — |
| 14 | `PartyType` | `party_type` | `common_pb.PartyType` | `PartyType` | singulier | — |
| 15 | `Rating` | `rating` | `common_pb.MatchmakingRating` | `MatchmakingRating` | singulier | — |
| 17 | `Experiments` | `experiments` | `common_pb.ABetterChoiceExperiment` | `RepeatedField<ABetterChoiceExperiment>` | répété | — |
| 18 | `BiCommonFields` | `bi_common_fields` | `common_pb.BICommonFields` | `BICommonFields` | singulier | — |

### `InvitePlayerToPartyResponse`

- **Fichier C#** : `FrontPb/InvitePlayerToPartyResponse.cs`
- **Descripteur** : `front_party_pb.proto` (package `front_pb`) — apparié par tags
- **Usage client** : reçu par le client (`*ClientConsumer`)
- **Champs** : 4

| # | Champ C# | Nom proto | Type proto | Type C# | Label | oneof |
|---:|---|---|---|---|---|---|
| 1 | `PlayerHandle` | `player_handle` | `common_pb.PlayerHandleWithName` | `PlayerHandleWithName` | singulier | — |
| 2 | `ExpiryTimeUnixMilliseconds` | `expiry_time_unix_milliseconds` | `int64` | `long` | singulier | — |
| 3 | `AutomatedAcceptance` | `automated_acceptance` | `bool` | `bool` | singulier | — |
| 4 | `PartyType` | `party_type` | `common_pb.PartyType` | `PartyType` | singulier | — |

### `KickLobbyMember`

- **Fichier C#** : `FrontPb/KickLobbyMember.cs`
- **Descripteur** : `front_party_pb.proto` (package `front_pb`) — apparié par tags
- **Usage client** : interne / hors enveloppe consumer
- **Champs** : 1

| # | Champ C# | Nom proto | Type proto | Type C# | Label | oneof |
|---:|---|---|---|---|---|---|
| 1 | `PlayerHandle` | `player_handle` | `common_pb.PlayerHandleWithName` | `PlayerHandleWithName` | singulier | — |

### `LeaveLobby`

- **Fichier C#** : `FrontPb/LeaveLobby.cs`
- **Descripteur** : `front_party_pb.proto` (package `front_pb`) — apparié par tags
- **Usage client** : interne / hors enveloppe consumer
- **Champs** : 0

Message sans champ : marqueur de notification ou de réponse.

### `LobbyClosedNotification`

- **Fichier C#** : `FrontPb/LobbyClosedNotification.cs`
- **Descripteur** : `front_party_pb.proto` (package `front_pb`) — apparié par tags
- **Usage client** : reçu par le client (`*ClientConsumer`)
- **Champs** : 2

| # | Champ C# | Nom proto | Type proto | Type C# | Label | oneof |
|---:|---|---|---|---|---|---|
| 2 | `FrontReceiver` | `front_receiver` | `common_pb.PlayerHandle` | `PlayerHandle` | singulier | — |
| 3 | `ClosureType` | `closure_type` | `front_pb.LobbyCloseType` | `LobbyCloseType` | singulier | — |

### `LobbyStateNotification`

- **Fichier C#** : `FrontPb/LobbyStateNotification.cs`
- **Descripteur** : `front_party_pb.proto` (package `front_pb`) — apparié par tags
- **Usage client** : reçu par le client (`*ClientConsumer`)
- **Champs** : 3

| # | Champ C# | Nom proto | Type proto | Type C# | Label | oneof |
|---:|---|---|---|---|---|---|
| 1 | `LobbyState` | `lobby_state` | `common_pb.LobbyState` | `LobbyState` | singulier | — |
| 2 | `Permissions` | `permissions` | `common_pb.LobbyPermissions` | `LobbyPermissions` | singulier | — |
| 3 | `FrontReceiver` | `front_receiver` | `common_pb.PlayerHandle` | `PlayerHandle` | singulier | — |

### `LobbyStateUpdateAction`

- **Fichier C#** : `FrontPb/LobbyStateUpdateAction.cs`
- **Descripteur** : `front_party_pb.proto` (package `front_pb`) — apparié par tags
- **Usage client** : interne / hors enveloppe consumer
- **Champs** : 8

| # | Champ C# | Nom proto | Type proto | Type C# | Label | oneof |
|---:|---|---|---|---|---|---|
| 10 | `ChangeMode` | `change_mode` | `front_pb.ChangeLobbyGameMode` | `ChangeLobbyGameMode` | singulier | update_actions |
| 11 | `UpdateMember` | `update_member` | `front_pb.UpdateLobbyMember` | `UpdateLobbyMember` | singulier | update_actions |
| 12 | `PromoteHost` | `promote_host` | `front_pb.PromoteLobbyHost` | `PromoteLobbyHost` | singulier | update_actions |
| 13 | `KickMember` | `kick_member` | `front_pb.KickLobbyMember` | `KickLobbyMember` | singulier | update_actions |
| 14 | `LeaveLobby` | `leave_lobby` | `front_pb.LeaveLobby` | `LeaveLobby` | singulier | update_actions |
| 15 | `StartGame` | `start_game` | `front_pb.TryStartLobbyGame` | `TryStartLobbyGame` | singulier | update_actions |
| 16 | `ReadyToStart` | `ready_to_start` | `front_pb.ReadyToStartLobbyGame` | `ReadyToStartLobbyGame` | singulier | update_actions |
| 17 | `UpdateCosmetics` | `update_cosmetics` | `front_pb.UpdateCosmetics` | `UpdateCosmetics` | singulier | update_actions |

### `LoginRequest`

- **Fichier C#** : `FrontPb/LoginRequest.cs`
- **Descripteur** : `front_pb.proto` (package `front_pb`) — apparié par tags
- **Usage client** : interne / hors enveloppe consumer
- **Champs** : 3

| # | Champ C# | Nom proto | Type proto | Type C# | Label | oneof |
|---:|---|---|---|---|---|---|
| 1 | `PlayerHandle` | `player_handle` | `common_pb.PlayerHandleWithName` | `PlayerHandleWithName` | singulier | — |
| 2 | `Deck` | `deck` | `common_pb.Deck` | `Deck` | singulier | — |
| 3 | `ClientConfig` | `client_config` | `common_pb.ClientConfig` | `ClientConfig` | singulier | — |

### `LoginResponse`

- **Fichier C#** : `FrontPb/LoginResponse.cs`
- **Descripteur** : `front_pb.proto` (package `front_pb`) — apparié par tags
- **Usage client** : reçu par le client (`*ClientConsumer`)
- **Champs** : 20

| # | Champ C# | Nom proto | Type proto | Type C# | Label | oneof |
|---:|---|---|---|---|---|---|
| 2 | `ProfileData` | `profile_data` | `common_pb.ProfileData` | `ProfileData` | singulier | — |
| 3 | `FrontHandle` | `front_handle` | `common_pb.ServiceHandle` | `ServiceHandle` | singulier | — |
| 4 | `UnixServerTimeMilliseconds` | `unix_server_time_milliseconds` | `int64` | `long` | singulier | — |
| 5 | `EnvironmentName` | `environment_name` | `string` | `string` | singulier | — |
| 6 | `ProgressionProvingGrounds` | `progression_proving_grounds` | `common_pb.ProgressionRuntimeState` | `ProgressionRuntimeState` | singulier | — |
| 7 | `StatSourceCollections` | `stat_source_collections` | `common_pb.StatSourceCollection` | `RepeatedField<StatSourceCollection>` | répété | — |
| 8 | `FreeUnitRotation` | `free_unit_rotation` | `common_pb.FreeUnitRotationConfig` | `FreeUnitRotationConfig` | singulier | — |
| 9 | `AccountCreated` | `account_created` | `bool` | `bool` | singulier | — |
| 10 | `MatchmakingRegion` | `matchmaking_region` | `common_pb.Region` | `Region` | singulier | — |
| 11 | `ServerFlags` | `server_flags` | `front_pb.ServerFlags` | `ServerFlags` | singulier | — |
| 12 | `FrontSessionHandle` | `front_session_handle` | `common_pb.PlayerSessionHandle` | `PlayerSessionHandle` | singulier | — |
| 13 | `CurrentSeason` | `current_season` | `common_pb.SeasonRuntimeState` | `SeasonRuntimeState` | singulier | — |
| 14 | `DailyQuests` | `daily_quests` | `common_pb.QuestRuntimeState` | `RepeatedField<QuestRuntimeState>` | répété | — |
| 15 | `ABetterChoiceExperiments` | `a_better_choice_experiments` | `common_pb.ABetterChoiceExperiment` | `RepeatedField<ABetterChoiceExperiment>` | répété | — |
| 16 | `CosmeticLoadout` | `cosmetic_loadout` | `common_pb.CosmeticLoadout` | `CosmeticLoadout` | singulier | — |
| 17 | `JudgeLoginData` | `judge_login_data` | `common_pb.JudgeLoginData` | `JudgeLoginData` | singulier | — |
| 18 | `LobbyGameData` | `lobby_game_data` | `game_pb.GameConfig` | `GameConfig` | singulier | — |
| 19 | `DailyLoginRewardsTrack` | `daily_login_rewards_track` | `common_pb.DailyLoginRewardTrackRuntimeState` | `DailyLoginRewardTrackRuntimeState` | singulier | — |
| 20 | `PlayerHandle` | `player_handle` | `common_pb.PlayerHandleWithName` | `PlayerHandleWithName` | singulier | — |
| 21 | `NameRestrictedRegion` | `name_restricted_region` | `bool` | `bool` | singulier | — |

### `MatchmakingGameFoundNotification`

- **Fichier C#** : `FrontPb/MatchmakingGameFoundNotification.cs`
- **Descripteur** : `front_matchmaking_pb.proto` (package `front_pb`) — apparié par tags
- **Usage client** : reçu par le client (`*ClientConsumer`)
- **Champs** : 1

| # | Champ C# | Nom proto | Type proto | Type C# | Label | oneof |
|---:|---|---|---|---|---|---|
| 1 | `CreatedGame` | `created_game` | `common_pb.GameConnectionInfo` | `GameConnectionInfo` | singulier | — |

### `MatchmakingQueueInfo`

- **Fichier C#** : `FrontPb/MatchmakingQueueInfo.cs`
- **Descripteur** : `front_matchmaking_pb.proto` (package `front_pb`) — apparié par tags
- **Usage client** : interne / hors enveloppe consumer
- **Champs** : 7

| # | Champ C# | Nom proto | Type proto | Type C# | Label | oneof |
|---:|---|---|---|---|---|---|
| 1 | `MapName` | `map_name` | `string` | `string` | singulier | — |
| 2 | `AssetRuntimeKey` | `asset_runtime_key` | `string` | `string` | singulier | — |
| 3 | `QueueSize` | `queue_size` | `int32` | `int` | singulier | — |
| 4 | `VersionBuild` | `version_build` | `common_pb.VersionBuild` | `VersionBuild` | singulier | — |
| 5 | `DllProfile` | `dll_profile` | `common_pb.DllProfile` | `DllProfile` | singulier | — |
| 6 | `Region` | `region` | `common_pb.Region` | `Region` | singulier | — |
| 7 | `GameMode` | `game_mode` | `common_pb.GameMode` | `GameMode` | singulier | — |

### `PartyDisbandedNotification`

- **Fichier C#** : `FrontPb/PartyDisbandedNotification.cs`
- **Descripteur** : `front_party_pb.proto` (package `front_pb`) — apparié par tags
- **Usage client** : reçu par le client (`*ClientConsumer`)
- **Champs** : 1

| # | Champ C# | Nom proto | Type proto | Type C# | Label | oneof |
|---:|---|---|---|---|---|---|
| 1 | `FrontReceiver` | `front_receiver` | `common_pb.PlayerHandle` | `PlayerHandle` | singulier | — |

### `PartyInviteReplyRequest`

- **Fichier C#** : `FrontPb/PartyInviteReplyRequest.cs`
- **Descripteur** : `front_party_pb.proto` (package `front_pb`) — apparié par tags
- **Usage client** : envoyé par le client (`*ServerConsumer`)
- **Champs** : 11

| # | Champ C# | Nom proto | Type proto | Type C# | Label | oneof |
|---:|---|---|---|---|---|---|
| 1 | `PartyLeaderHandle` | `party_leader_handle` | `common_pb.PlayerHandle` | `PlayerHandle` | singulier | — |
| 2 | `FrontSender` | `front_sender` | `common_pb.PlayerHandleWithName` | `PlayerHandleWithName` | singulier | — |
| 3 | `Accepted` | `accepted` | `bool` | `bool` | singulier | — |
| 4 | `Deck` | `deck` | `common_pb.Deck` | `Deck` | singulier | — |
| 5 | `BannerId` | `banner_id` | `uint32` | `uint` | singulier | — |
| 6 | `PortraitId` | `portrait_id` | `uint32` | `uint` | singulier | — |
| 7 | `PartyType` | `party_type` | `common_pb.PartyType` | `PartyType` | singulier | — |
| 8 | `Rating` | `rating` | `common_pb.MatchmakingRating` | `MatchmakingRating` | singulier | — |
| 10 | `Experiments` | `experiments` | `common_pb.ABetterChoiceExperiment` | `RepeatedField<ABetterChoiceExperiment>` | répété | — |
| 11 | `GameMode` | `game_mode` | `common_pb.GameMode` | `GameMode` | singulier | — |
| 12 | `BiCommonFields` | `bi_common_fields` | `common_pb.BICommonFields` | `BICommonFields` | singulier | — |

### `PartyInviteReplyResponse`

- **Fichier C#** : `FrontPb/PartyInviteReplyResponse.cs`
- **Descripteur** : `front_party_pb.proto` (package `front_pb`) — apparié par tags
- **Usage client** : reçu par le client (`*ClientConsumer`)
- **Champs** : 5

| # | Champ C# | Nom proto | Type proto | Type C# | Label | oneof |
|---:|---|---|---|---|---|---|
| 1 | `InParty` | `inParty` | `bool` | `bool` | singulier | — |
| 2 | `Members` | `members` | `common_pb.PlayerHandleWithName` | `RepeatedField<PlayerHandleWithName>` | répété | — |
| 3 | `Inviter` | `inviter` | `common_pb.PlayerHandleWithName` | `PlayerHandleWithName` | singulier | — |
| 4 | `PartyType` | `party_type` | `common_pb.PartyType` | `PartyType` | singulier | — |
| 5 | `ExternalTeamRating` | `external_team_rating` | `int32` | `int` | singulier | — |

### `PartyInviteRequestNotification`

- **Fichier C#** : `FrontPb/PartyInviteRequestNotification.cs`
- **Descripteur** : `front_party_pb.proto` (package `front_pb`) — apparié par tags
- **Usage client** : reçu par le client (`*ClientConsumer`)
- **Champs** : 5

| # | Champ C# | Nom proto | Type proto | Type C# | Label | oneof |
|---:|---|---|---|---|---|---|
| 1 | `PlayerHandle` | `player_handle` | `common_pb.PlayerHandleWithName` | `PlayerHandleWithName` | singulier | — |
| 2 | `ExpiryTimeUnixMilliseconds` | `expiry_time_unix_milliseconds` | `int64` | `long` | singulier | — |
| 3 | `FrontReceiver` | `front_receiver` | `common_pb.PlayerHandle` | `PlayerHandle` | singulier | — |
| 4 | `PartyType` | `party_type` | `common_pb.PartyType` | `PartyType` | singulier | — |
| 5 | `GameMode` | `game_mode` | `common_pb.GameMode` | `GameMode` | singulier | — |

### `PartyInviteUpdateNotification`

- **Fichier C#** : `FrontPb/PartyInviteUpdateNotification.cs`
- **Descripteur** : `front_party_pb.proto` (package `front_pb`) — apparié par tags
- **Usage client** : reçu par le client (`*ClientConsumer`)
- **Champs** : 7

| # | Champ C# | Nom proto | Type proto | Type C# | Label | oneof |
|---:|---|---|---|---|---|---|
| 1 | `PlayerHandle` | `player_handle` | `common_pb.PlayerHandleWithName` | `PlayerHandleWithName` | singulier | — |
| 2 | `InviteState` | `invite_state` | `front_pb.PartyInviteState` | `PartyInviteState` | singulier | — |
| 3 | `FrontReceiver` | `front_receiver` | `common_pb.PlayerHandle` | `PlayerHandle` | singulier | — |
| 4 | `PartyLeader` | `party_leader` | `common_pb.PlayerHandleWithName` | `PlayerHandleWithName` | singulier | — |
| 5 | `PartyType` | `party_type` | `common_pb.PartyType` | `PartyType` | singulier | — |
| 6 | `ExternalTeamRating` | `external_team_rating` | `int32` | `int` | singulier | — |
| 7 | `GameMode` | `game_mode` | `common_pb.GameMode` | `GameMode` | singulier | — |

### `PlayerShouldCheckForNewQuestsNotification`

- **Fichier C#** : `FrontPb/PlayerShouldCheckForNewQuestsNotification.cs`
- **Descripteur** : `front_party_pb.proto` (package `front_pb`) — apparié par tags
- **Usage client** : interne / hors enveloppe consumer
- **Champs** : 2

| # | Champ C# | Nom proto | Type proto | Type C# | Label | oneof |
|---:|---|---|---|---|---|---|
| 1 | `PlayerHandle` | `player_handle` | `common_pb.PlayerHandle` | `PlayerHandle` | singulier | — |
| 2 | `ServiceHandle` | `service_handle` | `common_pb.ServiceHandle` | `ServiceHandle` | singulier | — |

### `ProfileRequest`

- **Fichier C#** : `FrontPb/ProfileRequest.cs`
- **Descripteur** : `front_pb.proto` (package `front_pb`) — apparié par tags
- **Usage client** : envoyé par le client (`*ServerConsumer`)
- **Champs** : 0

Message sans champ : marqueur de notification ou de réponse.

### `ProfileResponse`

- **Fichier C#** : `FrontPb/ProfileResponse.cs`
- **Descripteur** : `front_pb.proto` (package `front_pb`) — apparié par tags
- **Usage client** : reçu par le client (`*ClientConsumer`)
- **Champs** : 1

| # | Champ C# | Nom proto | Type proto | Type C# | Label | oneof |
|---:|---|---|---|---|---|---|
| 1 | `ProfileData` | `profile_data` | `common_pb.ProfileData` | `ProfileData` | singulier | — |

### `PromoteLobbyHost`

- **Fichier C#** : `FrontPb/PromoteLobbyHost.cs`
- **Descripteur** : `front_party_pb.proto` (package `front_pb`) — apparié par tags
- **Usage client** : interne / hors enveloppe consumer
- **Champs** : 1

| # | Champ C# | Nom proto | Type proto | Type C# | Label | oneof |
|---:|---|---|---|---|---|---|
| 1 | `NewHost` | `new_host` | `common_pb.PlayerHandleWithName` | `PlayerHandleWithName` | singulier | — |

### `ReadyToStartLobbyGame`

- **Fichier C#** : `FrontPb/ReadyToStartLobbyGame.cs`
- **Descripteur** : `front_party_pb.proto` (package `front_pb`) — apparié par tags
- **Usage client** : interne / hors enveloppe consumer
- **Champs** : 3

| # | Champ C# | Nom proto | Type proto | Type C# | Label | oneof |
|---:|---|---|---|---|---|---|
| 1 | `Deck` | `deck` | `common_pb.Deck` | `Deck` | singulier | — |
| 2 | `BannerId` | `banner_id` | `uint32` | `uint` | singulier | — |
| 3 | `PortraitId` | `portrait_id` | `uint32` | `uint` | singulier | — |

### `SaveDeckRequest`

- **Fichier C#** : `FrontPb/SaveDeckRequest.cs`
- **Descripteur** : `front_pb.proto` (package `front_pb`) — apparié par tags
- **Usage client** : envoyé par le client (`*ServerConsumer`)
- **Champs** : 2

| # | Champ C# | Nom proto | Type proto | Type C# | Label | oneof |
|---:|---|---|---|---|---|---|
| 1 | `Deck` | `deck` | `common_pb.Deck` | `Deck` | singulier | — |
| 2 | `DeckIndex` | `deck_index` | `uint32` | `uint` | singulier | — |

### `SaveDeckResponse`

- **Fichier C#** : `FrontPb/SaveDeckResponse.cs`
- **Descripteur** : `front_pb.proto` (package `front_pb`) — apparié par tags
- **Usage client** : reçu par le client (`*ClientConsumer`)
- **Champs** : 1

| # | Champ C# | Nom proto | Type proto | Type C# | Label | oneof |
|---:|---|---|---|---|---|---|
| 1 | `SaveOk` | `save_ok` | `bool` | `bool` | singulier | — |

### `SaveDecksRequest`

- **Fichier C#** : `FrontPb/SaveDecksRequest.cs`
- **Descripteur** : `front_pb.proto` (package `front_pb`) — apparié par tags
- **Usage client** : envoyé par le client (`*ServerConsumer`)
- **Champs** : 2

| # | Champ C# | Nom proto | Type proto | Type C# | Label | oneof |
|---:|---|---|---|---|---|---|
| 1 | `SelectedDeck` | `selected_deck` | `common_pb.Deck` | `Deck` | singulier | — |
| 2 | `Decks` | `decks` | `common_pb.Deck` | `RepeatedField<Deck>` | répété | — |

### `SaveDecksResponse`

- **Fichier C#** : `FrontPb/SaveDecksResponse.cs`
- **Descripteur** : `front_pb.proto` (package `front_pb`) — apparié par tags
- **Usage client** : reçu par le client (`*ClientConsumer`)
- **Champs** : 1

| # | Champ C# | Nom proto | Type proto | Type C# | Label | oneof |
|---:|---|---|---|---|---|---|
| 1 | `SaveOk` | `save_ok` | `bool` | `bool` | singulier | — |

### `SaveProfileNotification`

- **Fichier C#** : `FrontPb/SaveProfileNotification.cs`
- **Descripteur** : `front_pb.proto` (package `front_pb`) — apparié par tags
- **Usage client** : reçu par le client (`*ClientConsumer`)
- **Champs** : 1

| # | Champ C# | Nom proto | Type proto | Type C# | Label | oneof |
|---:|---|---|---|---|---|---|
| 1 | `SaveOk` | `save_ok` | `bool` | `bool` | singulier | — |

### `SaveSelectedDeckRequest`

- **Fichier C#** : `FrontPb/SaveSelectedDeckRequest.cs`
- **Descripteur** : `front_pb.proto` (package `front_pb`) — apparié par tags
- **Usage client** : envoyé par le client (`*ServerConsumer`)
- **Champs** : 1

| # | Champ C# | Nom proto | Type proto | Type C# | Label | oneof |
|---:|---|---|---|---|---|---|
| 1 | `Deck` | `deck` | `common_pb.Deck` | `Deck` | singulier | — |

### `SentRichPresenceJoinRequestNotification`

- **Fichier C#** : `FrontPb/SentRichPresenceJoinRequestNotification.cs`
- **Descripteur** : `front_party_pb.proto` (package `front_pb`) — apparié par tags
- **Usage client** : envoyé par le client (`*ServerConsumer`)
- **Champs** : 1

| # | Champ C# | Nom proto | Type proto | Type C# | Label | oneof |
|---:|---|---|---|---|---|---|
| 1 | `PlayerHandle` | `player_handle` | `common_pb.PlayerHandle` | `PlayerHandle` | singulier | — |

### `ServerFlags`

- **Fichier C#** : `FrontPb/ServerFlags.cs`
- **Descripteur** : `front_pb.proto` (package `front_pb`) — apparié par tags
- **Usage client** : interne / hors enveloppe consumer
- **Champs** : 6

| # | Champ C# | Nom proto | Type proto | Type C# | Label | oneof |
|---:|---|---|---|---|---|---|
| 1 | `TwoVsTwoEnabled` | `two_vs_two_enabled` | `bool` | `bool` | singulier | — |
| 2 | `CustomGamesEnabled` | `custom_games_enabled` | `bool` | `bool` | singulier | — |
| 3 | `SpectatingEnabled` | `spectating_enabled` | `bool` | `bool` | singulier | — |
| 4 | `EuRegionEnabled` | `eu_region_enabled` | `bool` | `bool` | singulier | — |
| 5 | `AsiaRegionEnabled` | `asia_region_enabled` | `bool` | `bool` | singulier | — |
| 6 | `UsRegionEnabled` | `us_region_enabled` | `bool` | `bool` | singulier | — |

### `ServiceEventNotification`

- **Fichier C#** : `FrontPb/ServiceEventNotification.cs`
- **Descripteur** : `front_party_pb.proto` (package `front_pb`) — apparié par tags
- **Usage client** : reçu par le client (`*ClientConsumer`)
- **Champs** : 6

| # | Champ C# | Nom proto | Type proto | Type C# | Label | oneof |
|---:|---|---|---|---|---|---|
| 1 | `DailyQuests` | `daily_quests` | `common_pb.QuestRuntimeState` | `RepeatedField<QuestRuntimeState>` | répété | — |
| 2 | `WeeklyQuests` | `weekly_quests` | `common_pb.WeeklyQuestsRuntimeState` | `RepeatedField<WeeklyQuestsRuntimeState>` | répété | — |
| 3 | `PlayerProgression` | `player_progression` | `common_pb.PlayerProgression` | `PlayerProgression` | singulier | — |
| 4 | `NewRewards` | `new_rewards` | `common_pb.GrantedNewReward` | `RepeatedField<GrantedNewReward>` | répété | — |
| 5 | `FeatureFlags` | `feature_flags` | `uint64` | `ulong` | singulier | — |
| 6 | `ServiceEventInformation` | `service_event_information` | `common_pb.ServiceEventInformation` | `ServiceEventInformation` | singulier | — |

### `SteamLoginRequest`

- **Fichier C#** : `FrontPb/SteamLoginRequest.cs`
- **Descripteur** : `front_pb.proto` (package `front_pb`) — apparié par tags
- **Usage client** : envoyé par le client (`*ServerConsumer`)
- **Champs** : 2

| # | Champ C# | Nom proto | Type proto | Type C# | Label | oneof |
|---:|---|---|---|---|---|---|
| 1 | `SteamLoginRequestData` | `steam_login_request_data` | `common_pb.SteamLoginRequestData` | `SteamLoginRequestData` | singulier | — |
| 2 | `DevLoginData` | `dev_login_data` | `common_pb.DevLoginData` | `DevLoginData` | singulier | — |

### `SteamLoginResponse`

- **Fichier C#** : `FrontPb/SteamLoginResponse.cs`
- **Descripteur** : `front_pb.proto` (package `front_pb`) — apparié par tags
- **Usage client** : interne / hors enveloppe consumer
- **Champs** : 1

| # | Champ C# | Nom proto | Type proto | Type C# | Label | oneof |
|---:|---|---|---|---|---|---|
| 1 | `SteamLoginResponseData` | `steam_login_response_data` | `common_pb.SteamLoginResponseData` | `SteamLoginResponseData` | singulier | — |

### `Survey1CriteriaMetNotification`

- **Fichier C#** : `FrontPb/Survey1CriteriaMetNotification.cs`
- **Descripteur** : `front_pb.proto` (package `front_pb`) — apparié par tags
- **Usage client** : envoyé par le client (`*ServerConsumer`)
- **Champs** : 0

Message sans champ : marqueur de notification ou de réponse.

### `TryStartLobbyGame`

- **Fichier C#** : `FrontPb/TryStartLobbyGame.cs`
- **Descripteur** : `front_party_pb.proto` (package `front_pb`) — apparié par tags
- **Usage client** : interne / hors enveloppe consumer
- **Champs** : 3

| # | Champ C# | Nom proto | Type proto | Type C# | Label | oneof |
|---:|---|---|---|---|---|---|
| 1 | `Deck` | `deck` | `common_pb.Deck` | `Deck` | singulier | — |
| 2 | `BannerId` | `banner_id` | `uint32` | `uint` | singulier | — |
| 3 | `PortraitId` | `portrait_id` | `uint32` | `uint` | singulier | — |

### `Tutorial01Complete`

- **Fichier C#** : `FrontPb/Tutorial01Complete.cs`
- **Descripteur** : `front_pb.proto` (package `front_pb`) — apparié par tags
- **Usage client** : interne / hors enveloppe consumer
- **Champs** : 0

Message sans champ : marqueur de notification ou de réponse.

### `Tutorial02Complete`

- **Fichier C#** : `FrontPb/Tutorial02Complete.cs`
- **Descripteur** : `front_pb.proto` (package `front_pb`) — apparié par tags
- **Usage client** : interne / hors enveloppe consumer
- **Champs** : 0

Message sans champ : marqueur de notification ou de réponse.

### `TutorialPartCompleteNotification`

- **Fichier C#** : `FrontPb/TutorialPartCompleteNotification.cs`
- **Descripteur** : `front_pb.proto` (package `front_pb`) — apparié par tags
- **Usage client** : envoyé par le client (`*ServerConsumer`)
- **Champs** : 2

| # | Champ C# | Nom proto | Type proto | Type C# | Label | oneof |
|---:|---|---|---|---|---|---|
| 10 | `Tutorial01Complete` | `tutorial_01_complete` | `front_pb.Tutorial01Complete` | `Tutorial01Complete` | singulier | tutorial_part |
| 11 | `Tutorial02Complete` | `tutorial_02_complete` | `front_pb.Tutorial02Complete` | `Tutorial02Complete` | singulier | tutorial_part |

### `UpdateCosmetics`

- **Fichier C#** : `FrontPb/UpdateCosmetics.cs`
- **Descripteur** : `front_party_pb.proto` (package `front_pb`) — apparié par tags
- **Usage client** : interne / hors enveloppe consumer
- **Champs** : 2

| # | Champ C# | Nom proto | Type proto | Type C# | Label | oneof |
|---:|---|---|---|---|---|---|
| 1 | `BannerId` | `banner_id` | `uint32` | `uint` | singulier | — |
| 2 | `PortraitId` | `portrait_id` | `uint32` | `uint` | singulier | — |

### `UpdateDeck`

- **Fichier C#** : `FrontPb/UpdateDeck.cs`
- **Descripteur** : `front_pb.proto` (package `front_pb`) — apparié par tags
- **Usage client** : envoyé par le client (`*ServerConsumer`)
- **Champs** : 1

| # | Champ C# | Nom proto | Type proto | Type C# | Label | oneof |
|---:|---|---|---|---|---|---|
| 1 | `Deck` | `deck` | `common_pb.Deck` | `Deck` | singulier | — |

### `UpdateInGameStatusNotification`

- **Fichier C#** : `FrontPb/UpdateInGameStatusNotification.cs`
- **Descripteur** : `front_pb.proto` (package `front_pb`) — apparié par tags
- **Usage client** : envoyé par le client (`*ServerConsumer`)
- **Champs** : 1

| # | Champ C# | Nom proto | Type proto | Type C# | Label | oneof |
|---:|---|---|---|---|---|---|
| 1 | `InGame` | `in_game` | `bool` | `bool` | singulier | — |

### `UpdateLobbyMember`

- **Fichier C#** : `FrontPb/UpdateLobbyMember.cs`
- **Descripteur** : `front_party_pb.proto` (package `front_pb`) — apparié par tags
- **Usage client** : interne / hors enveloppe consumer
- **Champs** : 4

| # | Champ C# | Nom proto | Type proto | Type C# | Label | oneof |
|---:|---|---|---|---|---|---|
| 1 | `PlayerToChange` | `player_to_change` | `common_pb.PlayerHandleWithName` | `PlayerHandleWithName` | singulier | — |
| 2 | `Role` | `role` | `common_pb.LobbyRole` | `LobbyRole` | singulier | — |
| 3 | `RoleSlot` | `role_slot` | `int32` | `int` | singulier | — |
| 4 | `SwapWithPlayer` | `swap_with_player` | `common_pb.PlayerHandleWithName` | `PlayerHandleWithName` | singulier | — |

### `UpdateLobbyStateRequest`

- **Fichier C#** : `FrontPb/UpdateLobbyStateRequest.cs`
- **Descripteur** : `front_party_pb.proto` (package `front_pb`) — apparié par tags
- **Usage client** : envoyé par le client (`*ServerConsumer`)
- **Champs** : 2

| # | Champ C# | Nom proto | Type proto | Type C# | Label | oneof |
|---:|---|---|---|---|---|---|
| 1 | `UpdateActions` | `update_actions` | `front_pb.LobbyStateUpdateAction` | `RepeatedField<LobbyStateUpdateAction>` | répété | — |
| 2 | `PlayerHandle` | `player_handle` | `common_pb.PlayerHandleWithName` | `PlayerHandleWithName` | singulier | — |

### `UpdateLobbyStateResponse`

- **Fichier C#** : `FrontPb/UpdateLobbyStateResponse.cs`
- **Descripteur** : `front_party_pb.proto` (package `front_pb`) — apparié par tags
- **Usage client** : reçu par le client (`*ClientConsumer`)
- **Champs** : 1

| # | Champ C# | Nom proto | Type proto | Type C# | Label | oneof |
|---:|---|---|---|---|---|---|
| 1 | `CurrentState` | `current_state` | `front_pb.LobbyStateNotification` | `LobbyStateNotification` | singulier | — |

### `UpdateMatchmakingAvailability`

- **Fichier C#** : `FrontPb/UpdateMatchmakingAvailability.cs`
- **Descripteur** : `front_matchmaking_pb.proto` (package `front_pb`) — apparié par tags
- **Usage client** : interne / hors enveloppe consumer
- **Champs** : 1

| # | Champ C# | Nom proto | Type proto | Type C# | Label | oneof |
|---:|---|---|---|---|---|---|
| 1 | `Available` | `available` | `bool` | `bool` | singulier | — |

## Énumérations

### `DebugModifyStatType`

- **Fichier C#** : `DebugModifyStatType.cs`
- **Descripteur** : `front_debug_pb.proto`
- **Valeurs** : 2

| Nombre | Valeur C# | Libellé proto |
|---:|---|---|
| 0 | `Set` | `DEBUG_MODIFY_STAT_TYPE_SET` |
| 1 | `Add` | `DEBUG_MODIFY_STAT_TYPE_ADD` |

### `LobbyCloseType`

- **Fichier C#** : `LobbyCloseType.cs`
- **Descripteur** : `front_party_pb.proto`
- **Valeurs** : 4

| Nombre | Valeur C# | Libellé proto |
|---:|---|---|
| 0 | `None` | `LOBBY_CLOSE_TYPE_NONE` |
| 1 | `Disbanded` | `LOBBY_CLOSE_TYPE_DISBANDED` |
| 2 | `Kicked` | `LOBBY_CLOSE_TYPE_KICKED` |
| 3 | `GameStart` | `LOBBY_CLOSE_TYPE_GAME_START` |

### `PartyInviteState`

- **Fichier C#** : `PartyInviteState.cs`
- **Descripteur** : `front_party_pb.proto`
- **Valeurs** : 3

| Nombre | Valeur C# | Libellé proto |
|---:|---|---|
| 0 | `Accepted` | `PARTY_INVITE_STATE_ACCEPTED` |
| 1 | `Declined` | `PARTY_INVITE_STATE_DECLINED` |
| 2 | `Canceled` | `PARTY_INVITE_STATE_CANCELED` |

## Énumérations `oneof`

### `DebugCommandOneofCase`

- **Fichier C#** : `DebugCommandNotification.cs`
- **Message** : `DebugCommandNotification`
- **Cas** : 27

| Nombre | Cas |
|---:|---|
| 10 | `ClearProgression` |
| 11 | `ModifyStatSource` |
| 12 | `ClearFeatureFlags` |
| 13 | `SetFeatureFlag` |
| 14 | `SetExternalRating` |
| 15 | `SetServerTimeTravel` |
| 16 | `ClearMatchmakingRating` |
| 17 | `SetMatchmakingRating` |
| 18 | `ForceGrantQuests` |
| 19 | `ForceAbQuestGroup` |
| 20 | `CompleteAllQuests` |
| 21 | `ForceAbLosingBotPgProb` |
| 22 | `ForceAbLosingBotPostGradGroup` |
| 23 | `ForceAbLosingBotPostPgGroup` |
| 24 | `ForceAbFtueGradCondsGroup` |
| 25 | `ForceAbBattlepassXpMultiplier` |
| 26 | `AddJudgeTiming` |
| 27 | `ForceNextDailyLoginRewardGrant` |
| 28 | `ForceServerBasedDisconnect` |
| 29 | `ForceAbFtueGradConds` |
| 30 | `ForceAbPostGradLosingBotProb` |
| 31 | `ResetFulfilledTwitchDrops` |
| 32 | `ForceAbPgProgressionGroup` |
| 33 | `ForceAbPgBotDifficultyGroup` |
| 34 | `FakeSocialLinkRewards` |
| 35 | `ForceAbShowIntelBarAtStart` |
| 36 | `ClearSurveyStatus` |

### `FrontClientMessagesOneofCase`

- **Fichier C#** : `FrontClientConsumer.cs`
- **Message** : `FrontClientConsumer`
- **Cas** : 32

| Nombre | Cas |
|---:|---|
| 10 | `VersionResponse` |
| 11 | `FilteredEnvironmentsResponse` |
| 12 | `LoginResponse` |
| 13 | `DebugInfoUpdate` |
| 14 | `MatchmakingQueueUpdate` |
| 15 | `CreateGameResponse` |
| 16 | `MatchmakingGameFoundNotification` |
| 17 | `ProfileResponse` |
| 18 | `SaveDecksResponse` |
| 19 | `GetGameVersionsResponse` |
| 20 | `SaveProfileNotification` |
| 21 | `InvitePlayerToPartyResponse` |
| 22 | `CancelInviteToPartyResponse` |
| 23 | `PartyInviteUpdateNotification` |
| 24 | `PartyInviteRequestNotification` |
| 25 | `PartyInviteReplyResponse` |
| 26 | `PartyDisbandedNotification` |
| 27 | `SaveDeckResponse` |
| 28 | `CustomGameCreatedNotification` |
| 29 | `CreateLobbyResponse` |
| 30 | `UpdateLobbyStateResponse` |
| 31 | `LobbyStateNotification` |
| 32 | `LobbyClosedNotification` |
| 33 | `ServiceEventNotification` |
| 34 | `ReconcileProgressionResponse` |
| 35 | `FreeUnitRotationChangedNotification` |
| 36 | `SaveCosmeticLoadoutRequest` |
| 37 | `ClearLastGameConnInfoResponse` |
| 38 | `ValidateJudgeLoginResponse` |
| 39 | `JudgePayResponse` |
| 40 | `JudgeTimingNotification` |
| 41 | `DisconnectNotification` |

### `FrontServerMessagesOneofCase`

- **Fichier C#** : `FrontServerConsumer.cs`
- **Message** : `FrontServerConsumer`
- **Cas** : 32

| Nombre | Cas |
|---:|---|
| 10 | `CheckClientVersion` |
| 11 | `GetFilteredEnvironments` |
| 12 | `SteamLoginRequest` |
| 13 | `UpdateDeck` |
| 14 | `JoinMatchmakingQueue` |
| 15 | `LeaveMatchmakingQueue` |
| 17 | `CreateGameRequest` |
| 18 | `ForceMatchmakingBatch` |
| 19 | `UpdateInGameStatusNotification` |
| 20 | `ProfileRequest` |
| 21 | `SaveDecksRequest` |
| 22 | `GetGameVersions` |
| 23 | `InvitePlayerToPartyRequest` |
| 24 | `CancelInviteToPartyRequest` |
| 25 | `PartyInviteReplyRequest` |
| 26 | `JoinMatchmakingQueueAsParty` |
| 27 | `DisbandPartyNotification` |
| 28 | `SaveDeckRequest` |
| 29 | `SaveSelectedDeckRequest` |
| 30 | `SentRichPresenceJoinRequestNotification` |
| 31 | `BiClientTelemetryNotification` |
| 32 | `DebugCommandNotification` |
| 33 | `CreateLobbyRequest` |
| 34 | `UpdateLobbyStateRequest` |
| 35 | `TutorialPartCompleteNotification` |
| 36 | `ReconcileProgressionRequest` |
| 37 | `SaveCosmeticLoadoutRequest` |
| 38 | `ClearLastGameConnInfoRequest` |
| 39 | `ValidateJudgeLoginRequest` |
| 40 | `JudgePayRequest` |
| 41 | `ReportPayNotification` |
| 42 | `Survey1CriteriaMetNotification` |

### `TutorialPartOneofCase`

- **Fichier C#** : `TutorialPartCompleteNotification.cs`
- **Message** : `TutorialPartCompleteNotification`
- **Cas** : 2

| Nombre | Cas |
|---:|---|
| 10 | `Tutorial01Complete` |
| 11 | `Tutorial02Complete` |

### `UpdateActionsOneofCase`

- **Fichier C#** : `LobbyStateUpdateAction.cs`
- **Message** : `LobbyStateUpdateAction`
- **Cas** : 8

| Nombre | Cas |
|---:|---|
| 10 | `ChangeMode` |
| 11 | `UpdateMember` |
| 12 | `PromoteHost` |
| 13 | `KickMember` |
| 14 | `LeaveLobby` |
| 15 | `StartGame` |
| 16 | `ReadyToStart` |
| 17 | `UpdateCosmetics` |

## Services

Chaque RPC est en flux duplex (`stream` en entrée et en sortie) : le client ouvre un seul flux par service.

### `FrontService`

- **Fichier C#** : `FrontService.cs`
- **Descripteur** : `front_pb.proto`

| RPC | Entrée | Sortie |
|---|---|---|
| `FrontConnection` | `FrontServerConsumer` | `FrontClientConsumer` |

## Infrastructure gRPC

Classes générées par `grpc_csharp_plugin` : elles ne transportent pas de données mais portent le contrat (descripteur, base de service, cache de messages).

| Type | Genre | Fichier C# |
|---|---|---|
| `FrontDebugPbReflection` | reflection | `FrontDebugPbReflection.cs` |
| `FrontMatchmakingPbReflection` | reflection | `FrontMatchmakingPbReflection.cs` |
| `FrontPartyPbReflection` | reflection | `FrontPartyPbReflection.cs` |
| `FrontPbReflection` | reflection | `FrontPbReflection.cs` |
| `FrontServiceBase` | service base | `FrontService.cs` |
| `FrontServiceClient` | service client | `FrontService.cs` |
| `__Helper_MessageCache` | cache de messages | `FrontService.cs` |

## Inventaire des types

| Type | Genre | Éléments |
|---|---|---:|
| `__Helper_MessageCache` | cache de messages | 0 |
| `DebugModifyStatType` | enum | 2 |
| `LobbyCloseType` | enum | 4 |
| `PartyInviteState` | enum | 3 |
| `DebugCommandOneofCase` | enum oneof | 27 |
| `FrontClientMessagesOneofCase` | enum oneof | 32 |
| `FrontServerMessagesOneofCase` | enum oneof | 32 |
| `TutorialPartOneofCase` | enum oneof | 2 |
| `UpdateActionsOneofCase` | enum oneof | 8 |
| `CancelInviteToPartyRequest` | message | 2 |
| `CancelInviteToPartyResponse` | message | 1 |
| `ChangeLobbyGameMode` | message | 1 |
| `ClearLastGameConnectionInfoRequest` | message | 1 |
| `ClearLastGameConnectionInfoResponse` | message | 0 |
| `ClientCheckVersionRequest` | message | 1 |
| `ClientCheckVersionResponse` | message | 1 |
| `CreateLobbyRequest` | message | 8 |
| `CreateLobbyResponse` | message | 1 |
| `CustomGameCreatedNotification` | message | 2 |
| `DebugAddJudgeTimingCommand` | message | 1 |
| `DebugClearFeatureFlagsCommand` | message | 0 |
| `DebugClearMatchmakingRatingCommand` | message | 1 |
| `DebugClearProgressionCommand` | message | 0 |
| `DebugClearSurveyStatusCommand` | message | 0 |
| `DebugCommandNotification` | message | 27 |
| `DebugCompleteAllQuestsCommand` | message | 0 |
| `DebugFakeSocialLinkRewardsCommand` | message | 2 |
| `DebugForceABBattlePassXPMultiplierCommand` | message | 1 |
| `DebugForceABFTUEGradCondsCommand` | message | 3 |
| `DebugForceABFTUEGradCondsGroupCommand` | message | 1 |
| `DebugForceABLosingBotProbabilityInPGCommand` | message | 1 |
| `DebugForceABPGBotDifficultyGroupCommand` | message | 1 |
| `DebugForceABPGProgressionGroupCommand` | message | 1 |
| `DebugForceABPostGradLosingBotGroupCommand` | message | 1 |
| `DebugForceABPostGradLosingBotProbCommand` | message | 2 |
| `DebugForceABPostPGLosingBotGroupCommand` | message | 1 |
| `DebugForceABQuestGroupCommand` | message | 1 |
| `DebugForceABShowIntelBarAtStartCommand` | message | 1 |
| `DebugForceGrantQuestsCommand` | message | 1 |
| `DebugForceNextDailyLoginRewardGrantCommand` | message | 0 |
| `DebugForceServerBasedDisconnectCommand` | message | 1 |
| `DebugGameInstanceListNotification` | message | 1 |
| `DebugInfoUpdateNotification` | message | 4 |
| `DebugMatchmakingQueueNotification` | message | 1 |
| `DebugModifyStatSourceCommand` | message | 4 |
| `DebugResetFulfilledTwitchDropsCommand` | message | 0 |
| `DebugSetExternalRatingCommand` | message | 2 |
| `DebugSetFeatureFlagCommand` | message | 1 |
| `DebugSetMatchmakingRatingCommand` | message | 3 |
| `DebugSetServerTimeTravelCommand` | message | 1 |
| `DisbandPartyNotification` | message | 1 |
| `FreeUnitRotationChangedNotification` | message | 1 |
| `FrontClientConsumer` | message | 34 |
| `FrontServerConsumer` | message | 33 |
| `GetFilteredEnvironmentsRequest` | message | 1 |
| `GetFilteredEnvironmentsResponse` | message | 2 |
| `GetGameVersions` | message | 0 |
| `GetGameVersionsResponse` | message | 1 |
| `InvitePlayerToPartyRequest` | message | 14 |
| `InvitePlayerToPartyResponse` | message | 4 |
| `KickLobbyMember` | message | 1 |
| `LeaveLobby` | message | 0 |
| `LobbyClosedNotification` | message | 2 |
| `LobbyStateNotification` | message | 3 |
| `LobbyStateUpdateAction` | message | 8 |
| `LoginRequest` | message | 3 |
| `LoginResponse` | message | 20 |
| `MatchmakingGameFoundNotification` | message | 1 |
| `MatchmakingQueueInfo` | message | 7 |
| `PartyDisbandedNotification` | message | 1 |
| `PartyInviteReplyRequest` | message | 11 |
| `PartyInviteReplyResponse` | message | 5 |
| `PartyInviteRequestNotification` | message | 5 |
| `PartyInviteUpdateNotification` | message | 7 |
| `PlayerShouldCheckForNewQuestsNotification` | message | 2 |
| `ProfileRequest` | message | 0 |
| `ProfileResponse` | message | 1 |
| `PromoteLobbyHost` | message | 1 |
| `ReadyToStartLobbyGame` | message | 3 |
| `SaveDeckRequest` | message | 2 |
| `SaveDeckResponse` | message | 1 |
| `SaveDecksRequest` | message | 2 |
| `SaveDecksResponse` | message | 1 |
| `SaveProfileNotification` | message | 1 |
| `SaveSelectedDeckRequest` | message | 1 |
| `SentRichPresenceJoinRequestNotification` | message | 1 |
| `ServerFlags` | message | 6 |
| `ServiceEventNotification` | message | 6 |
| `SteamLoginRequest` | message | 2 |
| `SteamLoginResponse` | message | 1 |
| `Survey1CriteriaMetNotification` | message | 0 |
| `TryStartLobbyGame` | message | 3 |
| `Tutorial01Complete` | message | 0 |
| `Tutorial02Complete` | message | 0 |
| `TutorialPartCompleteNotification` | message | 2 |
| `UpdateCosmetics` | message | 2 |
| `UpdateDeck` | message | 1 |
| `UpdateInGameStatusNotification` | message | 1 |
| `UpdateLobbyMember` | message | 4 |
| `UpdateLobbyStateRequest` | message | 2 |
| `UpdateLobbyStateResponse` | message | 1 |
| `UpdateMatchmakingAvailability` | message | 1 |
| `FrontDebugPbReflection` | reflection | 0 |
| `FrontMatchmakingPbReflection` | reflection | 0 |
| `FrontPartyPbReflection` | reflection | 0 |
| `FrontPbReflection` | reflection | 0 |
| `FrontService` | service | 1 |
| `FrontServiceBase` | service base | 0 |
| `FrontServiceClient` | service client | 0 |
