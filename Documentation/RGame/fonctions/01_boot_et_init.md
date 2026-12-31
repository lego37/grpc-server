# Boot et initialisation — `RGameInit` et `RGameSingleton.Init`

**Niveau** : **prouvé** (désassemblage annoté de `GameAssembly.dll`, RVA) ;
**limite** : le rôle de quelques `Init` sans `;=` n'est pas annoté.
**Sources** : `il2cpp_disasm.py`, `names_index.tsv`, `DiffableCs`.

---

## 1. Rôle et frontière

- `RGameInit` (scène `RGameInit`) : point d'entrée Unity, charge les tables et
  déclenche la transition vers la FSM.
- `RGameSingleton` : singleton racine qui **possède tous les services et
  systèmes** de jeu. `RGameSingleton.Init` construit et initialise chaque
  composant dans un **ordre fixe** (documenté ci-dessous).
- `ServiceManager` : agrège les connexions réseau et services transverses.

---

## 2. Cartographie

| Type | Rôle | Construit par |
|---|---|---|
| `RGameSingleton` | racine ; champs `_rgame*State` (offsets `0x2B8`–`0x320`) | scène `RGameInit` |
| `StaticGameData` | données statiques de simulation (depuis `GameConfig`) | `StaticGameData(Simulation)` |
| `RGameInstance` | instance de partie (systèmes de gameplay) | `RGameInstance()` |
| `ServiceManager` | front + game + services | `ServiceManager()` |
| `Simulation` | pont vers `Simulation.dll` | `Simulation()` |
| `UnitManager` | unités et présentation | `UnitManager()` |
| `Replay` | lecture/écriture de replays | `Replay()` |
| `AIManager`, `FogOfWarManager`, `CursorManager`, `UnitSelector`, `CameraController` | gameplay | `.Init(...)` |
| `FrontServerIntegration`, `GameServerIntegration` | réseau client | `.Init(...)` |

---

## 3. `RGameInit` — démarrage Unity

### 3.1 `RGameInit.Awake` (RVA `0x3DFC930`)

```text
Awake():
  StopInitializationRecording("Awake", null, null)      # 0x3DFD180
  StartInitializationRecording("Awake")                 # 0x3DFCFD0
  Thread.CurrentThread.CurrentCulture = ...             # via get_CurrentThread / set_CurrentCulture
  ...VerifyWritable()                                   # garde-fou culture read-only
  StopInitializationRecording("Awake", null, null)
  StartInitializationRecording("Awake")
```

Rôle : encadrer le coût d'`Awake` dans la télémétrie d'initialisation.
Aucune logique de jeu.

### 3.2 `RGameInit.Start` (RVA `0x3DFCC50`)

`Start` **ne fait pas le travail** : c'est un `IEnumerator<float>` (coroutine
`RGameInit+<Start>d__20`). Le corps réel est
`RGameInit+<Start>d__20.MoveNext` (RVA `0x3DFE460`), qui :

```text
MoveNext():
  AsyncAssetTables.LoadTableInBackground(...)           # 0x1381620
  RGameRequiredTables.LoadAllPreMenuTable()             # 0x3E19CD0  (12 tables)
  RGameRequiredTables.LoadAll()                         # 0x3E1A340  (50 tables)
  await Task.WhenAll(...)
  -> transition FSM
```

### 3.3 `RGameInit.TriggerUIFinish` (RVA `0x3DFCED0`)

```text
TriggerUIFinish():
  RunCoroutine(<cinématique>)       # 0x1832F97F0
  ReleaseVideo()                    # 0x3DFDAE0
```

---

## 4. `RGameSingleton.Init` — ordre exact (RVA `0x3DE6B00`)

Le corps fait d'abord l'**initialisation de classes IL2CPP** (séquence de
`call 0x18061CC00` avec les `TypeInfo`) puis, **dans cet ordre** :

