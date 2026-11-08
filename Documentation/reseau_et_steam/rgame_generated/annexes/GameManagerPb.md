# Annexe — namespace `GameManagerPb`

Généré le 2026-11-08 depuis l'inventaire C#. **Ne pas éditer.**

- Messages : **8**
- Énumérations : **0**
- Énumérations oneof : **4**
- Services : **2**
- Types d'infrastructure (gRPC) : **3**

## Messages

### `GameManagerClientConsumer`

- **Fichier C#** : `GameManagerPb/GameManagerClientConsumer.cs`
- **Descripteur** : `game_manager_server_pb.proto` (package `game_manager_pb`) — apparié par tags
- **Usage client** : interne / hors enveloppe consumer
- **Champs** : 6

| # | Champ C# | Nom proto | Type proto | Type C# | Label | oneof |
|---:|---|---|---|---|---|---|
| 1 | `MessageContext` | `message_context` | `common_pb.MessageContext` | `MessageContext` | singulier | game_manager_client_messages |
| 2 | `Error` | `error` | `common_pb.Error` | `Error` | singulier | game_manager_client_messages |
| 10 | `GameInstanceList` | `game_instance_list` | `front_pb.DebugGameInstanceListNotification` | `DebugGameInstanceListNotification` | singulier | game_manager_client_messages |
| 11 | `CreateGameResponse` | `create_game_response` | `game_pb.CreateGameResponse` | `CreateGameResponse` | singulier | game_manager_client_messages |
| 12 | `GetGameVersionsResponse` | `get_game_versions_response` | `front_pb.GetGameVersionsResponse` | `GetGameVersionsResponse` | singulier | game_manager_client_messages |
| 13 | `ProbeConnectionNotification` | `probe_connection_notification` | `common_pb.ProbeConnectionNotification` | `ProbeConnectionNotification` | singulier | game_manager_client_messages |

### `GameManagerInternalGameClientConsumer`

- **Fichier C#** : `GameManagerPb/GameManagerInternalGameClientConsumer.cs`
- **Descripteur** : `game_manager_server_pb.proto` (package `game_manager_pb`) — apparié par tags
- **Usage client** : interne / hors enveloppe consumer
- **Champs** : 7

| # | Champ C# | Nom proto | Type proto | Type C# | Label | oneof |
|---:|---|---|---|---|---|---|
| 1 | `MessageContext` | `message_context` | `common_pb.MessageContext` | `MessageContext` | singulier | game_manager_internal_game_client_messages |
| 2 | `Error` | `error` | `common_pb.Error` | `Error` | singulier | game_manager_internal_game_client_messages |
| 10 | `CreateGameRequest` | `create_game_request` | `game_pb.CreateGameRequest` | `CreateGameRequest` | singulier | game_manager_internal_game_client_messages |
| 11 | `GameShutdown` | `game_shutdown` | `game_manager_pb.GameShutdownNotification` | `GameShutdownNotification` | singulier | game_manager_internal_game_client_messages |
| 12 | `GetGameVersion` | `get_game_version` | `game_pb.GetGameVersion` | `GetGameVersion` | singulier | game_manager_internal_game_client_messages |
| 13 | `GetGameServiceConfigRequest` | `get_game_service_config_request` | `game_manager_pb.GetGameServiceConfigRequest` | `GetGameServiceConfigRequest` | singulier | game_manager_internal_game_client_messages |
| 14 | `ProbeConnectionNotification` | `probe_connection_notification` | `common_pb.ProbeConnectionNotification` | `ProbeConnectionNotification` | singulier | game_manager_internal_game_client_messages |

### `GameManagerInternalGameServerConsumer`

- **Fichier C#** : `GameManagerPb/GameManagerInternalGameServerConsumer.cs`
- **Descripteur** : `game_manager_server_pb.proto` (package `game_manager_pb`) — apparié par tags
- **Usage client** : interne / hors enveloppe consumer
- **Champs** : 7

