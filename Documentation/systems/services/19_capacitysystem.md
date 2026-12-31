# 19 — `CapacitySystem`

**Identité** : `Uncapped.Systems.CapacitySystem`, `RGame`,
`DiffableCs/RGame/Uncapped/Systems/CapacitySystem.cs`.
**Niveau** : **prouvé**.

**Interfaces** : `IGameplaySystem` (seul).

**Adresses** : constructeur `0x183C13910`, `Add` `0x183C13CB0`,
`Remove` `0x183C13D60`, `Simulation_FrameUpdatedEvent` `0x183C13DC0`,
`Reset` `0x183C14060`.

**État** : **complet**.

---

## 1. Rôle et frontière

Il met à jour les **barres de capacité** (population/production) des vues HUD
(`CapacityBarView`) à partir des buffers de capacité de la simulation.

Il **possède** : `_capacityBarViews` (`List<CapacityBarView>`).
Il **ne possède pas** : le calcul de capacité (`CapacityComponent`, simulation),
les vues (`CapacityBarView` s'enregistre).

---

## 2. Cartographie

| Offset | Champ | Type |
|---:|---|---|
| `+0x10` | `_capacityBarViews` | `List<CapacityBarView>` |

---

## 3. Flux d'exécution

### 3.1 Constructeur — `0x183C13910`

```text
CapacitySystem(deps):
    _capacityBarViews = new List<CapacityBarView>()
    _simulation.FrameUpdatedEvent += Simulation_FrameUpdatedEvent
    _router.Subscribe<CapacityInitializedSignal>(Add)
    _router.Subscribe<CapacityReleaseSignal>(Remove)
```

### 3.2 `Add` / `Remove`

- `Add(CapacityInitializedSignal)` : ajoute la `CapacityBarView` du signal à la
  liste.
- `Remove(CapacityReleaseSignal)` : la retire.

### 3.3 `Simulation_FrameUpdatedEvent` — `0x183C13DC0`

```text
pour chaque vue:
    si la vue n'a pas d'entité/armée valide:
        Debug.LogWarning("CapacityBarView registered to CapacitySystem has no valid sim information input")
        continue
    capacité = frame.Capacity[entityId]        // LoadCapacity
    vue.UpdateVisual(capacité)                 // 0x183BABF50
```

**Preuves** : `IReadOnlySimFrameCollection`,
`IReadOnlySimFrameComponentBuffers`, `UpdateVisual(LoadCapacity)`
(`0x183BABF50`), message exact.

### 3.4 `Reset` — `0x183C14060`

Vide `_capacityBarViews` (`Clear`). Les vues doivent réémettre
`CapacityInitializedSignal`.

---

## 4. Dépendances

`Simulation` (capacité), `SignalRouter` (`CapacityInitializedSignal`,
`CapacityReleaseSignal`), `CapacityBarView` (UI).

---

## 5. Points d'entrée

| Objectif | Point |
|---|---|
| afficher une nouvelle barre | émettre `CapacityInitializedSignal` |
| retirer | `CapacityReleaseSignal` |
| changer le rendu | `CapacityBarView.UpdateVisual` |

---

## 6. Contraintes

- **Vue sans donnée** : warning + `continue` ; la barre reste figée.
- **Liste** : pas de dédoublonnage ; deux `Add` pour la même vue donnent deux
  mises à jour par frame.
- **Reset** : vide la liste ; les vues doivent se réenregistrer.

---

## 7. Exemples techniques

```csharp
signalRouter.PostSignal(new CapacityInitializedSignal { /* vue, entité */ });
```

---

## 8. Recettes

**Observer** : construire une unité qui consomme de la capacité → la barre
augmente.

**Reproduire** : par frame, lire la capacité de l'entité et appeler
`UpdateVisual`.

---

## 9. Preuves et état

| Affirmation | Niveau | Preuve |
|---|---|---|
| deux signaux | prouvé | constructeur |
| warning si données invalides | prouvé | chaîne exacte |
| `UpdateVisual(LoadCapacity)` | prouvé | `0x183BABF50` |

**État** : complet.