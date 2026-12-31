# 11 — Mixage et canaux

**Rôle** : décrire les canaux logiques, les limites de voix, et le mixage
(`AudioMixer`).

---

## 1. Canaux — `AudioChannelState`

Un `AudioChannelState` par `AudioChannelType` (`AudioManager._audioChannels`,
`+0x90`).

| Offset | Champ | Type |
|---:|---|---|
| `0x10` | `ActivePlayback` | `List<PlaybackContextHandle>` |
| `0x18` | `_audioConfiguration` | `IAudioConfigurationBase` |
| `0x20` | `_audioManager` | `AudioManager` |

| Méthode | VA | Rôle |
|---|---|---|
| `AddSoundEvent(handle)` | `0x183B29B70` | ajoute un playback actif |
| `CanPlaySound(owner, state, event)` | `0x183B29C10` | délègue à la configuration |
| `LimitModeHandling()` | `0x183B29D00` | applique la limite |
| `ProcessUpdate()` | `0x183B29A20` | purge `ActivePlayback` (index hors bornes → `ThrowArgumentOutOfRange_IndexException`) |
| `ResetAudio()` | `0x183B299D0` | remise à zéro |

### `IAudioConfigurationBase`

```csharp
public interface IAudioConfigurationBase
{
    bool CanPlaySound(int? audioOwner, AudioContainerState soundState,
                      SoundEventType soundEventType);
    AudioChannelState AudioChannelState { get; }
    bool LimitLoop();
    void LimitModeHandling();
    void OnChannelsCreated();
    void SetAudioChannelState(AudioChannelState audioChannelState);
}
```

Implémentations (prouvé par `AudioManager.Init` `0x183B343B0`) :

| Type | Constructeur | Spécificité |
|---|---|---|
| `AlertAudioConfiguration` | `(AudioManager, AudioChannelType, AudioSourceManager)` `0x183CB6280` | `_priorityACS` + `PriorityChannelHasActivePlayback()` |
| `DialogAudioConfiguration` | `(AudioManager)` `0x182502B10` | `_soundEventLimit` |
| `EnvironmentSFXAudioConfiguration` | `(AudioSourceManager, AudioManager)` `0x183CB6A50` | ambiance |
| `UnitSFXConfiguration` | `(AudioSourceManager, AudioManager, ClientGlobalConfigDefinition)` `0x183CB6B00` | SFX d'unité |

`AudioChannelHelpers.FindOldestByStartTimeIndex(am, acs)` (`0x183B29FF0`)
renvoie l'index du playback actif le plus ancien (utilisé pour `StompOldest`).

---

## 2. Limites de voix

`SoundCollection` porte :

| Champ | Offset | Sens |
|---|---:|---|
| `LimitMode` | `0x2C` | `Prevent=0`, `StompFurthest=1`, `StompOldest=3` |
| `LimitThreshold` | `0x30` | seuil d'application |
| `MaxSoundLimit` | `0x34` | nombre maximum |
| `Priority` | `0x78` | priorité (avec `PrioritySync`@`0x74`) |

`SoundCollectionState.ShouldPlay(applyLimit, context)` (`0x183CBCEB0`)
applique la limite ; `AudioManager.ApplyLimitLoop(handle)` (`0x183B33290`)
coupe une voix existante via `ActiveAudioSource.FadeOut` (`0x183B9DDE0`).

`SoundEventLimiterElement` / `SoundEventLimiterTable` :

| Type | Champs | Rôle |
|---|---|---|
| `SoundEventLimiterElement` | `Name`@`0x18`, `LimiterSoundEventType[]`@`0x20`, `_limiterSoundEventTypeHash`@`0x28`, `PercentActiveSoundEventType`@`0x2C`, `NumberActiveSoundEventType`@`0x30` | limite par `SoundEventType` |
| `SoundEventLimiterTable` | `Comment`@`0x28` | catalogue |

---

## 3. Mixage — `MixerContainer`

| Offset | Champ | Type |
|---:|---|---|
| `0x50` | `AudioMixer` | AudioMixer |
| `0x58` | `MixerSettings` | MixerSetting[] |
| `0x60` | `MixerBehavior` | MixerBehavior |
| `0x64` | `MixerChangeTTL` | float |
| `0x68` | `IsTTLReschedulable` | bool |

`MixerSetting` : `MixerNameSetting`@`0x10` (string), `Value`@`0x18` (float).

