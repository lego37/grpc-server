# 08 — `TextMeshPro/Distance Field` : textes SDF et halos

**But** : permettre de réécrire le shader de texte retail, de reproduire le contour, le glow et le clipping des `TextMeshProUGUI`, et de retrouver les bons matériaux, atlas et polices parmi les trois familles d'assets `Tomorrow`. Cette fiche donne le contrat du shader, les layouts de constant buffers, les formules vertex/pixel prouvées par le DXBC, les huit variantes compilées et les valeurs exactes des dix matériaux `Tomorrow-*`.

**Périmètre** : build `37822`, Unity `2022.3.40f1`, HDRP `17.6.0`, bundle Addressables `2fa2b6e70fed51f3d26c422052c7443a.bundle`. Le shader est un shader main (pas un Shader Graph), GUID d'asset `ce7d58a1add739049809aeaee39c6df4`, `path_id` `3039605131867672570`. Le fichier `.shader` exporté dans `ripped_2026_2_0_0` (`Assets/Shader/TextMeshPro_Distance Field.shader`) ne contient que les propriétés et un aplat `//DummyShaderTextExporter` ; l'état réel et les formules viennent de `m_ParsedForm`, du DXBC et de la source TMP de l'export U6.

**Sources** :

| Fichier | Contenu | Fiabilité |
|---|---|---|
| `serveur/analysis/_ui_shader_asm_index.json` | état de la passe, cbuffers, 8 variantes par étape, hashes DXBC | **prouvé** |
| `serveur/analysis/_ui_shader_asm_annotated/TextMeshPro_Distance_Field__p0_*.asm` | 16 désassemblages (8 vertex, 8 pixel) | **prouvé** |
| `serveur/analysis/_ui_material_values.json` | 43 noms logiques de matériaux TMP, valeurs filtrées | **prouvé** |
| `serveur/analysis/_ui_visual_inventory.json` | références des matériaux dans les 131 prefabs UI | **prouvé** |
| `unity/ripped_2026_2_0_0/ExportedProject/Assets/Material/Tomorrow-*.mat` | 13 matériaux `Tomorrow-*`, dont 3 `_0` | **prouvé** |
| `unity/ripped_2026_2_0_0/ExportedProject/Assets/Resources/fonts & materials/` | 10 copies de matériaux et 5 copies d'atlas | **prouvé** |
| `unity/ripped_2026_2_0_0/ExportedProject/Assets/MonoBehaviour/Tomorrow-* SDF*.asset` | 8 font assets SDF (5 canoniques + 3 `_0`) | **prouvé** |
| `unity/ripped_2026_2_0_0/ExportedProject/Assets/Texture2D/Tomorrow-* SDF Atlas*.png` | 8 atlas, 5 images distinctes | **prouvé** |
| `unity/ripped_2026_2_0_0/ExportedProject/Assets/LoadingScreen.prefab` | 5 textes glow et leurs copies shadow | **prouvé** |
| `unity/ripped_2026_2_0_0_level2_u6/Assets/TextMesh Pro/Shaders/TMP_SDF.shader` | source TMP réelle (Unity 6) pour recouper les formules | **prouvé**, avec une différence de packing 2022 documentée |
| `unity/ripped_2026_2_0_0_level2_u6/Assets/TextMesh Pro/Shaders/TMPro.cginc` | `GetColor`, `GetGlowColor`, `UnpackUV` | **prouvé** |
| `unity/ripped_2026_2_0_0_level2_u6/Assets/TextMesh Pro/Shaders/TMPro_Properties.cginc` | ordre de déclaration des uniforms, qui explique les offsets | **prouvé** |

**Validation** : les 8 variantes pixel et les 8 entrées vertex sont désassemblées ; il n'y a que **2 vertex DXBC distincts** (`25841a8b…` base, `36fa00f2…` avec `GLOW_ON`). Les 8 pixel sont tous distincts. La formule de `GetColor` et celle de `GetGlowColor` ont été recoupées avec `TMPro.cginc` et `TMP_SDF.shader` ; les offsets de `_GlowColor`, `_GlowOffset`, `_GlowOuter`, `_GlowInner`, `_GlowPower`, `_ScaleRatioB` et `_ClipRect` sont confirmés par les registres lus dans le DXBC et par l'ordre de déclaration de `TMPro_Properties.cginc`.

---

## 1. Ce que fait le shader en une phrase

`TextMeshPro/Distance Field` lit l'alpha d'un atlas SDF, en déduit une distance signée, puis compose **face + contour + glow** à partir de cette distance. Il écrit une couleur **prémultipliée** et utilise `Blend One OneMinusSrcAlpha` (1/10), pas `SrcAlpha/OneMinusSrcAlpha`.

```hlsl
// pixel, principe
float a = _MainTex.Sample(s2, atlasUV).a;
clip(a - alphaClip);                       // seuil SDF calculé au vertex

float d  = (bias - a) * scale;             // distance signée, en pixels
float W  = _OutlineWidth * _ScaleRatioA * scale;
float S  = _OutlineSoftness * _ScaleRatioA * scale;

float outlineA = sqrt(min(W, 1)) * saturate(d + W * 0.5);
float faceA    = 1 - saturate((d - W * 0.5 + S * 0.5) / (1 + S));

float4 face    = _FaceColor * vertexColor * _FaceTex;    face.rgb    *= face.a;
float4 outline = _OutlineColor * _OutlineTex;            outline.rgb *= outline.a;

float4 c = lerp(face, outline, outlineA) * faceA;

// GLOW_ON
float g = d - 0.5 * _GlowOffset * _ScaleRatioB * scale;
float t = 0.5 * scale * (g >= 0 ? _GlowOuter * _ScaleRatioB : _GlowInner);
float glow = sqrt(min(t, 1)) * (1 - pow(saturate(abs(g / (1 + t))), _GlowPower));
c.rgb += _GlowColor.rgb * saturate(2 * _GlowColor.a * glow);

// UNITY_UI_CLIP_RECT puis UNITY_UI_ALPHACLIP
c *= m.x * m.y;
clip(c.a - 0.001);
return c * vertexColor.a;                  // alpha de vertex appliqué en dernier
```

Ce shader n'est **pas** un effet de halo plat comme [`UI/Glow`](07_ui_glow.md) : le glow est calculé à partir de la distance SDF, donc il épouse le contour des glyphes et s'étend vers l'extérieur. Il ne floute pas l'écran et ne lit ni la caméra ni une texture de profondeur.

---

## 2. Contrat du shader

### 2.1 Propriétés lues par les programmes compilés

Le shader déclare 66 propriétés dans `m_PropInfo`. La majorité appartient aux modes `BEVEL_ON` et `UNDERLAY_ON`, qui ne sont **pas compilés** dans ce build. Les propriétés réellement lues sont les suivantes.

| Propriété | Type | Défaut | Lue par | Rôle |
|---|---|---|---|---|
| `_MainTex` | `2D` | `"white"` | pixel (`t0`, `s2`) | atlas SDF ; seul l'alpha est lu |
| `_FaceTex` | `2D` | `"white"` | pixel (`t1`, `s0`) | texture de face, optionnelle |
| `_OutlineTex` | `2D` | `"white"` | pixel (`t2`, `s1`) | texture de contour, optionnelle |
| `_FaceColor` | `Color` (HDR) | `(1,1,1,1)` | pixel | couleur de face |
| `_OutlineColor` | `Color` (HDR) | `(0,0,0,1)` | pixel | couleur de contour |
| `_GlowColor` | `Color` (HDR) | `(0,1,0,0.5)` | pixel | couleur et intensité du glow |
| `_FaceUVSpeedX/Y` | `Range` | `0` | pixel | défilement UV de `_FaceTex` |
| `_OutlineUVSpeedX/Y` | `Range` | `0` | pixel | défilement UV de `_OutlineTex` |
| `_FaceDilate` | `Range` | `0` | vertex | dilatation/érosion de la face |
| `_OutlineWidth` | `Range` | `0` | vertex + pixel | épaisseur du contour |
| `_OutlineSoftness` | `Range` | `0` | vertex + pixel | adoucissement du contour |
| `_GlowOffset` | `Range` | `0` | vertex + pixel | décalage du glow |
| `_GlowInner` | `Range` | `0.05` | pixel | taille du glow à l'intérieur |
| `_GlowOuter` | `Range` | `0.05` | vertex + pixel | taille du glow à l'extérieur |
| `_GlowPower` | `Range` | `0.75` | pixel | exposant de la décroissance |
| `_WeightNormal` | `Float` | `0` | vertex | graisse normale |
| `_WeightBold` | `Float` | `0.5` | vertex | graisse bold |
| `_ScaleRatioA` | `Float` | `1` | vertex + pixel | facteur d'échelle du contour |
| `_ScaleRatioB` | `Float` | `1` | vertex + pixel (GLOW) | facteur d'échelle du glow |
| `_ScaleRatioC` | `Float` | `1` | **jamais** | réservé au mode `UNDERLAY_ON` |
| `_MainTex` (atlas) | — | — | pixel | voir ci-dessus |
| `_VertexOffsetX/Y` | `Float` | `0` | vertex | décalage en position objet |
| `_MaskSoftnessX/Y` | `Float` | `0` | vertex | adoucissement du clip rect |
| `_ClipRect` | `Vector` | `(-32767,-32767,32767,32767)` | vertex + pixel (CLIP) | rectangle de masque |
| `_GradientScale` | `Float` | `5` | vertex | échelle du gradient SDF |
| `_ScaleX/Y` | `Float` | `1` | vertex | échelle du texte |
| `_PerspectiveFilter` | `Range` | `0.875` | vertex | correction de perspective |
| `_Sharpness` | `Range` | `0` | vertex | netteté |
| `_FaceTex_ST` | `Vector` | `(1,1,0,0)` | vertex | tiling de `_FaceTex` |
| `_OutlineTex_ST` | `Vector` | `(1,1,0,0)` | vertex | tiling de `_OutlineTex` |

### 2.2 Propriétés déclarées mais non lues

