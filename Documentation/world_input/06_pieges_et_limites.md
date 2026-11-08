# 06 — Pièges et limites

**Rôle** : erreurs vérifiées et limites explicites.

---

## 1. Pièges carte

| Piège | Réalité prouvée | Parade |
|---|---|---|
| `FindMarker` renvoie toujours un `Marker` | il renvoie `Marker?` (nullable) | tester `HasValue` |
| la carte est toujours fournie | sans `MapMarkerList`, `FindMarker` échoue et loggue | fournir la liste |
| `MapEventOwner` est un `MonoBehaviour` simple | il porte un `EventOwnerComponent` + `EventHandleManager` | utiliser `Init`/`TriggerEvent` |
| `PresentationEventMarker` est un label d'entité | c'est un label de **présentation** | utiliser `PresentationLabelFilter` |

## 2. Pièges caméra

| Piège | Détail |
|---|---|
| `CameraShakeEventData` est un composant | c'est un **event data** (`Trigger(EventContext)`) |
| `ShakeAmount` est constant | décroît selon `DecreaseFactor` |

## 3. Pièges entrées

| Piège | Détail |
|---|---|
| `SignalInputAction.Subscribe` sans `inputAction` | rien n'est écouté |
| oublier `Unsubscribe` | fuite d'abonnements |
| `InputActionBindingPair.BindingIndex` | dépend de l'ordre des bindings de l'action |
| `BindButtonToInputAction` sans `Button` | `[RequireComponent(typeof(Button))]` |
| `ColliderFilter.AllFlags = 15` | n'inclut **pas** `ImpactVfx` (16) |
| `ColliderFilterComponent.ColliderFilters` vide | aucun filtre |

## 4. Limites explicites

| Limite | Détail | Renvoi |
|---|---|---|
| systèmes carte complets | hors périmètre | [`../systems/`](../systems/README.md) |
| écrans/entrées principaux | hors périmètre | [`../ui_menus/`](../ui_menus/README.md) |
| pathfinding natif | hors périmètre | [`../IA_Navigation_Collisions/`](../IA_Navigation_Collisions/README.md) |
| `CameraState` (template Unity) | hors périmètre (LOT-18) | `Assembly-CSharp` |
| corps `RGame.dll` | stubs | désassembler |

## 5. Voir aussi

- [`03_entrees_et_bindings.md`](03_entrees_et_bindings.md)
- [`../LEDGER/02_erreurs_a_ne_pas_repeter.md`](../LEDGER/02_erreurs_a_ne_pas_repeter.md)