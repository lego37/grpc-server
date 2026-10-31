# Annexe — namespace `ExternalPb`

Généré le 2026-10-31 depuis l'inventaire C#. **Ne pas éditer.**

- Messages : **21**
- Énumérations : **0**

## Messages

### `ABetterChoiceGetUserExperimentsRequest`

- **Fichier C#** : `ExternalPb/ABetterChoiceGetUserExperimentsRequest.cs`
- **Descripteur** : `external_server_pb.proto` (package `external_pb`) — apparié par tags
- **Champs** : 1

| # | Champ C# | Nom proto | Type proto | Type C# | Label | oneof |
|---:|---|---|---|---|---|---|
| 1 | `PlayerHandle` | `player_handle` | `common_pb.PlayerHandle` | `PlayerHandle` | singulier | — |

### `ABetterChoiceGetUserExperimentsResponse`

- **Fichier C#** : `ExternalPb/ABetterChoiceGetUserExperimentsResponse.cs`
- **Descripteur** : `external_server_pb.proto` (package `external_pb`) — apparié par tags
- **Champs** : 1

| # | Champ C# | Nom proto | Type proto | Type C# | Label | oneof |
|---:|---|---|---|---|---|---|
| 1 | `Experiments` | `experiments` | `common_pb.ABetterChoiceExperiment` | `RepeatedField<ABetterChoiceExperiment>` | répété | — |

### `DebugCommandRequest`

- **Fichier C#** : `ExternalPb/DebugCommandRequest.cs`
- **Descripteur** : `external_debug_server_pb.proto` (package `external_pb`) — apparié par tags
- **Champs** : 1

| # | Champ C# | Nom proto | Type proto | Type C# | Label | oneof |
|---:|---|---|---|---|---|---|
| 10 | `ResetFulfilledTwitchDrops` | `reset_fulfilled_twitch_drops` | `common_pb.DebugResetFulfilledTwitchDropsCommand` | `DebugResetFulfilledTwitchDropsCommand` | singulier | debug_command |

### `DebugCommandResponse`

- **Fichier C#** : `ExternalPb/DebugCommandResponse.cs`
- **Descripteur** : `external_debug_server_pb.proto` (package `external_pb`) — apparié par tags
- **Champs** : 0

Message sans champ : marqueur de notification ou de réponse.

### `ExternalClientConsumer`

- **Fichier C#** : `ExternalPb/ExternalClientConsumer.cs`
- **Descripteur** : `external_server_pb.proto` (package `external_pb`) — apparié par tags
- **Champs** : 15

| # | Champ C# | Nom proto | Type proto | Type C# | Label | oneof |
|---:|---|---|---|---|---|---|
| 1 | `MessageContext` | `message_context` | `common_pb.MessageContext` | `MessageContext` | singulier | external_client_messages |
| 2 | `Error` | `error` | `common_pb.Error` | `Error` | singulier | external_client_messages |
| 10 | `SteamAuthenticationResponse` | `steam_authentication_response` | `external_pb.SteamAuthenticationResponse` | `SteamAuthenticationResponse` | singulier | external_client_messages |
| 11 | `SteamAddItemsResponse` | `steam_add_items_response` | `external_pb.SteamAddItemsResponse` | `SteamAddItemsResponse` | singulier | external_client_messages |
| 12 | `SteamGetUserInfoResponse` | `steam_get_user_info_response` | `external_pb.SteamGetUserInfoResponse` | `SteamGetUserInfoResponse` | singulier | external_client_messages |
| 13 | `SteamGetInventoryResponse` | `steam_get_inventory_response` | `external_pb.SteamGetInventoryResponse` | `SteamGetInventoryResponse` | singulier | external_client_messages |
| 14 | `SteamWipeAccountResponse` | `steam_wipe_account_response` | `external_pb.SteamWipeAccountResponse` | `SteamWipeAccountResponse` | singulier | external_client_messages |
| 15 | `ABetterChoiceGetUserExperimentsResponse` | `a_better_choice_get_user_experiments_response` | `external_pb.ABetterChoiceGetUserExperimentsResponse` | `ABetterChoiceGetUserExperimentsResponse` | singulier | external_client_messages |
| 16 | `ValidateJudgeLoginResponse` | `validate_judge_login_response` | `common_pb.ValidateJudgeLoginResponse` | `ValidateJudgeLoginResponse` | singulier | external_client_messages |
| 17 | `JudgeTimingResponse` | `judge_timing_response` | `common_pb.JudgeTimingResponse` | `JudgeTimingResponse` | singulier | external_client_messages |
| 18 | `JudgePayResponse` | `judge_pay_response` | `common_pb.JudgePayResponse` | `JudgePayResponse` | singulier | external_client_messages |
| 19 | `GetSocialLinkRewardsResponse` | `get_social_link_rewards_response` | `common_pb.GetSocialLinkRewardsResponse` | `GetSocialLinkRewardsResponse` | singulier | external_client_messages |
| 20 | `MarkSocialLinkDropsHandledResponse` | `mark_social_link_drops_handled_response` | `external_pb.MarkSocialLinkDropsHandledResponse` | `MarkSocialLinkDropsHandledResponse` | singulier | external_client_messages |
| 21 | `DebugCommandResponse` | `debug_command_response` | `external_pb.DebugCommandResponse` | `DebugCommandResponse` | singulier | external_client_messages |
| 22 | `MurGetSurveyStatusResponse` | `mur_get_survey_status_response` | `external_pb.MURGetSurveyStatusResponse` | `MURGetSurveyStatusResponse` | singulier | external_client_messages |

