# 00 — Sources, outils et conventions

**Rôle** : dire **exactement** d'où vient chaque affirmation.

---

## 1. Sources

| Source | Contenu | Chemin |
|---|---|---|
| `GameAssembly.dll` | code IL2CPP `37822` | `E:\Battle Aces (Beta)\Battle Aces (Beta) - free\GameAssembly.dll` |
| `il2cpp.json` | `addressMap` : méthodes, `MethodInfo`, `TypeInfo` | `serveur/Il2CppInspector_output/il2cpp.json` |
| `names_index.tsv` | RVA + signatures | `serveur/analysis/names_index.tsv` |
| `DiffableCs/RGame/Uncapped/AI/` | 22 types de règles | `work/DiffableCs/` |
| `DiffableCs/RGame/Uncapped/AI*.cs` | profils, configs, runtime | `work/DiffableCs/` |
| `DiffableCs/Uncapped/Flatbuffers/` | `FuzzySetId`, `OperatorMode`, ... | `work/DiffableCs/` |
| Export Unity | assets `AIProfileTable`, `AIFuzzyTuning`, `HQRule`... | `unity/ripped_2026_2_0_0/ExportedProject/Assets` |

Build : [`../LEDGER/03_preuves_et_versions.md`](../LEDGER/03_preuves_et_versions.md).

---

## 2. Outils

| Outil | Usage | Emplacement |
|---|---|---|
| `il2cpp_disasm.py` | désassemblage managé annoté | `serveur/analysis/` |
| `_dis_fixed.py` | désassemblage d'une plage fixe | `serveur/analysis/` |
| `find_group.py` | adresses de méthodes | `serveur/analysis/` |
| `_ai_types.py` | fige les **57 types** dans `_ai_types.txt` | `serveur/analysis/` (nouveau) |
| `_ai_extract.py` | API (champs/offsets, méthodes) → `_ai_api.txt` | `serveur/analysis/` (nouveau) |
| `_ai_table.py` | table Markdown de la cartographie | `serveur/analysis/` (nouveau) |
| `_ai_u8.py` | convertit les preuves UTF-16 en `.u8.*` | `serveur/analysis/` (nouveau) |
| `_audit_roadmap_types.py --types-file` | audit de couverture | `serveur/analysis/` |

### 2.1 Découpage du lot

Pas de namespace unique : `Uncapped.AI` (22) + types `Uncapped` de runtime et
d'authoring. `_ai_types.py` applique une règle **explicite** : tous les fichiers
`RGame/Uncapped/AI/*.cs` + une liste de 35 fichiers runtime
(`AIProfile*`, `AIFuzzyTuning`, `AIManager`, `AIProgram`, `AIDeck*`,
`AICharacter*`, `AICheatModifier*`, `AIManagementConfigDefinition`, ...).

Résultat : **57 types** (le lot en estimait 22). Le périmètre réel couvre les
règles **et** le lien natif/runtime, nécessaires pour reproduire le comportement.

---

## 3. Conventions

- `VA = 0x180000000 + RVA`.
- Les règles sont des `ScriptableObject` sérialisés par
  `[SerializeReference] IRuleOrganizer[]` ; la sérialisation Unity conserve le
  **type concret** de chaque organiser.
- Le moteur flou natif (fuzzy sets, inférence, pathfinding) est documenté dans
  [`../IA_Navigation_Collisions/`](../IA_Navigation_Collisions/README.md) ; ici
  on documente **le contrat managé** et **le lien**.
- **prouvé / observé / inféré / reconstruction** : voir README §5. Aucune
  affirmation « inférée ».

---

## 4. Artefacts de travail

| Fichier | Contenu | Commande |
|---|---|---|
| `_ai_types.txt` | 57 types | `python -u _ai_types.py` |
| `_ai_api.txt` / `.u8.txt` | API | `python -u _ai_extract.py > _ai_api.txt` |
| `_ai_table.md` / `.u8.md` | table | `python -u _ai_table.py` |
| `_dis_ai_core.txt` | `UpdateToDll`, `GetAllRules`, organisers, ToProto | `python -u il2cpp_disasm.py 0x1837B6FC0 0x1837B7050 0x183DA65E0 0x183DA6D00 0x183E0C640 0x183E1C5B0 0x183DFFB30 0x183DAEC90` |
| `_dis_ai_update.txt` | `AIManager.UpdateAIRuleData` | `python -u il2cpp_disasm.py 0x183B96720` |
| `_dis_ai_build.txt` | `BuildFlatBuffer` + `GetAllRules.MoveNext` | `python -u il2cpp_disasm.py 0x183B94650 0x1837B7B90` |

---

## 5. Voir aussi

- [`01_cartographie_stack.md`](01_cartographie_stack.md)
- [`08_verifications.md`](08_verifications.md)
- [`../IA_Navigation_Collisions/03_profils_et_assets_ia.md`](../IA_Navigation_Collisions/03_profils_et_assets_ia.md)