Les propriétés suivantes existent dans `m_PropInfo` mais **aucune** instruction des 16 DXBC ne les référence. Elles appartiennent aux modes non compilés ou à l'éditeur TMP.

- `BEVEL_ON` : `_Bevel`, `_BevelOffset`, `_BevelWidth`, `_BevelClamp`, `_BevelRoundness`, `_BumpMap`, `_BumpOutline`, `_BumpFace`, `_Cube`, `_ReflectFaceColor`, `_ReflectOutlineColor`, `_LightAngle`, `_SpecularColor`, `_SpecularPower`, `_Reflectivity`, `_Diffuse`, `_Ambient`, `_ShaderFlags`, `_TextureWidth`, `_TextureHeight`.
- `UNDERLAY_ON` / `UNDERLAY_INNER` : `_UnderlayColor`, `_UnderlayOffsetX`, `_UnderlayOffsetY`, `_UnderlayDilate`, `_UnderlaySoftness`, `_ScaleRatioC`.
- Divers : `_MaskCoord` (remplacé par `_ClipRect` dans cette version), `_EnvMatrixRotation` (utilisé par le C# de TMP pour construire `_EnvMatrix`, pas par le shader).

`_ShaderFlags`, `_TextureWidth`, `_TextureHeight` et `_MaskCoord` sont donc des **leurres** si on les lit dans un matériau : ils ne changent rien au rendu compilé. C'est cohérent avec le fait que `BEVEL_ON` n'a aucune variante DXBC.

### 2.3 Tags et état de passe

| Élément | Valeur | Preuve |
|---|---|---|
| Subshaders | **1** | `m_ParsedForm` |
| Passes | **1**, nom vide (`Default` implicite) | `m_ParsedForm` |
| Tags du subshader | `IGNOREPROJECTOR=true`, `QUEUE=Transparent`, `RenderType=Transparent` | `m_State.m_Tags` |
| Tags de la passe | aucun | `m_Tags` |
| File de rendu | `Transparent` → **3000** | tag `QUEUE` ; `m_CustomRenderQueue: -1` |
| `Cull` | `[_CullMode]` ; matériaux `0` → **Off** | `m_State.culling.name` |
| `ZWrite` | `0` | `m_State.zWrite` |
| `ZTest` | `[unity_GUIZTestMode]` | `m_State.zTest.name` |
| `ZClip` | `1` | `m_State.zClip` |
| Blend couleur | `One` (1) / `OneMinusSrcAlpha` (10) | `m_State.rtBlend0` |
| Blend alpha | `One` (1) / `OneMinusSrcAlpha` (10) | `m_State.rtBlend0` |
| `rtSeparateBlend` | `false` | `m_State` |
| `AlphaToMask` | `0` | `m_State` |
| `ColorMask` | `[_ColorMask]` ; matériaux `15` | `m_State.rtBlend0.colMask` |
| Stencil | `Ref [_Stencil]`, `Comp [_StencilComp]`, `Pass [_StencilOp]`, `ReadMask [_StencilReadMask]`, `WriteMask [_StencilWriteMask]` ; matériaux `0 / 8 / 0 / 255 / 255` | `m_State.stencilOp` + `m_Props` |
| `Lighting` | `Off` | `m_State.lighting: false` |
| Fallback | `TextMeshPro/Mobile/Distance Field` | `m_ParsedForm` |
| Custom editor | `TMPro.EditorUtilities.TMP_SDFShaderGUI` | `m_ParsedForm` |

> **Piège de blend** : `srcBlend` vaut `1`, c'est-à-dire `One`, **pas** `SrcAlpha` (5). Le shader écrit une couleur déjà prémultipliée (`faceColor.rgb *= faceColor.a`, puis `*= vertexAlpha`). Le blend correct est donc `Blend One OneMinusSrcAlpha`. Remplacer par `Blend SrcAlpha OneMinusSrcAlpha` assombrit le texte et divise le glow par l'alpha.

`ZTest` sérialise le **nom** `unity_GUIZTestMode`, pas une valeur : c'est le `Canvas` qui fournit la comparaison réelle. Le `Cull` dépend de `_CullMode` ; les matériaux `Tomorrow-*` valent `0` (`Off`), ce qui est indispensable pour un texte vu de dos ou dans un canvas world-space.

### 2.4 Mots-clés et variantes

Le shader déclare **11** mots-clés :

`STEREO_INSTANCING_ON`, `UNITY_SINGLE_PASS_STEREO`, `STEREO_MULTIVIEW_ON`, `STEREO_CUBEMAP_RENDER_ON`, `BEVEL_ON`, `UNDERLAY_ON`, `UNDERLAY_INNER`, `GLOW_ON`, `UNITY_UI_CLIP_RECT`, `UNITY_UI_ALPHACLIP`, `OUTLINE_ON`.

Seuls **trois** produisent des variantes compilées dans ce build :

- `GLOW_ON` (mot-clé de matériau, activé sur les 4 matériaux glow) ;
- `UNITY_UI_CLIP_RECT` (mot-clé UI, activé au runtime quand un masque est présent) ;
- `UNITY_UI_ALPHACLIP` (mot-clé UI, activé au runtime quand un alpha clip est demandé).

Les quatre mots-clés stéréo ne sont pas compilés pour la plateforme D3D11 du build. `BEVEL_ON`, `UNDERLAY_ON`, `UNDERLAY_INNER` et `OUTLINE_ON` ne sont **pas** compilés non plus, même s'ils sont déclarés. Conséquences :

- `_OutlineWidth` dessine toujours un contour, même sans `OUTLINE_ON` ; `GetColor` calcule le contour inconditionnellement.
- `_UnderlayColor`, `_Bevel`, etc. ne produisent aucun effet, quel que soit le matériau.
- Activer `OUTLINE_ON` sur un matériau ne change pas la variante : le mot-clé n'a pas de `#pragma` compilé.

Les combinaisons réellement présentes forment **8 variantes** par étape : `base`, `GLOW_ON`, `UNITY_UI_ALPHACLIP`, `GLOW_ON + UNITY_UI_ALPHACLIP`, `UNITY_UI_CLIP_RECT`, `GLOW_ON + UNITY_UI_CLIP_RECT`, `UNITY_UI_CLIP_RECT + UNITY_UI_ALPHACLIP`, et les trois ensemble. Voir § 6.

---

## 3. Constant buffers

Les slots sont **propres à chaque étape**. Le vertex et le pixel n'utilisent pas les mêmes constant buffers, et les tailles déclarées dans le DXBC (`dcl_constantbuffer`) ne couvrent que les registres réellement lus.

### 3.1 Vertex

| Slot | Nom | Taille déclarée | Membres utiles |
|---:|---|---:|---|
| `cb0` | `$Globals` | 512 | `_FaceDilate` 64, `_OutlineSoftness` 68, `_OutlineWidth` 96, `_EnvMatrix` 176 (64 o), `_WeightNormal` 356, `_WeightBold` 360, `_ScaleRatioA` 364, `_ScaleRatioB` 368, `_VertexOffsetX` 376, `_VertexOffsetY` 380, `_ClipRect` 416, `_MaskSoftnessX` 432, `_MaskSoftnessY` 436, `_GradientScale` 448, `_ScaleX` 452, `_ScaleY` 456, `_PerspectiveFilter` 460, `_Sharpness` 464, `_FaceTex_ST` 480, `_OutlineTex_ST` 496 |
| `cb1` | `UnityPerCamera` | 144 | `_WorldSpaceCameraPos` 64 (12 o), `_ScreenParams` 96 |
| `cb2` | `UnityPerDraw` | 176 | `unity_ObjectToWorld` 0 (64 o), `unity_WorldToObject` 64 (64 o) |
| `cb3` | `UnityPerFrame` | 368 | `glstate_matrix_projection` 80 (64 o), `unity_MatrixVP` 272 (64 o) |

Le vertex `dcl_constantbuffer CB0[32]` : 32 registres × 16 = 512 octets, ce qui couvre `_OutlineTex_ST` jusqu'à l'octet 512.

### 3.2 Pixel

| Slot | Nom | Taille déclarée | Membres utiles |
|---:|---|---:|---|
| `cb0` | `$Globals` | 512 | `_FaceUVSpeedX` 32, `_FaceUVSpeedY` 36, `_FaceColor` 48, `_OutlineSoftness` 68, `_OutlineUVSpeedX` 72, `_OutlineUVSpeedY` 76, `_OutlineColor` 80, `_OutlineWidth` 96, `_GlowColor` 320, `_GlowOffset` 336, `_GlowOuter` 340, `_GlowInner` 344, `_GlowPower` 348, `_ScaleRatioA` 364, `_ScaleRatioB` 368, `_ClipRect` 416 |
| `cb1` | `UnityPerCamera` | 144 | `_Time` 0 |

Tailles `dcl_constantbuffer` observées :

| Variante pixel | `CB0[n]` | Octets couverts |
|---|---:|---:|
| base | 23 | 368 |
| `GLOW_ON` | 24 | 384 |
| `UNITY_UI_ALPHACLIP` | 23 | 368 |
| `GLOW_ON + ALPHACLIP` | 24 | 384 |
| `UNITY_UI_CLIP_RECT` | 27 | 432 |
| `GLOW_ON + CLIP_RECT` | 27 | 432 |
| `CLIP_RECT + ALPHACLIP` | 27 | 432 |
| les trois | 27 | 432 |

La taille `512` de `$Globals` est la taille du cbuffer sérialisé ; `dcl_constantbuffer` ne déclare que les registres utilisés par la variante. Ne pas en déduire que `_GlowColor` n'existe pas dans la variante base : il existe dans le cbuffer, il n'est simplement pas lu.

### 3.3 Ce que le header `.asm` n'annote pas

Le header des fichiers `.asm` est généré à partir de `m_CommonParameters`. Pour ce shader, `m_CommonParameters` ne contient **que** les paramètres communs à toutes les variantes, et il est incomplet :

- le pixel ne liste que `_FaceUVSpeedX/Y`, `_FaceColor`, `_OutlineSoftness`, `_OutlineUVSpeedX/Y`, `_OutlineColor`, `_OutlineWidth`, `_ScaleRatioA` ;
- il ne liste **ni** `_GlowColor`, `_GlowOffset`, `_GlowInner`, `_GlowOuter`, `_GlowPower`, `_ScaleRatioB`, **ni** `_ClipRect`.

Pourtant le DXBC les lit :

```
// pixel GLOW_ON
mul   r0.x, cb0[21].x, cb0[23].x     // _GlowOffset * _ScaleRatioB
mad   r0.z, cb0[21].y, cb0[23].x, -cb0[21].z   // _GlowOuter*B - _GlowInner
mul   r0.x, r0.x, cb0[21].w          // * _GlowPower
dp2_sat r0.x, cb0[20].wwww, r0.xxxx  // 2 * _GlowColor.a * glow
mad   r1.xyz, cb0[20].xyzx, r0.xxxx, r1.xyzx   // rgb += _GlowColor.rgb * glowA
```

```
// pixel UNITY_UI_CLIP_RECT
add   r1.xy, -cb0[26].xyxx, cb0[26].zwzz   // _ClipRect.zw - _ClipRect.xy
```

Les offsets sont donc établis par **deux preuves convergentes** :

1. les registres lus dans le DXBC (`cb0[20]`, `cb0[21].x/.y/.z/.w`, `cb0[23].x`, `cb0[26]`) ;
2. l'ordre de déclaration de `TMPro_Properties.cginc` :

```hlsl
uniform fixed4 _GlowColor;
uniform float  _GlowOffset;
uniform float  _GlowOuter;
uniform float  _GlowInner;
uniform float  _GlowPower;
...
uniform float  _ScaleRatioA;
uniform float  _ScaleRatioB;
uniform float  _ScaleRatioC;
...
uniform float4 _ClipRect;
```

C'est cet ordre-là qui compte, **pas** l'ordre du bloc `Properties` du `.shader`. Le bloc `Properties` déclare `_GlowOffset`, `_GlowInner`, `_GlowOuter`, `_GlowPower` ; le cginc déclare `_GlowOffset`, `_GlowOuter`, `_GlowInner`, `_GlowPower`. C'est l'inversion `Inner`/`Outer` qui a produit une première erreur de lecture : dans le DXBC, `cb0[21].y` est **`_GlowOuter`** et `cb0[21].z` est **`_GlowInner`**.

---

## 4. Vertex shader

### 4.1 Entrées et sorties

Le vertex shader a deux variantes seulement : base (`25841a8b…`, 3052 octets) et `GLOW_ON` (`36fa00f2…`, 3176 octets). Les mots-clés `UNITY_UI_CLIP_RECT` et `UNITY_UI_ALPHACLIP` **ne changent pas le vertex**.

Entrées du mesh TMP (signature DXBC) :

| Registre | Sémantique | Contenu |
|---|---|---|
| `v0` | `POSITION` | position objet |
| `v1` | `NORMAL` | normale (correction de perspective) |
| `v2` | `COLOR` | couleur de vertex |
| `v3` | `TEXCOORD0` | UV d'atlas (`.xy` utilisés ; `.w` non utilisé par le shader 2022) |
| `v4` | `TEXCOORD1` | `.x` = UV face/contour **packée**, `.y` = échelle SDF avec signe bold |

Sorties :

| Registre | Sémantique | Contenu |
|---|---|---|
| `o0` | `SV_POSITION` | position clip |
| `o1` | `COLOR` | couleur de vertex inchangée |
| `o2` | `TEXCOORD0` | UV d'atlas |
| `o3` | `TEXCOORD1` | `(alphaClip, scale, bias, weight)` |
| `o4` | `TEXCOORD2` | `(mask.xy, mask.zw)` pour le clip rect |
| `o5` | `TEXCOORD3` | direction de vue pour `_EnvMatrix` |
| `o6` | `TEXCOORD5` | `(faceUV.xy, outlineUV.zw)` |

### 4.2 Formules

```hlsl
float4 vert = v.position;
vert.xy += float2(_VertexOffsetX, _VertexOffsetY);

float4 clipPos = UnityObjectToClipPos(vert);

float2 pixelSize = clipPos.w;
pixelSize /= float2(_ScaleX, _ScaleY) * abs(mul((float2x2)UNITY_MATRIX_P, _ScreenParams.xy));

float scale = rsqrt(dot(pixelSize, pixelSize));
scale *= abs(v.texcoord1.y) * _GradientScale * (_Sharpness + 1.0);

if (UNITY_MATRIX_P[3][3] == 0.0)
{
    float facing = abs(dot(UnityObjectToWorldNormal(v.normal),
                           normalize(WorldSpaceViewDir(vert))));
    scale = lerp(abs(scale) * (1.0 - _PerspectiveFilter), scale, facing);
}

float bold   = step(v.texcoord1.y, 0.0);      // 2022 : v4.y <= 0 => bold
float weight = lerp(_WeightNormal, _WeightBold, bold) / 4.0;
weight = (weight + _FaceDilate) * _ScaleRatioA * 0.5;

float alphaClip = 1.0 - _OutlineWidth * _ScaleRatioA
                      - _OutlineSoftness * _ScaleRatioA;
#if GLOW_ON
alphaClip = min(alphaClip,
                1.0 - _GlowOffset * _ScaleRatioB
                    - _GlowOuter  * _ScaleRatioB);
#endif
alphaClip = alphaClip * 0.5 - (0.5 / scale) - weight;

float bias = (0.5 - weight) + (0.5 / scale);

float4 clampedRect = clamp(_ClipRect, -2e10, 2e10);
float2 maskSoftness = float2(_MaskSoftnessX, _MaskSoftnessY);

o.param = float4(alphaClip, scale, bias, weight);
o.mask  = float4(vert.xy * 2.0 - clampedRect.xy - clampedRect.zw,
                 0.25 / (0.25 * maskSoftness + pixelSize.xy));
o.atlas = v.texcoord0.xy;
o.color = v.color;
o.viewDir = mul((float3x3)_EnvMatrix,
                _WorldSpaceCameraPos - mul(unity_ObjectToWorld, vert).xyz);

// UV face/contour : v4.x est packé sur 4096, puis normalisé sur 512.
float packed  = v.texcoord1.x;
float hi      = floor(packed / 4096.0);
float lo      = packed - 4096.0 * hi;
float2 uv     = float2(hi, lo) * 0.001953125;   // 1/512
o.textures.xy = uv * _FaceTex_ST.xy    + _FaceTex_ST.zw;
o.textures.zw = uv * _OutlineTex_ST.xy + _OutlineTex_ST.zw;
```

Points importants :

* `pixelSize` vient de `clipPos.w`, pas de la largeur de l'écran. La division par `(_ScaleX,_ScaleY) * abs(P2x2 * _ScreenParams.xy)` reproduit exactement le DXBC (`mul` puis `div`).
* `scale` est multiplié par `abs(v4.y) * _GradientScale * (_Sharpness + 1)`. Dans la source U6, c'est `abs(texcoord0.w)` ; dans le build 2022, c'est `abs(texcoord1.y)`. C'est la **différence de packing** à connaître.
* `bold = step(v4.y, 0)`. Dans le build 2022, le signe de `v4.y` porte le bold ; `v3.w` (le `.w` de l'UV d'atlas) n'est pas lu.
* `alphaClip` est calculé au vertex, pas au pixel. Le pixel se contente de `clip(A - alphaClip)`.
* `bias = 0.5 - weight + 0.5/scale` ; le pixel calcule `d = (bias - A) * scale`.
* `o4.xy = 2*pos - clipRect.xy - clipRect.zw` ; `o4.zw = 0.25 / (pixelSize + 0.25*maskSoftness)`. Ce n'est **pas** `2*pos - clipMin - clipMax` pour `zw` : la première version de la fiche confondait les deux paires.
* Le clamp `±2e10` protège des `_ClipRect` extrêmes (`-32767/32767`) sans changer le résultat visible.
* `_ClipRect` est lu même dans les variantes sans `UNITY_UI_CLIP_RECT` : le vertex n'a pas de variante de mots-clés pour le clip. Le pixel ignore `o4` si le mot-clé n'est pas actif.

### 4.3 Variante `GLOW_ON`

Le vertex glow ajoute exactement trois instructions :

```
mad r2.x, -cb0[21].x, cb0[23].x, l(1.000000)   // 1 - _GlowOffset * _ScaleRatioB
mad r2.x, -cb0[21].y, cb0[23].x, r2.x            // - _GlowOuter * _ScaleRatioB
min r1.w, r1.w, r2.x                             // alphaClip = min(alphaClip, ...)
```

C'est l'équivalent de :

```hlsl
alphaClip = min(alphaClip,
                1.0 - _GlowOffset * _ScaleRatioB
                    - _GlowOuter  * _ScaleRatioB);
```

Le `min` abaisse le seuil de clipping pour que le glow ne soit pas coupé par le `clip(A - alphaClip)` initial. Sans cette ligne, le halo extérieur serait tronqué au bord de la distance SDF.

---

## 5. Pixel shader

### 5.1 Échantillonnage

| Texture | Sampler | UV | Rôle |
|---|---|---|---|
| `_MainTex` (`t0`) | `s2` | `v2.xy` (UV d'atlas) | alpha SDF |
| `_FaceTex` (`t1`) | `s0` | `v6.xy + (_FaceUVSpeedX,_FaceUVSpeedY) * _Time.y` | face |
| `_OutlineTex` (`t2`) | `s1` | `v6.zw + (_OutlineUVSpeedX,_OutlineUVSpeedY) * _Time.y` | contour |

Le sampler de `_MainTex` est `s2`, pas `s0`. C'est volontaire dans TMP (les samplers sont assignés dans cet ordre par le matériau). `_MainTex_ST` n'est **jamais** lu : l'UV d'atlas est passée brute par le vertex. Ne pas ajouter de tiling sur `_MainTex` en croyant reproduire TMP.

### 5.2 Distance, contour et face

```hlsl
float A = _MainTex.Sample(s2, i.atlas).a;
clip(A - i.param.x);                       // alphaClip

float scale = i.param.y;
float bias  = i.param.z;
float d     = (bias - A) * scale;

float W = _OutlineWidth   * _ScaleRatioA * scale;
float S = _OutlineSoftness * _ScaleRatioA * scale;

float outlineA = sqrt(min(W, 1.0)) * saturate(d + W * 0.5);
float faceA    = 1.0 - saturate((d - W * 0.5 + S * 0.5) / (1.0 + S));

float4 face = _FaceColor;
face.rgb *= i.color.rgb;
face *= _FaceTex.Sample(s0, i.textures.xy +
                        float2(_FaceUVSpeedX, _FaceUVSpeedY) * _Time.y);
face.rgb *= face.a;

float4 outline = _OutlineColor;
outline *= _OutlineTex.Sample(s1, i.textures.zw +
                              float2(_OutlineUVSpeedX, _OutlineUVSpeedY) * _Time.y);
outline.rgb *= outline.a;

float4 c = lerp(face, outline, outlineA) * faceA;
```

Détails prouvés par le DXBC :

* `d = (v3.z - A) * v3.y`, avec `v3.z = bias` et `v3.y = scale`.
* `outlineA = sqrt(min(W,1)) * saturate(d + W*0.5)`. Le `sqrt(min(W,1))` réduit l'opacité du contour quand `W` est petit ; ce n'est pas un simple `saturate`.
* `faceA = 1 - saturate((d - W*0.5 + S*0.5) / (1 + S))`.
* `face.rgb` est prémultiplié par `face.a` **après** multiplication par `_FaceTex` et `i.color.rgb`. `face.a = _FaceColor.a * _FaceTex.a`.
* `outline.rgb` est prémultiplié par `outline.a`. `outline.a = _OutlineColor.a * _OutlineTex.a`.
* Le `lerp` se fait entre deux couleurs déjà prémultipliées, puis le résultat est multiplié par `faceA`.
* `i.color.a` (alpha de vertex) n'est **pas** dans `face.a` ; il est appliqué à la toute fin (`return c * i.color.a`).

### 5.3 Glow

```hlsl
float g = d - 0.5 * _GlowOffset * _ScaleRatioB * scale;
float t = 0.5 * scale * (g >= 0.0 ? _GlowOuter * _ScaleRatioB
                                  : _GlowInner);
float glow = sqrt(min(t, 1.0)) *
             (1.0 - pow(saturate(abs(g / (1.0 + t))), _GlowPower));
float glowA = saturate(2.0 * _GlowColor.a * glow);
c.rgb += _GlowColor.rgb * glowA;
```

Détails :

* `_GlowOffset` est multiplié par `_ScaleRatioB` **et** par `0.5`, puis par `scale` ; le signe est négatif (`g = d - ...`).
* La branche `g >= 0` utilise `_GlowOuter` ; la branche `g < 0` utilise `_GlowInner`. Les deux sont multipliées par `_ScaleRatioB`.
* `t` est multiplié par `0.5 * scale` ; `1 + t` sert de dénominateur au `g` normalisé.
* `glowA = saturate(2 * _GlowColor.a * glow)`. Le facteur 2 est produit par `dp2_sat` : `dp2((a,a),(glow,glow)) = 2*a*glow`.
* `_GlowColor.a` **est lu** ici, contrairement à [`UI/Glow`](07_ui_glow.md) où il est forcé à 0.
* `c.a` n'est pas modifié par le glow : le halo est purement additif en RGB, puis le blend prémultiplié applique `1 - c.a` à la destination.

Valeurs typiques et effet visible :

| Matériau | `_GlowColor` | `_GlowOffset` | `_GlowInner` | `_GlowOuter` | `_GlowPower` | Effet |
|---|---|---:|---:|---:|---:|---|
| `Bold Glow` | `(2, 2, 2, 0.5961)` | `-0.766` | `0.05` | `0.547` | `0.926` | halo large et saturé, proche du blanc |
| `Bold Glow Dark` | `(0.4292 ×3, 0.4235)` | `-0.074` | `0` | `0.532` | `1` | halo large mais sombre |
| `Medium Glow` | `(1, 1, 1, 0.5)` | `0` | `0` | `0.16` | `1` | halo serré, blanc |
| `Medium Glow Dark` | `(0.1745 ×3, 0.6431)` | `-0.311` | `0` | `0.4` | `1` | halo moyen, gris |

### 5.4 Clip rect

```hlsl
float2 m = saturate((_ClipRect.zw - _ClipRect.xy - abs(i.mask.xy)) * i.mask.zw);
c *= m.x * m.y;
```

Le vertex a fourni :

```hlsl
o.mask.xy = vert.xy * 2 - clampedRect.xy - clampedRect.zw;
o.mask.zw = 0.25 / (0.25 * maskSoftness + pixelSize.xy);
```

Ce n'est pas `UnityGet2DClipping` : TMP utilise sa propre formule avec `o.mask.xy` déjà combiné (`2*pos - min - max`) et `o.mask.zw` qui contient l'inverse de la taille du pixel. La formule du pixel est équivalente à :

```
m.x = saturate(((clipMax.x - clipMin.x) - |mask.x|) * mask.z)
m.y = saturate(((clipMax.y - clipMin.y) - |mask.y|) * mask.w)
```

`m` est appliqué **après** le glow, donc le halo est clippé lui aussi. C'est un point à conserver si on réimplémente : clipper avant le glow laisserait déborder le halo.

### 5.5 Alpha clip

```hlsl
clip(c.a - 0.001);   // UNITY_UI_ALPHACLIP
```

Le test porte sur `c.a` **avant** la multiplication par `i.color.a` (alpha de vertex), mais **après** `faceA` et le clip rect. Le seuil est `0.001`, pas `0.5`. Le DXBC de la variante `ALPHACLIP` seule calcule :

```
mad r0.y, r1.w, r0.x, -0.001   // faceColor.a * faceAlpha - 0.001
mul r1.xyzw, r0.xxxx, r1.xyzw  // faceColor *= faceAlpha
mul o0.xyzw, r1.xyzw, v1.wwww  // * vertexAlpha
lt / discard_nz r0.x
```

Le `discard` est émis après le calcul de la sortie mais teste bien `face.a * faceAlpha - 0.001`, pas la sortie multipliée par l'alpha de vertex.

### 5.6 Ordre complet et blend prémultiplié

Ordre net du pixel :

1. `sample _MainTex` → `A` ;
2. `clip(A - alphaClip)` (seuil SDF du vertex) ;
3. calcul de `d`, `W`, `S`, `outlineA`, `faceA` ;
4. échantillonnage de `_FaceTex` et `_OutlineTex` ;
5. `face` et `outline` prémultipliés ;
6. `lerp(face, outline, outlineA) * faceA` ;
7. glow additif (`GLOW_ON`) ;
8. clip rect (`UNITY_UI_CLIP_RECT`) ;
9. alpha clip (`UNITY_UI_ALPHACLIP`) ;
10. `* i.color.a` ;
11. blend `One / OneMinusSrcAlpha`.

La sortie est **prémultipliée**. Le blend 1/10 est donc correct et ne doit pas être remplacé par 5/10. C'est la même logique que le texte TMP standard, mais l'inverse de [`UI/Glow`](07_ui_glow.md), qui écrit une couleur non prémultipliée et utilise 5/10.

---

## 6. Variantes DXBC

### 6.1 Pixel

| Variante | Blob | DXBC | Taille | Ce qui change |
|---|---:|---|---:|---|
| base | 14 | `3372472ac8fda42e57bd364e123e6e3da3e508b92c815bfdb51ed777c995f399` | 1556 | formule de base |
| `GLOW_ON` | 15 | `0ca1d65f1289698ea5b84085bb8ece930e65d853910a4f252d20aa8dcff95c89` | 2212 | ajoute le glow |
| `UNITY_UI_ALPHACLIP` | 16 | `31094355f39305453cc3ed292a351a62bdd8c6b79bd1d29421f69073d87045aa` | 1632 | ajoute `discard` final |
| `GLOW_ON + ALPHACLIP` | 17 | `3c5722430e2b2ac3628bc45407bc4fdea9ee62fc6d916d6ce135bb783045db46` | 2288 | glow + discard |
| `UNITY_UI_CLIP_RECT` | 18 | `6f1769666a0da532b0106f987b26756b9e2d36cb35bd787bc685211e62afa849` | 1724 | ajoute le masque |
| `GLOW_ON + CLIP_RECT` | 19 | `df438491c1d2deaba48761eb127b01f9e74f20ca1b609c9a79fcc1ea627f6b0b` | 2380 | glow + masque |
| `CLIP_RECT + ALPHACLIP` | 20 | `3c92c31579ab3439127ece054709005456e731c4bde2d43c021947fc99f9a2fb` | 1800 | masque + discard |
| les trois | 21 | `7a83eb113eb9e4d887ead974852a4811abe02a1c478013d9ddb106462403316b` | 2456 | tout |

### 6.2 Vertex

| Variante | Blob | DXBC | Taille |
|---|---:|---|---:|
| base et `CLIP_RECT`/`ALPHACLIP` | 2, 4, 6, 8 | `25841a8b119e3851760d0be519f999e4bbe031c719329a9a722ade7e5819ec8b` | 3052 |
| `GLOW_ON` (toutes combinaisons) | 3, 5, 7, 9 | `36fa00f221853dac5a6130248b552687b606d6f48944573079b6903f32875ad7` | 3176 |

Le blob du shader fait `44 612` octets, avec `22` entrées : `16` DXBC (8 vertex + 8 pixel) et `6` entrées de paramètres. Les fichiers correspondants sont dans `serveur/analysis/_ui_shader_asm_annotated/TextMeshPro_Distance_Field__p0_*.asm`.

---

## 7. Matériaux retail

### 7.1 Trois familles d'assets

La famille `Tomorrow` existe en **trois copies** dans l'export. Elles ne diffèrent que par leurs GUID et, pour certaines, par l'atlas référencé ; les valeurs de matériau sont identiques.

| Famille | Font assets | Matériaux | Atlas | Usage |
|---|---|---|---|---|
| **A — canonique** | `Assets/MonoBehaviour/Tomorrow-* SDF.asset` | `Assets/Material/Tomorrow-* SDF Material.mat` | `Assets/Texture2D/Tomorrow-* SDF Atlas.png` | font assets de référence ; quelques prefabs (`BoldItalic`, `ExtraLight`, `Bold` dans `InGameFTUECanvas`) |
| **B — `_0`** | `Assets/MonoBehaviour/Tomorrow-* SDF_0.asset` | `Assets/Material/Tomorrow-* SDF Material_0.mat` | `Assets/Texture2D/Tomorrow-* SDF Atlas_0.png` | **la plus utilisée par les prefabs** : `Bold_0`, `Medium_0`, `MediumItalic_0` |
| **C — Resources** | `Assets/Resources/fonts & materials/Tomorrow-* SDF.asset` | `Assets/Resources/fonts & materials/Tomorrow-* SDF Material.mat` | `Assets/Resources/fonts & materials/Tomorrow-* SDF Atlas.png` | préchargée par `RGameInit.unity` ; non référencée par les prefabs UI |

Les atlas des trois familles sont **identiques octet pour octet** pour une même graisse :

| Graisse | Taille PNG | SHA-256 (16 premiers) |
|---|---:|---|
| Bold | 413 332 o | `88aa716ca963ed22` |
| BoldItalic | 570 678 o | `3c2e3a9fc03ec030` |
| ExtraLight | 333 527 o | `e222f5f3a4c640b6` |
| Medium | 390 606 o | `dca31c5aab23333c` |
| MediumItalic | 530 899 o | `83a2d7f41538e0b9` |

Chaque atlas est un PNG **1024 × 1024**, RGBA8 (color type 6, bit depth 8), sans mips, filtre bilinéaire, wrap clamp, `sRGBTexture: 0`. Les font assets sont statiques (`m_AtlasPopulationMode: 0`), `m_AtlasWidth/Height: 1024`, `m_AtlasPadding: 7`, `m_AtlasRenderMode: 32806`, `m_PointSize: 72`, `m_UnitsPerEM: 1000`.

### 7.2 Les dix noms logiques `Tomorrow-*`

Le shader `TextMeshPro/Distance Field` porte **43 noms logiques** de matériaux dans `_ui_material_values.json`, dont **10** commencent par `Tomorrow`. L'export contient **81 fichiers `.mat`** pour ce shader (les 43 noms + 38 variantes `_0`, `_1`, `_2`). Pour la seule famille `Tomorrow` : **13 fichiers** dans `Assets/Material` (10 noms + 3 `_0`) et **10 copies** dans `Assets/Resources/fonts & materials`.

| Nom logique | Fichier `Assets/Material` | GUID export | Mots-clés | Atlas |
|---|---|---|---|---|
| `Tomorrow-Bold SDF Material` | `Tomorrow-Bold SDF Material.mat` | `21f7dc1d0c430d441a83daa3954d0b85` | — | `14d4745b…` (`Atlas.png`) |
| `Tomorrow-Bold SDF Material_0` | `Tomorrow-Bold SDF Material_0.mat` | `b3badfc24bfc4b1448addb02d4f3e913` | — | `225aa9fa…` (`Atlas_0.png`) |
| `Tomorrow-Bold SDF Material Ability` | `Tomorrow-Bold SDF Material Ability.mat` | `55c0d94bf0fc76c4eb56f06aba05acd4` | — | `225aa9fa…` |
| `Tomorrow-Bold SDF Material Glow` | `Tomorrow-Bold SDF Material Glow.mat` | `0fed19cbbbb2a114bbb9b18877402dc4` | `GLOW_ON` | `225aa9fa…` |
| `Tomorrow-Bold SDF Material Glow Dark` | `Tomorrow-Bold SDF Material Glow Dark.mat` | `64909cc2865a7a549823f1965946c48c` | `GLOW_ON` | `225aa9fa…` |
| `Tomorrow-BoldItalic SDF Material` | `Tomorrow-BoldItalic SDF Material.mat` | `1c0fee98828fd4e4e913a6124714859a` | — | `1148cb35…` |
| `Tomorrow-ExtraLight SDF Material` | `Tomorrow-ExtraLight SDF Material.mat` | `2cc548c47bb129a479123d84b339fe51` | — | `97e4e685…` |
| `Tomorrow-Medium SDF Material` | `Tomorrow-Medium SDF Material.mat` | `77cbf33fdb74d1648aac097f4b97704a` | — | `dd1e5348…` (`Atlas.png`) |
| `Tomorrow-Medium SDF Material_0` | `Tomorrow-Medium SDF Material_0.mat` | `59c99379445e89647ac23d832e7a161e` | — | `1c94318d…` (`Atlas_0.png`) |
| `Tomorrow-Medium SDF Material Glow` | `Tomorrow-Medium SDF Material Glow.mat` | `42a6c979ee29add4998e26db49d8205b` | `GLOW_ON` | `1c94318d…` |
| `Tomorrow-Medium SDF Material Glow Dark` | `Tomorrow-Medium SDF Material Glow Dark.mat` | `7057ece71e3cf8641b0bfcd30416ecbc` | `GLOW_ON` | `1c94318d…` |
| `Tomorrow-MediumItalic SDF Material` | `Tomorrow-MediumItalic SDF Material.mat` | `ebfd986b67b2de844b4b542a27c21550` | — | `131a481d…` |
| `Tomorrow-MediumItalic SDF Material_0` | `Tomorrow-MediumItalic SDF Material_0.mat` | `9618a64e582c7de43845036b24aa8300` | — | `6c76a64c…` (`Atlas_0.png`) |

Les trois `_0` sont **identiques** aux canoniques à l'exception de `_MainTex` : même `_FaceColor`, même `_OutlineWidth`, mêmes ratios, même état de passe. Le diff YAML le prouve une fois les GUID normalisés. Les copies `Resources` sont également identiques aux canoniques à l'exception de leurs GUID d'atlas.

### 7.3 Valeurs communes

Sauf indication contraire dans le tableau § 7.4, les 13 matériaux `Tomorrow-*` partagent :

| Propriété | Valeur |
|---|---|
| `_FaceColor` | `(1, 1, 1, 1)` |
| `_OutlineColor` | `(0, 0, 0, 1)` |
| `_FaceDilate` | `0` |
| `_OutlineSoftness` | `0` |
| `_FaceUVSpeedX/Y` | `0` |
| `_OutlineUVSpeedX/Y` | `0` |
| `_ScaleRatioA` | `0.875` |
| `_ScaleRatioB` | `0.7109375` |
| `_ScaleRatioC` | `0.7109375` |
| `_GradientScale` | `8` |
| `_PerspectiveFilter` | `0.875` |
| `_WeightNormal` | `0` |
| `_WeightBold` | `0.75` |
| `_Sharpness` | `0` |
| `_TextureWidth` / `_TextureHeight` | `1024` / `1024` |
| `_ClipRect` | `(-32767, -32767, 32767, 32767)` |
| `_MaskSoftnessX/Y` | `0` |
| `_ShaderFlags` | `0` |
| `_FaceTex` / `_OutlineTex` | aucune texture (`fileID: 0`) → blanc |
| `_CullMode` | `0` (Off) |
| `_ColorMask` | `15` |
| `_Stencil` / `_StencilComp` / `_StencilOp` | `0` / `8` / `0` |
| `_StencilReadMask` / `_StencilWriteMask` | `255` / `255` |
| `m_CustomRenderQueue` | `-1` (queue 3000 du shader) |
| `m_InvalidKeywords` | `[]` |

### 7.4 Variantes glow et contour

Seuls les matériaux `Glow` activent `GLOW_ON`. `Bold Ability` n'active aucun mot-clé mais utilise `_OutlineWidth: 0.27` : le contour est dessiné par `GetColor`, indépendamment de `OUTLINE_ON`.

| Matériau | `_OutlineWidth` | `_GlowColor` | `_GlowOffset` | `_GlowInner` | `_GlowOuter` | `_GlowPower` |
|---|---:|---|---:|---:|---:|---:|
| `Tomorrow-Bold SDF Material` | `0` | `(0, 1, 0, 0.5)` | `0` | `0.05` | `0.05` | `0.75` |
| `Tomorrow-Bold SDF Material_0` | `0` | `(0, 1, 0, 0.5)` | `0` | `0.05` | `0.05` | `0.75` |
| `Tomorrow-Bold SDF Material Ability` | **`0.27`** | `(0, 1, 0, 0.5)` | `0` | `0.05` | `0.05` | `0.75` |
| `Tomorrow-Bold SDF Material Glow` | `0` | `(2, 2, 2, 0.59607846)` | `-0.766` | `0.05` | `0.547` | `0.926` |
| `Tomorrow-Bold SDF Material Glow Dark` | `0` | `(0.4292453, 0.4292453, 0.4292453, 0.42352942)` | `-0.074` | `0` | `0.532` | `1` |
| `Tomorrow-BoldItalic SDF Material` | `0` | `(0, 1, 0, 0.5)` | `0` | `0.05` | `0.05` | `0.75` |
| `Tomorrow-ExtraLight SDF Material` | `0` | `(0, 1, 0, 0.5)` | `0` | `0.05` | `0.05` | `0.75` |
| `Tomorrow-Medium SDF Material` | `0` | `(0, 1, 0, 0.5)` | `0` | `0.05` | `0.05` | `0.75` |
| `Tomorrow-Medium SDF Material_0` | `0` | `(0, 1, 0, 0.5)` | `0` | `0.05` | `0.05` | `0.75` |
| `Tomorrow-Medium SDF Material Glow` | `0` | `(1, 1, 1, 0.5)` | `0` | `0` | `0.16` | `1` |
| `Tomorrow-Medium SDF Material Glow Dark` | `0` | `(0.1745283, 0.1745283, 0.1745283, 0.6431373)` | `-0.311` | `0` | `0.4` | `1` |
| `Tomorrow-MediumItalic SDF Material` | `0` | `(0, 1, 0, 0.5)` | `0` | `0.05` | `0.05` | `0.75` |
| `Tomorrow-MediumItalic SDF Material_0` | `0` | `(0, 1, 0, 0.5)` | `0` | `0.05` | `0.05` | `0.75` |

Les matériaux **non glow** conservent `_GlowColor (0,1,0,0.5)`, `_GlowInner 0.05`, `_GlowOuter 0.05`, `_GlowPower 0.75` parce que ce sont les valeurs par défaut de TMP, mais `GLOW_ON` n'étant pas dans `m_ValidKeywords`, le bloc glow n'est pas compilé : ces valeurs n'ont aucun effet.

### 7.5 Font assets et polices

| Font asset | GUID | Matériau | Atlas |
|---|---|---|---|
| `Tomorrow-Bold SDF.asset` | `33ecb57f84ce1b64a8edf9f1a573f0eb` | `21f7dc1d…` | `14d4745b…` |
| `Tomorrow-Bold SDF_0.asset` | `4b6e9222c6b890347bdc21c7a7783bd4` | `b3badfc2…` | `225aa9fa…` |
| `Tomorrow-BoldItalic SDF.asset` | `af821d0fceca36b499d9251025f2305c` | `1c0fee98…` | `1148cb35…` |
| `Tomorrow-ExtraLight SDF.asset` | `57dc5f7a5f4a32d4fa807cb7944aca1b` | `2cc548c4…` | `97e4e685…` |
| `Tomorrow-Medium SDF.asset` | `20a94260e435efc42b6c18ff27babf18` | `77cbf33f…` | `dd1e5348…` |
| `Tomorrow-Medium SDF_0.asset` | `b6ac5d5f333bb2e439b1ff42c9577438` | `59c99379…` | `1c94318d…` |
| `Tomorrow-MediumItalic SDF.asset` | `89b74e404d442f84da5db9242f885951` | `ebfd986b…` | `131a481d…` |
| `Tomorrow-MediumItalic SDF_0.asset` | `a73582bedf2cb4d4585cbdf8bc81b5f5` | `9618a64e…` | `6c76a64c…` |

Les prefabs n'utilisent que les font assets **`_0`** pour Bold, Medium et MediumItalic :

- `Tomorrow-Bold SDF_0.asset` : **1 429** textes ;
- `Tomorrow-Medium SDF_0.asset` : **2 275** textes ;
- `Tomorrow-MediumItalic SDF_0.asset` : **170** textes.

`Tomorrow-BoldItalic SDF.asset` (canonique) est utilisée par **36** textes et `Tomorrow-ExtraLight SDF.asset` par **7** textes. C'est le piège classique : le nom « canonique » n'est pas forcément celui des prefabs ; il faut se fier au GUID référencé, pas au nom de fichier. Voir aussi [`07_donnees_et_localisation.md`](../07_donnees_et_localisation.md) § 6 et [`09_echecs_et_pieges.md`](../09_echecs_et_pieges.md) pour l'historique de cette confusion.

### 7.6 Usages dans les 131 prefabs UI

L'inventaire des 131 prefabs UI compte **4 478 composants TMP** : 4 413 `TextMeshProUGUI`, 45 `TMP_Dropdown` et 20 `TMP_InputField`. Répartition des matériaux sur ces 4 478 composants :

| Matériau | Textes |
|---|---:|
| `Tomorrow-Medium SDF Material_0` | 2 230 |
| `Tomorrow-Bold SDF Material_0` | 1 403 |
| `Goldman-Regular SDF Material_0` | 296 |
| `Tomorrow-MediumItalic SDF Material_0` | 169 |
| `NotoSans-Medium-GlobalSettings SDF Material_0` | 167 |
| aucun (`m_sharedMaterial` null) | 138 |
| `Tomorrow-BoldItalic SDF Material` | 31 |
| `Tomorrow-Bold SDF Material Ability` | 29 |
| `Tomorrow-ExtraLight SDF Material` | 7 |
| `LiberationSans SDF Material` | 2 |
| `Tomorrow-Bold SDF Material Glow` | 2 |
| `Goldman-Regular SDF Material Ability` | 1 |
| `Tomorrow-Bold SDF Material Glow Dark` | 1 |
| `Tomorrow-Medium SDF Material Glow Dark` | 1 |
| `Tomorrow-Medium SDF Material Glow` | 1 |

Sur les 138 composants sans `m_sharedMaterial`, 65 sont des `TMP_Dropdown`/`TMP_InputField` ; les 73 `TextMeshProUGUI` restants se répartissent en :

- **41** textes qui utilisent le matériau par défaut de leur police `Tomorrow-Medium SDF_0` ;
- **1** texte qui utilise une police au GUID `954febbadfb102b46b98d4d4e2d6f618` ;
- **31** textes sans police du tout (composants désactivés ou placeholders).

Les quatre matériaux glow ne servent que dans `LoadingScreen.prefab` : 5 textes au total, plus leurs copies « shadow » qui utilisent `Bold_0`/`Medium_0` et un `CanvasGroup` à alpha `0.025`.

### 7.7 Les cinq textes glow de `LoadingScreen`

| Chemin | Texte | Matériau | Taille | Alpha | Style |
|---|---|---|---:|---:|---:|
| `LoadingInfoContainer/TitleContainer/GameModeContainer/GameModeText` | `Debug Flow Match` | `Bold Glow` | 45 | 1 | 0 |
| `LoadingInfoContainer/TitleContainer/FlairPlanetText` | `<color=#909090>/ </color> DEBUG` | `Bold Glow Dark` | 24 | 0,4745098 | 0 |
| `LoadingInfoContainer/TipContainer/LoadingTipText` | texte localisé | `Medium Glow Dark` | 20 | 0,5882353 | 0 |
| `LoadingTextContainer/LoadingTextText/LoadingText` | `[PH] Loading ... ` | `Medium Glow` | 24 | 1 | 16 (bold) |
| `WaitingForPlayersContainer/Text/WaitingForPlayersText` | `<color=#ff00ffff>[LOC]</color>Empty` | `Bold Glow` | 24 | 1 | 16 (bold) |

Les copies shadow correspondantes sont dans `LoadingInfoContainerShadow`, `LoadingTextShadow` et `WaitingForPlayersContainer/TextShadow` ; elles utilisent `Bold_0`/`Medium_0` et les CanvasGroup `LoadingInfoContainerShadow` et `LoadingTextShadow` ont `m_Alpha: 0.025`. `WaitingForPlayersContainer/TextShadow/WaitingForPlayersText` a un alpha de texte de `0.050980393`. Ne pas confondre ces copies avec les textes glow : les quatre matériaux glow ne sont référencés que par les cinq textes du tableau.

Le `LoadingScreen` contient aussi quatre `Image` avec `UI_Glow_Menus` (barres et blocs animés). Ce sont des sprites `UI/Glow`, pas des textes TMP ; voir [`07_ui_glow.md`](07_ui_glow.md) § 5.2.

---

## 8. Recette de réimplémentation

### 8.1 Utiliser le shader TMP réel (recommandé)

La solution la plus fidèle est de **ne pas réécrire** ce shader : c'est le shader TMP standard. Dans un projet Unity 2022.3 ou Unity 6 :

1. installer `com.unity.textmeshpro` (ou `com.unity.ugui` en Unity 6, qui contient TMP) ;
2. utiliser `TextMeshPro/Distance Field` tel quel ;
3. créer les matériaux avec les valeurs du § 7.4 ;
4. activer `GLOW_ON` sur les quatre matériaux glow ;
5. laisser uGUI activer `UNITY_UI_CLIP_RECT` et `UNITY_UI_ALPHACLIP` au runtime ;
6. vérifier que le `Canvas` a `Additional Shader Channels = TexCoord1 | Normal | Tangent` (valeur `25`).

La source U6 `TMP_SDF.shader` + `TMPro.cginc` + `TMPro_Properties.cginc` est disponible dans `unity/ripped_2026_2_0_0_level2_u6/Assets/TextMesh Pro/Shaders/`. Elle reproduit les mêmes formules, à la différence de packing près : la version 2022 lit `texcoord1.y` pour l'échelle et le bold, la version U6 lit `texcoord0.w`.

### 8.2 Shader HLSL de référence

Le shader suivant reproduit le comportement retail pour un mesh TMP (ou un mesh qui fournit les mêmes canaux). Il est volontairement compact : les modes `BEVEL_ON` et `UNDERLAY_ON` sont omis, car ils ne sont pas compilés dans le build.

```hlsl
Shader "UI/TMP SDF Reference"
{
    Properties
    {
        [PerRendererData] _MainTex ("Font Atlas", 2D) = "white" {}
        _FaceTex ("Face Texture", 2D) = "white" {}
        _OutlineTex ("Outline Texture", 2D) = "white" {}
        [HDR] _FaceColor ("Face Color", Color) = (1,1,1,1)
        [HDR] _OutlineColor ("Outline Color", Color) = (0,0,0,1)
        [HDR] _GlowColor ("Glow Color", Color) = (0,1,0,0.5)
        _FaceUVSpeedX ("Face UV Speed X", Range(-5,5)) = 0
        _FaceUVSpeedY ("Face UV Speed Y", Range(-5,5)) = 0
        _OutlineUVSpeedX ("Outline UV Speed X", Range(-5,5)) = 0
        _OutlineUVSpeedY ("Outline UV Speed Y", Range(-5,5)) = 0
        _FaceDilate ("Face Dilate", Range(-1,1)) = 0
        _OutlineWidth ("Outline Thickness", Range(0,1)) = 0
        _OutlineSoftness ("Outline Softness", Range(0,1)) = 0
        _GlowOffset ("Glow Offset", Range(-1,1)) = 0
        _GlowInner ("Glow Inner", Range(0,1)) = 0.05
        _GlowOuter ("Glow Outer", Range(0,1)) = 0.05
        _GlowPower ("Glow Power", Range(1,0)) = 0.75
        _WeightNormal ("Weight Normal", Float) = 0
        _WeightBold ("Weight Bold", Float) = 0.5
        _ScaleRatioA ("Scale Ratio A", Float) = 1
        _ScaleRatioB ("Scale Ratio B", Float) = 1
        _VertexOffsetX ("Vertex Offset X", Float) = 0
        _VertexOffsetY ("Vertex Offset Y", Float) = 0
        _MaskSoftnessX ("Mask Softness X", Float) = 0
        _MaskSoftnessY ("Mask Softness Y", Float) = 0
        _GradientScale ("Gradient Scale", Float) = 5
        _ScaleX ("Scale X", Float) = 1
        _ScaleY ("Scale Y", Float) = 1
        _PerspectiveFilter ("Perspective Correction", Range(0,1)) = 0.875
        _Sharpness ("Sharpness", Range(-1,1)) = 0
        _ClipRect ("Clip Rect", Vector) = (-32767,-32767,32767,32767)
        _FaceTex_ST ("Face Tex ST", Vector) = (1,1,0,0)
        _OutlineTex_ST ("Outline Tex ST", Vector) = (1,1,0,0)
        _StencilComp ("Stencil Comparison", Float) = 8
        _Stencil ("Stencil ID", Float) = 0
        _StencilOp ("Stencil Operation", Float) = 0
        _StencilWriteMask ("Stencil Write Mask", Float) = 255
        _StencilReadMask ("Stencil Read Mask", Float) = 255
        _CullMode ("Cull Mode", Float) = 0
        _ColorMask ("Color Mask", Float) = 15
    }

    SubShader
    {
        Tags
        {
            "Queue" = "Transparent"
            "IgnoreProjector" = "True"
            "RenderType" = "Transparent"
        }

        Stencil
        {
            Ref [_Stencil]
            Comp [_StencilComp]
            Pass [_StencilOp]
            ReadMask [_StencilReadMask]
            WriteMask [_StencilWriteMask]
        }

        Cull [_CullMode]
        ZWrite Off
        Lighting Off
        ZTest [unity_GUIZTestMode]
        Blend One OneMinusSrcAlpha
        ColorMask [_ColorMask]

        Pass
        {
            CGPROGRAM
            #pragma target 3.0
            #pragma vertex vert
            #pragma fragment frag
            #pragma shader_feature __ GLOW_ON
            #pragma multi_compile __ UNITY_UI_CLIP_RECT
            #pragma multi_compile __ UNITY_UI_ALPHACLIP

            #include "UnityCG.cginc"
            #include "UnityUI.cginc"

            sampler2D _MainTex;
            sampler2D _FaceTex;
            sampler2D _OutlineTex;
            float4 _FaceTex_ST;
            float4 _OutlineTex_ST;
            fixed4 _FaceColor;
            fixed4 _OutlineColor;
            fixed4 _GlowColor;
            float _FaceUVSpeedX, _FaceUVSpeedY;
            float _OutlineUVSpeedX, _OutlineUVSpeedY;
            float _FaceDilate;
            float _OutlineWidth, _OutlineSoftness;
            float _GlowOffset, _GlowInner, _GlowOuter, _GlowPower;
            float _WeightNormal, _WeightBold;
            float _ScaleRatioA, _ScaleRatioB;
            float _VertexOffsetX, _VertexOffsetY;
            float _MaskSoftnessX, _MaskSoftnessY;
            float _GradientScale;
            float _ScaleX, _ScaleY;
            float _PerspectiveFilter;
            float _Sharpness;
            float4 _ClipRect;

            struct appdata_t
            {
                float4 vertex    : POSITION;
                float3 normal    : NORMAL;
                float4 color     : COLOR;
                float4 texcoord0 : TEXCOORD0;
                float2 texcoord1 : TEXCOORD1;
            };

            struct v2f
            {
                float4 pos      : SV_POSITION;
                float4 color    : COLOR;
                float2 atlas    : TEXCOORD0;
                float4 param    : TEXCOORD1;
                float4 mask     : TEXCOORD2;
                float3 viewDir  : TEXCOORD3;
                float4 textures : TEXCOORD5;
            };

            v2f vert (appdata_t v)
            {
                v2f o;
                float4 vert = v.vertex;
                vert.xy += float2(_VertexOffsetX, _VertexOffsetY);

                float4 clipPos = UnityObjectToClipPos(vert);
                o.pos = clipPos;

                float2 pixelSize = clipPos.w;
                pixelSize /= float2(_ScaleX, _ScaleY) *
                             abs(mul((float2x2)UNITY_MATRIX_P, _ScreenParams.xy));

                float scale = rsqrt(dot(pixelSize, pixelSize));
                scale *= abs(v.texcoord1.y) * _GradientScale * (_Sharpness + 1.0);

                if (UNITY_MATRIX_P[3][3] == 0.0)
                {
                    float facing = abs(dot(UnityObjectToWorldNormal(v.normal),
                                           normalize(WorldSpaceViewDir(vert))));
                    scale = lerp(abs(scale) * (1.0 - _PerspectiveFilter), scale, facing);
                }

                float bold   = step(v.texcoord1.y, 0.0);
                float weight = lerp(_WeightNormal, _WeightBold, bold) / 4.0;
                weight = (weight + _FaceDilate) * _ScaleRatioA * 0.5;

                float alphaClip = 1.0 - _OutlineWidth * _ScaleRatioA
                                      - _OutlineSoftness * _ScaleRatioA;
                #if GLOW_ON
                alphaClip = min(alphaClip,
                                1.0 - _GlowOffset * _ScaleRatioB
                                    - _GlowOuter  * _ScaleRatioB);
                #endif
                alphaClip = alphaClip * 0.5 - (0.5 / scale) - weight;
                float bias = (0.5 - weight) + (0.5 / scale);

                float4 clampedRect = clamp(_ClipRect, -2e10, 2e10);
                float2 softness = float2(_MaskSoftnessX, _MaskSoftnessY);
                o.mask = float4(vert.xy * 2.0 - clampedRect.xy - clampedRect.zw,
                                0.25 / (0.25 * softness + pixelSize.xy));

                o.param = float4(alphaClip, scale, bias, weight);
                o.atlas = v.texcoord0.xy;
                o.color = v.color;
                o.viewDir = mul((float3x3)_EnvMatrix,
                                _WorldSpaceCameraPos - mul(unity_ObjectToWorld, vert).xyz);

                float packed = v.texcoord1.x;
                float hi = floor(packed / 4096.0);
                float lo = packed - 4096.0 * hi;
                float2 uv = float2(hi, lo) * 0.001953125;
                o.textures.xy = uv * _FaceTex_ST.xy + _FaceTex_ST.zw;
                o.textures.zw = uv * _OutlineTex_ST.xy + _OutlineTex_ST.zw;
                return o;
            }

            float4 frag (v2f i) : SV_Target
            {
                float A = tex2D(_MainTex, i.atlas).a;
                clip(A - i.param.x);

                float scale = i.param.y;
                float bias  = i.param.z;
                float d     = (bias - A) * scale;

                float W = _OutlineWidth * _ScaleRatioA * scale;
                float S = _OutlineSoftness * _ScaleRatioA * scale;
                float outlineA = sqrt(min(W, 1.0)) * saturate(d + W * 0.5);
                float faceA    = 1.0 - saturate((d - W * 0.5 + S * 0.5) / (1.0 + S));

                float4 face = _FaceColor;
                face.rgb *= i.color.rgb;
                face *= tex2D(_FaceTex, i.textures.xy +
                              float2(_FaceUVSpeedX, _FaceUVSpeedY) * _Time.y);
                face.rgb *= face.a;

                float4 outline = _OutlineColor;
                outline *= tex2D(_OutlineTex, i.textures.zw +
                                 float2(_OutlineUVSpeedX, _OutlineUVSpeedY) * _Time.y);
                outline.rgb *= outline.a;

                float4 c = lerp(face, outline, outlineA) * faceA;

                #if GLOW_ON
                float g = d - 0.5 * _GlowOffset * _ScaleRatioB * scale;
                float t = 0.5 * scale * (g >= 0.0 ? _GlowOuter * _ScaleRatioB
                                                  : _GlowInner);
                float glow = sqrt(min(t, 1.0)) *
                             (1.0 - pow(saturate(abs(g / (1.0 + t))), _GlowPower));
                c.rgb += _GlowColor.rgb * saturate(2.0 * _GlowColor.a * glow);
                #endif

                #if UNITY_UI_CLIP_RECT
                float2 m = saturate((_ClipRect.zw - _ClipRect.xy
                                     - abs(i.mask.xy)) * i.mask.zw);
                c *= m.x * m.y;
                #endif

                #if UNITY_UI_ALPHACLIP
                clip(c.a - 0.001);
                #endif

                return c * i.color.a;
            }
            ENDCG
        }
    }
    Fallback "TextMeshPro/Mobile/Distance Field"
}
```

Deux variables manquent dans ce snippet par rapport au shader réel : `_EnvMatrix` et `_WorldSpaceCameraPos` sont fournies par `UnityCG.cginc`/le renderer ; si vous compilez hors TMP, déclarez `float4x4 _EnvMatrix;` et utilisez `_WorldSpaceCameraPos` tel quel. Le snippet suppose aussi que le mesh fournit `texcoord1` (canal `TexCoord1` du canvas).

### 8.3 Réglages Unity / canvas

1. **Canvas** : `Additional Shader Channels = TexCoord1 | Normal | Tangent` (`m_AdditionalShaderChannelsFlag: 25`). Sans `TexCoord1`, TMP ne reçoit pas `v4.x/v4.y` et le texte est invisible ou mal échelonné. Sans `Normal`, la correction de perspective et `_EnvMatrix` sont fausses.
2. **Font asset** : `Tomorrow-* SDF_0.asset` pour Bold/Medium/MediumItalic, `Tomorrow-BoldItalic SDF.asset` et `Tomorrow-ExtraLight SDF.asset` pour les autres. Ne pas mélanger un font asset `_0` avec un matériau canonique : l'atlas ne correspondrait pas.
3. **Matériau** : `TextMeshPro/Distance Field`, `_MainTex` = atlas du font asset, `_FaceColor` blanc, `_OutlineColor` noir, `_GlowColor` selon le tableau § 7.4, `GLOW_ON` sur les variantes glow.
4. **Texte** : `m_fontColor` (alpha compris) est passé dans la couleur de vertex ; il multiplie la sortie finale. Pour un texte glow à alpha 0,47, mettre l'alpha dans `m_fontColor`, pas dans `_GlowColor.a` (qui contrôle l'intensité du halo, pas l'opacité du texte).
5. **Masque** : un `RectMask2D`/`Mask` active `UNITY_UI_CLIP_RECT` et fournit `_ClipRect`. Le shader 2022 n'utilise pas `_UIMaskSoftnessX/Y` ; seules `_MaskSoftnessX/Y` comptent.
6. **Alpha clip** : `_UseUIAlphaClip`/le réglage TMP active `UNITY_UI_ALPHACLIP`. Le seuil est `0.001`.

### 8.4 Validation rapide

* Le matériau doit avoir `_MainTex` = l'atlas du font asset (1024×1024), pas une texture blanche.
* `_ScaleRatioA` ≈ `0.875`, `_ScaleRatioB` ≈ `0.7109375`, `_GradientScale` = `8`.
* Le blend doit être `One / OneMinusSrcAlpha` (1/10), `ZWrite 0`, `Cull Off`.
* Le texte doit être prémultiplié : si le bord des glyphes est sombre, vérifier qu'on n'a pas utilisé `SrcAlpha/OneMinusSrcAlpha`.
* Le glow doit déborder : si le halo est coupé net, vérifier `alphaClip = min(..., 1 - _GlowOffset*B - _GlowOuter*B)` dans le vertex et l'ordre glow → clip rect.
* Le contour doit être visible avec `_OutlineWidth: 0.27` même sans `OUTLINE_ON`.
* `_GlowColor.a` doit être lu (facteur 2) ; ne pas le remplacer par 0 comme dans `UI/Glow`.

---

## 9. Pièges et limites

1. **Le `.shader` exporté est un aplat.** `Assets/Shader/TextMeshPro_Distance Field.shader` contient les 66 propriétés puis un `SubShader` `//DummyShaderTextExporter` avec `Tags { "RenderType"="Opaque" }`, `LOD 200` et un simple `_MainTex.Sample`. Il ne contient ni `Blend`, ni `ZWrite`, ni la formule SDF. Ne jamais le compiler tel quel pour juger du rendu.
2. **Le blend est 1/10, pas 5/10.** `One/OneMinusSrcAlpha` + sortie prémultipliée. C'est l'inverse de `UI/Glow` (5/10, sortie non prémultipliée). Une inversion produit un texte trop sombre et un glow divisé par l'alpha.
3. **`_GlowColor.a` est lu ici.** Le pixel fait `dp2_sat(cb0[20].wwww, glow.xxxx)` = `saturate(2 * _GlowColor.a * glow)`. Dans `UI/Glow`, `_GlowColor.a` est forcé à 0. Ne pas généraliser l'un à l'autre.
4. **`_GlowInner` et `_GlowOuter` sont inversés dans le bloc `Properties`.** Le cginc déclare `_GlowOffset`, `_GlowOuter`, `_GlowInner`, `_GlowPower` ; le bloc `Properties` déclare `_GlowOffset`, `_GlowInner`, `_GlowOuter`, `_GlowPower`. Le DXBC lit `.y` = `_GlowOuter` et `.z` = `_GlowInner`. Utiliser l'ordre du cginc pour le layout, pas celui du bloc `Properties`.
5. **Le bold 2022 est dans `texcoord1.y`, pas `texcoord0.w`.** La source U6 utilise `texcoord0.w` ; le DXBC 2022 utilise `v4.y` (TEXCOORD1) pour `abs(scale)` et `step(v4.y, 0)`. Un shader copié de U6 sur un mesh 2022 donnera un bold et une échelle faux.
6. **`_MainTex_ST` n'est pas lu.** L'UV d'atlas est passée brute. Ajouter un tiling sur `_MainTex` décale le texte.
7. **`OUTLINE_ON`, `BEVEL_ON`, `UNDERLAY_ON`, `UNDERLAY_INNER` ne sont pas compilés.** `_OutlineWidth` dessine toujours un contour ; `_Bevel`, `_UnderlayColor`, `_ShaderFlags`, `_TextureWidth/Height` ne changent rien. Ne pas perdre de temps à les animer.
8. **Les mots-clés UI ne sont pas dans les matériaux.** `m_ValidKeywords` ne contient que `GLOW_ON` pour les 4 matériaux glow ; `UNITY_UI_CLIP_RECT` et `UNITY_UI_ALPHACLIP` sont activés par uGUI au runtime. Chercher ces mots-clés dans les `.mat` ne prouve pas qu'ils ne sont pas utilisés.
9. **Le header `.asm` n'annote pas `_GlowColor` ni `_ClipRect`.** `m_CommonParameters` est partiel. Les offsets `cb0[20]`, `cb0[21]`, `cb0[23].x`, `cb0[26]` sont prouvés par les instructions et l'ordre du cginc, pas par le header. Ne pas conclure que le layout est faux parce que le nom manque.
10. **Les trois familles d'assets ne sont pas interchangeables.** Les GUID des font assets `_0` (`4b6e9222…`, `b6ac5d5f…`, `a73582be…`) diffèrent des canoniques (`33ecb57f…`, `20a94260…`, `89b74e40…`). Un matériau `_0` avec une police canonique pointe vers un autre atlas. Voir [`09_echecs_et_pieges.md`](../09_echecs_et_pieges.md).
11. **Les copies `Resources` ne sont pas celles des prefabs.** Elles sont préchargées par `RGameInit.unity` et ont leurs propres GUID. Les prefabs référencent la famille A/B. Ne pas « corriger » un prefab en pointant vers `Resources/fonts & materials`.
12. **Les 31 textes sans police et les 41 textes à matériau nul.** Ne pas conclure que le matériau par défaut est cassé : 41 `TextMeshProUGUI` utilisent le matériau par défaut de `Tomorrow-Medium SDF_0`, et 31 n'ont pas de police (placeholders). Le total de 138 composants sans `m_sharedMaterial` inclut 65 dropdowns/input fields.
13. **Le `LoadingScreen` a deux couches de texte.** Les copies shadow ont un `CanvasGroup` à `0.025` et des matériaux `_0` non glow ; seuls les cinq textes du § 7.7 portent un matériau glow. Le nom `LoadingTextAnim` apparaît quatre fois (deux textes, deux `Image` `UI/Glow`), mais seuls deux sont des textes glow.
14. **Le bloom n'est pas dans le shader.** Les valeurs HDR `(2,2,2)` du `Bold Glow` saturent à blanc sans bloom. La `UI Camera` a `EnableBloom: 0` dans son compositing ; un bloom ajouté en reconstruction changera l'aspect.
15. **Les `m_NameIndices` ne donnent pas le layout.** La table `m_NameIndices` (39 entrées) est triée par nom et ne porte pas de sémantique d'offset. Le layout se lit dans `m_CommonParameters` + les registres DXBC + l'ordre du cginc.

---

## 10. Annexe — preuves et fichiers

### 10.1 Hashes et tailles

Voir § 6 pour les 8 pixel et les 2 vertex. Le shader a `blob_size: 44 612`, `blob_entries: 22`, `dxbc_entries: 16`, `m_ProgramMask: 6`, `gpuProgramID: 40362`, `m_ShaderIsBaked: true`.

### 10.2 Commandes de reproduction

```powershell
cd 'E:\Battle Aces (Beta)\work\serveur\analysis'

# état de la passe + variantes + hashes
python -u -c "import json; d=json.load(open('_ui_shader_asm_index.json',encoding='utf-8')); print(json.dumps(d['shaders']['TextMeshPro/Distance Field'],ensure_ascii=False,indent=1))"

# désassemblage (écrit les .asm TMP)
python -u _ui_shader_disasm.py

# valeurs des matériaux TMP
python -u _ui_material_values.py
```

Après `_ui_shader_disasm.py`, relancer `python -u _ui_ssu_param_blobs.py --index --annotate` pour restaurer les annotations SSU, comme indiqué dans le [README](README.md).

### 10.3 Fichiers liés

| Fiche | Contenu |
|---|---|
| [01_pipeline_et_compositing.md](01_pipeline_et_compositing.md) | caméra UI, canvas world-space, custom passes |
| [06_ssu_sprite_shaders.md](06_ssu_sprite_shaders.md) | halos et effets des boutons/cadres (`GUI SSU`) |
| [07_ui_glow.md](07_ui_glow.md) | halo additif plat `UI/Glow` ; blend 5/10 et `_GlowColor.a` ignoré |
| [09_materiaux_et_valeurs.md](09_materiaux_et_valeurs.md) | valeurs exactes de tous les matériaux |
| [10_recettes_hlsl_et_shadergraph.md](10_recettes_hlsl_et_shadergraph.md) | recettes transverses |
| [12_pieges_et_limites.md](12_pieges_et_limites.md) | journal des pièges |
| [`../07_donnees_et_localisation.md`](../07_donnees_et_localisation.md) § 6 | polices Tomorrow, GUID et familles d'assets |
| [`../09_echecs_et_pieges.md`](../09_echecs_et_pieges.md) | confusion GUID de police |

Le shader `TextMeshPro/Distance Field` ne dépend pas de HDRP : il n'utilise ni `ShaderVariablesGlobal`, ni les passes HDRP. Il ne dépend que de `$Globals`, `UnityPerCamera`, `UnityPerDraw` et `UnityPerFrame`, et s'affiche aussi bien dans un canvas HDRP que dans un canvas Built-in.
