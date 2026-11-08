# 12 — Brouillard volumétrique (plugin LQT)

**Rôle** : décrire le plugin `LQT.VolumetricWarFogRuntime` (Tencent
`com.tencent.lqt.volumetric-war-fog`) : simulation Lattice-Boltzmann, ray
marching et intégration HDRP.

---

## 1. `VolumetricFogOfWar` (composant)

`MonoBehaviour`, `[DisallowMultipleComponent]`, `[ExecuteInEditMode]`.

| Offset | Champ | Type |
|---:|---|---|
| `0x20` | `Parameters` | `VolumetricFogOfWarParameters` |
| `0x28` | `ParametersPresetHigh` | `VolumetricFogOfWarParameters` |
| `0x30` | `ParametersPresetLow` | `VolumetricFogOfWarParameters` |
| `0x38` | `_renderer` | `VolumetricWarFogRenderer` |
| `0x40` | `_simulation` | `VolumetricWarFogSimulation` |
| `0x48` | `_raymCustomVolume` | `CustomPassVolume` |
| `0x50` | `_raymCustomPass` | `VolumetricFogOfWarCustomPass` |
| `0x58` | `_enableDebugMaterial` | bool |
| `0x5C` | `FriendlyUnitCount` | int |
| `0x60` | `FriendlyUnitData` | `FriendlyUnitFogData[]` |
| `0x68` | `EnemyUnitCount` | int |
| `0x70` | `EnemyUnitData` | `EnemyUnitFogData[]` |

Constantes : `MaxEnemyFoWUnitCount = 602`, `MaxFriendlyFoWUnitCount = 1204`.

| Méthode | VA | Rôle |
|---|---|---|
| `OnEnable()` | `0x1854A0430` | crée sim/renderer/pass, abonne le pipeline |
| `OnDisable()` | `0x1854A0CB0` | désabonne |
| `LateUpdate()` | `0x1806AF170` | (vide/trampoline) |
| `RunSimulation(ctx)` | `0x1854A0200` | simule + exécute le command buffer |
| `ApplyHighParameters()` | `0x18549FC00` | copie le preset haut |
| `ApplyLowParameters()` | `0x18549FD90` | copie le preset bas |
| `OnValidate()` | `0x1854A0DB0` | validation éditeur |
| `OnDrawGizmosSelected()` | `0x1854A0F60` | gizmos |

### `OnEnable` — `0x1854A0430`

```text
_simulation = new VolumetricWarFogSimulation(this)
_simulation.Init(simShader, MaxFriendlyFoWUnitCount, MaxEnemyFoWUnitCount)  0x18549B0E0
_renderer = new VolumetricWarFogRenderer(this)
_renderer.Init()                                        0x1854951E0
_raymCustomPass = (VolumetricFogOfWarCustomPass)
    _raymCustomVolume.AddPassOfType(typeof(VolumetricFogOfWarCustomPass))   0x184B28810
_raymCustomPass.Init(rayMarchingShader, upSampleShader, mat, _renderer, simData)  0x1854922A0
RenderPipelineManager.beginContextRendering += BeginContextRendering      0x1850C7EA0
```

### `RunSimulation` — `0x1854A0200`

```text
cmd = CommandBufferPool.Get("VolumetricWarFog")          0x184950390
_simulation.DoSimulation(cmd, dt, FriendlyUnitCount, FriendlyUnitData,
                         EnemyUnitCount, EnemyUnitData)   0x18549BD40
ctx.ExecuteCommandBuffer(cmd)                             0x1850CAB80
CommandBufferPool.Release(cmd)                            0x184950470
```

---

## 2. `VolumetricWarFogSimulation`

| Offset | Champ | Type |
|---:|---|---|
| `0x10` | `_fogOfWar` | `VolumetricFogOfWar` |
| `0x18` | `_simShader` | `ComputeShader` |
| `0x20`–`0x50` | `_krnl*` | int (kernels) |
| `0x58` | `_simData` | `VolumetricFogSimData` |
| `0x60` | `_firstRun` | bool |
| `0x68` | `_friendlyUnitsBuffer` | `ComputeBuffer` |
| `0x70` | `_enemyUnitsBuffer` | `ComputeBuffer` |
| `0x78` | `_iter` | int |

Kernels : `_krnlInitDen`, `_krnlAdvectDen`, `_krnlMipGenDen`, `_krnlInitLBM`,
`_krnlInitRminBuffer`, `_krnlSimLBMD3Q19`, `_krnlSimLBMD3Q27`,
`_krnlUpdateForceAndConfine`, `_krnlUpdateRminS`, `_krnlUpdateEnemyRminS`,
`_krnlUpdateFog`, `_krnlFindSDFMinMax`, `_krnlNormalizeSDF`.

| Méthode | VA |
|---|---|
| `Init(ComputeShader, int maxFriendly, int maxEnemy)` | `0x18549B0E0` |
| `DoSimulation(cmd, dt, friendly, enemy)` | `0x18549BD40` |
| `DeInit()` | `0x18549BCF0` |
| `GetProfileSampler(SimProfileId)` | `0x18549AFD0` |

