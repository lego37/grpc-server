# 10 — Animancer et pont de lecture

**Rôle** : décrire le contrat Animancer utilisé par le jeu et la lecture d'un
clip.

---

## 1. Bibliothèque

`DiffableCs/Animancer/Animancer/` — bibliothèque **Kybernetik Animancer**.

| Type | Rôle |
|---|---|
| `AnimancerComponent` | composant Unity (état/layers) |
| `AnimancerPlayable` | `PlayableGraph` d'Animancer |
| `AnimancerState` | état d'un clip (poids, normalised time) |
| `AnimancerLayer` | couche (masque/weight) |
| `ITransition` / `ClipTransition` | transition sérialisée |
| `MixerTransition2D` / `LinearMixerTransition` | mixeurs |
| `AnimancerEvent.Sequence` | événements de clip |
| `IUpdatable` | mise à jour par Animancer |

Détails : [`annexes/animancer.md`](annexes/animancer.md).

## 2. Pont côté jeu

### `CommonAnimationComponent` (`MonoBehaviour`)

Implémente `IEventOwnerAnimationComponent`, `IInjectEventOwner`,
`ITimePresenter`, `IInitializeHandler`, `IReleaseHandler`,
`IInjectGameDependencies`.

| Offset | Champ | Type |
|---:|---|---|
| `+0x20` | `_animancer` | `AnimancerComponent` |
| `+0x28` | `_eventOwner` | `IEventOwner` |
| `+0x30` | `_signalRouter` | `SignalRouter` |
| `+0x38` | `_clientGlobalConfig` | `ClientGlobalConfigDefinition` |
| `+0x40` | `_gameServerIntegration` | `GameServerIntegration` |
| `+0x48` | `_activeRunTime` | `AnimationEventRunTime` |
| `+0x50` | `_runTimeCache` | `Dictionary<AnimationEventConfig,AnimationEventRunTime>` |
| `+0x58` | `_hasPendingTransition` | bool |

Méthodes : `Play(req, config, context)` (`0x183B9C0F0`), `QueueTransition`,
`HasPendingTransition`, `AnimancerTimelineEventTrigger(int)`,
`StopPlaying`, `SetTimeScale`, `ResetComponent`, `PerformLifetimeInitialization`.

### `IEventOwnerAnimationComponent`

```csharp
public interface IEventOwnerAnimationComponent
{
    bool IsActive { get; }
    AnimationEventRunTime ActiveAnimation { get; }
    AnimancerComponent Animancer { get; }
    AnimationEventRunTime Play(IEventRequirementMonitor eventRequirement,
                               AnimationEventConfig eventConfig,
                               EventContext context);
    void StopPlaying();
    void AnimancerTimelineEventTrigger(int labelID);
}
```

### `AnimationEventRunTime` (abstraite)

`Key, IUpdatable, IListItem`.

| Offset | Champ | Type |
|---:|---|---|
| `+0x18` | `TriggeredBy` | `IEventRequirementMonitor` |
| `+0x20` | `_configRef` | `AnimationEventConfig` |
| `+0x28` | `_eventOwner` | `IEventOwner` |
| `+0x30` | `_animancerComponent` | `AnimancerComponent` |
| `+0x38` | `_maskFadeState` | `MaskFadeState` |
| `+0x40` | `_mixerTween` | `IUpdatable` |
| `+0x48` | `_activeCullMode` | `CullAnimationProperties` |
| `+0x50` | `_hasInterrupteePendingRetrigger` | bool |

Méthodes : `Play(trigger)` (`0x183BA3B30`),
`PlayInternal(...)` (`0x183BA48B0`), `Release`, `Exit(int)`,
`SetHasInterruptee`, `GetMixer`, `get_Active`/`get_ActiveClip`/`get_State`/
`get_Transition` (abstraites), `OnPlay`/`OnExit`/`OnRelease`, `Update`.

## 3. `PlayInternal` — `0x183BA48B0`

Séquence (prouvée par les appels) :

```text
state = transition.CreateState() / PlayAsync         (Animancer)
state.NormalizedTime = value                         0x18070D750
state.Events.CopyFrom(sequence)                      0x1806FDE30
state.Events.OnEnd / label callback -> AnimationEventLabelDelegate   0x1822F6900
animancer.Play(state, fade, FadeMode)                0x180700900
animancer.Play(transition)                           0x180700C80
continuation : réutilise l'état existant
```

Le delegate `AnimationEventLabelDelegate` appelle
`CommonAnimationComponent.AnimancerTimelineEventTrigger(int labelID)`
(`0x183B9CEB0`), qui déclenche les `CallbackEventLabel` de
`AnimationEventConfig`.

## 4. `AnimationEventSingleRunTime` vs `AnimationEventRandomRunTime`

| Classe | Champs propres | Choix |
|---|---|---|
| `AnimationEventSingleRunTime` | `_clipToPlay` (`+0x58`), `_existingState` (`+0x60`), `_animComp` (`+0x68`) | `ClipSelection` non random |
| `AnimationEventRandomRunTime` | `_randomCollection` (`+0x58`), `_refClips` (`+0x60`), `_existingStates` (`+0x68`), `_activeIndex` (`+0x70`), `_animComp` (`+0x78`), `_config` (`+0x80`), `_cachedChangeAnimationCallback` (`+0x88`) | `ClipSelectionRandom` |

Le choix se fait dans `CommonAnimationComponent.Play` (`0x183B9C0F0`).

## 5. Réimplémentation (lecture)

```csharp
public AnimancerState PlayInternal(IClipConfig clip, AnimancerState existing,
                                   AnimancerComponent animancer,
                                   IEventOwnerAnimationComponent comp,
                                   bool continuation)
{
    AnimancerState state = continuation && existing != null
        ? existing
        : animancer.Play(clip.Transition);
    state.Layer = clip.Layer;
    state.Events = state.Events ?? new AnimancerEvent.Sequence();
    if (clip.RandomOffset) state.NormalizedTime = UnityEngine.Random.value;
    return state;
}
```

## 6. Voir aussi

- [`annexes/animancer.md`](annexes/animancer.md)
- [`services/03_animancer_bridge.md`](services/03_animancer_bridge.md)
- [`fonctions/02_play_internal.md`](fonctions/02_play_internal.md)