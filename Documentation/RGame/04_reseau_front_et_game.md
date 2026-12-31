# 04 — Réseau : front et partie

**Rôle** : documenter la couche réseau portée par `RGame` : protobuf généré,
clients gRPC, protocole du front (login, matchmaking, lobby, progression) et
protocole de partie (connexion, inputs, frames, checksums, fin de partie).

**Preuves principales** : `RGame.Generated` (816 fichiers),
`ProtocolUtil.cs`, `FrontServerIntegration.cs`, `GameServerIntegration.cs`,
``ServiceIntegration`3.cs``, protobuf `FrontPb/*`, `GamePb/*`.

**Renvois** : le protocole observé côté serveur et les pannes de démarrage
sont dans [`../../demarrage/03_contrats_front_FR.md`](../../demarrage/03_contrats_front_FR.md)
et [`../../serveur/frontemu/README_FR.md`](../../serveur/frontemu/README_FR.md).
Cette fiche décrit le **côté client**.

**Complément** : la pile complète (transport en clair, contrats détaillés,
Steam, sécurité, recettes) est dans
[`../reseau_et_steam/README.md`](../reseau_et_steam/README.md). Elle corrige
notamment l'ordre du login : le client envoie `steam_login_request` en premier,
pas `check_client_version`.

**Contrat exhaustif** : les 596 messages de `RGame.Generated` sont documentés
dans [`../reseau_et_steam/rgame_generated/README.md`](../reseau_et_steam/rgame_generated/README.md),
avec les fiches [`01_modele_des_echanges.md`](../reseau_et_steam/rgame_generated/01_modele_des_echanges.md),
[`02_front.md`](../reseau_et_steam/rgame_generated/02_front.md),
[`03_game.md`](../reseau_et_steam/rgame_generated/03_game.md),
[`04_common_et_config.md`](../reseau_et_steam/rgame_generated/04_common_et_config.md),
[`05_services_serveur_et_bi.md`](../reseau_et_steam/rgame_generated/05_services_serveur_et_bi.md),
[`06_sim_et_flatbuffers.md`](../reseau_et_steam/rgame_generated/06_sim_et_flatbuffers.md),
[`07_messages_sans_descripteur.md`](../reseau_et_steam/rgame_generated/07_messages_sans_descripteur.md)
et [`08_recettes_et_verification.md`](../reseau_et_steam/rgame_generated/08_recettes_et_verification.md).
Les `.proto` de `serveur/frontemu/proto/` restent des aides de test, pas la
référence.

**Contrats opérationnels** : pour coder un service, voir le dossier
[`../reseau_et_steam/services/`](../reseau_et_steam/services/README.md) : une
fiche par service avec le rôle, la topologie, la séquence, les messages à
envoyer et à recevoir, les erreurs et le minimum implémentable. La fiche
[`11_reward_service.md`](../reseau_et_steam/services/11_reward_service.md)
couvre le calcul de progression et la conversion vers
`CommonPb.EndOfGameResponse`, absent du serveur actuel.

---

## 1. Le modèle de transport

Chaque service expose **un seul appel gRPC duplex streaming** :

```text
client                                   serveur
  │  FrontConnection(stream)               │
  │  ── FrontServerConsumer ──────────────>│
  │  <───────────── FrontClientConsumer ───│
```

Il n'y a pas un RPC par action. Toutes les requêtes et réponses sont des
messages d'un `oneof` transportés dans le même flux. C'est ce qui permet au
client de garder une connexion unique par service et de corréler les réponses
par identifiant.

| Service | Fichier généré | Flux |
|---|---|---|
| Front | `FrontPb/FrontService.cs` | `FrontConnection` |
| Game | `GamePb/GameService.cs` | `GameConnection` |
| Account | `AccountPb/AccountService.cs` | `AccountConnection` |
| Data | `DataPb/DataService.cs` | `DataConnection` |
| Discovery | `DiscoveryPb/DiscoveryService.cs` | `DiscoveryConnection` |
| External | `ExternalPb/ExternalService.cs` | `ExternalConnection` |
| GameManager | `GameManagerPb/GameManagerService.cs` | `GameManagerConnection` |
| GameManager interne | `GameManagerPb/GameManagerInternalGameService.cs` | `GameManagerInternalGameConnection` |
| Matchmaking | `MatchmakingPb/MatchmakingService.cs` | `MatchmakingConnection` |
| Party | `PartyPb/PartyService.cs` | `PartyConnection` |
| Reward | `RewardPb/RewardService.cs` | `RewardConnection` |

`RGame` ne référence directement que les clients gRPC **Front** et **Game**
(`FrontServiceClient`, `GameServiceClient`). Les services `Account`, `Data`,
`Discovery`, `External`, `GameManager`, `Matchmaking`, `Party` et `Reward`
existent dans `RGame.Generated`, mais aucun de leurs clients n'est référencé
par le code managé de `RGame` ; ils sont utilisés côté serveur ou par des flux
spécialisés.

> **Correction (31/10/2026)** : la fiche affirmait que `RGame` utilisait
> directement « le front, le game, l'account et le data ». La recherche des
> `*ServiceClient` dans `RGame` ne trouve que `FrontServiceClient` et
> `GameServiceClient` ; `AccountServiceClient` et `DataServiceClient` n'y sont
> jamais référencés. La ligne `GameManagerInternalGame` manquait aussi dans le
> tableau.

---

## 2. Le protobuf généré

### 2.1 Volumétrie par namespace

| Namespace | Fichiers |
|---|---:|
| `CommonPb` | 258 |
| `GamePb` | 145 |
| `FrontPb` | 101 |
| `Uncapped.Flatbuffers` | 89 |
| `DataPb` | 48 |
| `BusinessIntelligencePb` | 46 |
| `AccountPb` | 41 |
| `ExternalPb` | 24 |
| `GameManagerPb` | 11 |
| `PartyPb` | 11 |
| `Sim` | 10 |
| `Uncapped.Flatbuffers.Debug` | 10 |
| `RewardPb` | 9 |
| `DiscoveryPb` | 6 |
| `MatchmakingPb` | 4 |

Trois fichiers générés n'ont pas de namespace déclaré. Le total fait 816.

> **Correction (31/10/2026)** : la ligne « `Uncapped` (généré) : 99 » était
> imprécise. Ces 99 fichiers se répartissent en `Uncapped.Flatbuffers` (89) et
> `Uncapped.Flatbuffers.Debug` (10) ; aucun namespace généré ne s'appelle
> simplement `Uncapped`.

### 2.2 Le motif `ServerConsumer` / `ClientConsumer`

Pour chaque service :

- `XxxServerConsumer` : enveloppe `oneof` des messages **client → serveur**.
- `XxxClientConsumer` : enveloppe `oneof` des messages **serveur → client**.

Exemple pour le front : `FrontClientConsumer` contient
`VersionResponse`, `FilteredEnvironmentsResponse`, `LoginResponse`,
`MatchmakingQueueUpdate`, `CreateGameResponse`,
`MatchmakingGameFoundNotification`, `ProfileResponse`, `SaveDecksResponse`,
`GetGameVersionsResponse`, `SaveProfileNotification`,
`PartyInviteUpdateNotification`, `PartyInviteRequestNotification`,
`CustomGameCreatedNotification`, etc.

Chaque message métier est un type protobuf séparé (`LoginRequest`,
`LoginResponse`, `CreateGameRequest`, `GameConnectionInfo`…).

### 2.3 Les messages de partie

`GamePb` porte notamment :

| Message | Rôle |
|---|---|
| `GameData` | configuration complète d'une partie (statique + dynamique) |
| `GameConfig` | configuration statique |
| `DynamicGameConfig` | configuration dynamique |
| `GameConnectionInfo` | adresse/port/nom de la partie |
| `InputActions` | inputs d'une frame |
| `InputActionsByPlayer` | inputs d'un joueur pour une frame |
| `InputAction` | action individuelle |
| `GameStarted` / `GameEnded` / `JoinedGame` / `LeftGame` | événements de cycle |
| `EndOfGameRequest` / `EndOfGameResponse` | fin de partie |
| `GameInstanceState` | état de la partie |
| `Replay` | replay sérialisé |

### 2.4 `InputActions`

Champs (numéros de champ protobuf) :

| Champ | Numéro | Type |
|---|---:|---|
| `GameFrame` | 1 | `int` |
| `DebugFramesPerSecond` | 2 | `int` |
| `DebugGameTimeStepMs` | 3 | `int` |
| `DebugGameSpeed` | 4 | `float` |
| `DebugSystemChecksumMismatches` | 5 | `repeated bool` |
| `PlayerInputActions` | 6 | `repeated InputActionsByPlayer` |
| `SpectatorCount` | 7 | `int` |

`InputActionsByPlayer` contient `PlayerHandle` (1), `Actions` (2) et
`DebugClientFrameMarkers` (3).

`InputAction` est un `oneof` :

| Champ | Numéro |
|---|---:|
| `ExecuteCommand` | 1 |
| `CreateEntity` | 2 |
| `JoinArmy` | 3 |
| `DebugCommand` | 4 |
| `UiCommand` | 5 |

C'est le format exact qui est aussi stocké dans les replays : une liste
d'`InputActions`, une par frame.

---

## 3. Le front

### 3.1 Login

```text
FrontServerIntegration.Login()
  -> récupère un AuthTicket Steam
  -> ouvre FrontServiceClient.FrontConnection
  -> CheckClientVersion()
  -> GetFilteredEnvironmentList()
  -> envoie LoginRequest (ticket, deck, cosmétiques, config)
  -> reçoit LoginResponse
  -> met à jour _isLoggedIn, _playerGameHandle, le profil
```

**Prouvé** : les méthodes `Login`, `CheckClientVersion`,
`GetFilteredEnvironmentList`, les champs `_isLoggedIn`, `_isLoggingIn`,
`_pendingLoginResponse`, `_steamLoginRetryBackoff`.

**Prouvé (mesure)** : l'ordre est visible dans
`serveur/frontemu/tap_messages.jsonl` : `steam_login_request` →
`login_response` → `version_response` → `debug_info_update` →
`get_game_versions` → `get_game_versions_response`.

### 3.2 Version et environnements

| Méthode | Rôle |
|---|---|
| `CheckClientVersion` | demande `VersionResponse` |
| `DoesVersionMatch` / `IsVersionAcceptable` | compare la version client |
| `GameVersionMatch` | compare la version de jeu |
| `GetFilteredEnvironmentList` | demande la liste des environnements |
| `GetValidEnvironmentList` / `GetInvalidEnvironmentList` | partitions locales |
| `OnProcessEnvironmentList` | callback de fin |

La version et l'environnement sont des prérequis au login. Les détails
observés (ports, `frontoverride`, `gameconfig-client.toml`) sont dans
[`../../demarrage/01_pile_et_versions_FR.md`](../../demarrage/01_pile_et_versions_FR.md).

### 3.3 Matchmaking

| Méthode | Rôle |
|---|---|
| `JoinMatchmakingQueue` | entre en file pour un mode |
| `JoinMatchmakingQueueAsParty` | entre en file en groupe |
| `LeaveMatchmakingQueue` | quitte la file |
| `UpdateMatchmakingStatus` | traite les mises à jour |
| `GetMatchmakingQueueInfo` / `GetMatchmakingQueueInfoList` | état local |
| `ForceMatchmakingBatch` | debug |

Le front renvoie `MatchmakingQueueUpdate` puis
`MatchmakingGameFoundNotification` quand une partie est trouvée.

### 3.4 Lobby et party

| Méthode | Rôle |
|---|---|
| `CreateCustomGameLobby` | crée un lobby custom |
| `EnteredCustomLobby` / `LeftCustomLobby` | entre/sort du lobby |
| `UpdateLobbyRequest` | applique une action de lobby |
| `UpdateLobbyMember` | met à jour un membre |
| `PromoteLobbyMemberToHost` | change l'hôte |
| `KickMemberFromLobby` | exclut un membre |
| `LeaveLobby` / `DisbandParty` | quitte |
| `InvitePlayerToPartyRequest` | invite |
| `PartyInviteReplyRequest` | répond à une invitation |
| `CancelInviteToPartyRequest` | annule |

Les actions de lobby sont décrites par `LobbyStateUpdateAction` :
`CreateChangeGameModeLobbyUpdateAction`, `CreateLeaveLobbyUpdateAction`,
`CreatePromoteToHostLobbyUpdateAction`, `CreateReadyToStartLobbyGameUpdateAction`,
`CreateTryStartLobbyGameUpdateAction`, `CreateKickMemberLobbyUpdateAction`.

### 3.5 Création de partie

| Méthode | Mode |
|---|---|
| `CreateGame(IGameSettingController, GameMode)` | partie matchmakée |
| `CreateLocalDebugGame(GameModeConfig)` | partie locale de debug |
| `CreateAIHostedDebugGame(GameModeConfig)` | partie hébergée par l'IA |
| `CreateDebugAIGame(GameModeConfig, ArmyConfig[])` | partie contre IA |

Le front renvoie `CreateGameResponse` avec un `GameConnectionInfo`.

---

## 4. La partie

### 4.1 Connexion

```text
FrontServerIntegration.JoinedGame(...)
  -> GameServerIntegration.JoinGame(GameConnectionInfo, spectator)
       -> ConnectAsync()
            -> AuthTicket Steam
            -> GameServiceClient.GameConnection
            -> envoie GameServerConsumer.JoinGame
       -> reçoit GameClientConsumer.JoinedGame
       -> SucceededToJoinGame(GameData, GameConnectionInfo)
```

`GameServerIntegration.Init` reçoit toutes les dépendances : front, compte,
signal router, simulation, replay, configs, deck selector, crash reporter,
cosmétiques, caméra, IA, télémétrie.

### 4.2 Boucle de partie

```text
GameServerIntegration.ProcessUpdate()
  -> traite les messages game
  -> met à jour _gameFrame, _gameState, _checksums
  -> EnqueueInputAction / EnqueueInputCommand
       -> _queuedInputActionCommands / _queuedInputCommands
       -> envoi par frame
       -> Replay.AddReplayInputActions(frame)
```

La simulation tourne à `DefaultSimTickRate = 20` ticks par seconde. Le client
peut être en avance ou en retard ; `GetScaledSimTickRate` et
`GetScaledSimTimeStepSeconds` exposent la cadence effective.

### 4.3 Checksums et désynchronisation

| Élément | Rôle |
|---|---|
| `SimChecksums` | `Frame` + `List<ulong> Checksums` |
| `GameServerIntegration.CheckForDesync(InputActions, List<string>)` | compare les checksums |
| `_systemNames` | noms des systèmes vérifiés |
| `DebugSystemChecksumMismatches` | rapport protobuf |

**Prouvé** : les types et la méthode. **Limite (native)** : la politique de
sanction ou de resynchronisation exacte dépend des checksums natifs, non
comparés par FrontEmu.

### 4.4 Fin de partie

**Prouvé** dans `GameAssembly.dll` :

```text
GameServerIntegration.SimEvent_GameCompleted   (RVA 0x3E50680)
  -> GameServerIntegration.EndOfGameRequest    (RVA 0x3E54620)
       -> ProtocolUtil.BuildEndOfGameRequest
       -> GameServerConsumer.EndOfGameRequest
```

**Prouvé** : `ProcessEndOfGameResponse` (`0x3E51620`) écrit l'erreur dans
`LastGameError` (`+0xC0`), journalise, poste sur `_signalRouter` (`+0x138`) si
`error != 0`, puis invoque le délégué `OnEndOfGameResponse` (`+0xA8`,
`Action<EndOfGameResponse, Error>`) avec `(response, error)`. L'abonné nommé de
ce délégué est `MatchDataManager.EndOfGameResponse` (`0x3DB8500`, même
signature ; invoqué indirectement, aucun appel direct).

```text
GameClientConsumer.EndOfGameResponse
  -> GameServerIntegration.ProcessEndOfGameResponse (RVA 0x3E51620)
  -> OnEndOfGameResponse (champ Action)
  -> MatchDataManager.EndOfGameResponse
  -> RGamePostGameState
```

`ProcessEndOfGameResponse` (`0x3E51620`) écrit l'erreur dans le champ
`+0xC0` (`mov dword ptr [rsi+0xC0], edi`), journalise
`ProcessEndOfGameResponse: error: {0}`, puis — si `error != 0` et si le champ
`OnEndOfGameResponse` (`+0x138`) est non nul — invoque ce délégué. C'est ce
délégué qui relaie vers `MatchDataManager.EndOfGameResponse` ; le type générique
exact du signal est une instanciation IL2CPP partagée (même adresse pour
plusieurs `T`), donc non distinguable par le seul code natif.
`MatchDataManager.EndOfGameResponse` est privée ; son abonnement à
`OnEndOfGameResponse` n'est pas visible dans le code managé.

`GameServerIntegration.CleanupGameState(SimulationShutdownReason, bool)` libère
la connexion et l'instance. `SimulationShutdownReason` vaut `Normal = 0` ou
`Interrupt = 1` (`RGame.Const`).

### 4.5 Reconnexion

| Méthode | Rôle |
|---|---|
| `TryRejoinGame` | tente de reprendre une partie |
| `ResetJoinGameAttempts` | remet le compteur à zéro |
| `_joinGameAttempts` | nombre d'essais |
| `HasActiveGameConnectionInfo` | teste la connexion |
| `IsReplayActive` / `IsReplayAvailable` / `IsReplayInActiveFrames` | cas replay |

---

## 5. `ProtocolUtil`

`ProtocolUtil` est la fabrique de messages. Elle construit aussi bien les
requêtes front que les `GameData`.

### 5.1 Requêtes front

`BuildClientCheckVersion`, `BuildGetFilteredEnvironmentList`,
`BuildGetGameVersions`, `BuildDebugLogin`, `BuildReconileProgressionRequest`
(orthographe exacte dans la source), `BuildTutorial01Complete`,
`BuildTutorial02Complete`, `BuildSurvey1CriteriaMet`, `BuildJudgePayRequest`,
`BuildReportPayNotification`, `BuildForceMatchmakingBatch`,
`BuildValidateJudgeLoginRequest`.

> **Correction (31/10/2026)** : la fiche citait
> `BuildReconcileProgressionRequest`. La méthode s'appelle en réalité
> `BuildReconileProgressionRequest` (un seul `c` à « Reconile ») dans
> `ProtocolUtil.cs`.

### 5.2 Partie

`BuildConnectRequest`, `BuildJoinGame`, `BuildLeaveGame`, `BuildEndGame`,
`BuildEndOfGameRequest`, `BuildGameHandle`, `BuildGameConnectionInfo`,
`BuildPlayerGameHandle`, `BuildPlayerHandle`, `BuildPlayerHandleWithName`,
`BuildServiceHandle`.

### 5.3 Données de jeu

`BuildStaticGameConfig`, `BuildStaticGameData`, `BuildDynamicGameData`,
`BuildBaseStaticGameConfig`, `BuildMapConfig`, `BuildProgressionConfig`,
`BuildDailyLoginRewardsTrackConfig`, `BuildUnreleasedGameDataConfig`.

C'est le point où les ScriptableObjects Unity (`GlobalConfigDefinition`,
`ClientGlobalConfigDefinition`, `MapMeta`, `Deck`, `Cosmetics`) sont convertis
en protobuf pour la simulation.

### 5.4 Identités

`BuildPlayerHandle(SteamId, bool aliased)`,
`BuildPlayerHandleWithName(string, SteamId, bool)`,
`BuildPlayerGameHandle(uint aiProfileId, PlayerHandleWithName)`,
`ComparePlayerHandles` (quatre surcharges), `CreateNewLocalPlayerHandleWithName`.

`PlayerDebugName` est un champ statique utilisé pour les noms de debug.

---

## 6. Erreurs et états de connexion

| Élément | Rôle |
|---|---|
| `OnConnectionLost` | connexion perdue |
| `FailedToJoinGame(Error)` | échec de join |
| `SucceededToJoinGame(GameData, GameConnectionInfo)` | join réussi |
| `GameStateCleanedUp(SimulationShutdownReason)` | nettoyage terminé |
| `OnEndOfGameResponse(EndOfGameResponse, Error)` | fin de partie |
| `DisconnectContext` | contexte de déconnexion |
| `GetConnectionState()` | état lisible |
| `IsConnectionReady()` / `IsConnectionUsable()` | tests |

**Limite** : la stratégie de retry (backoff, nombre d'essais) n'est pas portée
par un paramètre applicatif observable — la reconnexion est assurée par gRPC ;
les callbacks et les types sont, eux, prouvés (voir ci-dessus).

> **Précision (31/10/2026)** : `OnConnectionLost`, `GameStateCleanedUp`,
> `SucceededToJoinGame`, `FailedToJoinGame` et `OnEndOfGameResponse` sont des
> **champs délégués** (`Action`, `Action<T>`), pas des méthodes. Le tableau
> ci-dessus les présente par leur signature d'événement.

---

## 7. Ce qui n'est pas dans `RGame`

- Le serveur lui-même : il est dans `serveur/` (FrontEmu, relais, outils).
- Le détail des contrats observés : voir
  [`../../demarrage/03_contrats_front_FR.md`](../../demarrage/03_contrats_front_FR.md).
- Les ports réels et les override de front : voir
  [`../../demarrage/01_pile_et_versions_FR.md`](../../demarrage/01_pile_et_versions_FR.md)
  et [`../../demarrage/04_pannes_et_pieges_FR.md`](../../demarrage/04_pannes_et_pieges_FR.md).
- Les replays réseau : il n'y a **aucun RPC replay** dans `front_pb` ; le
  replay retail est local (voir [`09_replay.md`](09_replay.md)).

---

## 8. Limites

- Les corps IL de `RGame.dll` sont des stubs ; les enchaînements exacts
  `Login → CheckVersion → GetEnvironments` sont **prouvés par les
  journaux** (`tap_messages.jsonl`, `front_emu.log`).
- Les services `Account`, `Data`, `Matchmaking`, `Party`, `Reward`,
  `Discovery`, `External`, `GameManager` et `GameManagerInternalGame` sont
  générés, mais aucun de leurs clients gRPC n'est référencé par le code managé
  de `RGame`.
- Le format exact des `Error` et la politique de retry ne sont pas documentés
  par le code managé seul.
- Le drain des files et l'ordre des messages dans `ServiceIntegration` sont
  prouvés par les champs, pas par l'exécution.

Voir [`12_echecs_limites_et_questions.md`](12_echecs_limites_et_questions.md).
