# services/ — fiches par service

**Rôle** : une fiche par famille, couvrant les **79 types** du lot LOT-07.

| Fiche | Famille | Types | État |
|---|---|---|---|
| [01_containers.md](01_containers.md) | conteneurs (définitions) | 5 | **complet** |
| [02_collections_et_clips.md](02_collections_et_clips.md) | collections et banques de clips | 3 | **complet** |
| [03_playback.md](03_playback.md) | manager, playback, sources | 12 | **complet** |
| [04_canaux_et_limites.md](04_canaux_et_limites.md) | canaux, configurations, limites | 14 | **complet** |
| [05_mixage.md](05_mixage.md) | mixage | 6 | **complet** |
| [06_announcer.md](06_announcer.md) | announcer | 9 | **complet** |
| [07_musique.md](07_musique.md) | musique | 3 | **complet** |
| [08_etats_de_container.md](08_etats_de_container.md) | états runtime des conteneurs | 6 | **complet** |
| [09_configuration_et_composants.md](09_configuration_et_composants.md) | événement, propriétés, composants | 11 | **complet** |
| [10_listener_localisation_ui.md](10_listener_localisation_ui.md) | listener, localisation, UI | 10 | **complet** |

Total : **79 types**.

Conventions : offsets issus de `_audio_api.txt` ; VA du désassemblage
(`VA = 0x180000000 + RVA`).

---

## Couverture

```powershell
python -u _audit_roadmap_types.py --types-file _audio_types.txt
```

→ **79 types, 0 absent**.