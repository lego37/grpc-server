# services/03 — Manager, playback et sources

**Namespace** : `Uncapped`. **État** : **complet**. **Types** : 12.

| Type | Base | Champs (offset) | Rôle |
|---|---|---|---|
| `AudioManager` | `MonoBehaviour, IAudioManager` | `_audioContainerStates`@0x30, `_soundState`@0x38, `_playerbackContextRegistry`@0x40, `_registeredAudioOwner`@0x48, `_activePlayback`@0x50, `_updatingContext`@0x58, `_futureSoundEventList`@0x60, `_mixerEventQueue`@0x68, `_futureMixerEventList`@0x70, `_soundTypeEventCount`@0x78, `_soundTypeCountSum`@0x80, `MasterMixer`@0x88, `_audioChannels`@0x90, `_audioSourceManager`@0xC0, `_mainListener`@0xD0, `_cyclicDetectionVisitedNodes`@0xD8 | orchestrateur |
| `IAudioManager` | interface | — | contrat |
| `PlaybackContext` | class (poolé) | `Id`@0x10, `AudioOwner`@0x14, `SoundState`@0x20, `SoundEventType`@0x28, `AudioChannelType`@0x2C, `LostOwnerBehaviour`@0x30, `PlayPosition`@0x34, `StartTime`@0x48, `EndTime`@0x50, `AttachTo`@0x58, `Parent`@0x5C, `Childs`@0x68, `LongestPlayTime`@0x70, `PlaybackDelay`@0x78, `PlaybackOffset`@0x80, `ActiveAudioSources`@0x88, `_currentLoopCount`@0x90 | contexte de lecture |
| `PlaybackContextHandle` | struct | `ID`@0x0 (`Id`) | handle |
| `AudioOwner` | class | `_id`@0x10, `_transformProvider`@0x18, `_audioManager`@0x20, `_audioSourceManager`@0x28, `_activePlayback`@0x30, `_seamlessTransitionPlayback`@0x38 | propriétaire logique |
| `AudioSourceManager` | `ITimePresenter` | `AudioFinished`@0x10, `_audioSourcePool`@0x18, `_inUseAudioSources`@0x20 (`SparseDataSet<ActiveAudioSource>`), `_tempFinishedAudio`@0x28, `_activeAudioSourceIdRegistry`@0x30, `_musicPitch`@0x38, `_sfxPitch`@0x3C | pool + update |
| `ActiveAudioSource` | class (poolé) | `AudioSource`@0x10, `FadeGoalVolume`@0x20, `FadeFromVolume`@0x24, `FadeOutVolume`@0x28, `State`@0x2C, `FadeInTime`@0x30, `FadeInStartTime`@0x38, `FadeOutTime`@0x40, `FadeOutStartTime`@0x48, `SoundEventType`@0x50, `LostOwnerBehaviour`@0x54, `TriggerName`@0x58, `Pitch`@0x60, `AttachTo`@0x64, `PlaybackOffset`@0x68, `_id`@0x6C | source active |
| `AudioSourcePool` | `Pool<AudioSource>` | — | fabrique de sources |
| `IAudioSourcePool` | interface | — | `Take()` |
| `AudioSourceState` | enum | — | `Setup/Scheduled/FadeIn/Playing/FadeOut/Stopped` |
| `ActiveSoundEventSorter` | class (`IComparer<double>`) | — | tri des événements |
| `AudioLoopHandle` | class (`IEventHandle, IDisposable`) | `Config`@0x10, `_playback`@0x18 | handle loopé |

---

## `AudioManager`

| Méthode | VA |
|---|---|
| `Init(AudioSourceManager, IGameDependenciesProvider, Simulation)` | `0x183B343B0` |
| `LateUpdate()` | `0x183B392C0` |
| `InternalUpdate()` | `0x183B39350` |
| `PlayAudio(...)` | `0x183B3A090` |
| `CanPlaySoundEvent(...)` | `0x183B38A20` |
| `TryGetPlaybackContext(...)` | `0x183B3A7C0` |
| `Resolve(handle)` | `0x183B32E70` |
| `CancelPlayback(handle, stopNow)` | `0x183B32EE0` |
| `ApplyLimitLoop(handle)` | `0x183B33290` |
| `RegisterAudioContainer(AudioContainer)` | `0x183B37E10` |
| `RegisterSoundCollectionState(SoundCollection)` | `0x183B37B70` |
| `RegisterOwner(AudioOwner)` / `DeRegisterOwner` | `0x183B36B90` / `0x183B36D40` |
| `GetOwner(int)` | `0x183B36DA0` |
| `GetAudioChannel(AudioChannelType)` | `0x183B35640` |
| `PlayMixerEvent` / `ScheduleMixerEvent` / `RescheduleMixerEvent` | `0x183B38E60` / `0x183B38F50` / `0x183B390C0` |
| `ResetAudio()` / `ResetAudioStates()` | `0x183B36E00` / `0x183B37010` |

`AudioManager.LateUpdate` (`0x183B392C0`) = `AudioSourceManager.InternalUpdate`
(`0x183B9FD70`) + `AudioManager.InternalUpdate` (`0x183B39350`), protégé par un
`try/catch` qui logge « AUDIO CRASHED » et désactive le composant.

## `PlaybackContext` / `PlaybackContextHandle`

