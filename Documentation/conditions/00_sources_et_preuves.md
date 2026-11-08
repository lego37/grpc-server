# 00 — Sources, outils et conventions

**Rôle** : dire **exactement** d'où vient chaque affirmation.

---

## 1. Sources

| Source | Contenu | Chemin |
|---|---|---|
| `GameAssembly.dll` | code IL2CPP `37822` | `E:\Battle Aces (Beta)\Battle Aces (Beta) - free\GameAssembly.dll` |
| `il2cpp.json` | `addressMap` : méthodes, `MethodInfo`, `TypeInfo` | `serveur/Il2CppInspector_output/il2cpp.json` |
| `names_index.tsv` | RVA + signatures | `serveur/analysis/names_index.tsv` |
| `DiffableCs/RGame/Uncapped/*Condition*.cs` | conditions, exigences, labels | `work/DiffableCs/` |
| `DiffableCs/RGame.Collections/Uncapped/` | `PresentationLabelCache`, `SimPresentationLabelType` | `work/DiffableCs/` |
| `DiffableCs/RGame.Generated/Uncapped/Collections/` | `CachedLabelSet<T>`, `LabelSetCache<T>` | `work/DiffableCs/` |
| `Documentation/vfx/03_evenements_et_eventowner.md` | pipeline d'événements | `Documentation/` |

Build : [`../LEDGER/03_preuves_et_versions.md`](../LEDGER/03_preuves_et_versions.md).

---

## 2. Outils

| Outil | Usage | Emplacement |
|---|---|---|
| `il2cpp_disasm.py` | désassemblage managé annoté | `serveur/analysis/` |
| `_cond_types.py` | fige les **135 types** dans `_cond_types.txt` | `serveur/analysis/` (nouveau) |
| `_cond_extract.py` | API (champs/offsets, méthodes) → `_cond_api.txt` | `serveur/analysis/` (nouveau) |
| `_cond_table.py` | table Markdown de la cartographie | `serveur/analysis/` (nouveau) |
| `_cond_u8.py` | convertit les preuves UTF-16 en `.u8.*` | `serveur/analysis/` (nouveau) |
| `_audit_roadmap_types.py --types-file` | audit de couverture | `serveur/analysis/` |

### 2.1 Découpage du lot

Pas de namespace unique : `Uncapped` (conditions, exigences, labels) +
`Uncapped.Collections` (`PresentationLabelCache`, `SimPresentationLabelType`).
`_cond_types.py` applique une règle **explicite** : liste des 19 contrats + 55
sous-classes de `Condition` + 25 exigences + 27 labels/caches + 6 filtres de
quête + 3 filtres de secteur.

Résultat : **135 types** (le lot en estimait ~85 « 57 conditions + 28
labels » ; le périmètre réel inclut les exigences, les caches et les filtres,
nécessaires pour reproduire le comportement).

---

## 3. Conventions

- `VA = 0x180000000 + RVA`.
- Une condition implémente `IEvaluateContext.Evaluate(EventContext)`.
- `FetchContextValue(IContextValue, EventContext)` remplit des valeurs de
  contexte (tooltip/UI) ; il est séparé de l'évaluation.
- Les caches de labels (`GenericLabelFilter<T>`, `CachedLabelSet<T>`) sont
  **génériques** : leurs corps ne sont pas indexés dans `names_index.tsv` ; le
  comportement est prouvé par les **sites d'appel** non génériques
  (`CheckCurrentSimFrameLabelRequirement`, `PassesSimFrameLabels`) et par les
  champs dumpés.
- **prouvé / observé / inféré / reconstruction** : voir README §5. Aucune
  affirmation « inférée ».

---

## 4. Artefacts de travail

| Fichier | Contenu | Commande |
|---|---|---|
| `_cond_types.txt` | 135 types | `python -u _cond_types.py` |
| `_cond_api.txt` / `.u8.txt` | API | `python -u _cond_extract.py > _cond_api.txt` |
| `_cond_table.md` / `.u8.md` | table | `python -u _cond_table.py` |
| `_dis_cond_logic.txt` | `GroupCondition`, `NotCondition`, `FundCondition`, `SupplyCondition`, `GameTimeCondition`, `SelfLabelCondition`, `TargetLabelCondition` | `python -u il2cpp_disasm.py 0x183BC31F0 0x183BC4140 0x183BC2DE0 0x183BC63F0 0x183BC3150 0x183BC6E10 0x183BC6C50` |
| `_dis_cond_core.txt` | `EvaluateRequirement`, `CheckCurrentSimFrameLabelRequirement`, `ResolveEventRequirement`, état/label | `python -u il2cpp_disasm.py 0x183BD1650 0x183BD0D30 0x183BDA680 0x183BD9BA0 0x183BE4A60 0x183BE3F20 0x183BDB120` |
| `_dis_cond_labels.txt` | `PassesSimFrameLabels`, `CheckLabelTriggerCondition`, `SyncSimFedLabels`, `UpdateLabelBufferFromSim` | `python -u il2cpp_disasm.py 0x183BD12B0 0x183BD0EE0 0x18377FCD0 0x183B972B0` |

---

## 5. Voir aussi

- [`01_cartographie_stack.md`](01_cartographie_stack.md)
- [`08_verifications.md`](08_verifications.md)
- [`../vfx/03_evenements_et_eventowner.md`](../vfx/03_evenements_et_eventowner.md)
