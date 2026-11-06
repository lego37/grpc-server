# 06 — Tracers, projectiles et impacts

**Rôle** : documenter les tracers (muzzle/tracer/impact), les données de
projectile et l'effet d'explosion physique.

Preuves : `TracerEffectEventConfig.cs`, `TracerData.cs`, `TracerEvent.cs`,
`TracerSystem.cs`, `ProjectileData.cs`, `ExplosionForce.cs`,
VA `0x183E98A00` (`CreateEventHandle`), `0x183E98A40` (`Trigger`),
`0x183C5E090` (ctor), `0x183C635B0` (`OnTracerEvent`), `0x183C62990`
(`LateUpdate`), `0x183C604E0` (`PlayHit`).

---

## 1. `TracerEffectEventConfig`

```csharp
[DisplayName("Tracer")]
public class TracerEffectEventConfig : LoopEventData<TracerEffectEventConfig>
{
    public IntKey<TransformLabel> AttachTo;   // +0x18
    public int VolleyCount;                   // +0x1C
    public bool UseFOV;                       // +0x20
    public float HalfFOV;                     // +0x24
    private VisualEffect _muzzleEffect;       // +0x28
    private VisualEffect _tracerEffect;       // +0x30
    private VisualEffect _impactEffect;       // +0x38
    public TracerData Data;                   // +0x40

    public VisualEffect MuzzleEffect { get; }
    public VisualEffect TracerEffect { get; }
    public VisualEffect ImpactEffect { get; }
    public override void Trigger(EventContext eventContext);
}
```

> **Preuve négative** : `CreateEventHandle` (`0x183E98A00`) lève
> `NotImplementedException`. Un tracer est **non looping** : il doit passer par
> `Trigger`, pas par `EventHandleManager.TriggerUpdatableAndMonitorRequirement`.

`Trigger` (`0x183E98A40`) construit un `TracerEvent` et le publie à
`TracerSystem`.

---

## 2. `TracerData`

```csharp
public class TracerData
{
    public int BurstCount;        // +0x10
    public float InitialDelay;    // +0x14
    public float Delay;           // +0x18
    public float OvershootDistance; // +0x1C
    public float Speed;           // +0x20
    public float AccuracyDeg;     // +0x24
    [Range(0,1)] public float GroundBias; // +0x28
    public TracerTarget TracerHits; // +0x2C
    public HitDelay HitDelay;       // +0x30
}
```

Enums :

```csharp
enum TracerTarget { AimPoint = 0, Grounded = 1 }
enum HitDelay    { OnTracerHit = 0, Instant = 1 }
```

## 3. `TracerEvent`

```csharp
public struct TracerEvent
{
    public uint AttackerId;                 // +0x0
    public EntityConfig AttackerConfig;     // +0x8
    public float MaxDistance;               // +0x10
    public int VolleyCount;                 // +0x14
    public Nullable<float> HalfFOV;         // +0x18
    public List<Transform> AttachTo;        // +0x20
    public VisualEffect MuzzleEffect;       // +0x28
    public VisualEffect TracerEffect;       // +0x30
    public VisualEffect ImpactEffect;       // +0x38
    public TracerData Data;                 // +0x40
}
```

---

## 4. `TracerSystem`

```csharp
public class TracerSystem : ILateUpdateGameSystem, IGameplaySystem
{
    private const int MaxExpectedActiveTracers = 2048;
    private const int MaxExpectedGunsPerUnit = 12;

    private IPresentationTime _presentationTime;       // +0x10
    private Simulation _simulation;                    // +0x18
    private UnitManager _unitManager;                  // +0x20
    private SignalRouter _signalRouter;                // +0x28
    private ObjectPool<TracerState> _statesPool;       // +0x30
    private ObjectPool<DeferredHitEffect> _deferredHitsPool; // +0x38
    private List<TracerEvent> _tracerEvents;           // +0x40
    private List<TracerState> _states;                 // +0x48
    private List<DeferredHitEffect> _deferredHits;     // +0x50
    private ComponentBuffer<int> _hardpointIndex;      // +0x58
    private List<int> _indexCache;                     // +0x60
    private FixedCapacityArray<uint> _hardpointIndiciesToRemove; // +0x68
}
```

### 4.1 Types internes

```csharp
private struct TracerState
{
    public float TimeBeforeNextShot;              // +0x10
    public int ShotsLeft;                         // +0x14
    public bool HasLandedShot;                    // +0x18
    public Nullable<uint> TargetEntity;           // +0x1C
    public Nullable<Vector3> LastShotAtPosition;  // +0x24
    public TracerEvent TracerEvent;               // +0x38
}

private class DeferredHitEffect
{
    public float TimeLeft; public VisualEffect Effect;
    public Vector3 HitPoint; public Vector3 Direction;
    public Nullable<int> Material; public Nullable<float> TargetRadius;
}

private struct TracerAimResult
{
    public Vector3 AimDirection; public float Lifetime; public Vector3 Endpoint;
    public Unit AimTarget; public Vector3 HitNormal;
    public bool TargetHit; public bool TerrainHit;
}

private struct TracerHit
{
    public Nullable<Vector3> HitPoint; public Vector3 Normal; public float Distance;
    public bool TargetHit; public bool TerrainHit;
}
```

