# 06 — Recettes

**Rôle** : recettes reproductibles pour recréer, observer ou patcher la pile.
Chaque recette indique ce qui est **prouvé** et ce qui est **reconstruction**.

---

## 1. Reconstruire le conteneur `RGameInstance`

```csharp
public class GameInstance
{
    Simulation Simulation; ServiceManager ServerManager; UnitManager UnitManager;
    List<IGameplaySystem> _gameplaySystems = new();
    IJobUpdate[] _jobUpdateSteps; int _maxJobSteps;
    IUpdateGameSystem[] _updateSystems;
    ILateUpdateGameSystem[] _lateUpdateSystems;
    PresentationTime _presentationTime = new();

    public void Init(UnitManager um, Simulation sim, ServiceManager sm)
    {
        UnitManager = um; Simulation = sim; ServerManager = sm;
        _simFrames = sim.SimFrames;
    }

    public void InitSystems(IGameDependenciesProvider deps)
    {
        // 31 constructions, dans l'ordre de 02_contrat_et_ordre.md
        Add(new DirectionalSectorSystem(deps));
        Add(new RepresentativeSystem(deps));
        Add(new MapSystem(deps));
        // ...
        Add(new FrameRateLimiterSystem(deps));

        _jobUpdateSteps = _gameplaySystems.OfType<IJobUpdate>()
                                          .OrderBy(x => x.MaxSteps).ToArray();
        _maxJobSteps    = _gameplaySystems.OfType<IJobUpdate>()
                                          .Select(x => x.MaxSteps).DefaultIfEmpty(0).Max();
        _updateSystems     = _gameplaySystems.OfType<IUpdateGameSystem>().ToArray();
        _lateUpdateSystems = _gameplaySystems.OfType<ILateUpdateGameSystem>().ToArray();
    }

    void Add(IGameplaySystem s) => _gameplaySystems.Add(s);
}
```

---

## 2. Reconstruire la boucle

```csharp
public void ProcessUpdate(float deltaTime)
{
    var t = _presentationTime;
    t.DeltaUnmodified = deltaTime;
    t.Delta           = deltaTime * t.TimeScale;
    t.NowUnmodified  += deltaTime;
    t.Now            += t.Delta;

    ServerManager.GameServer.ProcessUpdate();
    ServerManager.FrontServer.ProcessUpdate();
    Simulation.PresentAvailableSimFrame();

    for (int step = 0; step < _maxJobSteps; step++)
    {
        for (int i = 0; i < _jobUpdateSteps.Length; i++)
            _jobUpdateSteps[i].UpdateSteps(step, _maxJobSteps - 1);
        JobHandle.ScheduleBatchedJobs();
    }

    for (int i = 0; i < _updateSystems.Length; i++)
        _updateSystems[i].Update();
}

public void ProcessLateUpdate()
{
    _selectionCircleSystem?.UpdateSelectionAndPreviewCircleVisuals();
    for (int i = 0; i < _lateUpdateSystems.Length; i++)
        _lateUpdateSystems[i].LateUpdate();
}
```

---

## 3. Gabarit d'un système

```csharp
public sealed class MySystem : IGameplaySystem
{
    readonly Simulation _sim;
    readonly SignalRouter _router;
    readonly UnitManager _units;

    public MySystem(IGameDependenciesProvider deps)
    {
        _sim    = deps.Simulation;
        _router = deps.SignalRouter;
        _units  = deps.UnitManager;

        _sim.FrameUpdatedEvent += OnFrame;
        _units.UnitsInitialized += OnUnitAdded;
        _units.UnitsReleased    += OnUnitRemoved;
        _router.Subscribe<MySignal>(OnSignal);
    }

    void OnFrame(object s, FrameUpdatedEventArgs e) { /* lire e.Frame */ }
    void OnUnitAdded(object s, UnitEventArgs e) { /* enregistrer */ }
    void OnUnitRemoved(object s, UnitEventArgs e) { /* retirer */ }
    void OnSignal(MySignal sig) { /* ... */ }

    public void Reset(ResetMode mode)
    {
        // vider les caches ; ne pas libérer le natif si réutilisé
    }
}
```

---

## 4. Reproduire `MapSystem` + `FundSystem`

