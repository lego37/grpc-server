# 05 — Partie, simulation et gameplay

**Rôle** : décrire comment `RGame` crée et fait tourner une partie : pont
managé vers `Simulation.dll`, instance de jeu, systèmes de gameplay, unités,
caméra, entrées, carte, brouillard de guerre et IA.

**Preuves principales** : `Simulation.cs`, `RGameInstance.cs`, `UnitManager.cs`,
`Unit.cs`, `UnitSelector.cs`, `CameraController.cs`, `PlayerInputHandler.cs`,
`CommandPanel.cs`, `MapManager.cs`, `FogOfWarManager.cs`, `AIManager.cs`,
`AIProgram.cs`, `AIPlayerProcess.cs`, dump de `GameAssembly.dll`.

**Renvois** : les DLL natives, les exports PE et le protobuf `GameData` sont
documentés dans [`../HDRP/02_simulation_native.md`](../HDRP/02_simulation_native.md) ;
les unités et les tables dans [`../HDRP/04_unites_et_donnees.md`](../HDRP/04_unites_et_donnees.md).

---

## 1. `Simulation` : le pont vers le natif

`Simulation` implémente `ISimulation` et `IDisposable`. C'est le seul objet
managé qui possède un monde natif `Simulation.dll`.

### 1.1 Liaison native

Les fonctions natives sont liées par attributs :

```csharp
[PluginAttr("?SimulationDllPathIdxStandAlone")]
private const string DllIdx = "?SimulationDllPathIdxStandAlone";

[PluginFunctionAttr("SimInit")]
public static SimInitDelegate SimInit;
```

Fonctions liées (extrait) :

| Fonction | Rôle |
|---|---|
| `SimInit` / `SimDestroy` | cycle de vie du moteur |
| `SimSetLogCallBack` / `SimSetLogFlags` | logs natifs |
| `SimCreateWorld` / `SimDestroyWorld` | monde |
| `SimStep` | avance d'un tick |
| `SimProcessMsg` | injecte un message |
| `SimGetSimFrameBuffer` / `SimMakeSimFrame` | frames |
| `SimGetLabelsFrameBufferSize` / `SimGetLabelsFrameBuffer` | labels |
| `SimGetConnectedPlayers` | joueurs connectés |
| `SimGetMapFrameSize` / `SimGetMapFrame` | carte |
| `SimCrashOnCommand` | crash de test |
| `SimGetDebugDrawCommandBuffer*` | debug draw |
| `SimGetSystemCount` / `SimGetSystemIDAttributes` | systèmes natifs |

`SetSimDll(int)` permet de choisir une DLL de simulation (profils de debug).

### 1.2 État et buffers

| Champ | Offset | Rôle |
|---|---:|---|
| `_world` | `0x1A8` | handle du monde natif |
| `_currentSimFrame` | `0xA8` | frame courante |
| `_currentPresentedFrame` | `0xAC` | frame présentée |
| `_currentSimGameTime` | `0xB0` | temps de jeu |
| `_simThread` | `0x108` | thread de simulation |
| `_simThreadStop` | `0x100` | demande d'arrêt |
| `_simInThreadLock` | `0xF0` | verrou d'entrée |
| `_simOutThreadLock` | `0xF8` | verrou de sortie |
| `_simViewThreadLock` | `0xB8` | verrou des vues |
| `_inputActions` | `0xE8` | file d'inputs |
| `_simViewOutbox` | `0xC8` | frames en attente de présentation |
| `_presentedFrames` | `0x148` | frames présentées |
| `_framePool` | `0x118` | pool de buffers |
| `_labelBufferOutbox` | `0x138` | labels en attente |
| `_checksumLock` | `0x120` | verrou des checksums |

### 1.3 Thread de simulation

