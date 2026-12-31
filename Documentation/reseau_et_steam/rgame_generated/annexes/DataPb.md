# Annexe — namespace `DataPb`

Généré le 2026-11-08 depuis l'inventaire C#. **Ne pas éditer.**

- Messages : **45**
- Énumérations : **1**
- Énumérations oneof : **2**
- Services : **1**
- Types d'infrastructure (gRPC) : **2**

## Messages

### `CheckDataRequest`

- **Fichier C#** : `DataPb/CheckDataRequest.cs`
- **Descripteur** : `data_server_pb.proto` (package `data_pb`) — apparié par tags
- **Usage client** : envoyé par le client (`*ServerConsumer`)
- **Champs** : 1

| # | Champ C# | Nom proto | Type proto | Type C# | Label | oneof |
|---:|---|---|---|---|---|---|
| 1 | `DataConfig` | `data_config` | `data_pb.DataConfig` | `DataConfig` | singulier | — |

### `CheckDataResponse`

- **Fichier C#** : `DataPb/CheckDataResponse.cs`
- **Descripteur** : `data_server_pb.proto` (package `data_pb`) — apparié par tags
- **Usage client** : reçu par le client (`*ClientConsumer`)
- **Champs** : 1

| # | Champ C# | Nom proto | Type proto | Type C# | Label | oneof |
|---:|---|---|---|---|---|---|
| 1 | `DataVersionResponse` | `data_version_response` | `common_pb.VersionResponse` | `VersionResponse` | singulier | — |

### `ClearLastGameConnectionInfoRequest`

- **Fichier C#** : `DataPb/ClearLastGameConnectionInfoRequest.cs`
- **Descripteur** : `data_server_pb.proto` (package `data_pb`) — apparié par tags
- **Usage client** : envoyé par le client (`*ServerConsumer`)
- **Champs** : 2

| # | Champ C# | Nom proto | Type proto | Type C# | Label | oneof |
|---:|---|---|---|---|---|---|
| 1 | `PlayerHandle` | `player_handle` | `common_pb.PlayerHandle` | `PlayerHandle` | singulier | — |
| 2 | `GameHandle` | `game_handle` | `common_pb.GameHandle` | `GameHandle` | singulier | — |

### `ClearLastGameConnectionInfoResponse`

- **Fichier C#** : `DataPb/ClearLastGameConnectionInfoResponse.cs`
- **Descripteur** : `data_server_pb.proto` (package `data_pb`) — apparié par tags
- **Usage client** : reçu par le client (`*ClientConsumer`)
- **Champs** : 1

| # | Champ C# | Nom proto | Type proto | Type C# | Label | oneof |
|---:|---|---|---|---|---|---|
| 1 | `Cleared` | `cleared` | `bool` | `bool` | singulier | — |

### `DataClientConsumer`

- **Fichier C#** : `DataPb/DataClientConsumer.cs`
- **Descripteur** : `data_server_pb.proto` (package `data_pb`) — apparié par tags
- **Usage client** : interne / hors enveloppe consumer
- **Champs** : 25

| # | Champ C# | Nom proto | Type proto | Type C# | Label | oneof |
|---:|---|---|---|---|---|---|
| 1 | `MessageContext` | `message_context` | `common_pb.MessageContext` | `MessageContext` | singulier | data_client_messages |
| 2 | `Error` | `error` | `common_pb.Error` | `Error` | singulier | data_client_messages |
| 10 | `CheckDataResponse` | `check_data_response` | `data_pb.CheckDataResponse` | `CheckDataResponse` | singulier | data_client_messages |
| 11 | `ProfileResponse` | `profile_response` | `data_pb.ProfileResponse` | `ProfileResponse` | singulier | data_client_messages |
| 12 | `GetLastSessionResponse` | `get_last_session_response` | `data_pb.GetLastSessionResponse` | `GetLastSessionResponse` | singulier | data_client_messages |
| 13 | `SaveDecksResponse` | `save_decks_response` | `data_pb.SaveDecksResponse` | `SaveDecksResponse` | singulier | data_client_messages |
| 15 | `SaveDeckResponse` | `save_deck_response` | `data_pb.SaveDeckResponse` | `SaveDeckResponse` | singulier | data_client_messages |
| 16 | `GetPlayerRatingResponse` | `get_player_rating_response` | `data_pb.GetPlayerRatingResponse` | `GetPlayerRatingResponse` | singulier | data_client_messages |
| 17 | `SaveRatingResponse` | `save_rating_response` | `data_pb.SaveRatingResponse` | `SaveRatingResponse` | singulier | data_client_messages |
| 18 | `GetProgressionResponse` | `get_progression_response` | `data_pb.GetProgressionResponse` | `GetProgressionResponse` | singulier | data_client_messages |
| 19 | `SaveProgressionResponse` | `save_progression_response` | `data_pb.SaveProgressionResponse` | `SaveProgressionResponse` | singulier | data_client_messages |
| 20 | `SteamIdBlockResponse` | `steam_id_block_response` | `data_pb.SteamIdBlockResponse` | `SteamIdBlockResponse` | singulier | data_client_messages |
| 22 | `StartSessionResponse` | `start_session_response` | `data_pb.StartSessionResponse` | `StartSessionResponse` | singulier | data_client_messages |
| 23 | `GetAccountFeatureFlagsResponse` | `get_account_feature_flags_response` | `data_pb.GetAccountFeatureFlagsResponse` | `GetAccountFeatureFlagsResponse` | singulier | data_client_messages |
| 24 | `SaveAccountFeatureFlagsResponse` | `save_account_feature_flags_response` | `data_pb.SaveAccountFeatureFlagsResponse` | `SaveAccountFeatureFlagsResponse` | singulier | data_client_messages |
| 25 | `GetEndOfGameRateMatchDependenciesResponse` | `get_end_of_game_rate_match_dependencies_response` | `data_pb.GetEndOfGameRateMatchDependenciesResponse` | `GetEndOfGameRateMatchDependenciesResponse` | singulier | data_client_messages |
| 26 | `UpdateLastGameConnInfoResponse` | `update_last_game_conn_info_response` | `data_pb.UpdateLastGameConnectionInfoResponse` | `UpdateLastGameConnectionInfoResponse` | singulier | data_client_messages |
| 27 | `SaveCosmeticLoadoutResponse` | `save_cosmetic_loadout_response` | `common_pb.SaveCosmeticLoadoutResponse` | `SaveCosmeticLoadoutResponse` | singulier | data_client_messages |
| 28 | `ClearLastGameConnInfoResponse` | `clear_last_game_conn_info_response` | `data_pb.ClearLastGameConnectionInfoResponse` | `ClearLastGameConnectionInfoResponse` | singulier | data_client_messages |
| 29 | `SteamWipeAccountRequest` | `steam_wipe_account_request` | `external_pb.SteamWipeAccountRequest` | `SteamWipeAccountRequest` | singulier | data_client_messages |
| 30 | `LockProgressionResponse` | `lock_progression_response` | `common_pb.LockProgressionResponse` | `LockProgressionResponse` | singulier | data_client_messages |
| 31 | `GetEndOfGameProgressionDependenciesResponse` | `get_end_of_game_progression_dependencies_response` | `data_pb.GetEndOfGameProgressionDependenciesResponse` | `GetEndOfGameProgressionDependenciesResponse` | singulier | data_client_messages |
| 32 | `GetAccountSocialLinkDataResponse` | `get_account_social_link_data_response` | `data_pb.GetAccountSocialLinkDataResponse` | `GetAccountSocialLinkDataResponse` | singulier | data_client_messages |
| 33 | `UpdateAccountSocialLinkDataResponse` | `update_account_social_link_data_response` | `data_pb.UpdateAccountSocialLinkDataResponse` | `UpdateAccountSocialLinkDataResponse` | singulier | data_client_messages |
| 34 | `SaveAccountSurveysCompletedResponse` | `save_account_surveys_completed_response` | `common_pb.SaveAccountSurveysCompletedResponse` | `SaveAccountSurveysCompletedResponse` | singulier | data_client_messages |

