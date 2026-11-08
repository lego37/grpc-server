# 00 — Sources, outils et conventions

**Rôle** : dire **exactement** d'où vient chaque affirmation.

---

## 1. Sources

| Source | Contenu | Chemin |
|---|---|---|
| `GameAssembly.dll` | code IL2CPP `37822` | `E:\Battle Aces (Beta)\Battle Aces (Beta) - free\GameAssembly.dll` |
| `il2cpp.json` | `addressMap` | `serveur/Il2CppInspector_output/il2cpp.json` |
| `names_index.tsv` | RVA + signatures | `serveur/analysis/names_index.tsv` |
| `DiffableCs/RGame.FMath/FixMath/` | `F32`, `F64`, vecteurs, quaternion | `work/DiffableCs/` |
| `DiffableCs/RGame.FMath/FixPointCS/` | `Fixed32`, `Fixed64`, `FixedUtil` | `work/DiffableCs/` |
| `DiffableCs/RGame/FTS/` | chargeur de plugins natifs | `work/DiffableCs/` |

---

## 2. Outils

| Outil | Usage | Emplacement |
|---|---|---|
| `il2cpp_disasm.py` | désassemblage managé annoté | `serveur/analysis/` |
| `_fixed_types.py` | fige les **17 types** | `serveur/analysis/` (nouveau) |
| `_fixed_extract.py` | API par type (indentation) | `serveur/analysis/` (nouveau) |
| `_fixed_services_check.py` | couverture services | `serveur/analysis/` (nouveau) |
| `_audit_roadmap_types.py` | types non mentionnés | `serveur/analysis/` |

### 2.1 Découpage du lot

`FixMath` 9 + `FixPointCS` 3 + `FTS` 5 = **17 types**. 7 étaient déjà mentionnés
(`F32`, `F64`, `Fixed32`, `Fixed64`, `NativePluginLoader`, `PluginAttr`,
`PluginFunctionAttr`) ; `_fixed_types.py` fige les 17 pour les documenter
exhaustivement.

---

## 3. Conventions

- `VA = 0x180000000 + RVA`.
- **prouvé / observé / inféré / reconstruction** : aucune affirmation inférée.
- Les constantes (`const`) sont extraites de la source (elles ont `= valeur`).

---

## 4. Artefacts de travail

| Fichier | Contenu | Commande |
|---|---|---|
| `_fixed_types.txt` | 17 types | `python -u _fixed_types.py` |
| `_fixed_api.txt` / `.u8.txt` | API | `python -u _fixed_extract.py > _fixed_api.txt` |

---

## 5. Voir aussi

- [`01_representation.md`](01_representation.md)
- [`10_verifications.md`](10_verifications.md)