| # | Appel | Cible | Rôle |
|---:|---|---|---|
| 1 | `VariableRegister.get_Instance()` (`0x3B0A670`) | `VariableRegister` | options/variables |
| 2 | `GameModeConfigList.GetConfigForMode(GameMode)` (`0x3E18E80`) | — | config du mode |
| 3 | `ProtocolUtil.BuildStaticGameConfig(GameDataConverter, GlobalConfigDefinition, MapMeta, MapConfig, GameMode)` (`0x3DC9840`) | — | `GameConfig` |
| 4 | `new StaticGameData(Simulation)` (`0x3E70350`) + `FromProto(GameConfig)` (`0x3E70980`) | `StaticGameData` | données statiques |
| 5 | `NavigationStack.Init(SignalRouter)` (`0x3B76610`) | UI | pile de navigation |
| 6 | `NativePluginLoader.LoadByPluginClassType(Type)` ×2 (`0x3B79CA70`) | — | charge `Simulation`/`aiprogram` |
| 7 | `DateTime.get_Now()` (`0x3B56C320`) | — | horodatage |
| 8 | `new RGameInstance()` (`0x3DE3DE0`) | `RGameInstance` | instance |
| 9 | `LocalDeckStorage.Load()` (`0x3DAC3B0`) | — | deck local |
| 10 | `new Cosmetics()` (`0x3CC00A0`) | — | cosmétiques |
| 11 | `new InputBindManager()` + `Init(IGameDependenciesProvider)` (`0x3B620E0`/`0x3B614B0`) | entrées | liaisons |
| 12 | `ProfilerTimings.Init()` (`0x3AE7B10`), `Terminal.Init()` (`0x857260`) | debug | — |
| 13 | `MenuFlowController.Init(SignalRouter, FlowGraph)` (`0x3D51C70`) | UI | flow Doozy |
| 14 | `new UnitManager()` (`0x3C0A5E0`), `new ServiceManager()` (`0x3E56FD0`), `new Replay()` (`0x3DDB800`), `new Simulation()` (`0x3E62BD0`) | — | objets racine |
| 15 | `Simulation.Init(CadenceManager, SignalRouter, ServiceManager, UnitManager, MapManager, ClientGlobalConfigDefinition, CameraController, IGameSettingController)` (`0x3E63BF0`) | `Simulation` | voir `03` |
| 16 | `RGameInstance.Init(UnitManager, Simulation, ServiceManager)` (`0x3DE1390`) | `RGameInstance` | — |
| 17 | `new ClientDeckSelector(IMenuDependenciesProvider)` (`0x3CCFC10`) | — | deck |
| 18 | `ServiceManager.Init(...)` (`0x3E57470`) | `ServiceManager` | voir §5 |
| 19 | `new FeatureToggles(BuildRelease, AccountService)` (`0x3C782A0`) | — | flags |
| 20 | `UnitManager.Init(UnitPresentationFactory, Simulation, StaticGameData, IGameDependenciesProvider)` (`0x3C05790`) | `UnitManager` | — |
| 21 | `RGameInstance.InitSystems(IGameDependenciesProvider)` (`0x3DE1510`) | `RGameInstance` | systèmes de gameplay |
| 22 | `ArmyColorsManager.Init` (`0x3E57F70`), `Replay.Init(IGameDependenciesProvider)` (`0x3DDBC80`) | — | — |
| 23 | `add_SimulationShutdownEvent` (`0x3E60230`) | `Simulation` | abonnement |
| 24 | `FogOfWarManager.Init(Simulation, UnitManager, MapManager, SignalRouter, PresentationComponentBuffers)` (`0x3D9E680`) | FOW | — |
| 25 | `UnitSelector.Init(IGameDependenciesProvider, ServiceManager, CursorManager, UIUnitSelectionBox)` (`0x3BECBB0`) | sélection | — |
| 26 | `AudioSourceManager.Init(ClientGlobalConfigDefinition, GameServerIntegration)` (`0x3B9ED10`) | audio | — |
| 27 | `AudioManager.Init(AudioSourceManager, IGameDependenciesProvider, Simulation)` (`0x3B343B0`) | audio | — |
| 28 | `MusicManager.Init(AudioManager, AudioSourceManager, Simulation, IDeckSelector)` (`0x3CB9A00`) | audio | — |
| 29 | `AmbienceManager.Init(IGameDependenciesProvider)` (`0x3B25550`) | audio | — |
| 30 | `ScreenManager.Init()` (`0x3B7E870`) | UI | — |
| 31 | `UIPopupController.Init(IMenuDependenciesProvider)` (`0x3D67820`) | UI | — |
| 32 | `UINotificationController.Init(IMenuDependenciesProvider)` (`0x3D65080`) | UI | — |
| 33 | `UnitAttackModifierDisplayCache.Init(IMenuDependenciesProvider)` (`0x3CF1080`) | UI | — |
| 34 | `new MatchDataManager(IGameDependenciesProvider)` (`0x3DB6D70`) | — | — |
| 35 | `EventHandleManager.Init(IGameDependenciesProvider)` (`0x3BB6940`) | — | — |
| 36 | `AIManager.Init(IGameDependenciesProvider, IMenuDependenciesProvider, ClientGlobalConfigDefinition, GlobalConfigDefinition, MapManager)` (`0x3B96D60`) | IA | — |
| 37 | `AIManager.InitForGame(Simulation, ServiceManager)` (`0x3B97090`) | IA | — |
| 38 | `new RGameMainListenerStack(Simulation, SignalRouter)` (`0x3C113E0`) | — | écoute des événements sim |
| 39 | `add_GameCreatedEvent` (`0x3E5FA90`), `add_SimulationShutdownEvent` | `Simulation` | abonnements |
| 40 | `VisualEffectManager.Init(IGameDependenciesProvider)` (`0x3C0DCC0`) ; `InGamePoolManagerList.ReleaseAll()` (`0x3BE7C40`) | VFX | — |
| 41 | `set_envLightData(ComputeBuffer)` (`0x18070F3F0`) | rendu | — |
| 42 | `add_GameCreatedEvent`, `add_GameCompletedEvent` (`0x3E5FF50`), `add_SimulationShutdownEvent` | `Simulation` | abonnements |
| 43 | `UIPoolManager.Init(IGameDependenciesProvider, IMenuDependenciesProvider)` (`0x3D5C410`) | UI | pools |
| 44 | `PlayerGameOptions.Load(IMenuDependenciesProvider)` (`0x3D1A690`) | options | — |
| 45 | `CursorManager.Init(IGameDependenciesProvider, CameraController, UnitSelector)` (`0x3EA7300`) | curseur | — |
| 46 | `SetFlowGraph(FlowGraph)` (`0x18094C3F0`) | UI | graphe Doozy |