```csharp
// 1. première frame : construire les buffers
void InitializeBaseFundBuffers()
{
    _hqFundBuffer.Clear();
    foreach (var hq in mapFrame.HQs)
        _hqFundBuffer[hq.EntityId] = hq.Fund;

    _expansionFundBuffer.Clear();
    foreach (var exp in mapFrame.Expansions)
        _expansionFundBuffer[exp.EntityId] = exp.Fund;   // trié par (armyId, order)
}

// 2. requête
public bool TryGetMapBaseFund(FrameUpdatedEventArgs args, uint entityId,
                              uint expansionOrder, out MapBaseFund fund)
{
    if (expansionOrder == 0) return _hqFundBuffer.TryGet(entityId, out fund);
    return _expansionFundBuffer.TryGet(entityId, expansionOrder, out fund);
}

// 3. consommation
float total = ores.Sum(o => o.Amount);
if (map.TryGetMapBaseFund(args, hqId, 0, out var f)) total += f.Amount;
unit.SetRemainingResources(total);
```

---

## 5. Reproduire l'interpolation

```csharp
// par frame de simulation
_fromPositions = _toPositions;
_toPositions   = frame.Positions;

// par frame de rendu
float t = (presentationTime.Now - frameStartTime) / simStepSeconds;
new InterpolatePositionJob {
    From = _fromPositions, To = _toPositions,
    Interpolated = _interpolated, PercentageOfTimeBetweenFrames = t,
}.Schedule(_interpolated.Length, 64, default);

new WriteToTransformsJob { Positions = _interpolated, Rotations = _interpolatedRot }
    .Schedule(_transformAccessArray);
```

---

## 6. Reproduire une barre HUD

```csharp
var data = new ProgressBarCustomPass.RenderData {
    Position = worldPos + offset,
    Color    = armyColor,
    Progress = progress,
};
pass.SetData(buffer, count);      // une fois par frame
```

Les quatre passes existantes : `ActivationProgressBarPass`,
`HealthbarBarPass`, `TechProgressBarPass`, `SpawnWorkerProgressBarPass`.

---

## 7. Observer l'ordre réel

```csharp
[HarmonyPatch(typeof(RGameInstance), nameof(RGameInstance.ProcessUpdate))]
static class Patch
{
    static void Prefix() => Log.Info("--- ProcessUpdate ---");
}

[HarmonyPatch(typeof(MySystem), nameof(MySystem.Update))]
static class PatchMy { static void Prefix() => Log.Info("MySystem.Update"); }
```

Attendu : l'ordre des logs suit `_updateSystems` (ordre d'insertion).

---

## 8. Désactiver un système

| Système | Patch minimal |
|---|---|
| `FundSystem` | `Harmony` prefix sur `Sim_FrameUpdatedEvent` avec `return false` |
| `RangePreviewSystem` | `GlobalConfig.RangePreviewSystemSettings.FullScreenDecalCompute = null` |
| `FrameRateLimiterSystem` | `Application.targetFrameRate = -1` |
| `DynamicResolutionSystem` | `DynamicResolutionHandler.SetActive(false)` |
| `LightSystem` | ne pas émettre `ValidatedLightSignal` |

---

## 9. Rejouer un reset de partie

```csharp
gameInstance.ResetSystems(ResetMode.HardReset);
// -> 31 Reset + UnitManager.Reset()
```

**Piège connu** : `BalanceOfPowerSystem.Reset` est vide ; réinstancier le
système (ou patcher) pour réarmer les alertes.

---

## 10. Vérifications

| Étape | Attendu |
|---|---|
| 31 constructions | 31 `Add` |
| `_maxJobSteps` | `max(MaxSteps)` = 3 (secteurs) |
| `_updateSystems` | 6 (dont `LargeGroupAudioSystem`) |
| `_lateUpdateSystems` | 7 (dont `LargeGroupAudioSystem`) |
| `ProcessUpdate` | temps → services → frame → jobs → Update |
| `ResetSystems` | 31 Reset puis `UnitManager.Reset` |

---

## 11. Voir aussi

- [`02_contrat_et_ordre.md`](02_contrat_et_ordre.md)
- [`08_verifications.md`](08_verifications.md)
- [`../vfx/13_recettes.md`](../vfx/13_recettes.md)