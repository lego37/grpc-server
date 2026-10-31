# Annexe — namespace `PartyPb`

Généré le 2026-10-31 depuis l'inventaire C#. **Ne pas éditer.**

- Messages : **9**
- Énumérations : **0**

## Messages

### `InventoryCheckRequest`

- **Fichier C#** : `PartyPb/InventoryCheckRequest.cs`
- **Descripteur** : `party_server_pb.proto` (package `party_pb`) — apparié par tags
- **Champs** : 3

| # | Champ C# | Nom proto | Type proto | Type C# | Label | oneof |
|---:|---|---|---|---|---|---|
| 1 | `PlayerHandle` | `player_handle` | `common_pb.PlayerHandle` | `PlayerHandle` | singulier | — |
| 2 | `ServiceHandle` | `service_handle` | `common_pb.ServiceHandle` | `ServiceHandle` | singulier | — |
| 3 | `Requirements` | `requirements` | `party_pb.InventoryRequirement` | `RepeatedField<InventoryRequirement>` | répété | — |

### `InventoryCheckResponse`

- **Fichier C#** : `PartyPb/InventoryCheckResponse.cs`
- **Descripteur** : `party_server_pb.proto` (package `party_pb`) — apparié par tags
- **Champs** : 1

| # | Champ C# | Nom proto | Type proto | Type C# | Label | oneof |
|---:|---|---|---|---|---|---|
| 1 | `PassedInventoryRequirements` | `passed_inventory_requirements` | `bool` | `bool` | singulier | — |

### `InventoryRequirement`

- **Fichier C#** : `PartyPb/InventoryRequirement.cs`
- **Descripteur** : `party_server_pb.proto` (package `party_pb`) — apparié par tags
- **Champs** : 2

| # | Champ C# | Nom proto | Type proto | Type C# | Label | oneof |
|---:|---|---|---|---|---|---|
| 1 | `DefId` | `def_id` | `uint64` | `ulong` | singulier | — |
| 2 | `Quantity` | `quantity` | `uint64` | `ulong` | singulier | — |

### `PartyClientConsumer`

- **Fichier C#** : `PartyPb/PartyClientConsumer.cs`
- **Descripteur** : `party_server_pb.proto` (package `party_pb`) — apparié par tags
- **Champs** : 23

| # | Champ C# | Nom proto | Type proto | Type C# | Label | oneof |
|---:|---|---|---|---|---|---|
| 1 | `MessageContext` | `message_context` | `common_pb.MessageContext` | `MessageContext` | singulier | party_client_messages |
| 2 | `Error` | `error` | `common_pb.Error` | `Error` | singulier | party_client_messages |
| 10 | `InvitePlayerToPartyResponse` | `invite_player_to_party_response` | `front_pb.InvitePlayerToPartyResponse` | `InvitePlayerToPartyResponse` | singulier | party_client_messages |
| 11 | `CancelInviteToPartyResponse` | `cancel_invite_to_party_response` | `front_pb.CancelInviteToPartyResponse` | `CancelInviteToPartyResponse` | singulier | party_client_messages |
| 12 | `PartyInviteUpdateNotification` | `party_invite_update_notification` | `front_pb.PartyInviteUpdateNotification` | `PartyInviteUpdateNotification` | singulier | party_client_messages |
| 13 | `PartyInviteRequestNotification` | `party_invite_request_notification` | `front_pb.PartyInviteRequestNotification` | `PartyInviteRequestNotification` | singulier | party_client_messages |
| 14 | `PartyInviteReplyResponse` | `party_invite_reply_response` | `front_pb.PartyInviteReplyResponse` | `PartyInviteReplyResponse` | singulier | party_client_messages |
| 15 | `PartyDisbandedNotification` | `party_disbanded_notification` | `front_pb.PartyDisbandedNotification` | `PartyDisbandedNotification` | singulier | party_client_messages |
| 16 | `PartyTryInviteRequest` | `party_try_invite_request` | `party_pb.PartyTryInviteRequest` | `PartyTryInviteRequest` | singulier | party_client_messages |
| 17 | `MatchmakingQueueUpdate` | `matchmaking_queue_update` | `common_pb.MatchmakingQueueUpdate` | `MatchmakingQueueUpdate` | singulier | party_client_messages |
| 18 | `ConnectedHandshakeNotification` | `connected_handshake_notification` | `common_pb.ConnectedHandshakeNotification` | `ConnectedHandshakeNotification` | singulier | party_client_messages |
| 19 | `TerminatePreviousSessionRequest` | `terminate_previous_session_request` | `party_pb.TerminatePreviousSessionRequest` | `TerminatePreviousSessionRequest` | singulier | party_client_messages |
| 20 | `TerminatePreviousSessionReponse` | `terminate_previous_session_reponse` | `party_pb.TerminatePreviousSessionResponse` | `TerminatePreviousSessionResponse` | singulier | party_client_messages |
| 21 | `CustomGameCreatedNotification` | `custom_game_created_notification` | `front_pb.CustomGameCreatedNotification` | `CustomGameCreatedNotification` | singulier | party_client_messages |
| 22 | `CreateLobbyResponse` | `create_lobby_response` | `front_pb.CreateLobbyResponse` | `CreateLobbyResponse` | singulier | party_client_messages |
| 23 | `UpdateLobbyStateResponse` | `update_lobby_state_response` | `front_pb.UpdateLobbyStateResponse` | `UpdateLobbyStateResponse` | singulier | party_client_messages |
| 24 | `LobbyStateNotification` | `lobby_state_notification` | `front_pb.LobbyStateNotification` | `LobbyStateNotification` | singulier | party_client_messages |
| 25 | `LobbyClosedNotification` | `lobby_closed_notification` | `front_pb.LobbyClosedNotification` | `LobbyClosedNotification` | singulier | party_client_messages |
| 26 | `DebugCommandNotification` | `debug_command_notification` | `front_pb.DebugCommandNotification` | `DebugCommandNotification` | singulier | party_client_messages |
| 27 | `ProbeConnectionNotification` | `probe_connection_notification` | `common_pb.ProbeConnectionNotification` | `ProbeConnectionNotification` | singulier | party_client_messages |
| 28 | `InventoryCheckRequest` | `inventory_check_request` | `party_pb.InventoryCheckRequest` | `InventoryCheckRequest` | singulier | party_client_messages |
| 29 | `InventoryCheckResponse` | `inventory_check_response` | `party_pb.InventoryCheckResponse` | `InventoryCheckResponse` | singulier | party_client_messages |
| 30 | `PlayerShouldCheckForNewQuestsNotification` | `player_should_check_for_new_quests_notification` | `front_pb.PlayerShouldCheckForNewQuestsNotification` | `PlayerShouldCheckForNewQuestsNotification` | singulier | party_client_messages |