> Les appels `CameraController.Init`, `MapManager.Init`, `CommandPanel.Init`
> sont présents en ligne (non annotés) entre les étapes 21 et 43 ; leurs
> signatures sont dans `06_gameplay.md` et `04_carte.md`.

### 4.1 `RGameSingleton.OnApplicationQuit` (RVA `0x3DE5510`)

```text
OnApplicationQuit():
  RGameSingleton.HandleApplicationQuit()    # 0x3DE4A30
  NativePluginLoader.UnloadAll()            # 0x3B79C330
  KillCoroutines(...) ×2                    # 0x3B303860
  Log("SteamClient.Shutdown")
  SteamClient.Shutdown()                    # 0x180A52630
```

### 4.2 `RGameSingleton.HandleApplicationQuit` (RVA `0x3DE4A30`)

Délègue aux sous-systèmes (`RGameInstance.HandleApplicationQuit`,
`FogOfWarManager`, audio, …) et sauvegarde le profil.

---

## 5. `ServiceManager` (RVA)

### 5.1 `ServiceManager.ServiceManager` (`0x3E56FD0`)

Constructeur : crée les champs de connexion.

### 5.2 `ServiceManager.Init(IMenuDependenciesProvider, IGameDependenciesProvider, TelemetryDataProvider)` (`0x3E57470`)

```text
Init(menuDeps, gameDeps, telemetry):
  new FrontServerIntegration()                                  # 0x3E48DA0
  FrontServerIntegration.Init(menuDeps, gameDeps, telemetry)    # 0x3E36630
  GameServerIntegration.Init(FrontServerIntegration, AccountService, SignalRouter,
      Simulation, Replay, GlobalConfigDefinition, ClientGlobalConfigDefinition,
      IDeckSelector, ICrashReporter, Cosmetics, CameraController, AIManager,
      TelemetryDataProvider, UInt32)                            # 0x3E4CDB0
  RewardService.CacheChestItemDropInfo(...) ×2                  # 0x3E26CA0
  ProvingGroundsRuntime.Init(menuDeps)                          # 0x3DD56C0
  AccountService.Init(menuDeps)                                 # 0x3E29900
```

### 5.3 `ServiceManager.InitAsAI(PlayerGameHandle, IStaticGameDataProvider, Simulation, GlobalConfigDefinition, ClientGlobalConfigDefinition, IDeckSelector, Cosmetics, UInt32)` (`0x3E579C0`)

```text
InitAsAI(...):
  new FrontServerIntegration()                                  # 0x3E48DA0
  FrontServerIntegration.InitAsAI(handle, GameServerIntegration, staticData,
      globalConfig, clientGlobalConfig, deckSelector)           # 0x3E37B20
  GameServerIntegration.Init(...)                               # 0x3E4CDB0 (même que §5.2)
```

