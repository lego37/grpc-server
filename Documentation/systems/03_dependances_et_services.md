# 03 — Dépendances et services

**Rôle** : matrice `système → service → ce qu'il lit / ce qu'il produit`, pour
savoir quoi initialiser avant quoi et quoi patcher sans casser le reste.

**Niveau** : **prouvé** (constructeurs et handlers désassemblés).

---

## 1. Le contrat d'injection

Tous les systèmes reçoivent un seul objet : `IGameDependenciesProvider`
(`Uncapped/IGameDependenciesProvider.cs`). Il expose **48 propriétés** :

| Catégorie | Propriétés |
|---|---|
| Simulation | `Simulation`, `PresentationTime`, `PresentationComponentBuffers`, `Replay` |
| Unités | `UnitManager`, `UnitSelector`, `AIManager`, `MatchDataManager` |
| Carte | `MapManager`, `MapSystem`, `MinimapManager`, `MinimapPool`, `FogOfWarManager` |
| Services | `ServiceManager`, `Scheduler`, `EventHandleManager`, `SignalRouter` |
| Systèmes exposés | `MapSystem`, `TechSystem`, `KillStreakSystem`, `EmoteSystem`, `SpraySystem`, `DirectionalSectorQuery`, `RepresentativeQuery` |
| Rendu / VFX | `VisualEffectManager`, `VisualEffectPool`, `RangePreviewPool`, `MinimapPool`, `CameraController`, `CameraServiceProvider` |
| Audio | `AudioManager`, `AudioSourceManager`, `AnnouncerManager`, `MusicManager`, `CadenceManager` |
| Assets / config | `GlobalConfig`, `ClientGlobalConfig`, `Cosmetics`, `StaticTables` (via config), `MaterialInstancePool`, `GameObjectPool` |
| UI | `GameUIRoot`, `CanvasUIRoot`, `PointerChecker` |
| Divers | `GlobalSharedCache`, `CrashReporter`, `ApplicationQuitting`, `ArmyColorsManager` |

Un système ne reçoit **jamais** un autre système directement : il passe par une
**interface de requête** (`IDirectionalSectorQuery`, `IRepresentativeQuery`) ou
par `ISystemAccessor.GetSystem<T>()`.

---

## 2. Matrice