```text
CreateGame(GameData, onGameCreated, recordFrames)
  -> SimCreateWorld(...)
  -> StartSimThread(recordFrames)
       -> new Thread(SimThread)
       -> boucle :
            SimProcessMsg(...)
            SimStep(...)
            écrit une SimFrameComponentBuffers dans l'outbox
  -> PresentAvailableSimFrame()   (côté Unity, par frame)
       -> dépile l'outbox
       -> met à jour les vues
```

**Prouvé** : `_simThread` (`Thread`), `StartSimThread`, `StopSimThread`,
`SimThread`, les verrous et l'outbox. La boucle **attend un handle**
(`Wait`, `0x1836238A0`), pas un `Sleep` fixe ; la cadence est
`GameServerIntegration.DefaultSimTickRate = 20` / `RGameConsts.DataImpliedSimTickRate = 20`,
exposée par `GetScaledSimTickRate` / `GetScaledSimTimeStepSeconds` ; le
rattrapage utilise `CaughtUpFrameDeltaThreshold = 3` dans `CheckForCatchUp`
(`0x3E6AC10`, `sub eax,3` + `WaitUntilTrue`) et est exposé par `IsCatchingUp`
(`+0x1B0`).

### 1.4 API principale

| Méthode | Rôle |
|---|---|
| `CreateGame` | crée le monde et démarre le thread |
| `PushSimMessage` | pousse un `InputActions` |
| `PresentAvailableSimFrame` | présente les frames disponibles |
| `PresentRecordedFrame` | présente une frame de replay |
| `TryReadSimView` | lit une vue de simulation |
| `TryUpdateSimLabelsBuffer` | met à jour les labels |
| `LoadRecordedFrame` / `TryViewRecordedFrame` | replay |
| `SampleChecksums` | checksums de désync |
| `ConcedeGame` / `DenyConcedeRequest` | reddition |
| `SimulationShutdown` / `StopSimulation` | arrêt |
| `GetAllianceArmyIds` / `GetArmyAllianceId` | alliances |
| `SetSpectatorArmyId` | spectateur |
| `GetAverageSimulationTime` / `GetAverageProcessSimDataTime` | profiling |

### 1.5 Événements

| Événement | Rôle |
|---|---|
| `GameCreatedEvent` | monde créé |
| `GamePresentationStartedEvent` | la présentation peut commencer |
| `FrameUpdatedEvent` | frame présentée |
| `GameCompletedEvent` | partie terminée |
| `SimulationShutdownEvent` | simulation arrêtée |
| `PlayerJoinedEvent` | joueur rejoint |

Ces événements sont le seul canal autorisé entre le thread de simulation et
le thread Unity pour les changements d'état majeurs.

---

## 2. `RGameInstance`

`RGameInstance` est l'instance d'une partie. Il possède les systèmes de
gameplay et sert de `ISystemAccessor` aux objets qui ont besoin d'un système
précis.

### 2.1 Systèmes

Liste des systèmes implantés dans `RGame/Uncapped/Systems` (56 fichiers) :

| Famille | Systèmes |
|---|---|
| **Économie** | `FundSystem`, `CapacitySystem`, `SpawnWorkerSystem`, `ExpansionCreatedSystem` |
| **Combat** | `HealthSystem`, `ActivationSystem`, `KillStreakSystem`, `BalanceOfPowerSystem`, `DirectionalSectorSystem` |
| **Présentation** | `PresentationLabelsSystem`, `SelectionCircleSystem`, `RangePreviewSystem`, `UnitFadeSystem`, `UnitInterpolationSystem`, `TracerSystem`, `InstancedVFXSystem`, `LightSystem`, `LightLimiterSystem`, `DynamicResolutionSystem` |
| **Audio** | `LargeGroupAudioSystem` |
| **Temps / méta** | `TimeSystem`, `TimelineSystem`, `ProfilingSystem` |
| **Social** | `EmoteSystem`, `SpraySystem` |
| **Debug** | `DebugDrawSystem` |
| **Carte** | `MapSystem`, `TechSystem` |

Chaque système implémente `IGameplaySystem`, puis éventuellement
`IUpdateGameSystem`, `ILateUpdateGameSystem` ou `IJobUpdate`.

