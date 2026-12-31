# services/04 — Événements de timeline et triggers

**Namespace** : `Uncapped`. **État** : **complet**.

| Type | Base | Champs (offset) | Rôle |
|---|---|---|---|
| `AnimationEventPostUpdater` | `IUpdatable` | `_deps`@0x18, `_eventOwnerId`@0x20, `_timelines`@0x28, `_animancerState`@0x30, `_nextEventIndex`@0x38, `_nextRevolution`@0x40 | déclenche aux marqueurs |
| `AnimationTimeLine` | class | `Marker`@0x10 (`TimeMarker[]`), `TriggerEvent`@0x18 (`IUnitEventData`) | timeline + événement |
| `AnimationTriggerEventConfig` | `UnitEventData` | `AnimationReference`@0x18, `RepresentivieOnly`@0x20, `TimeLineEvents`@0x28 | config de trigger |
| `AnimationTriggerEventHandle` | `IEventHandle, IDisposable` | `Config`@0x10, `_animationEventUpdater`@0x18, `_animancerComponent`@0x20, `_refClipTransition`@0x28, `_isRunning`@0x30 | handle |
| `TriggerEventProperty` | struct | `EventData`@0x0 (`IntKey<EventRequirementDataElement>`) | type de sous-événement |
| `TriggerEventPropertyAdditionalEvents` | class | `EventData`@0x20, `LocalEventData`@0x28 (`IEvent`) | événements additionnels |

---

## Comportement

- `AnimationEventPostUpdater.Init(state, owner, timelines, deps)` (`0x183BA9E40`)
  alloue `_nextEventIndex`/`_nextRevolution` par timeline.
- `Update` (`0x183BAA220`, `IUpdatable`) : lit `NormalizedTimeD` et déclenche
  `TriggerEvent` quand un marqueur est franchi (contexte poolé).
- `AnimationTriggerEventConfig.CreateEventHandle` alloue un
  `AnimationTriggerEventHandle` ; `Trigger` démarre l'updater sur le clip.
- `RecursivelyEnumerateChildren`, `RecursivelyGetAllForChildren`,
  `RecursivelyTryFindFirstInChildren` : parcours récursif des événements
  enfants (sous-événements d'un événement d'animation).
- `GetEventDropDownItems(events, exclusion)` : liste d'édition (exclut un
  événement).

## Réimplémentation

```csharp
public void Init(AnimancerState state, IEventOwner owner,
                 AnimationTimeLine[] timelines, IGameDependenciesProvider deps)
{
    _animancerState = state;
    _eventOwnerId = owner.EventOwnerId;
    _timelines = timelines;
    _nextEventIndex = new int[timelines.Length];
    _nextRevolution = new float[timelines.Length];
}
```

## Preuves

| Affirmation | Niveau | Preuve |
|---|---|---|
| champs/offsets | prouvé | `_anim_api.txt` |
| `Init`/`Update` | prouvé | `0x183BA9E40` / `0x183BAA220` |
| `NormalizedTimeD` | prouvé | `0x18070D7A0` |

**État** : complet.

---

## Voir aussi

- [`../11_evenements_et_timeline.md`](../11_evenements_et_timeline.md)
- [`../fonctions/03_post_updaters.md`](../fonctions/03_post_updaters.md)