### `DataConfig`

- **Fichier C#** : `DataPb/DataConfig.cs`
- **Descripteur** : `data_server_pb.proto` (package `data_pb`) — apparié par tags
- **Usage client** : interne / hors enveloppe consumer
- **Champs** : 4

| # | Champ C# | Nom proto | Type proto | Type C# | Label | oneof |
|---:|---|---|---|---|---|---|
| 1 | `Name` | `name` | `string` | `string` | singulier | — |
| 2 | `Address` | `address` | `string` | `string` | singulier | — |
| 3 | `Port` | `port` | `int32` | `int` | singulier | — |
| 4 | `DataApiVersion` | `data_api_version` | `common_pb.VersionConfig` | `VersionConfig` | singulier | — |

### `DataServerConsumer`

- **Fichier C#** : `DataPb/DataServerConsumer.cs`
- **Descripteur** : `data_server_pb.proto` (package `data_pb`) — apparié par tags
- **Usage client** : interne / hors enveloppe consumer
- **Champs** : 31

| # | Champ C# | Nom proto | Type proto | Type C# | Label | oneof |
|---:|---|---|---|---|---|---|
| 1 | `MessageContext` | `message_context` | `common_pb.MessageContext` | `MessageContext` | singulier | data_server_messages |
| 2 | `Error` | `error` | `common_pb.Error` | `Error` | singulier | data_server_messages |
| 3 | `Experiments` | `experiments` | `common_pb.ABetterChoiceExperiment` | `RepeatedField<ABetterChoiceExperiment>` | répété | data_server_messages |
| 10 | `CheckDataRequest` | `check_data_request` | `data_pb.CheckDataRequest` | `CheckDataRequest` | singulier | data_server_messages |
| 11 | `ProfileFromSteamRequest` | `profile_from_steam_request` | `data_pb.ProfileFromSteamRequest` | `ProfileFromSteamRequest` | singulier | data_server_messages |
| 12 | `ProfileRequest` | `profile_request` | `data_pb.ProfileRequest` | `ProfileRequest` | singulier | data_server_messages |
| 13 | `GetLastSessionRequest` | `get_last_session_request` | `data_pb.GetLastSessionRequest` | `GetLastSessionRequest` | singulier | data_server_messages |
| 14 | `SaveDecksRequest` | `save_decks_request` | `data_pb.SaveDecksRequest` | `SaveDecksRequest` | singulier | data_server_messages |
| 16 | `SaveDeckRequest` | `save_deck_request` | `data_pb.SaveDeckRequest` | `SaveDeckRequest` | singulier | data_server_messages |
| 17 | `SaveSelectedDeckRequest` | `save_selected_deck_request` | `data_pb.SaveSelectedDeckRequest` | `SaveSelectedDeckRequest` | singulier | data_server_messages |
| 18 | `GetPlayerRatingRequest` | `get_player_rating_request` | `data_pb.GetPlayerRatingRequest` | `GetPlayerRatingRequest` | singulier | data_server_messages |
| 19 | `SaveRatingRequest` | `save_rating_request` | `data_pb.SaveRatingRequest` | `SaveRatingRequest` | singulier | data_server_messages |
| 20 | `GetProgressionRequest` | `get_progression_request` | `data_pb.GetProgressionRequest` | `GetProgressionRequest` | singulier | data_server_messages |
| 21 | `SaveProgressionRequest` | `save_progression_request` | `data_pb.SaveProgressionRequest` | `SaveProgressionRequest` | singulier | data_server_messages |
| 22 | `SteamIdBlockRequest` | `steam_id_block_request` | `data_pb.SteamIdBlockRequest` | `SteamIdBlockRequest` | singulier | data_server_messages |
| 23 | `StartSessionRequest` | `start_session_request` | `data_pb.StartSessionRequest` | `StartSessionRequest` | singulier | data_server_messages |
| 24 | `EndSessionNotification` | `end_session_notification` | `data_pb.EndSessionNotification` | `EndSessionNotification` | singulier | data_server_messages |
| 25 | `GetAccountFeatureFlagsRequest` | `get_account_feature_flags_request` | `data_pb.GetAccountFeatureFlagsRequest` | `GetAccountFeatureFlagsRequest` | singulier | data_server_messages |
| 26 | `SaveAccountFeatureFlagsRequest` | `save_account_feature_flags_request` | `data_pb.SaveAccountFeatureFlagsRequest` | `SaveAccountFeatureFlagsRequest` | singulier | data_server_messages |
| 27 | `GetEndOfGameRateMatchDependenciesRequest` | `get_end_of_game_rate_match_dependencies_request` | `data_pb.GetEndOfGameRateMatchDependenciesRequest` | `GetEndOfGameRateMatchDependenciesRequest` | singulier | data_server_messages |
| 28 | `UpdateLastGameConnInfoRequest` | `update_last_game_conn_info_request` | `data_pb.UpdateLastGameConnectionInfoRequest` | `UpdateLastGameConnectionInfoRequest` | singulier | data_server_messages |
| 29 | `SaveCosmeticLoadoutRequest` | `save_cosmetic_loadout_request` | `common_pb.SaveCosmeticLoadoutRequest` | `SaveCosmeticLoadoutRequest` | singulier | data_server_messages |
| 30 | `ClearLastGameConnInfoRequest` | `clear_last_game_conn_info_request` | `data_pb.ClearLastGameConnectionInfoRequest` | `ClearLastGameConnectionInfoRequest` | singulier | data_server_messages |
| 31 | `SteamWipeAccountResponse` | `steam_wipe_account_response` | `external_pb.SteamWipeAccountResponse` | `SteamWipeAccountResponse` | singulier | data_server_messages |
| 32 | `LockProgressionRequest` | `lock_progression_request` | `common_pb.LockProgressionRequest` | `LockProgressionRequest` | singulier | data_server_messages |
| 33 | `UnlockProgressionNotification` | `unlock_progression_notification` | `common_pb.UnlockProgressionNotification` | `UnlockProgressionNotification` | singulier | data_server_messages |
| 34 | `GetEndOfGameProgressionDependenciesRequest` | `get_end_of_game_progression_dependencies_request` | `data_pb.GetEndOfGameProgressionDependenciesRequest` | `GetEndOfGameProgressionDependenciesRequest` | singulier | data_server_messages |
| 35 | `UnlockSocialAccountLinkNotification` | `unlock_social_account_link_notification` | `common_pb.UnlockSocialAccountLinkNotification` | `UnlockSocialAccountLinkNotification` | singulier | data_server_messages |
| 36 | `GetAccountSocialLinkDataRequest` | `get_account_social_link_data_request` | `data_pb.GetAccountSocialLinkDataRequest` | `GetAccountSocialLinkDataRequest` | singulier | data_server_messages |
| 37 | `UpdateAccountSocialLinkDataRequest` | `update_account_social_link_data_request` | `data_pb.UpdateAccountSocialLinkDataRequest` | `UpdateAccountSocialLinkDataRequest` | singulier | data_server_messages |
| 38 | `SaveAccountSurveysCompletedRequest` | `save_account_surveys_completed_request` | `common_pb.SaveAccountSurveysCompletedRequest` | `SaveAccountSurveysCompletedRequest` | singulier | data_server_messages |

