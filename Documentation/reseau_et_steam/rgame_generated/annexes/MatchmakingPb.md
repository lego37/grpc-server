# Annexe — namespace `MatchmakingPb`

Généré le 2026-10-31 depuis l'inventaire C#. **Ne pas éditer.**

- Messages : **2**
- Énumérations : **0**

## Messages

### `MatchmakingClientConsumer`

- **Fichier C#** : `MatchmakingPb/MatchmakingClientConsumer.cs`
- **Descripteur** : `matchmaking_server_pb.proto` (package `matchmaking_pb`) — apparié par tags
- **Champs** : 10

| # | Champ C# | Nom proto | Type proto | Type C# | Label | oneof |
|---:|---|---|---|---|---|---|
| 1 | `MessageContext` | `message_context` | `common_pb.MessageContext` | `MessageContext` | singulier | matchmaking_client_messages |
| 2 | `Error` | `error` | `common_pb.Error` | `Error` | singulier | matchmaking_client_messages |
| 10 | `MatchmakingUpdate` | `matchmaking_update` | `common_pb.MatchmakingQueueUpdate` | `MatchmakingQueueUpdate` | singulier | matchmaking_client_messages |
| 11 | `DebugMatchmakingQueueUpdatesNotification` | `debug_matchmaking_queue_updates_notification` | `front_pb.DebugMatchmakingQueueNotification` | `DebugMatchmakingQueueNotification` | singulier | matchmaking_client_messages |
| 12 | `CreateGameNotification` | `create_game_notification` | `game_pb.CreateGameNotification` | `CreateGameNotification` | singulier | matchmaking_client_messages |
| 13 | `CurrentDeckRequest` | `current_deck_request` | `common_pb.CurrentDeckRequest` | `CurrentDeckRequest` | singulier | matchmaking_client_messages |
| 14 | `MatchmakingUpdateNotification` | `matchmaking_update_notification` | `common_pb.MatchmakingQueueUpdateNotification` | `MatchmakingQueueUpdateNotification` | singulier | matchmaking_client_messages |
| 15 | `ConnectedHandshakeNotification` | `connected_handshake_notification` | `common_pb.ConnectedHandshakeNotification` | `ConnectedHandshakeNotification` | singulier | matchmaking_client_messages |
| 16 | `CreateGameResponse` | `create_game_response` | `game_pb.CreateGameResponse` | `CreateGameResponse` | singulier | matchmaking_client_messages |
| 17 | `ProbeConnectionNotification` | `probe_connection_notification` | `common_pb.ProbeConnectionNotification` | `ProbeConnectionNotification` | singulier | matchmaking_client_messages |

### `MatchmakingServerConsumer`

- **Fichier C#** : `MatchmakingPb/MatchmakingServerConsumer.cs`
- **Descripteur** : `matchmaking_server_pb.proto` (package `matchmaking_pb`) — apparié par tags
- **Champs** : 10

| # | Champ C# | Nom proto | Type proto | Type C# | Label | oneof |
|---:|---|---|---|---|---|---|
| 1 | `MessageContext` | `message_context` | `common_pb.MessageContext` | `MessageContext` | singulier | matchmaking_server_messages |
| 2 | `Error` | `error` | `common_pb.Error` | `Error` | singulier | matchmaking_server_messages |
| 3 | `Experiments` | `experiments` | `common_pb.ABetterChoiceExperiment` | `RepeatedField<ABetterChoiceExperiment>` | répété | matchmaking_server_messages |
| 10 | `JoinMatchmakingQueue` | `join_matchmaking_queue` | `game_pb.JoinMatchmakingQueue` | `JoinMatchmakingQueue` | singulier | matchmaking_server_messages |
| 11 | `LeaveMatchmakingQueue` | `leave_matchmaking_queue` | `common_pb.LeaveMatchmakingQueue` | `LeaveMatchmakingQueue` | singulier | matchmaking_server_messages |
| 12 | `ForceMatchmakingBatch` | `force_matchmaking_batch` | `common_pb.ForceMatchmakingBatch` | `ForceMatchmakingBatch` | singulier | matchmaking_server_messages |
| 13 | `CurrentDeckResponse` | `current_deck_response` | `common_pb.CurrentDeckResponse` | `CurrentDeckResponse` | singulier | matchmaking_server_messages |
| 14 | `ConnectedHandshakeNotification` | `connected_handshake_notification` | `common_pb.ConnectedHandshakeNotification` | `ConnectedHandshakeNotification` | singulier | matchmaking_server_messages |
| 15 | `CreateGameRequest` | `create_game_request` | `game_pb.CreateGameRequest` | `CreateGameRequest` | singulier | matchmaking_server_messages |
| 16 | `ProbeConnectionNotification` | `probe_connection_notification` | `common_pb.ProbeConnectionNotification` | `ProbeConnectionNotification` | singulier | matchmaking_server_messages |
