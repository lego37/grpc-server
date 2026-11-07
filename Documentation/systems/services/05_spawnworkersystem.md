# 05 — `SpawnWorkerSystem`

**Identité** : `Uncapped.Systems.SpawnWorkerSystem`, `RGame`,
`DiffableCs/RGame/Uncapped/Systems/SpawnWorkerSystem.cs`.
**Niveau** : **prouvé**.

**Interfaces** : `IGameplaySystem` (seul).

**Adresses** : constructeur `0x183C4B8E0`, `Reset` `0x183C4BC10`,
`Sim_FrameUpdatedEvent` `0x183C4BEA0`, `OnLocalArmyChanged` `0x183C4BD40`,
`UnitManager_UnitsReleased` `0x183C4BDB0`.

**État** : **complet**.

---

## 1. Rôle et frontière

Il dessine les **barres de progression de production d'ouvriers** (files
d'attente des bâtiments de ressources) via un `ProgressBarCustomPass` HDRP, en
un seul draw call instancié.

Il **possède** : `_progressBarPositionBuffer`, `_progressBarColorBuffer`,
`_progressBarRenderData`, le lien avec `ProgressBarCustomPass` et
`GlobalProgressBarConfig`.
Il **ne possède pas** : la simulation de production, l'icône/le texte.

---

## 2. Cartographie

| Offset | Champ | Type | Rôle |
|---:|---|---|---|
| `+0x10` | `_progressBarPositionBuffer` | `ComponentArrayBuffer<Vector3>` | positions monde |
| `+0x18` | `_progressBarColorBuffer` | `ComponentBuffer<float4>` | couleurs |
| `+0x20` | `_mapSystem` | `MapSystem` | perspective |
| `+0x28` | `_radialProgressBarPass` | `ProgressBarCustomPass` | pass HDRP |
| `+0x30` | `_progressBarConfig` | `GlobalProgressBarConfig` | tailles, offsets |
| `+0x58` | `_armyColorsManager` | `ArmyColorsManager` | couleur d'armée |
| `+0x60` | `_progressBarCount` | `int` | nombre de barres |
| `+0x68` | `_progressBarRenderData` | `ProgressBarCustomPass.RenderData[]` | données GPU |

---

## 3. Flux d'exécution

### 3.1 Constructeur — `0x183C4B8E0`

```text
SpawnWorkerSystem(deps):
    _mapSystem             = deps.MapSystem
    _radialProgressBarPass = ProgressBarCustomPass.SpawnWorkerProgressBarPass
    _armyColorsManager     = deps.ArmyColorsManager
    _progressBarConfig     = deps.GlobalConfig.ProgressBarConfig
    _unitManager.UnitsReleased    += UnitManager_UnitsReleased
    _simulation.FrameUpdatedEvent += Sim_FrameUpdatedEvent
    _signalRouter.Subscribe<LocalArmyChangedSignal>(OnLocalArmyChanged)
```

### 3.2 Par frame — `0x183C4BEA0`

```text
Sim_FrameUpdatedEvent(sender, args):
    buildings = frame.ResourceBuildings      // IReadOnlyComponentBuffer<ResourceBuildingData>
    units     = _unitManager.Units           // IReadOnlyUnitSet
    bars      = baseFund.SpawnWorkerProgressBars // IReadOnlyCollection<SpawnWorkerProgressBarComponent>

    _progressBarCount = 0
    pour chaque bâtiment de ressources:
        si !building.IsBuilt: continue
        armyId      = ...
        expansion   = building.ExpansionOrder
        si !_mapSystem.TryGetMapBaseFund(args, entityId, expansion, out var baseFund): continue
        pour chaque bar de baseFund.SpawnWorkerProgressBars:
            pos = building.WorkerSpawnLocations(index)   // Vec3? (flatbuffer)
            pos = Map.ToUnityVector(pos, perspective)
            pos += bar.ProgressBarOffset
            couleur = ArmyColorsManager.GetHealthbarColor(armyId)
            progress = (compteurs/minuteries de ResourceBuildingData)
            _progressBarRenderData[i++] = new RenderData { position = pos, color = couleur, progress = progress }
    _radialProgressBarPass.SetData(_progressBarRenderData, _progressBarCount);   // 0x183CCB2F0
```