| # | Champ C# | Nom proto | Type proto | Type C# | Label | oneof |
|---:|---|---|---|---|---|---|
| 1 | `MessageContext` | `message_context` | `common_pb.MessageContext` | `MessageContext` | singulier | game_manager_internal_game_server_messages |
| 2 | `Error` | `error` | `common_pb.Error` | `Error` | singulier | game_manager_internal_game_server_messages |
| 10 | `CreateGameResponse` | `create_game_response` | `game_pb.CreateGameResponse` | `CreateGameResponse` | singulier | game_manager_internal_game_server_messages |
| 11 | `GameShutdown` | `game_shutdown` | `game_manager_pb.GameShutdownNotification` | `GameShutdownNotification` | singulier | game_manager_internal_game_server_messages |
| 12 | `GetGameVersionResponse` | `get_game_version_response` | `game_pb.GetGameVersionResponse` | `GetGameVersionResponse` | singulier | game_manager_internal_game_server_messages |
| 13 | `GetGameServiceConfigResponse` | `get_game_service_config_response` | `game_manager_pb.GetGameServiceConfigResponse` | `GetGameServiceConfigResponse` | singulier | game_manager_internal_game_server_messages |
| 14 | `ProbeConnectionNotification` | `probe_connection_notification` | `common_pb.ProbeConnectionNotification` | `ProbeConnectionNotification` | singulier | game_manager_internal_game_server_messages |

### `GameManagerServerConsumer`

- **Fichier C#** : `GameManagerPb/GameManagerServerConsumer.cs`
- **Descripteur** : `game_manager_server_pb.proto` (package `game_manager_pb`) — apparié par tags
- **Usage client** : interne / hors enveloppe consumer
- **Champs** : 4

| # | Champ C# | Nom proto | Type proto | Type C# | Label | oneof |
|---:|---|---|---|---|---|---|
| 1 | `MessageContext` | `message_context` | `common_pb.MessageContext` | `MessageContext` | singulier | game_manager_server_messages |
| 10 | `CreateGameRequest` | `create_game_request` | `game_pb.CreateGameRequest` | `CreateGameRequest` | singulier | game_manager_server_messages |
| 11 | `GetGameVersions` | `get_game_versions` | `front_pb.GetGameVersions` | `GetGameVersions` | singulier | game_manager_server_messages |
| 12 | `ProbeConnectionNotification` | `probe_connection_notification` | `common_pb.ProbeConnectionNotification` | `ProbeConnectionNotification` | singulier | game_manager_server_messages |

### `GameServiceConfig`

- **Fichier C#** : `GameManagerPb/GameServiceConfig.cs`
- **Descripteur** : `game_manager_server_pb.proto` (package `game_manager_pb`) — apparié par tags
- **Usage client** : interne / hors enveloppe consumer
- **Champs** : 5

| # | Champ C# | Nom proto | Type proto | Type C# | Label | oneof |
|---:|---|---|---|---|---|---|
| 1 | `ServiceHandle` | `service_handle` | `common_pb.ServiceHandle` | `ServiceHandle` | singulier | — |
| 2 | `ExternalAddress` | `external_address` | `string` | `string` | singulier | — |
| 3 | `ExternalPort` | `external_port` | `int32` | `int` | singulier | — |
| 4 | `GameVersion` | `game_version` | `common_pb.VersionConfig` | `VersionConfig` | singulier | — |
| 5 | `Region` | `region` | `common_pb.Region` | `Region` | singulier | — |

### `GameShutdownNotification`

- **Fichier C#** : `GameManagerPb/GameShutdownNotification.cs`
- **Descripteur** : `game_manager_server_pb.proto` (package `game_manager_pb`) — apparié par tags
- **Usage client** : échange (client ↔ serveur)
- **Champs** : 1

| # | Champ C# | Nom proto | Type proto | Type C# | Label | oneof |
|---:|---|---|---|---|---|---|
| 1 | `ShutdownGame` | `shutdown_game` | `common_pb.GameConnectionInfo` | `GameConnectionInfo` | singulier | — |

### `GetGameServiceConfigRequest`

- **Fichier C#** : `GameManagerPb/GetGameServiceConfigRequest.cs`
- **Descripteur** : `game_manager_server_pb.proto` (package `game_manager_pb`) — apparié par tags
- **Usage client** : reçu par le client (`*ClientConsumer`)
- **Champs** : 0

Message sans champ : marqueur de notification ou de réponse.

### `GetGameServiceConfigResponse`

- **Fichier C#** : `GameManagerPb/GetGameServiceConfigResponse.cs`
- **Descripteur** : `game_manager_server_pb.proto` (package `game_manager_pb`) — apparié par tags
- **Usage client** : envoyé par le client (`*ServerConsumer`)
- **Champs** : 1

| # | Champ C# | Nom proto | Type proto | Type C# | Label | oneof |
|---:|---|---|---|---|---|---|
| 1 | `ServiceConfig` | `service_config` | `game_manager_pb.GameServiceConfig` | `GameServiceConfig` | singulier | — |

## Énumérations `oneof`

### `GameManagerClientMessagesOneofCase`

- **Fichier C#** : `GameManagerClientConsumer.cs`
- **Message** : `GameManagerClientConsumer`
- **Cas** : 4

