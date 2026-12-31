# fonctions/03 — Post-updaters (timeline et sync)

**Rôle** : prouver le déclenchement aux marqueurs et la poussée de progression.

**État** : **complet**.

---

## 1. `AnimationEventPostUpdater`

- `Init(state, owner, timelines, deps)` — `0x183BA9E40` : alloue `int[]`
  (`_nextEventIndex`) et `float[]` (`_nextRevolution`) par timeline ; mémorise
  `_animancerState` et `_eventOwnerId`.
- `Update()` — `0x183BAA220` (`IUpdatable`) :

```text
t = animancerState.NormalizedTimeD                       // 0x18070D7A0
pour chaque timeline i :
    si t >= Marker[_nextEventIndex[i]].Time :
        ctx = UnsafeGenericPool<EventContext>.Get(...)    // 0x186AED6D8
        timeline.TriggerEvent.Trigger(ctx)                // IEvent 0x186B02A70
        _nextEventIndex[i]++
    (revolutions gérées via _nextRevolution[i])
```

## 2. `AnimationSyncPostUpdater`

- `Init(state, owner, syncTarget, buffer, deps)` — `0x183BA6280`.
- `Update()` — `0x183BA6420` (`IUpdatable`) :

```text
value = (float)animancerState.NormalizedTimeD
buffer[0] = value
syncTarget.OnAnimationSyncUpdate(value)                  // IAnimationSyncControl
```

## 3. Différence

| Updater | Source | Cible | Usage |
|---|---|---|---|
| `AnimationEventPostUpdater` | `NormalizedTimeD` | `IEvent.Trigger` | sous-événements aux marqueurs |
| `AnimationSyncPostUpdater` | `NormalizedTimeD` | `IAnimationSyncControl` | VFX/sync pilotés par la valeur |

## 4. Réimplémentation

```csharp
public void Update()
{
    double t = _animancerState.NormalizedTimeD;
    for (int i = 0; i < _timelines.Length; i++)
    {
        var markers = _timelines[i].Marker;
        while (_nextEventIndex[i] < markers.Length
               && t >= markers[_nextEventIndex[i]].Time)
        {
            var ctx = UnsafeGenericPool<EventContext>.Get(_deps, _eventOwnerId);
            _timelines[i].TriggerEvent.Trigger(ctx);
            _nextEventIndex[i]++;
        }
    }
}
```

## 5. Preuves

| Affirmation | Niveau | Preuve |
|---|---|---|
| `Init`/`Update` timeline | prouvé | `0x183BA9E40` / `0x183BAA220` |
| `NormalizedTimeD` | prouvé | `0x18070D7A0` |
| contexte poolé | prouvé | `UnsafeGenericPool<EventContext>` (`0x186AED6D8`) |
| `Init`/`Update` sync | prouvé | `0x183BA6280` / `0x183BA6420` |

**État** : complet.

---

## 6. Voir aussi

- [`../11_evenements_et_timeline.md`](../11_evenements_et_timeline.md)
- [`../services/04_evenements_et_timeline.md`](../services/04_evenements_et_timeline.md)