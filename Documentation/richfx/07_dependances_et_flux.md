# 07 — Dépendances et flux

**Rôle** : dépendances de la bibliothèque RichFX et ordre d'exécution.

---

## 1. Dépendances

```text
UnityEngine.Rendering.HighDefinition
  (CustomPostProcessVolumeComponent, IPostProcessComponent, HDCamera,
   RTHandle, CustomPostProcessInjectionPoint, CoreUtils, HDUtils)
      ▲
UnityEngine (Material, CommandBuffer, Volume, VolumeParameter<T>,
      Color/ClampedFloat/Int/Bool/Texture/Vector2/Gradient parameters)
      ▲
IE.RichFX (60 types)
      ▲
Volume (profil de post-process) — piloté par données/assets
```

| Type | Dépend de |
|---|---|
| effets | HDRP post-process, shader `Hidden/InanEvin/RichFX/<Effet>` |
| `BloomStreak` | `StreakPyramid` (RTHandle), `MaterialPropertyBlock` |
| `Recolor` / `Overlay` | `GradientParameter`, `GradientUtility` |
| `CGAFilter` | `ColorPalette` (`ColorPaletteTypeParam`) |
| `LetterBox` | `AspectRatioType` (`AspectRatioParameter`) |
| `Overlay` | `BlendMode`, `SourceType` |
| `RichFXExampleSceneController` | `Volume`, `Dropdown`, `Text` |

## 2. Flux d'exécution

```text
[scène avec un Volume]
  Volume profile -> ajoute le <Effet> (CustomPostProcessVolumeComponent)
     Setup()                     0x1807EA150 (BloomStreak)
       Shader.Find / CreateEngineMaterial("Hidden/InanEvin/RichFX/<Effet>")
     IsActive()
       -> paramètre (souvent "enabled" / intensity) > 0
     Render(cmd, camera, src, dst)
       -> SetFloat/SetColor/SetTexture + HDUtils.Blit
     Cleanup()
       -> CoreUtils.Destroy(m_Material)
```

## 3. Ordre d'initialisation (prouvé)

```text
1. HDRP construit le pipeline de post-process
2. pour chaque Volume actif : Setup() des CustomPostProcessVolumeComponent
3. par frame : IsActive() puis Render() selon injectionPoint
4. à la destruction : Cleanup()
```

## 4. Voir aussi

- [`01_cartographie.md`](01_cartographie.md)
- [`../HDRP/06_hdrp_et_rendu.md`](../HDRP/06_hdrp_et_rendu.md)