### `DoSimulation` — `0x18549BD40`

```text
1. SetComputeFloatParam(...) x N            0x1850B5B10
2. SetComputeIntParam(NumUnits/EnemyNumUnits) 0x1850B5B90
3. friendlyUnitsBuffer.SetData / enemyUnitsBuffer.SetData  0x185093FA0
4. Internal_SetComputeBufferParam            0x1850B5F20
5. pour chaque étape de SimProfileId (Init, UpdateForceAndConfine,
   SimLBMD3Q19/D3Q27, UpdateRmin, UpdateEnemyRmin, UpdateFog, AdvectDen,
   MipGenDen) : Internal_DispatchCompute        0x1850B60D0
```

Profiling : `GetProfileSampler(SimProfileId)` (samplers nommés).

**Compute shaders réels** (extraits des bundles) :
- `VolumetricWarFogSim` : kernels `InitDen`, `AdvectDen`, `InitLBM`,
  `InitRminBuffer`, `SimLBMD3Q19`, `SimLBMD3Q27`, `UpdateForceAndConfine`,
  `UpdateRminS`, `UpdateEnemyRminS`, `UpdateFog`, `FindSDFMinMax`,
  `NormalizeSDF`, `MipGenDen` ;
- `VolumetricFogOfWarRayMarching` : kernels `FogOfWarRayMarching`,
  `RayMarchingHalfRes`, `RayMarchingCheckerBoard*` ;
- `FogOfWarUpSample` : kernels `BilateralUpSampleColor`,
  `RayMarchingCheckerBoard*UpSample`, `RayMarchingCheckerBoardBlur4/8`.

Détail (bindings, cbuffers) : [`annexes/shaders_et_kernels.md`](annexes/shaders_et_kernels.md).

---

## 3. `VolumetricWarFogRenderer`

| Offset | Champ | Type |
|---:|---|---|
| `0x10` | `_fogOfWar` | `VolumetricFogOfWar` |
| `0x18` | `_skySH` | `Vector4[]` |
| `0x20` | `_volumetricFogRenderer` | `MeshRenderer` |
| `0x28` | `_root` | `Transform` |

`Init()` (`0x1854951E0`) crée un mesh (flip normal) et un `MeshRenderer` ;
`UpdateComputeShaderParameters`/`UpdateMaterialParameters` poussent les textures
de simulation vers le matériau ; `SetVisible(bool)` (`0x185495CC0`).

---

## 4. `VolumetricFogOfWarCustomPass`

`CustomPass` (HDRP).

| Offset | Champ | Type |
|---:|---|---|
| `0x90` | `_renderer` | `VolumetricWarFogRenderer` |
| `0x98` | `_simData` | `VolumetricFogSimData` |
| `0xA0`–`0xE0` | `_fogTransmitLo`, `_rayMarchingLoTmp`, `_fogTransmitHi`, `_rayMarchingOutput`, `_checkerBoardUpSampleOutput`, `_halfResBlurInput`, `_halfResBlurOutput`, `_halfResUpSampleInput`, `_fullSceenPassInput` | `RTHandle` |
| `0xE8` | `_checkerBoardIdx` | int |
| `0xEC` | `_canUseCheckerBoard` | bool |
| `0x108` | `_rayMarchingShader` | `ComputeShader` |
| `0x110` | `_upSampleShader` | `ComputeShader` |
| `0x118` | `_fullScreenMat` | `Material` |
| `0x120` | `_isActive` | bool |
| `0x121`–`0x125` | `_useComputeShader`, `_halfResRayMarching`, `_checkerBoardRender`, `_gaussianBlur`, `_debugQuarterRes` | bool |
| `0x140` | `_sgParams` | `List<SGParam>` |

| Méthode | VA |
|---|---|
| `Init(rayMarch, upSample, mat, renderer, simData)` | `0x1854922A0` |
| `InitShaderGraphParam()` | `0x185492660` |
| `Execute(CustomPassContext)` | `0x1854915B0` |
| `Setup(ctx, cmd)` | `0x185490B20` |
| `SetupTexture()` | `0x185490EB0` |
| `BilateralUpSample(...)` | `0x185493B30` |
| `Cleanup()` | `0x1854921A0` |
| `GetMaterialParameter(in params)` | `0x1854937A0` |

### `SGParam` / `SGParamType`

`SGParam` : `NameId`@`0x10`, `Name`@`0x18`, `Type`@`0x20`, `T`@`0x28`,
`V`@`0x30`. `SGParamType` : `Texture=0`, `Float=1`, `Vector2=2`, `Vector3=3`,
`Color=4`, `Max=5`.

---

## 5. `VolumetricFogOfWarParameters` (asset)

`ScriptableObject`, `[CreateAssetMenu(fileName = "VolumatricFogOfWarParameters",
menuName = "Scriptable Objects/Volumatric Fog Of War Parameters")]`.

