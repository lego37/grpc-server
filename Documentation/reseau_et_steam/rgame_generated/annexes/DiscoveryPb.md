# Annexe — namespace `DiscoveryPb`

Généré le 2026-10-31 depuis l'inventaire C#. **Ne pas éditer.**

- Messages : **4**
- Énumérations : **0**

## Messages

### `DiscoveryClientConsumer`

- **Fichier C#** : `DiscoveryPb/DiscoveryClientConsumer.cs`
- **Descripteur** : `discovery_server_pb.proto` (package `discovery_pb`) — apparié par tags
- **Champs** : 2

| # | Champ C# | Nom proto | Type proto | Type C# | Label | oneof |
|---:|---|---|---|---|---|---|
| 1 | `MessageContext` | `message_context` | `common_pb.MessageContext` | `MessageContext` | singulier | discovery_client_messages |
| 4 | `GetEnvironmentsResponse` | `get_environments_response` | `discovery_pb.GetEnvironmentsResponse` | `GetEnvironmentsResponse` | singulier | discovery_client_messages |

### `DiscoveryServerConsumer`

- **Fichier C#** : `DiscoveryPb/DiscoveryServerConsumer.cs`
- **Descripteur** : `discovery_server_pb.proto` (package `discovery_pb`) — apparié par tags
- **Champs** : 2

| # | Champ C# | Nom proto | Type proto | Type C# | Label | oneof |
|---:|---|---|---|---|---|---|
| 1 | `MessageContext` | `message_context` | `common_pb.MessageContext` | `MessageContext` | singulier | discovery_server_messages |
| 4 | `GetEnvironmentsRequest` | `get_environments_request` | `discovery_pb.GetEnvironmentsRequest` | `GetEnvironmentsRequest` | singulier | discovery_server_messages |

### `GetEnvironmentsRequest`

- **Fichier C#** : `DiscoveryPb/GetEnvironmentsRequest.cs`
- **Descripteur** : `discovery_server_pb.proto` (package `discovery_pb`) — apparié par tags
- **Champs** : 0

Message sans champ : marqueur de notification ou de réponse.

### `GetEnvironmentsResponse`

- **Fichier C#** : `DiscoveryPb/GetEnvironmentsResponse.cs`
- **Descripteur** : `discovery_server_pb.proto` (package `discovery_pb`) — apparié par tags
- **Champs** : 1

| # | Champ C# | Nom proto | Type proto | Type C# | Label | oneof |
|---:|---|---|---|---|---|---|
| 1 | `Environments` | `environments` | `common_pb.EnvironmentConfig` | `RepeatedField<EnvironmentConfig>` | répété | — |