### `EndSessionNotification`

- **Fichier C#** : `DataPb/EndSessionNotification.cs`
- **Descripteur** : `data_server_pb.proto` (package `data_pb`) — apparié par tags
- **Usage client** : envoyé par le client (`*ServerConsumer`)
- **Champs** : 1

| # | Champ C# | Nom proto | Type proto | Type C# | Label | oneof |
|---:|---|---|---|---|---|---|
| 1 | `PlayerHandle` | `player_handle` | `common_pb.PlayerHandle` | `PlayerHandle` | singulier | — |

### `GetAccountFeatureFlagsRequest`

- **Fichier C#** : `DataPb/GetAccountFeatureFlagsRequest.cs`
- **Descripteur** : `data_server_pb.proto` (package `data_pb`) — apparié par tags
- **Usage client** : envoyé par le client (`*ServerConsumer`)
- **Champs** : 1

| # | Champ C# | Nom proto | Type proto | Type C# | Label | oneof |
|---:|---|---|---|---|---|---|
| 1 | `PlayerHandle` | `player_handle` | `common_pb.PlayerHandle` | `PlayerHandle` | singulier | — |

### `GetAccountFeatureFlagsResponse`

- **Fichier C#** : `DataPb/GetAccountFeatureFlagsResponse.cs`
- **Descripteur** : `data_server_pb.proto` (package `data_pb`) — apparié par tags
- **Usage client** : reçu par le client (`*ClientConsumer`)
- **Champs** : 2

| # | Champ C# | Nom proto | Type proto | Type C# | Label | oneof |
|---:|---|---|---|---|---|---|
| 1 | `PlayerHandle` | `player_handle` | `common_pb.PlayerHandle` | `PlayerHandle` | singulier | — |
| 2 | `FeatureFlags` | `feature_flags` | `uint64` | `ulong` | singulier | — |

### `GetAccountSocialLinkDataRequest`

- **Fichier C#** : `DataPb/GetAccountSocialLinkDataRequest.cs`
- **Descripteur** : `data_server_pb.proto` (package `data_pb`) — apparié par tags
- **Usage client** : envoyé par le client (`*ServerConsumer`)
- **Champs** : 1

| # | Champ C# | Nom proto | Type proto | Type C# | Label | oneof |
|---:|---|---|---|---|---|---|
| 1 | `PlayerHandle` | `player_handle` | `common_pb.PlayerHandle` | `PlayerHandle` | singulier | — |

### `GetAccountSocialLinkDataResponse`