`MixerBehavior` :

| Valeur | Nom | Durée effective |
|---:|---|---|
| 0 | `TTLOnly` | `MixerChangeTTL` |
| 1 | `AddTTLToPlaybackLength` | lecture + `MixerChangeTTL` |
| 2 | `PlaybackLengthOnly` | lecture seule |

### `MixerContainerState.Play` — `0x183B2EEF0`

```text
1. construit List<MixerSetting> à partir de MixerContainer.MixerSettings
2. RandomUtil.Range(...) pour la durée si nécessaire
3. new QueuedMixerEvent(MixerSetting[], AudioMixer)     // +0x10 / +0x18
4. selon MixerBehavior :
      TTLOnly                 -> AudioManager.PlayMixerEvent(evt)   0x183B38E60
      AddTTLToPlaybackLength  -> planifie dans _futureMixerEventList
      PlaybackLengthOnly      -> applique à la fin de la lecture
5. respecte IsTTLReschedulable (via RescheduleMixerEvent)
```

`MixerContainerState._timeForReset` (`+0x38`) : instant de retour à la valeur
initiale.

### `AudioManager` — application

| Méthode | VA | Rôle |
|---|---|---|
| `PlayMixerEvent(QueuedMixerEvent)` | `0x183B38E60` | boucle `MixerSettings` et applique `AudioMixer.SetFloat(name, value)` |
| `ScheduleMixerEvent(evt, futureTime)` | `0x183B38F50` | ajoute à `_futureMixerEventList` (`SortedList<double, List<QueuedMixerEvent>>`) |
| `RescheduleMixerEvent(oldTime, newTime)` | `0x183B390C0` | déplace un événement |
| `InternalUpdate()` | `0x183B39350` | traite les événements dus puis `PlayMixerEvent` (`0x183B39DAC`) |

Preuve de `PlayMixerEvent` : `QueuedMixerEvent.MixerSettings` (`+0x10`) bouclé,
`MixerSetting.MixerNameSetting` (`+0x10`) et `MixerSetting.Value`
(`+0x18` = `xmm6`) passés à un pointeur de fonction résolu paresseusement
(`0x186E61B30`) avec `rcx = AudioMixer` (`QueuedMixerEvent.AudioMixer`,
`+0x18`) → `AudioMixer.SetFloat(string, float)`.

---

## 4. `AudioSourceManager.InternalUpdate` — `0x183B9FD70`

```text
pour chaque ActiveAudioSource de _inUseAudioSources :
    si IsFinished() (0x183B9D8B0) ou !AudioSource.isPlaying (0x185018210)
        -> SparseSet.Add / GetIndex / ReleaseId  (fin de vie)
    sinon si dspTime proche de GetEndTime()
        -> FadeOutAudioSource(source)  0x183B9FB90
    sinon
        -> FadeToAudioSource(source)   0x183B9F9C0
```

`AudioManager.InternalUpdate` (`0x183B39350`) traite en outre les
`LoopUpdateContext` (`ProcessUpdate(AudioManager)` `0x183B2E800`) et les canaux.

---

## 5. Réimplémentation (mixeur)

```csharp
public sealed class MixerContainerState : AudioContainerState
{
    private double _timeForReset;   // 0x38

    public override double Play(PlaybackContext ctx, bool isScheduledLoop)
    {
        var def = (MixerContainer)Definition;
        var evt = new QueuedMixerEvent(def.MixerSettings, def.AudioMixer);
        switch (def.MixerBehavior)
        {
            case MixerBehavior.TTLOnly:
                AudioManager.PlayMixerEvent(evt);                 // 0x183B38E60
                break;
            case MixerBehavior.AddTTLToPlaybackLength:
                AudioManager.ScheduleMixerEvent(evt, ctx.EndTime + def.MixerChangeTTL);
                break;
            case MixerBehavior.PlaybackLengthOnly:
                AudioManager.ScheduleMixerEvent(evt, ctx.EndTime);
                break;
        }
        return def.MixerChangeTTL;
    }
}
```

---

## 6. Voir aussi

- [`02_flux_execution.md`](02_flux_execution.md)
- [`05_contraintes.md`](05_contraintes.md)
- [`services/04_canaux_et_limites.md`](services/04_canaux_et_limites.md)
- [`services/05_mixage.md`](services/05_mixage.md)