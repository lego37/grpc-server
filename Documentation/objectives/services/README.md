# services/ — fiches par service

**Rôle** : une fiche par famille, couvrant les **119 types** du lot LOT-05.

| Fiche | Famille | Types | État |
|---|---|---|---|
| [01_definitions_objectifs.md](01_definitions_objectifs.md) | définitions (objectif, mission, tips, étape, popup) | 8 | **complet** |
| [02_execution_controller_owner.md](02_execution_controller_owner.md) | contrôleur, owner, helpers | 6 | **complet** |
| [03_meta_et_evenements.md](03_meta_et_evenements.md) | méta, événements, conditionnel | 9 | **complet** |
| [04_unites_economie_spawn_camera.md](04_unites_economie_spawn_camera.md) | unités économie, spawn, déplacement, caméra | 14 | **complet** |
| [05_unites_objectif_et_attente.md](05_unites_objectif_et_attente.md) | unités objectif, conditions, attente | 14 | **complet** |
| [06_unites_menu_et_ui.md](06_unites_menu_et_ui.md) | unités highlight menu/deck, input, audio | 18 | **complet** |
| [07_ui_objective.md](07_ui_objective.md) | UI d'objectif, tips, compteur | 6 | **complet** |
| [08_popups.md](08_popups.md) | popups ciblés | 10 | **complet** |
| [09_contextes_ui.md](09_contextes_ui.md) | contextes UI | 6 | **complet** |
| [10_enums_et_structures.md](10_enums_et_structures.md) | enums + structures auxiliaires | 15 | **complet** |
| [11_divers_et_helpers.md](11_divers_et_helpers.md) | helpers et types restants | 13 | **complet** |

Conventions : offsets issus de `_objectives_api.txt` ; VA du désassemblage ;
« — » = pas de champ.

---

## Couverture

`python -u _audit_roadmap_types.py --types-file _objectives_types.txt`
→ **119 types, 0 absent**.