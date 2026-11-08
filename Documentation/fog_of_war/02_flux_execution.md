# 02 — Flux d'exécution

**Rôle** : ordre d'initialisation et chaîne complète (tracking → masque →
overlay → minimap).

---

## 1. Vue d'ensemble

```text
FogOfWarManager.Init(sim, unitManager, mapManager, signalRouter, buffers)  0x183D9E680
  ├─ si _visibilityComputeShader == null :
  │     Debug.LogError("Visibility compute shader missing on FogOfWarManager")  0x186AB1AD0
  ├─ new VisibilityRendererCompute(_visibilityComputeShader)   TypeInfo 0x186AB1AB8
  ├─ new Blur(_blurMaterial)                                   TypeInfo 0x186AB1F20
  ├─ abonnements :
  │     add_GameCreatedEvent, add_GameCompletedEvent, add_SimulationShutdownEvent
  │     add_UnitsInitialized (0x183C04930), add_UnitsReleased (0x183C04EF0)
  │     LocalArmyChangedSignal, MapLoadedSignal, RefreshFogOfWarModeSignal
  ├─ VariableRegister.get_Instance() -> set_UseOverlayFog / set_UseVolumetricFog
  └─ SetupGraphicsResources(...)

par frame (coroutine ProcessUpdate, 0x183DA0B00) :
  RenderVisibilityMask()                                    0x183DA0BA0
     parcourt _trackedUnits (ComponentBuffer<FoWUnitData>)
     CaptureFriendlyUnitData(position, radius)              0x183D9F5B0
     -> _renderer.QueueUnit(...)
  CompileVisibilityTextures()                               0x183DA1170
     _renderer.FireGpuCompute()                             0x183DA3D10
     _blur.Apply(...)                                       0x183D9E150
  CompileFogOfWarMinimapTexture()                           0x183DA12A0
     Graphics.Blit(..., MinimapFogOfWarTexture, _minimapFogOfWarRenderer)  0x18503A280
```

---

## 2. `FogOfWarManager.Init` — `0x183D9E680`

| Étape | Preuve |
|---|---|
| garde compute shader + `LogError("Visibility compute shader missing on FogOfWarManager")` | `0x186AB1AD0`, `0x18502F710` |
| création du renderer compute | `TypeInfo:VisibilityRendererCompute` (`0x186AB1AB8`) |
| création du blur | `TypeInfo:Blur` (`0x186AB1F20`) |
| abonnements game | `add_GameCreatedEvent` (`0x183E5FA90`), `add_GameCompletedEvent` (`0x183E5FF50`), `add_SimulationShutdownEvent` (`0x183E60230`) |
| abonnements unités | `add_UnitsInitialized` (`0x183C04930`), `add_UnitsReleased` (`0x183C04EF0`) |
| signaux | `Action<LocalArmyChangedSignal>` (`0x186AF3898`), `Action<MapLoadedSignal>` (`0x186AED620`), `Action<RefreshFogOfWarModeSignal>` (`0x186AB1F00`) |
| settings | `VariableRegister.get_Instance()` (`0x183B0A670`) → `set_UseOverlayFog` (`0x183D9E440`) / `set_UseVolumetricFog` (`0x183D9E540`) |

`SetupGraphicsResources(MapInfo)` (`0x183DA09A0`) prépare le `MapInfo` et les
ressources du `VisibilityRendererCompute`.

---

## 3. Tracking des unités

`TrackUnits(IReadOnlyUnitSet units, IReadOnlySimFrameComponentBuffers frame,
uint localAllianceId)` — `0x183D9EF80` :

```text
lit positions        IReadOnlySparseDataSet_Common<Vector3>         0x186AD2C20
lit EntityState      IReadOnlySparseDataSet_Common<EntityState>     0x186B03328
lit alliance         IReadOnlySparseDataSet_Common<uint>            0x186B36F18
filtre (0x1f = 31) et construit _trackedUnits (ComponentBuffer<FoWUnitData>)
```

`CaptureFriendlyUnitData(Vector3, float)` (`0x183D9F5B0`) et
`CaptureEnemyUnitData(Vector3, Vector3?)` (`0x183D9F640`) alimentent le buffer
de vision (ennemis comptés, `_persistEnemyCount`/`_clearEnemyCountNextFrame`).

---

## 4. Rendu du masque

| Méthode | VA | Rôle |
|---|---|---|
| `VisibilityRendererCompute.QueueUnit(position, radius)` | `0x183DA3F50` | ajoute une unité (vision) |
| `VisibilityRendererCompute.FireGpuCompute()` | `0x183DA3D10` | `ComputeBuffer.SetData`, `SetBuffer`, `SetTexture`, `Dispatch` |
| `VisibilityRendererCompute.Draw()` | `0x183DA3CF0` | `FireGpuCompute()` puis renvoie `_maskTexture` |
| `VisibilityRendererCompute.ClearUnits()` | `0x18345A6C0` | remet `_unitCount` à 0 |
| `Blur.Apply(tex, resolution, amount, iterations, type)` | `0x183D9E150` | `Graphics.Blit` + mots-clés |

`Blur.Apply` prouvé :

```text
SetFloat("_BlurAmount", amount)                          0x18504BA90
SetKeywordEnabled("GAUSSIAN3"/"GAUSSIAN5"/"ANTIALIAS")   0x183D9E090
SetupRenderTarget(resolution, ref _source/_target)       0x183D9DE90
Graphics.Blit(source, target, _blurMaterial)             0x18503A280
```