### `ExternalServerConsumer`

- **Fichier C#** : `ExternalPb/ExternalServerConsumer.cs`
- **Descripteur** : `external_server_pb.proto` (package `external_pb`) — apparié par tags
- **Champs** : 15

| # | Champ C# | Nom proto | Type proto | Type C# | Label | oneof |
|---:|---|---|---|---|---|---|
| 1 | `MessageContext` | `message_context` | `common_pb.MessageContext` | `MessageContext` | singulier | external_server_messages |
| 10 | `SteamAuthenticationRequest` | `steam_authentication_request` | `external_pb.SteamAuthenticationRequest` | `SteamAuthenticationRequest` | singulier | external_server_messages |
| 11 | `SteamAddItemsRequest` | `steam_add_items_request` | `external_pb.SteamAddItemsRequest` | `SteamAddItemsRequest` | singulier | external_server_messages |
| 12 | `SteamGetUserInfoRequest` | `steam_get_user_info_request` | `external_pb.SteamGetUserInfoRequest` | `SteamGetUserInfoRequest` | singulier | external_server_messages |
| 13 | `SteamGetInventoryRequest` | `steam_get_inventory_request` | `external_pb.SteamGetInventoryRequest` | `SteamGetInventoryRequest` | singulier | external_server_messages |
| 14 | `SteamWipeAccountRequest` | `steam_wipe_account_request` | `external_pb.SteamWipeAccountRequest` | `SteamWipeAccountRequest` | singulier | external_server_messages |
| 15 | `ABetterChoiceGetUserExperimentsRequest` | `a_better_choice_get_user_experiments_request` | `external_pb.ABetterChoiceGetUserExperimentsRequest` | `ABetterChoiceGetUserExperimentsRequest` | singulier | external_server_messages |
| 16 | `ValidateJudgeLoginRequest` | `validate_judge_login_request` | `common_pb.ValidateJudgeLoginRequest` | `ValidateJudgeLoginRequest` | singulier | external_server_messages |
| 17 | `JudgeTimingRequest` | `judge_timing_request` | `external_pb.JudgeTimingRequest` | `JudgeTimingRequest` | singulier | external_server_messages |
| 18 | `JudgePayRequest` | `judge_pay_request` | `common_pb.JudgePayRequest` | `JudgePayRequest` | singulier | external_server_messages |
| 19 | `ReportPayNotification` | `report_pay_notification` | `common_pb.ReportPayNotification` | `ReportPayNotification` | singulier | external_server_messages |
| 20 | `GetSocialLinkRewardsRequest` | `get_social_link_rewards_request` | `common_pb.GetSocialLinkRewardsRequest` | `GetSocialLinkRewardsRequest` | singulier | external_server_messages |
| 21 | `MarkSocialLinkDropsHandledRequest` | `mark_social_link_drops_handled_request` | `external_pb.MarkSocialLinkDropsHandledRequest` | `MarkSocialLinkDropsHandledRequest` | singulier | external_server_messages |
| 22 | `DebugCommandRequest` | `debug_command_request` | `external_pb.DebugCommandRequest` | `DebugCommandRequest` | singulier | external_server_messages |
| 23 | `MurGetSurveyStatusRequest` | `mur_get_survey_status_request` | `external_pb.MURGetSurveyStatusRequest` | `MURGetSurveyStatusRequest` | singulier | external_server_messages |