### 2.2 Cycle

```text
RGameSingleton.PlayerGameInstance = new RGameInstance(...)
  -> InitSystems()
  -> Simulation.CreateGame(...)
  -> Update / LateUpdate / présentation
  -> Dispose() (fin de partie ou shutdown)
```

`GetSystem<T>()` parcourt les systèmes et retourne le premier qui correspond.
`InitSystems` trie les `IJobUpdate` par ordre d'exécution.

---

## 3. Unités et sélection

### 3.1 `UnitManager`

| Élément | Rôle |
|---|---|
| `_units` (`UnitSet`) | unités vivantes |
| `_entitiesPendingCreation` | créations en attente |
| `_unitStateCache` | cache d'états |
| `_resourceThresholdWarnings` | alertes de ressources |
| `_unitsOutOfResources` | unités à sec |
| `workerTypeKey` | type d'ouvrier |
| `_simulation` | simulation |
| `_staticGameData` | données statiques |
| `_unitFactory` | fabrique de présentation |
| `_signalRouter` | signaux |
| `_armyColorManager` | couleurs d'armée |
| `_dependencies` | providers |

Il crée les `Unit`, suit leur état (`EntityState`) et déclenche les
présentations.

### 3.2 `Unit`

`Unit` est la représentation managée d'une entité : identité, armée, alliance,
labels, capacité, ressources, abilities, position, orientation. Il lit l'état
depuis `SimFrameComponentBuffers` et met à jour les composants Unity.

### 3.3 `UnitSelector`

`UnitSelector` gère la sélection : rectangle de sélection, clic, double-clic,
groupes de contrôle, filtres (`GameFilters`), sélection de tous les ouvriers
ou de toute l'armée.

### 3.4 `GameFilters`

`GameFilters` centralise les filtres de labels :

- `_cloakedFilter`, `_detectorFilter`, `_immobileFilter`, `_deployedFilter`,
- `_flyingFilter`, `_hoverFilter`, `_revealedFilter`,
- `_includeInSelectAllArmy`, `_variableBlockerFilter`,
- `_hqShockWaveFilter`.

**Prouvé** : les champs et les types. **Limite (native)** : l'ordre d'application
des filtres dans une sélection est dans la simulation native (`Simulation.dll`
sans symboles) ; les `LabelFilter` sont transmis via `GameData` (voir
[`../IA_Navigation_Collisions/`](../IA_Navigation_Collisions/README.md)).

---

## 4. Caméra, entrées et commandes

### 4.1 `CameraController`

`CameraController` est un `FSMState`-porteur : il gère les modes de caméra
(menu, jeu, spectateur, replay), le zoom, le déplacement, le verrouillage sur
une unité et les cinématiques. Il implémente `IPlayerInputSubscriber`,
`ICameraServiceProvider`, `IController<AudioListenerControlContext>`,
`IController<UICameraTargetControlContext>`, `IInjectGameDependencies`,
`IInjectMenuDependencies` et `ICreateHandler`.

Il **n'implémente pas** `ICameraControllerModifier` : il détient un champ
`ICameraControllerModifier _cameraModifier` (`0xA8`). C'est `VariableRegister`
qui implémente cette interface et fournit les multiplicateurs de vitesse de
défilement (`ScrollSpeedMul`, `ScrollMousePanSpeedMul`).

> **Correction (31/10/2026)** : la fiche affirmait à tort que
> `CameraController` implémentait `ICameraControllerModifier`. La source montre
> une composition, pas une implémentation.

### 4.2 `PlayerInputHandler`

`PlayerInputHandler` traduit les entrées Unity Input System en commandes de
jeu :

- sélection,
- déplacement,
- attaque,
- abilities,
- groupes de contrôle,
- ping, spray, emote,
- caméra.

Il dépend de `InputBindManager` et de `PlayerInputActionTable`.

### 4.3 `CommandPanel`

`CommandPanel` affiche les boutons d'action contextuels :

