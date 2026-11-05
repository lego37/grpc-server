# Réseau client — `FrontServerIntegration` et `GameServerIntegration`

**Niveau** : **prouvé** (désassemblage annoté) + **observé** (protocole).
**Sources** : `GameAssembly.dll`, `names_index.tsv`, `DiffableCs`.
**Renvoi** : contrats et flux réseau dans
[`../../reseau_et_steam/04_contrats_front.md`](../../reseau_et_steam/04_contrats_front.md),
[`../../reseau_et_steam/05_contrats_game_et_discovery.md`](../../reseau_et_steam/05_contrats_game_et_discovery.md).

---

## 1. Rôle et frontière

- `FrontServerIntegration` : flux **duplex** `FrontService` ouvert au boot,
  maintenu pendant tout le menu. Login, profil, decks, matchmaking, lobby.
- `GameServerIntegration` : flux `GameService` ouvert **une fois par partie**.
  `join_game` → `joined_game` → `game_started` → inputs → fin de partie.

Ces deux classes sont les **seuls clients gRPC** référencés par `RGame` (les
autres services sont appelés par le front).

---

## 2. Cartographie

| Élément | Rôle |
|---|---|
| `FrontService+FrontServiceClient` | client gRPC front |
| `GameService+GameServiceClient` | client gRPC game |
| `AsyncDuplexStreamingCall<FrontServerConsumer, FrontClientConsumer>` | flux front |
| `AsyncDuplexStreamingCall<GameServerConsumer, GameClientConsumer>` | flux game |
| `Metadata` | en-tête `unified-build-version` = `ToSemVerString(VersionConfig)` |
| `PlayerHandle` / `PlayerGameHandle` | identité |
| `GameConnectionInfo` | adresse/port de partie |
| `ProtocolUtil` | fabriques de messages (environ 90 builders) |

---

## 3. `FrontServerIntegration`

### 3.1 `Init(IMenuDependenciesProvider, IGameDependenciesProvider, TelemetryDataProvider)` — `0x3E36630`

```text
Init(menuDeps, gameDeps, telemetry):
  playerName = <Steam name>                       # get_Name()
  localHandle = ProtocolUtil.CreateNewLocalPlayerHandleWithName()   # 0x3DC6690
  gameHandle  = ProtocolUtil.BuildPlayerGameHandle(x, localHandle)  # 0x3DC6B30
  cmdLine = SteamApps.GetLaunchCommandLine()                        # 0x1809FD9A0
  Log("Steam command line arguments: ...")
  if TryBuildSteamGameRichPresenceJoinRequestedSignal(cmdLine, out sig):
      LogFormat("Rich Presence Game Launch Requested From: {0}:{1}")
  CrashMetadata("build", { ... })                 # 0x3CC7510
  frontAddress = BuildFrontAddressFromAPI()       # 0x3E36530
  VariableRegister.Instance.FrontOverride -> OnChanged(...)
```

### 3.2 `NewServiceClient(ChannelBase)` — `0x3E344B0`

```text
NewServiceClient(channel): return new FrontServiceClient(channel)
```

### 3.3 `NewGrpcConnection(FrontServiceClient)` — `0x3E34550`

```text
NewGrpcConnection(client):
  meta = new Metadata()
  meta.Add("unified-build-version", ToSemVerString(VersionConfig))
  return client.FrontConnection(meta)
```

### 3.4 Autres méthodes

| Méthode | RVA | Comportement |
|---|---:|---|
| `ProcessUpdate` | `0x3E38240` | traite la file de messages entrants. |
| `ProcessCreateGameResponse` | `0x3E38E30` | gère la réponse custom game. |
| `HandleRichPresenceJoinRequested` | `0x3E35A60` | invitation Steam. |
| `UpdateMatchmakingStatus` | `0x3E35CD0` | état file. |
| `GetConfigFileLocation` | `0x3E36430` | chemin TOML. |
| `BuildFrontAddressFromAPI` | `0x3E36530` | repli `front-live...`. |
| `ShouldDeleteProfileBeforeLogin` | `0x2AF4420`? | flag de profil. |
| `CommandSetPlayerName` / `CommandReconnectToService` | `0x3E34840` / `0x3E34A00` | commandes terminal. |

