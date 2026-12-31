# Annexe — namespace `MatchmakingPb`

Généré le 2026-11-08 depuis l'inventaire C#. **Ne pas éditer.**

- Messages : **2**
- Énumérations : **0**
- Énumérations oneof : **2**
- Services : **1**
- Types d'infrastructure (gRPC) : **2**

## Messages

### `MatchmakingClientConsumer`

- **Fichier C#** : `MatchmakingPb/MatchmakingClientConsumer.cs`
- **Descripteur** : `matchmaking_server_pb.proto` (package `matchmaking_pb`) — apparié par tags
- **Usage client** : interne / hors enveloppe consumer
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
- **Usage client** : interne / hors enveloppe consumer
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

## Énumérations `oneof`

### `MatchmakingClientMessagesOneofCase`

- **Fichier C#** : `MatchmakingClientConsumer.cs`
- **Message** : `MatchmakingClientConsumer`
- **Cas** : 8

| Nombre | Cas |
|---:|---|
| 10 | `MatchmakingUpdate` |
| 11 | `DebugMatchmakingQueueUpdatesNotification` |
| 12 | `CreateGameNotification` |
| 13 | `CurrentDeckRequest` |
| 14 | `MatchmakingUpdateNotification` |
| 15 | `ConnectedHandshakeNotification` |
| 16 | `CreateGameResponse` |
| 17 | `ProbeConnectionNotification` |

### `MatchmakingServerMessagesOneofCase`

- **Fichier C#** : `MatchmakingServerConsumer.cs`
- **Message** : `MatchmakingServerConsumer`
- **Cas** : 7

| Nombre | Cas |
|---:|---|
| 10 | `JoinMatchmakingQueue` |
| 11 | `LeaveMatchmakingQueue` |
| 12 | `ForceMatchmakingBatch` |
| 13 | `CurrentDeckResponse` |
| 14 | `ConnectedHandshakeNotification` |
| 15 | `CreateGameRequest` |
| 16 | `ProbeConnectionNotification` |

## Services

Chaque RPC est en flux duplex (`stream` en entrée et en sortie) : le client ouvre un seul flux par service.

### `MatchmakingService`

- **Fichier C#** : `MatchmakingService.cs`
- **Descripteur** : `matchmaking_server_pb.proto`

| RPC | Entrée | Sortie |
|---|---|---|
| `MatchmakingConnection` | `MatchmakingServerConsumer` | `MatchmakingClientConsumer` |

## Infrastructure gRPC

Classes générées par `grpc_csharp_plugin` : elles ne transportent pas de données mais portent le contrat (descripteur, base de service, cache de messages).

| Type | Genre | Fichier C# |
|---|---|---|
| `MatchmakingServerPbReflection` | reflection | `MatchmakingServerPbReflection.cs` |
| `MatchmakingServiceBase` | service base | `MatchmakingService.cs` |
| `MatchmakingServiceClient` | service client | `MatchmakingService.cs` |
| `__Helper_MessageCache` | cache de messages | `MatchmakingService.cs` |

## Inventaire des types

| Type | Genre | Éléments |
|---|---|---:|
| `__Helper_MessageCache` | cache de messages | 0 |
| `MatchmakingClientMessagesOneofCase` | enum oneof | 8 |
| `MatchmakingServerMessagesOneofCase` | enum oneof | 7 |
| `MatchmakingClientConsumer` | message | 10 |
| `MatchmakingServerConsumer` | message | 10 |
| `MatchmakingServerPbReflection` | reflection | 0 |
| `MatchmakingService` | service | 1 |
| `MatchmakingServiceBase` | service base | 0 |
| `MatchmakingServiceClient` | service client | 0 |
