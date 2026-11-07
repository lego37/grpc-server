# 07 — `ActivationSystem`

**Identité** : `Uncapped.Systems.ActivationSystem`, `RGame`,
`DiffableCs/RGame/Uncapped/Systems/ActivationSystem.cs`.
**Niveau** : **prouvé**.

**Interfaces** : `IGameplaySystem` (seul).

**Adresses** : constructeur `0x183C11B40`, `Reset` `0x183C124A0`,
`Sim_FrameUpdatedEvent` `0x183C124F0`,
`UnitManager_UnitsInitialized` `0x183C11F90`,
`UnitManager_UnitsReleased` `0x183C122E0`,
`SetInitialAnimation` `0x183C11ED0`,
`GatherProgressBarData` `0x183C12980`.

**État** : **complet**.

---

## 1. Rôle et frontière

Il affiche les **barres d'activation** (temps de chargement/déploiement) des
unités et déclenche l'**animation initiale** correspondant à l'état de l'unité
(activation/désactivation).

Il **possède** : `_activationBarBuffer` (`SparseDataSet<ActivationBarData>`),
les `RenderData`, le pass HDRP.
Il **ne possède pas** : l'état simulé (`EntityState`), l'animation elle-même
(`EventOwnerAnimationComponent`).

---

## 2. Cartographie

| Offset | Champ | Type |
|---:|---|---|
| `+0x10` | `_progressBarConfig` | `GlobalProgressBarConfig` |
| `+0x38` | `_progressBarCustomPass` | `ProgressBarCustomPass` |
| `+0x40` | `_progressBarCount` | `int` |
| `+0x48` | `_progressBarRenderData` | `ProgressBarCustomPass.RenderData[]` |
| `+0x50` | `_activationBarBuffer` | `SparseDataSet<ActivationBarData>` |

`ActivationBarData` (struct `[IsReadOnly]`) :

```csharp
public struct ActivationBarData
{
    public float3 Offset;    // +0x00
    public float2 HalfSize;  // +0x0C
    public ActivationBarData(ActivationComponent activationComponent);
}
```

---

## 3. Flux d'exécution

### 3.1 Constructeur — `0x183C11B40`

```text
ActivationSystem(deps):
    _progressBarConfig     = deps.GlobalConfig.ProgressBarConfig
    _progressBarCustomPass = ProgressBarCustomPass.ActivationProgressBarPass   // 0x183E9BAC0
    _activationBarBuffer   = new SparseDataSet<ActivationBarData>(new EntityIdSet(...))
    _simulation.FrameUpdatedEvent     += Sim_FrameUpdatedEvent
    _unitManager.UnitsInitialized     += UnitManager_UnitsInitialized
    _unitManager.UnitsReleased        += UnitManager_UnitsReleased
```

### 3.2 `UnitManager_UnitsInitialized` — `0x183C11F90`

```text
pour chaque unité initialisée:
    état = simulation.EntityStates[entityId]        // IReadOnlySparseDataSet_Common<EntityState>
    SetInitialAnimation(unit)                        // 0x183C11ED0
    si l'unité a un ActivationComponent:
        data = new ActivationBarData(activationComponent)  // HalfSize/Offset
        _activationBarBuffer.Add(entityId, data)
```

`SetInitialAnimation` (`0x183C11ED0`) parcourt les
`IEventOwnerAnimationComponent` de l'unité et appelle
`TriggerAnimationsForState(EntityState)` (`0x183C01A00`).

### 3.3 `Sim_FrameUpdatedEvent` — `0x183C124F0`

```text
pour chaque entrée de _activationBarBuffer:
    progression = frame.ActivationProgress[entityId]  // IReadOnlyNativeSparseDataSet<float>
    position    = frame.Positions[entityId]           // IReadOnlySparseDataSet_Common<Vector3>
    render[i]   = { position + Offset, HalfSize, progress }
_progressBarCustomPass.SetData(render, count);
```

**Preuves** : `IReadOnlyNativeSparseDataSet<float>`,
`IReadOnlySparseDataSet_Common<Vector3>`, `SetData` (`0x183CCB2F0`).

### 3.4 `Reset` — `0x183C124A0`

Vide `_activationBarBuffer` et remet `_progressBarCount = 0`.

---

## 4. Dépendances

`Simulation` (`EntityState`, progression), `UnitManager`, `GlobalProgressBarConfig`,
`ProgressBarCustomPass`, `IEventOwnerAnimationComponent`.

---

## 5. Points d'entrée

| Objectif | Point |
|---|---|
| changer l'animation initiale | `SetInitialAnimation` → `TriggerAnimationsForState` |
| changer la géométrie de la barre | `ActivationBarData` (`HalfSize`, `Offset`) |
| changer le rendu | `ProgressBarCustomPass.ActivationProgressBarPass` |
| désactiver | vider `_activationBarBuffer` (aucun flag dédié) |

---

## 6. Contraintes

- **HDRP** : pass dédié, comme `SpawnWorkerSystem`.
- **Unicité** : une entité = une barre ; `Add` sur un id existant écrase.
- **Animation** : si l'unité n'a pas d'`EventOwnerAnimationComponent`,
  `SetInitialAnimation` ne fait rien.

---

## 7. Exemples techniques

```csharp
var data = new ActivationBarData(activationComponent);
activationBarBuffer.Add(entityId, data);
// rendu : position + data.Offset, taille data.HalfSize
```

---

## 8. Recettes

**Observer** : activer une unité (déploiement) ; la barre se remplit et
l'animation d'activation part.

**Reproduire** : voir §3.2/§3.3.

---

## 9. Preuves et état

| Affirmation | Niveau | Preuve |
|---|---|---|
| animation initiale par état | prouvé | `0x183C11ED0` → `0x183C01A00` |
| pass d'activation | prouvé | `0x183E9BAC0` |
| structure `ActivationBarData` | prouvé | `DiffableCs` |

**État** : complet.