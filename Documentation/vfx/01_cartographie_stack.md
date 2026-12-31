# 01 — Cartographie de la stack VFX

**Rôle** : lister tous les composants VFX, du système d'événements au rendu,
avec leur rôle et leurs dépendances.

---

## 1. Couches

```text
Données (ScriptableObjects / assets)
  EventCollectionTable / EventCollection
  EventConfigAsset / UnitStateEvent
  VisualEffectEventConfig / InstancedVFXEventConfig /
  TracerEffectEventConfig / MaterialSwapEventConfig /
  MaterialPropertyEffectEventConfig / SpawnPrefabEventConfig /
  AudioEventConfig / EventDataList / StartStopLoopingEvent
  EntityConfig (par unité)
  VisualEffect (prefab)
  Material / MaterialPropertyTweenDefinition / ShaderGraph

Système d'événements (runtime)
  EventOwnerComponent (par unité)
  EventRunner
  EventContext / IEventOwner / IEventHandle / EventHandleManager
  EventRequirement / LabelFilterPrereq / HitEventRequirement

Managers et pools
  VisualEffectManager (singleton de dépendances, +0x188)
  VisualEffectPool : Pool<VisualEffect>
  ActiveVisualEffect / LoopVFXHandle
  IVisualEffectPool / IVisualEffectEventProperty
  UnsafeGenericPool<ActiveVisualEffect> / UnsafeGenericPool<LoopVFXHandle>

Systèmes de jeu (IGameplaySystem)
  InstancedVFXSystem : ILateUpdateGameSystem
  TracerSystem : ILateUpdateGameSystem
  EmoteSystem / SpraySystem
  RepresentativeSystem / PresentationLabelsSystem / TimelineSystem
  SelectionCircleSystem / RangePreviewSystem / UnitFadeSystem
  DirectionalSectorSystem / DeathSpawnPrefabSystem
  LightSystem / LargeGroupAudioSystem

Signaux
  RootedVFXSignal / LooseVFXSignal / PrewarmVFXSignal / ClearRootedVFXSignal
  EmoteSignal / RegisterEmoteSignal / UnregisterEmoteSignal
  SpraySignal / SprayStartInputSignal / SprayCooldownSignal
  GameSpeedChangedSignal

Rendu / UI
  VisualEffect (Unity VFX Graph)
  VFXAttachBinder / VFXEndpointAttachBinder / VFXAnimationClipBinder
  DecalProjector / GroundDecalController / SprayFadeController
  MaterialPropertyEffectComponent
  UIEmoteDisplay / EmoteDisplayVM / UIPerformEmoteButton
  Shaders UI Particle * / SG_UIHologram
```

---

## 2. Types et responsabilités

| Type | Fichier | Rôle |
|---|---|---|
| `EventCollection` | `EventCollection.cs` | entrée de table (`IntKey<EventCollection>`) + `EventConfigAsset` |
| `EventConfigAsset` | `EventConfigAsset.cs` | `UnitStateEvent[]` sérialisés |
| `UnitStateEvent` | `UnitStateEvent.cs` | `{ EventRequirement, CustomRequirement, EventData, OnceInALifeTime }` |
| `EventRunner` | `EventRunner.cs` | enregistre et déclenche les événements |
| `EventOwnerComponent` | `EventOwnerComponent.cs` | événements + `EventCollections` + VFX enfants d'une unité |
| `EventHandleManager` | `EventHandleManager.cs` | cycle de vie des `IEventHandle` |
| `VisualEffectEventConfig` | `VisualEffectEventConfig.cs` | joue un `VisualEffect[]` |
| `InstancedVFXEventConfig` | `InstancedVFXEventConfig.cs` | VFX instancié GPU (`GraphicsBuffer`) |
| `TracerEffectEventConfig` | `TracerEffectEventConfig.cs` | muzzle/tracer/impact |
| `MaterialSwapEventConfig` | `MaterialSwapEventConfig.cs` | échange de matériaux |
| `MaterialPropertyEffectEventConfig` | `MaterialPropertyEffectEventConfig.cs` | tween de propriété shader |
| `SpawnPrefabEventConfig` | `SpawnPrefabEventConfig.cs` | prefab générique (VFX, décalque…) |
| `VisualEffectManager` | `VisualEffectManager.cs` | pool + lecture des VFX |
| `ActiveVisualEffect` | `ActiveVisualEffect.cs` | instance active + handle |
| `LoopVFXHandle` | `LoopVFXHandle.cs` | handle d'un VFX looping |
| `InstancedVFXSystem` | `InstancedVFXSystem.cs` | VFX instanciés GPU par frame |
| `TracerSystem` | `TracerSystem.cs` | tracers, hits, impacts |
| `EmoteSystem` | `EmoteSystem.cs` | emotes par armée |
| `SpraySystem` | `SpraySystem.cs` | sprays au sol |
| `GroundDecalController` | `GroundDecalController.cs` | fade d'un `DecalProjector` |
| `SprayFadeController` | `SprayFadeController.cs` | fade + release d'un spray |
| `MaterialPropertyEffectComponent` | `MaterialPropertyEffectComponent.cs` | applique les tweens aux `Renderer` |

