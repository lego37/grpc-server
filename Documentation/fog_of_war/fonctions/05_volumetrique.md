# fonctions/05 — Volumétrique

**Rôle** : prouver l'initialisation et la simulation du plugin LQT.
**État** : **complet**.

---

## 1. `VolumetricFogOfWar.OnEnable` — `0x1854A0430`

```text
_simulation = new VolumetricWarFogSimulation(this)          TypeInfo 0x186B186B8
_simulation.Init(simShader, 1204, 602)                      0x18549B0E0
_renderer = new VolumetricWarFogRenderer(this)              TypeInfo 0x186B18428
_renderer.Init()                                            0x1854951E0
_raymCustomPass = (VolumetricFogOfWarCustomPass)
    _raymCustomVolume.AddPassOfType(typeof(VolumetricFogOfWarCustomPass))  0x184B28810
_raymCustomPass.Init(rayMarch, upSample, mat, _renderer, simData)  0x1854922A0
RenderPipelineManager.beginContextRendering += BeginContextRendering  0x1850C7EA0
```

## 2. `RunSimulation` — `0x1854A0200`

```text
cmd = CommandBufferPool.Get("VolumetricWarFog")     0x184950390
_simulation.DoSimulation(cmd, dt, FriendlyUnitCount, FriendlyUnitData,
                         EnemyUnitCount, EnemyUnitData)  0x18549BD40
ctx.ExecuteCommandBuffer(cmd)                       0x1850CAB80
CommandBufferPool.Release(cmd)                      0x184950470
```

## 3. `VolumetricWarFogSimulation.DoSimulation` — `0x18549BD40`

```text
SetComputeFloatParam(...) x N                       0x1850B5B10
SetComputeIntParam(NumUnits/EnemyNumUnits)          0x1850B5B90
friendlyUnitsBuffer.SetData / enemyUnitsBuffer.SetData  0x185093FA0
Internal_SetComputeBufferParam                      0x1850B5F20
pour chaque étape de SimProfileId :
    Internal_DispatchCompute                        0x1850B60D0
```

## 4. Presets

`ApplyHighParameters` (`0x18549FC00`) / `ApplyLowParameters` (`0x18549FD90`)
copient `ParametersPresetHigh`/`ParametersPresetLow` dans `Parameters`.

## 5. Réimplémentation

```csharp
private void OnEnable()
{
    _simulation = new VolumetricWarFogSimulation(this);
    if (!_simulation.Init(Parameters.FogSimShader,
            MaxFriendlyFoWUnitCount, MaxEnemyFoWUnitCount))
    {
        enabled = false;
        return;
    }
    _renderer = new VolumetricWarFogRenderer(this);
    _renderer.Init();
    _raymCustomPass = (VolumetricFogOfWarCustomPass)
        _raymCustomVolume.AddPassOfType(typeof(VolumetricFogOfWarCustomPass));
    _raymCustomPass.Init(Parameters.RayMarchingShader, Parameters.UpSampleShader,
        Parameters.RayMarchingFullScreenPassMat, _renderer, _simulation.SimData);
    RenderPipelineManager.beginContextRendering += BeginContextRendering;
}
```

## 6. Preuves

| Affirmation | Niveau | Preuve |
|---|---|---|
| `OnEnable` | prouvé | `0x1854A0430` |
| `RunSimulation` | prouvé | `0x1854A0200` |
| kernels | prouvé | `0x18549BD40` |
| presets | prouvé | `0x18549FC00` / `0x18549FD90` |

**État** : complet.

---

## 7. Voir aussi

- [`../12_volumetrique.md`](../12_volumetrique.md)
- [`../services/04_volumetrique.md`](../services/04_volumetrique.md)