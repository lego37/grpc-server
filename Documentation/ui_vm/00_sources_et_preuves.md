# 00 — Sources, outils et conventions

**Rôle** : dire **exactement** d'où vient chaque affirmation.

---

## 1. Sources

| Source | Contenu | Chemin |
|---|---|---|
| `GameAssembly.dll` | code IL2CPP `37822` | `E:\Battle Aces (Beta)\Battle Aces (Beta) - free\GameAssembly.dll` |
| `il2cpp.json` | `addressMap` : méthodes, `MethodInfo`, `TypeInfo` | `serveur/Il2CppInspector_output/il2cpp.json` |
| `names_index.tsv` | RVA + signatures | `serveur/analysis/names_index.tsv` |
| `DiffableCs/RGame/Uncapped/UI/` | 192 types UI restants | `work/DiffableCs/` |
| `DiffableCs/RGame.UI.DoozyRuntime.Bindy/Uncapped/UI/` | convertisseurs Bindy | `work/DiffableCs/` |
| `Documentation/ui_menus/` | écrans principaux, boot, navigation | `Documentation/` |

Build : [`../LEDGER/03_preuves_et_versions.md`](../LEDGER/03_preuves_et_versions.md).

---

## 2. Outils

| Outil | Usage | Emplacement |
|---|---|---|
| `il2cpp_disasm.py` | désassemblage managé annoté | `serveur/analysis/` |
| `_uivm_types.py` | fige les **192 types** dans `_uivm_types.txt` | `serveur/analysis/` (nouveau) |
| `_uivm_common.py` | découpage par type (blocs) | `serveur/analysis/` (nouveau) |
| `_uivm_extract.py` | API (champs/offsets, méthodes) → `_uivm_api.txt` | `serveur/analysis/` (nouveau) |
| `_uivm_table.py` | table Markdown de la cartographie | `serveur/analysis/` (nouveau) |
| `_uivm_u8.py` | convertit les preuves UTF-16 en `.u8.*` | `serveur/analysis/` (nouveau) |
| `_audit_roadmap_types.py` | liste les types d'un namespace non mentionnés | `serveur/analysis/` |

### 2.1 Découpage du lot

Le namespace `Uncapped.UI` compte 508 types ; 316 sont déjà mentionnés
(écrans principaux via `ui_menus/`). `_uivm_types.py` fige les **192 restants**
+ les 4 de `Uncapped.UI.DragAndDrop` (déjà couverts).

Résultat : **192 types** (le lot estimait 212 non mentionnés ; la différence
vient des types couverts entre-temps par LOT-03/LOT-11).

---

## 3. Conventions

- `VA = 0x180000000 + RVA`.
- Les VMs dérivent d'une base commune : champs propres souvent à `+0x50`/`+0x58`.
- Les models observables implémentent `IModelObserver` côté observers et
  `Observe`/`Unobserve` côté modèle.
- Les **models de réglages** partagent un cycle de vie commun.
- **prouvé / observé / inféré / reconstruction** : voir README §5. Aucune
  affirmation « inférée ».
- Les champs d'un même fichier sont découpés **par type** (`_uivm_common.py`) :
  un fichier contenant une enum + un VM n'attribue pas les champs du VM à
  l'enum.

---

## 4. Artefacts de travail

| Fichier | Contenu | Commande |
|---|---|---|
| `_uivm_types.txt` | 192 types | `python -u _uivm_types.py` |
| `_uivm_api.txt` / `.u8.txt` | API | `python -u _uivm_extract.py > _uivm_api.txt` |
| `_uivm_table.md` / `.u8.md` | table | `python -u _uivm_table.py` |
| `_dis_uivm_core.txt` | opérateurs, interpolation, mapping écran | `python -u il2cpp_disasm.py 0x183C7AAA0 0x183C7AA50 0x183C7A9B0 0x183C7AAF0 0x183D17830 0x183D0F570` |

---

## 5. Voir aussi

- [`01_cartographie_stack.md`](01_cartographie_stack.md)
- [`08_verifications.md`](08_verifications.md)
- [`../ui_menus/README.md`](../ui_menus/README.md)
