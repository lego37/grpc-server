# 04 — `TracerSystem`

**Rôle** : comportement par méthode du système de tracers.

| Méthode | VA |
|---|---|
| `TracerEffectEventConfig.Trigger` | `0x183E98A40` |
| `TracerEffectEventConfig.CreateEventHandle` | `0x183E98A00` |
| `TracerSystem..ctor` | `0x183C5E090` |
| `OnTracerEvent` | `0x183C635B0` |
| `LateUpdate` | `0x183C62990` |
| `ProcessState` | `0x183C61C90` |
| `ProcessImpact` | `0x183C60660` |
| `PlayHit` | `0x183C604E0` |
| `ProcessTracerHit` | `0x183C5FA20` |

---

## 1. `TracerEffectEventConfig.Trigger` — `0x183E98A40`

```text
Trigger(ctx):
    unit = ctx.EventOwner as Unit (ou IMultipleTransformsProvider)
    event = new TracerEvent {
        AttackerId = unit.SimEntityId,
        AttackerConfig = unit.EntityConfig,
        MaxDistance = ...,
        VolleyCount,
        HalfFOV = UseFOV ? HalfFOV : null,
        AttachTo = transforms(AttachTo label),
        MuzzleEffect, TracerEffect, ImpactEffect, Data,
    }
    signalRouter.Publish(event)
```

## 2. `TracerEffectEventConfig.CreateEventHandle` — `0x183E98A00`

```text
throw new NotImplementedException();
```

**Preuve négative** : les tracers ne sont pas des événements looping.

## 3. `TracerSystem..ctor` — `0x183C5E090`

```text
ctor(deps):
    _presentationTime = deps.PresentationTime
    _simulation = deps.Simulation
    _unitManager = deps.UnitManager
    _signalRouter = deps.SignalRouter
    _statesPool = new ObjectPool<TracerState>(...)
    _deferredHitsPool = new ObjectPool<DeferredHitEffect>(...)
    _hardpointIndex = new ComponentBuffer<int>(...)
    _hardpointIndiciesToRemove = new FixedCapacityArray<uint>(...)
    subscribe Action<TracerEvent> -> OnTracerEvent
```

## 4. `OnTracerEvent` — `0x183C635B0`

Ajoute le `TracerEvent` à `_tracerEvents`.

## 5. `LateUpdate` — `0x183C62990`

```text
LateUpdate():
    UpkeepIndexBuffer()
    pour chaque TracerEvent: préparer un TracerState
    pour chaque TracerState:
        if !ProcessState(state): libérer
    pour chaque DeferredHitEffect: si TimeLeft écoulé -> PlayHit
```

Si aucun transform : `Debug.LogWarning("Tracer has no transform to fire from!")`.

## 6. `ProcessState` — `0x183C61C90`

```text
ProcessState(state):
    tir suivant: TimeBeforeNextShot -= dt
    si prêt:
        aim = ProcessAimedTracer(state, targetUnit, originTransform, accuracy)
        ProcessImpact(state.TracerEvent.Data, state.TracerEvent, aim, targetUnit, origin)
        state.ShotsLeft--
    return state.ShotsLeft > 0
```

## 7. `ProcessImpact` / `PlayHit`

```text
ProcessImpact(data, event, aim, target, origin):
    switch data.HitDelay:
        OnTracerHit: _deferredHits.Add({ TimeLeft, ImpactEffect, hitPoint, dir, material, radius })
        Instant:     PlayHit(...)

PlayHit(effect, position, direction, material, targetRadius):
    VisualEffectManager.PlayGlobalVisualEffect(effect, position, rotation, ...)
```

## 8. Pièges

| Piège | Réalité |
|---|---|
| tracer looping | `CreateEventHandle` lève |
| tracer = simulation | présentationnel |
| `HitDelay.Instant` = à l'impact | joue immédiatement |
| pas de transform | warning, pas de tracer |
| réutiliser un `TracerState` sans reset | état résiduel |

## 9. Vérifications

```powershell
cd 'E:\Battle Aces (Beta)\work\serveur\analysis'
python -u il2cpp_disasm.py 0x183E98A00 0x183E98A40 0x183C5E090 0x183C635B0
python -u il2cpp_disasm.py 0x183C62990 0x183C61C90 0x183C604E0
```

Voir aussi : [../06_tracers_projectiles_et_impacts.md](../06_tracers_projectiles_et_impacts.md).