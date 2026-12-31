# fonctions/03 — Visibilité et overlay

**Rôle** : prouver le compute de visibilité et le draw HDRP.
**État** : **complet**.

---

## 1. `VisibilityRendererCompute.Init` — `0x183DA37B0`

```text
OnDestroy()                                            0x183DA3B70
_maskTexture = new RenderTexture(w,h,depth,format,rw)  0x18506FB10
_unitVisionRangeBuffer = new ComputeBuffer(
    MaxFoWUnitCount, Marshal.SizeOf(typeof(Vector3)))   0x185093CA0
```

## 2. `FireGpuCompute` — `0x183DA3D10`

```text
_unitVisionRangeBuffer.SetData(_unitVisionRanges)         0x185093FA0
SetBuffer(kernel, UnitVisionRangeBufferId, buffer)        0x185094B80
SetTexture(kernel, MaskTextureId, _maskTexture)           0x185094A00
SetInt(UnitCountId, _unitCount)
Dispatch(ceil(res/8), ceil(res/8), 1)
```

## 3. `Draw` — `0x183DA3CF0`

```text
FireGpuCompute()
return _maskTexture
```

## 4. `FogOfWarOverlayPass.Render` — `0x183DA2050`

```text
cmd.set_mainTexture(source)                              0x185047DB0
SetTexture(MainTex/SkyboxTex/ClearFogTex/FogColorTex/VisibilityTex)
SetVector(MapOffset/MapSize/FogTextureSize)              0x183DA28C0
SetFloat(FogColorTexScale/FlowStrength/MapEdgeThickness/HeightThreshold) 0x183DA29F0
SetActiveGameParameters()                                0x183DA25D0
HDUtils.DrawFullScreen(cmd, _material, destination, mpb, pass)  0x184B44F70
```

## 5. `Blur.Apply` — `0x183D9E150`

```text
SetFloat("_BlurAmount", amount)                          0x18504BA90
SetKeywordEnabled("GAUSSIAN3"/"GAUSSIAN5"/"ANTIALIAS")   0x183D9E090
Graphics.Blit(source, target, _blurMaterial)             0x18503A280
```

## 6. Réimplémentation

Voir [`../10_visibility_compute.md`](../10_visibility_compute.md) §5 et
[`../11_overlay_et_blur.md`](../11_overlay_et_blur.md) §5.

## 7. Preuves

| Affirmation | Niveau | Preuve |
|---|---|---|
| allocation GPU | prouvé | `0x183DA37B0` |
| upload + dispatch | prouvé | `0x183DA3D10` |
| draw HDRP | prouvé | `0x183DA2050` |
| blur | prouvé | `0x183D9E150` |

**État** : complet.

---

## 8. Voir aussi

- [`../10_visibility_compute.md`](../10_visibility_compute.md)
- [`../11_overlay_et_blur.md`](../11_overlay_et_blur.md)