### `JudgeTimingRequest`

- **Fichier C#** : `ExternalPb/JudgeTimingRequest.cs`
- **Descripteur** : `external_server_pb.proto` (package `external_pb`) — apparié par tags
- **Champs** : 3

| # | Champ C# | Nom proto | Type proto | Type C# | Label | oneof |
|---:|---|---|---|---|---|---|
| 1 | `PlayerHandle` | `player_handle` | `common_pb.PlayerHandle` | `PlayerHandle` | singulier | — |
| 2 | `DurationSeconds` | `duration_seconds` | `int32` | `int` | singulier | — |
| 3 | `FactType` | `fact_type` | `common_pb.AIS_FactType` | `AIS_FactType` | singulier | — |

### `MarkSocialLinkDropsHandledRequest`

- **Fichier C#** : `ExternalPb/MarkSocialLinkDropsHandledRequest.cs`
- **Descripteur** : `external_server_pb.proto` (package `external_pb`) — apparié par tags
- **Champs** : 2

| # | Champ C# | Nom proto | Type proto | Type C# | Label | oneof |
|---:|---|---|---|---|---|---|
| 1 | `PlayerHandle` | `player_handle` | `common_pb.PlayerHandle` | `PlayerHandle` | singulier | — |
| 2 | `HandledDrops` | `handled_drops` | `common_pb.HandledDrops` | `RepeatedField<HandledDrops>` | répété | — |

### `MarkSocialLinkDropsHandledResponse`

- **Fichier C#** : `ExternalPb/MarkSocialLinkDropsHandledResponse.cs`
- **Descripteur** : `external_server_pb.proto` (package `external_pb`) — apparié par tags
- **Champs** : 0

Message sans champ : marqueur de notification ou de réponse.

### `MURGetSurveyStatusRequest`

- **Fichier C#** : `ExternalPb/MURGetSurveyStatusRequest.cs`
- **Descripteur** : `external_server_pb.proto` (package `external_pb`) — apparié par tags
- **Champs** : 2

| # | Champ C# | Nom proto | Type proto | Type C# | Label | oneof |
|---:|---|---|---|---|---|---|
| 1 | `PlayerHandle` | `player_handle` | `common_pb.PlayerHandle` | `PlayerHandle` | singulier | — |
| 2 | `SurveyId` | `survey_id` | `string` | `string` | singulier | — |

### `MURGetSurveyStatusResponse`

- **Fichier C#** : `ExternalPb/MURGetSurveyStatusResponse.cs`
- **Descripteur** : `external_server_pb.proto` (package `external_pb`) — apparié par tags
- **Champs** : 2

| # | Champ C# | Nom proto | Type proto | Type C# | Label | oneof |
|---:|---|---|---|---|---|---|
| 1 | `SurveyComplete` | `survey_complete` | `bool` | `bool` | singulier | — |
| 2 | `UnixTimeSeconds` | `unix_time_seconds` | `int64` | `long` | singulier | — |

### `SteamAddItemsRequest`

- **Fichier C#** : `ExternalPb/SteamAddItemsRequest.cs`
- **Descripteur** : `external_server_pb.proto` (package `external_pb`) — apparié par tags
- **Champs** : 3

| # | Champ C# | Nom proto | Type proto | Type C# | Label | oneof |
|---:|---|---|---|---|---|---|
| 1 | `PlayerHandle` | `player_handle` | `common_pb.PlayerHandle` | `PlayerHandle` | singulier | — |
| 2 | `Entitlements` | `entitlements` | `common_pb.RewardItemEntitlementList` | `RewardItemEntitlementList` | singulier | — |
| 3 | `SteamRequestId` | `steam_request_id` | `uint64` | `ulong` | singulier | — |

### `SteamAddItemsResponse`

