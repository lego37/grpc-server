# 04 — `SG_UI_Portrait` : portraits d'ace composités

**Fiche source** : `Shader Graphs/SG_UI_Portrait`, bundle `c072a1a956f8f9f33c43dc30422eafb5`.

**Matériaux** : 49 (48 portraits = 12 identités × 4 émotions, plus `Banner_Ghosts_01`).

**Rôle** : composer en un seul draw un portrait d'ace à partir de sept textures (fond, personnage, effets, effets de fond, deux textures de distorsion, masque d'opacité), avec distorsion, glitch, aberration chromatique, scanlines, pulsation et bruit procédural.

C'est le shader UI le plus complexe du build. La description ci-dessous suit l'ordre exact du pixel shader `bc55afb1…` (440 lignes d'assembleur).

---

## 1. Identité

| Élément | Valeur |
|---|---|
| Cible Shader Graph | `HDCanvasSubTarget` |
| Sous-shaders | 1 |
| Passe | `Default` (index 0) |
| Blend | `SrcAlpha` / `OneMinusSrcAlpha` (source 5, destination 10) |
| `ZWrite` | `0` |
| `ZTest` | `[unity_GUIZTestMode]` |
| `Cull` | `Off` |
| File de rendu | `3000` |
| Propriétés déclarées | 63, dont 25 réellement lues par le pixel shader |
| Textures | 7 |

Le shader écrit une couleur **prémultipliée** (`o0.rgb = alpha × couleur`, `o0.w = alpha`) tout en utilisant un blend alpha classique. C'est volontaire : l'alpha est appliqué deux fois, ce qui assombrit les bords et donne un contour net.

---

## 2. Layout `UnityPerMaterial`

Le fragment lie `cb1` (432 octets, 25 membres). Les offsets sont prouvés par `m_CommonParameters` ; les trous (16–80, 352–368) correspondent à des `_MainTex_ST` et à des membres non lus.

| Offset | Taille | Membre | Rôle |
|---:|---:|---|---|
| 0 | 16 | `_BackgroundMult` | multiplicateur RVB du fond |
| 80 | 4 | `_Parallex_Movement` | parallaxe horizontale (0 dans tous les matériaux) |
| 96 | 16 | `_Background_Tint` | teinte du fond + force |
| 112 | 16 | `_Effect_Tint` | teinte des effets + force |
| 128 | 4 | `_Zoom` | zoom des UV de fond et d'ace |
| 132 | 4 | `_Effect_Pulse` | amplitude de pulsation |
| 136 | 4 | `_Effect_Noise` | amplitude du bruit procédural |
| 140 | 4 | `_Scanline_Intensity` | intensité des scanlines |
| 144 | 8 | `_Ace_Offset` | décalage UV du personnage |
| 152 | 4 | `_CA_Thickness` | épaisseur de l'aberration chromatique |
| 156 | 4 | `_CA_Strength` | intensité de l'aberration |
| 160 | 4 | `_Effect_Noise_Speed` | vitesse du bruit (0,01 partout) |
| 164 | 4 | `_Effect_Opacity` | opacité des effets (1 partout) |
| 176 | 16 | `_AceMult` | multiplicateur RVB de l'ace |
| 192 | 16 | `_EffectMult` | multiplicateur RVB des effets |
| 208 | 16 | `_UVDefault_Ace` | `xy` = échelle, `zw` = offset des UV d'ace |
| 224 | 16 | `_UVDefault_BG` | `xy` = échelle, `zw` = offset des UV de fond |
| 256 | 16 | `_BGFXMult` | multiplicateur RVB des effets de fond |
| 272 | 4 | `_BGFX_Opacity` | opacité des effets de fond |
| 288 | 16 | `_CA_Center_Offset` | centre de l'aberration (`xy`) et offset de recentrage (`zw`) |
| 336 | 4 | `_Distortion` | amplitude de la distorsion d'écran |
| 340 | 4 | `_Glitch` | amplitude du glitch |
| 344 | 4 | `_Distortion_FX_Only` | 1 = distorsion appliquée aux effets seulement |
| 348 | 4 | `_Background_Effects_Distance` | parallaxe des effets de fond |
| 368 | 4 | `_Opacity_Mask_Intensity` | force du masque d'opacité |

Les membres 16–79 et 352–367 ne sont pas lus : ce sont `_MainTex_ST`, `_Effect_Layer_ST`, etc.

---

## 3. Textures

| Slot | Nom | Taille | Contenu |
|---|---|---:|---|
| `t0` | `_Background` | 1024² | fond du portrait |
| `t1` | `_Ace` | 1024² | personnage détouré |
| `t2` | `_Effect_Layer` | 1024² | couche d'effets (énergie, particules) |
| `t3` | `_Background_Effects` | 1024² | effets derrière le personnage |
| `t4` | `_ScreenDistortion` | 256² | champ de distorsion (`UV_distort_sub2`, partagé) |
| `t5` | `_GlitchDistortion` | 256² | planche 4×4 de motifs de glitch (`UV_glitch_sub`, partagée) |
| `t6` | `_Effect_Opacity_Mask` | 1024² | masque d'opacité des effets |

Deux textures de distorsion sont **partagées par tous les portraits** : `UV_glitch_sub` et `UV_distort_sub2`. Le relief vient des textures `*_BG`, `*_FG`, `*_FX`, `*_BX`, `*_OD` propres à chaque identité et émotion.

Toutes les textures de portrait sont en 1024×1024, format 10 ou 12 (BC7 / BC5 selon l'asset). Elles ne sont pas dans les atlas UI : ce sont des assets séparés du bundle `393d50e2…`.

---

## 4. Algorithme

### 4.1 Vue d'ensemble

```
UV de base (v1)
   │
   ├─► distorsion écran (t4) + glitch (t5) ──► UV déformée
   │                                            │
   │        ┌───────────────────────────────────┤
   │        ▼                                   ▼
   │   UV de l'ace                          UV du fond
   │        │                                   │
   │        ▼                                   ├─► t0 _Background ──► teinte ──► RVB
   │   bruit procédural ──► t2 _Effect_Layer    └─► t3 _Background_Effects × _BGFXMult
   │        │
   │        ├─► aberration chromatique (2e tap t2)
   │        ├─► pulsation + scanlines
   │        └─► composition FX
   │
   ▼
composition : effets + fond + ace ──► teinte vertex ──► alpha prémultiplié
```

### 4.2 Distorsion d'écran et glitch

```hlsl
// Deux échantillons de distorsion, UV fixes
float2 uvScreenDist = uv + float2(0, _Time.y * 0.05);
float2 dScreen = tex2D(_ScreenDistortion, uvScreenDist).xy;

// Planche de glitch 4×4, 10 images/s
float frame = round(_Time.y * 10.0);
float cellX = frac(round(frame) * 0.25) * 4.0;
float cellY = 3.0 - round(round(frame) * 0.25);
float4 g0 = tex2D(_GlitchDistortion, (uv + float2(cellX, cellY)) * 0.25);

float2 uvDist = uv + _Distortion * dScreen + _Glitch * g0.xy;
if (_Distortion_FX_Only > 0) uvDist = uv;   // fond et ace non déformés
```

`_ScreenDistortion` défile verticalement à `0,05 × temps`. Le glitch est un atlas 4×4 parcouru à 10 images par seconde ; le motif change donc toutes les 0,1 s.

### 4.3 UV de l'ace et bruit procédural

```hlsl
float2 uvAce = _Zoom * _UVDefault_Ace.xy * uvDist
             + _UVDefault_Ace.zw
             + _Ace_Offset.xy
             + (_Parallex_Movement.xx * 0.25) + (0.5 - 0.5 * _Zoom);

// Deuxième échantillon de glitch, aligné sur l'UV de l'ace
float2 uvGlitch2 = (uvAce + float2(cellX, cellY)) * 0.25;
float4 g1 = tex2D(_GlitchDistortion, uvGlitch2);

float2 uvFx = uvAce + _Distortion * tex2D(_ScreenDistortion, uv).xy
                    + _Glitch * g1.xy;
if (_Distortion_FX_Only > 0) uvFx = uvAce;

// Bruit procédural : hash entier par cellule, interpolation
uvFx = uvFx + _Effect_Noise * noise2D(uvFx + _Time.y * _Effect_Noise_Speed);
```

Le bruit n'est pas une texture : c'est un hash entier (LCG `× 0x41c64e6d`, `× 0x27d4eb2d`) calculé sur une grille 512×512, avec interpolation bicubique et repli (`wrap`) à 0,5. Il déforme l'UV de la couche d'effets de quelques millièmes.

### 4.4 Couleur des effets

```hlsl
float4 fx = tex2D(_Effect_Layer, uvFx);

// Teinte
fx.rgb = lerp(fx.rgb, _Effect_Tint.rgb, _Effect_Tint.a);

// Passage RVB → TSV → RVB avec _EffectMult appliqué entre les deux
float3 fxHsv = rgb2hsv(fx.rgb * _EffectMult.rgb);
float3 fxRgb = hsv2rgb(fxHsv) * fx.a;

// Aberration chromatique : deuxième échantillon décalé radialement
float2 d = uvFx - _CA_Center_Offset.xy;
float2 uvCA = uvFx + d * dot(d, d) * _CA_Thickness + _CA_Center_Offset.zw;
float4 fxCA = tex2D(_Effect_Layer, uvCA);

// Franges : la différence des deux échantillons est convertie en teinte
float3 fringe = hsv2rgb(rgb2hsv(fx.rgb - fxCA.rgb));
fringe = (fringe * 1.5 + 1.0) * fx.a * _CA_Strength;
```

Points importants :

- l'aberration n'est pas un simple décalage de canaux : elle compare deux échantillons et colorise leur **différence** via une conversion TSV ;
- `_CA_Thickness` peut être négatif (`Portrait_023_Mad` : −0,92), ce qui inverse le décalage ;
- si `_CA_Strength = 0`, la frange est nulle : c'est le cas de 44 portraits sur 49.

### 4.5 Pulsation et scanlines

```hlsl
float pulse = 1.0 - _Effect_Pulse * saturate(sin(_Time.y));
float scan  = frac((uv.y - 0.000873 * uv.x) * 64.0 + _Time.y);
scan = 1.0 - saturate(abs(frac(scan * 2.0 - 1.0) - 0.5) * 2.0);
float alphaFx = pulse + _Scanline_Intensity * scan;
```

La pulsation utilise `sin(temps)` saturé, donc une respiration à la fréquence de `_Time`. Les scanlines sont 64 lignes horizontales défilantes, légèrement inclinées (pente `−0,000873`), avec un anticrénelage par dérivées.

### 4.6 Fond, effets de fond et composition

```hlsl
// Fond
float2 uvBg = uvDist * _Zoom * _UVDefault_BG.xy
            + _UVDefault_BG.zw
            + _Parallex_Movement * 0.25
            + (0.5 - 0.5 * _Zoom);

// Effets de fond : parallaxe amplifiée
float2 uvBgFx = uvDist * _Zoom * _UVDefault_BG.xy
              + _UVDefault_BG.zw
              + _Parallex_Movement * _Background_Effects_Distance
              + (0.5 - 0.5 * _Zoom);

float4 bg   = tex2D(_Background, uvBg);
float4 bgFx = tex2D(_Background_Effects, uvBgFx) * _BGFXMult;

bg.rgb = lerp(bg.rgb, _Background_Tint.rgb, _Background_Tint.a);
bg.rgb = hsv2rgb(rgb2hsv(bg.rgb)) * bg.a;   // aller-retour TSV
bg.rgb = bg.rgb * _BackgroundMult.rgb
       + bgFx.rgb * _BGFXMult.rgb * abs(_BGFX_Opacity);

// Ace
float4 ace = tex2D(_Ace, uvAce);
float3 col = lerp(bg.rgb, ace.rgb * _AceMult.rgb, ace.a);

// Masque d'opacité des effets
float mask = tex2D(_Effect_Opacity_Mask, uvAce).r;
float fxOpacity = _Effect_Opacity;             // 1 dans tous les matériaux
if (_Effect_Opacity < 1)
    fxOpacity += (1 - _Effect_Opacity) * 2 * (mask - 0.5) * _Opacity_Mask_Intensity;

col += fx.rgb * alphaFx * fxOpacity;
float alpha = saturate(bg.a * fxOpacity + ace.a) * IN.color.a;
return float4(col * IN.color.rgb * alpha, alpha);
```

Quand `_Effect_Opacity = 1` (tous les matériaux du build), le masque `t6` **n'a aucun effet** : la branche n'est pas prise. `Portrait_020` et `Portrait_022` possèdent pourtant une texture `_OD` ; elle reste inutilisée avec les valeurs actuelles.

### 4.7 Ce que fait réellement chaque bloc TSV

Les conversions RVB→TSV→RVB sont des aller-retours : la teinte est extraite puis reconstruite à l'identique. Elles servent de point d'insertion pour `_EffectMult` (multiplication par canal avant conversion) et pour la différence d'aberration. Ne cherchez pas un « virage de palette » : le rendu final conserve la teinte de la texture, modulée par les multiplicateurs et les teintes.

---

## 5. Valeurs par matériau

### 5.1 Constantes (49 matériaux)

| Propriété | Valeur |
|---|---|
| `_BackgroundMult` | `(1, 1, 1, 0)` |
| `_AceMult` | `(1, 1, 1, 0)` |
| `_EffectMult` | `(1, 1, 1, 0)` |
| `_BGFXMult` | `(1, 1, 1, 1)` sauf `Portrait_022_Mad` `(1, 0,78, 0,75, 1)` |
| `_BGFX_Opacity` | `1` |
| `_Ace_Offset` | `(0, 0, 0, 0)` |
| `_Parallex_Movement` | `0` |
| `_Zoom` | `1` |
| `_Effect_Opacity` | `1` |
| `_Opacity_Mask_Intensity` | `1` |
| `_Effect_Noise_Speed` | `0,01` |

### 5.2 Paramètres qui varient

| Propriété | Valeurs rencontrées |
|---|---|
| `_UVDefault_Ace` | `(0,80–0,82, idem, 0,04–0,14, 0,12–0,18)` |
| `_UVDefault_BG` | `(0,82, 0,82, 0,00–0,10, 0,16–0,18)` |
| `_Background_Tint` | 11 valeurs, dont `(2,67, 2,67, 2,67, 0)` pour `Banner_Ghosts_01` |
| `_Effect_Tint` | `(1,1,1,0)` sauf `Portrait_020_Mad` `(1, 0, 0, 0,35)` |
| `_CA_Center_Offset` | `(0,50, 0,50)`, `(0,50, 0,56)`, `(0,45, 0,55)`, `(0,50, 0,29)` |
| `_CA_Strength` | `0`, `0,3`, `0,56`, `7,29` |
| `_CA_Thickness` | `−0,92`, `0`, `1`, `1,14`, `1,92` |
| `_Scanline_Intensity` | `0`, `0,034`, `0,047`, `0,115`, `0,138`, `0,453` |
| `_Effect_Pulse` | `0`, `0,088`, `0,125`, `0,319`, `0,359`, `0,701`, `0,738` |
| `_Effect_Noise` | `0`, `0,0028`, `0,0063` |
| `_Distortion` | `0`, `0,224` |
| `_Glitch` | `0`, `0,122` |
| `_Distortion_FX_Only` | `0`, `1` |
| `_Background_Effects_Distance` | `0,304` à `0,981` |

### 5.3 Portraits notables

| Matériau | Particularité |
|---|---|
| `Portrait_016_Default` / `_Happy` | CA 7,29 / épaisseur 1,14 / pulsation 0,701 |
| `Portrait_016_Mad` | CA et pulsation remises à 0 : variante « calme » |
| `Portrait_016_Special` | CA 0 mais épaisseur 1,14 conservée |
| `Portrait_020_*` | CA 0,56 / épaisseur 1,92 / scanlines 0,138 / pulsation 0,359 / distance BGFX 0,304 |
| `Portrait_020_Special` | scanlines réduites à 0,034 |
| `Portrait_023_Mad` | CA 7,29 / épaisseur **négative** −0,92 |
| `Portrait_NP1_*` | glitch 0,122 / bruit 0,0063 / pulsation 0,738 / FX-only 1 |
| `Portrait_014_*` | FX-only 1 (la distorsion ne touche que les effets) |
| `Banner_Ghosts_01` | pas d'ace ni de masque ; fond teinté à 2,67 ; distorsion 0,224 ; scanlines 0,453 |

Les quatre émotions d'une même identité partagent les mêmes paramètres sauf exceptions ci-dessus. Les différences visuelles viennent surtout des textures `_FG`, `_FX`, `_BX`, `_OD`.

### 5.4 `Banner_Ghosts_01`

Ce n'est pas un portrait : c'est une bannière d'arrière-plan qui réutilise le shader.

- aucune texture `_Ace` ni `_Effect_Opacity_Mask` ;
- `_UVDefault_Ace = _UVDefault_BG = (1,1,0,0)` : UV bruts ;
- `_Background_Tint = (2,67, 2,67, 2,67, 0)` : teinte HDR qui surexpose le fond ;
- `_Distortion = 0,224`, `_Scanline_Intensity = 0,453`, `_CA_Strength = 0,3`, `_Effect_Noise = 0,0028` ;
- `_Background_Effects_Distance = 0,5` ;
- file 3000, comme les portraits.

---

## 6. Recette de réimplémentation

### 6.1 Version HLSL simplifiée mais fidèle

```hlsl
float4 Frag(Varyings i) : SV_Target
{
    float2 uv = i.uv;
    float t = _Time.y;

    // --- distorsion ---
    float2 dScreen = SAMPLE_TEXTURE2D(_ScreenDistortion, sampler_ScreenDistortion, uv + float2(0, t * 0.05)).xy;
    float frame = round(t * 10.0);
    float2 cell = float2(frac(round(frame) * 0.25) * 4.0, 3.0 - round(round(frame) * 0.25));
    float4 g0 = SAMPLE_TEXTURE2D(_GlitchDistortion, sampler_GlitchDistortion, (uv + cell) * 0.25);
    float2 uvDist = uv + _Distortion * dScreen + _Glitch * g0.xy;
    if (_Distortion_FX_Only > 0) uvDist = uv;

    // --- UV ace ---
    float2 uvAce = _Zoom * _UVDefault_Ace.xy * uvDist
                 + _UVDefault_Ace.zw + _Ace_Offset.xy
                 + 0.5 - 0.5 * _Zoom;
    float4 g1 = SAMPLE_TEXTURE2D(_GlitchDistortion, sampler_GlitchDistortion, (uvAce + cell) * 0.25);
    float2 uvFx = uvAce + _Distortion * dScreen + _Glitch * g1.xy;
    if (_Distortion_FX_Only > 0) uvFx = uvAce;
    uvFx += _Effect_Noise * Noise2D(uvFx + t * _Effect_Noise_Speed);

    // --- effets ---
    float4 fx = SAMPLE_TEXTURE2D(_Effect_Layer, sampler_Effect_Layer, uvFx);
    fx.rgb = lerp(fx.rgb, _Effect_Tint.rgb, _Effect_Tint.a);
    float3 fxBase = fx.rgb * fx.a;

    float2 d = uvFx - _CA_Center_Offset.xy;
    float2 uvCA = uvFx + d * dot(d, d) * _CA_Thickness + _CA_Center_Offset.zw;
    float4 fxCA = SAMPLE_TEXTURE2D(_Effect_Layer, sampler_Effect_Layer, uvCA);
    float3 fringe = saturate(1.5 * (fx.rgb - fxCA.rgb) + 1.0) * fx.a * _CA_Strength;

    float pulse = 1.0 - _Effect_Pulse * saturate(sin(t));
    float scan = frac((uv.y - 0.000873 * uv.x) * 64.0 + t);
    scan = 1.0 - saturate(abs(frac(scan * 2.0 - 1.0) - 0.5) * 2.0);
    float alphaFx = saturate(pulse + _Scanline_Intensity * scan);

    // --- fond ---
    float2 uvBg = uvDist * _Zoom * _UVDefault_BG.xy + _UVDefault_BG.zw + 0.5 - 0.5 * _Zoom;
    float2 uvBgFx = uvDist * _Zoom * _UVDefault_BG.xy + _UVDefault_BG.zw
                  + _Parallex_Movement * _Background_Effects_Distance + 0.5 - 0.5 * _Zoom;
    float4 bg = SAMPLE_TEXTURE2D(_Background, sampler_Background, uvBg);
    float4 bgFx = SAMPLE_TEXTURE2D(_Background_Effects, sampler_Background_Effects, uvBgFx);
    bg.rgb = lerp(bg.rgb, _Background_Tint.rgb, _Background_Tint.a);
    float3 colBg = bg.rgb * _BackgroundMult.rgb
                 + bgFx.rgb * _BGFXMult.rgb * abs(_BGFX_Opacity) * bgFx.a;

    // --- ace ---
    float4 ace = SAMPLE_TEXTURE2D(_Ace, sampler_Ace, uvAce);
    float3 col = lerp(colBg, ace.rgb * _AceMult.rgb, ace.a);

    // --- composition ---
    col += (fxBase * alphaFx + fringe) * _Effect_Opacity;
    float alpha = saturate(bg.a + bgFx.a + ace.a) * i.color.a;
    return float4(col * i.color.rgb * alpha, alpha);
}
```

Les blocs TSV intermédiaires sont omis : avec les multiplicateurs à 1 et les teintes neutres, ils sont neutres. Les conserver est nécessaire si vous voulez reproduire exactement `_EffectMult` ou `_BackgroundMult` non neutres.

### 6.2 Version Shader Graph

1. `UV` → `Split`/`Combine` pour les offsets.
2. `Time` → `Multiply 0.05` → `Add` au `V` de l'UV → `Sample Texture 2D` sur `_ScreenDistortion`.
3. `Time × 10` → `Round` → `× 0.25` → `Fraction` / `Round` → construire les deux composantes de cellule → `Add` à l'UV → `× 0.25` → `Sample Texture 2D` sur `_GlitchDistortion`.
4. `Lerp`/`Multiply`/`Add` pour `uvDist`, puis `Sample Texture 2D` sur `_Background`, `_Background_Effects`, `_Ace`.
5. Bruit : nœud `Simple Noise` (ou un `Custom Function` recopiant le hash LCG) → `Multiply _Effect_Noise` → `Add` à `uvFx`.
6. Aberration : `Distance`/`Dot` → `Multiply _CA_Thickness` → `Add` à l'UV → deuxième `Sample Texture 2D` ; soustraire les deux couleurs → `Multiply _CA_Strength`.
7. Pulsation : `Time` → `Sine` → `Saturate` → `Multiply _Effect_Pulse` → `One Minus`.
8. Scanlines : `UV.y × 64 + Time` → `Fraction` → `× 2 − 1` → `Absolute` → `One Minus Saturate` → `Multiply _Scanline_Intensity`.
9. Composition finale : `Add` des couches, `Multiply` par la couleur de vertex, **puis** par l'alpha (prémultiplication).
10. Blend `Alpha`, `ZWrite Off`, `ZTest = unity_GUIZTestMode`, file 3000.

---

## 7. Pièges

- **Ne pas oublier la prémultiplication finale.** Le blend est `SrcAlpha/OneMinusSrcAlpha` : sans `col * alpha`, les bords sont deux fois plus clairs que dans le retail.
- **Le masque `t6` ne sert à rien avec `_Effect_Opacity = 1`.** Ne perdez pas de temps à le reproduire si vous gardez cette valeur.
- **`_Distortion_FX_Only` inverse la logique des UV** : quand il vaut 1, le fond et l'ace utilisent l'UV brute, seule la couche d'effets est déformée.
- **Le glitch est un atlas 4×4**, pas un bruit continu : si vous échantillonnez `UV_glitch_sub` avec l'UV brute, vous obtenez une mosaïque visible.
- **`_CA_Thickness` négatif** inverse le décalage ; ne clampz pas sa valeur.
- **Le bruit est un hash entier**, pas une texture : une `Simple Noise` de Shader Graph donne un rendu plus lisse et plus lent.
- **Ne pas utiliser `_MainTex`** : le shader en déclare une mais aucune texture n'est assignée ; le motif vient des sept slots ci-dessus.
- **Les textures de distorsion sont partagées** : ne les dupliquez pas par portrait, elles sont identiques pour les 49 matériaux.

---

## 8. Vérification

- Un portrait `Default` doit être statique à part la pulsation (`_Effect_Pulse`) et les scanlines éventuelles.
- `Portrait_NP1_*` doit scintiller : glitch 0,122 et bruit 0,0063.
- `Portrait_016_Default` doit avoir une frange colorée marquée (CA 7,29).
- `Banner_Ghosts_01` doit être surexposé (teinte 2,67) et sans personnage.
- Avec `_CA_Strength = 0`, aucune frange ne doit apparaître.
- Avec `_Scanline_Intensity = 0`, aucune ligne horizontale ne doit apparaître.