| Offset | Champ | Type | Rôle |
|---:|---|---|---|
| `0x18` | `RayMarchingShader` | ComputeShader | ray marching |
| `0x20` | `UpSampleShader` | ComputeShader | up-sample |
| `0x28` | `RayMarchingFullScreenPassMat` | Material | pass plein écran |
| `0x30` | `RenderSizes` | Vector3 | taille de rendu |
| `0x40` | `Mat` | Material | matériau de fog |
| `0x48` | `ScatteringIntensity` | float | diffusion |
| `0x4C` | `StepSizeMultiplier` | float | pas |
| `0x50` | `StepCountLimit` | uint | étapes max |
| `0x54`–`0x57` | `UseComputeForVolumetricRendering`, `UseGaussianBlur`, `UseHalfResRayMarching`, `UseCheckerBoardRender` | bool | options |
| `0x58` | `DebugQuarterRes` | bool | debug |
| `0x60` | `DebugMaterial` | Material | debug |
| `0x68` | `EnableDebugMaterial` | bool | debug |
| `0x70` | `FogSimShader` | ComputeShader | simulation |
| `0x78` | `SimulationSizes` | Vector3Int | grille 3D |
| `0x88` | `InitDenTex3D` | Texture3D | densité initiale |
| `0x90` | `SDFData3D` | Texture3D | SDF |
| `0x98` | `NumInterator` | int | itérations |
| `0x9C`–`0xC8` | `PushStrength`, `TwistStrength`, `RepelStrength`, `ConfineStrength`, `SurroundingStrength`, `SurroundingDirectionDegree`, `SmokeGradStrength`, `SmoothScale`, `CommonUnitRadius`, `UnitExtendScale`, `EnemyUnitRadius`, `EnemyStrength` | float | forces |
| `0xCC`–`0xD8` | `DomainShrinkOuterX/Z`, `DomainShrinkInnerXHi/Lo` | int | domaine |
| `0xDC` | `UseD3Q19` | bool | LBM |
| `0xDD` | `EnableEnemyForce` | bool | force ennemie |

`ApplyHighParameters`/`ApplyLowParameters` copient un preset dans `Parameters`
(par copie de propriétés).

---

## 6. `VolumetricFogSimData`

| Offset | Champ | Type |
|---:|---|---|
| `0x10` | `_denTex` | `RenderTexture[]` |
| `0x18` | `_forceTex` | `RenderTexture[]` |
| `0x20` | `_lBMRhoUTex` | `RenderTexture[]` |
| `0x28` | `_lBMPixyTex` | `RenderTexture[]` |
| `0x30` | `_lBMFlagTex` | `RenderTexture[]` |
| `0x38` | `_renderTex` | `RenderTexture` |
| `0x40` | `_rminBuffer` | `ComputeBuffer` |
| `0x48` | `_enemyRminBuffer` | `ComputeBuffer` |
| `0x50` | `_sdfMinMaxBuffer` | `ComputeBuffer` |
| `0x58` | `_normalizedSDFTex` | `RenderTexture` |
| `0x60` | `_currenIndex` | int |
| `0x64`/`0x70` | `SimSizes` / `AlignedSimSizes` | `Vector3Int` |

Constante : `MaxRenderDenMipCount = 7`. Méthodes : `CreateTex`
(`0x1854986B0`), `CleanUp` (`0x18549A900`), `Flip` (`0x18549ACD0`),
`GetExpandedSimSizes` (`0x18549ACE0`), et les getters `CurrDen`/`PrevDen`/
`Force`/`RminBuffer`/...

---

## 7. Données d'unités

| Struct | Champs | Rôle |
|---|---|---|
| `FriendlyUnitFogData` | `Position`@`0x0`, `Radius`@`0xC` | source de brouillard |
| `EnemyUnitFogData` | `Position`@`0x0`, `Velocity`@`0xC` | perturbation ennemie |

`[GenerateHLSL(...)]` : structures partagées avec les shaders.

---

## 8. Pipeline résumé

```text
beginContextRendering
  └─ RunSimulation(ctx)
       └─ DoSimulation -> kernels LBM -> RenderTexture 3D (den, force, rho, pixy)
            -> VolumetricFogSimData
  └─ VolumetricFogOfWarCustomPass.Execute
       ├─ ray marching (compute) -> fogTransmitLo/Hi
       ├─ bilateral up-sample -> rayMarchingOutput
       └─ full-screen pass -> caméra
```

---

## 9. Preuves

| Affirmation | Niveau | Preuve |
|---|---|---|
| champs/offsets | prouvé | `_fog_api.txt` |
| `OnEnable` (sim/renderer/pass) | prouvé | `0x1854A0430` |
| `RunSimulation` (command buffer) | prouvé | `0x1854A0200` |
| `DoSimulation` (kernels) | prouvé | `0x18549BD40` |
| `MaxFriendly/Enemy` | prouvé | constantes de classe |
| presets | prouvé | `ApplyHigh/LowParameters` |

**État** : complet.

---

## 10. Voir aussi

- [`services/04_volumetrique.md`](services/04_volumetrique.md)
- [`fonctions/05_volumetrique.md`](fonctions/05_volumetrique.md)
- [`05_contraintes.md`](05_contraintes.md)