- **Fichier C#** : `ExternalPb/SteamAddItemsResponse.cs`
- **Descripteur** : `external_server_pb.proto` (package `external_pb`) — apparié par tags
- **Champs** : 0

Message sans champ : marqueur de notification ou de réponse.

### `SteamAuthenticationRequest`

- **Fichier C#** : `ExternalPb/SteamAuthenticationRequest.cs`
- **Descripteur** : `external_server_pb.proto` (package `external_pb`) — apparié par tags
- **Champs** : 2

| # | Champ C# | Nom proto | Type proto | Type C# | Label | oneof |
|---:|---|---|---|---|---|---|
| 1 | `SteamLoginRequestData` | `steam_login_request_data` | `common_pb.SteamLoginRequestData` | `SteamLoginRequestData` | singulier | — |
| 2 | `RequireJudgeLogin` | `require_judge_login` | `bool` | `bool` | singulier | — |

### `SteamAuthenticationResponse`

- **Fichier C#** : `ExternalPb/SteamAuthenticationResponse.cs`
- **Descripteur** : `external_server_pb.proto` (package `external_pb`) — apparié par tags
- **Champs** : 1

| # | Champ C# | Nom proto | Type proto | Type C# | Label | oneof |
|---:|---|---|---|---|---|---|
| 1 | `SteamLoginResponseData` | `steam_login_response_data` | `common_pb.SteamLoginResponseData` | `SteamLoginResponseData` | singulier | — |

### `SteamGetInventoryRequest`

- **Fichier C#** : `ExternalPb/SteamGetInventoryRequest.cs`
- **Descripteur** : `external_server_pb.proto` (package `external_pb`) — apparié par tags
- **Champs** : 1

| # | Champ C# | Nom proto | Type proto | Type C# | Label | oneof |
|---:|---|---|---|---|---|---|
| 1 | `PlayerHandle` | `player_handle` | `common_pb.PlayerHandle` | `PlayerHandle` | singulier | — |

### `SteamGetInventoryResponse`

- **Fichier C#** : `ExternalPb/SteamGetInventoryResponse.cs`
- **Descripteur** : `external_server_pb.proto` (package `external_pb`) — apparié par tags
- **Champs** : 1

| # | Champ C# | Nom proto | Type proto | Type C# | Label | oneof |
|---:|---|---|---|---|---|---|
| 1 | `Items` | `items` | `common_pb.SteamItem` | `RepeatedField<SteamItem>` | répété | — |

### `SteamGetUserInfoRequest`

- **Fichier C#** : `ExternalPb/SteamGetUserInfoRequest.cs`
- **Descripteur** : `external_server_pb.proto` (package `external_pb`) — apparié par tags
- **Champs** : 1

| # | Champ C# | Nom proto | Type proto | Type C# | Label | oneof |
|---:|---|---|---|---|---|---|
| 1 | `PlayerHandle` | `player_handle` | `common_pb.PlayerHandle` | `PlayerHandle` | singulier | — |

### `SteamGetUserInfoResponse`

- **Fichier C#** : `ExternalPb/SteamGetUserInfoResponse.cs`
- **Descripteur** : `external_server_pb.proto` (package `external_pb`) — apparié par tags
- **Champs** : 1

| # | Champ C# | Nom proto | Type proto | Type C# | Label | oneof |
|---:|---|---|---|---|---|---|
| 1 | `Country` | `country` | `common_pb.Country` | `Country` | singulier | — |

### `SteamWipeAccountRequest`

- **Fichier C#** : `ExternalPb/SteamWipeAccountRequest.cs`
- **Descripteur** : `external_server_pb.proto` (package `external_pb`) — apparié par tags
- **Champs** : 1

| # | Champ C# | Nom proto | Type proto | Type C# | Label | oneof |
|---:|---|---|---|---|---|---|
| 1 | `PlayerHandle` | `player_handle` | `common_pb.PlayerHandle` | `PlayerHandle` | singulier | — |

### `SteamWipeAccountResponse`

- **Fichier C#** : `ExternalPb/SteamWipeAccountResponse.cs`
- **Descripteur** : `external_server_pb.proto` (package `external_pb`) — apparié par tags
- **Champs** : 0

Message sans champ : marqueur de notification ou de réponse.
