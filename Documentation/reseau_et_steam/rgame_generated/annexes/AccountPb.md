# Annexe — namespace `AccountPb`

Généré le 2026-10-31 depuis l'inventaire C#. **Ne pas éditer.**

- Messages : **38**
- Énumérations : **0**

## Messages

### `AccountClientConsumer`

- **Fichier C#** : `AccountPb/AccountClientConsumer.cs`
- **Descripteur** : `account_server_pb.proto` (package `account_pb`) — apparié par tags
- **Champs** : 23

| # | Champ C# | Nom proto | Type proto | Type C# | Label | oneof |
|---:|---|---|---|---|---|---|
| 1 | `MessageContext` | `message_context` | `common_pb.MessageContext` | `MessageContext` | singulier | account_client_messages |
| 2 | `Error` | `error` | `common_pb.Error` | `Error` | singulier | account_client_messages |
| 10 | `StartSessionResponse` | `start_session_response` | `account_pb.StartSessionResponse` | `StartSessionResponse` | singulier | account_client_messages |
| 11 | `ProfileResponse` | `profile_response` | `account_pb.ProfileResponse` | `ProfileResponse` | singulier | account_client_messages |
| 12 | `SaveDecksResponse` | `save_decks_response` | `account_pb.SaveDecksResponse` | `SaveDecksResponse` | singulier | account_client_messages |
| 14 | `SaveDeckResponse` | `save_deck_response` | `account_pb.SaveDeckResponse` | `SaveDeckResponse` | singulier | account_client_messages |
| 15 | `GetPlayerRatingResponse` | `get_player_rating_response` | `account_pb.GetPlayerRatingResponse` | `GetPlayerRatingResponse` | singulier | account_client_messages |
| 16 | `SaveRatingResponse` | `save_rating_response` | `account_pb.SaveRatingResponse` | `SaveRatingResponse` | singulier | account_client_messages |
| 17 | `GetProgressionResponse` | `get_progression_response` | `account_pb.GetProgressionResponse` | `GetProgressionResponse` | singulier | account_client_messages |
| 18 | `SaveProgressionResponse` | `save_progression_response` | `account_pb.SaveProgressionResponse` | `SaveProgressionResponse` | singulier | account_client_messages |
| 19 | `SteamIdBlockResponse` | `steam_id_block_response` | `account_pb.SteamIdBlockResponse` | `SteamIdBlockResponse` | singulier | account_client_messages |
| 20 | `GetLastSessionResponse` | `get_last_session_response` | `account_pb.GetLastSessionResponse` | `GetLastSessionResponse` | singulier | account_client_messages |
| 21 | `GetAccountFeatureFlagsResponse` | `get_account_feature_flags_response` | `account_pb.GetAccountFeatureFlagsResponse` | `GetAccountFeatureFlagsResponse` | singulier | account_client_messages |
| 22 | `SaveAccountFeatureFlagsResponse` | `save_account_feature_flags_response` | `account_pb.SaveAccountFeatureFlagsResponse` | `SaveAccountFeatureFlagsResponse` | singulier | account_client_messages |
| 23 | `GetEndOfGameRateMatchDependenciesResponse` | `get_end_of_game_rate_match_dependencies_response` | `account_pb.GetEndOfGameRateMatchDependenciesResponse` | `GetEndOfGameRateMatchDependenciesResponse` | singulier | account_client_messages |
| 24 | `UpdateLastGameConnInfoResponse` | `update_last_game_conn_info_response` | `account_pb.UpdateLastGameConnectionInfoResponse` | `UpdateLastGameConnectionInfoResponse` | singulier | account_client_messages |
| 25 | `SaveCosmeticLoadoutResponse` | `save_cosmetic_loadout_response` | `common_pb.SaveCosmeticLoadoutResponse` | `SaveCosmeticLoadoutResponse` | singulier | account_client_messages |
| 26 | `ClearLastGameConnInfoResponse` | `clear_last_game_conn_info_response` | `account_pb.ClearLastGameConnectionInfoResponse` | `ClearLastGameConnectionInfoResponse` | singulier | account_client_messages |
| 27 | `LockProgressionResponse` | `lock_progression_response` | `common_pb.LockProgressionResponse` | `LockProgressionResponse` | singulier | account_client_messages |
| 28 | `GetEndOfGameProgressionDependenciesResponse` | `get_end_of_game_progression_dependencies_response` | `account_pb.GetEndOfGameProgressionDependenciesResponse` | `GetEndOfGameProgressionDependenciesResponse` | singulier | account_client_messages |
| 29 | `GetSocialLinkRewardsResponse` | `get_social_link_rewards_response` | `common_pb.GetSocialLinkRewardsResponse` | `GetSocialLinkRewardsResponse` | singulier | account_client_messages |
| 30 | `DebugCommandResponse` | `debug_command_response` | `account_pb.DebugCommandResponse` | `DebugCommandResponse` | singulier | account_client_messages |
| 31 | `SaveAccountSurveysCompletedResponse` | `save_account_surveys_completed_response` | `common_pb.SaveAccountSurveysCompletedResponse` | `SaveAccountSurveysCompletedResponse` | singulier | account_client_messages |

