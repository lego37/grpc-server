# services/04 — Canaux, configurations et limites

**Namespace** : `Uncapped`. **État** : **complet**. **Types** : 14.

| Type | Nature | Champs (offset) / membres | Rôle |
|---|---|---|---|
| `AudioChannelType` | enum | `None`…`UI` (0–11) | canaux logiques |
| `SoundEventType` | enum | `None`…`MAX` (0–21) | types d'événement |
| `LimitMode` | enum | `Prevent=0`, `StompFurthest=1`, `StompOldest=3` | modes de limite |
| `IAudioConfigurationBase` | interface | `CanPlaySound`, `AudioChannelState`, `LimitLoop`, `LimitModeHandling`, `OnChannelsCreated`, `SetAudioChannelState` | contrat de configuration |
| `AudioChannelState` | class | `ActivePlayback`@0x10, `_audioConfiguration`@0x18, `_audioManager`@0x20 | état runtime d'un canal |
| `AlertAudioConfiguration` | `IAudioConfigurationBase` | `_soundEventLimit`@0x10, `_channelType`@0x14, `_audioManager`@0x18, `_audioChannelState`@0x20, `_priorityACS`@0x28, `_audioSourceManager`@0x30 | canal alerte + priorité |
| `DialogAudioConfiguration` | `IAudioConfigurationBase` | `_soundEventLimit`@0x10, `_audioChannelState`@0x18, `_audioManager`@0x20 | canal dialogue |
| `EnvironmentSFXAudioConfiguration` | `IAudioConfigurationBase` | `_audioChannelState`@0x10, `_audioManager`@0x18, `_audioSourceManager`@0x20 | ambiance |
| `UnitSFXConfiguration` | `IAudioConfigurationBase` | `_clientGlobalConfig`@0x10, `_audioChannelState`@0x18, `_audioManager`@0x20, `_audioSourceManager`@0x28 | SFX d'unité |
| `AudioChannelHelpers` | static | `FindOldestByStartTimeIndex(AudioManager, AudioChannelState)` | utilitaire de limite |
| `SoundEventLimiterElement` | class | `Name`@0x18, `LimiterSoundEventType[]`@0x20, `_limiterSoundEventTypeHash`@0x28, `PercentActiveSoundEventType`@0x2C, `NumberActiveSoundEventType`@0x30 | limite par `SoundEventType` |
| `SoundEventLimiterTable` | table | `Comment`@0x28 | catalogue |
| `IAudioStateCondition` | interface | `bool Compare(PlaybackContext)` | condition d'état |
| `IAudioStateManager<T>` | interface | `T ReturnValue()` | gestion d'état générique |

---

## `AudioChannelState`

| Méthode | VA | Rôle |
|---|---|---|
| `AddSoundEvent(handle)` | `0x183B29B70` | ajoute un playback actif |
| `CanPlaySound(owner, state, evt)` | `0x183B29C10` | délègue à la configuration |
| `LimitLoop()` | `0x183B29D50` | boucle autorisée ? |
| `LimitModeHandling()` | `0x183B29D00` | applique la limite |
| `ProcessUpdate()` | `0x183B29A20` | purge (exception si index hors bornes) |
| `OnChannelsCreated()` | `0x183B29980` | post-création |
| `ResetAudio()` | `0x183B299D0` | remise à zéro |

## Configurations

| Configuration | Constructeur | Particularité |
|---|---|---|
| `AlertAudioConfiguration` | `0x183CB6280` | `_priorityACS` + `PriorityChannelHasActivePlayback()` : une alerte attend que le canal prioritaire se libère |
| `DialogAudioConfiguration` | `0x182502B10` | limite `_soundEventLimit` sur les dialogues |
| `EnvironmentSFXAudioConfiguration` | `0x183CB6A50` | ambiance (pas de `CanPlaySound` surchargé) |
| `UnitSFXConfiguration` | `0x183CB6B00` | SFX d'unité, lié à `ClientGlobalConfigDefinition` |

L'exécution implicite (`private override`) de `IAudioConfigurationBase` est
utilisée pour `UnitSFXConfiguration` et `LostOwnerProperty`
(implémentation d'interface explicite).

## Limites

`SoundCollection.LimitMode` / `LimitThreshold` / `MaxSoundLimit` sont appliqués
par `SoundCollectionState.ShouldPlay` (`0x183CBCEB0`) ; `AudioManager.ApplyLimitLoop`
(`0x183B33290`) coupe la voix excédentaire via `ActiveAudioSource.FadeOut`
(`0x183B9DDE0`). `AudioChannelHelpers.FindOldestByStartTimeIndex` (`0x183B29FF0`)
choisit la voix la plus ancienne pour `StompOldest`.

## Réimplémentation

```csharp
public class AudioChannelState
{
    public List<PlaybackContextHandle> ActivePlayback = new();  // 0x10
    private readonly IAudioConfigurationBase _audioConfiguration; // 0x18
    private readonly AudioManager _audioManager;                  // 0x20

    public bool CanPlaySound(int? owner, AudioContainerState state, SoundEventType evt)
        => _audioConfiguration.CanPlaySound(owner, state, evt);   // 0x183B29C10

    public void ProcessUpdate()                                  // 0x183B29A20
    {
        for (int i = ActivePlayback.Count - 1; i >= 0; i--)
        {
            if (i >= ActivePlayback.Count) continue;             // garde défensif
            var ctx = _audioManager.Resolve(ActivePlayback[i]);  // 0x183B32E70
            if (ctx == null) ActivePlayback.RemoveAt(i);
        }
    }
}
```

## Preuves

| Affirmation | Niveau | Preuve |
|---|---|---|
| 4 configurations instanciées dans `Init` | prouvé | `0x183B343B0` |
| `AlertAudioConfiguration` a un canal prioritaire | prouvé | champ `_priorityACS`@0x28 + `PriorityChannelHasActivePlayback()` |
| `AudioChannelState.CanPlaySound` délègue | prouvé | `0x183B29C10` |
| limite coupe via `FadeOut` | prouvé | `0x183B33290` (`0x183B9DDE0`) |

**État** : complet.

---

## Voir aussi

- [`../11_mixage_et_canaux.md`](../11_mixage_et_canaux.md)
- [`../05_contraintes.md`](../05_contraintes.md) §3
- [`../fonctions/04_canaux_et_limites.md`](../fonctions/04_canaux_et_limites.md)