# 00 — Sources, outils et conventions

**Rôle** : dire **exactement** d'où vient chaque affirmation.

---

## 1. Sources

| Source | Contenu | Chemin |
|---|---|---|
| `GameAssembly.dll` | code IL2CPP `37822` | `E:\Battle Aces (Beta)\Battle Aces (Beta) - free\GameAssembly.dll` |
| `il2cpp.json` | `addressMap` | `serveur/Il2CppInspector_output/il2cpp.json` |
| `names_index.tsv` | RVA + signatures | `serveur/analysis/names_index.tsv` |
| `DiffableCs/RGame/Uncapped/` | 20 types quêtes/alertes/social | `work/DiffableCs/` |
| `Documentation/conditions/` | filtres de quête | `Documentation/` |
| `Documentation/ui_vm/` | récompenses d'UI | `Documentation/` |

---

## 2. Outils

| Outil | Usage | Emplacement |
|---|---|---|
| `il2cpp_disasm.py` | désassemblage managé annoté | `serveur/analysis/` |
| `_quest_types.py` | fige les **20 types** (matching mot-entier) | `serveur/analysis/` (nouveau) |
| `_quest_extract.py` | API par type | `serveur/analysis/` (nouveau) |
| `_uivm_common.py` | découpage par type (blocs) | `serveur/analysis/` (LOT-12) |
| `_quest_services_check.py` | couverture services | `serveur/analysis/` (nouveau) |
| `_audit_roadmap_types.py` | liste les types non mentionnés | `serveur/analysis/` |

### 2.1 Découpage du lot

`_quest_types.py` filtre par familles de nom (`Quest*`, `Alert*`, `Ping*`,
`Party*`, `Social*`, `PlayerMatch*`, `LocalPlayer*`, `Daily*`, `Weekly*`,
`TailoredUX*`, `ArmyToProto`, `FTUEArmyToProto`, `UIPlayerFunds`, ...) et
**exclut** les namespaces `*Pb` (protos générés, LOT-15).

Le matching est **par mot entier** (boundary) : il évite les faux positifs de
sous-chaîne (ex. `DailyLoginRewardTrackRuntime` ⊆
`DailyLoginRewardTrackRuntimeState`).

Résultat : **20 types**.

---

## 3. Conventions

- `VA = 0x180000000 + RVA`.
- **prouvé / observé / inféré / reconstruction** : aucune affirmation inférée.
- Les filtres de quête (`IQuestFilter`, `QuestFilterType`) sont documentés dans
  LOT-11 ; ils sont référencés, non dupliqués.

---

## 4. Artefacts de travail

| Fichier | Contenu | Commande |
|---|---|---|
| `_quest_types.txt` | 20 types | `python -u _quest_types.py` |
| `_quest_api.txt` / `.u8.txt` | API | `python -u _quest_extract.py > _quest_api.txt` |
| `_dis_quest.txt` | `GetResultCount`, `AlertContext.Create`, `AlertEventCreator.Initialize` | `python -u il2cpp_disasm.py 0x183DD6750 0x183B24450 0x183B220F0` |

---

## 5. Voir aussi

- [`01_quetes_et_filtres.md`](01_quetes_et_filtres.md)
- [`07_verifications.md`](07_verifications.md)
- [`../conditions/services/05_filtres_quete.md`](../conditions/services/05_filtres_quete.md)
