# services/01 — Configs et exécution d'événements

**Namespace** : `Uncapped`. **État** : **complet**.

| Type | Base | Champs (offset) | Rôle |
|---|---|---|---|
| `AnimationEventConfig` | `LoopEventData<AnimationEventConfig>` | `Clip`@0x18, `SimSyncMode`@0x20, `_timelineCallBackList`@0x28, `Properties`@0x30, `StaticProperties`@0x38 | configuration |
| `AnimationEventHandle` | `IEventHandle, IDisposable` | `Config`@0x10 | handle poolé |
| `AnimationEventRunTime` | `Key, IUpdatable, IListItem` | `TriggeredBy`@0x18, `_configRef`@0x20, `_eventOwner`@0x28, `_animancerComponent`@0x30, `_maskFadeState`@0x38, `_mixerTween`@0x40, `_activeCullMode`@0x48, `_hasInterrupteePendingRetrigger`@0x50 | exécution (abstraite) |
| `AnimationEventSingleRunTime` | `AnimationEventRunTime` | `_clipToPlay`@0x58, `_existingState`@0x60, `_animComp`@0x68 | clip unique |
| `AnimationEventRandomRunTime` | `AnimationEventRunTime` | `_randomCollection`@0x58, `_refClips`@0x60, `_existingStates`@0x68, `_activeIndex`@0x70, `_animComp`@0x78, `_config`@0x80, `_cachedChangeAnimationCallback`@0x88 | clip pondéré |
| `AnimationEventLabelDelegate` | `MulticastDelegate` | — | callback `Invoke(int)` |
| `EventClipIndex` | struct | `Event`@0x0, `Clip`@0x4 | index (événement, clip) |
| `AnimationMaskFadeProperties` | class | `FadeOutTime`@0x10, `FadeInTime`@0x14 | fondu de masque |
| `CullAnimationProperties` | class | `CullModeStart`@0x10, `CullModeEnd`@0x14 | culling |

---

## Comportement

- `AnimationEventConfig.Trigger` (`0x183BA20A0`) → pipeline d'événements
  (`0x183BB8410`).
- `AnimationEventConfig.Play` (`0x183BA2110`) → `IEventOwnerAnimationComponent.Play`
  pour chaque composant de l'owner.
- `CreateEventHandle` (`0x183BA22C0`) → `UnsafeGenericPool<AnimationEventHandle>.Get`.
- `AnimationEventRunTime.Play` (`0x183BA3B30`) prépare l'état ;
  `PlayInternal` (`0x183BA48B0`) joue via Animancer.
- `MaskFadeState` (`+0x38`) gère le fondu de masque (`Update` `0x183BA5270`).
- `_hasInterrupteePendingRetrigger` (`+0x50`) : relance si un interrupteur est
  en attente (`SetHasInterruptee` `0x183BA3E10`).

## Réimplémentation

```csharp
public abstract class AnimationEventRunTime : Key, IUpdatable
{
    public IEventRequirementMonitor TriggeredBy;   // +0x18
    protected AnimationEventConfig _configRef;     // +0x20
    protected IEventOwner _eventOwner;             // +0x28
    protected AnimancerComponent _animancer;       // +0x30

    public abstract bool Active { get; }
    public abstract BaseClipConfig ActiveClip { get; }
    public abstract AnimancerState State { get; }
    public abstract ITransition Transition { get; }

    public void Play(IEventRequirementMonitor trigger) { TriggeredBy = trigger; OnPlay(); }
    public void Release() { OnRelease(); }
    public void Exit(int nextClipLayer) { OnExit(); }
    public abstract void Update();
}
```

## Preuves

| Affirmation | Niveau | Preuve |
|---|---|---|
| champs/offsets | prouvé | `_anim_api.txt` |
| `Trigger` → pipeline | prouvé | `0x183BA20A0` (`jmp 0x183BB8410`) |
| handle poolé | prouvé | `0x183BA22C0` |
| single/random | prouvé | `0x183B9C0F0` |

**État** : complet.

---

## Voir aussi

- [`../09_modele_de_donnees.md`](../09_modele_de_donnees.md)
- [`../11_evenements_et_timeline.md`](../11_evenements_et_timeline.md)