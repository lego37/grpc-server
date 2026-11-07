# 01 — Cartographie de la stack

**Rôle** : lister **tous** les composants, modules et systèmes impliqués dans
l'exécution des systèmes de gameplay, du point d'entrée au rendu.

**Niveau** : **prouvé** (sauf mention).

---

## 1. Couches

```text
Point d'entrée
  RGameSingleton
    └─ RGameInstance            (Init, InitSystems, ProcessUpdate, ProcessLateUpdate, ResetSystems)

Contrat
  IGameplaySystem / IUpdateGameSystem / ILateUpdateGameSystem / IJobUpdate
  ResetMode
  IRepresentativeQuery / IDirectionalSectorQuery / IDirectionalSectorRequirement

Sources de données
  Simulation                  (FrameUpdatedEvent, GameCreatedEvent, GameCompletedEvent,
                               SimulationShutdownEvent, GamePresentationStartedEvent,
                               SimFrames, SimPlayers, LocalPlayerArmyId)
  UnitManager                 (UnitsInitialized, UnitsDying, UnitsReleased,
                               Units, Reset, PrewarmUnitPool)
  ServiceManager              (FrontServer, GameServer, CurrentSeason, ProvingGrounds)
  SignalRouter                (86 signaux)
  EventHandleManager          (EventOwners, TransferEventHandle, ReleaseEvent)
  PresentationTime            (Now, NowUnmodified, Delta, DeltaUnmodified, TimeScale)
  PresentationComponentBuffers
  PresentationLabelCache
  EntityComponentBuffers / SimFrameComponentBuffers
  VariableRegister            (Variables : CapFrameRateInMenus, VSyncCount, ...)
  GlobalConfigDefinition / ClientGlobalConfigDefinition
  Addressables                (LargeGroupAudioTable, GlobalConfig)

Systèmes (31)
  (voir §3)

Sorties de présentation
  ProgressBarCustomPass       (Activation, Healthbar, Tech, SpawnWorker)
  RenderGraph + ComputeShader (RangePreview, DynamicResolution)
  Lights / AudioSourceManager / GameObjectPool / VisualEffectManager
  TransformAccessArray        (UnitInterpolation)

Moteur
  Unity 2022.3.40f1, HDRP, Burst, Collections (NativeArray/NativeHashMap),
  Physics (RaycastNonAlloc), Camera, PlayableDirector, LineRenderer,
  RenderPipelineManager.beginContextRendering, DynamicResolutionHandler
```

---

## 2. Le point d'entrée exact

| Élément | Rôle | Preuve |
|---|---|---|
| `RGameSingleton` | crée `RGameInstance` et les managers | `0x183DEA900` |
| `RGameInstance.Init` | reçoit `UnitManager`, `Simulation`, `ServiceManager` | `0x183DE1390` |
| `RGameInstance.InitSystems` | construit les 31 systèmes | `0x183DE1510` |
| `RGameInstance.ProcessUpdate` | boucle par frame | `0x183DE3A20` |
| `RGameInstance.ProcessLateUpdate` | late update + cercles | `0x183DE3CC0` |
| `RGameInstance.ResetSystems` | reset global | `0x183DE2810` |
| `RGameInstance.Dispose` | libération | `0x183DE2A30` |

Voir [`02_contrat_et_ordre.md`](02_contrat_et_ordre.md) pour le détail.

---

## 3. Les systèmes par famille

### 3.1 Économie et carte

| Système | Dépend de | Produit |
|---|---|---|
| `MapSystem` | `Simulation`, `MapManager`, `ArmyColorsManager` | fonds de base, bâtiments tech, perspective |
| `FundSystem` | `MapSystem`, `Simulation`, `UnitManager` | ressources restantes |
| `CapacitySystem` | `Simulation`, signaux | barres de capacité |
| `SpawnWorkerSystem` | `MapSystem`, `ArmyColorsManager`, HDRP pass | barres de production |
| `ExpansionCreatedSystem` | `Simulation`, `UnitManager` | `ExpansionBuiltSignal` |
| `TechSystem` | `Simulation`, `MapSystem`, HDRP pass | recherche, `ResearchStarted/Completed` |

### 3.2 Combat et états

| Système | Dépend de | Produit |
|---|---|---|
| `HealthSystem` | `Simulation`, `PresentationComponentBuffers`, labels | barres de vie |
| `ActivationSystem` | `Simulation` (`EntityState`), animations | barres d'activation |
| `KillStreakSystem` | `UnitManager.UnitsDying`, `EventOwner` | séries |
| `BalanceOfPowerSystem` | `Simulation`, `UnitManager`, `AnnouncerManager` | alertes |
| `DirectionalSectorSystem` | `Camera`, `Physics`, `Simulation` | secteurs + représentants |
| `RepresentativeSystem` | `DirectionalSectorQuery`, `EventHandleManager` | représentants |
| `ConditionStatsTrackingSystem` | `Simulation`, `StaticGameData` | compteurs d'objectifs |
| `DeathSpawnPrefabSystem` | `IGameObjectPool`, `DeathPrefabComponent` | débris/ragdolls |

