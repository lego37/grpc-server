# annexes/shaders_et_kernels — compute shaders extraits des bundles

**Rôle** : documenter l'**interface GPU** du Fog of War, de la minimap et du
volumétrique, extraite directement des Addressables (`UnityPy`).

**État** : **complet** pour l'interface (kernels, cbuffers, bindings).
**Limite** : le **corps HLSL** n'est pas récupérable (le build stocke du
bytecode DXBC compilé ; AssetRipper gratuit exporte un shader factice
`DummyShaderTextExporter` — voir `work/unity/ASSETRIPPER_SHADERS_FR.md`).
Le bytecode DXBC est toutefois conservé dans `_fog_shaders.json`.

---

## 1. Méthode

```powershell
python -u _fog_shaders.py            # -> _fog_shaders.json + _fog_shaders.md
python -u _fog_shader_cbuffers.py    # -> _fog_shader_cbuffers.md
```

`_fog_shaders.py` scanne les **133 bundles**
`Battle Aces_Data/StreamingAssets/aa/StandaloneWindows64/*.bundle`, filtre les
objets `ComputeShader` et extrait leur typetree (`kernels`, `uniqueVariants`,
`inBuffers`, `outBuffers`, `textures`, `cbs`, `code`).

Compute shaders trouvés :

| Shader | Bundle |
|---|---|
| `FogOfWarVisibility` | `8e675ab2882c5c16dacec2b050003038.bundle` |
| `FogOfWarUpSample` | `02a7d92d9ef21491e144008933963c5c.bundle` |
| `MinimapCompute` | `2fa2b6e70fed51f3d26c422052c7443a.bundle` |
| `VolumetricFogOfWarRayMarching` | `02a7d92d9ef21491e144008933963c5c.bundle` |
| `VolumetricWarFogSim` | `02a7d92d9ef21491e144008933963c5c.bundle` |

---

## 2. Kernels et bindings

| Shader | Kernel | CBuffer | Buffers / textures liés |
|---|---|---|---|
| `FogOfWarUpSample` | `BilateralUpSampleColor` | `$Globals`, `ShaderVariablesGlobal` | `tex:_CameraDepthTexture` ; `tex:_LowResolutionTexture` ; `out:_OutputUpscaledTexture` |
| `FogOfWarUpSample` | `RayMarchingCheckerBoardFullResUpSample` | `$Globals`, `ShaderVariablesGlobal` | idem |
| `FogOfWarUpSample` | `RayMarchingCheckerBoardHalfResUpSample` | `$Globals` | idem |
| `FogOfWarUpSample` | `RayMarchingCheckerBoardBlur4` | `$Globals`, `ShaderVariablesGlobal` | idem |
| `FogOfWarUpSample` | `RayMarchingCheckerBoardBlur8` | `$Globals`, `ShaderVariablesGlobal` | idem |
| `FogOfWarVisibility` | `CSMain` | `$Globals` | `in:_UnitVisionRangeBuffer` ; `out:_Mask` (2D) |
| `MinimapCompute` | `CSMain` | `$Globals` | `in:_UnitFootprintBuffer` ; `out:_MinimapLayerResult` |
| `VolumetricFogOfWarRayMarching` | `FogOfWarRayMarching` | `$Globals`, `ShaderVariablesGlobal`, `ShaderVariablesXR`, `ShaderVariablesPhysicallyBasedSky` | `tex:_CameraDepthTexture`, `_ExposureTexture`, `_CookieAtlas`, `_ShadowmapCascadeAtlas`, `_VolumeTexture`, `_AlbedoGradient`, `_Base_Texture`, `_Detail1Texture`, `_Flow_Texture` ; `in:g_vLightListCluster`, `g_vLayeredOffsetsBuffer`, `g_logBaseBuffer`, `_DirectionalLightDatas`, `_LightDatas`, `_HDShadowDatas`, `_HDDirectionalShadowData` ; `out:_TransmitUAV` |
| `VolumetricFogOfWarRayMarching` | `RayMarchingHalfRes` | idem | idem |
| `VolumetricFogOfWarRayMarching` | `RayMarchingCheckerBoardFull` | idem | idem |
| `VolumetricFogOfWarRayMarching` | `RayMarchingCheckerBoardFullUpSample` | idem | idem |
| `VolumetricFogOfWarRayMarching` | `RayMarchingCheckerBoardHalf` | idem | idem |
| `VolumetricFogOfWarRayMarching` | `RayMarchingCheckerBoardHalfUpSample` | idem | idem |
| `VolumetricWarFogSim` | `InitDen` | `$Globals` | `tex:_SRVInitDenTex` ; `out:_UAVSimDen`, `_UAVSimDen2`, `_UAVRenderDen` |
| `VolumetricWarFogSim` | `AdvectDen` | `$Globals` | `tex:_SRVSimDen`, `_SRVLBMRhoU` ; `out:_UAVSimDen`, `_UAVRenderDen` |
| `VolumetricWarFogSim` | `InitLBM` | `$Globals` | `tex:_SRVSDFData` ; `out:_UAVSimDen`, `_UAVSimDen2`, `_UAVLBMFlag`, `_UAVLBMRhoU`, `_UAVLBMRhoU2`, `_UAVLBMPixy`, `_UAVLBMPixy2` |
| `VolumetricWarFogSim` | `InitRminBuffer` | `$Globals` | `out:_UAVRmin`, `_UAVEnemyRmin` |
| `VolumetricWarFogSim` | `SimLBMD3Q19` | `$Globals` | `tex:_SRVLBMFlag`, `_SRVForce`, `_SRVLBMRhoU`, `_SRVLBMPixy` ; `out:_UAVLBMRhoU`, `_UAVLBMPixy` |
| `VolumetricWarFogSim` | `SimLBMD3Q27` | `$Globals` | idem |
| `VolumetricWarFogSim` | `UpdateForceAndConfine` | `$Globals` | `tex:_SRVSimDen`, `_SRVLBMFlag` ; `in:_SRVFriendlyUnitsDataBuffer`, `_SRVEnemyUnitsDataBuffer` ; `out:_UAVForce`, `_UAVRmin`, `_UAVEnemyRmin` |
| `VolumetricWarFogSim` | `UpdateRminS` | `$Globals` | `in:_SRVFriendlyUnitsDataBuffer` ; `out:_UAVRmin` |
| `VolumetricWarFogSim` | `UpdateEnemyRminS` | `$Globals` | `in:_SRVEnemyUnitsDataBuffer` ; `out:_UAVEnemyRmin` |
| `VolumetricWarFogSim` | `UpdateFog` | `$Globals` | `tex:_SRVInitDenTex`, `_SRVLBMFlag` ; `in:_SRVRmin` ; `out:_UAVSimDen` |
| `VolumetricWarFogSim` | `FindSDFMinMax` | `$Globals` | `tex:_SRVSDFData` ; `out:_UAVSDFMinMax` |
| `VolumetricWarFogSim` | `NormalizeSDF` | `$Globals` | `tex:_SRVSDFData` ; `in:_SRVSDFMinMax` ; `out:_UAVNormalizedSDFData` |
| `VolumetricWarFogSim` | `MipGenDen` | `$Globals` | `out:_UAVRenderDen`, `_UAVRenderDenDiv2`, `_UAVRenderDenDiv4` |

