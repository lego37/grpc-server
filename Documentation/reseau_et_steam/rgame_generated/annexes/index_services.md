# Index des services

Généré le 2026-10-31. 11 services, tous en flux
duplex (`AsyncDuplexStreamingCall<A,B>`).

| Namespace | Service | RPC | Entrée | Sortie | Descripteur |
|---|---|---|---|---|---|
| `AccountPb` | `AccountService` | `AccountConnection` | `AccountServerConsumer` | `AccountClientConsumer` | `account_server_pb.proto` |
| `DataPb` | `DataService` | `DataConnection` | `DataServerConsumer` | `DataClientConsumer` | `data_server_pb.proto` |
| `DiscoveryPb` | `DiscoveryService` | `DiscoveryConnection` | `DiscoveryServerConsumer` | `DiscoveryClientConsumer` | `discovery_server_pb.proto` |
| `ExternalPb` | `ExternalService` | `ExternalConnection` | `ExternalServerConsumer` | `ExternalClientConsumer` | `external_server_pb.proto` |
| `FrontPb` | `FrontService` | `FrontConnection` | `FrontServerConsumer` | `FrontClientConsumer` | `front_pb.proto` |
| `GameManagerPb` | `GameManagerInternalGameService` | `GameManagerInternalGameConnection` | `GameManagerInternalGameServerConsumer` | `GameManagerInternalGameClientConsumer` | `game_manager_server_pb.proto` |
| `GameManagerPb` | `GameManagerService` | `GameManagerConnection` | `GameManagerServerConsumer` | `GameManagerClientConsumer` | `game_manager_server_pb.proto` |
| `GamePb` | `GameService` | `GameConnection` | `GameServerConsumer` | `GameClientConsumer` | `game_pb.proto` |
| `MatchmakingPb` | `MatchmakingService` | `MatchmakingConnection` | `MatchmakingServerConsumer` | `MatchmakingClientConsumer` | `matchmaking_server_pb.proto` |
| `PartyPb` | `PartyService` | `PartyConnection` | `PartyServerConsumer` | `PartyClientConsumer` | `party_server_pb.proto` |
| `RewardPb` | `RewardService` | `RewardConnection` | `RewardServerConsumer` | `RewardClientConsumer` | `reward_server_pb.proto` |

Chaque RPC est déclaré `stream` en entrée **et** en sortie. Le client
ouvre un seul flux par service ; les messages sont des champs d'un
`oneof` dans les enveloppes `*ServerConsumer` / `*ClientConsumer`.
