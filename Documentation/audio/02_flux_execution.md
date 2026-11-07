# 02 — Flux d'exécution

**Rôle** : ordre d'initialisation et chaîne complète de lecture d'un son.

---

## 1. Initialisation

```text
AudioManager.Init(audioSourceManager, deps, simulation)         0x183B343B0
  ├─ crée les configurations de canal (IAudioConfigurationBase) :
  │     AlertAudioConfiguration(am, channel, asm)                0x183CB6280
  │     DialogAudioConfiguration(am)                            0x182502B10
  │     EnvironmentSFXAudioConfiguration(asm, am)               0x183CB6A50
  │     UnitSFXConfiguration(asm, am, clientGlobalConfig)       0x183CB6B00
  │   puis AudioChannelState(config, am) pour chacune           0x183B29750
  ├─ SparseDataSet<uint> + Dictionary<uint,uint> (_soundTypeEventCount/_soundTypeCountSum)
  ├─ InitializeAudioConfiguration()                             0x183B367A0
  │     lit AudioSpeakerMode, log "Speaker mode = ..." / "Saving speaker config ..."
  ├─ InitializeAudioMixer(AudioMixer)                           0x183B356D0
  ├─ abonne GameCreatedEvent / GameCompletedEvent
  ├─ AudioSourceManager.AudioFinished += ...
  └─ abonne les signaux : LooseAudioSignal, ControlGroupChangedSignal,
        ShowLoadingScreenSignal, HideLoadingScreenSignal, Action<SimPlayer>

AudioManager.LateUpdate()                                       0x183B392C0
  ├─ AudioSourceManager.InternalUpdate()                        0x183B9FD70
  ├─ AudioManager.InternalUpdate()                              0x183B39350
  └─ catch :
        Debug.LogError("********AUDIO CRASHED! AUDIO WILL NOT WORK UNTIL
                        GAME CLIENT RESTART *************")
        Debug.LogException(ex)
        set_enabled(false)                                      0x1850846B0

MusicManager.Init(audioManager, audioSourceManager, simulation,
                  deckSelector)                                 0x183CB9A00
  ├─ new AudioOwner(...)
  ├─ add_FrameUpdatedEvent(Simulation_FrameUpdated)             0x183E5F7B0
  └─ SignalsService.GetStream(...) (loadout / main screen)      0x1808FC310
```

**Point clé** : `AudioManager.LateUpdate` est **défensif**. Toute exception coupe
l'audio pour toute la session (`set_enabled(false)`), d'où le message « CRASHED ».

---

## 2. Chaîne de lecture

```text
AudioEventConfig.Play(eventContext)                             0x183BAB180
  ├─ résout IAudioManager (deps) et IEventOwner (eventContext.EventOwner)
  ├─ applique les IAudioProperty (dont LostOwnerProperty)
  ├─ compare AudioOwner.TransitionEndTime(...) (0x183CB38C0) à
  │  AudioSource.get_dspTime() (0x185015950) :
  │     écart -> Debug.LogWarning("There is a gap between audio " + name +
  │                                ", contact programmer to debug")  (0x186B0C138)
  └─ AudioOwner.TrackSeamlessTransition(handle, eventHashCode)  0x183CB4640
     renvoie un PlaybackContextHandle

IAudioManager.PlayAudio(owner, state, dspTime, channel, soundEvent,
                        lost, position, attachTo)               0x183B3A090
  ├─ CanPlaySoundEvent(ownerId, state, channel, soundEvent)     0x183B38A20
  │     délègue à IAudioConfigurationBase (par AudioChannelType)
  ├─ TryGetPlaybackContext(soundEvent, out context)             0x183B3A7C0
  │     UnsafeGenericPool<PlaybackContext>.Get()
  │     Id = IdRegistry.CreateId()                              0x183781690
  └─ renvoie PlaybackContextHandle (struct { Id })
```

### `AudioSourceManager` — pool

```text
GetAvailableAudioSource(attachTo, canUseReserve)                0x183B9F5D0
  ├─ UnsafeGenericPool<ActiveAudioSource>.Get()                 0x186B028D0
  ├─ Id (TypeInfo 0x186B35418)
  └─ renvoie un ActiveAudioSource (State = Setup)
```

---

## 3. Lecture d'un conteneur (dispatch par état)

| Type d'état | `Play` | Comportement prouvé |
|---|---|---|
| `NullContainerState` | `0x183B2FA20` | `Debug.LogWarning("NullContainer played!")` |
| `LoopContainerState` | `0x183B2DCE0` | `RandomUtil.Range` ; si non-loop : `LogError("non loop container created a loop context")` ; `RegisterUpdate` (`0x183B3A5D0`) ; `AudioOwner.Track` (`0x183CB3B10`) |
| `RandomContainerState` | `0x183B31F00` | `Resolve` → `RandomCollection.GetNextItem(RandomStyle)` (`0x183780BF0`) → `TryGetPlaybackContext` |
| `SequenceContainerState` | `0x183B32500` | `RandomUtil.Range` puis `TryGetPlaybackContext` (avance dans `_sequenceClips`) |
| `ParallelContainerState` | `0x183B30530` | `RandomUtil.Range` → `SoundCollectionState.ShouldPlay` (`0x183CBCEB0`) → `GetNextSoundClip` (`0x183CBD0C0`) → `GetAvailableAudioSource` → `SetupAudioSource` (`0x183B2BA50`) → `ActiveAudioSource.FadeIn` (`0x183B9DB30`) → `AddPlayerContext` (`0x183CBCFD0`) → `Track` → `ScheduleEndTime` (`0x183B9E050`) |
| `MixerContainerState` | `0x183B2EEF0` | construit `MixerSetting[]` → `QueuedMixerEvent` → `AudioManager.PlayMixerEvent` (`0x183B38E60`) ; programme dans `_futureMixerEventList` |