### `AccountServerConsumer`

- **Fichier C#** : `AccountPb/AccountServerConsumer.cs`
- **Descripteur** : `account_server_pb.proto` (package `account_pb`) — apparié par tags
- **Champs** : 27

| # | Champ C# | Nom proto | Type proto | Type C# | Label | oneof |
|---:|---|---|---|---|---|---|
| 1 | `MessageContext` | `message_context` | `common_pb.MessageContext` | `MessageContext` | singulier | account_server_messages |
| 2 | `Error` | `error` | `common_pb.Error` | `Error` | singulier | account_server_messages |
| 3 | `Experiments` | `experiments` | `common_pb.ABetterChoiceExperiment` | `RepeatedField<ABetterChoiceExperiment>` | répété | account_server_messages |
| 10 | `StartSessionRequest` | `start_session_request` | `account_pb.StartSessionRequest` | `StartSessionRequest` | singulier | account_server_messages |
| 11 | `ProfileRequest` | `profile_request` | `account_pb.ProfileRequest` | `ProfileRequest` | singulier | account_server_messages |
| 12 | `SaveDecksRequest` | `save_decks_request` | `account_pb.SaveDecksRequest` | `SaveDecksRequest` | singulier | account_server_messages |
| 14 | `SaveDeckRequest` | `save_deck_request` | `account_pb.SaveDeckRequest` | `SaveDeckRequest` | singulier | account_server_messages |
| 15 | `SaveSelectedDeckRequest` | `save_selected_deck_request` | `account_pb.SaveSelectedDeckRequest` | `SaveSelectedDeckRequest` | singulier | account_server_messages |
| 16 | `GetPlayerRatingRequest` | `get_player_rating_request` | `account_pb.GetPlayerRatingRequest` | `GetPlayerRatingRequest` | singulier | account_server_messages |
| 17 | `SaveRatingRequest` | `save_rating_request` | `account_pb.SaveRatingRequest` | `SaveRatingRequest` | singulier | account_server_messages |
| 18 | `GetProgressionRequest` | `get_progression_request` | `account_pb.GetProgressionRequest` | `GetProgressionRequest` | singulier | account_server_messages |
| 19 | `SaveProgressionRequest` | `save_progression_request` | `account_pb.SaveProgressionRequest` | `SaveProgressionRequest` | singulier | account_server_messages |
| 20 | `SteamIdBlockRequest` | `steam_id_block_request` | `account_pb.SteamIdBlockRequest` | `SteamIdBlockRequest` | singulier | account_server_messages |
| 21 | `GetLastSessionRequest` | `get_last_session_request` | `account_pb.GetLastSessionRequest` | `GetLastSessionRequest` | singulier | account_server_messages |
| 22 | `EndSessionNotification` | `end_session_notification` | `account_pb.EndSessionNotification` | `EndSessionNotification` | singulier | account_server_messages |
| 23 | `GetAccountFeatureFlagsRequest` | `get_account_feature_flags_request` | `account_pb.GetAccountFeatureFlagsRequest` | `GetAccountFeatureFlagsRequest` | singulier | account_server_messages |
| 24 | `SaveAccountFeatureFlagsRequest` | `save_account_feature_flags_request` | `account_pb.SaveAccountFeatureFlagsRequest` | `SaveAccountFeatureFlagsRequest` | singulier | account_server_messages |
| 25 | `GetEndOfGameRateMatchDependenciesRequest` | `get_end_of_game_rate_match_dependencies_request` | `account_pb.GetEndOfGameRateMatchDependenciesRequest` | `GetEndOfGameRateMatchDependenciesRequest` | singulier | account_server_messages |
| 26 | `UpdateLastGameConnInfoRequest` | `update_last_game_conn_info_request` | `account_pb.UpdateLastGameConnectionInfoRequest` | `UpdateLastGameConnectionInfoRequest` | singulier | account_server_messages |
| 27 | `SaveCosmeticLoadoutRequest` | `save_cosmetic_loadout_request` | `common_pb.SaveCosmeticLoadoutRequest` | `SaveCosmeticLoadoutRequest` | singulier | account_server_messages |
| 28 | `ClearLastGameConnInfoRequest` | `clear_last_game_conn_info_request` | `account_pb.ClearLastGameConnectionInfoRequest` | `ClearLastGameConnectionInfoRequest` | singulier | account_server_messages |
| 29 | `LockProgressionRequest` | `lock_progression_request` | `common_pb.LockProgressionRequest` | `LockProgressionRequest` | singulier | account_server_messages |
| 30 | `UnlockProgressionNotification` | `unlock_progression_notification` | `common_pb.UnlockProgressionNotification` | `UnlockProgressionNotification` | singulier | account_server_messages |
| 31 | `GetEndOfGameProgressionDependenciesRequest` | `get_end_of_game_progression_dependencies_request` | `account_pb.GetEndOfGameProgressionDependenciesRequest` | `GetEndOfGameProgressionDependenciesRequest` | singulier | account_server_messages |
| 32 | `GetSocialLinkRewardsRequest` | `get_social_link_rewards_request` | `common_pb.GetSocialLinkRewardsRequest` | `GetSocialLinkRewardsRequest` | singulier | account_server_messages |
| 33 | `DebugCommandRequest` | `debug_command_request` | `account_pb.DebugCommandRequest` | `DebugCommandRequest` | singulier | account_server_messages |
| 34 | `SaveAccountSurveysCompletedRequest` | `save_account_surveys_completed_request` | `common_pb.SaveAccountSurveysCompletedRequest` | `SaveAccountSurveysCompletedRequest` | singulier | account_server_messages |

