# 03 — Services et composition

**Rôle** : décrire comment `RGame` assemble ses dépendances : le
`ServiceManager`, les intégrations gRPC, les interfaces de dépendances, le
cycle de vie des objets et le routeur de signaux.

**Preuves principales** : `ServiceManager.cs`, ``ServiceIntegration`3.cs``,
`FrontServerIntegration.cs`, `GameServerIntegration.cs`,
`IGameDependenciesProvider.cs`, `UI/IMenuDependenciesProvider.cs`,
`RGame.Interfaces/Uncapped/Lifecycle/*.cs`, `SignalRouter.cs`.

---

## 1. Vue d'ensemble

```text
RGameSingleton  (composition root)
  ├─ ServiceManager
  │    ├─ FrontServerIntegration     (front gRPC)
  │    ├─ GameServerIntegration      (game gRPC)
  │    ├─ AccountService             (profil, progression, inventaire)
  │    ├─ SeasonRuntime
  │    ├─ ProvingGroundsRuntime
  │    ├─ NewPlayerDailyRewardsRuntime
  │    └─ SocialLinkRewardRuntime
  ├─ IGameDependenciesProvider       (48 propriétés)
  ├─ IMenuDependenciesProvider       (31 propriétés)
  ├─ SignalRouter
  ├─ managers de jeu (Map, Unit, AI, Camera, Input, Audio…)
  └─ contrôleurs UI (Menu, Game, PostGame, Popup, Dialog…)
```

Le singleton ne crée pas tout à la main : il expose des propriétés qui
satisfont les interfaces, et les objets consommateurs implémentent
`IInjectGameDependencies` ou `IInjectMenuDependencies`.

---

## 2. `ServiceManager`

`ServiceManager` est une classe simple (pas un `MonoBehaviour`) qui agrège les
services de session.

### 2.1 Propriétés

| Propriété | Type | Rôle |
|---|---|---|
| `FrontServer` | `FrontServerIntegration` | connexion au service front |
| `GameServer` | `GameServerIntegration` | connexion au service de partie |
| `AccountService` | `AccountService` | profil, rating, saison, inventaire |
| `CurrentSeason` | `SeasonRuntime` | saison en cours |
| `ProvingGrounds` | `ProvingGroundsRuntime` | mode proving grounds |
| `NewPlayerDailyRewardsRuntime` | `NewPlayerDailyRewardsRuntime` | récompenses quotidiennes |
| `SocialLinkRewardRuntime` | `SocialLinkRewardRuntime` | récompenses de lien social |

### 2.2 Initialisation

| Méthode | Rôle |
|---|---|
| `Init(IMenuDependenciesProvider, IGameDependenciesProvider, TelemetryDataProvider)` | initialise les services pour un client joueur |
| `InitAsAI(PlayerGameHandle, IStaticGameDataProvider, Simulation, GlobalConfigDefinition, ClientGlobalConfigDefinition, IDeckSelector, Cosmetics, uint)` | initialise les services pour un client IA |
| `HandleApplicationQuit()` | ferme les connexions et nettoie |

**Prouvé (ordre exact, `ServiceManager.Init`, RVA `0x3E57470`)** :

```text
1. new FrontServerIntegration()                                 0x3E48DA0
2. FrontServerIntegration.Init(menuDeps, gameDeps, telemetry)   0x3E36630
3. GameServerIntegration.Init(FrontServerIntegration, AccountService,
      SignalRouter, Simulation, Replay, GlobalConfigDefinition,
      ClientGlobalConfigDefinition, IDeckSelector, ICrashReporter, Cosmetics,
      CameraController, AIManager, TelemetryDataProvider, uint) 0x3E4CDB0
4. RewardService.CacheChestItemDropInfo(...) x2                 0x3E26CA0
5. ProvingGroundsRuntime.Init(menuDeps)                         0x3DD56C0
6. AccountService.Init(menuDeps)                                0x3E29900
```

Les runtimes `NewPlayerDailyRewardsRuntime` et `SocialLinkRewardRuntime` sont
exposés par `AccountService`/`RewardService` ; ils n'ont **pas** de méthode
`Init` propre dans l'index IL2CPP (créés/initialisés par le service de compte
au login). `SeasonRuntime.Init(AccountService)` (`0x3E26BE0`) est appelé par le
flux de compte.

---

## 3. `ServiceIntegration<TConsumer, TServerConsumer, TServiceClient>`

Les deux intégrations réseau héritent du même socle générique. C'est lui qui
porte toute la mécanique gRPC, indépendamment du service concret.

### 3.1 État interne

| Champ | Rôle |
|---|---|
| `_address`, `_port` | adresse du service |
| `_channel` | `Channel` gRPC |
| `_client` | client généré (`FrontServiceClient`, `GameServiceClient`…) |
| `_grpcConnection` | appel duplex `AsyncDuplexStreamingCall` |
| `_accessMutex` | protection des files |
| `_queuedIncomingLoginMessages` | messages entrants de login |
| `_queuedIncomingMessages` | messages entrants normaux |
| `_delayedProcessingIncomingMessages` | messages différés |
| `_queuedOutgoingLoginMessages` | messages sortants de login |
| `_queuedOutgoingPriorityMessages` | messages sortants prioritaires |
| `_outgoingMessageDispatchTask` | tâche d'envoi |
| `_pendingConnectionClosure` | fermeture demandée |

### 3.2 Cycle de connexion

```text
Init(bool playerConnection)
  -> charge la configuration du service (TOML)
  -> NewServiceClient(channel)
  -> ConnectToService()
       -> NewGrpcConnection(client)
       -> OnConnectionEstablished()
  -> boucle ProcessUpdate()
       -> ProcessRequestStream()      (envoi)
       -> ProcessResponseStreamAsync() (réception)
       -> ProcessIncomingMessageQueue()
       -> ProcessDelayedMessages()
```

### 3.3 Méthodes du socle

| Méthode | Rôle |
|---|---|
| `SetServerAddress` | change l'adresse et reconnecte |
| `ConnectToService` | ouvre le canal et l'appel duplex |
| `RequestConnectionClosure` | demande une fermeture propre |
| `CleanupConnection` | libère le canal |
| `ClearConnectionMessages` | vide les files |
| `CloseRequestStream` | ferme le flux d'envoi |
| `GetConnectionState` | état lisible |
| `IsConnectionReady` / `IsConnectionUsable` | tests de disponibilité |
| `SendMessage` / `EnqueueMessage` / `EnqueueLoginMessage` | envoi |
| `ProcessIncomingMessageQueue` / `ProcessDelayedMessages` | réception |
| `ProcessUpdate` | pompe par frame (abstraite) |

### 3.4 Contrat à implémenter

Chaque service concret fournit :

- `ServiceName`
- `ConnectionRequirementsMet`
- `GetConfigFileLocation` / `LoadServiceConfigFromFile`
- `NewServiceClient` / `NewGrpcConnection`
- `OnConnectionEstablished`
- `ProcessMessage`
- `ProcessIncomingMessageQueue_RequirementsMet`
- `ShouldProcessDelayedMessages` / `ProcessDelayedMessage`
- `CleanupServiceConnection` / `ClearServiceMessages`
- `ProcessUpdate`

C'est un **patron template** : la mécanique de files et de thread est commune,
la sémantique des messages est dans les sous-classes.

- L'ordre exact des opérations dans `ProcessUpdate` est **prouvé** : pour
  `FrontServerIntegration` (`0x3E38240`) et `GameServerIntegration`
  (`0x3E4E020`) la séquence est `ProcessIncomingMessageQueue()`
  (`0x18256CF10`) puis `ProcessDelayedMessages()` (`0x18256CDD0`).

---

## 4. `FrontServerIntegration`

`FrontServerIntegration` est le plus gros service : **155 méthodes métier**
(181 méthodes publiques si l'on compte les 26 accesseurs `get_`/`set_` générés).
Il couvre le login, le matchmaking, le lobby, la progression, l'inventaire, la
télémétrie et le debug.

> **Correction (31/10/2026)** : la valeur « 156 méthodes publiques » annoncée
> précédemment était fausse. Le comptage source donne 181 déclarations
> publiques, dont 26 accesseurs ; les 155 restantes sont les méthodes métier.

### 4.1 Catégories

| Catégorie | Exemples |
|---|---|
| **Login / version** | `Login`, `CheckClientVersion`, `DoesVersionMatch`, `IsVersionAcceptable`, `GameVersionMatch` |
| **Environnements** | `GetFilteredEnvironmentList`, `GetValidEnvironmentList`, `GetInvalidEnvironmentList` |
| **Matchmaking** | `JoinMatchmakingQueue`, `JoinMatchmakingQueueAsParty`, `LeaveMatchmakingQueue`, `UpdateMatchmakingStatus`, `ForceMatchmakingBatch` |
| **Lobby / party** | `CreateCustomGameLobby`, `EnteredCustomLobby`, `LeftCustomLobby`, `UpdateLobbyRequest`, `PromoteLobbyMemberToHost`, `KickMemberFromLobby`, `LeaveLobby`, `DisbandParty`, `InvitePlayerToPartyRequest` |
| **Partie** | `CreateGame`, `CreateLocalDebugGame`, `CreateAIHostedDebugGame`, `CreateDebugAIGame`, `JoinedGame`, `LeftGame`, `GetGameConnectionInfoByName` |
| **Progression** | `ReconcileProgressionRequest`, `PendingReconcileProgressionRequests`, `MarkTutorial01Complete`, `MarkTutorial02Complete`, `MarkSurvey1CriteriaMet` |
| **Decks / cosmétiques** | `SaveDecks`, `SaveSelectedDeck`, `SaveDeckByIndex`, `SaveCosmetic`, `SaveCosmeticLoadout`, `SaveAllCosmetics`, `UpdateSelectedDeck` |
| **Télémétrie** | `SendBIClient*`, `SendBISampleClientTelemetry`, `DispatchBIClientTelemetryFromReward` |
| **Debug** | `CommandDebug*`, `SendDebug*`, `CommandSetPlayerName`, `CommandReconnectToService`, `CommandSetServerAddress/Port` |

### 4.2 Champs d'état

| Champ | Rôle |
|---|---|
| `_frontVersionResponse` | version renvoyée par le front |
| `_environmentList` / `_inaccessibleEnvironments` | environnements |
| `_clientVersionOk` / `_gameVersionAvailable` | drapeaux de version |
| `_frontHandle` | handle du service front |
| `_isLoggedIn` / `_isLoggingIn` | état de login |
| `_steamLoginRetryBackoff` | backoff de retry Steam |
| `_playerGameHandle` | identité de partie |
| `_pendingLoginResponse` / `_pendingJudgeLogin` | réponses en attente |
| `_partyMembers` / `_inMatchmakingQueue` | état party/matchmaking |
| `_pendingInviteResponseRequests` / `_pendingMatchmakingRequests` / `_pendingReconcileProgressionRequests` | compteurs de requêtes |

---

## 5. `GameServerIntegration`

`GameServerIntegration` gère la connexion à une partie : **47 méthodes métier**
(52 méthodes publiques avec les 5 accesseurs générés).

### 5.1 Constantes

| Constante | Valeur | Rôle |
|---|---:|---|
| `DefaultSimTickRate` | `20` | tick de simulation par défaut |
| `DefaultTimescale` | `1` | vitesse de jeu |
| `NumberOfBytesInHeader` | `2` | en-tête des messages |
| `IsJoiningTrueValue` / `IsJoiningFalseValue` | `1` / `0` | flag d'engagement |
| `MaxTimeWithoutInput` | `TimeSpan` | garde-fou de connexion |

### 5.2 Catégories

| Catégorie | Exemples |
|---|---|
| **Connexion** | `ConnectAsync`, `CleanupGameConnectionInfo`, `CleanupGameState`, `GetGameState`, `GetPlayerGameHandle` |
| **Entrées** | `EnqueueInputAction`, `EnqueueInputCommand`, `CommandReadyToPlay`, `CommandLeaveGame`, `CommandEndGame`, `CommandDisconnectFromGame` |
| **Simulation** | `GetCurrentGameFrame`, `GetServerPortFromServerTOML`, `GetScaledSimTickRate`, `GetScaledSimTimeStepSeconds`, `DebugChangeGameInstanceSpeed` |
| **Réseau** | `GetAverageRTT`, `CheckForDesync`, `EndOfGameRequest` |
| **Debug** | `CommandSetGameActionDelayWarningEnabled` |

### 5.3 État de partie

`GameInstanceState` (protobuf `GamePb`) :

| Valeur | Nom |
|---:|---|
| `0` | `WaitingToStart` |
| `1` | `Simulating` |
| `2` | `Paused` |
| `3` | `Finished` |

Le champ `_gameState` est à l'offset `0x19C`. C'est lui que
`RGameJoiningGameState.Update` teste pour décider du passage en jeu.

### 5.4 Files d'entrée

`GameServerIntegration` maintient :

- `_queuedInputCommands` (`Queue<ICommand>`)
- `_queuedInputActionCommands` (`Queue<InputAction>`)
- `_preGameActions` (`Queue<InputActions>`)
- `_cameraCommand`
- `_checksums` (`SimChecksums`)
- `_systemNames` (`List<string>`)

Les inputs sont accumulés puis envoyés par frame à la simulation et, en
parallèle, ajoutés au replay.

---

## 6. Les interfaces de dépendances

### 6.1 `IGameDependenciesProvider`

**48 propriétés** exposées par `RGameSingleton`. Exemples par domaine :

- UI : `CanvasUIRoot`, `GameUIRoot`, `PointerChecker`.
- Jeu : `Simulation`, `UnitManager`, `UnitSelector`, `MapManager`, `MapSystem`,
  `FogOfWarManager`, `MinimapManager`, `CameraController`,
  `PlayerInputHandler`, `AIManager`.
- Données et session : `GlobalConfig`, `ClientGlobalConfig`, `Cosmetics`,
  `ServiceManager`, `Replay`, `SignalRouter`, `Scheduler`.
- Plateforme et rendu : `AudioManager`, `MusicManager`, `AnnouncerManager`,
  `CrashReporter`, `VisualEffectManager`, `VisualEffectPool`.

> **Correction (31/10/2026)** : l'interface compte **48 propriétés**, pas 97.
> Les listes précédentes citaient en outre des propriétés absentes de
> l'interface (`UIMenuController`, `UIGameController`, `UIPostGameController`,
> `NavigationStack`, `UIPoolManager`, `PlayerGameInstance`, `CommandPanel`,
> `StaticGameData`, `GameSettingsController`, `DeckSelector`,
> `LocalDeckStorage`, `SteamManager`, `TelemetryDataProvider`, `Terminal`,
> `MockDataProvider`, `ProfilerTimings`). Elles ont été retirées : ces objets
> sont exposés ailleurs (`IMenuDependenciesProvider`, contrôleurs, services).

### 6.2 `IMenuDependenciesProvider`

**31 propriétés** destinées aux écrans de menu. Elles excluent les objets de
partie qui n'ont pas de sens hors simulation (`Simulation`, `UnitManager`,
`CommandPanel`) et ajoutent les objets de navigation
(`IMenuFlowController`, `IMenuSceneManager`, `NavigationStack`,
`FeatureToggles`), ainsi que `IGameSettingController`, `IStaticGameDataProvider`,
`DeckSelector`, `LocalDeckStorage`, `SteamManager` et `MockDataProvider`.

> **Correction (31/10/2026)** : l'interface compte **31 propriétés**, pas 64.

### 6.3 Injection

```csharp
public interface IInjectGameDependencies
{
    void Inject(IGameDependenciesProvider dependencies);
}

public interface IInjectMenuDependencies
{
    void Inject(IMenuDependenciesProvider dependencies);
}
```

Un `UIObject` ou un manager implémente l'une ou l'autre ; le pool ou le
contrôleur appelle `Inject` avant `Create` / `Initialize`.

**Prouvé** : le constructeur `UILifecycleOwner` (`0x3C8DFC0`) invoque, dans
l'ordre, `IInjectGameDependencies.Inject` → `IInjectMenuDependencies.Inject` →
`IInjectUILifecycleOwner.Inject` → `ICreateHandler.Create()` ; `Initialize()`
(`0x3C8E8A0`) est appelé ensuite.

---

## 7. Cycle de vie des objets

Les interfaces sont dans `RGame.Interfaces/Uncapped/Lifecycle/` :

| Interface | Méthode | Moment |
|---|---|---|
| `ICreateHandler` | `Create()` | après instanciation et injection |
| `IInitializeHandler` | `Initialize()` | après `Create`, avant utilisation |
| `IReleaseHandler` | `Release()` | avant retour au pool |
| `IDestroyHandler` | `Destroy()` | à la destruction définitive |

`UILifecycleOwner` (dans `Uncapped.UI`) détient les tableaux
`ISerializableModelReceiver[]`, `ICreateHandler[]`, `IInitializeHandler[]`,
`IReleaseHandler[]`, `IDestroyHandler[]` et les appelle dans l'ordre.

C'est ce qui permet aux ViewModels d'être poolés sans recréer leurs
souscriptions à chaque ouverture d'écran.

---

## 8. `SignalRouter`

Le routeur de signaux est un bus typé, sans allocation par abonnement :

```csharp
signalRouter.AddSignalReceiver<MySignal>(OnMySignal);
signalRouter.PostSignal(new MySignal(...));
signalRouter.RemoveSignalReceiver<MySignal>(OnMySignal);
```

Il est utilisé partout : navigation UI, connexion de partie, tutoriels,
audio, replay. Les 84 fichiers de `Uncapped/Signals` définissent **86 types**
de messages (voir [`../signals/`](../signals/README.md)) ;
les 10 fichiers de `Uncapped/UI/Signals` sont spécifiques à l'UI.

**Prouvé** : `AddSignalReceiver`, `PostSignal`, `RemoveSignalReceiver` et les
types de signaux. **Prouvé (LOT-03)** : l'ordre de distribution est l'**ordre
d'abonnement** (`HandlerCollection<T>.Handle` désassemblé, VA `0x1817E67A0`) et
les Add/Remove survenant pendant la distribution sont **différés**
(`_pendingCollectionChanges`, `0x1817E6BC0`). Voir
[`../signals/02_flux_execution.md`](../signals/02_flux_execution.md) et
[`../signals/fonctions/02_handler_collection_et_ordre.md`](../signals/fonctions/02_handler_collection_et_ordre.md).

---

## 9. Ce que la composition révèle

- **Un seul point de câblage** : `RGameSingleton`. Ça simplifie le boot, mais
  ça crée un couplage fort entre UI, jeu et plateforme.
- **Deux interfaces de dépendances** : la séparation menu/jeu est réelle, mais
  partielle — `IMenuDependenciesProvider` expose encore des objets de jeu
  (deck, cosmétiques, config).
- **Un socle réseau unique** : front et game partagent la même mécanique de
  files et de flux duplex. Les différences sont dans les messages, pas dans le
  transport.
- **Des services de session** : `ServiceManager` n'est pas un conteneur
  d'injection générique ; c'est un agrégat de services liés à une session de
  jeu.

Voir les échecs et limites dans
[`12_echecs_limites_et_questions.md`](12_echecs_limites_et_questions.md).
