# 11 — Overlay HDRP et blur

**Rôle** : décrire `FogOfWarOverlayPass`, `Blur`, `BlurType` et
`OverlayFogPreview`.

---

## 1. `FogOfWarOverlayPass`

`CustomPostProcessVolumeComponent`, `IPostProcessComponent`,
`[VolumeComponentMenu("FogOfWarVisualPass")]`.

| Offset | Champ | Type |
|---:|---|---|
| `0x48` | `FogColor` | `ColorParameter` |
| `0x50` | `FogColorTexture` | `TextureParameter` |
| `0x58` | `FogColorTextureScale` | `FloatParameter` |
| `0x60` | `FogColorTextureHeight` | `FloatParameter` |
| `0x68` | `FogFlowMap` | `TextureParameter` |
| `0x70` | `FogFlowStrength` | `FloatParameter` |
| `0x78` | `MapEdgeBlendingThickness` | `FloatParameter` |
| `0x80` | `HeightThreshold` | `FloatParameter` |
| `0x88` | `_fowManager` | `FogOfWarManager` |
| `0x90` | `_preview` | `OverlayFogPreview` |
| `0x98` | `_material` | `Material` |

Propriétés de shader (statiques) : `MainTex`, `SkyboxTex`, `ClearFogTex`,
`FogColorTex`, `FogColorTexScale`, `MainFogColor`, `MapOffset`, `MapSize`,
`FogTextureSize`, `VisibilityTex`, `FlowMap`, `FlowStrength`,
`MapEdgeThickness`, `WorldSpaceYThreshold`.

| Méthode | VA | Rôle |
|---|---|---|
| `IsActive()` | `0x183DA1AF0` | actif si manager/preview le permettent |
| `Setup()` | `0x183DA1C00` | prépare le matériau |
| `Render(cmd, camera, source, destination)` | `0x183DA2050` | draw full screen |
| `SetActiveGameParameters()` | `0x183DA25D0` | pousse les paramètres de jeu |
| `SetTexture/SetVector/SetColor/SetFloat` | `0x183DA2840`/`0x183DA28C0`/`0x183DA2970`/`0x183DA29F0` | setters |
| `Cleanup()` | `0x183DA2A70` | libération |
| `get_injectionPoint` | `0x1806F7190` | point d'injection |

### `Render` — `0x183DA2050`

```text
cmd.set_mainTexture(source)                          0x185047DB0
SetTexture(MainTex, ...) / SetTexture(VisibilityTex, VisibilityTexture) ...
SetVector(MapOffset, ...) / SetVector(MapSize, ...)
SetFloat(FogColorTexScale/FogFlowStrength/MapEdgeThickness/HeightThreshold)
SetActiveGameParameters()                            0x183DA25D0
HDUtils.DrawFullScreen(cmd, _material, destination, mpb, pass)  0x184B44F70
```

## 2. `OverlayFogPreview`

`MonoBehaviour`, `[ExecuteInEditMode]`, aucun champ. Sert de marqueur de
prévisualisation : `FogOfWarOverlayPass.IsPreviewActive` (`0x1806D5BA0`)
renvoie `false` si `_preview` est nul.

## 3. `Blur`

| Offset | Champ | Type |
|---:|---|---|
| `0x10` | `_target` | `RenderTexture` |
| `0x18` | `_source` | `RenderTexture` |
| `0x20` | `_blurMaterial` | `Material` |

| Méthode | VA | Rôle |
|---|---|---|
| `Blur(Material)` | `0x18070F3F0` | constructeur |
| `Apply(tex, resolution, amount, iterations, type)` | `0x183D9E150` | lissage |
| `SetupRenderTarget(int, ref RenderTexture)` | `0x183D9DE90` | (re)crée la cible |
| `SetKeywordEnabled(material, keyword, bool)` | `0x183D9E090` | mots-clés |

### `Apply` — `0x183D9E150`

```text
mat.SetFloat("_BlurAmount", amount)                  0x18504BA90
SetKeywordEnabled(mat, "GAUSSIAN3", type == Gaussian3)
SetKeywordEnabled(mat, "GAUSSIAN5", type == Gaussian5)
SetKeywordEnabled(mat, "ANTIALIAS", type == Antialias)
SetupRenderTarget(resolution, ref _source)
SetupRenderTarget(resolution, ref _target)
pour i in 0..iterations:
    Graphics.Blit(_source, _target, _blurMaterial)   0x18503A280
    swap(_source, _target)
return _source
```

## 4. `BlurType`

`Gaussian3=0`, `Gaussian5=1`, `Antialias=2` (mots-clés respectifs).

---

## 5. Réimplémentation (blur)

```csharp
public sealed class Blur
{
    private RenderTexture _target;   // 0x10
    private RenderTexture _source;   // 0x18
    private readonly Material _blurMaterial; // 0x20

    public Blur(Material blurMaterial) => _blurMaterial = blurMaterial;

    public Texture Apply(RenderTexture fogTexture, int resolution, int amount,
                         int iterations, BlurType type)
    {
        _blurMaterial.SetFloat("_BlurAmount", amount);
        SetKeywordEnabled(_blurMaterial, "GAUSSIAN3", type == BlurType.Gaussian3);
        SetKeywordEnabled(_blurMaterial, "GAUSSIAN5", type == BlurType.Gaussian5);
        SetKeywordEnabled(_blurMaterial, "ANTIALIAS", type == BlurType.Antialias);
        SetupRenderTarget(resolution, ref _source);
        SetupRenderTarget(resolution, ref _target);
        Graphics.Blit(fogTexture, _source, _blurMaterial);
        for (int i = 0; i < iterations; i++)
        {
            Graphics.Blit(_source, _target, _blurMaterial);
            (_source, _target) = (_target, _source);
        }
        return _source;
    }

    private void SetKeywordEnabled(Material m, string kw, bool on)
        => m.SetKeyword(new LocalKeyword(m.shader, kw), on);
}
```

> Note : le pseudo-code ci-dessus est une **reconstruction** ; le désassemblage
> prouve les mots-clés, `_BlurAmount`, `SetupRenderTarget` et `Graphics.Blit`,
> pas l'ordre exact des swaps.

## 6. Preuves

| Affirmation | Niveau | Preuve |
|---|---|---|
| overlay = post-process HDRP | prouvé | `[VolumeComponentMenu]`, `CustomPostProcessVolumeComponent` |
| draw full screen | prouvé | `0x183DA2050` (`0x184B44F70`) |
| blur par mots-clés | prouvé | `0x183D9E150` |
| `_BlurAmount` | prouvé | `0x183D9E150` (`0x186AB1ED8`) |
| `BlurType` | prouvé | `BlurType.cs` |

**État** : complet.

---

## 7. Voir aussi

- [`10_visibility_compute.md`](10_visibility_compute.md)
- [`services/02_visibility_compute.md`](services/02_visibility_compute.md)
- [`services/03_overlay_pass.md`](services/03_overlay_pass.md)