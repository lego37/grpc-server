# services/03 — Pont Animancer

**Namespace** : `Uncapped`. **État** : **complet**.

| Type | Base | Champs (offset) | Rôle |
|---|---|---|---|
| `CommonAnimationComponent` | `MonoBehaviour`, `IEventOwnerAnimationComponent`, `IInjectEventOwner`, `ITimePresenter`, `IInitializeHandler`, `IReleaseHandler`, `IInjectGameDependencies` | `_animancer`@0x20, `_eventOwner`@0x28, `_signalRouter`@0x30, `_clientGlobalConfig`@0x38, `_gameServerIntegration`@0x40, `_activeRunTime`@0x48, `_runTimeCache`@0x50, `_hasPendingTransition`@0x58 | lecteur |
| `IEventOwnerAnimationComponent` | interface | — | contrat |
| `IAnimationProperty` | interface | — | propriété animée |

---

## `CommonAnimationComponent`

| Méthode | VA |
|---|---|
| `Inject(IGameDependenciesProvider)` | `0x183B9B770` |
| `Inject(IEventOwner)` | `0x183B9B920` |
| `Initialize()` | `0x183B9BA20` |
| `PerformLifetimeInitialization()` | `0x183B9BA40` |
| `Release()` | `0x183B9BAE0` |
| `Play(req, config, context)` | `0x183B9C0F0` |
| `AnimancerTimelineEventTrigger(int)` | `0x183B9CEB0` |
| `SetTimeScale(float)` | `0x183B9CF10` |
| `StopPlaying()` | `0x183B9D070` |
| `ResetComponent()` | `0x183B9BF80` |

`Play` choisit single/random et applique la synchronisation (voir
[`../10_animancer_et_bridge.md`](../10_animancer_et_bridge.md)).

`AnimancerTimelineEventTrigger(labelID)` est appelé par le delegate
`AnimationEventLabelDelegate` branché sur `AnimancerState.Events` ; il déclenche
les `CallbackEventLabel` de la config.

## `IEventOwnerAnimationComponent`

```csharp
public interface IEventOwnerAnimationComponent
{
    bool IsActive { get; }
    AnimationEventRunTime ActiveAnimation { get; }
    AnimancerComponent Animancer { get; }
    AnimationEventRunTime Play(IEventRequirementMonitor eventRequirement,
                               AnimationEventConfig eventConfig, EventContext context);
    void StopPlaying();
    void AnimancerTimelineEventTrigger(int labelID);
}
```

## `IAnimationProperty`

```csharp
public interface IAnimationProperty
{
    void Apply(IEventOwner data, AnimationEventRunTime state);
}
```

Appelée par `AnimationEventRunTime` (`GetMixer`/`ValidateTweenType`) pour
modifier l'état (poids, vitesse, ...) pendant la lecture.

## Preuves

| Affirmation | Niveau | Preuve |
|---|---|---|
| champs/offsets | prouvé | `_anim_api.txt` |
| `Play` (choix + sync) | prouvé | `0x183B9C0F0` |
| `Inject`/`Initialize`/`Release` | prouvé | adresses ci-dessus |
| `IAnimationProperty.Apply` | prouvé | interface |

**État** : complet.

---

## Voir aussi

- [`../10_animancer_et_bridge.md`](../10_animancer_et_bridge.md)
- [`../annexes/animancer.md`](../annexes/animancer.md)