| Nombre | Cas |
|---:|---|
| 10 | `GameInstanceList` |
| 11 | `CreateGameResponse` |
| 12 | `GetGameVersionsResponse` |
| 13 | `ProbeConnectionNotification` |

### `GameManagerInternalGameClientMessagesOneofCase`

- **Fichier C#** : `GameManagerInternalGameClientConsumer.cs`
- **Message** : `GameManagerInternalGameClientConsumer`
- **Cas** : 5

| Nombre | Cas |
|---:|---|
| 10 | `CreateGameRequest` |
| 11 | `GameShutdown` |
| 12 | `GetGameVersion` |
| 13 | `GetGameServiceConfigRequest` |
| 14 | `ProbeConnectionNotification` |

### `GameManagerInternalGameServerMessagesOneofCase`

- **Fichier C#** : `GameManagerInternalGameServerConsumer.cs`
- **Message** : `GameManagerInternalGameServerConsumer`
- **Cas** : 5

| Nombre | Cas |
|---:|---|
| 10 | `CreateGameResponse` |
| 11 | `GameShutdown` |
| 12 | `GetGameVersionResponse` |
| 13 | `GetGameServiceConfigResponse` |
| 14 | `ProbeConnectionNotification` |

### `GameManagerServerMessagesOneofCase`

- **Fichier C#** : `GameManagerServerConsumer.cs`
- **Message** : `GameManagerServerConsumer`
- **Cas** : 3

| Nombre | Cas |
|---:|---|
| 10 | `CreateGameRequest` |
| 11 | `GetGameVersions` |
| 12 | `ProbeConnectionNotification` |

## Services

Chaque RPC est en flux duplex (`stream` en entrée et en sortie) : le client ouvre un seul flux par service.

### `GameManagerInternalGameService`

- **Fichier C#** : `GameManagerInternalGameService.cs`
- **Descripteur** : `game_manager_server_pb.proto`

| RPC | Entrée | Sortie |
|---|---|---|
| `GameManagerInternalGameConnection` | `GameManagerInternalGameServerConsumer` | `GameManagerInternalGameClientConsumer` |

### `GameManagerService`

- **Fichier C#** : `GameManagerService.cs`
- **Descripteur** : `game_manager_server_pb.proto`

| RPC | Entrée | Sortie |
|---|---|---|
| `GameManagerConnection` | `GameManagerServerConsumer` | `GameManagerClientConsumer` |

## Infrastructure gRPC

Classes générées par `grpc_csharp_plugin` : elles ne transportent pas de données mais portent le contrat (descripteur, base de service, cache de messages).

| Type | Genre | Fichier C# |
|---|---|---|
| `GameManagerInternalGameServiceBase` | service base | `GameManagerInternalGameService.cs` |
| `GameManagerInternalGameServiceClient` | service client | `GameManagerInternalGameService.cs` |
| `__Helper_MessageCache` | cache de messages | `GameManagerInternalGameService.cs` |
| `GameManagerServerPbReflection` | reflection | `GameManagerServerPbReflection.cs` |
| `GameManagerServiceBase` | service base | `GameManagerService.cs` |
| `GameManagerServiceClient` | service client | `GameManagerService.cs` |
| `__Helper_MessageCache` | cache de messages | `GameManagerService.cs` |

## Inventaire des types

| Type | Genre | Éléments |
|---|---|---:|
| `__Helper_MessageCache` | cache de messages | 0 |
| `GameManagerClientMessagesOneofCase` | enum oneof | 4 |
| `GameManagerInternalGameClientMessagesOneofCase` | enum oneof | 5 |
| `GameManagerInternalGameServerMessagesOneofCase` | enum oneof | 5 |
| `GameManagerServerMessagesOneofCase` | enum oneof | 3 |
| `GameManagerClientConsumer` | message | 6 |
| `GameManagerInternalGameClientConsumer` | message | 7 |
| `GameManagerInternalGameServerConsumer` | message | 7 |
| `GameManagerServerConsumer` | message | 4 |
| `GameServiceConfig` | message | 5 |
| `GameShutdownNotification` | message | 1 |
| `GetGameServiceConfigRequest` | message | 0 |
| `GetGameServiceConfigResponse` | message | 1 |
| `GameManagerServerPbReflection` | reflection | 0 |
| `GameManagerInternalGameService` | service | 1 |
| `GameManagerService` | service | 1 |
| `GameManagerInternalGameServiceBase` | service base | 0 |
| `GameManagerServiceBase` | service base | 0 |
| `GameManagerInternalGameServiceClient` | service client | 0 |
| `GameManagerServiceClient` | service client | 0 |
