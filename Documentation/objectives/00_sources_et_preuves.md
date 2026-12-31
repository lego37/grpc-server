# 00 — Sources, outils et conventions

**Rôle** : dire **exactement** d'où vient chaque affirmation.

---

## 1. Sources

| Source | Contenu | Chemin |
|---|---|---|
| `GameAssembly.dll` | code IL2CPP `37822` | `E:\Battle Aces (Beta)\Battle Aces (Beta) - free\GameAssembly.dll` |
| `il2cpp.json` | `addressMap` : méthodes, `MethodInfo`, `TypeInfo` | `serveur/Il2CppInspector_output/il2cpp.json` |
| `names_index.tsv` | RVA + signatures (non génériques) | `serveur/analysis/names_index.tsv` |
| `DiffableCs/RGame/Uncapped/ObjectiveFramework/` | 92 fichiers, champs + offsets | `work/DiffableCs/` |
| `DiffableCs/RGame.ObjectiveFramework/` | 24 fichiers (UI, contextes) | `work/DiffableCs/` |
| Export Unity | `unity/ripped_2026_2_0_0/ExportedProject/Assets` | assets + graphes |

Build de référence : [`../LEDGER/03_preuves_et_versions.md`](../LEDGER/03_preuves_et_versions.md).

---

## 2. Outils

| Outil | Usage | Emplacement |
|---|---|---|
| `il2cpp_disasm.py` | désassemblage managé annoté | `serveur/analysis/` |
| `find_group.py` | adresses de méthodes | `serveur/analysis/` |
| `_objectives_types.py` | fige les **119 types** dans `_objectives_types.txt` | `serveur/analysis/` (nouveau) |
| `_objectives_extract.py` | API (champs/offsets, méthodes) → `_objectives_api.txt` | `serveur/analysis/` (nouveau) |
| `_objectives_table.py` | table Markdown de la cartographie | `serveur/analysis/` (nouveau) |
| `_objectives_graph.py` | résumé des **graphes** Visual Scripting | `serveur/analysis/` (nouveau) |
| `_objectives_assets.py` | inventaire des assets par **(fileID, GUID)** | `serveur/analysis/` (nouveau) |
| `_audit_roadmap_types.py --types-file` | audit de la couverture | `serveur/analysis/` |

### 2.1 Pourquoi un outil de graphe

Les missions sont des `StateGraph` Visual Scripting **sérialisés en JSON**
dans les `.asset` (champ `_json`, chaîne échappée). Le C# ne dit pas quel état
suit quel autre. `_objectives_graph.py` extrait :

- les **états** (`Unity.VisualScripting.FlowState`) et les unités embarquées
  (`nest.embed.elements`) ;
- les **transitions** (`FlowStateTransition`) avec l'événement
  (`BoltUnityEvent.name`) ;
- pour les **macros**, les unités et leurs `defaultValues`.

### 2.2 Pourquoi `(fileID, GUID)` et pas `fileID`

Deux assemblies peuvent réutiliser le **même fileID** pour deux classes
différentes. Exemple prouvé : `FTUEtutorial.asset` et `MainMenuTutorial.asset`
ont `fileID: -1457404357` mais le GUID
`6eb707c38b47581331543c5818683537` (VisualScripting) — ce sont des
`StateGraphAsset`, **pas** des `OpponentObjectiveDefinition`. Un comptage par
fileID seul les confond (voir [`07_pieges_et_limites.md`](07_pieges_et_limites.md) §2).

---

## 3. Conventions

- `VA = 0x180000000 + RVA`.
- Un asset est désigné par `Assets/<chemin>` + `m_Script (fileID, GUID)`.
- Les unités de graphe sont nommées `Uncapped.ObjectiveFramework.<Type>`.
- **prouvé / observé / inféré / reconstruction** : voir README §5.
  Aucune affirmation « inférée » dans ce dossier.

---

## 4. Artefacts de travail

| Fichier | Contenu | Commande |
|---|---|---|
| `_objectives_types.txt` | 119 types | `python -u _objectives_types.py` |
| `_objectives_api.txt` / `.u8.txt` | API | `python -u _objectives_extract.py > _objectives_api.txt` |
| `_objectives_table.md` / `.u8.md` | table | `python -u _objectives_table.py > _objectives_table.md` |
| `_objectives_graph.txt` / `.u8.txt` | états, transitions, unités | `python -u _objectives_graph.py > _objectives_graph.txt` |
| `_objectives_assets.txt` / `.u8.txt` | 207 assets | `python -u _objectives_assets.py > _objectives_assets.txt` |
| `_dis_obj_core.txt` | `StartMission`, `EnterObjective`, `ExitObjective` | `python -u il2cpp_disasm.py 0x183D73AD0 0x183D78600 0x183D788C0` |
| `_dis_obj_flow.txt` | `MoveNext` (enter/exit/update) | `python -u il2cpp_disasm.py 0x183D7D500 0x183D7E8A0 0x183D7FBF0 0x183D95E40 0x183D8A670` |

---

## 5. Voir aussi

- [`01_cartographie_stack.md`](01_cartographie_stack.md)
- [`10_assets_et_graphes.md`](10_assets_et_graphes.md)
- [`08_verifications.md`](08_verifications.md)