- **Fichier C#** : `DataPb/GetAccountSocialLinkDataResponse.cs`
- **Descripteur** : `data_server_pb.proto` (package `data_pb`) — apparié par tags
- **Usage client** : reçu par le client (`*ClientConsumer`)
- **Champs** : 1

| # | Champ C# | Nom proto | Type proto | Type C# | Label | oneof |
|---:|---|---|---|---|---|---|
| 1 | `PlayerSocialLinks` | `player_social_links` | `data_pb.PlayerSocialLinks` | `PlayerSocialLinks` | singulier | — |

### `GetEndOfGameProgressionDependenciesRequest`

- **Fichier C#** : `DataPb/GetEndOfGameProgressionDependenciesRequest.cs`
- **Descripteur** : `data_server_pb.proto` (package `data_pb`) — apparié par tags
- **Usage client** : envoyé par le client (`*ServerConsumer`)
- **Champs** : 1

| # | Champ C# | Nom proto | Type proto | Type C# | Label | oneof |
|---:|---|---|---|---|---|---|
| 1 | `PlayerHandle` | `player_handle` | `common_pb.PlayerHandle` | `PlayerHandle` | singulier | — |

### `GetEndOfGameProgressionDependenciesResponse`

- **Fichier C#** : `DataPb/GetEndOfGameProgressionDependenciesResponse.cs`
- **Descripteur** : `data_server_pb.proto` (package `data_pb`) — apparié par tags
- **Usage client** : reçu par le client (`*ClientConsumer`)
- **Champs** : 4

| # | Champ C# | Nom proto | Type proto | Type C# | Label | oneof |
|---:|---|---|---|---|---|---|
| 1 | `PlayerHandle` | `player_handle` | `common_pb.PlayerHandle` | `PlayerHandle` | singulier | — |
| 2 | `Progression` | `progression` | `common_pb.PlayerProgression` | `PlayerProgression` | singulier | — |
| 3 | `RecentGameHistory` | `recent_game_history` | `common_pb.RecentGameHistory` | `RecentGameHistory` | singulier | — |
| 4 | `FeatureFlags` | `feature_flags` | `uint64` | `ulong` | singulier | — |

### `GetEndOfGameRateMatchDependenciesRequest`

- **Fichier C#** : `DataPb/GetEndOfGameRateMatchDependenciesRequest.cs`
- **Descripteur** : `data_server_pb.proto` (package `data_pb`) — apparié par tags
- **Usage client** : envoyé par le client (`*ServerConsumer`)
- **Champs** : 2

| # | Champ C# | Nom proto | Type proto | Type C# | Label | oneof |
|---:|---|---|---|---|---|---|
| 1 | `PlayerHandle` | `player_handle` | `common_pb.PlayerHandle` | `PlayerHandle` | singulier | — |
| 2 | `GameMode` | `game_mode` | `common_pb.GameMode` | `GameMode` | singulier | — |

### `GetEndOfGameRateMatchDependenciesResponse`

- **Fichier C#** : `DataPb/GetEndOfGameRateMatchDependenciesResponse.cs`
- **Descripteur** : `data_server_pb.proto` (package `data_pb`) — apparié par tags
- **Usage client** : reçu par le client (`*ClientConsumer`)
- **Champs** : 4

| # | Champ C# | Nom proto | Type proto | Type C# | Label | oneof |
|---:|---|---|---|---|---|---|
| 1 | `PlayerHandle` | `player_handle` | `common_pb.PlayerHandle` | `PlayerHandle` | singulier | — |
| 2 | `Rating` | `rating` | `common_pb.MatchmakingRating` | `MatchmakingRating` | singulier | — |
| 3 | `FeatureFlags` | `feature_flags` | `uint64` | `ulong` | singulier | — |
| 4 | `AiDifficultyLevel` | `ai_difficulty_level` | `int32` | `int` | singulier | — |

### `GetLastSessionRequest`

- **Fichier C#** : `DataPb/GetLastSessionRequest.cs`
- **Descripteur** : `data_server_pb.proto` (package `data_pb`) — apparié par tags
- **Usage client** : envoyé par le client (`*ServerConsumer`)
- **Champs** : 1

| # | Champ C# | Nom proto | Type proto | Type C# | Label | oneof |
|---:|---|---|---|---|---|---|
| 1 | `PlayerHandle` | `player_handle` | `common_pb.PlayerHandle` | `PlayerHandle` | singulier | — |

### `GetLastSessionResponse`

- **Fichier C#** : `DataPb/GetLastSessionResponse.cs`
- **Descripteur** : `data_server_pb.proto` (package `data_pb`) — apparié par tags
- **Usage client** : reçu par le client (`*ClientConsumer`)
- **Champs** : 1

| # | Champ C# | Nom proto | Type proto | Type C# | Label | oneof |
|---:|---|---|---|---|---|---|
| 1 | `ServiceHandle` | `service_handle` | `common_pb.ServiceHandle` | `ServiceHandle` | singulier | — |

### `GetPlayerRatingRequest`

- **Fichier C#** : `DataPb/GetPlayerRatingRequest.cs`
- **Descripteur** : `data_server_pb.proto` (package `data_pb`) — apparié par tags
- **Usage client** : envoyé par le client (`*ServerConsumer`)
- **Champs** : 2

| # | Champ C# | Nom proto | Type proto | Type C# | Label | oneof |
|---:|---|---|---|---|---|---|
| 1 | `PlayerHandle` | `player_handle` | `common_pb.PlayerHandle` | `PlayerHandle` | singulier | — |
| 2 | `GameMode` | `game_mode` | `common_pb.GameMode` | `GameMode` | singulier | — |

### `GetPlayerRatingResponse`

- **Fichier C#** : `DataPb/GetPlayerRatingResponse.cs`
- **Descripteur** : `data_server_pb.proto` (package `data_pb`) — apparié par tags
- **Usage client** : reçu par le client (`*ClientConsumer`)
- **Champs** : 4

