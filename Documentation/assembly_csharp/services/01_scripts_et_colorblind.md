# services/01 — Scripts de scène et colorblind (7)

**Namespace** : global (`Assembly-CSharp`). **État** : **complet**. **Types** : 7.

| Type | Genre | Champs clés (offset) | Rôle |
|---|---|---|---|
| `Colorblindness` | class (`CustomPostProcessVolumeComponent`) | `intensity`@`0x48`, `Type`@`0x50`, `m_Material`@`0x58` | post-process daltonisme |
| `colorblindness_Types` | enum | `Protanopia=0` … `Achromatopsia=4` | type de daltonisme |
| `colorblindness_Types_Parameter` | class (`VolumeParameter<>`) | — | paramètre de Volume |
| `CustomizeHighlightColor` | class (`MonoBehaviour`) | `selectionColor`@`0x20` | surbrillance |
| `SamplesShowcase` | class (`MonoBehaviour`) | `headline`@`0x20`, `samplesPrefabs`@`0x50`, `currentIndex`@`0x58` | démo |
| `InteractiveSquishSSU` | class (`MonoBehaviour`) | `squishSpeed`@`0x20`, `staySquished`@`0x24`, `squishDuration`@`0x28`, `mat`@`0x30` | effet squish |
| `LinkDirectionalToCustomNightSky` | class (`MonoBehaviour`) | `SkyMat`@`0x20`, `Dir`@`0x28`, `update`@`0x34` | ciel nocturne |

## Comportement prouvé

- `Colorblindness.Setup` (`0x1807CE4A0`) : `Shader.Find("HDRPSamples/ColorblindFilter")`,
  erreur si absent, sinon `new Material(shader)`.
- `Colorblindness.Render` (`0x1807CE680`) : `SetFloat("_Intensity")` +
  `EnableKeyword("_TYPE_*")` + blit.
- `CustomizeHighlightColor.SetColor` (`0x1807CEEC0`).
- `SamplesShowcase.InstantiateSample` (`0x1807CDB00`) / `CleanChildren`
  (`0x1807CDF30`).
- `LinkDirectionalToCustomNightSky.Update` (`0x1807D03D0`).
- `InteractiveSquishSSU.OnTriggerStay2D` (`0x1807D0750`).

## Preuves

| Affirmation | Niveau | Preuve |
|---|---|---|
| `Setup`/`Render` | prouvé | `0x1807CE4A0` / `0x1807CE680` |
| champs/offsets | prouvé | `_asm` / sources |

**État** : complet.

---

## Voir aussi

- [`../02_colorblindness.md`](../02_colorblindness.md)
- [`../01_scripts_globaux.md`](../01_scripts_globaux.md)