---

## 3. Signaux

| Signal | Champs | Consommateur |
|---|---|---|
| `RootedVFXSignal` | `VFX`, `Root`, `SimID`, `EventOwnerId`, `OwnerConfig`, `Delay`, `AllowPostDead`, `Direction`, `Speed`, `Lifetime`, `Target`, `Endpoint` | `InstancedVFXSystem.OnRootedVFXEvent` |
| `LooseVFXSignal` | `VFX`, `Position`, `Direction`, `HitMaterial`, `Speed`, `Lifetime`, `Radius` | `OnLooseVFXEvent` |
| `PrewarmVFXSignal` | `VFX` | `OnPrewarmVFXEvent` |
| `ClearRootedVFXSignal` | `SimId`, `EventOwnerId`, `Root`, `Delay` | `OnClearVFXEvent` |
| `EmoteSignal` | (voir `EmoteCommand`) | `EmoteSystem.TriggerEmote` |
| `SpraySignal` | (voir `SprayCommand`) | `SpraySystem.OnSpray` |
| `GameSpeedChangedSignal` | timeScale | `InstancedVFXSystem.OnGameSpeedChanged` |

---

## 4. Dépendances

```text
EntityConfig
  └─> EventOwnerComponent (instance)
        ├─ EventCollections : IntKey<EventCollection>[]
        │     └─ EventCollectionTable -> EventConfigAsset (Addressables)
        │           └─ UnitStateEvent -> EventData
        │                 ├─ VisualEffectEventConfig
        │                 │     ├─ VisualEffect[] (prefab)
        │                 │     └─ IVisualEffectEventProperty[]
        │                 ├─ InstancedVFXEventConfig
        │                 │     └─ RootedVFXSignal -> InstancedVFXSystem
        │                 ├─ TracerEffectEventConfig -> TracerSystem
        │                 ├─ MaterialSwapEventConfig -> MaterialPropertyEffectComponent
        │                 └─ MaterialPropertyEffectEventConfig -> MaterialPropertyEffectComponent
        ├─ EventRunner -> EventHandleManager
        └─ _childVisualEffects : VisualEffect[]
              └─ VisualEffectManager

VisualEffectManager
  ├─ IVisualEffectPool (VisualEffectPool)
  ├─ ClientGlobalConfigDefinition
  ├─ GameServerIntegration
  └─ ProcessUpdate -> ReclaimVisualEffects

InstancedVFXSystem
  ├─ IPresentationTime / Simulation
  ├─ IVisualEffectPool
  ├─ EventHandleManager
  ├─ PresentationComponentBuffers
  └─ VFXAttachBinder / VFXEndpointAttachBinder
```

---

## 5. Ce qui n'est **pas** dans la stack

- pas de système VFX « global » unique : trois chemins (`VisualEffectManager`,
  `InstancedVFXSystem`, `TracerSystem`) ;
- pas de particules legacy pour le gameplay : `ParticleSystem` n'est utilisé
  que dans quelques prefabs/UI ; le gameplay utilise **VFX Graph** ;
- pas de VFX dans les scènes de menu : les VFX de map sont dans les scènes de
  map (`RGame1v1`, `RGame2v2`, ...) ; les VFX UI sont dans les prefabs ;
- pas de synchronisation réseau des VFX : ils sont **présentationnels**,
  rejoués localement à partir de l'état de simulation.

---

## 6. Voir aussi

- [02_flux_execution.md](02_flux_execution.md) — ordre d'exécution.
- [03_evenements_et_eventowner.md](03_evenements_et_eventowner.md) — événements.
- [04_visual_effect_manager_et_pool.md](04_visual_effect_manager_et_pool.md) — manager.
- [05_instanced_vfx_et_binders.md](05_instanced_vfx_et_binders.md) — GPU.