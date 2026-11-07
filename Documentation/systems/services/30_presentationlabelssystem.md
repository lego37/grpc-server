# 30 — `PresentationLabelsSystem`

**Identité** : `Uncapped.Systems.PresentationLabelsSystem`, `RGame`,
`DiffableCs/RGame/Uncapped/Systems/PresentationLabelsSystem.cs`.
**Niveau** : **prouvé**.

**Interfaces** : `IGameplaySystem` (seul).

**Adresses** : constructeur `0x183C39DA0`, `Reset` `0x183C3BF10`,
`OnSimFrameUpdated` (`FrameUpdatedEventArgs`),
`OnAddPresentationLabel` (`AddPresentationLabelSignal`),
`OnUnitsInitialized`, `OnUnitsReleased`, `ClearVolatile`.

**État** : **complet**.

---

## 1. Rôle et frontière

Il maintient le **cache des labels de présentation** (`PresentationLabelCache`) :
labels courants et précédents par entité, signaux accumulés, entités en cours
de changement.

C'est le **fournisseur** utilisé par `UnitFadeSystem`, `HealthSystem`,
`RepresentativeSystem`, `DirectionalSectorSystem`.

Il **possède** : `_currentPresentationLabels`, `_previousPresentationLabels`,
`_accumulatedSignals`, `_changingIds`, `_pendingIds`.
Il **ne possède pas** : la sémantique des labels (assets), les consommateurs.

---

## 2. Cartographie

| Offset | Champ | Type |
|---:|---|---|
| `+0x10` | `_simulation` | `Simulation` |
| `+0x18` | `_labelCache` | `PresentationLabelCache` |
| `+0x20` | `_unitManager` | `UnitManager` |
| `+0x28` | `_presentationComponentBuffers` | `PresentationComponentBuffers` |
| `+0x30` | `_trackedEntities` | `NativeEntityIdSet` |
| `+0x38` | `_currentPresentationLabels` | `ComponentBuffer<CachedLabelSet<PresentationLabelType>>` |
| `+0x40` | `_previousPresentationLabels` | `ComponentBuffer<CachedLabelSet<PresentationLabelType>>` |
| `+0x48` | `_accumulatedSignals` | `List<AddPresentationLabelSignal>` |
| `+0x50` | `_changingIds` | `List<uint>` |
| `+0x58` | `_pendingIds` | `List<uint>` |

---

## 3. Flux d'exécution

### 3.1 Constructeur — `0x183C39DA0`

```text
PresentationLabelsSystem(deps):
    _simulation = deps.Simulation
    _labelCache = deps.PresentationLabelCache
    _unitManager = deps.UnitManager
    _presentationComponentBuffers = deps.PresentationComponentBuffers
    _trackedEntities = new NativeEntityIdSet(...)
    _currentPresentationLabels  = new ComponentBuffer<CachedLabelSet<PresentationLabelType>>(...)
    _previousPresentationLabels = new ComponentBuffer<CachedLabelSet<PresentationLabelType>>(...)
    _simulation.FrameUpdatedEvent += OnSimFrameUpdated
    _unitManager.UnitsInitialized += OnUnitsInitialized
    _unitManager.UnitsReleased    += OnUnitsReleased
    subscribe AddPresentationLabelSignal -> OnAddPresentationLabel
```

### 3.2 `OnSimFrameUpdated`

```text
OnSimFrameUpdated(sender, ev):
    // 1. snapshot des labels courants -> précédents
    pour chaque entité suivie:
        _previousPresentationLabels[id] = _currentPresentationLabels[id]

    // 2. appliquer les signaux accumulés
    pour chaque signal de _accumulatedSignals:
        _labelCache.Add(signal.EntityId, signal.Label)

    // 3. recalculer les labels par entité
    pour chaque entité:
        _currentPresentationLabels[id] = _labelCache[entityId]

    // 4. détecter les changements
    si current != previous:
        _changingIds.Add(id)
        _labelCache.NotifyChanged(id)      // déclenche les abonnés

    _accumulatedSignals.Clear()
```

**Preuves** : `ComponentBuffer<CachedLabelSet<PresentationLabelType>>`,
`AddPresentationLabelSignal`, `PresentationLabelCache`.

### 3.3 `ClearVolatile`

Vide `_accumulatedSignals`, `_changingIds`, `_pendingIds` (labels volatils d'une
frame).

### 3.4 `Reset` — `0x183C3BF10`

Vide les buffers et `_labelCache`, remet `_trackedEntities` à zéro.

---

## 4. Dépendances

`Simulation`, `UnitManager`, `PresentationLabelCache`,
`PresentationComponentBuffers`, `AddPresentationLabelSignal`.

---

## 5. Points d'entrée

| Objectif | Point |
|---|---|
| ajouter un label | `PostSignal(new AddPresentationLabelSignal { ... })` |
| lire les labels | `PresentationLabelCache[entityId]` |
| réagir à un changement | s'abonner au cache (`NotifyChanged`) |
| purger | `ClearVolatile` ou `Reset` |

---

## 6. Contraintes

- **Deux buffers** (courant/précédent) : la comparaison est la seule source de
  l'événement « label changé ».
- **Signaux accumulés** : un signal arrivé après `OnSimFrameUpdated` est traité
  à la frame suivante.
- **Ordre** : ce système doit tourner **avant** ses consommateurs (il est 30e
  dans `InitSystems`, après `UnitFadeSystem`, `HealthSystem`… qui consomment le
  cache de la frame précédente).

---

## 7. Exemples techniques

```csharp
signalRouter.PostSignal(new AddPresentationLabelSignal {
    EntityId = unit.EntityId,
    Label = new IntKey<PresentationLabel>(42),
});
```

---

## 8. Recettes

**Observer** : appliquer un label (ex. « brûle ») → le cache change et les
consommateurs réagissent à la frame suivante.

**Reproduire** : snapshot, accumulation, recalcul, diff.

---

## 9. Preuves et état

| Affirmation | Niveau | Preuve |
|---|---|---|
| deux buffers courant/précédent | prouvé | champs `+0x38/+0x40` |
| signaux accumulés | prouvé | `_accumulatedSignals` |
| conversion et application des labels | prouvé | `MapToPresentation` (`0x183C3AC61`) + `AddToSet` (`0x183C3AE67`) |
| ordre relatif aux consommateurs | prouvé | ordre `InitSystems` |

**État** : complet.