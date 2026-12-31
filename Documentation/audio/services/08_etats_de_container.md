# services/08 — États runtime des conteneurs

**Namespace** : `Uncapped`. **État** : **complet**. **Types** : 6.

| Type | Base | Champs propres (offset) | `Play` |
|---|---|---|---|
| `AudioContainerState` | `ILifecycle` (abstrait) | `_audioManager`@0x10, `_audioSourceManager`@0x18, `_definition`@0x20, `_playCooldown`@0x28, `_lastPlayedPlaybackOffset`@0x30, `_preloadsRemaining`@0x34 | abstrait |
| `LoopContainerState` | `AudioContainerState` | `_soundState`@0x38 (`SoundCollectionState`) | `0x183B2DCE0` |
| `ParallelContainerState` | `AudioContainerState` | `_soundStates`@0x38, `_childStates`@0x40 | `0x183B30530` |
| `RandomContainerState` | `AudioContainerState` | `_randomCollection`@0x38 | `0x183B31F00` |
| `SequenceContainerState` | `AudioContainerState` | `_sequenceClips`@0x38, `_activePlaybackHandle`@0x40 | `0x183B32500` |
| `NullContainerState` | `AudioContainerState` | — | `0x183B2FA20` |

---

## `AudioContainerState` (base)

| Méthode | VA | Rôle |
|---|---|---|
| `Play(context, isScheduledLoop)` | abstrait | joue |
| `ShouldPlay()` | `0x183B2D080` | décision |
| `ShouldPlayCooldown()` | `0x183B2CFE0` | cooldown |
| `SetupAudioSource(...)` | `0x183B2BA50` | configure la source |
| `SetupAudioSourceParameters(...)` | `0x183B2C210` | volumétrie/3D |
| `SetupAudioClip(...)` | `0x183B2BCF0` | affecte le clip |
| `Stop(context)` | `0x183B2D0E0` | arrêt |
| `StopScheduled(context, dsp)` | `0x183B2D230` | arrêt programmé |
| `PlaybackContextRelease(handle)` | `0x1806AF170` | fin de playback |
| `ResetAudio()` | `0x1806AF170` | remise à zéro |
| `HasLoop()` / `GetLoopPlaybackOffset()` / `GetPlayCooldown()` | `0x1806D5BA0` / `0x183B2D060` / `0x180834B40` | boucle/cooldown |
| `ChildrenEndWithParent()` / `ShouldDelayContainer()` / `ShouldParentContainerDelay()` | `0x1806E1550` / `0x183B2CDF0` / `0x183B2CE70` | délais |

Champs `_definition` (l'asset), `_playCooldown` (délai), `_preloadsRemaining`
(préchargement), `_lastPlayedPlaybackOffset`.

## `LoopContainerState` — `0x183B2DCE0`

```text
si IsScheduledLoop && !definition.HasLoop() :
    Debug.LogError("non loop container created a loop context")   // 0x186AED180
RandomUtil.Range(...) (loop delay / override)
AudioManager.RegisterUpdate(handle)                                // 0x183B3A5D0
AudioManager.GetOwner(ownerId)                                     // 0x183B36DA0
AudioOwner.Track(context, audioSourceManager)                      // 0x183CB3B10
```

`ShouldPlayLoop(context)` décide de rejouer ; `GetLoopTime(context)` calcule le
délai.

## `ParallelContainerState` — `0x183B30530`

```text
Resolve(parentHandle)                         0x183B32E70
RandomUtil.Range(...)  (par collection / child)
SoundCollectionState.ShouldPlay             0x183CBCEB0
SoundCollectionState.GetNextSoundClip       0x183CBD0C0
AudioSourceManager.GetAvailableAudioSource  0x183B9F5D0
AudioContainerState.SetupAudioSource        0x183B2BA50
ActiveAudioSource.FadeIn                    0x183B9DB30
SoundCollectionState.AddPlayerContext       0x183CBCFD0
AudioOwner.Track / Resolve                  0x183CB3B10 / 0x183B9F550
ActiveAudioSource.ScheduleEndTime           0x183B9E050
```

## `RandomContainerState` — `0x183B31F00`

```text
Resolve(parentHandle)                        0x183B32E70
RandomCollection.GetNextItem(defaultStyle)   0x183780BF0
TryGetPlaybackContext(...)                   0x183B3A7C0
```

`GetNextRandomClip(RandomStyle = 5)` choisit un `RandomClip` dans
`RandomContainer.RandomClips`.

## `SequenceContainerState` — `0x183B32500`

```text
RandomUtil.Range(...)   (délai initial)
TryGetPlaybackContext(...)                    0x183B3A7C0
```

Avance dans `_sequenceClips` ; `_activePlaybackHandle` suit le clip courant ;
`ShouldPlay()` vérifie la fin du clip précédent.

## `NullContainerState` — `0x183B2FA20`

```text
Debug.LogWarning("NullContainer played!")   // 0x186AECFA8
return 0
```

Utilisé pour neutraliser une référence manquante sans interrompre le jeu.

## Réimplémentation

```csharp
public abstract class AudioContainerState
{
    protected AudioManager _audioManager;          // 0x10
    protected AudioSourceManager _audioSourceManager; // 0x18
    protected AudioContainer _definition;          // 0x20
    private double _playCooldown;                  // 0x28
    protected float _lastPlayedPlaybackOffset;     // 0x30
    protected int _preloadsRemaining;              // 0x34

    public abstract double Play(PlaybackContext ctx, bool isScheduledLoop);
    public virtual bool ShouldPlay() => true;       // 0x183B2D080
}
```

## Preuves

| Affirmation | Niveau | Preuve |
|---|---|---|
| champs/offsets | prouvé | `_audio_api.txt` |
| `NullContainer played!` | prouvé | `0x183B2FA20` (`0x186AECFA8`) |
| `non loop container created a loop context` | prouvé | `0x183B2DCE0` (`0x186AED180`) |
| dispatch parallel | prouvé | `0x183B30530` |
| dispatch random | prouvé | `0x183B31F00` (`0x183780BF0`) |
| dispatch sequence | prouvé | `0x183B32500` |

**État** : complet.

---

## Voir aussi

- [`../02_flux_execution.md`](../02_flux_execution.md) §3
- [`../fonctions/03_container_play.md`](../fonctions/03_container_play.md)
- [`01_containers.md`](01_containers.md)