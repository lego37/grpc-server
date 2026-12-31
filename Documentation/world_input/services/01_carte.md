# services/01 — Carte et marqueurs (5)

**Namespace** : `Uncapped`. **État** : **complet**. **Types** : 5.

| Type | Genre | Champs (offset) | Rôle |
|---|---|---|---|
| `MapMarkerDefExtension` | class (static) | `mapMarkerDef`@`0x10` | `FindMarker(mapMarkerDef, sim, povArmyId, povAllianceId)` `0x183B174D0` |
| `MapEventOwner` | class | `_eventOwnerComponent`@`0x20`, `_dependencies`@`0x28`, `_eventHandleManager`@`0x30` | owner d'événements carte (`Init` `0x183DBAA80`, `TriggerEvent` `0x183DBAF00`) |
| `MapInputCastPositionResolver` | class | — | résout la position de cast depuis l'input |
| `MapTechBuildingPositionResolver` | class | `_techBuilding`@`0x10` | position d'un `TechBuilding` |
| `PresentationEventMarker` | class | `Comment`@`0x28`, `Label`@`0x30` | marqueur de présentation |

## Comportement prouvé

- `MapMarkerDefExtension.FindMarker` (`0x183B174D0`) : `Predicate<Marker>`
  (`0x186AEE240`) + `UnitHitTestUtility` (`0x186AD26A8`) ; message d'échec
  `"map require MapMarkerList for MoveTo script node to function"`
  (`0x186AEE268`).
- `MapEventOwner.Init(uint armyId)` (`0x183DBAA80`), `Init()` (`0x183DBAAD0`),
  `Release()` (`0x183DBABD0`), `TriggerEvent(IUnitEventData)`
  (`0x183DBAF00`).

## Preuves

| Affirmation | Niveau | Preuve |
|---|---|---|
| `FindMarker` | prouvé | `0x183B174D0` |
| `MapEventOwner` | prouvé | `0x183DBAA80` / `0x183DBAF00` |
| champs/offsets | prouvé | `_world_api.txt` |

**État** : complet.

---

## Voir aussi

- [`../01_carte_et_marqueurs.md`](../01_carte_et_marqueurs.md)