# fonctions/ — fiches de fonctions

**Rôle** : documentation **par fonction** des mécanismes transverses.

| Fiche | Sujet | Méthodes / VA | État |
|---|---|---|---|
| [01_objective_controller.md](01_objective_controller.md) | init/démarrage | `Init` `0x183D73570`, `StartMission` `0x183D73AD0`, `ProcessLateUpdate` `0x183D73730` | **complet** |
| [02_objective_owner_enter_exit.md](02_objective_owner_enter_exit.md) | entrée/sortie | `EnterObjective` `0x183D78600`, `ExitObjective` `0x183D788C0`, `UpdateActiveTask` `0x183D78DF0` | **complet** |
| [03_conditions_et_meta.md](03_conditions_et_meta.md) | conditions/méta | `CheckConditions` `0x183D7B8B0`, `PrewarmConditions` `0x183D7BA70` | **complet** |
| [04_objective_update_node.md](04_objective_update_node.md) | attente de statut | `Await` `0x183D95D40`, `MoveNext` `0x183D95E40` | **complet** |
| [05_enter_opponent_objective.md](05_enter_opponent_objective.md) | objectif adverse | `EnterOpponentObjective` (`d__13`) | **complet** |
| [06_graph_loading_et_etats.md](06_graph_loading_et_etats.md) | graphes/états | `_objectives_graph.py`, `StartMission` | **complet** |
| [07_ui_focus_et_tips.md](07_ui_focus_et_tips.md) | focus/tips/clavier | `StartFocus` `0x183AEE2E0`, `DisplayKeyboardOnDefaultBinding` `0x183D80840` | **complet** |

---

## Ordre de lecture

1. `01` et `02` (exécution) ; 2. `03` (conditions) ; 3. `04` (attente) ;
4. `05` (adverse) ; 5. `06` (graphes) ; 6. `07` (UI).

---

## Voir aussi

- [`../services/README.md`](../services/README.md)
- [`../README.md`](../README.md)