### `PartyServerConsumer`

- **Fichier C#** : `PartyPb/PartyServerConsumer.cs`
- **Descripteur** : `party_server_pb.proto` (package `party_pb`) — apparié par tags
- **Champs** : 18

| # | Champ C# | Nom proto | Type proto | Type C# | Label | oneof |
|---:|---|---|---|---|---|---|
| 1 | `MessageContext` | `message_context` | `common_pb.MessageContext` | `MessageContext` | singulier | party_server_messages |
| 2 | `Error` | `error` | `common_pb.Error` | `Error` | singulier | party_server_messages |
| 10 | `InvitePlayerToPartyRequest` | `invite_player_to_party_request` | `front_pb.InvitePlayerToPartyRequest` | `InvitePlayerToPartyRequest` | singulier | party_server_messages |
| 11 | `CancelInviteToPartyRequest` | `cancel_invite_to_party_request` | `front_pb.CancelInviteToPartyRequest` | `CancelInviteToPartyRequest` | singulier | party_server_messages |
| 12 | `PartyInviteReplyRequest` | `party_invite_reply_request` | `front_pb.PartyInviteReplyRequest` | `PartyInviteReplyRequest` | singulier | party_server_messages |
| 13 | `JoinMatchmakingQueueAsParty` | `join_matchmaking_queue_as_party` | `game_pb.JoinMatchmakingQueueAsParty` | `JoinMatchmakingQueueAsParty` | singulier | party_server_messages |
| 14 | `DisbandPartyNotification` | `disband_party_notification` | `front_pb.DisbandPartyNotification` | `DisbandPartyNotification` | singulier | party_server_messages |
| 15 | `PartyTryInviteResponse` | `party_try_invite_response` | `party_pb.PartyTryInviteResponse` | `PartyTryInviteResponse` | singulier | party_server_messages |
| 16 | `ConnectedHandshakeNotification` | `connected_handshake_notification` | `common_pb.ConnectedHandshakeNotification` | `ConnectedHandshakeNotification` | singulier | party_server_messages |
| 17 | `TerminatePreviousSessionRequest` | `terminate_previous_session_request` | `party_pb.TerminatePreviousSessionRequest` | `TerminatePreviousSessionRequest` | singulier | party_server_messages |
| 18 | `TerminatePreviousSessionReponse` | `terminate_previous_session_reponse` | `party_pb.TerminatePreviousSessionResponse` | `TerminatePreviousSessionResponse` | singulier | party_server_messages |
| 19 | `CreateLobbyRequest` | `create_lobby_request` | `front_pb.CreateLobbyRequest` | `CreateLobbyRequest` | singulier | party_server_messages |
| 20 | `UpdateLobbyStateRequest` | `update_lobby_state_request` | `front_pb.UpdateLobbyStateRequest` | `UpdateLobbyStateRequest` | singulier | party_server_messages |
| 21 | `DebugCommandNotification` | `debug_command_notification` | `front_pb.DebugCommandNotification` | `DebugCommandNotification` | singulier | party_server_messages |
| 22 | `ProbeConnectionNotification` | `probe_connection_notification` | `common_pb.ProbeConnectionNotification` | `ProbeConnectionNotification` | singulier | party_server_messages |
| 23 | `InventoryCheckRequest` | `inventory_check_request` | `party_pb.InventoryCheckRequest` | `InventoryCheckRequest` | singulier | party_server_messages |
| 24 | `InventoryCheckResponse` | `inventory_check_response` | `party_pb.InventoryCheckResponse` | `InventoryCheckResponse` | singulier | party_server_messages |
| 25 | `PlayerShouldCheckForNewQuestsNotification` | `player_should_check_for_new_quests_notification` | `front_pb.PlayerShouldCheckForNewQuestsNotification` | `PlayerShouldCheckForNewQuestsNotification` | singulier | party_server_messages |

