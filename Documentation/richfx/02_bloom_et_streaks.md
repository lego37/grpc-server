# 02 — Bloom et streaks

**Rôle** : décrire le bloom en étoile et sa pyramide de mips.

---

## 1. `BloomStreak`

`CustomPostProcessVolumeComponent` ; shader `Hidden/InanEvin/RichFX/BloomStreak`.

| Offset | Champ |
|---:|---|
| `0x48` | `threshold` (`ClampedFloatParameter`) |
| `0x50` | `stretch` (`ClampedFloatParameter`) |
| `0x58` | `intensity` (`ClampedFloatParameter`) |
| `0x60` | `tint` (`ColorParameter`) |
| `0x68` | `hueShift` (`ClampedFloatParameter`) |
| `0x70` | `_material` (`Material`) |
| `0x78` | `_prop` (`MaterialPropertyBlock`) |
| `0x80` | `_pyramids` (`Dictionary<int, StreakPyramid>`) |

`Setup` (`0x1807EA150`) : `CoreUtils.CreateEngineMaterial("Hidden/InanEvin/RichFX/BloomStreak")`
et initialise `_prop` + `_pyramids`.

## 2. `ShaderIDs` (imbriqué dans `BloomStreak`)

| Offset | Champ |
|---:|---|
| `0x0` | `Color` |
| `0x4` | `HighTexture` |
| `0x8` | `InputTexture` |
| `0xC` | `Intensity` |
| `0x10` | `SourceTexture` |
| `0x14` | `Stretch` |
| `0x18` | `Threshold` |

Constantes `internal static readonly int` (résultats de `Shader.PropertyToID`).

## 3. `StreakPyramid`

| Offset | Champ |
|---:|---|
| `0x10` | `_baseWidth` (int) |
| `0x14` | `_baseHeight` (int) |
| `0x18` | `_mips` (`ValueTuple<RTHandle, RTHandle>[]`) |

Méthodes : `CheckSize(HDCamera)` (recalcule si la taille change),
`get_Item(int)` (paire de RT), `Reallocate(HDCamera)`, `Release()`.

C'est la **pyramide de mips** du streak : chaque niveau est une paire de
render textures (ping-pong) utilisée pour l'accumulation multi-échelle.

## 4. Réimplémentation

```csharp
public sealed class BloomStreak : CustomPostProcessVolumeComponent, IPostProcessComponent
{
    public ClampedFloatParameter threshold = new(0.8f, 0f, 1f);
    public ClampedFloatParameter stretch    = new(0.5f, 0f, 1f);
    public ClampedFloatParameter intensity  = new(1f, 0f, 1f);
    public ColorParameter tint              = new(Color.white);
    public ClampedFloatParameter hueShift   = new(0f, -1f, 1f);
    Material _material;

    public override void Setup() =>
        _material = CoreUtils.CreateEngineMaterial("Hidden/InanEvin/RichFX/BloomStreak");

    public override void Render(CommandBuffer cmd, HDCamera cam, RTHandle src, RTHandle dst)
    {
        _material.SetFloat(ShaderIDs.Threshold, threshold.value);
        _material.SetFloat(ShaderIDs.Stretch, stretch.value);
        _material.SetFloat(ShaderIDs.Intensity, intensity.value);
        _material.SetColor(ShaderIDs.Color, tint.value);
        // accumulation multi-échelle via _pyramids[cam.actualWidth]...
        HDUtils.Blit(cmd, src, dst, _material, 0);
    }

    public override bool IsActive() => intensity.value > 0f;
    public override void Cleanup() => CoreUtils.Destroy(_material);
}
```

## 5. Preuves

| Affirmation | Niveau | Preuve |
|---|---|---|
| shader + matériau | prouvé | `0x1807EA150` |
| champs/offsets | prouvé | `_richfx_api.u8.txt` |
| `StreakPyramid` mips | prouvé | source |

**État** : complet.

---

## 6. Voir aussi

- [`services/01_bloom_et_streaks.md`](services/01_bloom_et_streaks.md)