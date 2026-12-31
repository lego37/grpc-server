# 13 — Composants et événements

**Rôle** : décrire `AudioEventConfig`, les propriétés audio et les composants qui
déclenchent des sons.

---

## 1. `AudioEventConfig` (`LoopEventData<AudioEventConfig>`)

| Offset | Champ | Type | Sens |
|---:|---|---|---|
| `0x18` | `AttachTo` | `IntKey<TransformLabel>` | transform d'attache |
| `0x20` | `AudioContainer` | AudioContainer | conteneur joué |
| `0x28` | `AudioChannelType` | AudioChannelType | canal |
| `0x2C` | `SoundEventType` | SoundEventType | type d'événement |
| `0x30` | `Properties` | `IAudioProperty[]` | propriétés dynamiques |

| Méthode | VA | Comportement |
|---|---|---|
| `Trigger(EventContext)` | `0x183BAB0D0` | `jmp TriggerUpdatableAndMonitorRequirement` (`0x183BB8410`) — **ne joue pas** |
| `Play(EventContext)` | `0x183BAB180` | applique les propriétés puis `IAudioManager.PlayAudio` ; renvoie `PlaybackContextHandle` |
| `CreateEventHandle(EventContext)` | `0x183BAB690` | `UnsafeGenericPool<AudioLoopHandle>.Get()` |
| `get_IsValid` | `0x183BAAFC0` | validité |
| `HasProperty<T>()` | `0x1813928E0` | test de propriété |

`Play` vérifie l'écart temporel : `AudioOwner.TransitionEndTime(...)`
(`0x183CB38C0`) vs `AudioSource.get_dspTime()` (`0x185015950`) et logge
`"There is a gap between audio " + name + ", contact programmer to debug"`
(`0x186B0C138`) ; puis `AudioOwner.TrackSeamlessTransition` (`0x183CB4640`).

### `AudioLoopHandle`

| Offset | Champ | Type |
|---:|---|---|
| `0x10` | `Config` | AudioEventConfig |
| `0x18` | `_playback` | PlaybackContextHandle |

`Dispose()` libère le playback (arrêt de la boucle) et rend le handle au pool.

---

## 2. `IAudioProperty`

```csharp
public interface IAudioProperty
{
    void Apply(IEventOwner eventOwner);
}
```

| Implémentation | Champ | Effet |
|---|---|---|
| `LostOwnerProperty` | `Behaviour`@`0x10` (`LostOwnerReleaseBehaviour`) | comportement quand l'owner est perdu : `DoNothing`/`Fadeout`/`Stop` |
| `StopAllAudioProperty` | — | arrête tous les sons de l'owner |

Les propriétés sont appliquées par `AudioEventConfig.Play` juste avant
`PlayAudio`.

---

## 3. Composants de scène

| Type | Base | Champs | Rôle |
|---|---|---|---|
| `AudioCollision` | `MonoBehaviour` | `_collisionSound`@`0x20`, `_impact`@`0x28`, `_impactThreshold`@`0x2C`, `_audioManager`@`0x30` | joue un son à `OnCollisionEnter` si l'impact dépasse `_impactThreshold` |
| `AudioOnSpawn` | `MonoBehaviour` | `Audio`@`0x20`, `_audioManager`@`0x28` | joue un son à l'apparition |
| `AudioContainerSourceComponent` | `MonoBehaviour` | `AudioContainer`@`0x20` | source d'une piste Timeline |
| `AudioContainerTrack` | `TrackAsset` | — | piste Timeline (`TrackBindingType = AudioContainerSourceComponent`, `TrackClipType = AudioContainerPlayableAsset`) |
| `LargeGroupAudioElement` | class | `Requirement`@`0x18`, `AudioEvent`@`0x20`, `AudioMergeRadius`@`0x28`, `VolumnScaleByCount`@`0x30` | audio de groupe (fondu par nombre d'unités) |
| `LargeGroupAudioTable` | table | `Comment`@`0x28` | catalogue des groupes |

`LargeGroupAudioElement.GetName()` retourne le nom de l'élément (éditeur).

---

## 4. Flux d'un événement audio

```text
EventConfigAsset (VFX) contient un AudioEventConfig
  Trigger(context)  ->  TriggerUpdatableAndMonitorRequirement  0x183BB8410
  Play(context)     ->  0x183BAB180
      foreach IAudioProperty : Apply(owner)
      ResolveLostOwnerBehaviour()
      IAudioManager.PlayAudio(...)                            0x183B3A090
      AudioOwner.TrackSeamlessTransition(...)                 0x183CB4640
```

`CreateEventHandle` est utilisé par le pipeline d'événements pour les événements
**loopés** : `AudioLoopHandle.Dispose` rend le handle au pool.

---

## 5. Réimplémentation (événement)

```csharp
public class AudioEventConfig : LoopEventData<AudioEventConfig>
{
    public IntKey<TransformLabel> AttachTo;          // 0x18
    public AudioContainer AudioContainer;            // 0x20
    public AudioChannelType AudioChannelType;        // 0x28
    public SoundEventType SoundEventType;            // 0x2C
    public IAudioProperty[] Properties;              // 0x30

    public override void Trigger(EventContext ctx)
        => TriggerUpdatableAndMonitorRequirement(this, ctx);       // 0x183BB8410

    public PlaybackContextHandle Play(EventContext ctx)
    {
        foreach (var p in Properties) p?.Apply(ctx.EventOwner);     // 0x186B0C118
        var am = ctx.Dependencies.Resolve<IAudioManager>();          // 0x186AED5B0
        var owner = am.GetOwner(ctx.EventOwner.Id);
        double dsp = AudioSettings.dspTime;                          // 0x185015950
        if (owner.TransitionEndTime(0) + 0.001 < dsp)
            Debug.LogWarning($"There is a gap between audio {name}, contact programmer to debug");
        var state = am.RegisterAudioContainer(AudioContainer);       // 0x183B37E10
        var handle = am.PlayAudio(owner, state, dsp, AudioChannelType,
                                  SoundEventType, LostOwnerBehaviour, null, AttachTo);
        owner.TrackSeamlessTransition(handle, GetHashCode());        // 0x183CB4640
        return handle;
    }

    public override IEventHandle CreateEventHandle(EventContext ctx)
    {
        var h = UnsafeGenericPool<AudioLoopHandle>.Get();            // 0x183BAB690
        h.Config = this;
        return h;
    }
}
```

> L'extrait ci-dessus reconstitue la logique prouvée par les adresses ; les noms
> exacts de helpers internes (`ResolveLostOwnerBehaviour`) peuvent différer.

---

## 6. Voir aussi

- [`02_flux_execution.md`](02_flux_execution.md)
- [`04_points_entree_et_extensions.md`](04_points_entree_et_extensions.md)
- [`services/09_configuration_et_composants.md`](services/09_configuration_et_composants.md)
- [`../vfx/03_evenements_et_eventowner.md`](../vfx/03_evenements_et_eventowner.md)