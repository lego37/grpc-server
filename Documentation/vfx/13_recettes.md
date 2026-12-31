# 13 — Recettes complètes

**Rôle** : recettes prêtes à l'emploi pour reproduire chaque partie de la pile
VFX. Chaque recette indique ce qui est **prouvé** et ce qui est
**reconstruction**.

---

## 1. Recréer le pipeline d'événements

```csharp
// 1. tables
var collectionTable = ScriptableObject.CreateInstance<EventCollectionTable>();
var asset = ScriptableObject.CreateInstance<EventConfigAsset>();
asset.Events = new[] {
    new UnitStateEvent {
        EventRequirement = requirementKey,   // ResolveEventRequirement
        EventData = visualEffectEventConfig,
        OnceInALifeTime = false,
    }
};

// 2. collection
collectionTable.Set(6, new EventCollection {
    Labels = new[] { labelKey },
    Comment = "HQ Cosmetic - Default",
    EventConfigAsset = new AssetReference(assetGuid),
});

// 3. runtime
eventOwner.EventCollections = new[] { new IntKey<EventCollection>(6) };
eventOwner.RegisterEvents();                 // charge + enregistre
eventRunner.TriggerStateEvents(null, EntityState.Active, isInitialize: true);
```

---

## 2. Recréer `VisualEffectManager`

```csharp
public class VisualEffectManager : ITimePresenter
{
    private IVisualEffectPool _pool;
    private readonly Dictionary<int, ActiveVisualEffect> _handle = new();
    private readonly List<ActiveVisualEffect> _pending = new();
    private int _nextId;

    public void Init(IVisualEffectPool pool) { _pool = pool; }

    public int PlayGlobalVisualEffect(VisualEffect vfx, Vector3 p, Quaternion r,
                                      CosmeticArmyColors colors, Transform attach,
                                      bool stays)
    {
        var pooled = _pool.Take(vfx);
        var active = new ActiveVisualEffect();
        int id = _nextId++;
        active.Init(pooled, id, null);
        AssignArmyColors(vfx, colors);
        vfx.transform.SetParent(attach, stays);
        vfx.transform.SetPositionAndRotation(p, r);
        vfx.Play();
        _handle[id] = active;
        return id;
    }

    public void Tick()
    {
        for (int i = _pending.Count - 1; i >= 0; i--)
            if (_pending[i].IsFinished())
            {
                _handle.Remove(_pending[i].HandleId);
                _pending[i].Release();
                _pending.RemoveAt(i);
            }
    }
}
```

## 3. Recréer un VFX instancié (`GraphicsBuffer`)

```csharp
// 1. VFX Graph : propriété GraphicsBuffer "AttachData", taille N
// 2. binder
public class VFXAttachBinder : VFXBinderBase
{
    public ExposedProperty BufferProperty, LifetimeProperty;
    private GraphicsBuffer _buffer;
    private AttachData[] _data;

    public void SetPositionDirectionFade(int i, Vector3 pos, Vector3 fwd, bool moving, float fade)
        => _data[i] = new AttachData { Position = pos, Forward = fwd, Moving = moving ? 1 : 0,
                                       Valid = 1, FadeFactor = fade };

    public void SetInvalid(int i) => _data[i].Valid = 0;

    public override void UpdateBinding(VisualEffect vfx)
    {
        _buffer.SetData(_data);
        vfx.SetGraphicsBuffer(BufferProperty, _buffer);
    }
}
```

Signal par unité :

```csharp
signalRouter.Publish(new RootedVFXSignal {
    VFX = vfxPrefab, Root = unit.transform,
    SimID = unit.SimEntityId, EventOwnerId = unit.EventOwnerId,
    OwnerConfig = unit.EntityConfig,
    Direction = direction, Speed = speed, Lifetime = lifetime,
});
```

## 4. Recréer un tracer

```csharp
public class TracerSystem
{
    private readonly List<TracerState> _states = new();

    public void OnTracerEvent(TracerEvent e) { /* créer un TracerState */ }

    public void LateUpdate()
    {
        foreach (var s in _states)
            if (!ProcessState(s)) { /* libérer */ }
    }

    private bool ProcessState(TracerState s)
    {
        // avancer, tester le hit, puis :
        // PlayHit(s.TracerEvent.ImpactEffect, hitPoint, direction, material, radius);
    }
}
```

## 5. Recréer sprays/décalques

```csharp
// spray
var obj = pool.Take(sprayTemplate);
obj.transform.SetPositionAndRotation(pos, rot);
obj.GetComponent<SprayFadeController>()
   .ScheduleFadeAndRelease(obj, () => pool.Release(obj));

// décalque générique
// prefab + DecalProjector + GroundDecalController(_lifetime)
```

## 6. Recréer une emote

```csharp
emoteSystem.TriggerEmote(signal);
// -> ArmyEmoteState.TryGetEmote
// -> CosmeticEmoteAssetReference -> VisualEffectAsset
// -> EmoteDisplayVM.Show() -> _vfxPlayer.Play()
```

## 7. Recréer un tween de matériau

```csharp
var tween = new MaterialPropertyTweenDefinition {
    _name = emissionKey,
    _curve = AnimationCurve.EaseInOut(0, 0, 1, 1),
    Value = new FloatMetaValue(0f, 8f),
};
comp.ApplyMaterialProperty(new PlaybackData(tween, progress));
```

## 8. Scène minimale de test

```text
RGameTest.unity
├─ Directional Light
├─ Camera
├─ VFXManagerHost (VisualEffectManager + VisualEffectPool)
├─ InstancedVFXHost (InstancedVFXSystem)
├─ TracerHost (TracerSystem)
└─ Unit_Test (EventOwnerComponent + EventConfigAsset)
```

## 9. Résolution d'asset

```powershell
Select-String -Path 'assets_map.json' -Pattern 'VFX_PredatorDeath'
Select-String -Path '_catalog_guid_addr.tsv' -Pattern '/VFX/02_Impact/'
```

---

## 10. Vérifications

| Étape | Attendu |
|---|---|
| 1. `EventCollectionTable` | 34 `EventConfigAsset` |
| 2. `VisualEffectManager.PlayGlobalVisualEffect` | retourne un handle |
| 3. `ProcessUpdate` | recycle après `IsFinished` |
| 4. `InstancedVFXSystem` | un seul `VisualEffect` pour N |
| 5. `TracerSystem` | `PlayHit` à l'impact |
| 6. `SpraySystem` | fade + release |
| 7. emote | `_vfxPlayer.Play()` |
| 8. tween | propriété shader animée |

Voir aussi : [14_pieges_et_limites.md](14_pieges_et_limites.md),
[15_verifications.md](15_verifications.md).