# 05 — `InstancedVFXSystem` et binders GPU

**Rôle** : documenter les VFX **instanciés** (un seul `VisualEffect` pour N
émetteurs, via `GraphicsBuffer`), leurs signaux et leurs binders.

Preuves : `InstancedVFXSystem.cs`, `VFXAttachBinder.cs`,
`VFXEndpointAttachBinder.cs`, `VFXAnimationClipBinder.cs`,
VA `0x183C28130` (ctor), `0x183C2AA70` (LateUpdate), `0x183C29BF0`
(`ExecuteRootedVFXSignal`), `0x183C2CD70` (`OnRootedVFXEvent`).

---

## 1. Champs

```csharp
public class InstancedVFXSystem : ILateUpdateGameSystem, IGameplaySystem
{
    private const int MaxExpectedVFXSignals = 2048;
    private const int MaxExpectedClearVFXSignals = 1024;
    private const int MaxExpectedVFXAttachTypes = 1024;

    private static int BufferID;          // propriétés VFX
    private static int EndpointBufferID;
    private static int DirectionID;
    private static int LifetimeID;
    private static int MaterialID;
    private static int PositionID;
    private static int UnitRadiusID;
    private static int VelocityID;

    private IPresentationTime _presentationTime;      // +0x10
    private Simulation _simulation;                   // +0x18
    private IVisualEffectPool _visualEffectPool;      // +0x20
    private EventHandleManager _eventHandlerManager;  // +0x28
    private PresentationComponentBuffers _presentationBuffers; // +0x30
    private List<LooseVFXSignal> _looseSignals;       // +0x38
    private List<RootedVFXSignal> _rootedSignals;     // +0x40
    private List<(RootedVFXSignal, DelayedVFXData)> _delayedRootSignals; // +0x48
    private List<ClearRootedVFXSignal> _activeClearSignals;   // +0x50
    private List<ClearRootedVFXSignal> _clearSignalsSwapBuffer; // +0x58
    private Dictionary<VisualEffect, EffectInstance> _instancedEffectsMap; // +0x60
    private List<EffectAttachBinding> _attachIDGenerators;     // +0x68
    private List<EffectEndpointAttachBinding> _endpointAttachIDGenerators; // +0x70
    private bool _dirtyTimeScale;                     // +0x78
    private List<ActiveBinding> _bindings;            // +0x80
    private List<ActiveEndpointBinding> _endpointBindings; // +0x88
}
```

### 1.1 `EffectInstance`

```csharp
private class EffectInstance
{
    public PoolObject<VisualEffect> Instance; // +0x0
    public VFXEventAttribute Event;           // +0x10
    public int AttachID;                      // +0x18
    public int EndpointAttachID;              // +0x1C
}
```

---

## 2. Signaux

```csharp
public struct RootedVFXSignal
{
    public VisualEffect VFX;          // +0x0
    public Transform Root;            // +0x8
    public uint SimID;                // +0x10
    public Id EventOwnerId;           // +0x14
    public EntityConfig OwnerConfig;  // +0x18
    public float Delay;               // +0x20
    public bool AllowPostDead;        // +0x24
    public Nullable<Vector3> Direction; // +0x28
    public Nullable<float> Speed;       // +0x38
    public Nullable<float> Lifetime;    // +0x40
    public Unit Target;               // +0x48
    public Vector3 Endpoint;          // +0x50
}

public struct LooseVFXSignal
{
    public VisualEffect VFX;          // +0x0
    public Vector3 Position;          // +0x8
    public Nullable<Vector3> Direction;  // +0x14
    public Nullable<int> HitMaterial;    // +0x24
    public Nullable<float> Speed;        // +0x2C
    public Nullable<float> Lifetime;     // +0x34
    public Nullable<float> Radius;       // +0x3C
}

public struct PrewarmVFXSignal { public VisualEffect VFX; }
public struct ClearRootedVFXSignal
{
    public uint SimId; public Id EventOwnerId; public Transform Root; public float Delay;
}
```

---

## 3. Constructeur — `0x183C28130`

```text
InstancedVFXSystem(deps):
    _presentationTime = deps.PresentationTime
    _simulation = deps.Simulation
    _visualEffectPool = deps.VisualEffectPool
    _eventHandlerManager = deps.EventHandleManager
    _presentationBuffers = deps.PresentationComponentBuffers
    initialiser les listes/maps
    signalRouter.Subscribe<RootedVFXSignal>(OnRootedVFXEvent)
    signalRouter.Subscribe<LooseVFXSignal>(OnLooseVFXEvent)
    signalRouter.Subscribe<PrewarmVFXSignal>(OnPrewarmVFXEvent)
    signalRouter.Subscribe<ClearRootedVFXSignal>(OnClearVFXEvent)
    signalRouter.Subscribe<GameSpeedChangedSignal>(OnGameSpeedChanged)
```

Le système est enregistré par `RGameInstance.InitSystems` (avec
`TracerSystem`, `EmoteSystem`, `SpraySystem`, etc.) et tourne en
`ILateUpdateGameSystem`.

---

## 4. `LateUpdate` — `0x183C2AA70`

