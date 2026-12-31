# services/02 — Collections et banques de clips

**Namespace** : `Uncapped`. **État** : **complet**. **Types** : 3.

| Type | Base | Champs (offset) | Rôle |
|---|---|---|---|
| `SoundCollection` | `ScriptableObject` | `SoundClips`@0x18, `ChanceToPlay`@0x20, `DefaultRandomStyle`@0x24, `DontRepeatLastNClips`@0x28, `LimitMode`@0x2C, `LimitThreshold`@0x30, `MaxSoundLimit`@0x34, `SoundCollectionSettings`@0x38, `AudioMixerGroupSync`@0x40, `AudioMixerGroup`@0x48, `VolumeSync`@0x50, `Volume`@0x54, `PitchSync`@0x5C, `Pitch`@0x60, `DelaySync`@0x68, `InitialDelay`@0x6C, `PrioritySync`@0x74, `Priority`@0x78, `StereoPanSync`@0x7C, `StereoPan`@0x80, `DopplerSync`@0x84, `DopplerLevel`@0x88, `SpatialBlendSync`@0x8C, `SpatialBlend`@0x90, `SpatialBlendCurve`@0x98, `ReverbZoneSync`@0xA0, `ReverbZoneMix`@0xA4, `ReverbZoneCurve`@0xA8, `SpreadSync`@0xB0, `Spread`@0xB4, `SpreadCurve`@0xB8, `VolumeRolloffSync`@0xC0, `VolumeRolloffMode`@0xC4, `VolumeDistance`@0xC8, `VolumeRolloffCurve`@0xD0 | banque de `SoundClip[]` + réglages 3D |
| `SoundCollectionSettings` | class | `AudioMixerGroup`@0x18, `Volume`@0x20, `Pitch`@0x28, `InitialDelay`@0x30, `Priority`@0x38, `StereoPan`@0x3C, `DopplerLevel`@0x40, `SpatialBlend`@0x44, `SpatialBlendCurve`@0x48, `ReverbZoneMix`@0x50, `ReverbZoneCurve`@0x58, `Spread`@0x60, `SpreadCurve`@0x68, `VolumeRolloffMode`@0x70, `VolumeDistance`@0x74, `VolumeRolloffCurve`@0x80 | réglages partagés |
| `SoundCollectionState` | class | `_audioManager`@0x10, `_audioSourceManager`@0x18, `_definition`@0x20, `_randomCollection`@0x28, `_mainListener`@0x30, `_clientGlobalConfig`@0x38, `_globalPlaybackContexts`@0x40 (`SparseDataSet<PlaybackContextHandle>`), `_tempFinishedPlaybackContext`@0x48 (`SparseSet`) | état runtime |

---

## Comportement

- `SoundCollection.BuildRandomCollectionWithClips()` construit un
  `RandomCollection` à partir des `SoundClips` (poids = `SoundClip.Weight`).
- `SoundCollection.CopySettingsTo(other)` copie les réglages 3D.
- `SoundCollectionState.GetNextSoundClip(RandomStyle = 5)` (`0x183CBD0C0`) :
  `ResetState()` (`0x183CBC710`) puis `RandomCollection.GetNextItem(style)`
  (`0x183780BF0`).
- `SoundCollectionState.ShouldPlay(applyLimit, context)` (`0x183CBCEB0`)
  applique chance + limites.
- `SoundCollectionState.AddPlayerContext(handle)` (`0x183CBCFD0`) suit les
  playbacks actifs ; `PlaybackContextRelease` les retire.
- Les accesseurs `GetVolumeMaxDecibels`/`GetPitchMaxSemitones`/... exposent les
  plages au reste du moteur.

## Réimplémentation

```csharp
public class SoundCollection : ScriptableObject
{
    public SoundClip[] SoundClips;                  // 0x18
    public float ChanceToPlay;                      // 0x20
    public RandomStyle DefaultRandomStyle;           // 0x24
    public int DontRepeatLastNClips;                 // 0x28
    public LimitMode LimitMode;                      // 0x2C
    public int LimitThreshold;                       // 0x30
    public int MaxSoundLimit;                        // 0x34
    public SoundCollectionSettings SoundCollectionSettings; // 0x38

    public RandomCollection BuildRandomCollectionWithClips()
        => RandomCollection.FromClips(SoundClips, c => c.Weight);
}

public class SoundCollectionState
{
    private readonly RandomCollection _randomCollection;   // 0x28

    public SoundClip GetNextSoundClip(RandomStyle style = RandomStyle.None)
    {
        ResetState();                                       // 0x183CBC710
        int i = _randomCollection.GetNextItem(style);       // 0x183780BF0
        return i >= 0 ? _definition.SoundClips[i] : null;
    }
}
```

## Preuves

| Affirmation | Niveau | Preuve |
|---|---|---|
| champs/offsets | prouvé | `_audio_api.txt` |
| `GetNextSoundClip` = `ResetState` + `GetNextItem` | prouvé | `0x183CBD0C0` |
| `ShouldPlay` | prouvé | `0x183CBCEB0` |
| `AddPlayerContext` | prouvé | `0x183CBCFD0` |

**État** : complet.

---

## Voir aussi

- [`../09_modele_de_donnees.md`](../09_modele_de_donnees.md) §3
- [`../10_chargement_et_assets.md`](../10_chargement_et_assets.md)