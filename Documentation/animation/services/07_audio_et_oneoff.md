# services/07 — Audio playable et one-off

**Namespace** : `Uncapped`. **État** : **complet**.

| Type | Base | Champs (offset) | Rôle |
|---|---|---|---|
| `AudioContainerPlayable` | `PlayableBehaviour` | `AudioContainer`@0x10, `AudioChannelType`@0x18, `SoundEventType`@0x1C, `AudioManager`@0x20, `_audioOwner`@0x28 | joue un son (Timeline) |
| `AudioContainerPlayableAsset` | `PlayableAsset` | `AudioContainer`@0x18, `AudioChannelType`@0x20, `SoundEventType`@0x24 | piste Timeline |
| `SoundClip` | class | `Name`@0x10, `PlaybackChance`@0x18, `Weight`@0x20, `Pitch`@0x24, `Volume`@0x2C, `AudioClip`@0x40 | clip + paramètres |
| `RandomClip` | class | `Name`@0x10, `Container`@0x18, `State`@0x20, `Weight`@0x28 | sélection pondérée |
| `SequenceClip` | class | `Name`@0x10, `Container`@0x18, `State`@0x20, `InitialDelay`@0x28 | séquence |
| `CosmeticItemAssetReferenceAnimation` | class | `AssetReferenceAnimation`@0x10 | clip d'asset cosmétique |

> `OneOffAnimation` (clip unique hors Animancer) est documenté dans
> [`02_clips_et_selection.md`](02_clips_et_selection.md).

---

## Comportement

- `AudioContainerPlayableAsset.CreatePlayable(graph, owner)` crée un
  `AudioContainerPlayable` ;
- `OnBehaviourPlay` joue le `AudioContainer` via `IAudioManager` ;
  `OnBehaviourPause`/`OnGraphStop` l'arrête ;
- `SoundClip.Audition()`/`PreloadClip()`/`UnloadClip()` gèrent l'écoute et le
  chargement ;
- `RandomClip`/`SequenceClip` alimentent une sélection (poids/délai) ;
- `CosmeticItemAssetReferenceAnimation` charge un `AnimationClip` via
  Addressables pour un cosmétique.

## Réimplémentation

```csharp
public class AudioContainerPlayableAsset : PlayableAsset
{
    public AudioContainer AudioContainer;      // +0x18
    public AudioChannelType AudioChannelType;  // +0x20
    public SoundEventType SoundEventType;      // +0x24

    public override Playable CreatePlayable(PlayableGraph graph, GameObject owner)
    {
        var playable = ScriptPlayable<AudioContainerPlayable>.Create(graph);
        var behaviour = playable.GetBehaviour();
        behaviour.AudioContainer = AudioContainer;
        behaviour.AudioChannelType = AudioChannelType;
        behaviour.SoundEventType = SoundEventType;
        return playable;
    }
}
```

## Preuves

| Affirmation | Niveau | Preuve |
|---|---|---|
| champs/offsets | prouvé | `_anim_api.txt` |
| `CreatePlayable` | prouvé | signature |
| `SoundClip` audition/preload | prouvé | signatures |

**État** : complet.

---

## Voir aussi

- [`../12_composants_et_audio.md`](../12_composants_et_audio.md)
- LOT-07 (audio containers)