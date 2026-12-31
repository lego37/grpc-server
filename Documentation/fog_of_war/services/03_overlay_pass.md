# services/03 — Overlay HDRP

**Namespace** : `Uncapped.FogOfWar`. **État** : **complet**. **Types** : 2.

| Type | Base | Champs (offset) | Rôle |
|---|---|---|---|
| `FogOfWarOverlayPass` | `CustomPostProcessVolumeComponent`, `IPostProcessComponent` | `FogColor`@`0x48`, `FogColorTexture`@`0x50`, `FogColorTextureScale`@`0x58`, `FogColorTextureHeight`@`0x60`, `FogFlowMap`@`0x68`, `FogFlowStrength`@`0x70`, `MapEdgeBlendingThickness`@`0x78`, `HeightThreshold`@`0x80`, `_fowManager`@`0x88`, `_preview`@`0x90`, `_material`@`0x98` | post-process |
| `OverlayFogPreview` | `MonoBehaviour`, `[ExecuteInEditMode]` | — | marqueur de preview |

---

## `FogOfWarOverlayPass`

`[VolumeComponentMenu("FogOfWarVisualPass")]`.

| Méthode | VA |
|---|---|
| `IsActive()` | `0x183DA1AF0` |
| `Setup()` | `0x183DA1C00` |
| `Render(cmd, camera, source, destination)` | `0x183DA2050` |
| `SetActiveGameParameters()` | `0x183DA25D0` |
| `SetTexture/SetVector/SetColor/SetFloat` | `0x183DA2840`/`0x183DA28C0`/`0x183DA2970`/`0x183DA29F0` |
| `Cleanup()` | `0x183DA2A70` |

`Render` : `set_mainTexture` + setters + `HDUtils.DrawFullScreen`
(`0x184B44F70`).

## `OverlayFogPreview`

Aucun champ ; `IsPreviewActive` (`0x1806D5BA0`) renvoie `false` si `_preview`
est nul.

## Réimplémentation

Voir [`../11_overlay_et_blur.md`](../11_overlay_et_blur.md) §5.

## Preuves

| Affirmation | Niveau | Preuve |
|---|---|---|
| champs/offsets | prouvé | `_fog_api.txt` |
| `[VolumeComponentMenu]` + base HDRP | prouvé | source |
| draw full screen | prouvé | `0x183DA2050` |

**État** : complet.

---

## Voir aussi

- [`../11_overlay_et_blur.md`](../11_overlay_et_blur.md)
- [`../05_contraintes.md`](../05_contraintes.md)