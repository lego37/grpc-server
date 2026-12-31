# 00 — Sources, outils et conventions

**Rôle** : dire **exactement** d'où vient chaque affirmation.

---

## 1. Sources

| Source | Contenu | Chemin |
|---|---|---|
| `GameAssembly.dll` | code IL2CPP `37822` | `E:\Battle Aces (Beta)\Battle Aces (Beta) - free\GameAssembly.dll` |
| `il2cpp.json` | `addressMap` | `serveur/Il2CppInspector_output/il2cpp.json` |
| `names_index.tsv` | RVA + signatures | `serveur/analysis/names_index.tsv` |
| `DiffableCs/RGame/Uncapped/` | 13 types carte/caméra/entrées | `work/DiffableCs/` |
| `Documentation/systems/` | systèmes carte | `Documentation/` |
| `Documentation/ui_menus/` | entrées/écrans | `Documentation/` |

---

## 2. Outils

| Outil | Usage | Emplacement |
|---|---|---|
| `il2cpp_disasm.py` | désassemblage managé annoté | `serveur/analysis/` |
| `_world_types.py` | fige les **13 types** | `serveur/analysis/` (nouveau) |
| `_world_services_check.py` | couverture services | `serveur/analysis/` (nouveau) |
| `_audit_roadmap_types.py` | liste les types non mentionnés | `serveur/analysis/` |

### 2.1 Découpage du lot

La majorité des types carte/caméra/entrées est déjà couverte par
`systems/`/`ui_menus/`. `_world_types.py` fige les **13 restants** (filtre par
famille de nom + présence dans le corpus documentaire).

---

## 3. Conventions

- `VA = 0x180000000 + RVA`.
- **prouvé / observé / inféré / reconstruction** : aucune affirmation inférée.
- Les méthodes appelées par les systèmes/anims sont indexées dans
  `names_index.tsv` ; le comportement est prouvé par désassemblage.

---

## 4. Artefacts de travail

| Fichier | Contenu | Commande |
|---|---|---|
| `_world_types.txt` | 13 types | `python -u _world_types.py` |
| `_world_api.txt` / `.u8.txt` | API | (extraction) |
| `_dis_world.txt` | `FindMarker`, `SignalInputAction.Subscribe`, `CameraShakeEventData.Trigger` | `python -u il2cpp_disasm.py 0x183B174D0 0x183B7EF50 0x183BBC350` |

---

## 5. Voir aussi

- [`01_carte_et_marqueurs.md`](01_carte_et_marqueurs.md)
- [`07_verifications.md`](07_verifications.md)