| # | Champ C# | Nom proto | Type proto | Type C# | Label | oneof |
|---:|---|---|---|---|---|---|
| 1 | `PlayerHandle` | `player_handle` | `common_pb.PlayerHandle` | `PlayerHandle` | singulier | — |
| 2 | `Rating` | `rating` | `common_pb.MatchmakingRating` | `MatchmakingRating` | singulier | — |
| 3 | `FeatureFlags` | `feature_flags` | `uint64` | `ulong` | singulier | — |
| 4 | `AiDifficultyLevel` | `ai_difficulty_level` | `int32` | `int` | singulier | — |

### `GetProgressionRequest`

- **Fichier C#** : `DataPb/GetProgressionRequest.cs`
- **Descripteur** : `data_server_pb.proto` (package `data_pb`) — apparié par tags
- **Usage client** : envoyé par le client (`*ServerConsumer`)
- **Champs** : 1

| # | Champ C# | Nom proto | Type proto | Type C# | Label | oneof |
|---:|---|---|---|---|---|---|
| 1 | `PlayerHandle` | `player_handle` | `common_pb.PlayerHandle` | `PlayerHandle` | singulier | — |

### `GetProgressionResponse`

- **Fichier C#** : `DataPb/GetProgressionResponse.cs`
- **Descripteur** : `data_server_pb.proto` (package `data_pb`) — apparié par tags
- **Usage client** : reçu par le client (`*ClientConsumer`)
- **Champs** : 2

| # | Champ C# | Nom proto | Type proto | Type C# | Label | oneof |
|---:|---|---|---|---|---|---|
| 1 | `PlayerHandle` | `player_handle` | `common_pb.PlayerHandle` | `PlayerHandle` | singulier | — |
| 2 | `Progression` | `progression` | `common_pb.PlayerProgression` | `PlayerProgression` | singulier | — |

### `PlayerSocialLinks`

- **Fichier C#** : `DataPb/PlayerSocialLinks.cs`
- **Descripteur** : `data_server_pb.proto` (package `data_pb`) — apparié par tags
- **Usage client** : interne / hors enveloppe consumer
- **Champs** : 1

| # | Champ C# | Nom proto | Type proto | Type C# | Label | oneof |
|---:|---|---|---|---|---|---|
| 1 | `AccountSocialLinks` | `account_social_links` | `common_pb.AccountSocialLinkData` | `RepeatedField<AccountSocialLinkData>` | répété | — |

### `ProfileFromSteamRequest`

- **Fichier C#** : `DataPb/ProfileFromSteamRequest.cs`
- **Descripteur** : `data_server_pb.proto` (package `data_pb`) — apparié par tags
- **Usage client** : envoyé par le client (`*ServerConsumer`)
- **Champs** : 1

| # | Champ C# | Nom proto | Type proto | Type C# | Label | oneof |
|---:|---|---|---|---|---|---|
| 1 | `PlayerHandle` | `player_handle` | `common_pb.PlayerHandle` | `PlayerHandle` | singulier | — |

### `ProfileRequest`

- **Fichier C#** : `DataPb/ProfileRequest.cs`
- **Descripteur** : `data_server_pb.proto` (package `data_pb`) — apparié par tags
- **Usage client** : envoyé par le client (`*ServerConsumer`)
- **Champs** : 1

| # | Champ C# | Nom proto | Type proto | Type C# | Label | oneof |
|---:|---|---|---|---|---|---|
| 1 | `PlayerHandle` | `player_handle` | `common_pb.PlayerHandle` | `PlayerHandle` | singulier | — |

### `ProfileResponse`

- **Fichier C#** : `DataPb/ProfileResponse.cs`
- **Descripteur** : `data_server_pb.proto` (package `data_pb`) — apparié par tags
- **Usage client** : reçu par le client (`*ClientConsumer`)
- **Champs** : 1

| # | Champ C# | Nom proto | Type proto | Type C# | Label | oneof |
|---:|---|---|---|---|---|---|
| 1 | `ProfileData` | `profile_data` | `common_pb.ProfileData` | `ProfileData` | singulier | — |

### `SaveAccountFeatureFlagsRequest`

- **Fichier C#** : `DataPb/SaveAccountFeatureFlagsRequest.cs`
- **Descripteur** : `data_server_pb.proto` (package `data_pb`) — apparié par tags
- **Usage client** : envoyé par le client (`*ServerConsumer`)
- **Champs** : 2

| # | Champ C# | Nom proto | Type proto | Type C# | Label | oneof |
|---:|---|---|---|---|---|---|
| 1 | `PlayerHandle` | `player_handle` | `common_pb.PlayerHandle` | `PlayerHandle` | singulier | — |
| 2 | `FeatureFlags` | `feature_flags` | `uint64` | `ulong` | singulier | — |

### `SaveAccountFeatureFlagsResponse`

- **Fichier C#** : `DataPb/SaveAccountFeatureFlagsResponse.cs`
- **Descripteur** : `data_server_pb.proto` (package `data_pb`) — apparié par tags
- **Usage client** : reçu par le client (`*ClientConsumer`)
- **Champs** : 0

Message sans champ : marqueur de notification ou de réponse.

### `SaveDeckRequest`

- **Fichier C#** : `DataPb/SaveDeckRequest.cs`
- **Descripteur** : `data_server_pb.proto` (package `data_pb`) — apparié par tags
- **Usage client** : envoyé par le client (`*ServerConsumer`)
- **Champs** : 3

| # | Champ C# | Nom proto | Type proto | Type C# | Label | oneof |
|---:|---|---|---|---|---|---|
| 1 | `Deck` | `deck` | `common_pb.Deck` | `Deck` | singulier | — |
| 2 | `DeckIndex` | `deck_index` | `uint32` | `uint` | singulier | — |
| 3 | `PlayerHandle` | `player_handle` | `common_pb.PlayerHandle` | `PlayerHandle` | singulier | — |

### `SaveDeckResponse`

- **Fichier C#** : `DataPb/SaveDeckResponse.cs`
- **Descripteur** : `data_server_pb.proto` (package `data_pb`) — apparié par tags
- **Usage client** : reçu par le client (`*ClientConsumer`)
- **Champs** : 1

