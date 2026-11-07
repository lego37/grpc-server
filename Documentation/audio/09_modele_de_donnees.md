# 09 — Modèle de données

**Rôle** : décrire les assets, les banques de clips et les contextes de lecture.

---

## 1. `AudioContainer` (abstrait, `ScriptableObject`)

| Offset | Champ | Type | Sens |
|---:|---|---|---|
| `0x18` | `ChanceToPlay` | float | probabilité (0–100) |
| `0x1C` | `Pitch` | Vector2 | plage de pitch (semitones) |
| `0x24` | `Volume` | Vector2 | plage de volume (dB) |
| `0x2C` | `OverrideFadeIn` | bool | remplace le fade-in par défaut |
| `0x30` | `FadeInTimeMilliseconds` | float | durée de fade-in (ms) |
| `0x34` | `InitialPlayDelay` | Vector2 | délai initial (ms) |
| `0x3C` | `PlayCooldown` | Vector2 | cooldown entre lectures (ms) |
| `0x44` | `PlaybackOffset` | Vector2 | décalage de départ (ms) |
| `0x4C` | `ResumeFromPreviousPlay` | bool | reprend où la lecture s'est arrêtée |
| `0x4D` | `EnableLoopPlaybackOffset` | bool | offset appliqué aussi en boucle |
| `0x4E` | `IsDirty` | bool | cache d'éditeur |

Méthodes : `CreateAudioState(AudioManager, AudioSourceManager)` (abstrait),
`PlayLengthUI()` (abstrait), `MaxInitialDelay`/`MinInitialDelay`.

### Sous-classes

| Type | Champs propres | `CreateAudioState` |
|---|---|---|
| `LoopContainer` | `LoopIndefinitely`@`0x50`, `LoopCount`@`0x54`, `EnableLoopOverride`@`0x58`, `LoopOverrideRange`@`0x5C`, `LoopDelay`@`0x64`, `SoundCollection`@`0x70`, `LocalizedSoundCollection`@`0x78` | `LoopContainerState` |
| `ParallelContainer` | `SoundCollections`@`0x50`, `LocalizedSoundCollections`@`0x58`, `Children`@`0x60`, hashes | `ParallelContainerState` |
| `RandomContainer` | `RandomClips`@`0x50`, `DefaultRandomStyle`@`0x58`, `DontRepeatLastNClips`@`0x5C` | `RandomContainerState` |
| `SequenceContainer` | `_sequenceClips`@`0x50` (`SequenceClip[]`) | `SequenceContainerState` |
| `MixerContainer` | `AudioMixer`@`0x50`, `MixerSettings`@`0x58`, `MixerBehavior`@`0x60`, `MixerChangeTTL`@`0x64`, `IsTTLReschedulable`@`0x68` | `MixerContainerState` |

---

## 2. Clips

> `SoundClip`, `RandomClip`, `SequenceClip` sont décrits en détail dans
> [`../animation/services/07_audio_et_oneoff.md`](../animation/services/07_audio_et_oneoff.md).
> Rappel des champs utiles :

| Type | Champs | Notes |
|---|---|---|
| `SoundClip` | `Name`@`0x10`, `PlaybackChance`@`0x18` (**string**), `Weight`@`0x20`, `Pitch`@`0x24`, `Volume`@`0x2C`, `AudioClip`@`0x40` | `Audition()`, `PreloadClip()`, `UnloadClip()`, `GetAudioClip()` |
| `RandomClip` | `Name`@`0x10`, `Container`@`0x18`, `State`@`0x20`, `Weight`@`0x28` | pour `RandomContainer` |
| `SequenceClip` | `Name`@`0x10`, `Container`@`0x18`, `State`@`0x20`, `InitialDelay`@`0x28` | pour `SequenceContainer` |

`SoundClip.Weight` pondère la sélection aléatoire (`RandomStyle`).

---

## 3. `SoundCollection` (`ScriptableObject`)

| Offset | Champ | Type | Sens |
|---:|---|---|---|
| `0x18` | `SoundClips` | SoundClip[] | banque |
| `0x20` | `ChanceToPlay` | float | probabilité |
| `0x24` | `DefaultRandomStyle` | RandomStyle | stratégie |
| `0x28` | `DontRepeatLastNClips` | int | anti-répétition |
| `0x2C` | `LimitMode` | LimitMode | limite de voix |
| `0x30` | `LimitThreshold` | int | seuil |
| `0x34` | `MaxSoundLimit` | int | maximum |
| `0x38` | `SoundCollectionSettings` | SoundCollectionSettings | réglages 3D |
| `0x40` | `AudioMixerGroupSync` | bool | + `AudioMixerGroup`@`0x48` |
| `0x50` | `VolumeSync` + `Volume`@`0x54` | bool/Vector2 | volume |
| `0x5C` | `PitchSync` + `Pitch`@`0x60` | bool/Vector2 | pitch |
| `0x68` | `DelaySync` + `InitialDelay`@`0x6C` | bool/Vector2 | délai |
| `0x74` | `PrioritySync` + `Priority`@`0x78` | bool/int | priorité |
| `0x7C` | `StereoPanSync` + `StereoPan`@`0x80` | bool/float | pan |
| `0x84` | `DopplerSync` + `DopplerLevel`@`0x88` | bool/float | doppler |
| `0x8C` | `SpatialBlendSync` + `SpatialBlend`@`0x90` + courbe@`0x98` | bool/float/curve | 3D |
| `0xA0` | `ReverbZoneSync` + `ReverbZoneMix`@`0xA4` + courbe@`0xA8` | bool/float/curve | reverb |
| `0xB0` | `SpreadSync` + `Spread`@`0xB4` + courbe@`0xB8` | bool/int/curve | spread |
| `0xC0` | `VolumeRolloffSync` + `VolumeRolloffMode`@`0xC4` + `VolumeDistance`@`0xC8` + courbe@`0xD0` | bool/enum/Vector2/curve | atténuation |

