# 02 — Colorblindness (post-process HDRP)

**Rôle** : décrire le post-process d'accessibilité « daltonisme ».

---

## 1. `Colorblindness`

`sealed class Colorblindness : CustomPostProcessVolumeComponent,
IPostProcessComponent` — attribut `[VolumeComponentMenu("Post-processing/Custom/Colorblindness")]`.

| Offset | Champ |
|---:|---|
| `0x48` | `intensity` (`ClampedFloatParameter`) |
| `0x50` | `Type` (`colorblindness_Types_Parameter`) |
| `0x58` | `m_Material` (`Material`) |

Constante : `kShaderName = "HDRPSamples/ColorblindFilter"`.

Méthodes : `Setup` (`0x1807CE4A0`), `Render` (`0x1807CE680`),
`IsActive` (`0x1807CE390`), `Cleanup` (`0x1807CEC00`),
`get_injectionPoint`.

### `Setup` — `0x1807CE4A0`

```text
shader = Shader.Find("HDRPSamples/ColorblindFilter")   (0x185041F50)
si shader == null :
    Debug.LogError("Unable to find shader 'HDRPSamples/ColorblindFilter'. Post Process ColorBlindness is unable to load.")
    (0x186B3DDF0)
sinon :
    m_Material = new Material(shader)                   (0x185047720)
```

### `Render` — `0x1807CE680`

```text
1. HDUtils (TypeInfo 0x186B3DDD8)
2. SetFloat("_Intensity", intensity.value)             (0x18504BA90)
3. EnableKeyword selon Type :
     _TYPE_PROTANOPIA           (0x186B3DDC8)
     _TYPE_DEUTERANOPIA         (0x186B3DDB8)
     _TYPE_TRITANOPIA           (0x186B3DDC0)
     _TYPE_CONE_MONOCHROMATISM  (0x186B3DDA8)
     _TYPE_ACHROMATOPSIA        (0x186B3DD88)
4. blit _MainTex (0x186B3DD98) via HDUtils
```

## 2. `colorblindness_Types` (enum)

`Protanopia=0`, `Deuteranopia=1`, `Tritanopia=2`, `MonoChromatism=3`,
`Achromatopsia=4`.

## 3. `colorblindness_Types_Parameter`

`sealed class colorblindness_Types_Parameter : VolumeParameter<colorblindness_Types>`
— paramètre de Volume pour l'enum ; `colorblindness_Types_Parameter(value,
overrideState = false)`.

## 4. Réimplémentation

```csharp
[VolumeComponentMenu("Post-processing/Custom/Colorblindness")]
public sealed class Colorblindness : CustomPostProcessVolumeComponent, IPostProcessComponent
{
    const string kShaderName = "HDRPSamples/ColorblindFilter";
    public ClampedFloatParameter intensity;
    public colorblindness_Types_Parameter Type = new(colorblindness_Types.Protanopia);
    Material m_Material;

    public override void Setup()
    {
        var shader = Shader.Find(kShaderName);
        if (shader == null)
        {
            Debug.LogError($"Unable to find shader '{kShaderName}'. Post Process ColorBlindness is unable to load.");
            return;
        }
        m_Material = new Material(shader);
    }

    public override void Render(CommandBuffer cmd, HDCamera camera, RTHandle src, RTHandle dst)
    {
        m_Material.SetFloat("_Intensity", intensity.value);
        m_Material.EnableKeyword(Type.value switch
        {
            colorblindness_Types.Protanopia     => "_TYPE_PROTANOPIA",
            colorblindness_Types.Deuteranopia   => "_TYPE_DEUTERANOPIA",
            colorblindness_Types.Tritanopia     => "_TYPE_TRITANOPIA",
            colorblindness_Types.MonoChromatism => "_TYPE_CONE_MONOCHROMATISM",
            colorblindness_Types.Achromatopsia  => "_TYPE_ACHROMATOPSIA",
            _ => null,
        });
        HDUtils.Blit(cmd, src, dst, m_Material, 0);
    }

    public override bool IsActive() => m_Material != null && intensity.value > 0f;
    public override void Cleanup() => CoreUtils.Destroy(m_Material);
}
```

## 5. Preuves

| Affirmation | Niveau | Preuve |
|---|---|---|
| `Setup` (Shader.Find + erreur) | prouvé | `0x1807CE4A0` |
| `Render` (`_Intensity`, keywords) | prouvé | `0x1807CE680` |
| 5 valeurs d'enum | prouvé | `Colorblindness.cs` |

**État** : complet.

---

## 6. Voir aussi

- [`services/01_scripts_et_colorblind.md`](services/01_scripts_et_colorblind.md)
- [`../HDRP/06_hdrp_et_rendu.md`](../HDRP/06_hdrp_et_rendu.md)