| Système | Services injectés | Lit | Produit |
|---|---|---|---|
| `DirectionalSectorSystem` | `PresentationTime`, `UnitManager`, `Simulation`, `PresentationComponentBuffers`, `ClientGlobalConfig` | `SimCommand`, positions, `EntityState` | secteurs, `Rep`, hash de situation |
| `RepresentativeSystem` | `DirectionalSectorQuery`, `ClientGlobalConfig`, `EventHandleManager`, `UnitManager`, `Simulation`, `SignalRouter` | `Rep`, `IEventOwner` | `_activeRep`, transferts d'événements |
| `MapSystem` | `Simulation`, `MapManager`, `ArmyColorsManager`, `ClientGlobalConfig` | `MapFrame`, `Ore`, `ResourceBuildingData` | `MapBaseFund`, `MapTechBuilding`, perspective |
| `FundSystem` | `MapSystem`, `Simulation`, `UnitManager`, `StaticGameData` | fonds de base, `Ore` | `SetRemainingResources` |
| `SpawnWorkerSystem` | `MapSystem`, `ArmyColorsManager`, `Simulation`, `GlobalConfig` | `ResourceBuildingData`, positions | `ProgressBarCustomPass.RenderData` |
| `ExpansionCreatedSystem` | `SignalRouter`, `Simulation`, `UnitManager` | `ResourceBuildingData` | `ExpansionBuiltSignal` |
| `ActivationSystem` | `Simulation`, `UnitManager`, `GlobalConfig` | `EntityState`, progression | barres d'activation |
| `HealthSystem` | `Simulation`, `PresentationComponentBuffers`, `SignalRouter` | PV, labels | barres de vie |
| `UnitFadeSystem` | `Simulation`, `SignalRouter`, `PresentationLabelCache`, `PresentationComponentBuffers` | labels, matériaux | facteurs de fondu |
| `TechSystem` | `Simulation`, `MapSystem`, `GlobalConfig` | `TechInfo`, `HeadQuarters` | `ResearchStarted/Completed`, barres |
| `SelectionCircleSystem` | `UnitSelector`, `Simulation`, `UnitManager` | sélection, cible | visuels de cercle |
| `KillStreakSystem` | `UnitManager`, `SignalRouter` | coups létaux | `StreakData`, événements de série |
| `UnitInterpolationSystem` | `Simulation`, `UnitManager`, `PresentationTime`, `ServiceManager`, `PresentationComponentBuffers` | positions/rotations, `EntityConfig` | transforms lissés |
| `TimeSystem` | `PresentationTime`, `SignalRouter` | `GameSpeedChangedSignal` | `SetTimeScale` sur les présentateurs |
| `TimelineSystem` | `EventHandleManager`, `PresentationTime`, `SignalRouter` | `PlayableDirector` | vitesse des timelines |
| `RangePreviewSystem` | `Simulation`, `UnitManager`, `GlobalConfig`, `RangePreviewPool`, `PresentationComponentBuffers` | labels d'unité, placement | décalques de portée |
| `BalanceOfPowerSystem` | `AnnouncerManager`, `Simulation`, `UnitManager` | `BalanceOfPower` | alertes d'annonceur |
| `FixedRotationSystem` | — (délégué) | `FixedRotationComponent` | rotations fixes |
| `CapacitySystem` | `Simulation`, `SignalRouter` | capacité | `CapacityBarView.UpdateVisual` |
| `TracerSystem` | `PresentationTime`, `Simulation`, `UnitManager`, `SignalRouter` | `TracerEvent` | impacts (via `VisualEffectManager`) |
| `LightSystem` | `Simulation`, `PresentationTime`, `SignalRouter` | `ValidatedLightSignal` | `Light.enabled` |
| `InstancedVFXSystem` | `PresentationTime`, `Simulation`, `VisualEffectPool`, `EventHandleManager`, `PresentationComponentBuffers` | signaux VFX | `VisualEffect.Play(VFXEventAttribute)` |
| `LargeGroupAudioSystem` | `DirectionalSectorQuery`, `AudioSourceManager`, `GameObjectPool`, `PresentationTime`, `Simulation`, `GlobalConfig` (table) | secteurs, positions | `SectorAudioOwner` |
| `EmoteSystem` | `ClientGlobalConfig`, `Simulation`, `ServiceManager`, `GameUIRoot` | `EmoteSignal` | `UIEmoteDisplay.Show` |
| `SpraySystem` | `ClientGlobalConfig`, `GameObjectPool`, `Simulation`, `GlobalConfig` | `SpraySignal` | sprays + fade |
| `ConditionStatsTrackingSystem` | `Simulation`, `UnitManager`, `StaticGameData` | événements, unités | compteurs |
| `LightLimiterSystem` | `SignalRouter`, `Simulation` | `LightRequestSignal`, priorités | `ValidatedLightSignal` |
| `DeathSpawnPrefabSystem` | `GameObjectPool`, `Simulation` | `SpawnPrefabSignal` | prefabs de mort |
| `DynamicResolutionSystem` | `GlobalConfig` | temps GPU | échelle de résolution |
| `PresentationLabelsSystem` | `Simulation`, `PresentationLabelCache`, `UnitManager`, `PresentationComponentBuffers` | labels | cache courant/précédent |
| `FrameRateLimiterSystem` | `Simulation`, `VariableRegister` | variables VSync/frame rate | `Application.targetFrameRate` |
| `DebugDrawSystem` | — | `DebugDrawPopupTextSignal` | textes de debug |
| `ProfilingSystem` | `Simulation` | `ProfilerRecorder` | CSV |

---

## 2.1 Signaux consommés (payload exact)

| Signal | Champs | Système consommateur |
|---|---|---|
| `AddTimePresenterSignal` | `ITimePresenter TimePresenter` | `TimeSystem` |
| `RemoveTimePresenterSignal` | `ITimePresenter TimePresenter` | `TimeSystem` |
| `GameSpeedChangedSignal` | `float GameSpeed` | `TimeSystem`, `MapSystem` |
| `LocalArmyChangedSignal` | `uint ArmyId`, `uint AllianceId`, `bool PerspectiveChanged`, `Perspective Perspective` | `MapSystem`, `FundSystem`, `SpawnWorkerSystem`, `TimeSystem` |
| `CosmeticArmyColorsLoadedSignal` | `uint ArmyId`, `CosmeticArmyColors ArmyColors` | `MapSystem` |
| `ExpansionBuiltSignal` | `uint EntityId` | `MapSystem`, objectifs |
| `CapacityInitializedSignal` | `CapacityComponent CapacityComponent` | `CapacitySystem` |
| `CapacityReleaseSignal` | `CapacityComponent CapacityComponent` | `CapacitySystem` |
| `HealthComponentInitializedSignal` | `uint EntityId`, `HealthComponent HealthComponent` | `HealthSystem` |
| `HealthPresenterInitializedSignal` | `uint EntityId`, `HealthPresentationLabelCondition[] Timeline`, `IntKey<PresentationLabel> ImmunityLabel`, `IntKey<PresentationLabel> HitLabel` | `HealthSystem` |
| `PerspectiveArmyColorsChangedSignal` | (vide) | `HealthSystem` |
| `RegisterKillStreakSignal` | `IntKey<UnitType> TargetUnitType` | `KillStreakSystem` |
| `RegisterTimelineSignal` | `IEventOwner EventOwner` | `TimelineSystem` |
| `LightRequestSignal` | `Light Light`, `float? Duration`, `uint EntityId`, `int Priority` | `LightLimiterSystem` |
| `ValidatedLightSignal` | `Light Light`, `float? Duration`, `uint OwnerId` | `LightSystem` |
| `RegisterEmoteSignal` / `UnregisterEmoteSignal` | `UIEmoteDisplay EmoteDisplay` | `EmoteSystem` |
| `EmoteSignal` | `SimPlayer Player`, `uint Index` | `EmoteSystem` |
| `SpraySignal` | `SimPlayer SprayPlayer`, `Vector3 Position` | `SpraySystem` |
| `SpawnPrefabSignal` | `DeathSpawnPrefabEventConfig EventConfig`, `IEventOwner EventOwner`, `Vector3? Velocity` | `DeathSpawnPrefabSystem` |
| `AddPresentationLabelSignal` | `uint EntityId`, `CachedLabel<PresentationLabelType> Label` | `PresentationLabelsSystem` |
| `ToggleDynamicResolutionTuningSignal` | (vide) | `DynamicResolutionSystem` |
| `DebugDrawPopupTextSignal` | `string Text`, `Vector3 StartPos` | `DebugDrawSystem` |

