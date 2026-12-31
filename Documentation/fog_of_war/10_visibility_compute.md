# 10 — `VisibilityRendererCompute`

**Rôle** : décrire le rendu GPU du masque de visibilité.

---

## 1. Champs

| Offset | Champ | Type | Rôle |
|---:|---|---|---|
| `0x10` | `_map` | `MapInfo` | carte |
| `0x30` | `_maskTexture` | `RenderTexture` | masque de sortie |
| `0x38` | `_visibilityShader` | `ComputeShader` | compute |
| `0x40` | `_unitVisionRanges` | `Vector3[]` | unités (position + radius) |
| `0x48` | `_unitCount` | int | nombre d'unités |
| `0x50` | `_unitVisionRangeBuffer` | `ComputeBuffer` | buffer GPU |
| `0x58` | `_clearValue` | byte | valeur de clear |
| `0x5C` | `_clearColor` | `Color` | couleur de clear |
| `0x6C` | `_textureSize` | `Vector4` | taille |
| `0x7C` | `_mapSizeNormalizer` | float | normalisation |
| `0x80` | `_resolutionNormalizer` | float | normalisation |

Constantes :

| Constante | Valeur | Sens |
|---|---:|---|
| `MaxFoWUnitCount` | `2000` | plafond d'unités |
| `ThreadGroupDimention` | `8` | thread group |

Propriétés de shader (statiques) : `MaskTextureId`, `UnitCountId`,
`UnitVisionRangeBufferId`, `TextureSizeId`.

**Compute shader réel** (extrait des bundles) : `FogOfWarVisibility`, kernel
`CSMain`, cbuffer `$Globals` (`_UnitCount` int@0, `_TextureSize` float2@4),
`in:_UnitVisionRangeBuffer`, `out:_Mask` (2D). Voir
[`annexes/shaders_et_kernels.md`](annexes/shaders_et_kernels.md).

---

## 2. Méthodes

| Méthode | VA | Rôle |
|---|---|---|
| `VisibilityRendererCompute(ComputeShader)` | `0x183DA36B0` | constructeur |
| `Init(MapInfo)` | `0x183DA37B0` | crée `RenderTexture` + `ComputeBuffer` |
| `QueueUnit(Vector3, float)` | `0x183DA3F50` | ajoute une unité |
| `FireGpuCompute()` | `0x183DA3D10` | upload + dispatch |
| `Draw()` | `0x183DA3CF0` | `FireGpuCompute()` puis `_maskTexture` |
| `ClearUnits()` | `0x18345A6C0` | `_unitCount = 0` |
| `OnDestroy()` | `0x183DA3B70` | libère le buffer/texture |

---

## 3. `Init(MapInfo)` — `0x183DA37B0`

```text
1. OnDestroy() (libère l'ancien)                        0x183DA3B70
2. _maskTexture = new RenderTexture(w, h, depth, format, readWrite)
                                                         0x18506FB10
3. _unitVisionRangeBuffer = new ComputeBuffer(
       MaxFoWUnitCount, Marshal.SizeOf(typeof(Vector3)), ...)
                                                         0x185093CA0
```

Prépare aussi `_textureSize`, `_mapSizeNormalizer`, `_resolutionNormalizer` à
partir de `MapInfo.Resolution`/`Size`/`ScalingFactor`.

---

## 4. `FireGpuCompute()` — `0x183DA3D10`

```text
_unitVisionRangeBuffer.SetData(_unitVisionRanges)        0x185093FA0
shader.SetBuffer(kernel, UnitVisionRangeBufferId, buffer) 0x185094B80
shader.SetTexture(kernel, MaskTextureId, _maskTexture)    0x185094A00
shader.SetInt(UnitCountId, _unitCount)
shader.SetVector(TextureSizeId, _textureSize)
Dispatch(ceil(res/8), ceil(res/8), 1)
```

`Draw()` (`0x183DA3CF0`) = `FireGpuCompute()` + `return _maskTexture`.

---

## 5. Réimplémentation

```csharp
public sealed class VisibilityRendererCompute
{
    private const int MaxFoWUnitCount = 2000;
    private const int ThreadGroupDimention = 8;
    private static readonly int MaskTextureId = Shader.PropertyToID("_MaskTexture");
    private static readonly int UnitCountId = Shader.PropertyToID("_UnitCount");
    private static readonly int UnitVisionRangeBufferId = Shader.PropertyToID("_UnitVisionRanges");
    private static readonly int TextureSizeId = Shader.PropertyToID("_TextureSize");

    private MapInfo _map;
    private RenderTexture _maskTexture;
    private readonly ComputeShader _visibilityShader;
    private Vector3[] _unitVisionRanges;      // x,z,radius
    private int _unitCount;
    private ComputeBuffer _unitVisionRangeBuffer;

    public VisibilityRendererCompute(ComputeShader shader) => _visibilityShader = shader;

    public void Init(MapInfo map)
    {
        _map = map;
        _maskTexture = new RenderTexture(map.Resolution, map.Resolution, 0,
            RenderTextureFormat.ARGB32);
        _unitVisionRanges = new Vector3[MaxFoWUnitCount];
        _unitVisionRangeBuffer = new ComputeBuffer(MaxFoWUnitCount,
            Marshal.SizeOf<Vector3>());
    }

    public void QueueUnit(Vector3 worldPosition, float radius)
    {
        if (_unitCount >= MaxFoWUnitCount) return;
        _unitVisionRanges[_unitCount++] = new Vector3(worldPosition.x, worldPosition.z, radius);
    }

    public void ClearUnits() => _unitCount = 0;

    public void FireGpuCompute()
    {
        _unitVisionRangeBuffer.SetData(_unitVisionRanges);
        int k = 0; // kernel visibilité
        _visibilityShader.SetBuffer(k, UnitVisionRangeBufferId, _unitVisionRangeBuffer);
        _visibilityShader.SetTexture(k, MaskTextureId, _maskTexture);
        _visibilityShader.SetInt(UnitCountId, _unitCount);
        int groups = Mathf.CeilToInt(_map.Resolution / (float)ThreadGroupDimention);
        _visibilityShader.Dispatch(k, groups, groups, 1);
    }

    public RenderTexture Draw() { FireGpuCompute(); return _maskTexture; }

    public void OnDestroy() { _unitVisionRangeBuffer?.Dispose(); _maskTexture?.Release(); }
}
```

## 6. Preuves

| Affirmation | Niveau | Preuve |
|---|---|---|
| champs/offsets | prouvé | `_fog_api.txt` |
| `RenderTexture` + `ComputeBuffer` | prouvé | `0x183DA37B0` (`0x18506FB10`, `0x185093CA0`) |
| upload + dispatch | prouvé | `0x183DA3D10` (`0x185093FA0`, `0x185094B80`, `0x185094A00`) |
| `Draw` = `FireGpuCompute` | prouvé | `0x183DA3CF0` |
| plafond 2000 | prouvé | constante de classe |

**État** : complet.

---

## 7. Voir aussi

- [`11_overlay_et_blur.md`](11_overlay_et_blur.md)
- [`services/02_visibility_compute.md`](services/02_visibility_compute.md)
- [`fonctions/03_visibility_and_overlay.md`](fonctions/03_visibility_and_overlay.md)