### 4.2 Flux

```text
TracerEffectEventConfig.Trigger
  -> TracerEvent
  -> TracerSystem.OnTracerEvent      // ajoute à _tracerEvents
LateUpdate (0x183C62990)
  -> UpkeepIndexBuffer()
  -> pour chaque TracerEvent: créer/remplir TracerState
  -> pour chaque TracerState:
         ProcessState()
           -> ProcessAimedTracer()
                -> GetAimDirection / GetCorrectedTimeToTarget
                -> ProcessTracerHit (raycast, matériau, terrain)
                -> ProcessImpact
                     -> PlayHit(impactEffect, position, direction, material, radius)
  -> DeferredHitEffect (si HitDelay == OnTracerHit)
```

`PlayHit` (`0x183C604E0`) joue l'impact via `VisualEffectManager`
(`PlayGlobalVisualEffect`).

---

## 5. Projectiles (gameplay)

Le déplacement du projectile est **simulation** ; le VFX de missile/trail est
présentationnel.

```csharp
public class ProjectileData
{
    public IntKey<UnitType> ProjectileType;  // +0x10
    public int SalvoCount;                   // +0x14
    public float Acceleration;               // +0x18
    public float LaunchSpeed;                // +0x1C
    public float HomeAbility;                // +0x20
    public float VisualRotationFactor;       // +0x24
    public float LeadLagFactor;              // +0x28
    public float IgnitionTimer;              // +0x2C
    public float Gravity;                    // +0x30
    public IntKey<PresentationLabel> PreIgnitionLabel; // +0x34
}
```

`ProjectileConfig` (proto, `GamePb`) : `projectileType` (1), `acceleration` (2),
`launchSpeed` (3), `homeAbility` (4), `visualRotationFactor` (5),
`salvoCount` (6), `ignitionTimer` (7), `gravity` (8), `preIgnitionLabel` (9),
`leadLagFactor` (10).

VFX associés : `Missile Trails/*` (prefabs), `01_Tracers/*`, `02_Impact/*`.

---

## 6. `ExplosionForce` (physique)

```csharp
[ExecuteAlways]
public class ExplosionForce : MonoBehaviour, IInitializeHandler
{
    public Transform ExplosionReferenceCenter; // +0x20
    public Rigidbody[] IgnoreExplosion;        // +0x28
    public Rigidbody[] IgnoreDirectionalForce; // +0x30
    public float ExpForce;                     // +0x38
    public float AwayFromCenterBias;           // +0x3C
    public float UpBias;                       // +0x40
    [Range(0,100)] public float TorqueStrength; // +0x44
    public bool OnEnableOnly;                  // +0x48
    private const float MaxAngularVelocity = 100;
    private void ApplyForce();
    public void ApplyForce(Vector3 dir);
}
```

Utilisé par les prefabs d'explosion pour projeter les débris (pas un VFX).

---

## 7. Recette minimale

```csharp
// événement tracer dans un EventConfigAsset
new TracerEffectEventConfig {
    AttachTo = hardpointLabel,
    VolleyCount = 6,
    UseFOV = true,
    HalfFOV = 3f,
    _muzzleEffect = muzzlePrefab,
    _tracerEffect = tracerPrefab,
    _impactEffect = impactPrefab,
    Data = new TracerData {
        BurstCount = 3, Delay = 0.05f, Speed = 200f,
        AccuracyDeg = 2f, GroundBias = 0.5f,
        TracerHits = TracerTarget.AimPoint, HitDelay = HitDelay.OnTracerHit,
    },
};
```

---

## 8. Pièges

| Piège | Réalité |
|---|---|
| tracer = événement looping | `CreateEventHandle` lève `NotImplementedException` |
| tracer = simulation | c'est présentationnel ; la simulation décide des tirs |
| `HitDelay.Instant` = immédiat | l'effet est joué au moment du hit |
| `TracerHits.Grounded` = au sol | ignore la cible, joue au sol |
| `ExplosionForce` = VFX | c'est de la physique (`Rigidbody`) |

## 9. Vérifications

```powershell
cd 'E:\Battle Aces (Beta)\work\serveur\analysis'
python -u il2cpp_disasm.py 0x183E98A00 0x183E98A40 0x183C5E090 0x183C635B0
python -u il2cpp_disasm.py 0x183C62990 0x183C604E0
```

Voir aussi : [05_instanced_vfx_et_binders.md](05_instanced_vfx_et_binders.md),
[fonctions/04_tracer_system.md](fonctions/04_tracer_system.md).