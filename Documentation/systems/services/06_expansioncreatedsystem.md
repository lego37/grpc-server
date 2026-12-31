# 06 — `ExpansionCreatedSystem`

**Identité** : `Uncapped.Systems.ExpansionCreatedSystem`, `RGame`,
`DiffableCs/RGame/Uncapped/Systems/ExpansionCreatedSystem.cs`.
**Niveau** : **prouvé**.

**Interfaces** : `IGameplaySystem` (seul).

**Adresses** : constructeur `0x183C235A0`, `Reset` `0x183C23D50`,
`OnUnitsInitialized` `0x183C23A30`, `OnUnitsReleased` `0x183C23900`,
`OnFrameUpdated` `0x183C23D80`.

**État** : **complet**.

---

## 1. Rôle et frontière

Il détecte les **expansions qui viennent d'être construites** et publie
`ExpansionBuiltSignal` (consommé par `MapSystem`, les objectifs, le HUD).

Il **possède** : `_trackedJustBuiltExpansions` (`EntityIdSet`),
`_expansionIdsToRemove`, le signal.
Il **ne possède pas** : la règle métier « qu'est-ce qu'une expansion »
(simulée côté natif), l'affichage.

---

## 2. Cartographie

| Offset | Champ | Type |
|---:|---|---|
| `+0x10` | `_signalRouter` | `SignalRouter` |
| `+0x18` | `_trackedJustBuiltExpansions` | `EntityIdSet` |
| `+0x20` | `_expansionIdsToRemove` | `List<uint>` |

---

## 3. Flux d'exécution

### 3.1 Constructeur — `0x183C235A0`

```text
ExpansionCreatedSystem(deps):
    _signalRouter                 = deps.SignalRouter
    _trackedJustBuiltExpansions   = new EntityIdSet(...)
    _expansionIdsToRemove         = new List<uint>(...)
    _unitManager.UnitsInitialized += OnUnitsInitialized
    _simulation.FrameUpdatedEvent += OnFrameUpdated
    _unitManager.UnitsReleased    += OnUnitsReleased
```

### 3.2 `OnUnitsInitialized` — `0x183C23A30`

```text
OnUnitsInitialized(sender, args):
    pour chaque unité initialisée:
        si c'est une expansion (test de type/label):
            entityId = ...
            _trackedJustBuiltExpansions.Add(entityId)
```

**Preuves** : `IReadOnlySimFrameComponentBuffers`, `IReadOnlyUnitSet`,
`EntityIdSet.Add` (`0x183781CE0`), lecture flatbuffer `GetUint`.

### 3.3 `OnFrameUpdated` — `0x183C23D80`

```text
OnFrameUpdated(sender, args):
    pour chaque expansion suivie:
        b = frame.ResourceBuildings[entityId]        // IReadOnlySparseDataSet_Common<ResourceBuildingData>
        si b.ActiveWorkerCount != 0:                 // champ 0, __offset(4), GetUint
            _signalRouter.PostSignal(new ExpansionBuiltSignal(entityId))
            _expansionIdsToRemove.Add(entityId)
    retirer _expansionIdsToRemove de _trackedJustBuiltExpansions
```

La condition est **prouvée** par l'arithmétique FlatBuffers : le code appelle
`__offset(4)` (champ 0 du schéma = `active_worker_count`), lit l'entier et teste
`!= 0` (`0x183C240D0` → `0x183C2411B`).

**Preuves** : `IReadOnlySparseDataSet_Common<ResourceBuildingData>`,
`GetUint`/`GetShort`, `MoveNext` de l'énumérateur.

### 3.4 `Reset` — `0x183C23D50`

Vide `_trackedJustBuiltExpansions` et `_expansionIdsToRemove`. **Ne lit pas** le
mode (`SoftReset`/`HardReset` identiques).

---

## 4. Dépendances

`Simulation` (frames), `UnitManager` (init/release),
`SignalRouter` (`ExpansionBuiltSignal`), `ResourceBuildingData` (flatbuffer).

---

## 5. Points d'entrée

| Objectif | Point |
|---|---|
| réagir à une expansion | s'abonner à `ExpansionBuiltSignal` |
| changer le critère | `OnUnitsInitialized` (test de type) |
| rejouer la détection | `Reset` puis nouvelle frame |

---

## 6. Contraintes

- **Un seul signal par expansion** : l'`EntityIdSet` évite les doublons ; si le
  `Reset` est appelé au milieu, un signal peut être ré-émis.
- **Ordre** : dépend de `UnitsInitialized` (l'unité doit être présentée avant
  d'être suivie).
- **Données** : s'appuie sur `ResourceBuildingData` ; une expansion sans ce
  buffer n'est jamais signalée.

---

## 7. Exemples techniques

```csharp
signalRouter.AddSignalReceiver<ExpansionBuiltSignal>(s => {
    // s.EntityId, s.ArmyId (selon le struct)
});
```

---

## 8. Recettes

**Observer** : construire une expansion ; le signal part à la fin de la
construction, une seule fois.

**Reproduire** : suivre les entités « expansion », poller
`ResourceBuildingData` à chaque frame, publier puis retirer du set.

---

## 9. Preuves et état

| Affirmation | Niveau | Preuve |
|---|---|---|
| 3 abonnements | prouvé | constructeur `0x183C235A0` |
| `EntityIdSet` anti-doublon | prouvé | champ + `Add` |
| condition d'émission | prouvé | `ActiveWorkerCount != 0` (`__offset(4)` + `GetUint`) |
| payload du signal | prouvé | `ExpansionBuiltSignal { uint EntityId }` (struct à un champ) |

**État** : complet (le payload du signal est documenté dans LOT-03).