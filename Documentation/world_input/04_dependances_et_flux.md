# 04 — Dépendances et flux

**Rôle** : dépendances des types carte/caméra/entrées et flux.

---

## 1. Dépendances

```text
UnityEngine (Collider, Button, Input System : InputActionReference)
      ▲
Uncapped (Marker, MapMarkerDef, TechBuilding, PresentationLabel, EventContext,
      IUnitEventData, EventOwnerComponent, IGameDependenciesProvider,
      SignalStream, PlayerInput)
      ▲
13 types carte/caméra/entrées
      ▲
Services : Simulation, UnitHitTestUtility, EventHandleManager, PlayerInputHandler
```

| Type | Dépend de | Utilisé par |
|---|---|---|
| `MapMarkerDefExtension` | `MapMarkerDef`, `Simulation`, `UnitHitTestUtility`, `Marker` | nodes `MoveTo` |
| `MapEventOwner` | `EventOwnerComponent`, `EventHandleManager`, `IUnitEventData` | événements carte |
| `MapInputCastPositionResolver` | carte, input | cast d'aptitude |
| `MapTechBuildingPositionResolver` | `TechBuilding` | position de bâtiment |
| `PresentationEventMarker` | `PresentationLabel` | marqueurs de présentation |
| `CameraShakeEventData` | `EventContext` | pipeline d'événements |
| `InputActionElement` | `InputActionReference` | tables d'actions |
| `InputActionBindingPair` | `IntKey<InputActionElement>` | bindings |
| `SignalInputAction` | `PlayerInput`, `InputActionReference`, `SignalStream` | signaux d'input |
| `SignalInputSubscriber` | `IPlayerInputSubscriber`, `PlayerInputHandler` | abonnement |
| `BindButtonToInputAction` | `Button`, `AbstractBindButtonToInputAction` | boutons UI |
| `ColliderFilter` / `ColliderFilterComponent` | `Collider` | sélection/VFX |

## 2. Flux carte → événements

```text
MapEventOwner.Init(armyId)              0x183DBAA80
  -> EventOwnerComponent (0x20)
  -> TriggerEvent(IUnitEventData)       0x183DBAF00
  -> EventHandleManager (0x30)
  -> pipeline d'événements (vfx/03)
```

## 3. Flux entrées → signaux

```text
InputActionReference (Unity Input System)
  -> SignalInputAction.Subscribe          0x183B7EF50  (performed -> SignalStream)
  -> SignalRouter -> écran/VM
  -> SignalInputAction.Unsubscribe        0x183B7F020
```

## 4. Flux marqueur → position

```text
MapMarkerDef
  -> MapMarkerDefExtension.FindMarker     0x183B174D0
  -> Predicate<Marker> + UnitHitTestUtility
  -> Marker? (position monde)
```

## 5. Voir aussi

- [`01_carte_et_marqueurs.md`](01_carte_et_marqueurs.md)
- [`03_entrees_et_bindings.md`](03_entrees_et_bindings.md)
- [`../systems/02_contrat_et_ordre.md`](../systems/02_contrat_et_ordre.md)