### `ClearLastGameConnectionInfoRequest`

- **Fichier C#** : `AccountPb/ClearLastGameConnectionInfoRequest.cs`
- **Descripteur** : `account_server_pb.proto` (package `account_pb`) — apparié par tags
- **Champs** : 2

| # | Champ C# | Nom proto | Type proto | Type C# | Label | oneof |
|---:|---|---|---|---|---|---|
| 1 | `PlayerHandle` | `player_handle` | `common_pb.PlayerHandle` | `PlayerHandle` | singulier | — |
| 2 | `GameHandle` | `game_handle` | `common_pb.GameHandle` | `GameHandle` | singulier | — |

### `ClearLastGameConnectionInfoResponse`

- **Fichier C#** : `AccountPb/ClearLastGameConnectionInfoResponse.cs`
- **Descripteur** : `account_server_pb.proto` (package `account_pb`) — apparié par tags
- **Champs** : 1

| # | Champ C# | Nom proto | Type proto | Type C# | Label | oneof |
|---:|---|---|---|---|---|---|
| 1 | `Cleared` | `cleared` | `bool` | `bool` | singulier | — |

### `DebugCommandRequest`

- **Fichier C#** : `AccountPb/DebugCommandRequest.cs`
- **Descripteur** : `account_debug_server_pb.proto` (package `account_pb`) — apparié par tags
- **Champs** : 1

