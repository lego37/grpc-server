# fonctions/02 — Pool et lecture des sources

**Rôle** : prouver la réservation d'une source et son cycle fade/fin.
**État** : **complet**.

---

## 1. `AudioSourceManager.GetAvailableAudioSource(attachTo, canUseReserve)` — `0x183B9F5D0`

```text
source = UnsafeGenericPool<ActiveAudioSource>.Get()   // 0x186B028D0
source.Init(PoolObject<AudioSource>, pitch)
source.AttachTo = attachTo
source.State = AudioSourceState.Setup
```

Preuve : `TypeInfo:UnsafeGenericPool<ActiveAudioSource>` (`0x186B028D0`),
`TypeInfo:Id` (`0x186B35418`).

## 2. `AudioSourceManager.InternalUpdate()` — `0x183B9FD70`

```text
pour chaque ActiveAudioSource de _inUseAudioSources :
    if source.IsFinished()               // 0x183B9D8B0
       || !source.AudioSource.isPlaying() // 0x185018210
        -> _tempFinishedAudio.Add(...)    // SparseSet.Add 0x183781CE0
           GetIndex 0x183782430 ; ReleaseId 0x183781850
    else if dspTime >= source.GetEndTime()   // 0x183B9E2B0 / 0x185015950
        -> FadeOutAudioSource(source)         // 0x183B9FB90
    else
        -> FadeToAudioSource(source)          // 0x183B9F9C0
```

`ProcessUpdate()` (`0x183B9F0E0`) = `jmp InternalUpdate` (`0x183B9FD70`).

## 3. `ActiveAudioSource`

`FadeIn(scheduledDspTime = 0, fadeInTime = 0.1, fadeFromVolume = 0)` —
`0x183B9DB30` : passe l'état à `FadeIn`, mémorise `FadeInTime`/`FadeInStartTime`
et le volume cible.

`ScheduleEndTime(endTime, fadeOutTime = 0.1)` — `0x183B9E050` : mémorise la fin
et le fondu de sortie ; la source passe à `FadeOut` à `endTime - fadeOutTime`.

Autres : `FadeOut` (`0x183B9DDE0`), `FadeToVolume`, `IsFinished`
(`0x183B9D8B0`), `GetEndTime` (`0x183B9E2B0`), `Clean()`, `AssignId(IdRegistry)`.

## 4. `AudioSourcePool : Pool<AudioSource>`

Redéfinit `CreatePooledItem`, `OnTakeFromPool`, `OnReleasedToPool`,
`OnDestroyPoolObject`. Plafond global : `AudioSourceManager.MaxAudioObjectCount
= 512`.

## 5. Réimplémentation

```csharp
public ActiveAudioSource GetAvailableAudioSource(
    IntKey<TransformLabel> attachTo, bool canUseReserve)
{
    var src = UnsafeGenericPool<ActiveAudioSource>.Get();   // 0x186B028D0
    if (src == null) return null;
    src.Init(_audioSourcePool.Take(), /*pitch*/ 1f);
    src.AttachTo = attachTo;
    src.State = AudioSourceState.Setup;
    return src;
}

public void InternalUpdate()
{
    foreach (var src in _inUseAudioSources)                 // SparseDataSet
    {
        if (src.IsFinished() || !src.AudioSource.IsPlaying)
        {
            _tempFinishedAudio.Add(src.ID.Value, out _);    // 0x183781CE0
            src.ReleaseId(_activeAudioSourceIdRegistry);     // 0x183781850
            continue;
        }
        if (AudioSettings.dspTime >= src.GetEndTime())
            FadeOutAudioSource(src);                         // 0x183B9FB90
        else
            FadeToAudioSource(src);                          // 0x183B9F9C0
    }
}
```

## 6. Preuves

| Affirmation | Niveau | Preuve |
|---|---|---|
| source poolée | prouvé | `0x183B9F5D0` |
| fade in/out, planification de fin | prouvé | `0x183B9DB30`, `0x183B9FB90`, `0x183B9E050` |
| `InternalUpdate` fade/fin/release | prouvé | `0x183B9FD70` |
| plafond 512 | prouvé | `AudioSourceManager.MaxAudioObjectCount` |

**État** : complet.

---

## 7. Voir aussi

- [`../services/03_playback.md`](../services/03_playback.md)
- [`../fonctions/01_play_audio.md`](01_play_audio.md)