### `AudioContainerState` (base)

| Méthode | VA | Rôle |
|---|---|---|
| `ShouldPlay()` | `0x183B2D080` | décide de jouer (cooldown, chance) |
| `ShouldPlayCooldown()` | `0x183B2CFE0` | vérifie `_playCooldown` |
| `SetupAudioSource(...)` | `0x183B2BA50` | configure la source |
| `SetupAudioSourceParameters(...)` | `0x183B2C210` | volume/pitch/3D |
| `Stop(context)` | `0x183B2D0E0` | arrête |
| `StopScheduled(context, dsp)` | `0x183B2D230` | arrêt programmé |

### `SoundCollectionState`

| Méthode | VA | Rôle |
|---|---|---|
| `GetNextSoundClip(RandomStyle)` | `0x183CBD0C0` | `ResetState()` (`0x183CBC710`) puis `RandomCollection.GetNextItem` |
| `ShouldPlay(applyLimit, context)` | `0x183CBCEB0` | filtre (limites/chance) |
| `AddPlayerContext(handle)` | `0x183CBCFD0` | enregistre un playback |

---

## 4. Cycle de vie d'une source

```text
AudioSourceState : Setup(0) -> Scheduled(1) -> FadeIn(2) -> Playing(3)
                   -> FadeOut(4) -> Stopped(5)

ActiveAudioSource.FadeIn(scheduledDspTime, fadeInTime=0.1, fromVolume=0)  0x183B9DB30
ActiveAudioSource.FadeOut(fadeOutTime=0.1)                                0x183B9DDE0
ActiveAudioSource.FadeToVolume(from, to)
ActiveAudioSource.ScheduleEndTime(endTime, fadeOutTime=0.1)               0x183B9E050
ActiveAudioSource.IsFinished() / GetEndTime() / GetPlayLength() / GetStartTime()
ActiveAudioSource.StopPlaying() / StopScheduled(stopAt) / Clean()
```

`ScheduleEndTime` : mémorise `FadeOutTime`/`FadeOutStartTime` et l'heure de fin ;
la source passe à `FadeOut` quand `dspTime` atteint `endTime - fadeOutTime`.

---

## 5. Canaux et limites

```text
AudioChannelState.ProcessUpdate()                               0x183B29A20
  └─ parcourt ActivePlayback ; en cas d'index hors bornes :
        ThrowArgumentOutOfRange_IndexException()                0x1835BAE20

AudioChannelState.CanPlaySound(owner, state, soundEvent)        0x183B29C10
  └─ IAudioConfigurationBase.CanPlaySound(...)

AudioChannelState.LimitModeHandling()                           0x183B29D00
  └─ IAudioConfigurationBase.LimitModeHandling()
```

Voir [`11_mixage_et_canaux.md`](11_mixage_et_canaux.md) pour les modes de limite.

---

## 6. Announcer et musique

```text
AnnouncerManager.TriggerAnnouncerTimelineEvent(ctx, unit, pos, req)   0x183B27DC0
  └─ EvaluateRequirement(...) → TriggerAlertEvent(ctx, alert)         0x183B28040
        GenericPool<AlertContext> → AddUnitAlert                     0x183B248B0
        Camera.main.IsViewableFrom                                   0x183BFD960
        log "Announcer audio container not properly set up for "     0x186AED590
        log "Fail to create alert context, check alert event set up" 0x186AED580

AnnouncerManager.PlayFTUEAnnouncerAudio(event, owner)                 0x183B28B70
  └─ GetFTUEVOBasedOnEventIntKey(event) (0x183B28CD0) → IAudioManager.PlayAudio

MusicManager.StartInGamePlaylist() / StartLobbylist() / StartFTUEPlaylist()
  0x183CBA070 / 0x183CBA0C0 / 0x183CBA040
  └─ CleanUp() (0x183CB9FB0) puis StartPlaylist(playlist, bool) (0x183CBB330)
MusicManager.LoadPlaylist(index)                                      0x183CBB4A0
  └─ hors bornes : LogWarning("Index " + i + " is outside of range for
                    playlist count = " + n + ". Defaulting to 0.")
MusicManager.FadeCurrentPlaylist(stopAbruptly, fadeOut)               0x183CBB2B0
  └─ AudioOwner.Release(stopAbruptly, fadeOut)                        0x183CB48E0
```

---

## 7. Voir aussi

- [`09_modele_de_donnees.md`](09_modele_de_donnees.md)
- [`10_chargement_et_assets.md`](10_chargement_et_assets.md)
- [`fonctions/README.md`](fonctions/README.md)