| # | Champ C# | Nom proto | Type proto | Type C# | Label | oneof |
|---:|---|---|---|---|---|---|
| 10 | `ResetFulfilledTwitchDrops` | `reset_fulfilled_twitch_drops` | `common_pb.DebugResetFulfilledTwitchDropsCommand` | `DebugResetFulfilledTwitchDropsCommand` | singulier | debug_command |

### `DebugCommandResponse`

- **Fichier C#** : `AccountPb/DebugCommandResponse.cs`
- **Descripteur** : `account_debug_server_pb.proto` (package `account_pb`) — apparié par tags
- **Champs** : 0

Message sans champ : marqueur de notification ou de réponse.

### `EndSessionNotification`

- **Fichier C#** : `AccountPb/EndSessionNotification.cs`
- **Descripteur** : `account_server_pb.proto` (package `account_pb`) — apparié par tags
- **Champs** : 1

| # | Champ C# | Nom proto | Type proto | Type C# | Label | oneof |
|---:|---|---|---|---|---|---|
| 1 | `PlayerHandle` | `player_handle` | `common_pb.PlayerHandle` | `PlayerHandle` | singulier | — |

### `GetAccountFeatureFlagsRequest`

- **Fichier C#** : `AccountPb/GetAccountFeatureFlagsRequest.cs`
- **Descripteur** : `account_server_pb.proto` (package `account_pb`) — apparié par tags
- **Champs** : 1

| # | Champ C# | Nom proto | Type proto | Type C# | Label | oneof |
|---:|---|---|---|---|---|---|
| 1 | `PlayerHandle` | `player_handle` | `common_pb.PlayerHandle` | `PlayerHandle` | singulier | — |

### `GetAccountFeatureFlagsResponse`

- **Fichier C#** : `AccountPb/GetAccountFeatureFlagsResponse.cs`
- **Descripteur** : `account_server_pb.proto` (package `account_pb`) — apparié par tags
- **Champs** : 2

| # | Champ C# | Nom proto | Type proto | Type C# | Label | oneof |
|---:|---|---|---|---|---|---|
| 1 | `PlayerHandle` | `player_handle` | `common_pb.PlayerHandle` | `PlayerHandle` | singulier | — |
| 2 | `FeatureFlags` | `feature_flags` | `uint64` | `ulong` | singulier | — |

### `GetEndOfGameProgressionDependenciesRequest`

- **Fichier C#** : `AccountPb/GetEndOfGameProgressionDependenciesRequest.cs`
- **Descripteur** : `account_server_pb.proto` (package `account_pb`) — apparié par tags
- **Champs** : 1

| # | Champ C# | Nom proto | Type proto | Type C# | Label | oneof |
|---:|---|---|---|---|---|---|
| 1 | `PlayerHandle` | `player_handle` | `common_pb.PlayerHandle` | `PlayerHandle` | singulier | — |

### `GetEndOfGameProgressionDependenciesResponse`

- **Fichier C#** : `AccountPb/GetEndOfGameProgressionDependenciesResponse.cs`
- **Descripteur** : `account_server_pb.proto` (package `account_pb`) — apparié par tags
- **Champs** : 4

| # | Champ C# | Nom proto | Type proto | Type C# | Label | oneof |
|---:|---|---|---|---|---|---|
| 1 | `PlayerHandle` | `player_handle` | `common_pb.PlayerHandle` | `PlayerHandle` | singulier | — |
| 2 | `Progression` | `progression` | `common_pb.PlayerProgression` | `PlayerProgression` | singulier | — |
| 3 | `RecentGameHistory` | `recent_game_history` | `common_pb.RecentGameHistory` | `RecentGameHistory` | singulier | — |
| 4 | `FeatureFlags` | `feature_flags` | `uint64` | `ulong` | singulier | — |

### `GetEndOfGameRateMatchDependenciesRequest`

- **Fichier C#** : `AccountPb/GetEndOfGameRateMatchDependenciesRequest.cs`
- **Descripteur** : `account_server_pb.proto` (package `account_pb`) — apparié par tags
- **Champs** : 2

