# 00 — Sources, outils et conventions

**Rôle** : dire **exactement** d'où vient chaque affirmation.

---

## 1. Sources

| Source | Contenu | Chemin |
|---|---|---|
| `GameAssembly.dll` | code IL2CPP `37822` | `E:\Battle Aces (Beta)\Battle Aces (Beta) - free\GameAssembly.dll` |
| `il2cpp.json` | `addressMap` | `serveur/Il2CppInspector_output/il2cpp.json` |
| `names_index.tsv` | RVA + signatures | `serveur/analysis/names_index.tsv` |
| `DiffableCs/Assembly-CSharp/IE/RichFX/` | 60 types d'effets | `work/DiffableCs/` |
| `Documentation/HDRP/06_hdrp_et_rendu.md` | pipeline HDRP | `Documentation/` |

---

## 2. Outils

| Outil | Usage | Emplacement |
|---|---|---|
| `il2cpp_disasm.py` | désassemblage managé annoté | `serveur/analysis/` |
| `_richfx_types.py` | fige les **60 types** (noms uniques) | `serveur/analysis/` (nouveau) |
| `_richfx_extract.py` | API par type, **sensible à l'indentation** | `serveur/analysis/` (nouveau) |
| `_richfx_table.py` | table Markdown de la cartographie | `serveur/analysis/` (nouveau) |
| `_richfx_services_check.py` | couverture services | `serveur/analysis/` (nouveau) |
| `_audit_roadmap_types.py IE.RichFX` | types non mentionnés | `serveur/analysis/` |

### 2.1 Découpage du lot

Le namespace `IE.RichFX` compte 63 **occurrences** de types, dont 39 non
mentionnées. `ShaderIDs` apparaît 4 fois (une par fichier) et `IDs` une fois :
`_richfx_types.py` fige les **60 noms uniques** de la bibliothèque.

### 2.2 Extraction sensible à l'indentation

Les fichiers déclarent le type d'effet **puis** ses types imbriqués **puis** les
champs de l'effet : un découpage naïf attribue les champs au dernier type
imbriqué. `_richfx_extract.py` collecte les champs/méthodes à la profondeur
d'indentation attendue (champs à `depth+1`).

---

## 3. Conventions

- `VA = 0x180000000 + RVA`.
- **prouvé / observé / inféré / reconstruction** : aucune affirmation inférée.
- Le shader de chaque effet suit le motif `Hidden/InanEvin/RichFX/<Effet>`.

---

## 4. Artefacts de travail

| Fichier | Contenu | Commande |
|---|---|---|
| `_richfx_types.txt` | 60 types | `python -u _richfx_types.py` |
| `_richfx_api.txt` / `.u8.txt` | API | `python -u _richfx_extract.py > _richfx_api.txt` |
| `_richfx_table.md` / `.u8.md` | table | `python -u _richfx_table.py` |
| `_dis_richfx.txt` | `BloomStreak.Setup`, `GrayScale.Setup` | `python -u il2cpp_disasm.py 0x1807EA150 0x1807F3450` |

---

## 5. Voir aussi

- [`01_cartographie.md`](01_cartographie.md)
- [`10_verifications.md`](10_verifications.md)
- [`../HDRP/06_hdrp_et_rendu.md`](../HDRP/06_hdrp_et_rendu.md)