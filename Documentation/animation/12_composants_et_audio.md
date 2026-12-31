# 12 — Composants, audio playable et VFX

**Rôle** : décrire les composants d'animation, l'audio playable et le binder VFX.

---

## 1. Composants

| Type | Base | Champs (offset) | Rôle |
|---|---|---|---|
| `CommonAnimationComponent` | `MonoBehaviour` + interfaces | `_animancer`@0x20, `_eventOwner`@0x28, `_signalRouter`@0x30, `_clientGlobalConfig`@0x38, `_gameServerIntegration`@0x40, `_activeRunTime`@0x48, `_runTimeCache`@0x50, `_hasPendingTransition`@0x58 | lecteur partagé |
| `UnitAnimationComponent` | `CommonAnimationComponent` | `_unit`@0x60, `_cachedPostTransitionCallback`@0x68 | animation d'unité |
| `EventOwnerAnimationComponent` | `CommonAnimationComponent` | — | animation d'un `IEventOwner` |
| `AnimAttackEvent` | `MonoBehaviour` + injection | `_eventData`@0x20, `_unit`@0x28, `_eventOwner`@0x30, `_gameDeps`@0x38 | événement d'attaque |
| `HealthTimeline` | `MonoBehaviour` | `Timeline`@0x20, `ImmunityLabel`@0x28, `HitLabel`@0x2C, `_owner`@0x30, `_router`@0x38 | timeline de santé |
| `InGameTimelineController` | `MonoBehaviour` | `_inGamePlayableDirector`@0x20, `_signalRouter`@0x28, `_simulation`@0x30, `_serviceManager`@0x38, `_audioManager`@0x40, `_gameTimelineUpdateHandle`@0x48, `_presentationTime`@0x50, `_lastSimPresentedFrameTime`@0x58 | timeline in-game |
| `OneOffAnimation` | `MonoBehaviour` | `_animator`@0x20, `_speed`@0x28, `_clip`@0x30, `_graph`@0x38, `_playable`@0x48 | clip unique |
| `CosmeticItemAssetReferenceAnimation` | — | `AssetReferenceAnimation`@0x10 | clip d'asset cosmétique |

### `UnitAnimationComponent`

- `Awake`, `PerformLifetimeInitialization`, `QueueTransition`,
  `HasPendingTransition` ;
- `_cachedPostTransitionCallback` : callback post-transition ;
- `IInjectEventOwner` : reçoit l'`IEventOwner` (l'unité).

### `EventOwnerAnimationComponent`

Implémentation minimale d'`IEventOwnerAnimationComponent` (pas de champs
propres) : utilisée par les objets non-unités.

## 2. Audio playable (Timeline)

| Type | Base | Champs | Rôle |
|---|---|---|---|
| `AudioContainerPlayableAsset` | `PlayableAsset` | `AudioContainer`@0x18, `AudioChannelType`@0x20, `SoundEventType`@0x24 | asset de piste |
| `AudioContainerPlayable` | `PlayableBehaviour` | `AudioContainer`@0x10, `AudioChannelType`@0x18, `SoundEventType`@0x1C, `AudioManager`@0x20, `_audioOwner`@0x28 | comportement |

- `CreatePlayable(graph, owner)` : crée le `AudioContainerPlayable` ;
- `OnBehaviourPlay` : joue le container (via `IAudioManager`) ;
- `OnBehaviourPause` / `OnGraphStop` : arrête.

## 3. Audio clips (helpers)

| Type | Champs | Rôle |
|---|---|---|
| `SoundClip` | `Name`@0x10, `PlaybackChance`@0x18, `Weight`@0x20, `Pitch`@0x24, `Volume`@0x2C, `AudioClip`@0x40 | clip + pitch/volume |
| `RandomClip` | `Name`@0x10, `Container`@0x18, `State`@0x20, `Weight`@0x28 | sélection pondérée |
| `SequenceClip` | `Name`@0x10, `Container`@0x18, `State`@0x20, `InitialDelay`@0x28 | séquence |

`SoundClip` : `Audition()`, `PreloadClip()`, `UnloadClip()`,
`GetAudioClip()`, `AuditionCallback`.

## 4. VFX piloté par l'animation

`VFXAnimationClipBinder : VFXBinderBase, IAnimationSyncControl`

| Offset | Champ | Type |
|---:|---|---|
| `+0x28` | `AnimatedVfxProperty` | `ExposedProperty` |
| `+0x30` | `_currentAnimatedValue` | float |
| `+0x38` | `_visualEffect` | `VisualEffect` |

`OnAnimationSyncUpdate(float value)` met à jour `AnimatedVfxProperty` sur le
`VisualEffect` ; `IsValid(component)`, `UpdateBinding(component)`.

## 5. Réimplémentation (audio playable)

```csharp
public sealed class AudioContainerPlayable : PlayableBehaviour
{
    public AudioContainer AudioContainer;      // +0x10
    public AudioChannelType AudioChannelType;  // +0x18
    public SoundEventType SoundEventType;      // +0x1C
    public IAudioManager AudioManager;         // +0x20
    private AudioOwner _audioOwner;            // +0x28

    public override void OnBehaviourPlay(Playable playable, FrameData info)
        => AudioManager.Play(AudioContainer, _audioOwner, AudioChannelType, SoundEventType);

    public override void OnBehaviourPause(Playable playable, FrameData info)
        => AudioManager.Stop(_audioOwner, AudioChannelType);
}
```

## 6. Preuves

| Affirmation | Niveau | Preuve |
|---|---|---|
| champs/offsets | prouvé | `_anim_api.txt` |
| `AudioContainerPlayableAsset.CreatePlayable` | prouvé | signature |
| `VFXAnimationClipBinder` implémente `IAnimationSyncControl` | prouvé | `DiffableCs` |
| `UnitAnimationComponent : CommonAnimationComponent` | prouvé | `DiffableCs` |

**État** : complet.

---

## 7. Voir aussi

- [`services/06_composants.md`](services/06_composants.md)
- [`../vfx/03_evenements_et_eventowner.md`](../vfx/03_evenements_et_eventowner.md)
- [`annexes/animancer.md`](annexes/animancer.md)