| # | Champ C# | Nom proto | Type proto | Type C# | Label | oneof |
|---:|---|---|---|---|---|---|
| 1 | `PlayerHandle` | `player_handle` | `common_pb.PlayerHandle` | `PlayerHandle` | singulier | — |
| 2 | `GameMode` | `game_mode` | `common_pb.GameMode` | `GameMode` | singulier | — |

### `GetEndOfGameRateMatchDependenciesResponse`

- **Fichier C#** : `AccountPb/GetEndOfGameRateMatchDependenciesResponse.cs`
- **Descripteur** : `account_server_pb.proto` (package `account_pb`) — apparié par tags
- **Champs** : 4

| # | Champ C# | Nom proto | Type proto | Type C# | Label | oneof |
|---:|---|---|---|---|---|---|
| 1 | `PlayerHandle` | `player_handle` | `common_pb.PlayerHandle` | `PlayerHandle` | singulier | — |
| 2 | `Rating` | `rating` | `common_pb.MatchmakingRating` | `MatchmakingRating` | singulier | — |
| 3 | `FeatureFlags` | `feature_flags` | `uint64` | `ulong` | singulier | — |
| 4 | `AiDifficultyLevel` | `ai_difficulty_level` | `int32` | `int` | singulier | — |

### `GetLastSessionRequest`

- **Fichier C#** : `AccountPb/GetLastSessionRequest.cs`
- **Descripteur** : `account_server_pb.proto` (package `account_pb`) — apparié par tags
- **Champs** : 1

| # | Champ C# | Nom proto | Type proto | Type C# | Label | oneof |
|---:|---|---|---|---|---|---|
| 1 | `PlayerHandle` | `player_handle` | `common_pb.PlayerHandle` | `PlayerHandle` | singulier | — |

### `GetLastSessionResponse`

- **Fichier C#** : `AccountPb/GetLastSessionResponse.cs`
- **Descripteur** : `account_server_pb.proto` (package `account_pb`) — apparié par tags
- **Champs** : 1

| # | Champ C# | Nom proto | Type proto | Type C# | Label | oneof |
|---:|---|---|---|---|---|---|
| 1 | `ServiceHandle` | `service_handle` | `common_pb.ServiceHandle` | `ServiceHandle` | singulier | — |

### `GetPlayerRatingRequest`

- **Fichier C#** : `AccountPb/GetPlayerRatingRequest.cs`
- **Descripteur** : `account_server_pb.proto` (package `account_pb`) — apparié par tags
- **Champs** : 2

| # | Champ C# | Nom proto | Type proto | Type C# | Label | oneof |
|---:|---|---|---|---|---|---|
| 1 | `PlayerHandle` | `player_handle` | `common_pb.PlayerHandle` | `PlayerHandle` | singulier | — |
| 2 | `GameMode` | `game_mode` | `common_pb.GameMode` | `GameMode` | singulier | — |

### `GetPlayerRatingResponse`

- **Fichier C#** : `AccountPb/GetPlayerRatingResponse.cs`
- **Descripteur** : `account_server_pb.proto` (package `account_pb`) — apparié par tags
- **Champs** : 4

| # | Champ C# | Nom proto | Type proto | Type C# | Label | oneof |
|---:|---|---|---|---|---|---|
| 1 | `PlayerHandle` | `player_handle` | `common_pb.PlayerHandle` | `PlayerHandle` | singulier | — |
| 2 | `Rating` | `rating` | `common_pb.MatchmakingRating` | `MatchmakingRating` | singulier | — |
| 3 | `FeatureFlags` | `feature_flags` | `uint64` | `ulong` | singulier | — |
| 4 | `AiDifficultyLevel` | `ai_difficulty_level` | `int32` | `int` | singulier | — |

### `GetProgressionRequest`

- **Fichier C#** : `AccountPb/GetProgressionRequest.cs`
- **Descripteur** : `account_server_pb.proto` (package `account_pb`) — apparié par tags
- **Champs** : 1

