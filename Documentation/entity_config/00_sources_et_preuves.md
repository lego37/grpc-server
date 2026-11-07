# 00 — Sources, outils et conventions

**Rôle** : dire **exactement** d'où vient chaque affirmation.

---

## 1. Sources

| Source | Contenu | Chemin |
|---|---|---|
| `GameAssembly.dll` | code IL2CPP `37822` | `E:\Battle Aces (Beta)\Battle Aces (Beta) - free\GameAssembly.dll` |
| `il2cpp.json` | `addressMap` : méthodes, `MethodInfo`, `TypeInfo` | `serveur/Il2CppInspector_output/il2cpp.json` |
| `names_index.tsv` | RVA + signatures | `serveur/analysis/names_index.tsv` |
| `DiffableCs/RGame/Uncapped/` | champs + offsets des définitions et du runtime | `work/DiffableCs/` |
| `DiffableCs/RGame.Generated/GamePb/` | messages protobuf générés | `work/DiffableCs/` |
| `DiffableCs/RGame.Collections/` | `SparseSet`, `RandomCollection`, etc. | `work/DiffableCs/` |
| Export Unity | assets `GlobalConfigDefinition`, `EntityConfig`, tables | `unity/ripped_2026_2_0_0/ExportedProject/Assets` |

Build : [`../LEDGER/03_preuves_et_versions.md`](../LEDGER/03_preuves_et_versions.md).

---

## 2. Outils

| Outil | Usage | Emplacement |
|---|---|---|
| `il2cpp_disasm.py` | désassemblage managé annoté | `serveur/analysis/` |
| `_dis_fixed.py` | désassemblage d'une **plage fixe** (méthodes génériques partagées) | `serveur/analysis/` (nouveau LOT-08) |
| `find_group.py` | adresses de méthodes | `serveur/analysis/` |
| `_entityconfig_types.py` | fige les **89 types** dans `_entityconfig_types.txt` | `serveur/analysis/` (nouveau) |
| `_entityconfig_extract.py` | API (champs/offsets, méthodes) → `_entityconfig_api.txt` | `serveur/analysis/` (nouveau) |
| `_entityconfig_table.py` | table Markdown de la cartographie | `serveur/analysis/` (nouveau) |
| `_entityconfig_u8.py` | convertit les preuves UTF-16 en `.u8.*` | `serveur/analysis/` (nouveau) |
| `_audit_roadmap_types.py --types-file` | audit de couverture | `serveur/analysis/` |

### 2.1 Découpage du lot

Il n'y a pas de namespace `Uncapped.EntityConfig` : les types sont dans
`Uncapped` (et `GamePb` pour les messages générés). `_entityconfig_types.py`
applique une règle **explicite et reproductible** :

- fichiers `EntityConfig*.cs`, `IEntityConfig*.cs` ;
- `IntegerElement`2.cs`, `IntTable`2.cs`, `IntKey`1.cs`, `IInt*`, `IntKeyConsts`,
  `IntKey*Attribute` ;
- `*LabelFilter*.cs`, `IGenericLabelFilter.cs`, `GenericLabelFilter`1.cs` ;
- `GlobalConfig*.cs`, `ClientGlobalConfigDefinition.cs`, `GameDataConverter.cs`,
  `BaseToProto`2.cs`, `OverrideToProto`2.cs`, `IToProtoConverter.cs`,
  `*ToProto.cs` ;
- `RGame.Generated/GamePb/{EntityConfig,GlobalConfig,LabelFilter}.cs` ;
- une liste **explicite** de 32 définitions transverses (voir
  [`13_definitions_transverses.md`](13_definitions_transverses.md)).

Résultat : **89 types** (le lot en estimait 69). Le périmètre réel inclut les
convertisseurs d'armées/actions (`ArmyToProto`, `FTUE*`) et les messages
protobuf `GamePb`, nécessaires pour reproduire la chaîne complète.

---

## 3. Conventions

- `VA = 0x180000000 + RVA`.
- Un `*Definition` est un `ScriptableObject` ; `GlobalConfig`/`EntityConfig`
  (sans suffixe, runtime) sont des objets managés construits par `FromProto`.
- Les messages `GamePb.*` sont **générés par protobuf-net/Google.Protobuf** :
  `MergeFrom`, `WriteTo`, `CalculateSize`, `Clone`, `Parser` sont standard.
- **prouvé / observé / inféré / reconstruction** : voir README §5. Aucune
  affirmation « inférée ».

---

## 4. Artefacts de travail

| Fichier | Contenu | Commande |
|---|---|---|
| `_entityconfig_types.txt` | 89 types | `python -u _entityconfig_types.py` |
| `_entityconfig_api.txt` / `.u8.txt` | API | `python -u _entityconfig_extract.py > _entityconfig_api.txt` |
| `_entityconfig_table.md` / `.u8.md` | table | `python -u _entityconfig_table.py` |
| `_dis_entity_core.txt` | `EntityConfig.FromProto`, attributs, `GlobalConfig.FromProto` | `python -u il2cpp_disasm.py 0x183E6CB70 0x183E6DD90 0x183E6DDF0 0x183E6DE60 0x183E6DEE0 0x183E6F820` |
| `_dis_entity_labels.txt` | `GenericLabelFilter`, `IntKey`, `IntTable` | `python -u il2cpp_disasm.py 0x1817D18A0 0x1817D15E0 0x1817D17C0 0x1817D11F0 0x1817D10A0 0x1818FD140 0x1818FC940 0x1818FCB40 0x1818FE120 0x1818FDFA0` |
| `_dis_entity_pred.txt` | prédicats, valeurs, modificateurs | `python -u _entity_pred_dis.py` |
| `_dis_entity_convert.txt` | `GlobalConfigToProto.ToProto` | `python -u _dis_fixed.py 0x183DB25E0 0x500` |

---

## 5. Voir aussi

- [`01_cartographie_stack.md`](01_cartographie_stack.md)
- [`08_verifications.md`](08_verifications.md)