# Annexe — namespace `DiscoveryPb`

Généré le 2026-11-08 depuis l'inventaire C#. **Ne pas éditer.**

- Messages : **4**
- Énumérations : **0**
- Énumérations oneof : **2**
- Services : **1**
- Types d'infrastructure (gRPC) : **2**

## Messages

### `DiscoveryClientConsumer`

- **Fichier C#** : `DiscoveryPb/DiscoveryClientConsumer.cs`
- **Descripteur** : `discovery_server_pb.proto` (package `discovery_pb`) — apparié par tags
- **Usage client** : interne / hors enveloppe consumer
- **Champs** : 2

| # | Champ C# | Nom proto | Type proto | Type C# | Label | oneof |
|---:|---|---|---|---|---|---|
| 1 | `MessageContext` | `message_context` | `common_pb.MessageContext` | `MessageContext` | singulier | discovery_client_messages |
| 4 | `GetEnvironmentsResponse` | `get_environments_response` | `discovery_pb.GetEnvironmentsResponse` | `GetEnvironmentsResponse` | singulier | discovery_client_messages |

### `DiscoveryServerConsumer`

- **Fichier C#** : `DiscoveryPb/DiscoveryServerConsumer.cs`
- **Descripteur** : `discovery_server_pb.proto` (package `discovery_pb`) — apparié par tags
- **Usage client** : interne / hors enveloppe consumer
- **Champs** : 2

| # | Champ C# | Nom proto | Type proto | Type C# | Label | oneof |
|---:|---|---|---|---|---|---|
| 1 | `MessageContext` | `message_context` | `common_pb.MessageContext` | `MessageContext` | singulier | discovery_server_messages |
| 4 | `GetEnvironmentsRequest` | `get_environments_request` | `discovery_pb.GetEnvironmentsRequest` | `GetEnvironmentsRequest` | singulier | discovery_server_messages |

### `GetEnvironmentsRequest`

- **Fichier C#** : `DiscoveryPb/GetEnvironmentsRequest.cs`
- **Descripteur** : `discovery_server_pb.proto` (package `discovery_pb`) — apparié par tags
- **Usage client** : envoyé par le client (`*ServerConsumer`)
- **Champs** : 0

Message sans champ : marqueur de notification ou de réponse.

### `GetEnvironmentsResponse`

- **Fichier C#** : `DiscoveryPb/GetEnvironmentsResponse.cs`
- **Descripteur** : `discovery_server_pb.proto` (package `discovery_pb`) — apparié par tags
- **Usage client** : reçu par le client (`*ClientConsumer`)
- **Champs** : 1

| # | Champ C# | Nom proto | Type proto | Type C# | Label | oneof |
|---:|---|---|---|---|---|---|
| 1 | `Environments` | `environments` | `common_pb.EnvironmentConfig` | `RepeatedField<EnvironmentConfig>` | répété | — |

## Énumérations `oneof`

### `DiscoveryClientMessagesOneofCase`

- **Fichier C#** : `DiscoveryClientConsumer.cs`
- **Message** : `DiscoveryClientConsumer`
- **Cas** : 1

| Nombre | Cas |
|---:|---|
| 4 | `GetEnvironmentsResponse` |

### `DiscoveryServerMessagesOneofCase`

- **Fichier C#** : `DiscoveryServerConsumer.cs`
- **Message** : `DiscoveryServerConsumer`
- **Cas** : 1

| Nombre | Cas |
|---:|---|
| 4 | `GetEnvironmentsRequest` |

## Services

Chaque RPC est en flux duplex (`stream` en entrée et en sortie) : le client ouvre un seul flux par service.

### `DiscoveryService`

- **Fichier C#** : `DiscoveryService.cs`
- **Descripteur** : `discovery_server_pb.proto`

| RPC | Entrée | Sortie |
|---|---|---|
| `DiscoveryConnection` | `DiscoveryServerConsumer` | `DiscoveryClientConsumer` |

## Infrastructure gRPC

Classes générées par `grpc_csharp_plugin` : elles ne transportent pas de données mais portent le contrat (descripteur, base de service, cache de messages).

| Type | Genre | Fichier C# |
|---|---|---|
| `DiscoveryServerPbReflection` | reflection | `DiscoveryServerPbReflection.cs` |
| `DiscoveryServiceBase` | service base | `DiscoveryService.cs` |
| `DiscoveryServiceClient` | service client | `DiscoveryService.cs` |
| `__Helper_MessageCache` | cache de messages | `DiscoveryService.cs` |

## Inventaire des types

| Type | Genre | Éléments |
|---|---|---:|
| `__Helper_MessageCache` | cache de messages | 0 |
| `DiscoveryClientMessagesOneofCase` | enum oneof | 1 |
| `DiscoveryServerMessagesOneofCase` | enum oneof | 1 |
| `DiscoveryClientConsumer` | message | 2 |
| `DiscoveryServerConsumer` | message | 2 |
| `GetEnvironmentsRequest` | message | 0 |
| `GetEnvironmentsResponse` | message | 1 |
| `DiscoveryServerPbReflection` | reflection | 0 |
| `DiscoveryService` | service | 1 |
| `DiscoveryServiceBase` | service base | 0 |
| `DiscoveryServiceClient` | service client | 0 |
