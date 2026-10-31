# Annexe — namespace `RewardPb`

Généré le 2026-10-31 depuis l'inventaire C#. **Ne pas éditer.**

- Messages : **6**
- Énumérations : **1**

## Messages

### `EndOfGameResponse`

- **Fichier C#** : `RewardPb/EndOfGameResponse.cs`
- **Descripteur** : `reward_server_pb.proto` (package `reward_pb`) — apparié par tags
- **Champs** : 4

| # | Champ C# | Nom proto | Type proto | Type C# | Label | oneof |
|---:|---|---|---|---|---|---|
| 1 | `ProgressionData` | `progression_data` | `reward_pb.PlayerProgressionData` | `RepeatedField<PlayerProgressionData>` | répété | — |
| 2 | `PlayerRatings` | `player_ratings` | `common_pb.MatchmakingRating` | `RepeatedField<MatchmakingRating>` | répété | — |
| 3 | `GameMode` | `game_mode` | `common_pb.GameMode` | `GameMode` | singulier | — |
| 4 | `WinningAllianceId` | `winning_alliance_id` | `uint32` | `uint` | singulier | — |

### `PlayerProgressionData`

- **Fichier C#** : `RewardPb/PlayerProgressionData.cs`
- **Descripteur** : `reward_server_pb.proto` (package `reward_pb`) — apparié par tags
- **Champs** : 5

| # | Champ C# | Nom proto | Type proto | Type C# | Label | oneof |
|---:|---|---|---|---|---|---|
| 1 | `PlayerHandle` | `player_handle` | `common_pb.PlayerGameHandle` | `PlayerGameHandle` | singulier | — |
| 2 | `PlayerProgression` | `player_progression` | `common_pb.PlayerProgression` | `PlayerProgression` | singulier | — |
| 3 | `NewRewards` | `new_rewards` | `common_pb.GrantedNewReward` | `RepeatedField<GrantedNewReward>` | répété | — |
| 4 | `FeatureFlags` | `feature_flags` | `uint64` | `ulong` | singulier | — |
| 5 | `PlayerSpecificError` | `player_specific_error` | `common_pb.Error` | `Error` | singulier | — |

### `RewardClientConsumer`

- **Fichier C#** : `RewardPb/RewardClientConsumer.cs`
- **Descripteur** : `reward_server_pb.proto` (package `reward_pb`) — apparié par tags
- **Champs** : 5

| # | Champ C# | Nom proto | Type proto | Type C# | Label | oneof |
|---:|---|---|---|---|---|---|
| 1 | `MessageContext` | `message_context` | `common_pb.MessageContext` | `MessageContext` | singulier | reward_client_messages |
| 2 | `Error` | `error` | `common_pb.Error` | `Error` | singulier | reward_client_messages |
| 10 | `EndOfGameResponse` | `end_of_game_response` | `reward_pb.EndOfGameResponse` | `EndOfGameResponse` | singulier | reward_client_messages |
| 11 | `ReconcileProgressionResponse` | `reconcile_progression_response` | `common_pb.ReconcileProgressionResponse` | `ReconcileProgressionResponse` | singulier | reward_client_messages |
| 12 | `ServiceEventResponse` | `service_event_response` | `reward_pb.ServiceEventResponse` | `ServiceEventResponse` | singulier | reward_client_messages |

### `RewardServerConsumer`

- **Fichier C#** : `RewardPb/RewardServerConsumer.cs`
- **Descripteur** : `reward_server_pb.proto` (package `reward_pb`) — apparié par tags
- **Champs** : 5

