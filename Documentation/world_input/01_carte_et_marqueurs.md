# 01 — Carte et marqueurs

**Rôle** : décrire les types carte restants.

---

## 1. `MapMarkerDefExtension`

| Offset | Champ |
|---:|---|
| `0x10` | `mapMarkerDef` (`MapMarkerDef`) |

Méthode statique :

```csharp
public static Marker? FindMarker(MapMarkerDef mapMarkerDef, Simulation simulation,
                                 uint povArmyId, uint povAllianceId);   // 0x183B174D0
```

Comportement prouvé : résout le `Marker` correspondant au `MapMarkerDef` via un
`Predicate<Marker>` (`TypeInfo:Predicate<Marker>` `0x186AEE240`) et
`UnitHitTestUtility` (`0x186AD26A8`). Si la carte n'expose pas de
`MapMarkerList`, il loggue :

```text
"map require MapMarkerList for MoveTo script node to function"   (0x186AEE268)
```

## 2. `MapEventOwner`

| Offset | Champ |
|---:|---|
| `0x20` | `_eventOwnerComponent` (`EventOwnerComponent`) |
| `0x28` | `_dependencies` (`IGameDependenciesProvider`) |
| `0x30` | `_eventHandleManager` (`EventHandleManager`) |

Méthodes : `Init(uint armyId)` (`0x183DBAA80`), `Init()` (`0x183DBAAD0`),
`Release()` (`0x183DBABD0`), `TriggerEvent(IUnitEventData)` (`0x183DBAF00`).

C'est l'**owner d'événements de la carte** : il déclenche les événements
unitaires liés au monde (voir [`../vfx/03`](../vfx/03_evenements_et_eventowner.md)).

## 3. `MapInputCastPositionResolver`

Résout la **position de cast** depuis l'input carte (transforme un point
d'écran/curseur en position monde via la carte). Constructor public ; la
logique est portée par le resolver appelant.

## 4. `MapTechBuildingPositionResolver`

| Offset | Champ |
|---:|---|
| `0x10` | `_techBuilding` (`TechBuilding`) |

Résout la position d'un bâtiment technologique sur la carte.

## 5. `PresentationEventMarker`

| Offset | Champ |
|---:|---|
| `0x28` | `Comment` (string) |
| `0x30` | `Label` (`IntKey<PresentationLabel>`) |

Marqueur d'événement de présentation : porte un commentaire et un label de
présentation (voir [`../conditions/11_labels_et_caches.md`](../conditions/11_labels_et_caches.md)).

---

## 6. Preuves

| Affirmation | Niveau | Preuve |
|---|---|---|
| `FindMarker` + message | prouvé | `0x183B174D0` / `0x186AEE268` |
| `MapEventOwner.Init`/`TriggerEvent` | prouvé | `0x183DBAA80` / `0x183DBAF00` |
| champs/offsets | prouvé | `_world_api.txt` |

**État** : complet.

---

## 7. Voir aussi

- [`services/01_carte.md`](services/01_carte.md)
- [`../systems/README.md`](../systems/README.md)