| # | Champ C# | Nom proto | Type proto | Type C# | Label | oneof |
|---:|---|---|---|---|---|---|
| 1 | `SaveSuccessful` | `save_successful` | `bool` | `bool` | singulier | — |

### `SaveDecksRequest`

- **Fichier C#** : `DataPb/SaveDecksRequest.cs`
- **Descripteur** : `data_server_pb.proto` (package `data_pb`) — apparié par tags
- **Usage client** : envoyé par le client (`*ServerConsumer`)
- **Champs** : 3

| # | Champ C# | Nom proto | Type proto | Type C# | Label | oneof |
|---:|---|---|---|---|---|---|
| 1 | `SelectedDeck` | `selected_deck` | `common_pb.Deck` | `Deck` | singulier | — |
| 2 | `Decks` | `decks` | `common_pb.Deck` | `RepeatedField<Deck>` | répété | — |
| 3 | `PlayerHandle` | `player_handle` | `common_pb.PlayerHandle` | `PlayerHandle` | singulier | — |

### `SaveDecksResponse`

- **Fichier C#** : `DataPb/SaveDecksResponse.cs`
- **Descripteur** : `data_server_pb.proto` (package `data_pb`) — apparié par tags
- **Usage client** : reçu par le client (`*ClientConsumer`)
- **Champs** : 1

| # | Champ C# | Nom proto | Type proto | Type C# | Label | oneof |
|---:|---|---|---|---|---|---|
| 1 | `SaveSuccessful` | `save_successful` | `bool` | `bool` | singulier | — |

### `SaveProgressionRequest`

- **Fichier C#** : `DataPb/SaveProgressionRequest.cs`
- **Descripteur** : `data_server_pb.proto` (package `data_pb`) — apparié par tags
- **Usage client** : envoyé par le client (`*ServerConsumer`)
- **Champs** : 3

| # | Champ C# | Nom proto | Type proto | Type C# | Label | oneof |
|---:|---|---|---|---|---|---|
| 1 | `PlayerHandle` | `player_handle` | `common_pb.PlayerHandle` | `PlayerHandle` | singulier | — |
| 2 | `Progression` | `progression` | `common_pb.PlayerProgression` | `PlayerProgression` | singulier | — |
| 3 | `RecentGameHistory` | `recent_game_history` | `common_pb.RecentGameHistory` | `RecentGameHistory` | singulier | — |

### `SaveProgressionResponse`

- **Fichier C#** : `DataPb/SaveProgressionResponse.cs`
- **Descripteur** : `data_server_pb.proto` (package `data_pb`) — apparié par tags
- **Usage client** : reçu par le client (`*ClientConsumer`)
- **Champs** : 0

Message sans champ : marqueur de notification ou de réponse.

### `SaveRatingRequest`

- **Fichier C#** : `DataPb/SaveRatingRequest.cs`
- **Descripteur** : `data_server_pb.proto` (package `data_pb`) — apparié par tags
- **Usage client** : envoyé par le client (`*ServerConsumer`)
- **Champs** : 3

| # | Champ C# | Nom proto | Type proto | Type C# | Label | oneof |
|---:|---|---|---|---|---|---|
| 1 | `PlayerHandle` | `player_handle` | `common_pb.PlayerHandle` | `PlayerHandle` | singulier | — |
| 2 | `Rating` | `rating` | `common_pb.MatchmakingRating` | `MatchmakingRating` | singulier | — |
| 3 | `AiDifficultyLevel` | `ai_difficulty_level` | `int32` | `int` | singulier | — |

### `SaveRatingResponse`

- **Fichier C#** : `DataPb/SaveRatingResponse.cs`
- **Descripteur** : `data_server_pb.proto` (package `data_pb`) — apparié par tags
- **Usage client** : reçu par le client (`*ClientConsumer`)
- **Champs** : 0

Message sans champ : marqueur de notification ou de réponse.

### `SaveSelectedDeckRequest`

- **Fichier C#** : `DataPb/SaveSelectedDeckRequest.cs`
- **Descripteur** : `data_server_pb.proto` (package `data_pb`) — apparié par tags
- **Usage client** : envoyé par le client (`*ServerConsumer`)
- **Champs** : 2

| # | Champ C# | Nom proto | Type proto | Type C# | Label | oneof |
|---:|---|---|---|---|---|---|
| 1 | `Deck` | `deck` | `common_pb.Deck` | `Deck` | singulier | — |
| 2 | `PlayerHandle` | `player_handle` | `common_pb.PlayerHandle` | `PlayerHandle` | singulier | — |

### `StartSessionRequest`

- **Fichier C#** : `DataPb/StartSessionRequest.cs`
- **Descripteur** : `data_server_pb.proto` (package `data_pb`) — apparié par tags
- **Usage client** : envoyé par le client (`*ServerConsumer`)
- **Champs** : 6

| # | Champ C# | Nom proto | Type proto | Type C# | Label | oneof |
|---:|---|---|---|---|---|---|
| 1 | `PlayerHandle` | `player_handle` | `common_pb.PlayerHandleWithName` | `PlayerHandleWithName` | singulier | — |
| 2 | `Region` | `region` | `common_pb.Region` | `Region` | singulier | — |
| 3 | `Country` | `country` | `common_pb.Country` | `Country` | singulier | — |
| 4 | `Build` | `build` | `common_pb.VersionBuild` | `VersionBuild` | singulier | — |
| 5 | `ServiceHandle` | `service_handle` | `common_pb.ServiceHandle` | `ServiceHandle` | singulier | — |
| 6 | `DevLoginData` | `dev_login_data` | `common_pb.DevLoginData` | `DevLoginData` | singulier | — |

### `StartSessionResponse`

- **Fichier C#** : `DataPb/StartSessionResponse.cs`
- **Descripteur** : `data_server_pb.proto` (package `data_pb`) — apparié par tags
- **Usage client** : reçu par le client (`*ClientConsumer`)
- **Champs** : 3

