# 05 — `SG_UiMinimap` : minimap et brouillard de guerre

**Fiche source** : `Shader Graphs/SG_UiMinimap`, bundle `c072a1a956f8f9f33c43dc30422eafb5`.

**Matériau** : `UI_MinimapFOW` (file 3000), utilisé par le HUD en jeu.

**Rôle** : afficher la minimap (sprite) et appliquer le brouillard de guerre (`_FOWImage`) en multipliant l'alpha par un masque de visibilité. Le shader est un `HDUnlitSubTarget` standard ; toute la logique métier est dans deux textures et un paramètre de flou.

---

## 1. Identité

| Élément | Valeur |
|---|---|
| Cible Shader Graph | `HDUnlitSubTarget` |
| Sous-shaders | 2 : index 0 avec 5 passes, index 1 vide (tags seuls) |
| Passes | `ShadowCaster`, `META`, `MotionVectors`, `DepthForwardOnly`, `ForwardOnly` |
| Passe utile | `ForwardOnly` (index 4) |
| Mots-clés | 14, dont `_SURFACE_TYPE_TRANSPARENT`, `_ENABLE_FOG_ON_TRANSPARENT` |
| Propriétés déclarées | 49 |
| Matériau | `UI_MinimapFOW` |
| File de rendu | `3000` |
| Blend | `_SrcBlend: 1`, `_DstBlend: 10` (alpha) |
| `ZWrite` | `0` |
| `ZTest` | `4` (`LEqual`) |
| Mots-clés du matériau | `_SURFACE_TYPE_TRANSPARENT`, `_ENABLE_FOG_ON_TRANSPARENT` |

Le sous-shader 1 est vide : il ne déclare que les tags HDRP. Toute la matière est dans le sous-shader 0.

---

## 2. Textures et propriétés utiles

| Propriété | Type | Valeur `UI_MinimapFOW` | Rôle |
|---|---|---|---|
| `_MainTex` | Texture2D | non assignée | sprite de minimap, fourni par le `Graphic` |
| `_FOWImage` | RenderTexture | `MinimapFogOfWar` | masque de brouillard |
| `_Color` | Color | `(1, 1, 1, 1)` | teinte |
| `_UV_Tile_Offset` | Vector | `(1, 1, 0, 0)` | échelle UV (`xy`) ; `zw` inutilisé |
| `_MipBlur` | Range 0–1 | `1` | mélange net ↔ flou du brouillard |
| `_EmissionColor` | Color | `(1, 1, 1, 1)` | non lue par la variante UI |
| `_RenderQueueType` | Float | `4` | transparence |
| `_SurfaceType` | Float | `1` | transparent |
| `_SrcBlend` / `_DstBlend` | Float | `1` / `10` | alpha classique |
| `_ZWrite` | Float | `0` | pas d'écriture profondeur |
| `_ZTestDepthEqualForOpaque` | Float | `4` | `LEqual` |

Les 40 autres propriétés sont des états HDRP sérialisés mais non lus par la variante active.

### 2.1 `_FOWImage`

`MinimapFogOfWar` est une `RenderTexture` asset du projet, pas une texture importée :

| Propriété | Valeur |
|---|---|
| Taille | `256 × 256` |
| Mips | oui (`m_MipMap: 1`, `m_GenerateMips: 1`) |
| Filtrage | bilinéaire |
| Wrap | clamp (`1`) |
| Format couleur | `8` |
| sRGB | `0` (linéaire) |
| Anti-aliasing | `1` |
| Dimension | 2D |

Les mips sont indispensables : le shader échantillonne trois niveaux (0, 1, 2). Sans mips, `_MipBlur` n'a aucun effet.

Aucun prefab, scène ou asset sérialisé ne référence le GUID de cette RenderTexture (`23ac192175d0f694f99e50906ca3d24e`) : elle est assignée par code à l'exécution. Le matériau `MinimapFogOfWar.mat` et le shader `Hidden/MinimapFogOfWar` existent séparément ; le shader caché écrit la texture avec `_MinimapFogColor`.

**Vérifié par UnityPy le 01/11** : l'asset existe bien dans les bundles, en **deux copies** identiques — `8e675ab2882c5c16dacec2b050003038.bundle` (`path_id 111`) et `c072a1a956f8f9f33c43dc30422eafb5.bundle` (`path_id -3123105119653790497`). Les deux ont exactement les réglages du tableau (256×256, mips, format `8`, `sRGB: 0`, AA 1, bilinéaire, clamp). L'absence de référence sérialisée vient de l'export AssetRipper, pas d'un asset manquant.

