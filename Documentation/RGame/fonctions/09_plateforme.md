# Plateforme — Steam, audio, télémétrie

**Niveau** : **prouvé** (désassemblage annoté) + **observé** (montage Steam).
**Sources** : `GameAssembly.dll`, `names_index.tsv`, `DiffableCs`,
[`../../reseau_et_steam/06_steam_et_relais.md`](../../reseau_et_steam/06_steam_et_relais.md).

---

## 1. Rôle et frontière

- `SteamClient` (package Facepunch) : initialise l'API Steam, fait tourner les
  callbacks, expose l'identité.
- `SteamInventory` (statique, dans `RGame`) : cache et API haut niveau de
  l'inventaire Steam.
- `AudioManager` / `MusicManager` / `AmbienceManager` / `AudioSourceManager` :
  audio de partie.
- `TelemetryDataProvider` : télémétrie.
- `BugsnagCrashReporter` / `CrashMetadata` : rapport de crash.

---

## 2. `SteamClient` (Facepunch)

| Méthode | RVA | Comportement |
|---|---:|---|
| `Init(uint appId, bool async)` | `0x180A51C30` | `SetEnvironmentVariable("SteamAppId", appId)`, `SetEnvironmentVariable("SteamGameId", appId)`, appelle le natif `SteamAPI_Init` (`0x1809F2C70`). Lève si déjà initialisé ou si l'init échoue. |
| `RunCallbacks()` | `0x180A526C0` | appelle `SteamAPI_RunCallbacks`/`Frame(HSteamPipe)` (`0x1809F2D10`). |
| `Shutdown()` | `0x180A52520` | `Cleanup()` (`0x180A52630`). |
| `get_IsValid()` | `0x180A524C0` | état de l'API. |
| `get_SteamId()` | `0x180A52850` | identité. |
| `get_Name()` | `0x180A52920` | pseudo (utilisé pour les noms d'alliance des replays). |
| `get_State()` | `0x180A529C0` | `ISteamFriends.get_Internal()` → état d'ami. |
| `RestartAppIfNecessary(uint)` | `0x1809F60E0` | relance via Steam. |

Message d'erreur prouvé :

```text
"SteamApi_Init returned false. Steam isn't running, couldn't find Steam, App ID is unreleased, ..."
"Calling SteamClient.Init but is already initialized"
```

### 2.1 Séquence de boot Steam

```text
SteamClient.Init(appId, async)          # 0x180A51C30
  SetEnvironmentVariable("SteamAppId", ...)
  SetEnvironmentVariable("SteamGameId", ...)
  SteamAPI_Init()                       # 0x1809F2C70
  ... boucle : SteamClient.RunCallbacks()  # 0x180A526C0
SteamClient.Shutdown()                  # 0x180A52520 (sur OnApplicationQuit)
```

---

## 3. `SteamInventory`

### 3.1 `Init()` — `0x3E7E6F0`

```text
Init():
  Reset()                                         # 0x3E7F470
  Inventory.OnInventoryUpdated          += ...     # 0x180A5CE30
  Inventory.OnMicroTxnAuthorizationResponse += ... # 0x180A83610
  Inventory.OnGameRichPresenceJoinRequested += ... # 0x180A54850
```

### 3.2 Cycle de vie

| Méthode | RVA | Comportement |
|---|---:|---|
| `Reset()` | `0x3E7F470` | vide le cache. |
| `Quit()` | `0x3E7EDD0` | désabonne. |
| `TryInventoryUpdate()` | `0x3E7F990` | déclenche une mise à jour. |
| `GetOutStandingRequestInFlight` | `0x3E7F870` | requête en cours. |
| `get_IsConnected` | `0x3E7E570` | état. |

**Piège** : deux `SteamInventory` existent — `Uncapped.SteamInventory`
(celle-ci) et `Steamworks.SteamInventory` (package Facepunch). Ne pas les
confondre.

---

## 4. Audio

### 4.1 `AudioManager.Init(AudioSourceManager, IGameDependenciesProvider, Simulation)` — `0x3B343B0`

```text
Init(sourceManager, gameDeps, simulation):
  new SparseSet(...)                              # 0x3B787BB0
  new UnitSFXConfiguration(sourceManager, this, clientCfg)        # 0x3CB6B00
  new DialogAudioConfiguration(this)                              # 0x182502B10
  new EnvironmentSFXAudioConfiguration(sourceManager, this)       # 0x3CB6A50
  new AlertAudioConfiguration(this, channelType, sourceManager)   # 0x3CB6280
  new AudioChannelState(configBase, this)                         # 0x3B29750
  Simulation.GameCreatedEvent   += ...
  Simulation.GameCompletedEvent += ...
  InitializeAudioConfiguration()                 # 0x3B367A0
  InitializeAudioMixer(audioMixer)               # 0x3B356D0
```

### 4.2 `MusicManager.Init(AudioManager, AudioSourceManager, Simulation, IDeckSelector)` — `0x3CB9A00`

```text
Init(...):
  Simulation.FrameUpdatedEvent += ...
  RemoveFromPlayerSelectedInGamePlaylist(audioContainer)     # 0x3CBA520
  SignalStream.GetStream(...)                                # 0x1808FC310
```

### 4.3 `AmbienceManager.Init(IGameDependenciesProvider)` — `0x3B25550`

```text
Init(deps): Simulation.SimulationShutdownEvent += ...
```

### 4.4 `AudioSourceManager.Init(ClientGlobalConfigDefinition, GameServerIntegration)` — `0x3B9ED10`

```text
Init(clientCfg, gameServer):
  new IdRegistry(n)            # 0x3B7814C0
  new SparseSet(...) x2        # 0x3B787BB0
```

---

## 5. Télémétrie et crash

| Élément | RVA / preuve | Comportement |
|---|---|---|
| `TelemetryDataProvider.Inject(IGameDependenciesProvider)` | `0x3E94470` | injecte les dépendances de jeu. |
| `PlayerGameOptions.Load(IMenuDependenciesProvider)` | `0x3D1A690` | charge les options joueur. |
| `ProfilerTimings` | `0x3AE7300` | mesure des temps par système. |
| `CrashMetadata("build", ...)` | `0x3CC7510` | métadonnées de crash (build, profil, partie). |
| `GameServerIntegration.OnCrashAddGameInfo` | `0x3DB8CF0` | ajoute les infos de match. |

---

## 6. Dépendances

| Composant | Dépend de |
|---|---|
| `SteamClient` | `steam_api64.dll` (Facepunch) |
| `SteamInventory` | `SteamClient`, `Steamworks.Inventory` |
| `AudioManager` | `AudioSourceManager`, `Simulation`, `ClientGlobalConfigDefinition` |
| `MusicManager` | `AudioManager`, `SignalRouter` |
| `TelemetryDataProvider` | `IGameDependenciesProvider` |

---

## 7. Points d'entrée

- **Changer l'App ID** : `SteamClient.Init(appId, ...)` ; en test, le shim force
  480 (montage de test).
- **Recevoir un inventaire** : s'abonner à `Inventory.OnInventoryUpdated`.
- **Ajouter un canal audio** : `AudioSourceManager` (`IdRegistry`/`SparseSet`).
- **Propager un événement de crash** : `CrashMetadata` + `OnCrashAddGameInfo`.

---

## 8. Contraintes

1. **Steam obligatoire au login** : `FrontServerIntegration` exige un
   `AuthTicket` ; le menu peut démarrer sans Steam, pas le login.
2. **`steam_api64.dll`** : la DLL Valve réelle est requise (le shim n'est qu'un
   montage de test).
3. **Callbacks Steam hors thread Unity** : file `ConcurrentQueue<object>` ;
   provenance du thread **mesurée** (`ba_thread.js` : tid 10116 = thread
   principal Unity).

---

## 9. Exemples techniques

```csharp
SteamClient.Init(2820350);            // App ID retail
while (running) SteamClient.RunCallbacks();
SteamClient.Shutdown();

void InitAudio() {
    audioManager.Init(sourceManager, gameDeps, simulation);
    musicManager.Init(audioManager, sourceManager, simulation, deckSelector);
    ambienceManager.Init(gameDeps);
}
```

---

## 10. Preuves

| Affirmation | Preuve |
|---|---|
| env SteamAppId/GameId + `SteamAPI_Init` | `il2cpp_disasm.py 0x180a51c30` |
| callbacks | `0x180a526c0` |
| inventaire : 3 abonnements | `0x3e7e6f0` |
| audio : configurations + mixer | `0x3b343b0` |

```powershell
cd 'E:\Battle Aces (Beta)\work\serveur\analysis'
python il2cpp_disasm.py 0x180a51c30 0x180a526c0 0x3e7e6f0 0x3b343b0
```