| # | Champ C# | Nom proto | Type proto | Type C# | Label | oneof |
|---:|---|---|---|---|---|---|
| 1 | `ProfileData` | `profile_data` | `common_pb.ProfileData` | `ProfileData` | singulier | — |
| 2 | `LoginError` | `login_error` | `data_pb.LoginError` | `LoginError` | singulier | — |
| 3 | `AccountCreated` | `account_created` | `bool` | `bool` | singulier | — |

### `SteamIdBlockRequest`

- **Fichier C#** : `DataPb/SteamIdBlockRequest.cs`
- **Descripteur** : `data_server_pb.proto` (package `data_pb`) — apparié par tags
- **Usage client** : envoyé par le client (`*ServerConsumer`)
- **Champs** : 2

| # | Champ C# | Nom proto | Type proto | Type C# | Label | oneof |
|---:|---|---|---|---|---|---|
| 1 | `AppId` | `app_id` | `string` | `string` | singulier | — |
| 2 | `BlockSize` | `block_size` | `uint64` | `ulong` | singulier | — |

### `SteamIdBlockResponse`

- **Fichier C#** : `DataPb/SteamIdBlockResponse.cs`
- **Descripteur** : `data_server_pb.proto` (package `data_pb`) — apparié par tags
- **Usage client** : reçu par le client (`*ClientConsumer`)
- **Champs** : 2

| # | Champ C# | Nom proto | Type proto | Type C# | Label | oneof |
|---:|---|---|---|---|---|---|
| 1 | `BlockStart` | `block_start` | `uint64` | `ulong` | singulier | — |
| 2 | `BlockEnd` | `block_end` | `uint64` | `ulong` | singulier | — |

### `UpdateAccountSocialLinkDataRequest`

- **Fichier C#** : `DataPb/UpdateAccountSocialLinkDataRequest.cs`
- **Descripteur** : `data_server_pb.proto` (package `data_pb`) — apparié par tags
- **Usage client** : envoyé par le client (`*ServerConsumer`)
- **Champs** : 2

| # | Champ C# | Nom proto | Type proto | Type C# | Label | oneof |
|---:|---|---|---|---|---|---|
| 1 | `PlayerHandle` | `player_handle` | `common_pb.PlayerHandle` | `PlayerHandle` | singulier | — |
| 2 | `UpdatedAccountSocialLinks` | `updated_account_social_links` | `common_pb.AccountSocialLinkData` | `RepeatedField<AccountSocialLinkData>` | répété | — |

### `UpdateAccountSocialLinkDataResponse`

- **Fichier C#** : `DataPb/UpdateAccountSocialLinkDataResponse.cs`
- **Descripteur** : `data_server_pb.proto` (package `data_pb`) — apparié par tags
- **Usage client** : reçu par le client (`*ClientConsumer`)
- **Champs** : 0

Message sans champ : marqueur de notification ou de réponse.

### `UpdateLastGameConnectionInfoRequest`

- **Fichier C#** : `DataPb/UpdateLastGameConnectionInfoRequest.cs`
- **Descripteur** : `data_server_pb.proto` (package `data_pb`) — apparié par tags
- **Usage client** : envoyé par le client (`*ServerConsumer`)
- **Champs** : 2

| # | Champ C# | Nom proto | Type proto | Type C# | Label | oneof |
|---:|---|---|---|---|---|---|
| 1 | `PlayerHandle` | `player_handle` | `common_pb.PlayerHandle` | `PlayerHandle` | singulier | — |
| 2 | `GameConnectionInfo` | `game_connection_info` | `common_pb.GameConnectionInfo` | `GameConnectionInfo` | singulier | — |

### `UpdateLastGameConnectionInfoResponse`

- **Fichier C#** : `DataPb/UpdateLastGameConnectionInfoResponse.cs`
- **Descripteur** : `data_server_pb.proto` (package `data_pb`) — apparié par tags
- **Usage client** : reçu par le client (`*ClientConsumer`)
- **Champs** : 0

Message sans champ : marqueur de notification ou de réponse.

## Énumérations

### `LoginError`

- **Fichier C#** : `LoginError.cs`
- **Descripteur** : `data_server_pb.proto`
- **Valeurs** : 5

| Nombre | Valeur C# | Libellé proto |
|---:|---|---|
| 0 | `ErrorOk` | `ERROR_OK` |
| 1 | `ErrorGeneral` | `ERROR_GENERAL` |
| 2 | `ErrorBackoff` | `ERROR_BACKOFF` |
| 3 | `ErrorNotFound` | `ERROR_NOT_FOUND` |
| 4 | `ErrorCreationFailure` | `ERROR_CREATION_FAILURE` |

## Énumérations `oneof`

### `DataClientMessagesOneofCase`

- **Fichier C#** : `DataClientConsumer.cs`
- **Message** : `DataClientConsumer`
- **Cas** : 23

| Nombre | Cas |
|---:|---|
| 10 | `CheckDataResponse` |
| 11 | `ProfileResponse` |
| 12 | `GetLastSessionResponse` |
| 13 | `SaveDecksResponse` |
| 15 | `SaveDeckResponse` |
| 16 | `GetPlayerRatingResponse` |
| 17 | `SaveRatingResponse` |
| 18 | `GetProgressionResponse` |
| 19 | `SaveProgressionResponse` |
| 20 | `SteamIdBlockResponse` |
| 22 | `StartSessionResponse` |
| 23 | `GetAccountFeatureFlagsResponse` |
| 24 | `SaveAccountFeatureFlagsResponse` |
| 25 | `GetEndOfGameRateMatchDependenciesResponse` |
| 26 | `UpdateLastGameConnInfoResponse` |
| 27 | `SaveCosmeticLoadoutResponse` |
| 28 | `ClearLastGameConnInfoResponse` |
| 29 | `SteamWipeAccountRequest` |
| 30 | `LockProgressionResponse` |
| 31 | `GetEndOfGameProgressionDependenciesResponse` |
| 32 | `GetAccountSocialLinkDataResponse` |
| 33 | `UpdateAccountSocialLinkDataResponse` |
| 34 | `SaveAccountSurveysCompletedResponse` |