| # | Champ C# | Nom proto | Type proto | Type C# | Label | oneof |
|---:|---|---|---|---|---|---|
| 1 | `PlayerHandle` | `player_handle` | `common_pb.PlayerHandle` | `PlayerHandle` | singulier | — |

### `GetProgressionResponse`

- **Fichier C#** : `AccountPb/GetProgressionResponse.cs`
- **Descripteur** : `account_server_pb.proto` (package `account_pb`) — apparié par tags
- **Champs** : 2

| # | Champ C# | Nom proto | Type proto | Type C# | Label | oneof |
|---:|---|---|---|---|---|---|
| 1 | `PlayerHandle` | `player_handle` | `common_pb.PlayerHandle` | `PlayerHandle` | singulier | — |
| 2 | `Progression` | `progression` | `common_pb.PlayerProgression` | `PlayerProgression` | singulier | — |

### `ProfileRequest`

- **Fichier C#** : `AccountPb/ProfileRequest.cs`
- **Descripteur** : `account_server_pb.proto` (package `account_pb`) — apparié par tags
- **Champs** : 1

| # | Champ C# | Nom proto | Type proto | Type C# | Label | oneof |
|---:|---|---|---|---|---|---|
| 1 | `PlayerHandle` | `player_handle` | `common_pb.PlayerHandle` | `PlayerHandle` | singulier | — |

### `ProfileResponse`

- **Fichier C#** : `AccountPb/ProfileResponse.cs`
- **Descripteur** : `account_server_pb.proto` (package `account_pb`) — apparié par tags
- **Champs** : 1

| # | Champ C# | Nom proto | Type proto | Type C# | Label | oneof |
|---:|---|---|---|---|---|---|
| 1 | `ProfileData` | `profile_data` | `common_pb.ProfileData` | `ProfileData` | singulier | — |

### `SaveAccountFeatureFlagsRequest`

- **Fichier C#** : `AccountPb/SaveAccountFeatureFlagsRequest.cs`
- **Descripteur** : `account_server_pb.proto` (package `account_pb`) — apparié par tags
- **Champs** : 2

| # | Champ C# | Nom proto | Type proto | Type C# | Label | oneof |
|---:|---|---|---|---|---|---|
| 1 | `PlayerHandle` | `player_handle` | `common_pb.PlayerHandle` | `PlayerHandle` | singulier | — |
| 2 | `FeatureFlags` | `feature_flags` | `uint64` | `ulong` | singulier | — |

### `SaveAccountFeatureFlagsResponse`

- **Fichier C#** : `AccountPb/SaveAccountFeatureFlagsResponse.cs`
- **Descripteur** : `account_server_pb.proto` (package `account_pb`) — apparié par tags
- **Champs** : 0

Message sans champ : marqueur de notification ou de réponse.

### `SaveDeckRequest`

- **Fichier C#** : `AccountPb/SaveDeckRequest.cs`
- **Descripteur** : `account_server_pb.proto` (package `account_pb`) — apparié par tags
- **Champs** : 4

| # | Champ C# | Nom proto | Type proto | Type C# | Label | oneof |
|---:|---|---|---|---|---|---|
| 1 | `Deck` | `deck` | `common_pb.Deck` | `Deck` | singulier | — |
| 2 | `DeckIndex` | `deck_index` | `uint32` | `uint` | singulier | — |
| 3 | `PlayerHandle` | `player_handle` | `common_pb.PlayerHandle` | `PlayerHandle` | singulier | — |
| 4 | `BiCommonFields` | `bi_common_fields` | `common_pb.BICommonFields` | `BICommonFields` | singulier | — |

### `SaveDeckResponse`

- **Fichier C#** : `AccountPb/SaveDeckResponse.cs`
- **Descripteur** : `account_server_pb.proto` (package `account_pb`) — apparié par tags
- **Champs** : 1

| # | Champ C# | Nom proto | Type proto | Type C# | Label | oneof |
|---:|---|---|---|---|---|---|
| 1 | `SaveSuccessful` | `save_successful` | `bool` | `bool` | singulier | — |

### `SaveDecksRequest`