Méthodes : `BuildRandomCollectionWithClips()`, `CopySettingsTo(other)`,
`GetNextSoundClip` est sur l'**état**, pas l'asset. `SoundCollectionSettings`
porte les mêmes réglages synchronisables (offsets `0x18`–`0x80`).

---

## 4. `PlaybackContext` (poolé)

| Offset | Champ | Type |
|---:|---|---|
| `0x10` | `Id` | PlaybackContextHandle |
| `0x14` | `AudioOwner` | `Nullable<int>` |
| `0x20` | `SoundState` | AudioContainerState |
| `0x28` | `SoundEventType` | SoundEventType |
| `0x2C` | `AudioChannelType` | AudioChannelType |
| `0x30` | `LostOwnerBehaviour` | LostOwnerReleaseBehaviour |
| `0x34` | `PlayPosition` | `Nullable<Vector3>` |
| `0x48` | `StartTime` | double |
| `0x50` | `EndTime` | double |
| `0x58` | `AttachTo` | `IntKey<TransformLabel>` |
| `0x5C` | `Parent` | `Nullable<PlaybackContextHandle>` |
| `0x68` | `Childs` | `List<PlaybackContextHandle>` |
| `0x70` | `LongestPlayTime` | double |
| `0x78` | `PlaybackDelay` | double |
| `0x80` | `PlaybackOffset` | float |
| `0x88` | `ActiveAudioSources` | `FixedCapacityArray<uint>` |
| `0x90` | `_currentLoopCount` | int |

Méthodes : `Init(Id)`, `ShouldLoop(IAudioManager)`, `Looped()`,
`GetEndTime(AudioSourceManager)`, `GetProgress(AudioSourceManager)`,
`get_LoopedCount`. `PlaybackContextHandle` = struct `{ Id }` avec conversions
implicites vers/depuis `Id`.

---

## 5. `ActiveAudioSource` (poolé)

| Offset | Champ | Type |
|---:|---|---|
| `0x10` | `AudioSource` | `PoolObject<AudioSource>` |
| `0x20` | `FadeGoalVolume` | float |
| `0x24` | `FadeFromVolume` | float |
| `0x28` | `FadeOutVolume` | float |
| `0x2C` | `State` | AudioSourceState |
| `0x30`/`0x38` | `FadeInTime` / `FadeInStartTime` | double |
| `0x40`/`0x48` | `FadeOutTime` / `FadeOutStartTime` | double |
| `0x50` | `SoundEventType` | SoundEventType |
| `0x54` | `LostOwnerBehaviour` | LostOwnerReleaseBehaviour |
| `0x58` | `TriggerName` | string |
| `0x60` | `Pitch` | float |
| `0x64` | `AttachTo` | `IntKey<TransformLabel>` |
| `0x68` | `PlaybackOffset` | float |
| `0x6C` | `_id` | Id |

---

## 6. Réimplémentation (extrait)

```csharp
public abstract class AudioContainer : ScriptableObject
{
    [Range(0, 100)] public float ChanceToPlay;      // 0x18
    public Vector2 Pitch;                            // 0x1C
    public Vector2 Volume;                           // 0x24
    public bool OverrideFadeIn;                      // 0x2C
    public float FadeInTimeMilliseconds;             // 0x30
    public Vector2 InitialPlayDelay;                 // 0x34
    public Vector2 PlayCooldown;                     // 0x3C
    public Vector2 PlaybackOffset;                   // 0x44
    public bool ResumeFromPreviousPlay;              // 0x4C
    public bool EnableLoopPlaybackOffset;            // 0x4D

    public abstract AudioContainerState CreateAudioState(
        AudioManager audioManager, AudioSourceManager audioSourceManager);
    public abstract float PlayLengthUI();
}

public sealed class MixerContainer : AudioContainer
{
    public AudioMixer AudioMixer;                    // 0x50
    public MixerSetting[] MixerSettings;             // 0x58
    public MixerBehavior MixerBehavior;              // 0x60
    public float MixerChangeTTL;                     // 0x64
    public bool IsTTLReschedulable;                  // 0x68

    public override AudioContainerState CreateAudioState(
        AudioManager am, AudioSourceManager asm)
        => new MixerContainerState(am, asm, this);
    public override float PlayLengthUI() => MixerChangeTTL;
}
```

---

## 7. Voir aussi

- [`01_cartographie_stack.md`](01_cartographie_stack.md)
- [`10_chargement_et_assets.md`](10_chargement_et_assets.md)
- [`services/01_containers.md`](services/01_containers.md)