Champs de `ResourceBuildingData` utilisés : `IsBuilt`, `ExpansionOrder`,
`ActiveWorkerCount`, `MaximumWorkerCount`, `MaxWorkersTotalMiningTime`,
`MaxWorkersTotalMiningTimeLeft`, `WorkerSpawnLocations(int)`.

`SpawnWorkerProgressBarComponent` ne porte que `ProgressBarOffset`
(`Vector3`).

**Preuves** : `ProgressBarCustomPass.get_SpawnWorkerProgressBarPass`
(`0x183E9B9F0`), `Map.ToUnityVector` (`0x183E5A520`),
`WorkerSpawnLocations` (`0x183A09D90`), `GetHealthbarColor` (`0x183E58390`),
`SetData` (`0x183CCB2F0`), `SetMaxSize` (`0x183CCB230`).

### 3.3 Messages

Deux messages de diagnostic sont présents :

```text
"Discrepancy between progress bar length: {0} and sim progress count: {1}"   // LogError
```

→ le nombre de barres GPU doit correspondre au nombre de productions simulées ;
sinon `Debug.LogError`.

### 3.4 Reset et signaux

| Déclencheur | Effet |
|---|---|
| `LocalArmyChangedSignal` | recalcule les couleurs |
| `UnitsReleased` | retire les barres des bâtiments détruits |
| `Reset` | vide positions/couleurs et remet `_progressBarCount = 0` |

---

## 4. Dépendances

`MapSystem` (perspective), `ArmyColorsManager` (couleurs),
`ProgressBarCustomPass` (HDRP), `GlobalProgressBarConfig`, `Simulation`.

---

## 5. Points d'entrée

| Objectif | Point |
|---|---|
| changer l'apparence | `GlobalProgressBarConfig` |
| changer la couleur | `ArmyColorsManager.GetHealthbarColor` |
| changer la position | `Map.ToUnityVector` + `WorkerSpawnLocations` |
| ajouter un type de barre | `ProgressBarCustomPass` (pass dédié) |

---

## 6. Contraintes

- **HDRP** : dépend d'un `CustomPass` injecté dans le pipeline ; sans HDRP, rien
  ne s'affiche.
- **Cohérence** : une différence entre le nombre de barres et le nombre de
  productions provoque une erreur, pas un ajustement automatique.
- **Perspective** : les positions passent par `GetMapPerspective` ; sinon miroir.

---

## 7. Exemples techniques

```csharp
var data = new ProgressBarCustomPass.RenderData {
    Position = worldPos,
    Color    = armyColor,
    Progress = 0.42f,
};
pass.SetData(array, count);
```

---

## 8. Recettes

**Observer** : lancer une production d'ouvrier ; la barre apparaît au-dessus du
bâtiment. Couper la simulation (`SetTimeScale(0)`) fige la barre.

**Reproduire** : 1) lire les bâtiments de `ResourceBuildingData` ; 2) convertir
la position ; 3) remplir `RenderData` ; 4) `SetData`.

---

## 9. Preuves et état

| Affirmation | Niveau | Preuve |
|---|---|---|
| pass HDRP dédié | prouvé | `0x183E9B9F0` |
| positions via `ToUnityVector` | prouvé | `0x183E5A520` |
| message de discrépance | prouvé | chaîne dans `0x183C4BEA0` |
| valeurs de `RenderData` | runtime (buffers de frame) | structure prouvée (`ProgressBarCustomPass.RenderData`) ; valeurs non constantes |

**État** : complet.