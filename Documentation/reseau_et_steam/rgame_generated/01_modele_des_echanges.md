# 01 — Modèle des échanges

**Rôle** : décrire la forme commune à tous les services générés : un flux
duplex par service, des enveloppes à `oneof`, un préambule de contexte, des
erreurs typées. Les contrats métier sont dans `02_front.md`,
`03_game.md` et `05_services_serveur_et_bi.md`.

**Preuves** : `RGame.Generated/*/*Service.cs` (11 fichiers),
`RGame.Generated/*/*Consumer.cs` (22 fichiers), `CommonPb/MessageContext.cs`,
`common_pb.recovered.proto`, `common_server_pb.recovered.proto`.

---

## 1. Un seul RPC par service

Les 11 services générés suivent le même modèle :

```csharp
public static class FrontService
{
    public abstract class FrontServiceBase
    {
        public abstract Task FrontConnection(
            IAsyncStreamReader<FrontServerConsumer> requestStream,
            IServerStreamWriter<FrontClientConsumer> responseStream,
            ServerCallContext context);
    }
}
```

Conséquences pour un serveur :

- il n'y a **pas** de RPC `Login`, `JoinQueue`, `SaveDeck`, etc. ;
- le client ouvre **un seul flux** par service et y écrit des messages ;
- chaque message est un champ d'un `oneof` dans une enveloppe ;
- le serveur répond dans le même flux, dans l'ordre qu'il veut ;
- le flux reste ouvert pendant toute la session (front) ou toute la partie
  (jeu).

Le plugin `grpc_csharp_plugin` génère **deux surcharges** par RPC (une avec
`Metadata`, une avec `CallOptions`). L'inventaire les déduplique par nom.

## 2. Les 11 services

| Namespace | Service | RPC | Descripteur | Enveloppe entrante | Enveloppe sortante |
|---|---|---|---|---|---|
| `FrontPb` | `FrontService` | `FrontConnection` | `front_pb.proto` | `FrontServerConsumer` | `FrontClientConsumer` |
| `GamePb` | `GameService` | `GameConnection` | `game_pb.proto` | `GameServerConsumer` | `GameClientConsumer` |
| `AccountPb` | `AccountService` | `AccountConnection` | `account_server_pb.proto` | `AccountServerConsumer` | `AccountClientConsumer` |
| `DataPb` | `DataService` | `DataConnection` | `data_server_pb.proto` | `DataServerConsumer` | `DataClientConsumer` |
| `DiscoveryPb` | `DiscoveryService` | `DiscoveryConnection` | `discovery_server_pb.proto` | `DiscoveryServerConsumer` | `DiscoveryClientConsumer` |
| `ExternalPb` | `ExternalService` | `ExternalConnection` | `external_server_pb.proto` | `ExternalServerConsumer` | `ExternalClientConsumer` |
| `GameManagerPb` | `GameManagerService` | `GameManagerConnection` | `game_manager_server_pb.proto` | `GameManagerServerConsumer` | `GameManagerClientConsumer` |
| `GameManagerPb` | `GameManagerInternalGameService` | `GameManagerInternalGameConnection` | `game_manager_server_pb.proto` | `GameManagerInternalGameServerConsumer` | `GameManagerInternalGameClientConsumer` |
| `MatchmakingPb` | `MatchmakingService` | `MatchmakingConnection` | `matchmaking_server_pb.proto` | `MatchmakingServerConsumer` | `MatchmakingClientConsumer` |
| `PartyPb` | `PartyService` | `PartyConnection` | `party_server_pb.proto` | `PartyServerConsumer` | `PartyClientConsumer` |
| `RewardPb` | `RewardService` | `RewardConnection` | `reward_server_pb.proto` | `RewardServerConsumer` | `RewardClientConsumer` |