> `SimLBMD3Q19` et `SimLBMD3Q27` existent **tous les deux** ; le choix est piloté
> par `VolumetricFogOfWarParameters.UseD3Q19`.

---

## 3. Constant buffers

| Shader | CBuffer | Champ | Type | Offset | Taille |
|---|---|---|---|---:|---|
| `FogOfWarUpSample` | `$Globals` | `_HalfScreenSize` | 0 | 0 | 1x4 |
| `FogOfWarVisibility` | `$Globals` | `_UnitCount` | 1 | 0 | 1x1 |
| `FogOfWarVisibility` | `$Globals` | `_TextureSize` | 0 | 4 | 1x2 |
| `MinimapCompute` | `$Globals` | `_UnitCount` | 1 | 0 | 1x1 |
| `VolumetricFogOfWarRayMarching` | `$Globals` | `_RenderSizes` | 0 | 0 | 1x4 |
| `VolumetricFogOfWarRayMarching` | `$Globals` | `_SimSizes` | 0 | 16 | 1x4 |
| `VolumetricFogOfWarRayMarching` | `$Globals` | `_ScatteringIntensity` | 0 | 32 | 1x1 |
| `VolumetricFogOfWarRayMarching` | `$Globals` | `_StepSizeMultiplier` | 0 | 36 | 1x1 |
| `VolumetricFogOfWarRayMarching` | `$Globals` | `_StepCountLimit` | 5 | 40 | 1x1 |
| `VolumetricFogOfWarRayMarching` | `$Globals` | `_AlignedSimSizes` | 0 | 48 | 1x4 |
| `VolumetricFogOfWarRayMarching` | `$Globals` | `_WorlToVolumeMatrix` | 0 | 64 | 4x4 |
| `VolumetricFogOfWarRayMarching` | `$Globals` | `_VolumeToWorldMatrix` | 0 | 128 | 4x4 |
| `VolumetricFogOfWarRayMarching` | `$Globals` | `_SkySH` | 0 | 192 | 1x4 |
| `VolumetricFogOfWarRayMarching` | `$Globals` | `_Global_Alpha` | 0 | 240 | 1x1 |
| `VolumetricFogOfWarRayMarching` | `$Globals` | `_ExtictionScale` | 0 | 244 | 1x1 |
| `VolumetricFogOfWarRayMarching` | `$Globals` | `_BeerScale` | 0 | 248 | 1x1 |
| `VolumetricFogOfWarRayMarching` | `$Globals` | `_PowderScale` | 0 | 252 | 1x1 |
| `VolumetricFogOfWarRayMarching` | `$Globals` | `_BaseLayerVelocity` | 0 | 256 | 1x2 |
| `VolumetricFogOfWarRayMarching` | `$Globals` | `_BaseHeight` | 0 | 264 | 1x1 |
| `VolumetricFogOfWarRayMarching` | `$Globals` | `_BaseHeightOffset` | 0 | 268 | 1x1 |
| `VolumetricFogOfWarRayMarching` | `$Globals` | `_BaseTiling` | 0 | 272 | 1x1 |
| `VolumetricFogOfWarRayMarching` | `$Globals` | `_Detail1_Velocity` | 0 | 276 | 1x3 |
| `VolumetricFogOfWarRayMarching` | `$Globals` | `_Detail1_Mul` | 0 | 288 | 1x1 |
| `VolumetricFogOfWarRayMarching` | `$Globals` | `_Detail1_Scale` | 0 | 292 | 1x1 |
| `VolumetricFogOfWarRayMarching` | `$Globals` | `_FlowStrength` | 0 | 296 | 1x1 |
| `VolumetricFogOfWarRayMarching` | `$Globals` | `_FlowSpeed` | 0 | 300 | 1x1 |
| `VolumetricFogOfWarRayMarching` | `$Globals` | `_Edge_Intensity` | 0 | 308 | 1x1 |
| `VolumetricFogOfWarRayMarching` | `$Globals` | `_LODBlur` | 0 | 312 | 1x1 |
| `VolumetricFogOfWarRayMarching` | `$Globals` | `_BlurRemap` | 0 | 320 | 1x2 |
| `VolumetricFogOfWarRayMarching` | `$Globals` | `_Edge_Color` | 0 | 336 | 1x4 |
| `VolumetricFogOfWarRayMarching` | `$Globals` | `_PhaseG` | 0 | 352 | 1x1 |
| `VolumetricFogOfWarRayMarching` | `$Globals` | `_PixelCount` | 5 | 356 | 1x2 |
| `VolumetricWarFogSim` | `$Globals` | `_SimSizes` | 0 | 16 | 1x4 |
| `VolumetricWarFogSim` | `$Globals` | `_AlignedSimSizes` | 1 | 32 | 1x3 |
| `VolumetricWarFogSim` | `$Globals` | `_SimSizesInv` | 0 | 48 | 1x4 |
| `VolumetricWarFogSim` | `$Globals` | `_SimDenOffset` | 1 | 176 | 1x3 |