```csharp
public struct PlaybackContextHandle : IEquatable<PlaybackContextHandle>
{
    public Id ID;                       // 0x0
    public static implicit operator Id(PlaybackContextHandle h) => h.ID;
    public static explicit operator PlaybackContextHandle(Id id) => new(id);
}
```

`PlaybackContext` est **poolé** (`UnsafeGenericPool<PlaybackContext>`,
`0x186AECBB0`) et identifié par `IdRegistry.CreateId()` (`0x183781690`).
`ShouldLoop(IAudioManager)` / `Looped()` / `GetProgress` gèrent les boucles.

## `AudioOwner`

| Méthode | Rôle |
|---|---|
| `Init(id, ITransformProvider)` | initialise |
| `RegisterAudioManager(am)` | rattache le manager |
| `Track(context, asm)` | suit un playback |
| `TrackSeamlessTransition(handle, hash)` | transition continue |
| `TransferTo(context, owner)` | transfère un son |
| `Release(stopAbruptly, fadeOut)` | libère (fondu) |
| `StopAll()` / `AnyActiveSound()` | arrêt total |
| `TransitionEndTime(setId)` | fin de la transition en cours |
| `GetVolume()` / `GetGoalVolume()` / `GetPlayingName()` | inspection |

## `AudioSourceManager`

| Méthode | VA | Rôle |
|---|---|---|
| `Init(ClientGlobalConfigDefinition, GameServerIntegration)` | `0x183B9ED10` | prépare le pool (max 512) |
| `ProcessUpdate()` | `0x183B9F0E0` | `jmp InternalUpdate` (`0x183B9FD70`) |
| `InternalUpdate()` | `0x183B9FD70` | fade/fin/`ReleaseId` |
| `GetAvailableAudioSource(attachTo, canUseReserve)` | `0x183B9F5D0` | réserve une source |
| `Resolve(uint)` | `0x183B9F550` | source par id |
| `GetInUseSources()` | `0x183B9F4E0` | `ReadOnlySpan<ActiveAudioSource>` |
| `Reset()` / `EditorReset(bool)` | `0x183B9F0F0` / `0x183B9F2A0` | remise à zéro |

`InternalUpdate` : `IsFinished()` (`0x183B9D8B0`), `AudioSource.isPlaying`
(`0x185018210`), `GetEndTime()` (`0x183B9E2B0`), `dspTime` (`0x185015950`),
`FadeToAudioSource` (`0x183B9F9C0`), `FadeOutAudioSource` (`0x183B9FB90`),
`SparseSet.Add`/`GetIndex`, `ReleaseId` (`0x183781850`).

## `ActiveAudioSource`

| Méthode | VA / rôle |
|---|---|
| `Init(PoolObject<AudioSource>, pitch)` | prépare |
| `FadeIn(scheduledDspTime=0, fadeInTime=0.1, fromVolume=0)` | `0x183B9DB30` |
| `FadeOut(fadeOutTime=0.1)` | `0x183B9DDE0` |
| `FadeToVolume(from, to)` | fondu vers un volume |
| `ScheduleEndTime(endTime, fadeOutTime=0.1)` | `0x183B9E050` |
| `StopPlaying()` / `StopScheduled(stopAt)` | arrêt |
| `IsFinished()` | `0x183B9D8B0` |
| `Clean()` / `AssignId(IdRegistry)` / `ReleaseId` | cycle de vie |

## Réimplémentation (PlayAudio)

```csharp
public PlaybackContextHandle PlayAudio(
    AudioOwner owner, AudioContainerState state, double scheduledDspTime = 0,
    AudioChannelType channel = 0, SoundEventType evt = 0,
    LostOwnerReleaseBehaviour lost = LostOwnerReleaseBehaviour.Fadeout,
    Vector3? position = null, IntKey<TransformLabel> attachTo = null)
{
    if (!CanPlaySoundEvent(owner?.ID, state, channel, evt))   // 0x183B38A20
        return default;

    var ctx = UnsafeGenericPool<PlaybackContext>.Get();       // 0x186AECBB0
    ctx.Init(IdRegistry.CreateId());                          // 0x183781690
    ctx.SoundState = state; ctx.AudioChannelType = channel;
    ctx.SoundEventType = evt; ctx.LostOwnerBehaviour = lost;
    ctx.AttachTo = attachTo; ctx.StartTime = scheduledDspTime;
    _activePlayback[ctx.Id] = ctx;
    RegisterUpdate(ctx.Id);                                    // 0x183B3A5D0
    return ctx.Id;
}
```

## Preuves

| Affirmation | Niveau | Preuve |
|---|---|---|
| `PlayAudio` → `CanPlaySoundEvent` + `TryGetPlaybackContext` | prouvé | `0x183B3A090` |
| contexte poolé + id | prouvé | `0x183B3A7C0` |
| pool source | prouvé | `0x183B9F5D0` |
| `InternalUpdate` fade/fin | prouvé | `0x183B9FD70` |
| `LateUpdate` défensif | prouvé | `0x183B392C0` |
| handles loopés poolés | prouvé | `0x183BAB690` |

**État** : complet.

---

## Voir aussi

- [`../02_flux_execution.md`](../02_flux_execution.md)
- [`../fonctions/01_play_audio.md`](../fonctions/01_play_audio.md)
- [`../fonctions/02_playback_sources.md`](../fonctions/02_playback_sources.md)