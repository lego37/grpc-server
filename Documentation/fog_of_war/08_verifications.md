# 08 — Vérifications

**Rôle** : commandes et résultats attendus. Départ :
`E:\Battle Aces (Beta)\work\serveur\analysis`.

---

## 1. Identité du build

```powershell
Get-FileHash 'E:\Battle Aces (Beta)\Battle Aces (Beta) - free\GameAssembly.dll' -Algorithm SHA256
```

Hash dans [`../LEDGER/03_preuves_et_versions.md`](../LEDGER/03_preuves_et_versions.md).

---

## 2. Types et API

```powershell
python -u _fog_types.py     # 33 types
python -u _fog_extract.py > _fog_api.txt
```

Attendu : `33 types` ; API contenant `FogOfWarManager`,
`VisibilityRendererCompute`, `FogOfWarOverlayPass`, `Blur`, `Minimap*`,
`VolumetricFogOfWar*`.

---

## 3. `Init` du manager

```powershell
python -u il2cpp_disasm.py 0x183D9E680 > _dis_fog_init.txt
```

Attendu : `TypeInfo:VisibilityRendererCompute` (`0x186AB1AB8`),
`TypeInfo:Blur` (`0x186AB1F20`),
`"Visibility compute shader missing on FogOfWarManager"` (`0x186AB1AD0`),
`add_GameCreatedEvent` (`0x183E5FA90`), `add_UnitsInitialized` (`0x183C04930`).

---

## 4. Masque et blur

```powershell
python -u il2cpp_disasm.py 0x183DA37B0 0x183DA3D10 0x183DA3CF0 0x183D9E150 > _dis_fog_vis.txt
```

Attendu : `RenderTexture(...)` (`0x18506FB10`), `ComputeBuffer(...)`
(`0x185093CA0`), `SetData` (`0x185093FA0`), `Graphics.Blit` (`0x18503A280`),
`"GAUSSIAN3"`/`"GAUSSIAN5"`/`"ANTIALIAS"`, `"_BlurAmount"`.

---

## 5. Overlay

```powershell
python -u il2cpp_disasm.py 0x183DA2050 > _dis_fog_overlay.txt
```

Attendu : `set_mainTexture` (`0x185047DB0`), `HDUtils.DrawFullScreen`
(`0x184B44F70`), `SetTexture`/`SetVector`/`SetFloat`.

---

## 6. Minimap

```powershell
python -u il2cpp_disasm.py 0x183B4CB80 0x183B4E9C0 0x183B4EFC0 0x183B52080 0x183B52580 > _dis_fog_minimap.txt
```

Attendu : `add_FrameUpdatedEvent` (`0x183E5F7B0`),
`FindActionMap("Player")` (`0x18463D440`), `Timing.RunCoroutine`
(`0x1832F97F0`), `GenerateUnitFootprint` (`0x183B52C00`),
`UpdateMappedUIElement` (`0x183B53110`).

---

## 7. Volumétrique

```powershell
python -u il2cpp_disasm.py 0x1854A0430 0x1854A0200 0x18549BD40 > _dis_fog_vol.txt
```

Attendu : `CustomPassVolume.AddPassOfType` (`0x184B28810`),
`RenderPipelineManager` (`0x186B16400`), `CommandBufferPool.Get`
(`0x184950390`), `Internal_DispatchCompute` (`0x1850B60D0`).

---

## 7bis. Interface des compute shaders

```powershell
python -u _fog_shaders.py             # 5 compute shaders -> _fog_shaders.json/_fog_shaders.md
python -u _fog_shader_cbuffers.py     # -> _fog_shader_cbuffers.md
```

Attendu : `FogOfWarVisibility` (`CSMain`), `MinimapCompute` (`CSMain`),
`VolumetricWarFogSim` (13 kernels), `VolumetricFogOfWarRayMarching` (6 kernels),
`FogOfWarUpSample` (5 kernels).

---

## 8. Couverture du lot

```powershell
python -u _audit_roadmap_types.py --types-file _fog_types.txt
```

Attendu : `TOTAL 33 types, 0 absents de la documentation`.

---

## 9. Cohérence documentaire

```powershell
python -u _check_ui_links.py --root 'E:\Battle Aces (Beta)\work\Documentation'   # broken 0
python -u _check_fences.py                                                        # odd_fences 0
```

---

## 10. Tableau récapitulatif

| Vérification | Attendu |
|---|---|
| types du lot | 33, 0 absent |
| `Init` | renderer + blur + abonnements |
| compute shader | requis (log d'erreur sinon) |
| masque | `RenderTexture` + `Blur` |
| overlay | `HDUtils.DrawFullScreen` |
| minimap | `RegisterNewUnits` + `MinimapComputeLayer` |
| volumétrique | `AddPassOfType` + `DoSimulation` |

---

## 11. Voir aussi

- [`00_sources_et_preuves.md`](00_sources_et_preuves.md)
- [`06_recettes.md`](06_recettes.md)