**Convention de nommage** : `XxxServerConsumer` est le message **consommé par
le serveur** (donc envoyé par l'appelant) ; `XxxClientConsumer` est le message
**consommé par le client** (donc envoyé par le serveur). Ce n'est pas une
direction réseau, c'est un point de vue.

**Qui ouvre quoi** (observé pour le client ; **limite externe** pour le serveur à serveur, non livré) :

| Flux | Appelant | Serveur | Preuve |
|---|---|---|---|
| `FrontConnection` | client retail | front | `FrontServerIntegration.ConnectToService` |
| `GameConnection` | client retail | serveur de jeu | `GameServerIntegration.ConnectToService` |
| `AccountConnection` | front | service compte | enveloppes `account_server_pb` |
| `DataConnection` | front | service données | enveloppes `data_server_pb` |
| `PartyConnection` | front | service party | enveloppes `party_server_pb` |
| `MatchmakingConnection` | front | service matchmaking | enveloppes `matchmaking_server_pb` |
| `RewardConnection` | front et jeu | service récompenses | `EndOfGameRequest` présent côté front et jeu |
| `ExternalConnection` | front | service externe (Steam, juge, sondages) | enveloppes `external_server_pb` |
| `GameManagerConnection` | front | gestionnaire de parties | `CreateGameRequest` dans l'enveloppe |
| `GameManagerInternalGameConnection` | serveur de jeu | gestionnaire de parties | `GameShutdown`, `GetGameServiceConfig` |
| `DiscoveryConnection` | client ou front | découverte | `02_configuration_et_decouverte.md` |

Le client retail n'ouvre que `FrontConnection` et `GameConnection`. Les autres
flux sont internes au backend ; un serveur minimal peut les ignorer tant qu'il
sert le front et le jeu.

## 3. Anatomie d'une enveloppe

Toutes les enveloppes suivent le même squelette :

```text
champ 1  : common_pb.MessageContext      contexte (id, metadata)
champ 2  : common_pb.Error               erreur (souvent serveur -> client)
champ 3  : repeated ABetterChoiceExperiment  expériences A/B (parfois)
champ 10+: oneof <service>_messages      charge utile
```

| Enveloppe | Contexte | Erreur | Expériences | `oneof` | Cas utiles | Plage |
|---|---:|---:|---:|---|---:|---|
| `FrontServerConsumer` | 1 | — | — | `front_server_messages` | 32 | 10–42 |
| `FrontClientConsumer` | 1 | 2 | — | `front_client_messages` | 32 | 10–41 |
| `GameServerConsumer` | 1 | — | — | `game_server_messages` | 8 | 10–17 |
| `GameClientConsumer` | 1 | 2 | — | `game_client_messages` | 10 | 10–19 |
| `AccountServerConsumer` | 1 | 2 | 3 | `account_server_messages` | 24 | 10–34 |
| `AccountClientConsumer` | 1 | 2 | — | `account_client_messages` | 21 | 10–31 |
| `DataServerConsumer` | 1 | 2 | 3 | `data_server_messages` | 28 | 10–38 |
| `DataClientConsumer` | 1 | 2 | — | `data_client_messages` | 23 | 10–34 |
| `DiscoveryServerConsumer` | 1 | — | — | `discovery_server_messages` | 1 | **4** |
| `DiscoveryClientConsumer` | 1 | — | — | `discovery_client_messages` | 1 | **4** |
| `ExternalServerConsumer` | 1 | — | — | `external_server_messages` | 14 | 10–23 |
| `ExternalClientConsumer` | 1 | 2 | — | `external_client_messages` | 13 | 10–22 |
| `GameManagerServerConsumer` | 1 | — | — | `game_manager_server_messages` | 3 | 10–12 |
| `GameManagerClientConsumer` | 1 | 2 | — | `game_manager_client_messages` | 4 | 10–13 |
| `GameManagerInternalGameServerConsumer` | 1 | 2 | — | `game_manager_internal_game_server_messages` | 5 | 10–14 |
| `GameManagerInternalGameClientConsumer` | 1 | 2 | — | `game_manager_internal_game_client_messages` | 5 | 10–14 |
| `MatchmakingServerConsumer` | 1 | 2 | 3 | `matchmaking_server_messages` | 7 | 10–16 |
| `MatchmakingClientConsumer` | 1 | 2 | — | `matchmaking_client_messages` | 8 | 10–17 |
| `PartyServerConsumer` | 1 | 2 | — | `party_server_messages` | 16 | 10–25 |
| `PartyClientConsumer` | 1 | 2 | — | `party_client_messages` | 21 | 10–30 |
| `RewardServerConsumer` | 1 | — | 2 | `reward_server_messages` | 3 | 10–12 |
| `RewardClientConsumer` | 1 | 2 | — | `reward_client_messages` | 3 | 10–12 |

Deux exceptions à retenir :

1. **`Discovery` utilise le champ 4**, pas 10. Un décodeur qui suppose « la
   charge utile commence à 10 » ne verra jamais `get_environments_request`.
2. **`PartyServerConsumer` a un champ `error` (2)**, comme
   `AccountServerConsumer`, `DataServerConsumer`,
   `MatchmakingServerConsumer` et `GameManagerInternalGameServerConsumer`. Les
   enveloppes `Front`, `Game`, `External`, `GameManager` et
   `RewardServerConsumer` n'en ont pas. Le service party peut donc renvoyer une
   erreur dans les deux sens.

Les trous de numérotation (par exemple 10, 11, 12, 13, 14, 15, 17…) sont
**normatifs** : un champ retiré ne doit pas être réutilisé pour un autre sens.
Les numéros exacts sont dans les annexes.

## 4. `MessageContext` et corrélation

```proto
message MessageContext {
  uint64 id = 1;
  map<string, string> metadata = 2;
}
```

- Le client met un `id` dans les messages qui attendent une réponse.
- Le serveur **recopie l'`id`** dans la réponse. FrontEmu copie aussi les
  métadonnées du dernier message reçu ; ce n'est pas obligatoire, mais c'est
  utile au diagnostic.
- Le client tolère l'absence de `message_context` sur certains messages, mais
  un serveur qui veut corréler proprement doit toujours l'envoyer.
- Le champ `metadata` est une `map<string,string>` ; le descripteur récupéré
  la rend comme une entrée synthétique `MetadataEntry`, le C# fait foi.

**Piège** : `MessageContext` est un champ **hors `oneof`**. Il peut donc
coexister avec n'importe quel cas. Un message avec `message_context` seul est
valide et ne déclenche aucun traitement métier.

## 5. Erreurs

`CommonPb.Error` est une énumération, pas un message :

| Nombre | Valeur | Sens probable |
|---:|---|---|
| 0 | `Ok` | succès |
| 1 | `Timeout` | délai dépassé |
| 2 | `GeneralFailure` | échec générique |
| 3 | `Backoff` | réessayer plus tard |
| 4 | `UnderMaintenance` | maintenance |
| 5 | `ServiceDraining` | service en cours d'arrêt |
| 6 | `DataLocked` | données verrouillées |
| 7 | `ConnectionIdle` | connexion inactive |
| 8 | `DuplicateLogin` | session déjà ouverte |

Le champ `error` est un **enum** (champ 2), pas un message imbriqué. Un
serveur qui écrit `error = 0` explicitement envoie `Ok` ; l'absence de champ
est équivalente à `Ok` en proto3.

`DataPb.LoginError` est une autre énumération, propre au service de données
(voir `05_services_serveur_et_bi.md`).

## 6. Expériences A/B

Les enveloppes `AccountServerConsumer`, `DataServerConsumer` et
`MatchmakingServerConsumer` ont un champ 3
`repeated common_pb.ABetterChoiceExperiment experiments`. C'est l'appelant
(front ou jeu) qui annonce les expériences auxquelles la session participe.
`RewardServerConsumer` porte le même champ au tag 2, à la place de `error`.
Un serveur peut l'ignorer ; il ne doit pas le confondre avec un message de
charge utile.

## 7. Handshake interne

Deux messages reviennent dans les services serveur à serveur :

- `ConnectedHandshakeNotification { ServiceHandle service_handle = 1; }` :
  annonce le handle du service qui vient de se connecter. On le trouve dans
  `Matchmaking` et `Party` uniquement.
- `ProbeConnectionNotification {}` : message vide, utilisé comme ping de
  disponibilité. On le trouve dans `Matchmaking`, `Party`, `GameManager` et
  `GameManagerInternalGame`.

Ils ne sont pas nécessaires au client retail, mais un backend qui remplace
plusieurs services doit les implémenter pour que les autres services le
reconnaissent.

## 8. En-tête de version

Le client ajoute `unified-build-version` à l'ouverture de **chaque** flux
(`ServiceIntegration<T>.ConnectToService`). La valeur est
`ToSemVerString(ClientConfig.UnifiedBuildVersion)`, soit `1.0.0` pour
`{ major: 1 }` dans le build retail.

Le C# généré contient aussi les options de fichier
`common_pb.version` et `common_pb.unified_build_version`
(`CommonPbExtensions.cs`). Elles ne sont pas lisibles dans les descripteurs
récupérés, mais elles expliquent la présence de l'en-tête et des champs
`VersionConfig` / `UnifiedBuildVersion` dans `ClientConfig`.

Détail du transport : [`../03_transport_grpc.md`](../03_transport_grpc.md).

## 9. Règles d'implémentation

1. **Ne pas supposer un RPC par action** : tout passe par le flux.
2. **Toujours lire le `oneof`** : un message peut contenir `message_context`
   et un seul cas de charge utile.
3. **Respecter les numéros** : les trous sont normatifs.
4. **Répondre avec le même `id`** : la corrélation est portée par
   `MessageContext`.
5. **Ne pas utiliser `error` comme un message** : c'est un enum.
6. **Discovery est à part** : champ 4, pas de bloc 10+.
7. **Les 56 messages sans descripteur existent quand même** : voir
   `07_messages_sans_descripteur.md`.

## 10. Limites

- Le code généré prouve la **capacité**, pas l'ordre exact des messages dans
  chaque flux. Les ordres observés sont dans `02_front.md` et `03_game.md`.
- Les services serveur à serveur n'ont pas été capturés en fonctionnement réel ;
  leur topologie est une **limite externe** déduite des enveloppes et du code
  appelant (backend non livré).
- Les noms proto des 56 messages sans descripteur sont dérivés.