- `CommandCardPanelSlot`,
- `AbilityButtonAction`, `AbilityButtonStateOverrides`,
- `CommandPanelStateCondition`,
- `CommandItems`.

Il lit l'état de la sélection et les `AbilityConfig` / `ActiveAbilityGroup`
pour construire les boutons.

### 4.4 Commandes

Les commandes de jeu sont des objets `ICommand` :

`BattlerCommand`, `CameraCommand`, `CreateUnitCommand`,
`ExecuteInstantCommand`, `ExecuteTargetGroundCommand`,
`ExecuteTargetUnitCommand`, `JoinArmyCommand`, `PingMapCommand`,
`SprayMapCommand`, `EmoteCommand`, et les commandes de debug.

Elles sont sérialisées en `InputAction` protobuf et envoyées à la simulation.

---

## 5. Carte, brouillard et minimap

### 5.1 `MapManager`

`MapManager` charge la carte (`MapMeta`, `MapConfig`), instancie le terrain,
les props et les points de départ. Son API publique est `Init`,
`Load(AssetReference, Action)`, `IsTrackingLoadedMap`, `CurrentMap`,
`IsLoading` et le champ `OnLoadMapStarted`. Les coroutines `InitMap` et
`LoadCoroutine` sont **privées** ; elles sont lancées par `Load`.

> **Correction (31/10/2026)** : `InitMap` et `LoadCoroutine` étaient présentées
> comme l'API publique. La source les déclare `private` ; l'entrée publique est
> `Load`.

`MapManager` est utilisé par `RGameLoadingGameState`.

### 5.2 `FogOfWarManager`

`FogOfWarManager` gère le brouillard de guerre côté présentation :
visibilité par alliance, révélation, spectateur. Il détient deux chemins de
rendu : `FogOfWarOverlayPass _overlayFog` (`0x98`) et
`VolumetricFogOfWar _volumetricFog` (`0xA0`), sélectionnés par
`_useOverlayFog` / `_useVolumetricFog`. Le calcul de visibilité passe par
`VisibilityRendererCompute _renderer` (`0x70`) et un `ComputeShader`.

> **Correction (31/10/2026)** : la fiche citait `VolumetricWarFogRuntime`, qui
> n'existe pas dans ce type. Le champ réel est `VolumetricFogOfWar` ; l'overlay
> et le renderer de visibilité sont deux composants distincts.

### 5.3 `MinimapRenderer` / `MinimapManager`

`MinimapRenderer` dessine la minimap à partir des données de simulation
(unités, terrain, ping). `MinimapManager` gère les éléments et le pool
(`MinimapElementPool`).

### 5.4 `RangePreviewPool`

Le pool de prévisualisation de portée est possédé par `RGameSingleton`
(`RangePreviewPool`) et utilisé par `RangePreviewSystem`.

---

## 6. IA

L'IA est un sous-système à part, réparti entre `RGame` et `aiprogram.dll`.

### 6.1 `AIProgram`

`AIProgram` est le pendant de `Simulation` pour l'IA :

```csharp
[PluginAttr("?aiprogramDllPathIdxStandAlone")]
public static AIInitDelegate AIInit;
[PluginFunctionAttr("AIStep")]
public static AIStepDelegate AIStep;
[PluginFunctionAttr("AIUpdateSimFrame")]
public static AIUpdateSimFrameDelegate AIUpdateSimFrame;
[PluginFunctionAttr("AISpyOnSimFrame")]
public static AISpyOnSimFrameDelegate AISpyOnSimFrame;
[PluginFunctionAttr("GetAIInputAction")]
public static GetAIInputActionDelegate GetAIInputAction;
[PluginFunctionAttr("AICreateWorld")]
public static AICreateWorldDelegate AICreateWorld;
```

Il initialise le monde IA, ajoute les armées IA, met à jour les règles et
récupère les `InputAction` générées.

### 6.2 `AIManager`

`AIManager` (22 fichiers `Uncapped/AI`) gère les IA locales et distantes :

