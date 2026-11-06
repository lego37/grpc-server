# 03 — Événements et `EventOwner`

**Rôle** : documenter le pipeline d'événements qui déclenche les VFX :
`EventCollection` → `EventConfigAsset` → `UnitStateEvent` → `EventData`, puis
`EventRunner` → `EventContext` → `IEvent.Trigger`.

Preuves : `EventCollection.cs`, `EventConfigAsset.cs`, `UnitStateEvent.cs`,
`EventRunner.cs`, `EventOwnerComponent.cs`, `EventContext.cs`,
`IEventHandle.cs`, `EventHandleManager.cs`, `EventRequirementTable.asset`,
`EventCollectionTable.asset`.

---

## 1. Données

### 1.1 `EventCollectionTable` / `EventCollection`

```csharp
public class EventCollection : IntegerElement<EventCollection, EventCollectionTable>
{
    public IntKey<EventCollectionLabel>[] Labels;   // +0x18
    public string Comment;                          // +0x20
    public AssetReference EventConfigAsset;         // +0x28
}
```

`EventCollectionTable.asset` contient **34** `EventConfigAsset` (et 50 ids avec
les labels). Exemples :

```yaml
- _id: 6
  Labels: [{ _id: 10 }]
  Comment: HQ Cosmetic - Default
  EventConfigAsset: { m_AssetGUID: c01f42a917ab1dd479743fd499cb3b68 }
- _id: 8
  Labels: [{ _id: 13 }]
  Comment: HQ Death - Default
  EventConfigAsset: { m_AssetGUID: c185a20fb3339384faccdb8fea9369fd }
- _id: 31
  Comment: Generic HitBy Effect - Bullets
  EventConfigAsset: { m_AssetGUID: 716c82bcd4b68da4f82d24a3a11d0963 }
```

`EventCollectionLabel` sert à filtrer (cosmétique, faction, état).

### 1.2 `EventConfigAsset`

```csharp
public class EventConfigAsset : ScriptableObject
{
    public UnitStateEvent[] Events;   // +0x18
}
```

### 1.3 `UnitStateEvent`

```csharp
public class UnitStateEvent
{
    public IntKey<EventRequirementElement> EventRequirement; // +0x10
    public EventRequirementElement CustomRequirement;        // +0x18
    public IUnitEventData EventData;                         // +0x20
    public bool OnceInALifeTime;                             // +0x28
    public EventRequirementElement ResolveEventRequirement();
}
```

Exemple réel (`HQ-Events-Default.asset`) :

```yaml
Events:
- EventRequirement: { _id: 48 }
  CustomRequirement: { _id: 1, Name: ..., Conditions: [] }
  EventData: { rid: 6406977575760166913 }
  OnceInALifeTime: 0
```

### 1.4 `EventData` (types concrets)

| Type | Classe | Champs principaux |
|---|---|---|
| Play VFX | `VisualEffectEventConfig` | `AttachTo`, `_visualEffects[]`, `Properties[]` |
| Play Instanced VFX | `InstancedVFXEventConfig` | `Data { VFX, RootLabel, Delay, PlayAfterDead }` |
| Tracer | `TracerEffectEventConfig` | `AttachTo`, `VolleyCount`, `UseFOV`, `HalfFOV`, `_muzzleEffect`, `_tracerEffect`, `_impactEffect`, `Data` |
| Material Swap | `MaterialSwapEventConfig` | `FactionConfigs[].MaterialSwaps[]` |
| Change Shader Property | `MaterialPropertyEffectEventConfig` | `MaterialProperty`, `Duration`, `StretchToFit` |
| Spawn Prefab | `SpawnPrefabEventConfig` | `PrefabChoices`, `Lifetime`, `Properties[]` |
| Audio | `AudioEventConfig` | `AttachTo`, `AudioContainer`, `AudioChannelType`, `SoundEventType` |
| List | `EventDataList` | `Events[]` |
| Start/Stop looping | `StartStopLoopingEvent` | `StartEventDataBlocking`, `LoopingEventData`, `StopEventData` |
| Clear Rooted VFX | `ClearAttachedVFXEventConfig` | `Data { RootLabel, Delay }` |

---

## 2. Runtime

### 2.1 `EventOwnerComponent`

```csharp
public class EventOwnerComponent : AbstractEventOwnerComponent, IEventOwnerComponent
{
    public UnitStateEvent[] Events;                       // +0x98
    public IntKey<EventCollection>[] EventCollections;    // +0xA0
    private MaterialPropertyEffectComponent _materialPropertyEffectComponent; // +0xA8
    private EventOwnerAnimationComponent[] _animationComponents;              // +0xB0
    private VisualEffect[] _childVisualEffects;                                // +0xE0
    // ...
    public void Init(IEventOwner parentOwner, IGameDependenciesProvider deps);
    public void RegisterEvents();
    public EventRunner EventRunner { get; }
    public void UpdatePerspectiveArmyColors();
}
```

`RegisterEvents()` charge les `EventCollections` (Addressables) et enregistre
les événements auprès de l'`EventRunner`.

### 2.2 `EventRunner`

