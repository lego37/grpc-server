# 06 — Recettes reproductibles

**Rôle** : commandes et procédures exactes. Départ :
`E:\Battle Aces (Beta)\work\serveur\analysis`.

---

## 1. Inventorier et extraire

```powershell
python -u _fog_types.py                 # 33 types -> _fog_types.txt
python -u _fog_extract.py > _fog_api.txt
python -u _fog_table.py                 # -> _fog_table.md
python -u _fog_u8.py                    # conversions UTF-8
```

---

## 2. Prouver `FogOfWarManager.Init`

```powershell
python -u il2cpp_disasm.py 0x183D9E680 > _dis_fog_init.txt
```

Attendu : `TypeInfo:VisibilityRendererCompute`, `TypeInfo:Blur`, message
`"Visibility compute shader missing on FogOfWarManager"`, `add_GameCreatedEvent`,
`add_UnitsInitialized`, `add_UnitsReleased`, `VariableRegister.get_Instance`.

---

## 3. Prouver le masque et le blur

```powershell
python -u il2cpp_disasm.py 0x183DA37B0 0x183DA3D10 0x183DA3CF0 0x183D9E150 > _dis_fog_vis.txt
```

Attendu : `RenderTexture(...)` (`0x18506FB10`), `ComputeBuffer(...)`
(`0x185093CA0`), `SetData` (`0x185093FA0`), `Graphics.Blit` (`0x18503A280`),
mots-clés `GAUSSIAN3`/`GAUSSIAN5`/`ANTIALIAS`, `_BlurAmount`.

---

## 4. Prouver l'overlay HDRP

```powershell
python -u il2cpp_disasm.py 0x183DA2050 > _dis_fog_overlay.txt
```

Attendu : `set_mainTexture` (`0x185047DB0`), `SetTexture`/`SetVector`/`SetFloat`
(`0x183DA2840`/`0x183DA28C0`/`0x183DA29F0`), `HDUtils.DrawFullScreen`
(`0x184B44F70`).

---

## 5. Prouver la minimap

```powershell
python -u il2cpp_disasm.py 0x183B4CB80 0x183B4E9C0 0x183B4EFC0 0x183B52080 0x183B52580 > _dis_fog_minimap.txt
```

Attendu : `add_FrameUpdatedEvent` (`0x183E5F7B0`), `FindActionMap("Player")`,
`Timing.RunCoroutine` (`0x1832F97F0`), `GenerateUnitFootprint` (`0x183B52C00`),
`UpdateMappedUIElement` (`0x183B53110`).

---

## 6. Prouver le volumétrique

```powershell
python -u il2cpp_disasm.py 0x1854A0430 0x1854A0200 0x18549BD40 > _dis_fog_vol.txt
```

Attendu : `CustomPassVolume.AddPassOfType` (`0x184B28810`),
`RenderPipelineManager.add_beginContextRendering` (`0x1850C7EA0`),
`CommandBufferPool.Get("VolumetricWarFog")` (`0x184950390`),
`Internal_DispatchCompute` (`0x1850B60D0`).

---

## 7. Reproduire un mode overlay

```csharp
// 1. récupérer le manager
var fow = dependencies.FogOfWarManager;

// 2. choisir overlay
fow.UseOverlayFog = true;          // 0x183D9E440
fow.UseVolumetricFog = false;      // 0x183D9E540

// 3. par frame : le manager produit
RenderTexture mask = fow.VisibilityTexture;          // 0xB0
Texture blurred    = fow.VisibilityTextureBlurred;   // 0xB8
RenderTexture mini = fow.MinimapFogOfWarTexture;     // 0xC0
```

## 8. Reproduire un masque de visibilité (compute)

```csharp
var renderer = new VisibilityRendererCompute(visibilityShader);   // 0x183DA36B0
renderer.Init(mapInfo);                                           // 0x183DA37B0
renderer.ClearUnits();                                            // 0x18345A6C0
foreach (var u in trackedUnits)
    renderer.QueueUnit(u.Position, u.VisionRange);                // 0x183DA3F50
RenderTexture mask = renderer.Draw();                             // 0x183DA3CF0
```

## 9. Reproduire le blur

```csharp
var blur = new Blur(blurMaterial);                                // 0x18070F3F0
Texture blurred = blur.Apply(mask, resolution, amount, iterations, BlurType.Gaussian5);
                                                                  // 0x183D9E150
```

## 10. Reproduire la minimap

```csharp
// rendu des icônes (CPU)
renderer.RegisterNewUnits(units, selection);      // 0x183B52080
renderer.ProcessUnits();                          // 0x183B51B00

// rendu compute (GPU)
var layer = new MinimapComputeLayer(minimapShader, rawImage);   // 0x183B4BDC0
layer.SetupMap(minimapInfo);                                     // 0x183B4BF20
layer.Clear();                                                   // 0x183B4C670
layer.PushDrawItem(iconSize, locationOnMinimap, color);          // 0x183B4C3A0
layer.Draw();                                                    // 0x183B4C480
```

## 11. Reproduire le volumétrique

```csharp
// le composant VolumetricFogOfWar est sur la scène, avec 3 presets
fowVol.Parameters = fowVol.ParametersPresetHigh;    // ApplyHighParameters 0x18549FC00
// par frame : RunSimulation(ctx) est appelé par beginContextRendering
//             -> VolumetricWarFogSimulation.DoSimulation(...)
```

## 11bis. Extraire l'interface des compute shaders

```powershell
python -u _fog_shaders.py            # -> _fog_shaders.json + _fog_shaders.md
python -u _fog_shader_cbuffers.py    # -> _fog_shader_cbuffers.md
```

Ces scripts lisent les bundles Addressables (`UnityPy`) et écrivent les
kernels, bindings et constant buffers — voir
[`annexes/shaders_et_kernels.md`](annexes/shaders_et_kernels.md).

---

## 12. Vérifications

```powershell
python -u _audit_roadmap_types.py --types-file _fog_types.txt   # 33, 0 absent
python -u _check_ui_links.py --root 'E:\Battle Aces (Beta)\work\Documentation'
python -u _check_fences.py                                      # odd_fences 0
```

---

## 13. Voir aussi

- [`04_points_entree_et_extensions.md`](04_points_entree_et_extensions.md)
- [`08_verifications.md`](08_verifications.md)