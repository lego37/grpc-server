# 00 — Sources, outils et conventions

**Rôle** : dire **exactement** d'où vient chaque affirmation.

---

## 1. Sources

| Source | Contenu | Chemin |
|---|---|---|
| `GameAssembly.dll` | code IL2CPP `37822` | `E:\Battle Aces (Beta)\Battle Aces (Beta) - free\GameAssembly.dll` |
| `il2cpp.json` | `addressMap` | `serveur/Il2CppInspector_output/il2cpp.json` |
| `names_index.tsv` | RVA + signatures | `serveur/analysis/names_index.tsv` |
| `DiffableCs/RGame/Uncapped/` | champs + offsets des 79 types | `work/DiffableCs/` |
| Export Unity | assets audio (SoundCollection, containers, mixer) | `unity/ripped_2026_2_0_0/ExportedProject/Assets` |

Build : [`../LEDGER/03_preuves_et_versions.md`](../LEDGER/03_preuves_et_versions.md).

---

## 2. Outils

| Outil | Usage | Emplacement |
|---|---|---|
| `il2cpp_disasm.py` | désassemblage managé annoté | `serveur/analysis/` |
| `find_group.py` | adresses de méthodes | `serveur/analysis/` |
| `_audio_discover.py` | découverte des types audio | `serveur/analysis/` (nouveau) |
| `_audio_types.py` | fige les **79 types** dans `_audio_types.txt` | `serveur/analysis/` (nouveau) |
| `_audio_extract.py` | API → `_audio_api.txt` | `serveur/analysis/` (nouveau) |
| `_audio_table.py` | table Markdown | `serveur/analysis/` (nouveau) |
| `_audio_u8.py` | convertit les preuves UTF-16 en `.u8.*` | `serveur/analysis/` (nouveau) |
| `_audit_roadmap_types.py --types-file` | audit de couverture | `serveur/analysis/` |

### 2.1 Découpage du lot

Pas de namespace `Uncapped.Audio` : les types sont dans `Uncapped`.
`_audio_types.py` :

- scan de `DiffableCs/RGame/Uncapped/`, hors `UI` (LOT-12), `Systems` (LOT-01),
  `Signals` (LOT-03), `ObjectiveFramework` (LOT-05) ;
- nom contenant `Audio|Sound|Announcer|Mixer|Music` **ou** un type explicite
  (`LoopContainer`, `ParallelContainer`, `RandomContainer`, `SequenceContainer`,
  `NullContainerState`, `PlaybackContext`, `PlaybackContextHandle`,
  `UnitSFXConfiguration`, `LostOwnerProperty`, `LostOwnerReleaseBehaviour`,
  `LimitMode`) ;
- **exclusions** : `AudioContainerPlayable*`, `SoundClip`, `MixerClip*`,
  `IMixerConfig`, `ClipSelectionSingleMixer` (LOT-06) ; les attributs
  `Mixer*Attribute` ; les types UI audio (LOT-12).

Résultat : **79 types** (le lot en estimait 36 ; le périmètre réel inclut les
containers, les états runtime, les paires announcer, les tables, les
configurations de canal et les composants associés).

---

## 3. Conventions

- `VA = 0x180000000 + RVA`.
- Un `AudioContainer`/`SoundCollection` est un `ScriptableObject` désigné par
  son asset.
- **prouvé / observé / inféré / reconstruction** : voir README §5. Aucune
  affirmation « inférée ».

---

## 4. Artefacts de travail

| Fichier | Contenu | Commande |
|---|---|---|
| `_audio_types.txt` | 79 types | `python -u _audio_types.py` |
| `_audio_api.txt` / `.u8.txt` | API | `python -u _audio_extract.py > _audio_api.txt` |
| `_audio_table.md` / `.u8.md` | table | `python -u _audio_table.py` |
| `_dis_audio_core.txt` | `PlayAudio`, `AudioEventConfig.Play` | `python -u il2cpp_disasm.py 0x183B3A090 0x183BAB180` |
| `_dis_audio_play.txt` | sélection, pool, fade, LateUpdate | `python -u il2cpp_disasm.py 0x183CBD0C0 0x183BCEB0 0x183B9F5D0 0x183B9DB30 0x183B9E050 0x183B392C0` |
| `_dis_audio_init.txt` | `Init`, `LateUpdate`, `InitializeAudioConfiguration` | `python -u il2cpp_disasm.py 0x183B343B0 0x183B392C0 0x183B367A0 0x183B38A20 0x183B3A7C0 0x183B35640` |
| `_dis_audio_states.txt` | dispatch des 6 états + `ShouldPlay` | `python -u il2cpp_disasm.py 0x183B29A20 0x183B29C10 0x183B29D00 0x183B2D080 0x183B2DCE0 0x183B2EEF0 0x183B2FA20 0x183B30530 0x183B31F00 0x183B32500` |
| `_dis_audio_event.txt` | `AudioEventConfig`, announcer | `python -u il2cpp_disasm.py 0x183BAB180 0x183BAB0D0 0x183BAB690 0x183B28B70 0x183B28040 0x183B28720 0x183B27DC0` |
| `_dis_audio_music.txt` | `MusicManager`, `AudioSourceManager.ProcessUpdate` | `python -u il2cpp_disasm.py 0x183B9F0E0 0x183CB9A00 0x183CBA070 0x183CBA0C0 0x183CBA040 0x183CBB4A0 0x183CBB080 0x183CBB2B0` |
| `_dis_audio_mixer.txt` | `PlayMixerEvent`, `ScheduleMixerEvent` | `python -u il2cpp_disasm.py 0x183B38E60 0x183B38F50` |
| `_dis_audio_update.txt` | `InternalUpdate` (manager et sources) | `python -u il2cpp_disasm.py 0x183B39350 0x183B9FD70` |

---

## 5. Voir aussi

- [`01_cartographie_stack.md`](01_cartographie_stack.md)
- [`08_verifications.md`](08_verifications.md)