---

## 4. `GameServerIntegration`

### 4.1 `Init(FrontServerIntegration, AccountService, SignalRouter, Simulation, Replay, GlobalConfigDefinition, ClientGlobalConfigDefinition, IDeckSelector, ICrashReporter, Cosmetics, CameraController, AIManager, TelemetryDataProvider, UInt32)` — `0x3E4CDB0`

Stocke les dépendances et `Simulation.GameCompletedEvent += SimEvent_GameCompleted`
(`0x3E5FF50`).

### 4.2 `ProcessJoinedGame(Error, JoinedGame)` — `0x3E506B0` (cœur du démarrage de partie)

```text
ProcessJoinedGame(error, joined):
  if error != None:
      LogWarningFormat("Failed to join game: {0}", error)
      CleanupGameState(reason, false) ; return
  # 1) GameData : gzip -> protobuf
  ms = new MemoryStream(joined.game_data_encoded, false)
  gz = new GZipStream(ms, Decompress)
  gameData = new GameData(); gameData.MergeFrom(gz)
  # 2) reset de la partie précédente
  Simulation.SimulationShutdown(reason)
  Clear(...) x4
  Simulation_Server.JoinedGame(gameMode, connInfo, bool, bool)      # 0x3E3E050
  AutoSaveReplay()
  # 3) replay
  Replay.Load(gameData, profileData, playerHandle, bool, inputs)    # 0x3DDBF50
  # 4) création du monde
  Simulation.CreateGame(gameData, onCreate, recordFrames)           # 0x3E67540
  Replay.Play(playbackSpeed)            # partie live : Replay.GoLive()  # 0x3DDCD80
  # 5) données statiques + commande d'armée
  new StaticGameData(sim).FromProto(gameConfig)                     # 0x3E70350/0x3E70980
  new JoinArmyCommand(armyId, deck, staticData, account, cosmetics, clientCfg)  # 0x3E7AEC70
  EnqueueInputCommand(joinArmy)                                     # 0x3E53530
  SignalReadyToPlay()                                               # 0x3E53D70
  # 6) inputs initiaux (si présents)
  mem = new MemoryStream(joined.input_actions_encoded, false)
  gz  = new GZipStream(mem, Decompress)
  ia  = UnityGetInputActionsMessageFromZipStream(gz)                # 0x3E52210
  ProcessInputActions(ia, bool)                                     # 0x3E52D30
```

Étapes vérifiables : `game_data_encoded` = **gzip**, `input_actions_encoded` =
**protobuf brut** (mais le client le décompresse aussi via GZip pour les
messages « zippés »). Voir les pièges réseau.

### 4.3 `ProcessMessage(GameClientConsumer)` — `0x3E4F020`

```text
ProcessMessage(msg):
  if msg.InputActionsEncoded != null:
      ProcessInputActions(msg.InputActionsEncoded, bool)   # 0x3E52D30
```

### 4.4 `ProcessRequestStream()` — `0x3E4E5B0`

```text
ProcessRequestStream():
  suit le RTT ("DebugTrackingRTT ...")
  si HasGameStarted():
      lit PlayerInput (local), construit InputAction ToProto(), l'envoie
```

### 4.5 `AutoSaveReplay()` — `0x3E4FE70`

```text
AutoSaveReplay():
  n1 = TryGetAllianceName(a, out name) ? name : "-NoPlayer-"    # 0x3E597C0
  n2 = TryGetAllianceName(b, out name) ? name : "-NoPlayer-"
  file = name1 + "-vs-" + name2 + "-build-" + <build> + <date>
  Replay.AutoSaveReplay(file)                                   # 0x3DDDC10
```

### 4.6 `CleanupGameState(reason, bool)` — `0x3E51BA0`

```text
CleanupGameState(reason, removeConnection):
  connInfo = ProtocolUtil.CreateInvalidGameConnectionInfo()     # 0x3DD0DF0
  Simulation.SimulationShutdown(reason)                          # 0x3E68030
  Simulation_Server.LeftGame()                                   # 0x3E3E5D0
  AutoSaveReplay()
```

### 4.7 Handlers `Process*`