---

## 4. Ce qui reste non récupérable

| Élément | Statut | Raison |
|---|---|---|
| corps HLSL des shaders | **non disponible** | build = bytecode DXBC compilé ; export AssetRipper gratuit = `Dummy` (voir `work/unity/ASSETRIPPER_SHADERS_FR.md`) |
| code DXBC | **disponible** | tableau `code` dans `_fog_shaders.json` (en-têtes `DXBC`, `ISGN`, `OSGN`, `SHEX`) |
| décompilation DXBC → HLSL | **non outillée** | pas de décompilateur GPU dans l'environnement |
| graphe Shader Graph d'origine | **non disponible** | un Shader Graph n'existe que compilé dans le build |

**Conséquence** : on peut **réimplémenter l'interface** (kernels, bindings,
cbuffers, tailles, formats) et **brancher un shader équivalent**, mais on ne
peut pas prétendre reproduire à l'identique les maths internes du retail sans
décompilateur DXBC.

---

## 5. Preuves

| Affirmation | Niveau | Preuve |
|---|---|---|
| 5 compute shaders présents dans les bundles | prouvé | `UnityPy` (`_fog_shaders.json`) |
| kernels et bindings | prouvé | `_fog_shaders.md` (typetree) |
| cbuffers (noms/offsets) | prouvé | `_fog_shader_cbuffers.md` |
| code compilé DXBC | prouvé | en-têtes `DXBC` dans `code` |

---

## 6. Voir aussi

- [`../10_visibility_compute.md`](../10_visibility_compute.md)
- [`../12_volumetrique.md`](../12_volumetrique.md)
- [`../13_minimap.md`](../13_minimap.md)
- [`../05_contraintes.md`](../05_contraintes.md)