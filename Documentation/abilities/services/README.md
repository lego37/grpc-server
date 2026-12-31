# services/ — fiches par service

**Rôle** : une fiche par **famille** de types, couvrant les **118 types** du
lot LOT-04. Chaque fiche donne, par type : rôle, champs (offsets), méthodes/VA,
et — quand il y a un comportement — l'algorithme prouvé et sa réimplémentation.

| Fiche | Famille | Types | État |
|---|---|---|---|
| [01_ability_definitions.md](01_ability_definitions.md) | `AbilityDefinition` + 20 sous-classes | 21 | **complet** |
| [02_ability_configs.md](02_ability_configs.md) | `AbilityConfig` runtime + conversion | 13 | **complet** |
| [03_ability_groups.md](03_ability_groups.md) | `AbilityGroup` et variantes | 5 | **complet** |
| [04_ability_casters.md](04_ability_casters.md) | `IAbilityCaster` + 12 casters + `Ability` + factory | 16 | **complet** |
| [05_ciblage_et_contraintes.md](05_ciblage_et_contraintes.md) | contraintes, filtres, placement, état | 14 | **complet** |
| [06_statuts_et_modifiers.md](06_statuts_et_modifiers.md) | `StatusEffect`, `Modifier`, `AttackModifier` | 6 | **complet** |
| [07_couts_et_charges.md](07_couts_et_charges.md) | coûts, charges, prérequis, filtres | 8 | **complet** |
| [08_commandes_et_entrees.md](08_commandes_et_entrees.md) | commandes, résultat de cast, interfaces d'entrée | 7 | **complet** |
| [09_aptitudes_specifiques.md](09_aptitudes_specifiques.md) | aptitudes, conditions de cast, workflows | 13 | **complet** |
| [10_assets_et_tables.md](10_assets_et_tables.md) | tables d'assets | 4 | **complet** |
| [11_ui_et_tooltips.md](11_ui_et_tooltips.md) | bouton, panneau, infobulle | 6 | **complet** |
| [12_enums_et_references.md](12_enums_et_references.md) | enums, éléments de présentation | 8 | **complet** |

Conventions : les type/offsets viennent de `_abilities_api.txt` ; les VA du
désassemblage ; `—` = pas de champ.

---

## Couverture

`python -u _audit_roadmap_types.py --types-file _abilities_types.txt`
→ **118 types, 0 absent**.