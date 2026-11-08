# fonctions/01 — Post-process `Colorblindness`

**Rôle** : prouver le chargement et le rendu du filtre daltonisme.
**État** : **complet**.

---

## 1. `Setup` — `0x1807CE4A0`

```text
shader = Shader.Find("HDRPSamples/ColorblindFilter")    0x185041F50
si shader == null :
    Debug.LogError("Unable to find shader 'HDRPSamples/ColorblindFilter'.
                    Post Process ColorBlindness is unable to load.")  0x186B3DDF0
sinon :
    m_Material = new Material(shader)                   0x185047720
```

## 2. `Render` — `0x1807CE680`

```text
1. HDUtils (0x186B3DDD8)
2. m_Material.SetFloat("_Intensity", intensity.value)   0x18504BA90 / 0x186B3DD90
3. keyword selon Type :
     _TYPE_PROTANOPIA          0x186B3DDC8
     _TYPE_DEUTERANOPIA        0x186B3DDB8
     _TYPE_TRITANOPIA          0x186B3DDC0
     _TYPE_CONE_MONOCHROMATISM 0x186B3DDA8
     _TYPE_ACHROMATOPSIA       0x186B3DD88
4. blit _MainTex (0x186B3DD98)
```

## 3. Réimplémentation

```csharp
public override void Setup()
{
    var sh = Shader.Find("HDRPSamples/ColorblindFilter");
    if (sh == null)
    {
        Debug.LogError("Unable to find shader 'HDRPSamples/ColorblindFilter'. Post Process ColorBlindness is unable to load.");
        return;
    }
    m_Material = new Material(sh);
}

public override void Render(CommandBuffer cmd, HDCamera cam, RTHandle src, RTHandle dst)
{
    m_Material.SetFloat("_Intensity", intensity.value);
    switch (Type.value)
    {
        case colorblindness_Types.Protanopia:     m_Material.EnableKeyword("_TYPE_PROTANOPIA"); break;
        case colorblindness_Types.Deuteranopia:   m_Material.EnableKeyword("_TYPE_DEUTERANOPIA"); break;
        case colorblindness_Types.Tritanopia:     m_Material.EnableKeyword("_TYPE_TRITANOPIA"); break;
        case colorblindness_Types.MonoChromatism: m_Material.EnableKeyword("_TYPE_CONE_MONOCHROMATISM"); break;
        case colorblindness_Types.Achromatopsia:  m_Material.EnableKeyword("_TYPE_ACHROMATOPSIA"); break;
    }
    HDUtils.Blit(cmd, src, dst, m_Material, 0);
}
```

## 4. Preuves

| Affirmation | Niveau | Preuve |
|---|---|---|
| `Shader.Find` + erreur | prouvé | `0x1807CE4A0` |
| `_Intensity` + keywords | prouvé | `0x1807CE680` |

**État** : complet.

---

## 5. Voir aussi

- [`../02_colorblindness.md`](../02_colorblindness.md)
- [`../services/01_scripts_et_colorblind.md`](../services/01_scripts_et_colorblind.md)