| # | Champ C# | Nom proto | Type proto | Type C# | Label | oneof |
|---:|---|---|---|---|---|---|
| 1 | `MessageContext` | `message_context` | `common_pb.MessageContext` | `MessageContext` | singulier | reward_server_messages |
| 2 | `Experiments` | `experiments` | `common_pb.ABetterChoiceExperiment` | `RepeatedField<ABetterChoiceExperiment>` | répété | reward_server_messages |
| 10 | `EndOfGameRequest` | `end_of_game_request` | `common_pb.EndOfGameRequest` | `EndOfGameRequest` | singulier | reward_server_messages |
| 11 | `ReconcileProgressionRequest` | `reconcile_progression_request` | `common_pb.ReconcileProgressionRequest` | `ReconcileProgressionRequest` | singulier | reward_server_messages |
| 12 | `ServiceEventRequest` | `service_event_request` | `reward_pb.ServiceEventRequest` | `ServiceEventRequest` | singulier | reward_server_messages |

### `ServiceEventRequest`

- **Fichier C#** : `RewardPb/ServiceEventRequest.cs`
- **Descripteur** : `reward_server_pb.proto` (package `reward_pb`) — apparié par tags
- **Champs** : 8

| # | Champ C# | Nom proto | Type proto | Type C# | Label | oneof |
|---:|---|---|---|---|---|---|
| 1 | `PlayerHandle` | `player_handle` | `common_pb.PlayerHandle` | `PlayerHandle` | singulier | — |
| 2 | `FrontHandle` | `front_handle` | `common_pb.ServiceHandle` | `ServiceHandle` | singulier | — |
| 3 | `Region` | `region` | `common_pb.Region` | `Region` | singulier | — |
| 4 | `TimeTravelServerTimeUnixSeconds` | `time_travel_server_time_unix_seconds` | `int64` | `long` | singulier | — |
| 5 | `ForceDailyGrantQuestsCount` | `force_daily_grant_quests_count` | `int32` | `int` | singulier | — |
| 6 | `TimeRequestWasInitiatedUnixMicroseconds` | `time_request_was_initiated_unix_microseconds` | `int64` | `long` | singulier | — |
| 7 | `ForceDailyLoginRewardGrant` | `force_daily_login_reward_grant` | `bool` | `bool` | singulier | — |
| 8 | `BiCommonFields` | `bi_common_fields` | `common_pb.BICommonFields` | `BICommonFields` | singulier | — |

### `ServiceEventResponse`

- **Fichier C#** : `RewardPb/ServiceEventResponse.cs`
- **Descripteur** : `reward_server_pb.proto` (package `reward_pb`) — apparié par tags
- **Champs** : 6

| # | Champ C# | Nom proto | Type proto | Type C# | Label | oneof |
|---:|---|---|---|---|---|---|
| 1 | `DailyQuests` | `daily_quests` | `common_pb.QuestRuntimeState` | `RepeatedField<QuestRuntimeState>` | répété | — |
| 2 | `WeeklyQuests` | `weekly_quests` | `common_pb.WeeklyQuestsRuntimeState` | `RepeatedField<WeeklyQuestsRuntimeState>` | répété | — |
| 3 | `PlayerProgression` | `player_progression` | `common_pb.PlayerProgression` | `PlayerProgression` | singulier | — |
| 4 | `NewRewards` | `new_rewards` | `common_pb.GrantedNewReward` | `RepeatedField<GrantedNewReward>` | répété | — |
| 5 | `FeatureFlags` | `feature_flags` | `uint64` | `ulong` | singulier | — |
| 6 | `ServiceEventInformation` | `service_event_information` | `common_pb.ServiceEventInformation` | `ServiceEventInformation` | singulier | — |

## Énumérations

### `ProgressionAndRewardsEventType`

- **Fichier C#** : `ProgressionAndRewardsEventType.cs`
- **Descripteur** : `reward_server_pb.proto`
- **Valeurs** : 3

| Nombre | Valeur C# | Libellé proto |
|---:|---|---|
| 0 | `EndOfGame` | `PROGRESSION_AND_REWARDS_EVENT_TYPE_END_OF_GAME` |
| 1 | `Reconcile` | `PROGRESSION_AND_REWARDS_EVENT_TYPE_RECONCILE` |
| 2 | `ServiceEvent` | `PROGRESSION_AND_REWARDS_EVENT_TYPE_SERVICE_EVENT` |
