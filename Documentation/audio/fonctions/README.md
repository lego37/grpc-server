# fonctions/ — fiches de fonctions

**Rôle** : documentation **par fonction** des mécanismes transverses de l'audio.

| Fiche | Sujet | Méthodes / VA | État |
|---|---|---|---|
| [01_play_audio.md](01_play_audio.md) | lecture et contexte | `AudioManager.PlayAudio` `0x183B3A090`, `CanPlaySoundEvent` `0x183B38A20`, `TryGetPlaybackContext` `0x183B3A7C0` | **complet** |
| [02_playback_sources.md](02_playback_sources.md) | pool et fades | `AudioSourceManager.GetAvailableAudioSource` `0x183B9F5D0`, `InternalUpdate` `0x183B9FD70`, `ActiveAudioSource.FadeIn` `0x183B9DB30` | **complet** |
| [03_container_play.md](03_container_play.md) | lecture des conteneurs | `AudioContainerState.Play` (6 états), `SoundCollectionState.GetNextSoundClip` `0x183CBD0C0` | **complet** |
| [04_canaux_et_limites.md](04_canaux_et_limites.md) | canaux et limites | `AudioChannelState.CanPlaySound` `0x183B29C10`, `ProcessUpdate` `0x183B29A20`, `ApplyLimitLoop` `0x183B33290` | **complet** |
| [05_evenement_audio.md](05_evenement_audio.md) | événement audio | `AudioEventConfig.Trigger` `0x183BAB0D0`, `Play` `0x183BAB180`, `CreateEventHandle` `0x183BAB690` | **complet** |
| [06_announcer_et_musique.md](06_announcer_et_musique.md) | announcer et musique | `AnnouncerManager.PlayFTUEAnnouncerAudio` `0x183B28B70`, `TriggerAlertEvent` `0x183B28040`, `MusicManager` | **complet** |

---

## Ordre de lecture

1. `01` (lecture et contexte) ; 2. `02` (pool/fades) ; 3. `03` (conteneurs) ;
4. `04` (canaux/limites) ; 5. `05` (événement) ; 6. `06` (announcer/musique).

---

## Voir aussi

- [`../services/README.md`](../services/README.md)
- [`../README.md`](../README.md)