```csharp
public class EventRunner : IInjectEventOwner, IInjectGameDependencies
{
    public void TriggerStateEvents(Nullable<EntityState> from, EntityState to, bool isInitialize);
    public void TriggerHitEvents(HitEventContextData hitEventData);
    public void TriggerInteractionEvents(InteractionType interaction);
    public void TriggerKillStreakEvents();
    public void TriggerLabelEvents(bool isInitialize);
    public void TriggerArmyColorChangedEvents();
    public void TriggerAssetCreationEvents();
    public void TriggerTimelineSingleLabelEvent(CachedLabel<PresentationLabelType> label);
    public bool RegisterRequirementEvents(IntKey<EventCollection>[] tableEntries);
    public bool RegisterRequirementEvents(UnitStateEvent[] events);
}
```

### 2.3 `EventContext`

```csharp
public class EventContext : IDisposable
{
    public Id EventOwnerId;                       // +0x18
    public IGameDependenciesProvider Dependencies; // +0x20
    public Nullable<float> KnownDuration;         // +0x28
    public Nullable<Vector3> PositionOverride;    // +0x30
    public Nullable<Quaternion> RotationOverride; // +0x40
    public Transform ParentTransformOverride;     // +0x58
    public IEventOwner EventOwner { get; }
    public void AddContextData<T>(ref T customData);
    public T FindData<T>();
    public void ShareData(EventContext receiver);
}
```

### 2.4 `IEventHandle` / `EventHandleManager`

```csharp
public interface IEventHandle : IDisposable
{
    void Start(EventContext ctx);
    void Update(EventContext ctx);
    void LateUpdate(EventContext ctx);
    bool IsDone(EventContext ctx);
    void EndAndRelease(EventContext ctx);
    void OwnerTransfer(EventContext ctx);
    bool RepresentativeOnly();
    void UpdateInterrupted(EventContext ctx);
}
```

`EventHandleManager` :

```csharp
public void Init(IGameDependenciesProvider deps);
public void RegisterToUseEvent(IEventOwner owner);
public void TriggerUpdatableAndMonitorRequirement(IUnitLoopingEventData persistentEvent, EventContext ctx);
public void ReleaseEvent(Id eventOwnerId, IEvent eventKey, bool isInterrupt);
public bool IsEventDone(Id eventHandleId, EventContext ctx);
public IEnumerator<float> ProcessUpdate();
public IEnumerator<float> ProcessLateUpdate();
```

---

## 3. Flux détaillé

```text
EventOwnerComponent.Init
  -> EventCollections -> AssetMemoryExtension.LoadEventCollection
       -> EventConfigAsset.Events
       -> EventRunner.RegisterRequirementEvents

Simulation (state/hit/label/timeline)
  -> EventRunner.TriggerStateEvents / TriggerHitEvents / ...
       -> UnitStateEvent.EventData.Trigger(EventContext)
            -> VisualEffectEventConfig.Trigger
            -> InstancedVFXEventConfig.Trigger
            -> TracerEffectEventConfig.Trigger
            -> MaterialSwapEventConfig.Trigger
            -> MaterialPropertyEffectEventConfig.Trigger
```

### 3.1 VFX « attaché » vs « global »

`VisualEffectEventConfig` choisit selon `AttachTo` :

```text
if AttachTo == 0:
    owner.OwnerPlayVFX(VisualEffectManager, vfx, ...)
else:
    VisualEffectManager.PlayLocalVisualEffect(vfx, armyColors)
```

`IEventOwner.OwnerPlayVFX` est implémenté par `Unit`, `AbstractEventOwnerComponent`,
`ObjectiveOwner`, `MenuObjectiveOwner`, `SectorAudioOwner`.

---

## 4. Exemple de données réel

Extrait de `HQ-Events-Default.asset` :

```yaml
- rid: 5945662286187462676
  type: {class: VisualEffectEventConfig, ns: Uncapped, asm: RGame}
  data:
    _attachTo: {fileID: 0}
    AttachTo: {_id: 9}
    _visualEffects:
    - {fileID: 6514724804207875695, guid: 2a9cb7b0805e64f458310d1cf71b0b76, type: 2}
    Properties: []
- rid: 4870204536688214017
  type: {class: EventDataList, ns: Uncapped, asm: RGame}
  data:
    Events:
    - {rid: 645431456906608723}
    - {rid: 645431456906608724}
```

`guid` = prefab `VisualEffect` ; `_id` de `AttachTo` = `TransformLabel`.

---

## 5. Pièges

| Piège | Réalité |
|---|---|
| `EventCollection` = prefab | table → `EventConfigAsset` |
| `UnitStateEvent.EventData` = enum | c'est un `IUnitEventData` polymorphe (`SerializeReference`) |
| `VisualEffect` sérialisé par nom | par `{fileID, guid}` |
| `EventRunner` = MonoBehaviour | classe pure, injectée |
| `EventHandleManager` = un simple dict | il gère update/late-update et interruptions |
| `OnceInALifeTime` = une fois par frame | une fois par **vie** de l'unité |

## 6. Vérifications

```powershell
cd 'E:\Battle Aces (Beta)\work\serveur\analysis'
python -u il2cpp_disasm.py 0x183BB6940 0x183BB8410 0x183BE5670 0x183BE5720
Select-String -Path '_catalog_guid_addr.tsv' -Pattern 'EventCollectionTable'
```

Voir aussi : [04_visual_effect_manager_et_pool.md](04_visual_effect_manager_et_pool.md),
[fonctions/01_event_pipeline.md](fonctions/01_event_pipeline.md).