- **Fichier C#** : `AccountPb/SaveDecksRequest.cs`
- **Descripteur** : `account_server_pb.proto` (package `account_pb`) — apparié par tags
- **Champs** : 4

| # | Champ C# | Nom proto | Type proto | Type C# | Label | oneof |
|---:|---|---|---|---|---|---|
| 1 | `SelectedDeck` | `selected_deck` | `common_pb.Deck` | `Deck` | singulier | — |
| 2 | `Decks` | `decks` | `common_pb.Deck` | `RepeatedField<Deck>` | répété | — |
| 3 | `PlayerHandle` | `player_handle` | `common_pb.PlayerHandle` | `PlayerHandle` | singulier | — |
| 4 | `BiCommonFields` | `bi_common_fields` | `common_pb.BICommonFields` | `BICommonFields` | singulier | — |

### `SaveDecksResponse`

- **Fichier C#** : `AccountPb/SaveDecksResponse.cs`
- **Descripteur** : `account_server_pb.proto` (package `account_pb`) — apparié par tags
- **Champs** : 1

| # | Champ C# | Nom proto | Type proto | Type C# | Label | oneof |
|---:|---|---|---|---|---|---|
| 1 | `SaveSuccessful` | `save_successful` | `bool` | `bool` | singulier | — |

### `SaveProgressionRequest`

- **Fichier C#** : `AccountPb/SaveProgressionRequest.cs`
- **Descripteur** : `account_server_pb.proto` (package `account_pb`) — apparié par tags
- **Champs** : 3

| # | Champ C# | Nom proto | Type proto | Type C# | Label | oneof |
|---:|---|---|---|---|---|---|
| 1 | `PlayerHandle` | `player_handle` | `common_pb.PlayerHandle` | `PlayerHandle` | singulier | — |
| 2 | `Progression` | `progression` | `common_pb.PlayerProgression` | `PlayerProgression` | singulier | — |
| 3 | `RecentGameHistory` | `recent_game_history` | `common_pb.RecentGameHistory` | `RecentGameHistory` | singulier | — |

### `SaveProgressionResponse`

- **Fichier C#** : `AccountPb/SaveProgressionResponse.cs`
- **Descripteur** : `account_server_pb.proto` (package `account_pb`) — apparié par tags
- **Champs** : 0

Message sans champ : marqueur de notification ou de réponse.

### `SaveRatingRequest`

- **Fichier C#** : `AccountPb/SaveRatingRequest.cs`
- **Descripteur** : `account_server_pb.proto` (package `account_pb`) — apparié par tags
- **Champs** : 3

| # | Champ C# | Nom proto | Type proto | Type C# | Label | oneof |
|---:|---|---|---|---|---|---|
| 1 | `PlayerHandle` | `player_handle` | `common_pb.PlayerHandle` | `PlayerHandle` | singulier | — |
| 2 | `Rating` | `rating` | `common_pb.MatchmakingRating` | `MatchmakingRating` | singulier | — |
| 3 | `AiDifficultyLevel` | `ai_difficulty_level` | `int32` | `int` | singulier | — |

### `SaveRatingResponse`

- **Fichier C#** : `AccountPb/SaveRatingResponse.cs`
- **Descripteur** : `account_server_pb.proto` (package `account_pb`) — apparié par tags
- **Champs** : 0

Message sans champ : marqueur de notification ou de réponse.

### `SaveSelectedDeckRequest`

- **Fichier C#** : `AccountPb/SaveSelectedDeckRequest.cs`
- **Descripteur** : `account_server_pb.proto` (package `account_pb`) — apparié par tags
- **Champs** : 3

| # | Champ C# | Nom proto | Type proto | Type C# | Label | oneof |
|---:|---|---|---|---|---|---|
| 1 | `Deck` | `deck` | `common_pb.Deck` | `Deck` | singulier | — |
| 2 | `PlayerHandle` | `player_handle` | `common_pb.PlayerHandle` | `PlayerHandle` | singulier | — |
| 3 | `BiCommonFields` | `bi_common_fields` | `common_pb.BICommonFields` | `BICommonFields` | singulier | — |

