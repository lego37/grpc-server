# services/09 — Configuration, événement et composants

**Namespace** : `Uncapped`. **État** : **complet**. **Types** : 11.

| Type | Base | Champs (offset) | Rôle |
|---|---|---|---|
| `AudioEventConfig` | `LoopEventData<AudioEventConfig>` | `AttachTo`@0x18, `AudioContainer`@0x20, `AudioChannelType`@0x28, `SoundEventType`@0x2C, `Properties`@0x30 | config d'événement |
| `IAudioProperty` | interface | `Apply(IEventOwner)` | propriété audio |
| `LostOwnerProperty` | `IAudioProperty` | `Behaviour`@0x10 | comportement de perte d'owner |
| `LostOwnerReleaseBehaviour` | enum | `DoNothing=0`, `Fadeout=1`, `Stop=2` | valeurs du comportement |
| `StopAllAudioProperty` | `IAudioProperty` | — | arrête tous les sons de l'owner |
| `AudioCollision` | `MonoBehaviour` | `_collisionSound`@0x20, `_impact`@0x28, `_impactThreshold`@0x2C, `_audioManager`@0x30 | son à la collision |
| `AudioOnSpawn` | `MonoBehaviour` | `Audio`@0x20, `_audioManager`@0x28 | son au spawn |
| `AudioContainerSourceComponent` | `MonoBehaviour` | `AudioContainer`@0x20 | source Timeline |
| `AudioContainerTrack` | `TrackAsset` | — | piste Timeline |
| `LargeGroupAudioElement` | class | `Requirement`@0x18, `AudioEvent`@0x20, `AudioMergeRadius`@0x28, `VolumnScaleByCount`@0x30 | audio de groupe |
| `LargeGroupAudioTable` | table | `Comment`@0x28 | catalogue |

---

## `AudioEventConfig`

| Méthode | VA | Comportement |
|---|---|---|
| `Trigger(EventContext)` | `0x183BAB0D0` | `jmp` `TriggerUpdatableAndMonitorRequirement` (`0x183BB8410`) |
| `Play(EventContext)` | `0x183BAB180` | applique les propriétés puis `IAudioManager.PlayAudio` |
| `CreateEventHandle(EventContext)` | `0x183BAB690` | `UnsafeGenericPool<AudioLoopHandle>.Get()` |
| `get_IsValid` | `0x183BAAFC0` | validité |
| `HasProperty<T>()` | `0x1813928E0` | recherche |

`Play` compare `AudioOwner.TransitionEndTime` (`0x183CB38C0`) à `dspTime`
(`0x185015950`) et logge « There is a gap between audio » (`0x186B0C138`).

## `IAudioProperty` et implémentations

```csharp
public interface IAudioProperty { void Apply(IEventOwner eventOwner); }
```

| Type | Effet |
|---|---|
| `LostOwnerProperty.Behaviour` | `DoNothing` / `Fadeout` / `Stop` quand l'owner disparaît |
| `StopAllAudioProperty` | arrête tous les sons de l'owner |

## Composants

- `AudioCollision.OnCollisionEnter(Collision)` (`0x183B29DB0`) calcule la
  magnitude² de la vitesse relative, la stocke dans `_impact` (`+0x28`), puis
  la compare (`comiss`) à `_impactThreshold` (`+0x2C`) et saute (`jb`) si elle
  est inférieure ; sinon joue `_collisionSound` via `_audioManager` (`+0x30`).
- `AudioOnSpawn` implémente `IInitializeHandler.Initialize` (`0x183CB3680`) et
  `IInjectGameDependencies.Inject` (`0x183CB3810`) ; `Initialize` résout
  `IAudioManager` et utilise `_audioManager` (`+0x28`) + `Audio` (`+0x20`) pour
  jouer le conteneur à l'apparition.
- `AudioContainerSourceComponent` porte l'`AudioContainer` d'une piste Timeline.
- `AudioContainerTrack` (`TrackAsset`) : `TrackBindingType =
  AudioContainerSourceComponent`, `TrackClipType = AudioContainerPlayableAsset`
  (voir [`../animation/12`](../../animation/12_composants_et_audio.md)).
- `LargeGroupAudioElement` ajuste le volume selon le nombre d'unités
  (`VolumnScaleByCount`, `AudioMergeRadius`, `Requirement`).

## Réimplémentation

```csharp
public class AudioEventConfig : LoopEventData<AudioEventConfig>
{
    public IntKey<TransformLabel> AttachTo;      // 0x18
    public AudioContainer AudioContainer;        // 0x20
    public AudioChannelType AudioChannelType;    // 0x28
    public SoundEventType SoundEventType;        // 0x2C
    public IAudioProperty[] Properties;          // 0x30

    public override void Trigger(EventContext ctx)
        => TriggerUpdatableAndMonitorRequirement(this, ctx);        // 0x183BB8410

    public override IEventHandle CreateEventHandle(EventContext ctx)
    {
        var h = UnsafeGenericPool<AudioLoopHandle>.Get();            // 0x183BAB690
        h.Config = this;
        return h;
    }
}

public sealed class LostOwnerProperty : IAudioProperty
{
    public LostOwnerReleaseBehaviour Behaviour;   // 0x10
    public void Apply(IEventOwner owner) { /* configure la libération */ }
}
```

## Preuves

| Affirmation | Niveau | Preuve |
|---|---|---|
| `Trigger` → pipeline | prouvé | `0x183BAB0D0` (`jmp 0x183BB8410`) |
| `CreateEventHandle` poolé | prouvé | `0x183BAB690` |
| log d'écart de gap | prouvé | `0x183BAB180` (`0x186B0C138`) |
| `LostOwnerProperty : IAudioProperty` | prouvé | `DiffableCs` |
| `AudioContainerTrack` lié à `AudioContainerSourceComponent` | prouvé | attributs `TrackBindingType`/`TrackClipType` |

**État** : complet.

---

## Voir aussi

- [`../13_composants_et_evenements.md`](../13_composants_et_evenements.md)
- [`../04_points_entree_et_extensions.md`](../04_points_entree_et_extensions.md)
- [`../fonctions/05_evenement_audio.md`](../fonctions/05_evenement_audio.md)