| Méthode | RVA | Comportement |
|---|---:|---|
| `ProcessGameStarted` | `0x3E51370` | passe la partie « en cours ». |
| `ProcessGameEnded` | `0x3E513A0` | fin de partie. |
| `ProcessLeftGame` | `0x3E513C0` | nettoie la connexion. |
| `ProcessConnectResponse` | `0x3E513D0` | réponse `connect_request`. |
| `ProcessEndOfGameResponse` | `0x3E51620` | construit `EndOfGameResponse`. |
| `ProcessAIAssignmentNotification` | `0x3E51780` | désigne l'hôte IA. |
| `ProcessDisconnectNotification` | `0x3E519D0` | déconnexion. |
| `SimEvent_GameCompleted` | `0x3E50680` | construit `EndOfGameRequest`. |
| `CheckForDesync` | `0x3E51DE0` | compare les checksums. |
| `HasActiveGameConnectionInfo` | `0x3E50530` | `IsValid(connInfo)`. |
| `SimulationGetInputActionsMessageFromZipStream` | `0x3E520C0` | relit les inputs enregistrés. |

---

## 5. Dépendances

| Méthode | Dépend de |
|---|---|
| `FrontServerIntegration.Init` | Steam, `ProtocolUtil`, `CrashMetadata`, `VariableRegister` |
| `NewGrpcConnection` | `Metadata.Add`, `VersionConfig` |
| `GameServerIntegration.ProcessJoinedGame` | `GZipStream`, `GameData`, `Replay`, `Simulation`, `JoinArmyCommand`, `StaticGameData` |
| `AutoSaveReplay` | `Replay.AutoSaveReplay`, `TryGetAllianceName` |

---

## 6. Points d'entrée

- **Ajouter un RPC** : un builder dans `ProtocolUtil` + un cas dans
  `ProcessUpdate`/`ProcessMessage`.
- **Changer le front** : `-frontoverride` ou `frontconfig-client.toml`
  (`BuildFrontAddressFromAPI`).
- **Forcer un mode** : `ProcessJoinedGame` (`recordFrames`, `GoLive`/`Play`).

---

## 7. Contraintes

1. **`game_data_encoded` = gzip** ; `input_actions_encoded` = protobuf. Le
   client re-décompresse les deux via `GZipStream`.
2. **`connect_request` avant `join_game`** (ordre observé).
3. **Un flux `GameService` par partie** ; ne pas réutiliser.
4. **Pas de TLS** sur ce transport (HTTP/2 clair).

---

## 8. Exemples techniques

```csharp
void ProcessJoinedGame(Error error, JoinedGame joined) {
    if (error != Error.None) { CleanupGameState(reason, false); return; }

    GameData gameData;
    using (var ms = new MemoryStream(joined.GameDataEncoded))
    using (var gz = new GZipStream(ms, CompressionMode.Decompress))
        gameData = GameData.Parser.ParseFrom(gz);

    Simulation.SimulationShutdown(reason);
    replay.Load(gameData, profile, playerHandle, false, joined.InputActions);
    simulation.CreateGame(gameData, OnCreated, /*recordFrames*/ false);
    replay.GoLive();

    var staticData = new StaticGameData(simulation);
    staticData.FromProto(gameConfig);
    commandQueue.Enqueue(new JoinArmyCommand(armyId, deck, staticData, account, cosmetics, clientCfg));
    commandQueue.SignalReadyToPlay();
}
```

---

## 9. Preuves

| Affirmation | Preuve |
|---|---|
| gzip + parse `GameData` | `il2cpp_disasm.py 0x3e506b0` (`GZipStream`, `MergeFrom`) |
| `JoinArmyCommand` + `SignalReadyToPlay` | idem |
| `AutoSaveReplay` (noms d'alliances) | `0x3e4fe70` (chaînes `-vs-`, `-NoPlayer-`, `-build-`) |
| `unified-build-version` | `0x3e34550` (`Metadata.Add`) |
| Inputs décodés | `0x3e4f020`, `0x3e520c0` |

```powershell
cd 'E:\Battle Aces (Beta)\work\serveur\analysis'
python il2cpp_disasm.py 0x3e36630 0x3e34550 0x3e4cdb0 0x3e506b0 0x3e4fe70 0x3e51ba0
```