### `PartyTryInviteRequest`

- **Fichier C#** : `PartyPb/PartyTryInviteRequest.cs`
- **Descripteur** : `party_server_pb.proto` (package `party_pb`) — apparié par tags
- **Champs** : 8

| # | Champ C# | Nom proto | Type proto | Type C# | Label | oneof |
|---:|---|---|---|---|---|---|
| 1 | `PlayerHandle` | `player_handle` | `common_pb.PlayerHandle` | `PlayerHandle` | singulier | — |
| 2 | `VersionBuild` | `version_build` | `common_pb.VersionBuild` | `VersionBuild` | singulier | — |
| 3 | `DllProfile` | `dll_profile` | `common_pb.DllProfile` | `DllProfile` | singulier | — |
| 4 | `RichPresenceJoinRequest` | `rich_presence_join_request` | `bool` | `bool` | singulier | — |
| 5 | `RichPresenceJoinSender` | `rich_presence_join_sender` | `common_pb.PlayerHandle` | `PlayerHandle` | singulier | — |
| 6 | `Region` | `region` | `common_pb.Region` | `Region` | singulier | — |
| 7 | `PartyType` | `party_type` | `common_pb.PartyType` | `PartyType` | singulier | — |
| 8 | `GameMode` | `game_mode` | `common_pb.GameMode` | `GameMode` | singulier | — |

### `PartyTryInviteResponse`

- **Fichier C#** : `PartyPb/PartyTryInviteResponse.cs`
- **Descripteur** : `party_server_pb.proto` (package `party_pb`) — apparié par tags
- **Champs** : 5

| # | Champ C# | Nom proto | Type proto | Type C# | Label | oneof |
|---:|---|---|---|---|---|---|
| 1 | `PlayerHandle` | `player_handle` | `common_pb.PlayerHandleWithName` | `PlayerHandleWithName` | singulier | — |
| 2 | `CanInvite` | `can_invite` | `bool` | `bool` | singulier | — |
| 3 | `AutomaticAcceptance` | `automatic_acceptance` | `bool` | `bool` | singulier | — |
| 4 | `Rating` | `rating` | `common_pb.MatchmakingRating` | `MatchmakingRating` | singulier | — |
| 5 | `BiCommonFields` | `bi_common_fields` | `common_pb.BICommonFields` | `BICommonFields` | singulier | — |

### `TerminatePreviousSessionRequest`

- **Fichier C#** : `PartyPb/TerminatePreviousSessionRequest.cs`
- **Descripteur** : `party_server_pb.proto` (package `party_pb`) — apparié par tags
- **Champs** : 2

| # | Champ C# | Nom proto | Type proto | Type C# | Label | oneof |
|---:|---|---|---|---|---|---|
| 1 | `PlayerHandle` | `player_handle` | `common_pb.PlayerHandle` | `PlayerHandle` | singulier | — |
| 2 | `LastKnownSessionLocation` | `last_known_session_location` | `common_pb.ServiceHandle` | `ServiceHandle` | singulier | — |

### `TerminatePreviousSessionResponse`

- **Fichier C#** : `PartyPb/TerminatePreviousSessionResponse.cs`
- **Descripteur** : `party_server_pb.proto` (package `party_pb`) — apparié par tags
- **Champs** : 1

| # | Champ C# | Nom proto | Type proto | Type C# | Label | oneof |
|---:|---|---|---|---|---|---|
| 1 | `ExistingSessionKicked` | `existing_session_kicked` | `bool` | `bool` | singulier | — |
