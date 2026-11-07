# services/01 — Conteneurs (définitions)

**Namespace** : `Uncapped`. **État** : **complet**. **Types** : 5.

| Type | Base | Champs propres (offset) | Crée |
|---|---|---|---|
| `AudioContainer` | `ScriptableObject` | `ChanceToPlay`@0x18, `Pitch`@0x1C, `Volume`@0x24, `OverrideFadeIn`@0x2C, `FadeInTimeMilliseconds`@0x30, `InitialPlayDelay`@0x34, `PlayCooldown`@0x3C, `PlaybackOffset`@0x44, `ResumeFromPreviousPlay`@0x4C, `EnableLoopPlaybackOffset`@0x4D, `IsDirty`@0x4E | `AudioContainerState` (abstrait) |
| `LoopContainer` | `AudioContainer` | `LoopIndefinitely`@0x50, `LoopCount`@0x54, `EnableLoopOverride`@0x58, `LoopOverrideRange`@0x5C, `LoopDelay`@0x64, `SoundCollection`@0x70, `LocalizedSoundCollection`@0x78 | `LoopContainerState` |
| `ParallelContainer` | `AudioContainer` | `SoundCollections`@0x50, `LocalizedSoundCollections`@0x58, `Children`@0x60, `_childrenHashes`@0x68, `_soundCollectionsHashes`@0x70, `_localizedSoundCollectionsHashes`@0x78 | `ParallelContainerState` |
| `RandomContainer` | `AudioContainer` | `RandomClips`@0x50, `DefaultRandomStyle`@0x58, `DontRepeatLastNClips`@0x5C | `RandomContainerState` |
| `SequenceContainer` | `AudioContainer` | `_sequenceClips`@0x50 (`SequenceClip[]`) | `SequenceContainerState` |

---

## Comportement

- `AudioContainer` est la **base commune** : chance, pitch, volume, fade-in,
  délai initial, cooldown, offset de lecture.
- `CreateAudioState(AudioManager, AudioSourceManager)` est **abstrait** : chaque
  sous-classe produit son état runtime (voir [`08`](08_etats_de_container.md)).
- `PlayLengthUI()` est abstrait (longueur affichée dans l'éditeur).
- `OnlySupportOneSoundCollection` / `ShowResumeOption` / `OnValidate` sont des
  hooks d'éditeur (validation).
- `LoopContainer` porte une `SoundCollection` (ou une collection localisée) et
  les paramètres de boucle.
- `ParallelContainer` joue en parallèle `SoundCollections` et/ou `Children`
  (`AudioContainer[]`).
- `RandomContainer` sélectionne dans `RandomClips` selon `DefaultRandomStyle`
  et `DontRepeatLastNClips`.
- `SequenceContainer` joue `_sequenceClips` dans l'ordre (avec `InitialDelay`).

## Réimplémentation

```csharp
public abstract class AudioContainer : ScriptableObject
{
    [Range(0, 100)] public float ChanceToPlay;   // 0x18
    public Vector2 Pitch;                         // 0x1C
    public Vector2 Volume;                        // 0x24
    public bool OverrideFadeIn;                   // 0x2C
    public float FadeInTimeMilliseconds;          // 0x30
    public Vector2 InitialPlayDelay;              // 0x34
    public Vector2 PlayCooldown;                  // 0x3C
    public Vector2 PlaybackOffset;                // 0x44
    public bool ResumeFromPreviousPlay;           // 0x4C
    public bool EnableLoopPlaybackOffset;         // 0x4D

    public abstract AudioContainerState CreateAudioState(
        AudioManager audioManager, AudioSourceManager audioSourceManager);
    public abstract float PlayLengthUI();
}

public sealed class LoopContainer : AudioContainer
{
    public bool LoopIndefinitely;                 // 0x50
    public int LoopCount;                         // 0x54
    public bool EnableLoopOverride;               // 0x58
    public Vector2 LoopOverrideRange;             // 0x5C
    public Vector2 LoopDelay;                     // 0x64
    public SoundCollection SoundCollection;       // 0x70
    public LocalizedSoundCollectionAccess LocalizedSoundCollection; // 0x78

    public override AudioContainerState CreateAudioState(
        AudioManager am, AudioSourceManager asm)
        => new LoopContainerState(am, asm, this);
    public override float PlayLengthUI() => LoopDelay.y;
}
```

## Preuves

| Affirmation | Niveau | Preuve |
|---|---|---|
| champs/offsets | prouvé | `_audio_api.txt` |
| `CreateAudioState` abstrait | prouvé | signature `AudioContainer` |
| `LoopContainerState` / `RandomContainerState` / etc. instanciés | prouvé | `_audio_table.u8.md` + `DiffableCs` |
| dispatch `Play` | prouvé | `0x183B2DCE0` (loop), `0x183B31F00` (random), `0x183B32500` (sequence), `0x183B30530` (parallel) |

**État** : complet.

---

## Voir aussi

- [`../09_modele_de_donnees.md`](../09_modele_de_donnees.md)
- [`08_etats_de_container.md`](08_etats_de_container.md)