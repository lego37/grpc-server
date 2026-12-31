# services/ — fiches par service

**Rôle** : une fiche par famille, couvrant les **51 types** du lot LOT-06.

| Fiche | Famille | Types | État |
|---|---|---|---|
| [01_configs_et_evenements.md](01_configs_et_evenements.md) | config d'événement, runtimes | 9 | **complet** |
| [02_clips_et_selection.md](02_clips_et_selection.md) | clips, sélections, mixeurs | 11 | **complet** |
| [03_animancer_bridge.md](03_animancer_bridge.md) | pont Animancer | 3 | **complet** |
| [04_evenements_et_timeline.md](04_evenements_et_timeline.md) | post-updater, timeline, triggers | 6 | **complet** |
| [05_synchronisation.md](05_synchronisation.md) | sync sim/animation | 6 | **complet** |
| [06_composants.md](06_composants.md) | composants d'animation | 8 | **complet** |
| [07_audio_et_oneoff.md](07_audio_et_oneoff.md) | audio playable, one-off | 6 | **complet** |
| [08_interfaces_enums_et_divers.md](08_interfaces_enums_et_divers.md) | interfaces, enums, tables | 3 | **complet** |

Conventions : offsets issus de `_anim_api.txt` ; VA du désassemblage.

---

## Couverture

`python -u _audit_roadmap_types.py --types-file _anim_types.txt`
→ **51 types, 0 absent**.