---

## 3. Algorithme

Le shader a deux variantes compilées utiles, selon les mots-clés du matériau.

### 3.1 Variante de base (sans `_SURFACE_TYPE_TRANSPARENT`)

DXBC `b3e31de7…`, fichier `_ui_shader_asm_annotated/Shader_Graphs_SG_UiMinimap__p4_pixel_base_b3e31de7.asm`.

```hlsl
float2 uv = IN.uv * _UV_Tile_Offset.xy;
float3 col = SAMPLE_TEXTURE2D(_MainTex, sampler_MainTex, uv).rgb
           * _Color.rgb
           * IN.color.rgb;
col *= _DeExposureMultiplier;          // cb0[179].w
float alpha = _OffScreenRendering ? 0.0 : 1.0;
return float4(col, alpha);
```

Cette variante **n'utilise pas `_FOWImage`**. Elle ne sert pas au rendu retail : le matériau active `_ENABLE_FOG_ON_TRANSPARENT` et `_SURFACE_TYPE_TRANSPARENT`, donc c'est la variante suivante qui s'exécute.

### 3.2 Variante transparente avec brouillard (celle du retail)

DXBC `0e40568d…`, fichier `Shader_Graphs_SG_UiMinimap__p4_pixel__SURFACE_TYPE_TRANSPARENT-_ENABLE_FOG_ON_TRANSPARENT_0e40568d.asm`.

```hlsl
// 1. Couleur de minimap
float2 uv = IN.uv * _UV_Tile_Offset.xy;
float4 col = SAMPLE_TEXTURE2D(_MainTex, sampler_MainTex, uv)
           * _Color
           * IN.color;

// 2. Brouillard de guerre : trois niveaux de mip
float2 fowUV = IN.uv;                  // UV non multipliées par _UV_Tile_Offset
float mip0 = SAMPLE_TEXTURE2D_LOD(_FOWImage, sampler_FOWImage, fowUV, 0).a;
float mip1 = SAMPLE_TEXTURE2D_LOD(_FOWImage, sampler_FOWImage, fowUV, 1).a;
float mip2 = SAMPLE_TEXTURE2D_LOD(_FOWImage, sampler_FOWImage, fowUV, 2).a;

float sharp = saturate(mip0 * 100.0);          // masque binaire
float blurred = saturate(mip1 + mip2);         // masque lissé
float fow = lerp(sharp, blurred, _MipBlur);

// 3. Application
col.a *= fow;
col.rgb *= _DeExposureMultiplier;

// 4. Prémultiplication si file transparente (0, 1 ou 4)
if (_RenderQueueType == 0 || _RenderQueueType == 1 || _RenderQueueType == 4)
    col.rgb *= col.a;

// 5. Brouillard HDRP standard (passe ForwardOnly transparente)
col.rgb = ApplyHDRPFog(col.rgb, positionWS);
return col;
```

Points importants :

- **le brouillard ne colore pas** : il multiplie l'alpha. Une zone non explorée devient transparente, pas noire ;
- le UV du brouillard est l'UV brute, **sans** `_UV_Tile_Offset` ; seul le sprite de minimap est mis à l'échelle ;
- `_MipBlur = 1` sélectionne entièrement la version floue (`mip1 + mip2`), ce qui adoucit les bords de la zone révélée ;
- `mip0 × 100` sature immédiatement : la version nette est binaire (0 ou 1) ;
- la prémultiplication n'est appliquée que pour les files transparentes ; avec `_RenderQueueType = 4` elle l'est.

### 3.3 Pourquoi trois mips ?

Un seul mip 0 donnerait un bord net et crénelé. La somme des mips 1 et 2 donne un dégradé large. `_MipBlur` permet de régler le compromis sans recalculer la texture. C'est un flou « gratuit » qui exploite la chaîne de mips générée par la RenderTexture.

---

## 4. Le brouillard côté production

`Hidden/MinimapFogOfWar` est un shader séparé, avec deux propriétés :

| Propriété | Valeur par défaut |
|---|---|
| `_MainTex` | blanc |
| `_MinimapFogColor` | `(0, 1, 0, 1)` |

L'export est un aplat (`//DummyShaderTextExporter`), mais les noms prouvent son rôle : il écrit la visibilité dans `MinimapFogOfWar`. Le matériau `MinimapFogOfWar.mat` associé n'a aucune texture assignée et une file `-1`.

La chaîne retail est donc :

