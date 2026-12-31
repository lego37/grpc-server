# 04 — Blur et déformation (18)

**Rôle** : décrire les effets de flou, distorsion et stylisation.

---

## 1. Flous

| Effet | Paramètres (offset) |
|---|---|
| `DirectionalBlur` | `intensity`@`0x48`, `angle`@`0x50`, `sampleCount`@`0x58` |
| `RadialBlur` | `intensity`@`0x48`, `centerX`@`0x50`, `centerY`@`0x58`, `radius`@`0x60`, `samples`@`0x68` |
| `GaussianBlur` | `intensity`@`0x48` |
| `SimpleGaussianBlur` | `intensity`@`0x48` |
| `SimpleFrostedGlass` | `intensity`@`0x48` |

## 2. Déformations

| Effet | Paramètres (offset) |
|---|---|
| `DisplaceView` | `amount`@`0x48` (`Vector2Parameter`) |
| `TextureDistortion` | `intensity`@`0x48`, `speed`@`0x50`, `distortionTexture`@`0x58` |
| `Wobble` | `amplitude`@`0x48`, `speed`@`0x50`, `frequence`@`0x58` |
| `Underwater` | `amount`@`0x48`, `speed`@`0x50` |
| `Distort` | `speed`@`0x48`, `amplitude`@`0x50`, `fractionX`@`0x58`, `fractionY`@`0x60` |
| `Zoom` | `scale`@`0x48`, `centerX`@`0x50`, `centerY`@`0x58` |
| `Pixelate` | `intensity`@`0x48` (`IntParameter`) |

## 3. Stylisation

| Effet | Paramètres (offset) |
|---|---|
| `Oil` | `intensity`@`0x48` |
| `SketchMotion` | `sketchiness`@`0x48`, `speed`@`0x50`, `motionAmount`@`0x58`, `baseModifier`@`0x60`, `invert`@`0x68`, `colored`@`0x70` |
| `PencilSketch` | `steps`@`0x48`, `tolerance`@`0x50` |
| `SimpleOutline` | `intensity`@`0x48`, `threshold`@`0x50` |
| `EdgeDetection` | `threshold`@`0x48` |
| `ColorEdges` | `intensity`@`0x48`, `edgeWidth`@`0x50`, `edgeColor`@`0x58` |

## 4. Ordre et combinaison

Ces effets s'appliquent **un par un** via un `Volume` (chacun est un
`CustomPostProcessVolumeComponent`). Pour un effet combiné (flou + distorsion),
utiliser plusieurs `Volume`/composants ; l'ordre d'injection est donné par
`injectionPoint`.

## 5. Réimplémentation (exemple)

```csharp
public sealed class DirectionalBlur : CustomPostProcessVolumeComponent
{
    public ClampedFloatParameter intensity = new(0.5f, 0f, 1f);
    public ClampedFloatParameter angle = new(0f, 0f, 360f);
    public ClampedIntParameter sampleCount = new(8, 1, 64);
    Material m_Material;

    public override void Setup() =>
        m_Material = CoreUtils.CreateEngineMaterial("Hidden/InanEvin/RichFX/DirectionalBlur");

    public override void Render(CommandBuffer cmd, HDCamera cam, RTHandle src, RTHandle dst)
    {
        m_Material.SetFloat("_Intensity", intensity.value);
        m_Material.SetFloat("_Angle", Mathf.Deg2Rad * angle.value);
        m_Material.SetInt("_SampleCount", sampleCount.value);
        HDUtils.Blit(cmd, src, dst, m_Material, 0);
    }

    public override bool IsActive() => intensity.value > 0f;
    public override void Cleanup() => CoreUtils.Destroy(m_Material);
}
```

## 6. Preuves

| Affirmation | Niveau | Preuve |
|---|---|---|
| champs/offsets | prouvé | `_richfx_api.u8.txt` |
| contrat HDRP | prouvé | `0x1807EA150` / `0x1807F3450` |

**État** : complet.

---

## 7. Voir aussi

- [`services/03_blur_et_deformation.md`](services/03_blur_et_deformation.md)