### `DataServerMessagesOneofCase`

- **Fichier C#** : `DataServerConsumer.cs`
- **Message** : `DataServerConsumer`
- **Cas** : 28

| Nombre | Cas |
|---:|---|
| 10 | `CheckDataRequest` |
| 11 | `ProfileFromSteamRequest` |
| 12 | `ProfileRequest` |
| 13 | `GetLastSessionRequest` |
| 14 | `SaveDecksRequest` |
| 16 | `SaveDeckRequest` |
| 17 | `SaveSelectedDeckRequest` |
| 18 | `GetPlayerRatingRequest` |
| 19 | `SaveRatingRequest` |
| 20 | `GetProgressionRequest` |
| 21 | `SaveProgressionRequest` |
| 22 | `SteamIdBlockRequest` |
| 23 | `StartSessionRequest` |
| 24 | `EndSessionNotification` |
| 25 | `GetAccountFeatureFlagsRequest` |
| 26 | `SaveAccountFeatureFlagsRequest` |
| 27 | `GetEndOfGameRateMatchDependenciesRequest` |
| 28 | `UpdateLastGameConnInfoRequest` |
| 29 | `SaveCosmeticLoadoutRequest` |
| 30 | `ClearLastGameConnInfoRequest` |
| 31 | `SteamWipeAccountResponse` |
| 32 | `LockProgressionRequest` |
| 33 | `UnlockProgressionNotification` |
| 34 | `GetEndOfGameProgressionDependenciesRequest` |
| 35 | `UnlockSocialAccountLinkNotification` |
| 36 | `GetAccountSocialLinkDataRequest` |
| 37 | `UpdateAccountSocialLinkDataRequest` |
| 38 | `SaveAccountSurveysCompletedRequest` |

## Services

Chaque RPC est en flux duplex (`stream` en entrée et en sortie) : le client ouvre un seul flux par service.

### `DataService`

- **Fichier C#** : `DataService.cs`
- **Descripteur** : `data_server_pb.proto`

| RPC | Entrée | Sortie |
|---|---|---|
| `DataConnection` | `DataServerConsumer` | `DataClientConsumer` |

## Infrastructure gRPC

Classes générées par `grpc_csharp_plugin` : elles ne transportent pas de données mais portent le contrat (descripteur, base de service, cache de messages).

| Type | Genre | Fichier C# |
|---|---|---|
| `DataServerPbReflection` | reflection | `DataServerPbReflection.cs` |
| `DataServiceBase` | service base | `DataService.cs` |
| `DataServiceClient` | service client | `DataService.cs` |
| `__Helper_MessageCache` | cache de messages | `DataService.cs` |

## Inventaire des types

| Type | Genre | Éléments |
|---|---|---:|
| `__Helper_MessageCache` | cache de messages | 0 |
| `LoginError` | enum | 5 |
| `DataClientMessagesOneofCase` | enum oneof | 23 |
| `DataServerMessagesOneofCase` | enum oneof | 28 |
| `CheckDataRequest` | message | 1 |
| `CheckDataResponse` | message | 1 |
| `ClearLastGameConnectionInfoRequest` | message | 2 |
| `ClearLastGameConnectionInfoResponse` | message | 1 |
| `DataClientConsumer` | message | 25 |
| `DataConfig` | message | 4 |
| `DataServerConsumer` | message | 31 |
| `EndSessionNotification` | message | 1 |
| `GetAccountFeatureFlagsRequest` | message | 1 |
| `GetAccountFeatureFlagsResponse` | message | 2 |
| `GetAccountSocialLinkDataRequest` | message | 1 |
| `GetAccountSocialLinkDataResponse` | message | 1 |
| `GetEndOfGameProgressionDependenciesRequest` | message | 1 |
| `GetEndOfGameProgressionDependenciesResponse` | message | 4 |
| `GetEndOfGameRateMatchDependenciesRequest` | message | 2 |
| `GetEndOfGameRateMatchDependenciesResponse` | message | 4 |
| `GetLastSessionRequest` | message | 1 |
| `GetLastSessionResponse` | message | 1 |
| `GetPlayerRatingRequest` | message | 2 |
| `GetPlayerRatingResponse` | message | 4 |
| `GetProgressionRequest` | message | 1 |
| `GetProgressionResponse` | message | 2 |
| `PlayerSocialLinks` | message | 1 |
| `ProfileFromSteamRequest` | message | 1 |
| `ProfileRequest` | message | 1 |
| `ProfileResponse` | message | 1 |
| `SaveAccountFeatureFlagsRequest` | message | 2 |
| `SaveAccountFeatureFlagsResponse` | message | 0 |
| `SaveDeckRequest` | message | 3 |
| `SaveDeckResponse` | message | 1 |
| `SaveDecksRequest` | message | 3 |
| `SaveDecksResponse` | message | 1 |
| `SaveProgressionRequest` | message | 3 |
| `SaveProgressionResponse` | message | 0 |
| `SaveRatingRequest` | message | 3 |
| `SaveRatingResponse` | message | 0 |
| `SaveSelectedDeckRequest` | message | 2 |
| `StartSessionRequest` | message | 6 |
| `StartSessionResponse` | message | 3 |
| `SteamIdBlockRequest` | message | 2 |
| `SteamIdBlockResponse` | message | 2 |
| `UpdateAccountSocialLinkDataRequest` | message | 2 |
| `UpdateAccountSocialLinkDataResponse` | message | 0 |
| `UpdateLastGameConnectionInfoRequest` | message | 2 |
| `UpdateLastGameConnectionInfoResponse` | message | 0 |
| `DataServerPbReflection` | reflection | 0 |
| `DataService` | service | 1 |
| `DataServiceBase` | service base | 0 |
| `DataServiceClient` | service client | 0 |