| Méthode | Rôle |
|---|---|
| `Init` | initialise le manager |
| `InitForGame` | l'attache à une simulation et à un `ServiceManager` |
| `AddLocalAI` | ajoute une IA locale |
| `AIHostGame` | héberge une partie IA |
| `RequestAIWithProfile` | demande une IA par profil |
| `RequestPostGameAI` | IA de post-game |
| `DestroyAI` / `DestroyAllAI` | supprime |
| `SetAllAIPause` / `GetAnyAIPaused` | pause |
| `SetDebugAIOverride` / `SetDefaultAIOverride` | profils de debug |
| `UpdateAIRuleData` | tuning flou |
| `AddSpyArmy` / `RemoveSpyArmy` | observation |

### 6.3 `AIPlayerProcess`

`AIPlayerProcess` est le processus d'un joueur IA :

- `Host` / `Join` : héberge ou rejoint une partie,
- `ProcessUpdate` / `ProcessLateUpdate` : boucle,
- `AIUpdateSimData` : lit la frame de simulation,
- `GetAIInputAction` : produit les actions,
- `SetAIPause` : pause,
- `RemoveFromGame` : retrait.

Les profils (`AIProfile`, `AIConfig`, `AIDeckPreset`, `AICheatModifier`) sont
des données statiques chargées depuis `AIProfileTable`.

### 6.4 `AIFuzzyTuning` et `fuzzylogicai.dll`

`AIFuzzyTuning` expose les paramètres flous utilisés par l'IA. Les helpers de
debug sont dans `RGame/Uncapped/FuzzyLogicAI/Debug` (14 fichiers `.cs`,
namespace `Uncapped.FuzzyLogicAI.Debug`). La DLL `fuzzylogicai.dll` fournit les
primitives ; `aiprogram.dll` les consomme.

> **Précision (31/10/2026)** : la notation `FuzzyLogicAI.Debug` désigne le
> namespace et le sous-dossier `Debug` ; le chemin source exact est
> `RGame/Uncapped/FuzzyLogicAI/Debug`, qui contient bien 14 fichiers.

---

## 7. Modes de jeu

| Élément | Rôle |
|---|---|
| `GameMode` (protobuf) | mode demandé au front |
| `GameModeConfig` | configuration Unity d'un mode |
| `GameModeConfigList` | liste des modes disponibles |
| `GameSceneSO` | scène associée |
| `GameDataConverter` | conversion mode → `GameData` |
| `DevFlowGameTypes` | modes de debug |
| `GameFeatureFlags` | `Custom1v1`, `Pvp2v2`, `Custom2v2`, `FreeUnitRotation` |

`RGameSingleton` conserve `_availableGameModes`, `_devGameModeConfig` et
`_smokeTestGameModes`.

---

## 8. Limites

- Le thread de simulation est prouvé par les champs et les méthodes, pas par
  une trace d'exécution.
- L'ordre exact des systèmes dans `InitSystems` est **prouvé** : voir
  [`../systems/fonctions/01_initsystems.md`](../systems/fonctions/01_initsystems.md)
  (31 systèmes, appel `0x183DE1510`).
- Le format des `SimFrameComponentBuffers` et le décodage flatbuffer ne sont
  pas documentés ici : voir [`../HDRP/02_simulation_native.md`](../HDRP/02_simulation_native.md).
- Le comportement de l'IA dépend de `aiprogram.dll` et de `fuzzylogicai.dll` ;
  `RGame` ne fournit que le pont et les données.
- Les modes de jeu et leurs règles exactes sont dans les tables et les
  `GameModeConfig`, pas dans `RGameInstance`.

Voir [`12_echecs_limites_et_questions.md`](12_echecs_limites_et_questions.md).

**Pour approfondir** : le détail de l'IA (règles floues, profils, décision),
du pathfinding et des collisions est dans
[`../IA_Navigation_Collisions/README.md`](../IA_Navigation_Collisions/README.md).
