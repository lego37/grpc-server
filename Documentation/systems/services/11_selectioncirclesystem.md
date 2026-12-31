# 11 — `SelectionCircleSystem`

**Identité** : `Uncapped.Systems.SelectionCircleSystem`, `RGame`,
`DiffableCs/RGame/Uncapped/Systems/SelectionCircleSystem.cs`.
**Niveau** : **prouvé**.

**Interfaces** : `IGameplaySystem` (seul) — mais appelé **explicitement** par
`RGameInstance.ProcessLateUpdate`.

**Adresses** : constructeur `0x183C49CA0`, `Reset` `0x183C4A660`,
`Sim_FrameUpdatedEvent` `0x183C49FC0`,
`UnitManager_UnitsInitialized` `0x183C4A6B0`,
`UnitManager_UnitsReleased` `0x183C4A370`,
`UpdateSelectionAndPreviewCircleVisuals` `0x183C4A970`,
`ComputeUnitStates` `0x183C4AC70`,
`ComputeUnitSelectionState` `0x183C4AEE0`,
`ComputeTargetState` `0x183C4AFC0`,
`UpdateSelectionCircleVisual` `0x183C4B020`,
`UpdatePreviewSelectionCircleVisual` `0x183C4B180`,
`ResetSelectionCircleVisuals` `0x183C4A5F0`.

**État** : **complet**.

---

## 1. Rôle et frontière

Il met à jour les **cercles de sélection** et l'**aperçu de ciblage**
(`PreviewSelectionCircle`) : couleur (ami/ennemi/confirmation), fondu, rotation.

Il **possède** : `_selectionComponentBuffer` (`SparseDataSet<SelectionComponent>`),
les états calculés (`SelectionState`, `TargetState`), les visuels.
Il **ne possède pas** : la sélection logique (`UnitSelector`), les composants
visuels (`SelectionCircle`, `PreviewSelectionCircle`).

---

## 2. Cartographie

| Offset | Champ | Type |
|---:|---|---|
| `+0x10` | `_selectionComponentBuffer` | `SparseDataSet<SelectionComponent>` |
| `+0x18` | `_unitSelector` | `UnitSelector` |
| `+0x20` | `_simulation` | `Simulation` |

`SelectionComponent` contient les `SelectionCircle` et
`PreviewSelectionCircle` de l'unité.

---

## 3. Flux d'exécution

### 3.1 Constructeur — `0x183C49CA0`

```text
SelectionCircleSystem(deps):
    _unitSelector = deps.UnitSelector
    _simulation   = deps.Simulation
    _selectionComponentBuffer = new SparseDataSet<SelectionComponent>(new EntityIdSet(...))
    _simulation.FrameUpdatedEvent  += Sim_FrameUpdatedEvent
    _unitManager.UnitsInitialized  += UnitManager_UnitsInitialized
    _unitManager.UnitsReleased     += UnitManager_UnitsReleased
```

### 3.2 `Sim_FrameUpdatedEvent` — `0x183C49FC0`

Lit les **états de cible** (`IReadOnlySparseDataSet_Common<uint>`) et met à jour
les composants de sélection (état courant, cible). Il ne touche pas au rendu :
celui-ci est fait en `LateUpdate`.

### 3.3 `UpdateSelectionAndPreviewCircleVisuals` — `0x183C4A970`

Appelé **par `RGameInstance.ProcessLateUpdate` avant tous les
`ILateUpdateGameSystem`** (prouvé : `0x183DE3CFE`).

```text
UpdateSelectionAndPreviewCircleVisuals():
    ComputeUnitStates();                                  // 0x183C4AC70
    pour chaque unité sélectionnée:
        UpdateSelectionCircleColor(confirmationColor);     // 0x183BEC040
        SetFade(...);                                      // 0x183BEBD70
    pour chaque PreviewSelectionCircle:
        UpdatePreviewSelectionCircleVisual(...);           // 0x183C4B180
```

`UpdatePreviewSelectionCircleVisual` gère en plus la **rotation** :
`transform.Rotate(new Vector3(0, 0, angle), Space.Self)` à vitesse
`RotationSpeed` (prouvé : `Rotate` `0x18509E570`, `eulerAngles` `0x18509CDF0`).

### 3.4 États calculés

| Méthode | Sortie | Source |
|---|---|---|
| `ComputeUnitSelectionState(entityId)` | `SelectionState` | `UnitSelector` |
| `ComputeTargetState(entityId)` | `TargetState` | cible courante / confirmation |
| `ComputeUnitStates()` | met à jour tous les composants | les deux ci-dessus |

### 3.5 `Reset` / `UnitsReleased`

`ResetSelectionCircleVisuals` (`0x183C4A5F0`) remet `SetFade(0)` sur les deux
cercles ; `UnitsReleased` fait de même pour les unités détruites.

`Reset` (`0x183C4A660`) vide `_selectionComponentBuffer`.

---

## 4. Dépendances

`UnitSelector` (sélection), `Simulation` (cible), `SelectionCircle` /
`PreviewSelectionCircle` (visuels), `RGameConsts.ConfirmationColor`.

---

## 5. Points d'entrée

| Objectif | Point |
|---|---|
| changer les couleurs | `UpdateSelectionCircleColor(ConfirmationColor)` |
| changer la rotation d'aperçu | `RangePreviewSystemSettings.RotationSpeed` (settings voisins) |
| rafraîchir immédiatement | appeler `UpdateSelectionAndPreviewCircleVisuals` |
| changer la règle de ciblage | `ComputeTargetState` |

---

## 6. Contraintes

- **Appel hors boucle** : ce système n'est **pas** dans `_lateUpdateSystems` ; il
  est appelé en dur par `RGameInstance`. Un patch qui retire l'appel casse tous
  les cercles.
- **Ordre** : il passe **avant** `TracerSystem`, `LightSystem`, etc.
- **Aperçu** : la rotation est appliquée en `Space.Self` ; un parent tourné
  change l'axe visuel.

---

## 7. Exemples techniques

```csharp
// forcer un rafraîchissement (outillage)
selectionCircleSystem.UpdateSelectionAndPreviewCircleVisuals();
```

---

## 8. Recettes

**Observer** : sélectionner une unité → cercle ; viser une cible → aperçu coloré
et rotation.

**Reproduire** : 1) remplir `SelectionComponent` par unité ; 2) appeler
`ComputeUnitStates` ; 3) appliquer couleur + fade ; 4) traiter les aperçus.

---

## 9. Preuves et état

| Affirmation | Niveau | Preuve |
|---|---|---|
| appel explicite en `ProcessLateUpdate` | prouvé | `0x183DE3CFE` |
| rotation de l'aperçu | prouvé | `Rotate` / `eulerAngles` |
| `Reset` vide le buffer | prouvé | `0x183C4A660` |
| couleur passée en paramètre | prouvé | `UpdateSelectionCircleColor(ConfirmationColor)` dans `0x183C4B020` |

**État** : complet.