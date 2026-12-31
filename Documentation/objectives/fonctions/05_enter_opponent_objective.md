# fonctions/05 — `EnterOpponentObjective` (objectif adverse)

**Rôle** : prouver le flux d'un objectif adverse (production d'unités IA).

**État** : **complet**.

---

## 1. Unité `EnterOpponentObjective : WaitUnit`

| Membre | Offset | Rôle |
|---|---|---|
| `OpponentObjectiveDef` (`ValueInput`) | `+0xA0` | définition adversaire |
| `Status` (`ValueOutput`) | `+0xA8` | statut |
| `ShouldShowPointer` (`ValueOutput`) | `+0xB0` | pointeur |
| `SpawnLocation` (`ValueOutput`) | `+0xB8` | lieu de spawn |
| `UnitsToProduce` (`ValueOutput`) | `+0xC0` | unités à produire |
| `ShouldAttackLocation` (`ValueOutput`) | `+0xC8` | attaque |
| `AttackLocation` (`ValueOutput`) | `+0xD0` | lieu d'attaque |
| `_result` | `+0xD8` | statut |
| `_spawnLocation` | `+0xE0` | `MapMarkerDef` |
| `_unitsToProduce` | `+0xE8` | `UnitTypeProductionDef[]` |
| `_shouldAttackLocation` | `+0xF0` | bool |
| `_attackLocation` | `+0xF8` | `MapMarkerDef` |

## 2. Algorithme

1. lit `OpponentObjectiveDef` (`OpponentObjectiveDefinition`) ;
2. expose `SpawnLocation`, `UnitsToProduce`, `ShouldAttackLocation`,
   `AttackLocation` (issus de la définition) ;
3. la séquence de spawn est ensuite réalisée par
   `SpawnUnitTypeOnMarker` / `AttackMove*` ;
4. expose `Status`.

Asset réel : `2_8_OpponentBuildCounter.asset` (seul
`OpponentObjectiveDefinition`).

## 3. `OpponentObjectiveDefinition`

| Offset | Champ |
|---:|---|
| `+0x0` | `UnitType` (`UnitDefinition`) |
| `+0x8` | `UnitCount` |
| `+0x50` | `SpawnLocation` (`MapMarkerDef`) |
| `+0x58` | `UnitsToProduce` (`UnitTypeProductionDef[]`) |
| `+0x60` | `ShouldUnitsAttackLocation` |
| `+0x68` | `AttackLocation` (`MapMarkerDef`) |

## 4. Preuves

| Affirmation | Niveau | Preuve |
|---|---|---|
| ports/offsets | prouvé | `_objectives_api.txt` |
| `Await` (`d__13` MoveNext) | prouvé | `find_group.py` (`EnterOpponentObjective+d__13`) |
| asset unique | prouvé | `_objectives_assets.py` |

**État** : complet.

---

## 5. Voir aussi

- [`../services/05_unites_objectif_et_attente.md`](../services/05_unites_objectif_et_attente.md)
- [`../09_modele_de_donnees.md`](../09_modele_de_donnees.md) §3