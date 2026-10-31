# Annexe — namespace `GameManagerPb`

Généré le 2026-10-31 depuis l'inventaire C#. **Ne pas éditer.**

- Messages : **8**
- Énumérations : **0**

## Messages

### `GameManagerClientConsumer`

- **Fichier C#** : `GameManagerPb/GameManagerClientConsumer.cs`
- **Descripteur** : `game_manager_server_pb.proto` (package `game_manager_pb`) — apparié par tags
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
- **Champs** : 1

| # | Champ C# | Nom proto | Type proto | Type C# | Label | oneof |
|---:|---|---|---|---|---|---|
| 1 | `ShutdownGame` | `shutdown_game` | `common_pb.GameConnectionInfo` | `GameConnectionInfo` | singulier | — |

### `GetGameServiceConfigRequest`

- **Fichier C#** : `GameManagerPb/GetGameServiceConfigRequest.cs`
- **Descripteur** : `game_manager_server_pb.proto` (package `game_manager_pb`) — apparié par tags
- **Champs** : 0

Message sans champ : marqueur de notification ou de réponse.

### `GetGameServiceConfigResponse`

- **Fichier C#** : `GameManagerPb/GetGameServiceConfigResponse.cs`
- **Descripteur** : `game_manager_server_pb.proto` (package `game_manager_pb`) — apparié par tags
- **Champs** : 1

| # | Champ C# | Nom proto | Type proto | Type C# | Label | oneof |
|---:|---|---|---|---|---|---|
| 1 | `ServiceConfig` | `service_config` | `game_manager_pb.GameServiceConfig` | `GameServiceConfig` | singulier | — |
