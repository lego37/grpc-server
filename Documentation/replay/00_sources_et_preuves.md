# 00 — Sources, outils et conventions

**Rôle** : dire **exactement** d'où vient chaque affirmation.

---

## 1. Sources

| Source | Contenu | Chemin |
|---|---|---|
| `GameAssembly.dll` | code IL2CPP `37822` | `E:\Battle Aces (Beta)\Battle Aces (Beta) - free\GameAssembly.dll` |
| `il2cpp.json` | `addressMap` | `serveur/Il2CppInspector_output/il2cpp.json` |
| `names_index.tsv` | RVA + signatures | `serveur/analysis/names_index.tsv` |
| `DiffableCs/RGame/Uncapped/` | `SpectatorPlaybackScalar`, `UIObserverContent`, `UIInGameReplayController`, ... | `work/DiffableCs/` |
| `Documentation/HDRP/10_replays.md` | format `.rep`, stockage | `Documentation/` |
| `Documentation/RGame/09_replay.md` | `Replay` managé, machine à états | `Documentation/` |

---

## 2. Outils

| Outil | Usage | Emplacement |
|---|---|---|
| `il2cpp_disasm.py` | désassemblage managé annoté | `serveur/analysis/` |
| `_replay_types.py` | fige les **3 types** | `serveur/analysis/` (nouveau) |
| `_replay_services_check.py` | couverture services | `serveur/analysis/` (nouveau) |
| `_audit_roadmap_types.py` | liste les types non mentionnés | `serveur/analysis/` |

### 2.1 Découpage du lot

La majeure partie du replay est déjà documentée (`HDRP/10`, `RGame/09`).
`_replay_types.py` fige les **3 types** encore absents :
`SpectatorPlaybackScalar`, `UIObserverContent` et la classe imbriquée
`UIInGameReplayController.SpectatedPlayerOption`.

Le matching est **par mot entier** (pas de faux positif de sous-chaîne).

---

## 3. Conventions

- `VA = 0x180000000 + RVA`.
- **prouvé / observé / inféré / reconstruction** : aucune affirmation inférée.
- Les types `Replay`/`ReplayFrameAllocator`/`GamePb.Replay` ne sont pas
  re-documentés ici : voir [`../RGame/09_replay.md`](../RGame/09_replay.md).

---

## 4. Artefacts de travail

| Fichier | Contenu | Commande |
|---|---|---|
| `_replay_types.txt` | 3 types | `python -u _replay_types.py` |
| `_dis_replay.txt` | `GetScaledValue`, `UpdateSpectatorCount` | `python -u il2cpp_disasm.py 0x183DE1290 0x183B76E60` |

---

## 5. Voir aussi

- [`01_spectateur.md`](01_spectateur.md)
- [`06_verifications.md`](06_verifications.md)
- [`../HDRP/10_replays.md`](../HDRP/10_replays.md)
- [`../RGame/09_replay.md`](../RGame/09_replay.md)