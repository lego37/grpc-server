# Carte, caméra et entrées (types restants)

**But** : documenter les **13 types** carte/caméra/entrées `Uncapped` qui
n'étaient pas encore couverts (les écrans et systèmes principaux sont déjà dans
[`../systems/`](../systems/README.md) et [`../ui_menus/`](../ui_menus/README.md)).

**Périmètre** (13 types, namespace `Uncapped`) :

- **carte et marqueurs** : `MapMarkerDefExtension`, `MapEventOwner`,
  `MapInputCastPositionResolver`, `MapTechBuildingPositionResolver`,
  `PresentationEventMarker` ;
- **caméra** : `CameraShakeEventData` ;
- **entrées et bindings** : `InputActionElement`, `InputActionBindingPair`,
  `SignalInputAction`, `SignalInputSubscriber`, `BindButtonToInputAction`,
  `ColliderFilter` (interaction collider), `ColliderFilterComponent`.

**Ce que cette documentation n'est pas** :

- ce ne sont pas les systèmes carte complets : voir
  [`../systems/`](../systems/README.md) (`MapSystem`, `DirectionalSectorSystem`) ;
- ce ne sont pas les écrans/entrées principaux : voir
  [`../ui_menus/`](../ui_menus/README.md) (`PlayerInputHandler`,
  `MinimapInputHandler`, `CursorElement`, `CameraController`,
  `CameraFrustumRenderer`) ;
- ce n'est pas le pathfinding natif : voir
  [`../IA_Navigation_Collisions/04_pathfinding.md`](../IA_Navigation_Collisions/04_pathfinding.md).

**Avertissement de méthode** : `RGame.dll` exporté a des **corps IL vides**.
Toute affirmation de comportement vient du désassemblage de
`GameAssembly.dll`, de `il2cpp.json` ou des dumps managés. Voir
[`00_sources_et_preuves.md`](00_sources_et_preuves.md).

**Faits structurants** :

1. `MapMarkerDefExtension.FindMarker` (`0x183B174D0`) résout un `Marker` à
   partir d'un `MapMarkerDef` via un `Predicate<Marker>` et
   `UnitHitTestUtility` ; sans `MapMarkerList`, il loggue
   `"map require MapMarkerList for MoveTo script node to function"`.
2. `MapEventOwner` étend un owner d'événements et pilote la carte
   (`Init(uint armyId)`, `TriggerEvent(IUnitEventData)`) ;
3. `CameraShakeEventData.Trigger(EventContext)` (`0x183BBC350`) déclenche un
   tremblement de caméra (`ShakeDuration`, `ShakeAmount`, `DecreaseFactor`) ;
4. `SignalInputAction.Subscribe` (`0x183B7EF50`) relie un `InputActionReference`
   à un `SignalStream` ; `SignalInputSubscriber` implémente
   `IPlayerInputSubscriber` ;
5. `InputActionElement` décrit une action (`Name`, `InputActionReference`) ;
   `InputActionBindingPair` associe une action à un index de binding ;
6. `ColliderFilter` porte un masque d'usage (`Click`, `Drag`, `MeleeVfx`,
   `RangedVfx`, `ImpactVfx`).

---

## 1. Index des fiches

| Fiche | Rôle | État |
|---|---|---|
| [00_sources_et_preuves.md](00_sources_et_preuves.md) | sources, outils, conventions | **complet** |
| [01_carte_et_marqueurs.md](01_carte_et_marqueurs.md) | carte, marqueurs, événements | **complet** |
| [02_camera.md](02_camera.md) | caméra / shake | **complet** |
| [03_entrees_et_bindings.md](03_entrees_et_bindings.md) | entrées, bindings, colliders | **complet** |
| [04_dependances_et_flux.md](04_dependances_et_flux.md) | dépendances et flux | **complet** |
| [05_recettes.md](05_recettes.md) | recettes reproductibles | **complet** |
| [06_pieges_et_limites.md](06_pieges_et_limites.md) | pièges et limites | **complet** |
| [07_verifications.md](07_verifications.md) | commandes et résultats | **complet** |
| [08_cartographie_entrees_contraintes.md](08_cartographie_entrees_contraintes.md) | cartographie, points d'entrée, contraintes | **complet** |
| [services/README.md](services/README.md) | index des 3 fiches de service | **complet** |
| [fonctions/README.md](fonctions/README.md) | index des 2 fiches de fonctions | **complet** |

---

## 2. Résumé en une page

```text
CARTE
  MapMarkerDefExtension.FindMarker(mapMarkerDef, simulation, povArmyId, povAllianceId)
      0x183B174D0  -> Predicate<Marker> (UnitHitTestUtility)
  MapEventOwner : Init(uint armyId) 0x183DBAA80 / Init() 0x183DBAAD0
      TriggerEvent(IUnitEventData) 0x183DBAF00 ; Release 0x183DBABD0
  MapInputCastPositionResolver : résout la position de cast depuis l'input carte
  MapTechBuildingPositionResolver : position d'un TechBuilding
  PresentationEventMarker : Comment + Label (IntKey<PresentationLabel>)

CAMERA
  CameraShakeEventData : ShakeDuration / ShakeAmount / DecreaseFactor
      Trigger(EventContext) 0x183BBC350

ENTREES
  InputActionElement : Name + InputActionReference
  InputActionBindingPair : IntKey<InputActionElement> + BindingIndex
  SignalInputAction : StreamId + InputActionReference + SignalStream
      Subscribe 0x183B7EF50 ; Unsubscribe 0x183B7F020
  SignalInputSubscriber : IPlayerInputSubscriber
  BindButtonToInputAction : Button -> InputAction (PerformButtonDown/Up)
  ColliderFilter : Collider + Flags (Click/Drag/MeleeVfx/RangedVfx/ImpactVfx)
  ColliderFilterComponent : ColliderFilter[]
```

---

## 3. Avancement

| Livrable | État |
|---|---|
| Index + 9 fiches transverses | **complet** |
| 3 fiches de service (13 types) | **complet** |
| 2 fiches de fonctions | **complet** |
| Audit de couverture (13 types, 0 absent) | **complet** |

---

## 4. Conventions

- `VA = 0x180000000 + RVA`.
- **prouvé / observé / inféré / reconstruction** : voir README des autres lots.
  Aucune affirmation « inférée ».
- Les offsets (`+0x10`) sont ceux du dump managé (`Field offset`).