```
FogOfWarOverlayPass (caméra joueur)  ──►  RenderTexture MinimapFogOfWar 256²
                                                     │
                                        SG_UiMinimap (UI_MinimapFOW)
                                                     │
                                                     ▼
                                        Image de minimap dans le HUD
```

`FogOfWarOverlayPass` fait partie des custom passes du jeu absentes de HDRP 17.6 (voir `Documentation/HDRP/06_hdrp_et_rendu.md`). Pour une reconstruction, il faut soit réimplémenter la passe, soit écrire directement dans la RenderTexture depuis le code de jeu.

---

## 5. Recette de réimplémentation

### 5.1 HLSL

```hlsl
TEXTURE2D(_MainTex);       SAMPLER(sampler_MainTex);
TEXTURE2D(_FOWImage);      SAMPLER(sampler_FOWImage);
float4 _Color;
float4 _UV_Tile_Offset;
float _MipBlur;

float4 Frag(Varyings i) : SV_Target
{
    float4 col = SAMPLE_TEXTURE2D(_MainTex, sampler_MainTex, i.uv * _UV_Tile_Offset.xy)
               * _Color * i.color;

    float mip0 = SAMPLE_TEXTURE2D_LOD(_FOWImage, sampler_FOWImage, i.uv, 0).a;
    float mip1 = SAMPLE_TEXTURE2D_LOD(_FOWImage, sampler_FOWImage, i.uv, 1).a;
    float mip2 = SAMPLE_TEXTURE2D_LOD(_FOWImage, sampler_FOWImage, i.uv, 2).a;

    float fow = lerp(saturate(mip0 * 100.0), saturate(mip1 + mip2), _MipBlur);
    col.a *= fow;
    col.rgb *= _DeExposureMultiplier;
    col.rgb *= col.a;              // file transparente
    return col;
}
```

### 5.2 Shader Graph

1. `UV` → `Multiply` par `_UV_Tile_Offset.xy` → `Sample Texture 2D` sur `_MainTex`.
2. `Multiply` par `_Color` et `Vertex Color`.
3. `Sample Texture 2D LOD` sur `_FOWImage` avec `LOD = 0`, `1`, `2` (trois nœuds), lire le canal **A**.
4. `mip0 × 100` → `Saturate` ; `mip1 + mip2` → `Saturate` ; `Lerp` avec `_MipBlur`.
5. `Multiply` l'alpha de la couleur par ce masque.
6. `Multiply` RVB par `_DeExposureMultiplier`, puis par l'alpha.
7. Blend `Alpha`, `ZWrite Off`, `ZTest LEqual`, file 3000.

### 5.3 Si vous n'avez pas de RenderTexture

Vous pouvez cuire le brouillard dans le canal alpha du sprite de minimap. Dans ce cas, `_MipBlur` et `_FOWImage` disparaissent ; le rendu est net, sans dégradé. Pour retrouver le rendu retail, générez une texture 256² avec mips et échantillonnez-la comme ci-dessus.

---

## 6. Pièges

- **Ne pas confondre `_MainTex` et `_FOWImage`.** Dans la variante transparente, `_MainTex` est lié à `t2` et `_FOWImage` à `t3` ; dans la variante de base, `_MainTex` est `t0` et `_FOWImage` n'est pas lié. Un binding fixe « t0 = MainTex » est faux pour la variante retail.
- **Le brouillard multiplie l'alpha, il ne teinte pas.** Si vous peignez du noir, vous obtenez une minimap assombrie au lieu d'une zone masquée.
- **`_MipBlur = 1` n'est pas « net »** : c'est l'inverse, c'est le maximum de flou.
- **Sans mips, `_MipBlur` est sans effet** et les échantillons LOD 1/2 renvoient le mip 0.
- **`_UV_Tile_Offset` ne s'applique qu'au sprite**, pas au brouillard.
- **La RenderTexture est linéaire (`sRGB: 0`)** : ne la convertissez pas en sRGB lors de l'échantillonnage.
- **Le shader caché `Hidden/MinimapFogOfWar` n'est pas le shader d'affichage** : il produit la texture, il ne la dessine pas.

---

## 7. Vérification

- Avec `_MipBlur = 0`, le bord de la zone révélée doit être net et binaire.
- Avec `_MipBlur = 1`, il doit être progressif sur plusieurs pixels.
- Une zone non explorée doit laisser voir le fond (alpha 0), pas un rectangle noir.
- La minimap doit rester alignée sur le monde : `_UV_Tile_Offset` à `(1,1)` ne doit rien décaler.
- La couleur doit être identique au sprite multiplié par `_Color` (blanc) et la couleur de vertex.