### 3.3 Présentation et rendu

| Système | Dépend de | Produit |
|---|---|---|
| `UnitInterpolationSystem` | `Simulation`, `TransformAccessArray`, Burst | positions/rotations lissées |
| `FixedRotationSystem` | `FixedRotationComponent` | rotations fixes |
| `SelectionCircleSystem` | `UnitSelector`, `Simulation` | cercles de sélection |
| `RangePreviewSystem` | HDRP RenderGraph + Compute | décalques de portée |
| `UnitFadeSystem` | `PresentationLabelCache`, `MaterialPropertyEffectComponent` | fondus |
| `LightSystem` | `ValidatedLightSignal` | lumières |
| `LightLimiterSystem` | `RenderPipelineManager`, priorités | budget de lumières |
| `DynamicResolutionSystem` | HDRP `DynamicResolutionHandler`, `PerformanceDataKey` | résolution |
| `PresentationLabelsSystem` | `PresentationLabelCache` | cache de labels |
| `FrameRateLimiterSystem` | `VariableRegister`, `Application` | frame rate |
| `InstancedVFXSystem` | `IVisualEffectPool`, binders GPU | VFX instanciés |
| `TracerSystem` | `VisualEffectManager`, pools | tracers/impacts |

### 3.4 Temps, audio, social

| Système | Dépend de | Produit |
|---|---|---|
| `TimeSystem` | `IPresentationTime`, `SignalRouter` | propagation du time scale |
| `TimelineSystem` | `EventHandleManager`, `PlayableDirector` | vitesse des timelines |
| `LargeGroupAudioSystem` | `IDirectionalSectorQuery`, `AudioSourceManager`, `LargeGroupAudioTable` | audio de groupe |
| `EmoteSystem` | `UIEmoteDisplay`, `GameServerIntegration` | emotes |
| `SpraySystem` | `IGameObjectPool`, `SprayFadeController` | sprays |

### 3.5 Non enregistrés

| Système | Interfaces | Rôle |
|---|---|---|
| `DebugDrawSystem` | `IJobUpdate` | popups de debug (dev) |
| `ProfilingSystem` | `IUpdateGameSystem` | CSV de profiling |

---

## 4. Modules et bibliothèques

| Module | Usage dans les systèmes | Preuve |
|---|---|---|
| `Unity.Collections` | `NativeArray`, `NativeHashMap`, `NativeParallelMultiHashMap`, `NativeSparseDataSet`, `TransformAccessArray` | champs |
| `Unity.Burst` | 14 jobs de `UnitInterpolationSystem`, 3 de `DirectionalSectorSystem`, 1 de `LargeGroupAudioSystem` | `[BurstCompile]` |
| `Unity.Jobs` | `JobHandle`, `ScheduleBatchedJobs` | `ProcessUpdate` |
| `UnityEngine.Physics` | `RaycastNonAlloc` (secteurs) | `0x185123800` |
| `UnityEngine.Playables` | `PlayableDirector` | `TimelineSystem` |
| `UnityEngine.Rendering` | `RenderPipelineManager.beginContextRendering` | `LightLimiterSystem` |
| HDRP | `DynamicResolutionHandler`, `CustomPass`, `RenderGraph` | `0x184952810` |
| `Unity.Profiling` | `ProfilerRecorder` | `ProfilingSystem` |
| FlatBuffers | lecture `MapFrame`, `SimFrame`, `BalanceOfPower`, `TechInfo` | `__offset`/`GetUint` |
| Addressables | `AsyncAssetTables`, `AssetReferenceT<Material>` | `LargeGroupAudioSystem`, matériaux |

---

## 5. Ce qui n'est **pas** dans cette stack

- la **simulation** (`Simulation.dll` : ECS natif, pathfinding, collisions) ;
- les **dégâts** et la mort (natif) ;
- le **réseau gRPC** (`FrontServerIntegration`/`GameServerIntegration`,
  documentés dans [`../reseau_et_steam/`](../reseau_et_steam/README.md)) ;
- les **VFX/particules** (voir [`../vfx/`](../vfx/README.md)) ;
- l'**UI** (ViewModels, Doozy) — voir [`../ui_menus/`](../ui_menus/README.md).

---

## 6. Voir aussi

- [`02_contrat_et_ordre.md`](02_contrat_et_ordre.md) — ordre exact.
- [`03_dependances_et_services.md`](03_dependances_et_services.md) — matrice.
- [`services/README.md`](services/README.md) — les 31 fiches.