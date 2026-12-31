# fonctions/02 — `PlayInternal` (lecture Animancer)

**Rôle** : prouver la lecture d'un clip via Animancer.

**État** : **complet**.

---

## 1. Signature

`AnimationEventRunTime.PlayInternal(IClipConfig choosenClip, AnimancerState
existingState, AnimancerComponent animancer, IEventOwnerAnimationComponent
animationComponent, bool continuation)` — `0x183BA48B0`.

## 2. Séquence prouvée

| Étape | Appel |
|---|---|
| jouer la transition | `AnimancerState Play(ITransition)` `0x180700C80` |
| jouer un état avec fade | `AnimancerState Play(AnimancerState, Single, FadeMode)` `0x180700900` |
| normalised time | `set_NormalizedTime` `0x18070D750` |
| événements | `AnimationEvent.Sequence.CopyFrom(...)` `0x1806FDE30`, `set_Events` `0x18070FA30` |
| acquire/release d'état | `Acquire(AnimancerState)` `0x18070F750` |
| delegate de timeline | `AnimationEventLabelDelegate` `0x1822F6900` |
| cible du delegate | `UnitAnimationComponent` (`TypeInfo` `0x186B02918`) |
| callback | `AnimancerTimelineEventTrigger(int)` (`0x183B9CEB0`) |

`ITransition` est résolu depuis `IClipConfig.Transition` (`TypeInfo:ITransition`
`0x186B21360`, `IHasEvents` `0x186B123E0`).

## 3. Algorithme

```text
state = animancer.Play(clip.Transition)                 // ou Play(existing, fade)
state.Layer = clip.Layer
state.NormalizedTime = clip.RandomOffset ? Random.value : 0
state.Events.CopyFrom(transition.Events)
state.Events.OnEnd += () => comp.AnimancerTimelineEventTrigger(labelId)
```

Le delegate `AnimationEventLabelDelegate.Invoke(int)` appelle
`CommonAnimationComponent.AnimancerTimelineEventTrigger(labelID)`, qui déclenche
les `CallbackEventLabel` de `AnimationEventConfig`
(`get_AnimationTimelineCallBacks` `0x183BA16E0`).

## 4. Réimplémentation

```csharp
protected AnimancerState PlayInternal(IClipConfig clip, AnimancerState existing,
    AnimancerComponent animancer, IEventOwnerAnimationComponent comp, bool continuation)
{
    AnimancerState state = continuation && existing != null
        ? animancer.Play(existing, 0f, FadeMode.FixedSpeed)
        : animancer.Play(clip.Transition);
    state.Layer = clip.Layer;
    if (clip.RandomOffset) state.NormalizedTime = UnityEngine.Random.value;
    state.Events.CopyFrom(clip.Transition.Events);
    state.Events.OnEnd = () => comp.AnimancerTimelineEventTrigger(labelId);
    return state;
}
```

## 5. Preuves

| Affirmation | Niveau | Preuve |
|---|---|---|
| Play via Animancer | prouvé | `0x180700C80` / `0x180700900` |
| événements | prouvé | `0x1806FDE30` |
| delegate timeline | prouvé | `0x1822F6900` |
| `NormalizedTime` | prouvé | `0x18070D750` |

**État** : complet.

---

## 6. Voir aussi

- [`../10_animancer_et_bridge.md`](../10_animancer_et_bridge.md)
- [`../annexes/animancer.md`](../annexes/animancer.md)