**Preuves** : `DiffableCs/RGame/Uncapped/Signals/*.cs` (champs et offsets) +
constructeurs des systèmes (abonnements).

---

## 3. Ordre d'initialisation des dépendances

```text
[1] RGameSingleton : Simulation, ServiceManager, UnitManager, SignalRouter,
    EventHandleManager, PresentationTime, PresentationComponentBuffers,
    PresentationLabelCache, VariableRegister, GlobalConfig
[2] RGameInstance.Init(unitManager, simulation, serverManager)
[3] RGameInstance.InitSystems(deps)
      -> chaque constructeur lit deps et s'abonne
[4] Simulation.CreateGame -> GameCreatedEvent
      -> les systèmes qui attendent la carte s'initialisent (MapSystem, TechSystem)
[5] par frame : FrameUpdatedEvent -> UnitManager events -> ProcessUpdate
```

**Conséquence** : un système qui lit `deps.MapSystem` avant l'étape `[4]` obtient
un objet **construit mais vide** ; c'est pour cela que `MapSystem` fait son init
dans `Sim_FrameUpdatedEvent` (première frame).

---

## 4. Dépendances fortes (à ne pas casser)

| Dépendance | Pourquoi |
|---|---|
| `MapSystem` → `FundSystem`, `SpawnWorkerSystem`, `TechSystem` | sans `TryGetMapBaseFund`, pas de ressources ni de barres |
| `DirectionalSectorSystem` → `RepresentativeSystem` | sans `GetReps`, pas d'élection |
| `RepresentativeSystem` → `EventHandleManager` | sans `TransferEventHandle`, les VFX restent sur l'ancien représentant |
| `PresentationLabelsSystem` → `UnitFadeSystem`, `HealthSystem` | labels de la frame précédente |
| `LightLimiterSystem` → `LightSystem` | sans validation, lumières non budgétées |
| `TimelineSystem` → `IPresentationTime` | vitesse des cinématiques |
| `UnitInterpolationSystem` → `TransformAccessArray` | sans `EnsureJobsComplete`, crash |

---

## 5. Ce que chaque système expose aux autres

| Système | Interface publique | Consommateur |
|---|---|---|
| `DirectionalSectorSystem` | `IDirectionalSectorQuery` | `RepresentativeSystem`, `LargeGroupAudioSystem` |
| `RepresentativeSystem` | `IRepresentativeQuery` | audio, VFX, UI |
| `MapSystem` | `TryGetMapBaseFund`, `GetAllianceMapTechBuildings`, `GetMapPerspective` | `FundSystem`, `SpawnWorkerSystem`, `TechSystem` |
| `TechSystem` | `ResearchStarted`, `ResearchCompleted` | UI, objectifs |
| `KillStreakSystem` | `GetKillStreakData`, `ProcessUnitData` | UI, annonces |
| `ConditionStatsTrackingSystem` | `Total*`, `Unit*` | `ObjectiveFramework` |
| `TimeSystem` | `AddTimePresenterSignal` | VFX, tweens |
| `PresentationLabelsSystem` | `PresentationLabelCache` | fondu, santé, représentants |
| `DebugDrawSystem` | `RequestPopupText` | outillage |

---

## 6. Vérifications

```powershell
cd 'E:\Battle Aces (Beta)\work\serveur\analysis'
python -u _method_index.py RGameInstance.InitSystems
python -u _sys_extract.py MapSystem
python -u _sys_extract.py FundSystem
```

Attendu : les `TypeInfo` de dépendances apparaissent dans chaque constructeur.

---

## 7. Voir aussi

- [`01_cartographie_stack.md`](01_cartographie_stack.md)
- [`02_contrat_et_ordre.md`](02_contrat_et_ordre.md)
- [`../RGame/03_services_et_composition.md`](../RGame/03_services_et_composition.md)