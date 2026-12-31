# fonctions/ — fiches de fonctions

**Rôle** : documentation **par fonction** des mécanismes transverses.

| Fiche | Sujet | Méthodes / VA | État |
|---|---|---|---|
| [01_event_trigger_and_play.md](01_event_trigger_and_play.md) | déclenchement/lecture d'événement | `Trigger` `0x183BA20A0`, `Play` `0x183BA2110`, `CreateEventHandle` `0x183BA22C0` | **complet** |
| [02_play_internal.md](02_play_internal.md) | lecture Animancer | `PlayInternal` `0x183BA48B0` | **complet** |
| [03_post_updaters.md](03_post_updaters.md) | marqueurs et sync | `AnimationEventPostUpdater` `0x183BA9E40`/`0x183BAA220`, `AnimationSyncPostUpdater` `0x183BA6280`/`0x183BA6420` | **complet** |
| [04_common_animation_play.md](04_common_animation_play.md) | choix + synchronisation | `CommonAnimationComponent.Play` `0x183B9C0F0` | **complet** |
| [05_oneoff_and_audio.md](05_oneoff_and_audio.md) | clip unique + audio playable | `OneOffAnimation.Play` `0x183B1C450`, `AudioContainerPlayable` | **complet** |

---

## Ordre de lecture

1. `01` (déclenchement) ; 2. `04` (choix/sync) ; 3. `02` (lecture Animancer) ;
4. `03` (timeline/sync) ; 5. `05` (one-off/audio).

---

## Voir aussi

- [`../services/README.md`](../services/README.md)
- [`../README.md`](../README.md)