```text
LateUpdate():
    UpdateVFXPlayRate()
    pour chaque (signal, delay) de _delayedRootSignals:
        ExecuteRootedVFXSignal(signal, delay)
    pour chaque RootedVFXSignal:
        ExecuteRootedVFXSignal(signal, null)
    pour chaque LooseVFXSignal:
        SetFloat/SetInt/Play(VFXEventAttribute)
    mettre à jour les binders:
        VFXAttachBinder.SetPositionDirectionFade(i, pos, fwd, moving, fade)
        VFXEndpointAttachBinder.SetEndpoint(i, endpoint)
        SetInvalid(i) pour les slots libres
```

### 4.1 `ExecuteRootedVFXSignal` — `0x183C29BF0`

```text
ExecuteRootedVFXSignal(signal, delay):
    effect = GetEffectInstance(signal.VFX)       // pool + VFXEventAttribute
    if signal.Direction.HasValue:
        effect.Event.SetVector3(DirectionID, signal.Direction.Value)
    if signal.Speed.HasValue:
        effect.Event.SetFloat(VelocityID, signal.Speed.Value)
    if signal.Lifetime.HasValue:
        effect.Event.SetFloat(LifetimeID, signal.Lifetime.Value)
    effect.Event.SetVector3(PositionID, signal.Root.position)
    effect.Instance.Value.Play(effect.Event)
```

`GetEffectInstance(vfx)` crée l'instance au premier usage, la réutilise ensuite,
et l'enregistre dans `_instancedEffectsMap`.

---

## 5. `VFXAttachBinder`

```csharp
public class VFXAttachBinder : VFXBinderBase, IDisposable
{
    public struct AttachData
    {
        public Vector3 Position; public float Moving;
        public Vector3 Forward;  public float Valid;
        public float FadeFactor;
    }

    public ExposedProperty BufferProperty;   // +0x28
    public ExposedProperty LifetimeProperty; // +0x30
    private int _bufferSize;                 // +0x38
    private GraphicsBuffer _buffer;           // +0x40
    private AttachData[] _data;               // +0x48
    private bool _dirty;                      // +0x50

    public int MaxInstances { get; }
    public void SetPositionDirectionFade(int index, Vector3 position, Vector3 forward,
                                         bool moving, float fadeFactor);
    public void SetInvalid(int index);
    public override void UpdateBinding(VisualEffect component);
}
```

- un `GraphicsBuffer` contient un tableau de `AttachData` ;
- `MaxInstances` = `_bufferSize` ;
- `UpdateBinding` pousse le buffer dans la propriété `BufferProperty` du VFX ;
- `LifetimeProperty` porte la durée de vie de chaque instance.

## 6. `VFXEndpointAttachBinder`

```csharp
public class VFXEndpointAttachBinder : VFXBinderBase, IDisposable
{
    public struct EndpointAttachData { public Vector3 Position; public float Valid; }
    public ExposedProperty BufferProperty;
    public ExposedProperty LifetimeProperty;
    private GraphicsBuffer _buffer;
    private EndpointAttachData[] _data;
    public void SetEndpoint(int index, Vector3 endpoint);
    public void SetInvalid(int index);
}
```

Utilisé pour les **extrémités** (ligne de faisceau, câble, tir) : un seul VFX
relie `N` paires de points.

## 7. `VFXAnimationClipBinder`

```csharp
public class VFXAnimationClipBinder : VFXBinderBase, IAnimationSyncControl
{
    public ExposedProperty AnimatedVfxProperty; // +0x28
    public void OnAnimationSyncStart();
    public void OnAnimationSyncUpdate(float animationValue);
    public void OnAnimationSyncEnd();
}
```

Synchronise une propriété VFX avec une animation (valeur normalisée).

---

## 8. Recette de reconstruction

```csharp
// 1. un seul VisualEffect instancié, N émetteurs
var binder = vfx.GetComponent<VFXAttachBinder>();
for (int i = 0; i < count; i++)
    binder.SetPositionDirectionFade(i, positions[i], forwards[i], moving, fade);

// 2. signal par unité
signalRouter.Publish(new RootedVFXSignal {
    VFX = vfxPrefab,
    Root = unit.transform,
    SimID = unit.SimEntityId,
    EventOwnerId = unit.EventOwnerId,
    OwnerConfig = unit.EntityConfig,
    Direction = direction,
    Speed = speed,
    Lifetime = lifetime,
});
```

Contraintes :

- `_bufferSize` doit être **supérieur ou égal** au nombre d'instances ;
- `SetInvalid` doit être appelé pour les slots libres ;
- ne pas dépasser `MaxExpectedVFXSignals` (2048) sans revoir les buffers.

---

## 9. Pièges

| Piège | Réalité |
|---|---|
| un `VisualEffect` par unité | un seul + `GraphicsBuffer` |
| `VFXAttachBinder` = simple script | il pousse un `GraphicsBuffer` |
| oublier `SetInvalid` | slots fantômes |
| dépasser `_bufferSize` | exception/index |
| `LateUpdate` = une fois | c'est un `IGameplaySystem`, pas un MonoBehaviour |
| confondre `Rooted` et `Loose` | `Rooted` suit un transform, `Loose` est mondial |

## 10. Vérifications

```powershell
cd 'E:\Battle Aces (Beta)\work\serveur\analysis'
python -u il2cpp_disasm.py 0x183C28130 0x183C2AA70 0x183C29BF0
python -u il2cpp_disasm.py 0x183C2CD70 0x183C2CED0 0x183C2CFB0
```

Voir aussi : [06_tracers_projectiles_et_impacts.md](06_tracers_projectiles_et_impacts.md),
[fonctions/03_instanced_vfx.md](fonctions/03_instanced_vfx.md).