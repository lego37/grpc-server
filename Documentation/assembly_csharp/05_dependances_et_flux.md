# 05 — Dépendances et flux

**Rôle** : dépendances des scripts globaux et de l'infrastructure générée.

---

## 1. Dépendances

```text
UnityEngine / HDRP (MonoBehaviour, Volume, CustomPostProcessVolumeComponent,
      ClampedFloatParameter, VolumeProfile, Material, CommandBuffer, HDCamera,
      RTHandle, TextMesh, Light, Collider2D)
      ▲
Assembly-CSharp (global : 10 scripts)
      ▲
Services : HDRP pipeline (post-process), scène de démonstration
```

| Type | Dépend de | Rôle |
|---|---|---|
| `Colorblindness` | HDRP post-process, shader `HDRPSamples/ColorblindFilter` | accessibilité |
| `colorblindness_Types` | — | enum |
| `colorblindness_Types_Parameter` | `VolumeParameter<T>` | paramètre de Volume |
| `CustomizeHighlightColor` | `MonoBehaviour` | surbrillance d'UI |
| `FullscreenSamplesEffectSelection` | `Volume`, `VolumeProfile`, `Light`, `TextMesh` | démo plein écran |
| `FullscreenEffectsEnum` / `TimeOfDayEnum` | — | enums de démo |
| `InteractiveSquishSSU` | `MonoBehaviour`, `Collider2D`, `Material` | effet squish |
| `LinkDirectionalToCustomNightSky` | `Material`, `Light` | ciel nocturne |
| `SamplesShowcase` | `TextAsset`, `GameObject` | démo |
| `MonoScriptData` / `__StaticArrayInitTypeSize` / `__JobReflectionRegistrationOutput` | compilateur Unity/DOTS | infrastructure |

## 2. Flux post-process colorblind

```text
[HDRP volume]
  Colorblindness.Setup()            0x1807CE4A0
    Shader.Find("HDRPSamples/ColorblindFilter")
    new Material(shader)
  Colorblindness.IsActive()         0x1807CE390
  Colorblindness.Render(cmd, ...)   0x1807CE680
    SetFloat("_Intensity") ; EnableKeyword("_TYPE_*") ; blit
  Colorblindness.Cleanup()          0x1807CEC00
```

## 3. Flux démo plein écran

```text
FullscreenSamplesEffectSelection.Update()      0x1807CF340
  axe horizontal/vertical -> SwitchEffect()    0x1807CF140
  -> InstantiateNewEffect(index)               0x1807CFA50
       RemoveEffect()                          0x1807CFE80
       instancie effectPrefabs[index]
  -> profiles jour/nuit (dayVolumeProfile / nightVolumeProfile)
```

## 4. Voir aussi

- [`02_colorblindness.md`](02_colorblindness.md)
- [`03_fullscreen.md`](03_fullscreen.md)
- [`../HDRP/06_hdrp_et_rendu.md`](../HDRP/06_hdrp_et_rendu.md)