# 08 — Cartographie, points d'entrée et contraintes

**Rôle** : synthèse transversale du lot LOT-13 (sections 1.3, 1.6 et 1.7 du
[contrat](../LEDGER/00_contrat_de_documentation.md)). Faits repris des fiches
`01`–`04` ; aucune affirmation nouvelle.

**Niveau** : `prouvé` (désassemblage `GameAssembly.dll`).

---

## 1. Cartographie de la stack

| Couche | Composants | Détail |
|---|---|---|
| Assembly | `RGame` (`Uncapped`) | 13 types carte/caméra/entrées |
| Amont | `UnityEngine` (`GameObject`, `Vector3`, `Collider2D`, `Camera`) | scène et physique |
| Amont jeu | `Simulation`, `UnitManager`, `MapManager`, `SignalRouter` | carte et unités |
| Entrées | `UnityEngine.InputSystem` (`InputActionReference`, `InputAction`) | bindings |
| Aval | `systems/` (`MapSystem`), `ui_menus/` (`PlayerInputHandler`, `CameraController`), IA native | consommateurs |

**Types et familles** :

| Famille | Types | Rôle |
|---|---|---|
| Carte / marqueurs | `MapMarkerDefExtension`, `MapEventOwner`, `MapInputCastPositionResolver`, `MapTechBuildingPositionResolver`, `PresentationEventMarker` | résolution de marqueurs, owner d'événements, positions de cast |
| Caméra | `CameraShakeEventData` | tremblement (`ShakeDuration`, `ShakeAmount`, `DecreaseFactor`) |
| Entrées | `InputActionElement`, `InputActionBindingPair`, `SignalInputAction`, `SignalInputSubscriber`, `BindButtonToInputAction` | description, binding, abonnement, boutons |
| Colliders | `ColliderFilter`, `ColliderFilterComponent` | masque d'usage (`Click`, `Drag`, `MeleeVfx`, `RangedVfx`, `ImpactVfx`) |

**Hors périmètre** : systèmes carte complets (`systems/`), entrées/écrans
principaux (`ui_menus/`), pathfinding natif (`IA_Navigation_Collisions/`).

---

## 2. Points d'entrée

| Objectif | Point d'entrée | Preuve |
|---|---|---|
| Résoudre un marqueur de carte | `MapMarkerDefExtension.FindMarker` `0x183B174D0` (`Predicate<Marker>`, `UnitHitTestUtility`) | [`01_carte_et_marqueurs.md`](01_carte_et_marqueurs.md) |
| Piloter la carte par événements | `MapEventOwner.Init(uint armyId)` `0x183DBAA80` / `Init()` `0x183DBAAD0`, `TriggerEvent(IUnitEventData)` `0x183DBAF00`, `Release` `0x183DBABD0` | [`01_carte_et_marqueurs.md`](01_carte_et_marqueurs.md) |
| Trembler la caméra | `CameraShakeEventData.Trigger(EventContext)` `0x183BBC350` | [`02_camera.md`](02_camera.md) |
| Relier une action à un flux de signaux | `SignalInputAction.Subscribe` `0x183B7EF50` / `Unsubscribe` `0x183B7F020` (`InputActionReference` → `SignalStream`) | [`03_entrees_et_bindings.md`](03_entrees_et_bindings.md) |
| Recevoir les entrées | `SignalInputSubscriber` (`IPlayerInputSubscriber`) | [`03_entrees_et_bindings.md`](03_entrees_et_bindings.md) |
| Lier un bouton UI | `BindButtonToInputAction` (`PerformButtonDown`/`Up`) | [`03_entrees_et_bindings.md`](03_entrees_et_bindings.md) |
| Filtrer les colliders par usage | `ColliderFilter.Flags`, `ColliderFilterComponent.ColliderFilter[]` | [`03_entrees_et_bindings.md`](03_entrees_et_bindings.md) |

---

## 3. Contraintes

1. **`MapMarkerList` requis** : sans elle, `FindMarker` logue
   `"map require MapMarkerList for MoveTo script node to function"` — les
   scripts de carte (MoveTo) ne fonctionnent pas.
2. **Input System** : les bindings passent par `InputActionReference`/
   `InputAction` ; ne pas mélanger avec l'ancien `Input`.
3. **Thread principal** : `SignalInputAction` publie sur un `SignalStream` ;
   les handlers s'exécutent sur le thread principal Unity.
4. **Collider 2D** : `InteractiveSquishSSU`/`ColliderFilter` utilisent
   `Collider2D` ; la scène doit avoir la couche et le masque corrects.
5. **IL2CPP / stubs** : corps réels dans `GameAssembly.dll`.
6. **Version** : Unity `2022.3.40f1` (Input System du package, pas Unity 6).

---

## 4. Preuves et état

| Affirmation | Preuve |
|---|---|
| 13 types, 0 absent | `_audit_roadmap_types.py --types-file _world_types.txt` → 13 |
| VAs carte/caméra/entrées | désassemblage `GameAssembly.dll` |
| État | **complet** |