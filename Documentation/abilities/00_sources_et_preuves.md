# 00 — Sources, outils et conventions

**Rôle** : dire **exactement** d'où vient chaque affirmation de ce dossier.

---

## 1. Binaires et dumps

| Source | Contenu | Chemin |
|---|---|---|
| `GameAssembly.dll` | code IL2CPP `37822` (seule source de comportement) | `E:\Battle Aces (Beta)\Battle Aces (Beta) - free\GameAssembly.dll` |
| `il2cpp.json` | `addressMap` : méthodes, génériques, `MethodInfo`, `TypeInfo` | `serveur/Il2CppInspector_output/il2cpp.json` |
| `names_index.tsv` | RVA + signature de toutes les méthodes non génériques | `serveur/analysis/names_index.tsv` |
| `DiffableCs/RGame/Uncapped/` | champs + offsets (`//Field offset`) des 118 types | `work/DiffableCs/` |
| `DiffableCs/RGame.Generated/GamePb/` | 57 messages protobuf (champs + numéros) | `work/DiffableCs/` |
| `DiffableCs/RGame.Generated/Uncapped/Flatbuffers/` | buffers de simulation (charges, statuts) | `work/DiffableCs/` |
| PDB / symboles natifs | **absents** | — |

Identité du build : [`../LEDGER/03_preuves_et_versions.md`](../LEDGER/03_preuves_et_versions.md).

---

## 2. Outils

| Outil | Usage | Emplacement |
|---|---|---|
| `il2cpp_disasm.py` | désassemblage managé annoté | `serveur/analysis/` |
| `find_group.py` | adresses de méthodes (dont génériques) | `serveur/analysis/` |
| `_abilities_types.py` | fige les **118 types** LOT-04 dans `_abilities_types.txt` | `serveur/analysis/` (nouveau) |
| `_abilities_extract.py` | API (champs/offsets, méthodes) des 118 types → `_abilities_api.txt` | `serveur/analysis/` (nouveau) |
| `_abilities_table.py` | table Markdown de `01_cartographie_stack.md` | `serveur/analysis/` (nouveau) |
| `_abilities_protos.py` | 57 messages `GamePb` (champs + `FieldNumber`) → `_abilities_protos.txt` | `serveur/analysis/` (nouveau) |
| `_audit_roadmap_types.py --types-file` | audit de couverture d'une **liste explicite** | `serveur/analysis/` (étendu LOT-04) |
| `_check_fences.py`, `_check_ui_links.py` | cohérence documentaire | `serveur/analysis/` |

### 2.1 Pourquoi une liste explicite

LOT-04 n'a pas de namespace dédié : les capacités sont éparpillées dans
`Uncapped` (118 types). `_abilities_types.py` applique une règle reproductible :

- namespace exact **`Uncapped`** ;
- nom contenant `Ability|StatusEffect|Caster|TargetPriority|TargetState|TargetGround|TargetUnit|AlwaysCastable|BestPosition|TargetAbility|TargetConstraint|UnitTargetInput` ;
- **plus** 8 types de soutien (`ResourceCost`, `Charges`, `Prerequisite`,
  `LabelFilter`, `GenericLabelFilter`, `Modifier`, `AttackModifier`,
  `UnitPlacementRules`) ;
- **moins** 4 types déjà couverts ailleurs (`CasterActivatedSignal`,
  `CasterDeactivatedSignal` → LOT-03 ; `TargetUnitTypeCondition` → LOT-11 ;
  `AbilitySlotEditorAttribute` → deck).

Résultat : **118 types** dans `_abilities_types.txt`.

---

## 3. Conventions d'adresse

- `VA = 0x180000000 + RVA`.
- Les chaînes `il2cpp.json` échappent `` ` `` en `\u0060` et `+` en `\u002B`.
- Une même VA peut couvrir plusieurs méthodes (`identical code folding`) :
  ne jamais conclure « alias » sans délimiter la fonction.

---

## 4. Niveaux de preuve

| Niveau | Sens |
|---|---|
| **prouvé** | lu dans le désassemblage, `il2cpp.json`, ou un `//Field offset` |
| **observé** | journal, capture, test runtime |
| **inféré** | déduction sans observation directe |
| **reconstruction** | code Unity 6 / FrontEmu |

**État** : aucune affirmation de ce dossier n'est « inférée ».

---

## 5. Artefacts de travail (reproductibles)

| Fichier | Contenu | Commande |
|---|---|---|
| `_abilities_types.txt` | 118 types (nom, genre, chemin) | `python -u _abilities_types.py` |
| `_abilities_api.txt` / `.u8.txt` | API (champs, offsets, méthodes) | `python -u _abilities_extract.py > _abilities_api.txt` |
| `_abilities_protos.txt` / `.u8.txt` | 57 messages `GamePb` | `python -u _abilities_protos.py > _abilities_protos.txt` |
| `_abilities_table.md` / `.u8.md` | table de la cartographie | `python -u _abilities_table.py > _abilities_table.md` |
| `_dis_ab_factory.txt` | `AbilityCasterFactory` + switch `CastType` | `python -u il2cpp_disasm.py 0x18379DE40 0x18379DF10 > _dis_ab_factory.txt` |
| `_dis_ab_cost.txt` | `MetCost`, `CanCast`, charges/cooldown | `python -u il2cpp_disasm.py 0x183E6BB90 0x183E6BEE0 0x183E5AE80 0x183E5ADB0 > _dis_ab_cost.txt` |
| `_dis_ab_misc.txt` | composite, contraintes, proto, statuts | `python -u il2cpp_disasm.py 0x18379FB10 0x18379F050 0x1837B5C70 0x183DC18D0 0x1837AF680 0x183E72B10 > _dis_ab_misc.txt` |
| `_dis_ab_cast.txt` | `UnitSelector.ActivateAbility`, `AbilityCaster` | `python -u il2cpp_disasm.py 0x183BF6960 0x18379ED70 0x18379EE70 > _dis_ab_cast.txt` |

> Les redirections PowerShell écrivent en UTF-16 ; des copies `.u8.*` en UTF-8
> sont produites pour la lecture et le versionnement.

---

## 6. Voir aussi

- [`01_cartographie_stack.md`](01_cartographie_stack.md)
- [`08_verifications.md`](08_verifications.md)
- [`../signals/00_sources_et_preuves.md`](../signals/00_sources_et_preuves.md)
- [`../collections/00_sources_et_preuves.md`](../collections/00_sources_et_preuves.md)