### 5.4 `ServiceManager.HandleApplicationQuit` (`0x3E57B60`)

```text
HandleApplicationQuit():
  GameServerIntegration.AutoSaveReplay()      # 0x3E4FE70
  ProvingGroundsBotMatchController.HandleApplicationQuit()      # 0x3DD4B90
```

---

## 6. Dépendances

| Méthode | Dépend de |
|---|---|
| `RGameSingleton.Init` | `VariableRegister`, `ProtocolUtil`, `StaticGameData`, `RGameInstance`, `ServiceManager`, `Simulation`, `UnitManager`, `Replay`, tous les managers de gameplay et d'UI |
| `ServiceManager.Init` | `FrontServerIntegration`, `GameServerIntegration`, `ProvingGroundsRuntime`, `AccountService` |
| `RGameInit.Start` | `AsyncAssetTables`, `RGameRequiredTables` |

---

## 7. Points d'entrée

- **Ajouter un système** : insérer son `Init` dans `RGameSingleton.Init` (ordre
  significatif) et l'abonner aux événements `Simulation` (`GameCreatedEvent`,
  `SimulationShutdownEvent`, `GameCompletedEvent`).
- **Changer une dépendance réseau** : `ServiceManager.Init` (`0x3E57470`).
- **Boot alternatif (IA)** : `ServiceManager.InitAsAI` (`0x3E579C0`).

---

## 8. Contraintes

1. **Corps IL stubs** : `RGame.dll` exporté ne contient pas la logique.
2. **IL2CPP** : les objets sont construits par `.ctor` puis `.Init(...)` ; ne
   pas fusionner les deux — `Init` reçoit des dépendances déjà construites.
3. **Ordre** : `Simulation.Init` doit précéder les systèmes de gameplay qui
   s'y abonnent.
4. **Unity** : `RGameInit` est un `MonoBehaviour` de scène ; `RGameSingleton`
   est un singleton de scène `RGameManagers`.

---

## 9. Exemples techniques

```csharp
// Signature réelle (DiffableCs)
public class RGameSingleton : MonoBehaviour {
    public void Init();                       // RVA 0x3DE6B00
    public void HandleApplicationQuit();       // RVA 0x3DE4A30
}
public class ServiceManager {
    public void Init(IMenuDependenciesProvider menu,
                     IGameDependenciesProvider game,
                     TelemetryDataProvider telemetry);   // RVA 0x3E57470
    public void InitAsAI(PlayerGameHandle h, IStaticGameDataProvider data,
                         Simulation sim, GlobalConfigDefinition g,
                         ClientGlobalConfigDefinition cg,
                         IDeckSelector decks, Cosmetics cos, uint x); // 0x3E579C0
}
```

**Réimplémentation (squelette)** :

```csharp
void Boot(GameMode mode) {
    var vars = VariableRegister.Instance;
    var modeCfg = GameModeConfigList.GetConfigForMode(mode);
    var gameConfig = ProtocolUtil.BuildStaticGameConfig(converter, globalCfg, mapMeta, mapCfg, mode);

    StaticGameData staticData = new StaticGameData(sim);
    staticData.FromProto(gameConfig);

    navigationStack.Init(signalRouter);
    pluginLoader.LoadByPluginClassType(typeof(Simulation));
    pluginLoader.LoadByPluginClassType(typeof(AIProgram));

    rgameInstance.Init(unitManager, sim, serviceManager);
    serviceManager.Init(menuDeps, gameDeps, telemetry);
    sim.Init(cadence, signalRouter, serviceManager, unitManager, mapManager, clientCfg, camera, settings);
    // ... puis chaque manager.Init(...) dans l'ordre du tableau §4
}
```

---

## 10. Preuves

| Affirmation | Preuve |
|---|---|
| Ordre d'init | décompilation annotée `0x3DE6B00` (`il2cpp_disasm.py`) |
| Noms des cibles | `names_index.tsv` (RVA → signature) |
| `RGameInit.Start` coroutine | `IEnumerator<float>`, `RGameInit+<Start>d__20.MoveNext` `0x3DFE460` |
| `ServiceManager.Init` | `0x3E57470` |

```powershell
cd 'E:\Battle Aces (Beta)\work\serveur\analysis'
python il2cpp_disasm.py 0x3de6b00 0x3e57470 0x3e579c0
```