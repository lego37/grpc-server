# fonctions/03 — Lecture des conteneurs

**Rôle** : prouver le dispatch `Play` des états de conteneur et la sélection de
clip.
**État** : **complet**.

---

## 1. `AudioContainerState.Play(context, isScheduledLoop)` — abstrait

| État | VA | Séquence |
|---|---|---|
| `NullContainerState` | `0x183B2FA20` | `Debug.LogWarning("NullContainer played!")` |
| `LoopContainerState` | `0x183B2DCE0` | `RandomUtil.Range` ; erreur si non-loop ; `RegisterUpdate` ; `GetOwner` ; `Track` |
| `ParallelContainerState` | `0x183B30530` | `Resolve` ; `RandomUtil.Range` ; `ShouldPlay` ; `GetNextSoundClip` ; `GetAvailableAudioSource` ; `SetupAudioSource` ; `FadeIn` ; `AddPlayerContext` ; `Track` ; `ScheduleEndTime` |
| `RandomContainerState` | `0x183B31F00` | `Resolve` ; `GetNextItem(RandomStyle)` ; `TryGetPlaybackContext` |
| `SequenceContainerState` | `0x183B32500` | `RandomUtil.Range` ; `TryGetPlaybackContext` |

## 2. `AudioContainerState.SetupAudioSource(...)` — `0x183B2BA50`

Affecte le `SoundClip`/`AudioClip` à l'`ActiveAudioSource` et applique les
paramètres (`SetupAudioSourceParameters` `0x183B2C210`).

## 3. `SoundCollectionState.GetNextSoundClip(RandomStyle = 5)` — `0x183CBD0C0`

```text
ResetState()                          // 0x183CBC710
i = RandomCollection.GetNextItem(style)  // 0x183780BF0
return SoundClips[i]
```

## 4. `SoundCollectionState.ShouldPlay(applyLimit, context)` — `0x183CBCEB0`

Applique la chance et les limites (`LimitMode`/`MaxSoundLimit`) avant de jouer.

## 5. Réimplémentation

```csharp
public sealed class ParallelContainerState : AudioContainerState
{
    public override double Play(PlaybackContext ctx, bool isScheduled)
    {
        var def = (ParallelContainer)Definition;
        foreach (var sc in def.SoundCollections)
        {
            var state = _audioManager.RegisterSoundCollectionState(sc);
            if (!state.ShouldPlay(true, ctx)) continue;            // 0x183CBCEB0
            SoundClip clip = state.GetNextSoundClip();             // 0x183CBD0C0
            var src = _audioSourceManager.GetAvailableAudioSource(ctx.AttachTo, false); // 0x183B9F5D0
            SetupAudioSource(src, clip, clip.GetAudioClip(), state, ctx); // 0x183B2BA50
            src.FadeIn(ctx.StartTime);                              // 0x183B9DB30
            state.AddPlayerContext(ctx.Id);                        // 0x183CBCFD0
            _audioManager.GetOwner(ctx.AudioOwner.Value).Track(ctx, _audioSourceManager); // 0x183CB3B10
            src.ScheduleEndTime(ctx.GetEndTime(_audioSourceManager)); // 0x183B9E050
        }
        return 0d;
    }
}
```

## 6. Preuves

| Affirmation | Niveau | Preuve |
|---|---|---|
| 6 états avec leur `Play` | prouvé | `0x183B2FA20`/`0x183B2DCE0`/`0x183B30530`/`0x183B31F00`/`0x183B32500` |
| sélection de clip | prouvé | `0x183CBD0C0` |
| `SetupAudioSource` | prouvé | `0x183B2BA50` |

**État** : complet.

---

## 7. Voir aussi

- [`../services/08_etats_de_container.md`](../services/08_etats_de_container.md)
- [`../services/02_collections_et_clips.md`](../services/02_collections_et_clips.md)