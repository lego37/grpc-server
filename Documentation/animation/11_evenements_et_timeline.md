# 11 — Événements, timeline et synchronisation

**Rôle** : décrire le déclenchement des événements d'animation, les marqueurs de
timeline et la synchronisation sur la simulation.

---

## 1. Déclenchement

```text
EventConfigAsset (VFX) -> AnimationEventConfig.Trigger(context)    0x183BA20A0
    jmp TriggerUpdatableAndMonitorRequirement(event, context)      0x183BB8410
AnimationEventConfig.Play(context)                                  0x183BA2110
    foreach IEventOwnerAnimationComponent in context.EventOwner:
        comp.Play(requirement, config, context)
```

`Trigger` passe par les **requirements** (`IEventRequirementMonitor`) : le
déclenchement réel dépend des conditions de l'événement (voir
[`../vfx/03`](../vfx/03_evenements_et_eventowner.md)).

## 2. Handles

| Handle | Base | Champs |
|---|---|---|
| `AnimationEventHandle` | `IEventHandle, IDisposable` | `Config` (`+0x10`) |
| `AnimationTriggerEventHandle` | idem | `Config` (`+0x10`), `_animationEventUpdater` (`+0x18`), `_animancerComponent` (`+0x20`), `_refClipTransition` (`+0x28`), `_isRunning` (`+0x30`) |
| `AnimationSyncTriggerEventHandle` | idem | `Config` (`+0x10`), `_animationSyncUpdater` (`+0x18`), `_syncTarget` (`+0x20`), `_animancerComponent` (`+0x28`), `_animationBuffer` (`+0x30`), `_refClipTransition` (`+0x40`), `_isRunning` (`+0x48`) |

Tous sont **poolés** (`UnsafeGenericPool<...>`), `Dispose()` les rend au pool.

## 3. Timeline

| Type | Champs |
|---|---|
| `AnimationTimeLine` | `Marker` (`TimeMarker[]`, `+0x10`), `TriggerEvent` (`IUnitEventData`, `+0x18`) |
| `EventClipIndex` (struct) | `Event` (`+0x0`), `Clip` (`+0x4`) |

`AnimationEventPostUpdater.Init(animancerState, owner, timelines[], deps)`
(`0x183BA9E40`) alloue `int[] _nextEventIndex` et `float[] _nextRevolution` par
timeline.

`AnimationEventPostUpdater.Update` (`0x183BAA220`, `IUpdatable`) :

```text
t = animancerState.NormalizedTimeD
pour chaque timeline i :
    si t a franchi Marker[_nextEventIndex[i]] :
        eventContext = pool<EventContext>.Get(...)
        timeline.TriggerEvent.Trigger(eventContext)   // IEvent
        avancer _nextEventIndex[i] et _nextRevolution[i]
```

Preuves : `get_NormalizedTimeD` (`0x18070D7A0`), `UnsafeGenericPool<EventContext>`
(`0x186AED6D8`), `IEvent` (`0x186B02A70`).

## 4. Synchronisation

| Mode | Source (sim) | Effet |
|---|---|---|
| `SetupTime` | progression de setup de l'entité | avance le clip |
| `Activation` | progression d'activation | avance le clip |
| `TechTimer` | progression de tech | avance le clip |

`AnimationSyncPostUpdater.Init(animancerState, owner, syncTarget, buffer, deps)`
(`0x183BA6280`) et `Update` (`0x183BA6420`, `IUpdatable`) :

```text
value = animancerState.NormalizedTimeD
buffer[i] = value
syncTarget.OnAnimationSyncUpdate(value)
```

`IAnimationSyncControl` :

```csharp
void OnAnimationSyncStart();
void OnAnimationSyncUpdate(float animationValue);
void OnAnimationSyncEnd();
```

## 5. `AnimationSyncTriggerEventConfig`

| Offset | Champ |
|---:|---|
| `+0x18` | `AnimationReference` (`ParentEventReference`) |
| `+0x20` | `TargetToSync` (`MonoBehaviour`) |
| `+0x28` | `AnimationSource` (`SyncAnimationClipSource`) |
| `+0x30` | `AnimationBytes` (`TextAsset`) |

`SyncAnimationClipSource` : `Clip`, `PropertyPath`, `PropertyName`.

## 6. `AnimationTriggerEventConfig`

| Offset | Champ |
|---:|---|
| `+0x18` | `AnimationReference` |
| `+0x20` | `RepresentivieOnly` (bool) |
| `+0x28` | `TimeLineEvents` (`AnimationTimeLine[]`) |

`CreateEventHandle` (`0x…`) alloue un `AnimationTriggerEventHandle` ; `Trigger`
déclenche les timelines.

## 7. Réimplémentation (post-updater)

```csharp
public void Update()
{
    double t = _animancerState.NormalizedTimeD;
    for (int i = 0; i < _timelines.Length; i++)
    {
        var markers = _timelines[i].Marker;
        while (_nextEventIndex[i] < markers.Length && t >= markers[_nextEventIndex[i]].Time)
        {
            using var ctx = EventContext.Rent(_deps, _eventOwnerId);
            _timelines[i].TriggerEvent.Trigger(ctx);
            _nextEventIndex[i]++;
        }
    }
}
```

## 8. Voir aussi

- [`fonctions/03_post_updaters.md`](fonctions/03_post_updaters.md)
- [`services/04_evenements_et_timeline.md`](services/04_evenements_et_timeline.md)