---

## 5. Overlay HDRP

`FogOfWarOverlayPass.Render(cmd, camera, source, destination)` — `0x183DA2050` :

```text
cmd.set_mainTexture(source)                             0x185047DB0
SetTexture(MainTex/SkyboxTex/ClearFogTex/FogColorTex/VisibilityTex, tex)
SetVector(MapOffset/MapSize/FogTextureSize, ...)        0x183DA28C0
SetFloat(FogColorTexScale/FlowStrength/MapEdgeThickness/HeightThreshold)  0x183DA29F0
SetActiveGameParameters()                               0x183DA25D0
HDUtils.DrawFullScreen(cmd, _material, destination, ...) 0x184B44F70
```

`IsActive()` (`0x183DA1AF0`) lit l'état du `FogOfWarManager` et de la preview
(`OverlayFogPreview`).

---

## 6. Minimap

```text
MinimapManager.Initialize()                          0x183B4CB80
  ├─ abonnements FrameUpdatedEvent (0x183E5F7B0), UnitsInitialized,
  │  UnitsReleased, SelectionChanged, AlertPingSignal,
  │  PerspectiveArmyColorsChangedSignal, Action<bool>
  ├─ InputActionMap "Player" (FindActionMap 0x18463D440)
  ├─ InitFrustrum()                                  0x183B4D940
  ├─ _minimapRenderer.SetupMap(map)                  0x183B4F970
  ├─ StartRendering()                                0x183B4E9C0
  │     Timing.RunCoroutine(ProcessUpdate)           0x1832F97F0
  └─ _minimapRenderer.RegisterNewUnits(units, sel)   0x183B52080

ProcessUpdate.MoveNext()                             0x183B4EFC0
  ├─ IsCurrentCursorOverTargetUI(...)                0x183BECAA0
  ├─ UpdateMinimapBlink()                            0x183B50E20
  ├─ DispatchComputeRendering()                      0x183B51BD0
  ├─ UpdateUIIconColor()                             0x183B51E90
  └─ UpdateCameraFrustum()                           0x183B4DE80

RegisterNewUnits(units, selection)                   0x183B52080
  └─ GenerateUnitFootprint(unit)                     0x183B52C00
     -> SparseDataSet.Add                             0x183781CE0

UpdateUnitFootprints()                               0x183B52580
  ├─ IReadOnlySimFrameCollection / ComponentBuffers
  ├─ positions IReadOnlySparseDataSet_Common<Vector3>
  ├─ UpdateMappedUIElement(...)                       0x183B53110
  └─ SendElementsToBack / SendElementsToFront         0x183B533A0 / 0x183B535E0
```

`MinimapMoveCamera(position)` (`0x183B4ECE0`) → `CameraController.FocusOnPosition`
(`0x183E9E410`).

---

## 7. Plugin volumétrique

```text
VolumetricFogOfWar.OnEnable()                          0x1854A0430
  ├─ VolumetricWarFogSimulation.Init(simShader, 1204, 602)  0x18549B0E0
  ├─ VolumetricWarFogRenderer.Init()                   0x1854951E0
  ├─ CustomPassVolume.AddPassOfType(VolumetricFogOfWarCustomPass)  0x184B28810
  ├─ VolumetricFogOfWarCustomPass.Init(...)            0x1854922A0
  └─ RenderPipelineManager.add_beginContextRendering   0x1850C7EA0

VolumetricFogOfWar.RunSimulation(ctx)                 0x1854A0200
  ├─ CommandBufferPool.Get("VolumetricWarFog")         0x184950390
  ├─ VolumetricWarFogSimulation.DoSimulation(cmd, dt, friendly[], enemy[])  0x18549BD40
  └─ ctx.ExecuteCommandBuffer + CommandBufferPool.Release  0x1850CAB80 / 0x184950470

DoSimulation(...)  (0x18549BD40)
  ├─ SetComputeFloatParam(...)  xN                      0x1850B5B10
  ├─ SetComputeIntParam(NumUnits/EnemyNumUnits)         0x1850B5B90
  ├─ friendlyUnitsBuffer.SetData / enemyUnitsBuffer.SetData  0x185093FA0
  ├─ Internal_SetComputeBufferParam                     0x1850B5F20
  └─ Internal_DispatchCompute (par SimProfileId)        0x1850B60D0
```

---

## 8. Ordre d'initialisation (prouvé)

```text
1. RGameSingleton exige FogOfWarManager (RequireComponent)
2. map chargée -> MapLoadedSignal -> MapManager_OnLoadMap -> SetupGraphicsResources
3. unités créées -> UnitsInitialized -> TrackUnits
4. par frame -> RenderVisibilityMask -> CompileVisibilityTextures
              -> CompileFogOfWarMinimapTexture
5. RefreshFogOfWarModeSignal -> RefreshMode -> UseOverlayFog / UseVolumetricFog
6. minimap : MinimapManager.Initialize -> SetupMap -> StartRendering -> foots
```

---

## 9. Voir aussi

- [`09_fogofwar_manager.md`](09_fogofwar_manager.md)
- [`13_minimap.md`](13_minimap.md)
- [`fonctions/README.md`](fonctions/README.md)