### `StartSessionRequest`

- **Fichier C#** : `AccountPb/StartSessionRequest.cs`
- **Descripteur** : `account_server_pb.proto` (package `account_pb`) — apparié par tags
- **Champs** : 7

| # | Champ C# | Nom proto | Type proto | Type C# | Label | oneof |
|---:|---|---|---|---|---|---|
| 1 | `PlayerHandle` | `player_handle` | `common_pb.PlayerHandleWithName` | `PlayerHandleWithName` | singulier | — |
| 2 | `Region` | `region` | `common_pb.Region` | `Region` | singulier | — |
| 3 | `Country` | `country` | `common_pb.Country` | `Country` | singulier | — |
| 4 | `Build` | `build` | `common_pb.VersionBuild` | `VersionBuild` | singulier | — |
| 5 | `ServiceHandle` | `service_handle` | `common_pb.ServiceHandle` | `ServiceHandle` | singulier | — |
| 6 | `DevLoginData` | `dev_login_data` | `common_pb.DevLoginData` | `DevLoginData` | singulier | — |
| 7 | `BiCommonFields` | `bi_common_fields` | `common_pb.BICommonFields` | `BICommonFields` | singulier | — |

### `StartSessionResponse`

- **Fichier C#** : `AccountPb/StartSessionResponse.cs`
- **Descripteur** : `account_server_pb.proto` (package `account_pb`) — apparié par tags
- **Champs** : 3

| # | Champ C# | Nom proto | Type proto | Type C# | Label | oneof |
|---:|---|---|---|---|---|---|
| 1 | `LoginSuccessful` | `login_successful` | `bool` | `bool` | singulier | — |
| 2 | `ProfileData` | `profile_data` | `common_pb.ProfileData` | `ProfileData` | singulier | — |
| 3 | `AccountCreated` | `account_created` | `bool` | `bool` | singulier | — |

### `SteamIdBlockRequest`

- **Fichier C#** : `AccountPb/SteamIdBlockRequest.cs`
- **Descripteur** : `account_server_pb.proto` (package `account_pb`) — apparié par tags
- **Champs** : 2

| # | Champ C# | Nom proto | Type proto | Type C# | Label | oneof |
|---:|---|---|---|---|---|---|
| 1 | `AppId` | `app_id` | `string` | `string` | singulier | — |
| 2 | `BlockSize` | `block_size` | `uint64` | `ulong` | singulier | — |

### `SteamIdBlockResponse`

- **Fichier C#** : `AccountPb/SteamIdBlockResponse.cs`
- **Descripteur** : `account_server_pb.proto` (package `account_pb`) — apparié par tags
- **Champs** : 2

| # | Champ C# | Nom proto | Type proto | Type C# | Label | oneof |
|---:|---|---|---|---|---|---|
| 1 | `BlockStart` | `block_start` | `uint64` | `ulong` | singulier | — |
| 2 | `BlockEnd` | `block_end` | `uint64` | `ulong` | singulier | — |

### `UpdateLastGameConnectionInfoRequest`

- **Fichier C#** : `AccountPb/UpdateLastGameConnectionInfoRequest.cs`
- **Descripteur** : `account_server_pb.proto` (package `account_pb`) — apparié par tags
- **Champs** : 2

| # | Champ C# | Nom proto | Type proto | Type C# | Label | oneof |
|---:|---|---|---|---|---|---|
| 1 | `PlayerHandle` | `player_handle` | `common_pb.PlayerHandle` | `PlayerHandle` | singulier | — |
| 2 | `GameConnectionInfo` | `game_connection_info` | `common_pb.GameConnectionInfo` | `GameConnectionInfo` | singulier | — |

### `UpdateLastGameConnectionInfoResponse`

- **Fichier C#** : `AccountPb/UpdateLastGameConnectionInfoResponse.cs`
- **Descripteur** : `account_server_pb.proto` (package `account_pb`) — apparié par tags
- **Champs** : 0

Message sans champ : marqueur de notification ou de réponse.
