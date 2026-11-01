# 06 — Sprite Shaders Ultimate : `GUI SSU` et `Additive SSU`

**But** : permettre de réécrire le rendu des sprites UI SSU sans deviner les constant buffers, les mots-clés ni l'ordre des opérations. Cette fiche est la référence pour les 26 matériaux `UI_AddColor_*` du menu et les 2 matériaux additifs.

**Périmètre** : build `37822`, Unity `2022.3.40f1`, HDRP `17.6.0`, bundle Addressables `2fa2b6e70fed51f3d26c422052c7443a.bundle`. Les deux shaders sont exportés dans `ripped_2026_2_0_0` mais leur code source est un aplat (`//DummyShaderTextExporter`) : tout ce qui suit vient de `m_ParsedForm`, des `Material`, des parameter blobs et du bytecode DXBC.

**Sources** :

| Fichier | Contenu | Fiabilité |
|---|---|---|
| `serveur/analysis/_ui_ssu_param_blobs.json` | layouts exacts par sous-programme (nom, offset, dimension) | **prouvé** par le format binaire et recoupé avec le DXBC |
| `serveur/analysis/_ui_shader_asm_index.json` | index v3 : variantes, `parameter_blob`, `constant_buffers` | **prouvé** |
| `serveur/analysis/_ui_shader_asm_annotated/*.asm` | DXBC annoté avec les offsets exacts | **prouvé** |
| `serveur/analysis/_ui_material_values.json` | valeurs des 28 matériaux | **prouvé** |
| `serveur/analysis/_ui_visual_inventory.json` | nombre de références par matériau | **prouvé** |

**Validation** : les 1 100 accès `cbN[reg]` des pixel shaders SSU sont couverts par les layouts extraits (0 non couvert). Les 70 sous-programmes annotés sont listés dans l'index ; les deux variantes sans constant buffer (blob 70) sont les seules non annotées.

---

## 1. Pourquoi ces shaders comptent

Les SSU ne sont pas des shaders de post-traitement : ce sont les shaders de sprite qui dessinent les bordures, les fonds de boutons, les grilles, les portraits de récompense et les icônes de ligue. Dans les 131 prefabs UI :

| Matériau | Références | Variante |
|---|---:|---|
| `UI_AddColor_MenuButtonsBorder` | 155 | AddColor + Ping |
| `UI_AddColor_ButtonCorners` | 56 | AddColor |
| `UI_AddColor_White` | 55 | AddColor + InnerOutline + Ping |
| `UI_AddColor_UIGrid` | 36 | AddColor + Ping + Shine + Hologram |
| `UI_AddColor_MenuButtonsBg` | 31 | AddColor |
| `UI_AddColor_UnlockUnitPostGame_Bright` | 24 | Ping |
| `UI_AddColor_UnlockIconReward` | 11 | AddColor + Glitch + Hologram |

Les 26 matériaux `GUI SSU` totalisent 1 334 références ; les 2 matériaux `Additive SSU` en totalisent 6. Ce sont donc les shaders UI les plus utilisés du build, avant les ShaderGraphs de portrait et de flou.

Caractéristiques communes :

| Propriété | `GUI SSU` | `Additive SSU` |
|---|---:|---:|
| Propriétés déclarées | 483 | 474 |
| Mots-clés déclarés | 122 | 120 |
| Subshaders | 1 | 1 |
| Passes | 1 (`Default`) | 1 |
| File de rendu | `Transparent` 3000 | `Transparent` 3000 |
| `Cull` | Off | Off |
| `ZWrite` | 0 | 0 |
| `ZTest` | `unity_GUIZTestMode` | `LEqual` (4) |
| Mélange couleur | `SrcAlpha` / `OneMinusSrcAlpha` | `SrcAlpha` / `One` |
| Mélange alpha | `One` / `OneMinusSrcAlpha` | `One` / `OneMinusSrcAlpha` |

Le mélange alpha de `GUI SSU` n'est **pas** `SrcAlpha/OneMinusSrcAlpha` : Unity sépare les canaux et utilise `One` pour la source alpha. Cela n'a d'effet que si la cible de rendu écrit l'alpha (canvas HDRP en mode compositing), mais il faut le reproduire pour un portage fidèle.

---

## 2. Sélection de la variante

### 2.1 Mots-clés et sous-programmes

Le shader compile un sous-programme par combinaison de mots-clés. Les mots-clés de matériau ne sont pas la liste complète : Unity ajoute `_SHADERSPACE_UV`, `_SHADERFADING_NONE`, et éventuellement `UNITY_UI_ALPHACLIP` / `UNITY_UI_CLIP_RECT`. Les 28 matériaux utilisés n'ont aucun mot-clé `UNITY_UI_*` : les variantes `UNITY_UI_ALPHACLIP` existent dans le shader mais ne sont pas utilisées par les prefabs UI.

Les variantes réellement compilées pour `GUI SSU` sont :

| Blob | Mots-clés de fonctionnalité | Matériaux représentatifs |
|---:|---|---|
| 70 | *(base)* | aucun matériau direct |
| 71 | Shine + Brightness | `UI_AddColor_LeagueIcon` |
| 72 | Ping | `UI_AddColor_PlayButtonPulse`, `UI_AddColor_UnlockUnitPostGame_Bright` |
| 73 | AddColor | `UI_AddColor_ButtonCorners`, `UI_AddColor_MenuButtonsBg`, `UI_AddColor_BackgroundWhite` |
| 74 | Shine | `UI_AddColor_UnlockCosmeticShine` |
| 75 | AddColor + Shine | `UI_AddColor_UnlockIconShine` |
| 76 | Hologram | `UI_AddColor_UnlockEmotePostGame` |
| 77 | AddColor + Glitch + Hologram | `UI_AddColor_UnlockIconReward` |
| 78 | AddColor + InnerOutline | `UI_AddColor_Blue`, `UI_AddColor_Orange` |
| 79 | AddColor + Glitch + Hologram + Pixelate | `UI_AddColor_PlayButtonStatic`, `UI_AddColor_UnlockUnitPostGame` |
| 80 | Hologram + Saturation + Pixelate | `UI_AddColor_UnlockCosmeticPostGame` |
| 81 | AddColor + Ping | `UI_AddColor_MenuButtonsBorder`, `UI_AddColor_WhitePlayButton`, `UI_AddColor_ProgressBarGlow` |
| 82 | AddColor + Ping + Shine + Hologram | `UI_AddColor_UIGrid` |
| 83 | AddColor + InnerOutline + Ping | `UI_AddColor_White`, `UI_AddColor_*Team`, `UI_AddColor_YellowWin` |

Les blobs 70 à 83 sont dupliqués en 15 variantes `UNITY_UI_ALPHACLIP` (mêmes layouts, DXBC différent : un `clip` est ajouté). L'index les référence par le même `parameter_blob`. Les variantes `UNITY_UI_CLIP_RECT` utilisent 14 blobs supplémentaires (84 à 97), identiques aux précédents plus `_ClipRect` à l'offset 64 ; les variantes `CLIP_RECT + ALPHACLIP` réutilisent ces blobs 84 à 97.

Pour `Additive SSU` :

| Blob | Mots-clés | Matériaux |
|---:|---|---|
| 16 | base / `_SINEGLOWMASKTOGGLE_ON` | `UI_AddColor_LeagueIcon_Glow` |
| 17 | Ping + SineScale + AddColor | `UI_AddColor_LeagueIconStarburst` |

Le mot-clé `_SINEGLOWMASKTOGGLE_ON` compile **exactement le même DXBC** que la base, dans le vertex comme dans le pixel (`b3a47a50` / `cea958d3`). L'effet `_SineGlowMask` n'est donc pas implémenté dans cette variante du shader ; voir § 9.5.

### 2.2 Pourquoi les offsets changent

Chaque variante a son propre *parameter blob*. Le packing des constantes est refait par variante : une propriété peut être à l'offset 128 dans la variante AddColor seule et à 256 dans la variante AddColor + Glitch + Hologram. **Ne jamais réutiliser un offset d'une variante sur une autre.** Le layout exact est dans `_ui_ssu_param_blobs.json`, et chaque `.asm` annoté porte son propre en-tête.

Le pixel shader n'a pas de `m_CommonParameters` : Unity laisse ce bloc vide et référence le layout par `m_PlayerSubPrograms[3][i].m_ParameterBlobIndices[3][i]`. C'est la raison pour laquelle les tentatives précédentes basées sur `m_NameIndices` ou sur `m_CommonParameters` donnaient des offsets faux.

---

## 3. Entrées et sortie du shader

### 3.1 Vertex shader

Le vertex shader est identique pour toutes les variantes `GUI SSU` (`9c4d5192`), et presque identique pour `Additive SSU` (`b3a47a50`, `ec3ea27e`, `1bd5065f`, `ed54759a`). Il reçoit :

| Entrée | Contenu |
|---|---|
| `v0` | position objet |
| `v1` | couleur de vertex (couleur du `Image` / `SpriteRenderer`, alpha inclus) |
| `v2` | UV |

Il écrit :

| Sortie | Contenu |
|---|---|
| `o0` | position clip |
| `o1` | `v1 * _Color` (la teinte du matériau est appliquée **ici**) |
| `o2` | UV |
| `o3` | position écran normalisée (utilisée par les effets de scanline) |
| `o4` | position monde |
| `o5` | position objet |

Conséquence : `_Color` n'est pas relu dans le pixel shader pour la couleur de base. Si on réécrit le shader, il faut soit multiplier la couleur de vertex par `_Color` dans le vertex, soit remplacer `v1` par `v1 * _Color` dans le pixel. Le résultat est identique, mais l'alpha de `_Color` intervient.

`Additive SSU` ajoute dans le vertex la fonction `SineScale` :

```hlsl
float p = 0.5 + 0.5 * sin(_Time.y * _SineScaleFrequency);
float2 scale = p * _SineScaleFactor.xy;
positionOS.xy += positionOS.xy * scale;
```

`_SineScaleFrequency` est à l'offset 80 (cb0[5].x) et `_SineScaleFactor` à 84 (cb0[5].yz, dim 2) dans la variante 1 du vertex Additive. Le déplacement est proportionnel à la position objet, donc l'effet « respire » autour de l'origine du sprite.

### 3.2 Pixel shader : espace des UV

Les effets de bruit et de brillance ne travaillent pas directement en UV normalisés. Ils convertissent d'abord :

```hlsl
float2 uvUnit = uv / (_MainTex_TexelSize.xy * _PixelsPerUnit);
```

`_MainTex_TexelSize.xy = (1/width, 1/height)` et `_PixelsPerUnit = 100` dans tous les matériaux. `uvUnit` vaut donc `uv * (width/100, height/100)` : un espace où 100 pixels de sprite valent une unité. C'est cet espace qui rend `_ShineFrequency`, `_GlitchDistortionScale` et `_PixelatePixelDensity` indépendants de la taille de l'atlas.

Pour l'hol hologramme, la distorsion verticale utilise `v5.y` (coordonnée écran en pixels) divisée par `unity_OrthoParams.y` (hauteur écran en pixels). En réimplémentation HDRP, `v5.y` peut être remplacé par `SV_POSITION.y` et `unity_OrthoParams.y` par `_ScreenParams.y`.

---

## 4. Modules d'effet

Chaque module est un bloc indépendant, activé par un mot-clé. L'ordre ci-dessous est l'ordre réel du pipeline dans les variantes qui les combinent (d'après `3e9c447c` et `ae4b969d`).

### 4.1 Base

```hlsl
float4 tex = SAMPLE_TEXTURE2D(_MainTex, sampler_MainTex, uv);
float4 vcol = i.color; // déjà multiplié par _Color dans le vertex
return tex * vcol;     // GUI SSU : alpha droit
```

`Additive SSU` fait en plus la prémultiplication :

```hlsl
float a = tex.a * vcol.a;
return float4(tex.rgb * vcol.rgb * a, a);
```

Comme le blend est `SrcAlpha/One`, l'alpha est appliqué **deux fois** : une fois dans la prémultiplication, une fois par le blend. C'est visible sur les bords des icônes de ligue.

### 4.2 AddColor

Mots-clés : `_ENABLEADDCOLOR_ON`, `_ADDCOLORCONTRASTTOGGLE_ON`.

Propriétés : `_AddColorColor` (Color HDR), `_AddColorFade` (0..1), `_AddColorContrast` (float).

```hlsl
float luma = dot(rgb, float3(2, 3, 1) / 6.0);
float c = max(_AddColorContrast, 0.0);
float base = luma + (1.0 - c) * 0.1;
float3 add = pow(abs(base), c) * _AddColorColor.rgb * _AddColorFade;
rgb += add;
```

Quand `c = 1`, l'ajout vaut `luma * color * fade`. Quand `c = 0`, il vaut `color * fade` (constante). Le `pow(abs(...))` est compilé en `log`/`exp` ; il faut conserver `abs` pour éviter les `NaN` sur les couleurs négatives.

Le mot-clé `_ADDCOLORCONTRASTTOGGLE_ON` est présent dans toutes les variantes AddColor utilisées. Sans ce mot-clé, le shader n'a pas de variante compilée dans ce build ; on peut considérer `c = 1` par défaut, mais ce n'est pas prouvé par le bytecode.

### 4.3 InnerOutline

Mot-clé : `_ENABLEINNEROUTLINE_ON`.

Propriétés : `_InnerOutlineColor` (Color HDR), `_InnerOutlineFade` (0..1), `_InnerOutlineWidth` (float, défaut 0.02).

```hlsl
float2 texel = 100.0 / _MainTex_TexelSize.zw; // 100 / (width, height)
float2 d = _InnerOutlineWidth * texel;
float a = 1.0;
a = min(a, SAMPLE_TEXTURE2D(_MainTex, s, uv + d * float2(-1,  0)).a);
a = min(a, SAMPLE_TEXTURE2D(_MainTex, s, uv + d * float2( 1,  0)).a);
a = min(a, SAMPLE_TEXTURE2D(_MainTex, s, uv + d * float2( 0, -1)).a);
a = min(a, SAMPLE_TEXTURE2D(_MainTex, s, uv + d * float2( 0,  1)).a);
a = min(a, SAMPLE_TEXTURE2D(_MainTex, s, uv + d * float2(-0.705,  0.705)).a);
a = min(a, SAMPLE_TEXTURE2D(_MainTex, s, uv + d * float2( 0.705,  0.705)).a);
a = min(a, SAMPLE_TEXTURE2D(_MainTex, s, uv + d * float2(-0.705, -0.705)).a);
a = min(a, SAMPLE_TEXTURE2D(_MainTex, s, uv + d * float2( 0.705, -0.705)).a);
float mask = (1.0 - a) * _InnerOutlineFade;
rgb = lerp(rgb, _InnerOutlineColor.rgb, mask);
// alpha inchangé
```

Points importants :

* les 8 taps sont en **texels** (division par la taille de la texture), pas en UV ;
* le facteur 100 est `_PixelsPerUnit`, pas une constante magique ;
* `_InnerOutlineColor.a` n'est **pas** utilisé : l'alpha de sortie reste celui de la texture ;
* `_InnerOutlineWidth = 0.02` donne un contour de 2 % de 100 px, soit 2 px sur une texture 100 px ;
* les propriétés `_InnerOutlineTextureToggle`, `_InnerOutlineOutlineOnlyToggle`, `_InnerOutlineDistortionToggle` existent mais aucun matériau utilisé ne les active : elles ne sont pas compilées dans les variantes du build.

### 4.4 PingPongGlow

Mot-clé : `_ENABLEPINGPONGGLOW_ON`.

Propriétés : `_PingPongGlowFrom`, `_PingPongGlowTo` (Color HDR), `_PingPongGlowFrequency`, `_PingPongGlowFade`, `_PingPongGlowContrast`.

```hlsl
float p = 0.5 + 0.5 * sin(_Time.y * _PingPongGlowFrequency);
float3 glow = lerp(_PingPongGlowFrom.rgb, _PingPongGlowTo.rgb, p);
glow *= _PingPongGlowFade;
float luma = dot(rgb, float3(2, 3, 1) / 6.0);
rgb += glow * pow(abs(luma), _PingPongGlowContrast);
```

**Correction par rapport aux notes précédentes** : `_PingPongGlowFade` est le **multiplicateur** du glow, et `_PingPongGlowContrast` est l'**exposant** de la luma. Le code DXBC fait `glow * cb0[10].y` (fade) puis `pow(luma, cb0[10].z)` (contrast). Les deux rôles étaient inversés dans la première fiche.

Valeurs typiques : `UI_AddColor_White` a `fade = 0.12`, `contrast = 0.5` ; `UI_AddColor_MenuButtonsBorder` a `fade = 1.0`, `contrast = 1.0`. C'est cohérent avec l'aspect discret du blanc et le glow plus marqué des bordures.

### 4.5 Shine et Brightness

Mots-clés : `_ENABLESHINE_ON`, `_ENABLEBRIGHTNESS_ON` (le second n'apparaît que dans la variante 71 ; les variantes 74/75/82 n'ont pas `_ENABLEBRIGHTNESS_ON`).

Propriétés : `_ShineColor` (Color HDR), `_ShineContrast`, `_ShineFade`, `_ShineFrequency`, `_ShineSpeed`, `_ShineWidth`, `_ShineSaturation`, `_ShineRotation`, `_Brightness`.

```hlsl
float2 uvUnit = uv / (_MainTex_TexelSize.xy * _PixelsPerUnit);
uvUnit *= _ShineFrequency;
float angle = radians(_ShineRotation);
float proj = uvUnit.x * cos(angle) - uvUnit.y * sin(angle);
float phase = proj - _Time.y * _ShineSpeed * _ShineFrequency;
float wave = sin(phase);
float lo = 1.0 - _ShineFrequency * _ShineWidth;
float band = saturate((wave - lo) / (_ShineFrequency * _ShineWidth));

float3 col = tex.rgb * _Brightness;
float luma = dot(col, float3(2, 3, 1) / 6.0);
col = luma + (col - luma) * _ShineSaturation;
col = pow(abs(col), _ShineContrast) * _ShineColor.rgb;
col *= band;
rgb = tex.rgb * _Brightness + col * _ShineFade;
```

Points importants :

* `_ShineFrequency` intervient deux fois : dans la projection et dans la largeur de bande ; augmenter la fréquence rétrécit la bande ;
* `_ShineWidth` est une largeur **relative** (0..1), pas un nombre de pixels ;
* `_ShineContrast` est un exposant (minimum 0.001 dans le code) ;
* `_Brightness` multiplie la texture avant la brillance et reste dans la sortie ; il n'affecte pas l'alpha. Il n'est appliqué que si `_ENABLEBRIGHTNESS_ON` est actif : dans `blob 82` (UIGrid), le Shine n'a pas ce mot-clé, donc `_Brightness` vaut implicitement 1 et la base reste la couleur hologrammée non multipliée ;
* `_ShineRotation` est en degrés, converti par `0.017453` ;
* la bande est ajoutée à la couleur de base, elle n'est pas un masque multiplicatif.

### 4.6 Hologram

Mot-clé : `_ENABLEHOLOGRAM_ON`.

Propriétés : `_HologramTint`, `_HologramFade`, `_HologramContrast`, `_HologramLineSpeed`, `_HologramLineFrequency`, `_HologramLineGap`, `_HologramMinAlpha`, `_HologramDistortionSpeed`, `_HologramDistortionDensity`, `_HologramDistortionScale`, `_HologramDistortionOffset`.

Le bruit est `t0` = `_UberNoiseTexture` (`SSU_Noise_1K`, 1024²). La texture principale est `t1` dans cette variante.

```hlsl
// 1) distorsion horizontale par bruit
float t = (_Time.y * _HologramDistortionSpeed + screenY) / screenH;
float n1 = srgb_encode(SAMPLE_TEXTURE2D(_UberNoiseTexture, s, t * _HologramDistortionScale).r);
float n2 = srgb_encode(SAMPLE_TEXTURE2D(_UberNoiseTexture, s, t * _HologramDistortionDensity).r);
float dx = (n1 - 0.5) * clamp(n2, 0.075, 0.6);
dx *= _HologramDistortionOffset * (100.0 / texWidth) * _HologramFade;
uv.x += dx;

// 2) couleur hologramme
float4 tex = SAMPLE_TEXTURE2D(_MainTex, s, uv);
float luma = dot(tex.rgb, float3(2, 3, 1) / 6.0);
float c = max(_HologramContrast, 0.0);
float base = luma + (1.0 - c) * 0.1;
float3 holo = pow(abs(base), c) * _HologramTint.rgb;

// 3) scanlines
float lineCoord = (_Time.y * _HologramLineSpeed + screenY) / screenH * _HologramLineFrequency;
float line = pow(abs(sin(lineCoord)), _HologramLineGap);
line = max(line, _HologramMinAlpha);
float4 holoRGBA = float4(holo, tex.a * line);
return lerp(tex, holoRGBA, _HologramFade);
```

`srgb_encode(x)` est la conversion Unity :

```hlsl
float srgb_encode(float x) {
    x = max(x, 0.0);
    return max(1.055 * pow(x, 1.0 / 2.4) - 0.055, 0.0);
}
```

Pourquoi convertir le bruit en sRGB alors qu'il est échantillonné en linéaire ? Le shader le fait explicitement ; le résultat visible dépend donc de cette conversion. Ne pas la retirer si on veut le même contraste de bruit.

`_HologramLineGap` est utilisé comme exposant de `abs(sin(...))` : plus il est grand, plus les lignes sont fines et contrastées. `_HologramMinAlpha` évite les lignes totalement noires.

### 4.7 Glitch

Mot-clé : `_ENABLEGLITCH_ON`.

Propriétés : `_GlitchDistortionSpeed` (Vector), `_GlitchDistortionScale` (Vector), `_GlitchDistortion` (Vector), `_GlitchMaskSpeed` (Vector), `_GlitchMaskScale` (Vector), `_GlitchMaskMin`, `_GlitchFade`, `_GlitchBrightness`, `_GlitchNoiseSpeed` (Vector), `_GlitchNoiseScale` (Vector), `_GlitchHueSpeed`.

```hlsl
// UV d'origine (v2) : la distorsion glitch ne part pas de l'UV deja
// deforme par l'hologramme.
float2 uvUnit = i.uv / (_MainTex_TexelSize.xy * _PixelsPerUnit);

// distorsion
float n = srgb_encode(SAMPLE_TEXTURE2D(_UberNoiseTexture, s,
        uvUnit * _GlitchDistortionScale.xy + _Time.y * _GlitchDistortionSpeed.xy).r) - 0.5;
float2 offset = n * _GlitchDistortion.xy;

// masque
float m = srgb_encode(SAMPLE_TEXTURE2D(_UberNoiseTexture, s,
        uvUnit * _GlitchMaskScale.xy + _Time.y * _GlitchMaskSpeed.xy).r);
m = max(m, _GlitchMaskMin) * _GlitchFade;

uv += offset * m;

// plus tard, apres l'hologramme :
float hueNoise = srgb_encode(SAMPLE_TEXTURE2D(_UberNoiseTexture, s,
        uvUnit * _GlitchNoiseScale.xy + _Time.y * _GlitchNoiseSpeed.xy).r);
float huePhase = frac(_Time.y * _GlitchHueSpeed + hueNoise
        + float3(1.0, 2.0/3.0, 1.0/3.0));
float3 hue = saturate(abs(huePhase * 6.0 - 3.0) - 1.0);
float luma = dot(rgb, float3(2, 3, 1) / 6.0);
float k = luma * _GlitchBrightness / 6.0 * m;
rgb = lerp(rgb, hue, k);
```

Le masque `m` est calculé une fois et réutilisé pour la distorsion et pour la teinte. Le facteur `/6` vient de la luma non normalisée : `dot(rgb, (2,3,1))` est divisé par 6 avant d'être multiplié par `_GlitchBrightness`.

`_GlitchDistortionScale`, `_GlitchDistortion`, `_GlitchMaskScale`, `_GlitchMaskSpeed`, `_GlitchNoiseScale`, `_GlitchNoiseSpeed` sont des `Vector` à 2 composantes utiles (x, y) ; les composantes z/w sont ignorées.

### 4.8 Pixelate

Mot-clé : `_ENABLEPIXELATE_ON`.

Propriétés : `_PixelatePixelDensity`, `_PixelatePixelsPerUnit`, `_PixelateFade`.

```hlsl
float2 block = (_MainTex_TexelSize.zw / _PixelatePixelsPerUnit) * _PixelatePixelDensity;
block /= max(_PixelateFade, 1e-5);
float2 uvPixel = saturate(floor((uv + 0.5 / block) * block) / block);
float4 tex = SAMPLE_TEXTURE2D(_MainTex, s, uvPixel);
```

`_PixelateFade = 1` donne la taille de bloc nominale ; `_PixelateFade` proche de 0 donne des blocs énormes (division par 1e-5). La saturation finale évite de sortir de la texture.

### 4.9 Saturation

Mot-clé : `_ENABLESATURATION_ON`.

```hlsl
float luma = dot(rgb, float3(2, 3, 1) / 6.0);
rgb = luma + (rgb - luma) * _Saturation;
```

`_Saturation = 1` est neutre, `0` est gris, `>1` sature.

### 4.10 Ordre réel des opérations

Pour la variante la plus complète (`blob 79`, AddColor + Glitch + Hologram + Pixelate) :

```text
distorsion hologramme
  -> distorsion glitch (mask)
  -> pixelate (rééchantillonnage de _MainTex)
  -> couleur hologramme (+ scanlines)
  -> lerp hologramme
  -> glitch de teinte
  -> AddColor
  -> multiplication par la couleur de vertex
```

Pour `blob 82` (AddColor + Ping + Shine + Hologram) :

```text
distorsion hologramme -> échantillonnage _MainTex
  -> PingPongGlow (ajout sur la couleur échantillonnée)
  -> couleur hologramme + scanlines -> lerp (base = couleur + Ping)
  -> Shine (ajout de bande sur le résultat hologrammé)
  -> AddColor (ajout)
  -> couleur de vertex
```

L'ordre n'est pas commutatif : dans `blob 82`, le Ping est ajouté **avant** le lerp hologramme, donc il est partiellement remplacé par la teinte hologramme ; le Shine et l'AddColor sont ajoutés **après**, donc ils ne sont pas holographiés. Dans `blob 79`, le pixelate est appliqué **après** les distorsions hologramme et glitch, mais **avant** l'échantillonnage : il rééchantillonne donc l'UV déjà déformé. Dans `blob 80`, la saturation est appliquée **avant** le calcul de la couleur hologramme : elle modifie à la fois la base et la luma utilisée par l'hologramme.

---

## 5. Layouts exacts

### 5.1 Format d'un parameter blob

Le blob décompressé d'un shader SSU contient une table d'entrées (offset, taille). Les entrées référencées par `m_ParameterBlobIndices[3][i]` ne sont pas des DXBC : ce sont des layouts. Format vérifié :

```text
0x00  uint32  magic 0x0c0a75ba
0x04  uint32  nombre de sections
0x08  16 octets nuls
0x18  première section
```

Une section de constant buffers commence par `uint32 8`, puis les cbuffers se suivent jusqu'à un `uint32 0` :

```text
nameLen, name (nameLen octets, aligné sur 4),
size, vectorCount,
vectorCount * (nameLen, name (aligné), 6 uint32)
```

Dans chaque vecteur, le champ 2 est la dimension (1 à 4) et le champ 5 l'offset en octets dans le cbuffer. Après le zéro, on trouve `0, textureCount` puis les records de textures.

Les sections `GUI SSU` et `Additive SSU` ont deux cbuffers :

* `cb0 = $Globals` : propriétés du matériau ;
* `cb1 = UnityPerCamera` : `_Time` à l'offset 0, `unity_OrthoParams` à 128 (uniquement dans les variantes qui utilisent la hauteur d'écran).

Le vertex shader a quatre cbuffers : `$Globals`, `UnityPerCamera`, `UnityPerDraw`, `UnityPerFrame`. Les membres des cbuffers Unity (`UnityPerCamera`, `UnityPerDraw`, `UnityPerFrame`) ne sont pas sérialisés dans le parameter blob ; seules les propriétés custom apparaissent. Exemple : la variante Additive avec `_ENABLESINESCALE_ON` sérialise `_SineScaleFrequency` à 80 et `_SineScaleFactor` à 84 dans `$Globals`. Quand le blob ne contient aucun membre, il faut conserver le layout `m_CommonParameters` du vertex.

### 5.2 Offsets des modules

Les offsets ci-dessous sont ceux de la variante **où le module apparaît seul ou avec le moins de modules**. Ils changent dès qu'on ajoute un module ; utiliser l'annexe A ou `_ui_ssu_param_blobs.json` pour la variante exacte.

| Module | Propriété | Offset observé | Variante |
|---|---|---:|---|
| AddColor | `_AddColorColor` | 128 | blob 73 |
| AddColor | `_AddColorContrast` | 160 | blob 73 |
| AddColor | `_AddColorFade` | 164 | blob 73 |
| InnerOutline | `_InnerOutlineColor` | 128 | blob 78 |
| InnerOutline | `_InnerOutlineFade` | 152 | blob 78 |
| InnerOutline | `_InnerOutlineWidth` | 184 | blob 78 |
| Ping | `_PingPongGlowFrom` | 128 | blob 72 |
| Ping | `_PingPongGlowTo` | 144 | blob 72 |
| Ping | `_PingPongGlowFrequency` | 160 | blob 72 |
| Ping | `_PingPongGlowFade` | 164 | blob 72 |
| Ping | `_PingPongGlowContrast` | 168 | blob 72 |
| Shine | `_Brightness` | 120 | blob 71 |
| Shine | `_ShineSaturation` | 124 | blob 71 |
| Shine | `_ShineContrast` | 128 | blob 71 |
| Shine | `_ShineColor` | 144 | blob 71 |
| Shine | `_ShineRotation` | 160 | blob 71 |
| Shine | `_ShineFrequency` | 164 | blob 71 |
| Shine | `_ShineSpeed` | 168 | blob 71 |
| Shine | `_ShineWidth` | 172 | blob 71 |
| Shine | `_ShineFade` | 176 | blob 71 |
| Hologram | `_HologramDistortionSpeed` | 120 | blob 76 |
| Hologram | `_HologramDistortionDensity` | 124 | blob 76 |
| Hologram | `_HologramDistortionScale` | 128 | blob 76 |
| Hologram | `_HologramDistortionOffset` | 132 | blob 76 |
| Hologram | `_HologramFade` | 136 | blob 76 |
| Hologram | `_HologramTint` | 144 | blob 76 |
| Hologram | `_HologramContrast` | 160 | blob 76 |
| Hologram | `_HologramLineSpeed` | 164 | blob 76 |
| Hologram | `_HologramLineFrequency` | 168 | blob 76 |
| Hologram | `_HologramLineGap` | 172 | blob 76 |
| Hologram | `_HologramMinAlpha` | 176 | blob 76 |
| Glitch | `_GlitchDistortionSpeed` | 144 | blob 77 |
| Glitch | `_GlitchDistortionScale` | 152 | blob 77 |
| Glitch | `_GlitchDistortion` | 160 | blob 77 |
| Glitch | `_GlitchMaskSpeed` | 168 | blob 77 |
| Glitch | `_GlitchMaskScale` | 176 | blob 77 |
| Glitch | `_GlitchMaskMin` | 184 | blob 77 |
| Glitch | `_GlitchFade` | 188 | blob 77 |
| Glitch | `_GlitchBrightness` | 228 | blob 77 |
| Glitch | `_GlitchNoiseSpeed` | 232 | blob 77 |
| Glitch | `_GlitchNoiseScale` | 240 | blob 77 |
| Glitch | `_GlitchHueSpeed` | 248 | blob 77 |
| Pixelate | `_PixelatePixelDensity` | 192 | blob 79 |
| Pixelate | `_PixelatePixelsPerUnit` | 196 | blob 79 |
| Pixelate | `_PixelateFade` | 200 | blob 79 |
| Saturation | `_Saturation` | 152 | blob 80 |
| SineScale (Additive) | `_SineScaleFrequency` | 80 | vertex blob 1 |
| SineScale (Additive) | `_SineScaleFactor` | 84 | vertex blob 1 |
| AddColor (Additive) | `_AddColorColor` | 160 | blob 17 |
| AddColor (Additive) | `_AddColorFade` | 196 | blob 17 |

`_MainTex_TexelSize` est à 80 et `_PixelsPerUnit` à 104 dans toutes les variantes qui les utilisent. `_Time` est dans `cb1[0].y`, `unity_OrthoParams` dans `cb1[8]` (offset 128).

---

## 6. Matériaux

### 6.1 Valeurs qui comptent

Les valeurs complètes sont dans `_ui_material_values.json` et la fiche 09. Le tableau ci-dessous ne garde que les propriétés **actives** de la variante : un matériau sérialise toutes les propriétés du shader, mais celles des modules désactivés n'ont aucun effet. Les plus visibles :

| Matériau | Blob | `_Color` | AddColor | Ping | Inner | Shine | Holo / Glitch / Pixelate / Sat |
|---|---|---|---|---|---|---|---|
| `UI_AddColor_White` | 83 | (0, 0.898, 1, 1) | (0, 0.768, 6.376), fade 1, c 1 | (0,1.278,2.670) → (5.635,5.635,8), f 0.5, fade 0.12, c 0.5 | (0,9.795,21.361), w 0.02, fade 0.47 | — | — |
| `UI_AddColor_MenuButtonsBorder` | 81 | (1,1,1,1) | (2.979,4.794,6.358), fade 0.53, c 1.25 | (0,4.245,8) → (0.188,2.071,5.992), f 1, fade 0.47, c 0.5 | — | — | — |
| `UI_AddColor_YellowWin` | 83 | (1,1,0,1) | (11.354,7.603,0.238), fade 0.09, c 1.5 | (8,0.964,0) → (5.992,0.324,0.188), f 2, fade 0.48, c 1 | (27.397,6.736,0), w 0.2, fade 0.11 | — | — |
| `UI_AddColor_LeagueIcon` | 71 | (1,1,1,1) | — | — | — | color 11.984, fade 0.55, f 0.2, w 0.17, sat 0.61, c 2, rot 30, speed 12, brightness 1.5 | — |
| `UI_AddColor_UIGrid` | 82 | (1,1,1,1) | (0,1.635,4.383), fade 0.31, c 1 | (0,3.384,8) → (0.188,0.188,5.992), f 0, fade 0.36, c 1 | — | color 11.984, fade 0.14, f 0.3, w 0.1, sat 0.5, c 2, rot 23, speed 2 | Holo (0.165,0.504,1.498), fade 0.73, c 1, line 1/200/1.13, min 0.21, dist 0.01/0.05/1/0.05 |
| `UI_AddColor_PlayButtonStatic` | 79 | (1,1,1,1) | (2.205,3.971,5.747), fade 0.52, c 1.5 | — | — | — | Holo (0.835,1.415,1.981), fade 0.47, c 0.5, line 0.01/300/3, min 0.2, dist 2/0.5/10/0.5 ; Glitch dist (0,0.1)/(0,1)/(0.1,0), mask (0,1)/(0,0.2)/0.4, fade 0.08, bright 1, noise (0.02,0.1)/(0,1), hue 0.5 ; Pixelate 100/100, fade 0.51 |
| `UI_AddColor_UnlockCosmeticPostGame` | 80 | (1,1,1,1) | — | — | — | — | Holo (2.164,2.164,2.164), fade 0.22, c 1, line 1/500/1.33, min 0.13, dist 0.02/0.1/0.5/0.1 ; Pixelate 20/150, fade 0.22 ; Sat 0.1 |
| `UI_AddColor_UnlockEmotePostGame` | 76 | (0.314,0.314,0.314,1) | — | — | — | — | Holo (0.093,0.131,0.151), fade 0.31, c 1, line 0.1/500/1.33, min 0.29, dist 0.02/0.1/0.5/0.1 |
| `UI_AddColor_UnlockUnitPostGame_Bright` | 72 | (1,1,1,1) | — | (8,8,8) → (8,8,8), f 1, fade 1, c 1 | — | — | — |
| `UI_AddColor_PlayButtonPulse` | 72 | (1,0.947,0.516,1) | — | (3.565,2.161,0) → (10.681,10.264,6.415), f 0.5, fade 0.15, c 0.5 | — | — | — |
| `UI_AddColor_UnlockUnitPostGame` | 79 | (1,1,1,1) | (0,1.080,4.383), fade 0.68, c 1 | — | — | — | Holo (0.329,2.103,2.996), fade 0.61, c 1, line 1/500/1.33, min 0.13, dist 0.02/0.1/0.5/0.1 ; Glitch dist (0,1)/(0,3)/(0.1,0), mask (0,4)/(0,0.2)/0.4, fade 0.15, bright 4, noise (0,1)/(0,3), hue 1 ; Pixelate 20/150, fade 0.59 |
| `UI_AddColor_UnlockIconReward` | 77 | (1,1,1,1) | (0,1.080,4.383), fade 0.31, c 1 | — | — | — | Holo (0.329,2.103,2.996), fade 0.27, c 1, line 1/500/1.33, min 0.13, dist 0.02/0.1/0.5/0.1 ; Glitch dist (0,0.1)/(0,5)/(0.05,0), mask (0,2)/(0,0.2)/0.47, fade 0.16, bright 2, noise (0,0.1)/(0,3), hue 0 |
| `UI_AddColor_MenuButtonsBg` | 73 | (1,1,1,1) | (4.114,5.097,5.340), fade 0.15, c 1.5 | — | — | — | — |
| `UI_AddColor_ButtonCorners` | 73 | (1,1,1,1) | (4.114,5.097,5.340), fade 0.45, c 1.25 | — | — | — | — |
| `UI_AddColor_LeagueIconStarburst` | 17 (Add) | (1,1,1,1) | (6.977,7.393,7.813), fade 0.21, c 0.5 | (11.659,13.493,14.259) → (0,1.714,8), f 0, fade 1, c 1 | — | — | SineScale f 0.5, factor (0.1,0.1) |
| `UI_AddColor_LeagueIcon_Glow` | 16 (Add) | (1,1,1,1) | — | — | — | — | Aucun module pixel actif ; `_SineGlowMask` n'est pas lu (voir § 8, piège 5) |

Les `_Color` et les couleurs AddColor/Inner/Shine/Holo sont en HDR : les composantes montent jusqu'à 27.4. La caméra UI a le bloom désactivé dans le compositing retail, mais les valeurs restent >1 et sont tonemappées par la pile HDRP. Ne pas les clamper à 1 lors d'un portage.

### 6.2 Correspondance matériau → variante

| Matériau | Blob | Modules |
|---|---:|---|
| `UI_AddColor_BackgroundWhite` | 73 | AddColor |
| `UI_AddColor_Blue` | 78 | AddColor + InnerOutline |
| `UI_AddColor_BlueTeam` | 83 | AddColor + InnerOutline + Ping |
| `UI_AddColor_ButtonCorners` | 73 | AddColor |
| `UI_AddColor_GreenTeam` | 83 | AddColor + InnerOutline + Ping |
| `UI_AddColor_LeagueIcon` | 71 | Shine + Brightness |
| `UI_AddColor_MenuButtonsBg` | 73 | AddColor |
| `UI_AddColor_MenuButtonsBorder` | 81 | AddColor + Ping |
| `UI_AddColor_MenuPortraitBorder` | 81 | AddColor + Ping |
| `UI_AddColor_Orange` | 78 | AddColor + InnerOutline |
| `UI_AddColor_OrangeTeam` | 83 | AddColor + InnerOutline + Ping |
| `UI_AddColor_PlayButtonPulse` | 72 | Ping |
| `UI_AddColor_PlayButtonStatic` | 79 | AddColor + Glitch + Hologram + Pixelate |
| `UI_AddColor_ProgressBarGlow` | 81 | AddColor + Ping |
| `UI_AddColor_RedTeam` | 83 | AddColor + InnerOutline + Ping |
| `UI_AddColor_UIGrid` | 82 | AddColor + Ping + Shine + Hologram |
| `UI_AddColor_UnlockCosmeticPostGame` | 80 | Hologram + Saturation + Pixelate |
| `UI_AddColor_UnlockCosmeticShine` | 74 | Shine |
| `UI_AddColor_UnlockEmotePostGame` | 76 | Hologram |
| `UI_AddColor_UnlockIconReward` | 77 | AddColor + Glitch + Hologram |
| `UI_AddColor_UnlockIconShine` | 75 | AddColor + Shine |
| `UI_AddColor_UnlockUnitPostGame` | 79 | AddColor + Glitch + Hologram + Pixelate |
| `UI_AddColor_UnlockUnitPostGame_Bright` | 72 | Ping |
| `UI_AddColor_White` | 83 | AddColor + InnerOutline + Ping |
| `UI_AddColor_WhitePlayButton` | 81 | AddColor + Ping |
| `UI_AddColor_YellowWin` | 83 | AddColor + InnerOutline + Ping |
| `UI_AddColor_LeagueIconStarburst` | 17 (Additive) | Ping + SineScale + AddColor |
| `UI_AddColor_LeagueIcon_Glow` | 16 (Additive) | base (SineGlowMask inactif) |

---

## 7. Recette HLSL

La recette ci-dessous reproduit `GUI SSU` sans les variantes inutilisées. Elle suppose que `uv`, `color`, `_MainTex_TexelSize`, `_Time` et les propriétés sont fournis. Les fonctions sont indépendantes pour permettre de composer les variantes.

```hlsl
float3 SsuLuma(float3 rgb) { return dot(rgb, float3(2,3,1) / 6.0); }

float SsuSrgbEncode(float x) {
    x = max(x, 0.0);
    return max(1.055 * pow(x, 1.0/2.4) - 0.055, 0.0);
}

float4 SsuBase(float4 tex, float4 vcol) {
    return tex * vcol;
}

float3 SsuAddColor(float3 rgb, float3 addColor, float fade, float contrast) {
    float c = max(contrast, 0.0);
    float base = SsuLuma(rgb) + (1.0 - c) * 0.1;
    return rgb + pow(abs(base), c) * addColor * fade;
}

float3 SsuInnerOutline(float3 rgb, float2 uv, float width, float fade, float3 outlineColor) {
    float2 d = width * (100.0 / _MainTex_TexelSize.zw);
    float a = 1.0;
    a = min(a, SAMPLE_TEXTURE2D(_MainTex, sampler_MainTex, uv + d * float2(-1, 0)).a);
    a = min(a, SAMPLE_TEXTURE2D(_MainTex, sampler_MainTex, uv + d * float2( 1, 0)).a);
    a = min(a, SAMPLE_TEXTURE2D(_MainTex, sampler_MainTex, uv + d * float2(0, -1)).a);
    a = min(a, SAMPLE_TEXTURE2D(_MainTex, sampler_MainTex, uv + d * float2(0,  1)).a);
    a = min(a, SAMPLE_TEXTURE2D(_MainTex, sampler_MainTex, uv + d * float2(-0.705,  0.705)).a);
    a = min(a, SAMPLE_TEXTURE2D(_MainTex, sampler_MainTex, uv + d * float2( 0.705,  0.705)).a);
    a = min(a, SAMPLE_TEXTURE2D(_MainTex, sampler_MainTex, uv + d * float2(-0.705, -0.705)).a);
    a = min(a, SAMPLE_TEXTURE2D(_MainTex, sampler_MainTex, uv + d * float2( 0.705, -0.705)).a);
    return lerp(rgb, outlineColor, (1.0 - a) * fade);
}

float3 SsuPing(float3 rgb, float3 from, float3 to, float freq, float fade, float contrast) {
    float p = 0.5 + 0.5 * sin(_Time.y * freq);
    float3 glow = lerp(from, to, p) * fade;
    return rgb + glow * pow(abs(SsuLuma(rgb)), contrast);
}

float3 SsuShine(float3 rgb, float2 uv, float3 shineColor, float contrast,
                float fade, float freq, float speed, float width,
                float saturation, float rotation, float brightness) {
    float2 uvUnit = uv / (_MainTex_TexelSize.xy * _PixelsPerUnit);
    uvUnit *= freq;
    float angle = radians(rotation);
    float proj = uvUnit.x * cos(angle) - uvUnit.y * sin(angle);
    float phase = proj - _Time.y * speed * freq;
    float lo = 1.0 - freq * width;
    float band = saturate((sin(phase) - lo) / (freq * width));
    float3 col = rgb * brightness;
    float luma = SsuLuma(col);
    col = luma + (col - luma) * saturation;
    col = pow(abs(col), max(contrast, 0.001)) * shineColor;
    return rgb * brightness + col * band * fade;
}

float4 SsuHologram(float4 tex, float2 uv, float screenY, float screenH,
                   float3 tint, float fade, float contrast,
                   float lineSpeed, float lineFreq, float lineGap, float minAlpha,
                   float distSpeed, float distDensity, float distScale, float distOffset,
                   Texture2D noiseTex, SamplerState noiseSampler) {
    float t = (_Time.y * distSpeed + screenY) / screenH;
    float n1 = SsuSrgbEncode(SAMPLE_TEXTURE2D(noiseTex, noiseSampler, t * distScale).r);
    float n2 = SsuSrgbEncode(SAMPLE_TEXTURE2D(noiseTex, noiseSampler, t * distDensity).r);
    float dx = (n1 - 0.5) * clamp(n2, 0.075, 0.6);
    dx *= distOffset * (100.0 / _MainTex_TexelSize.z) * fade;
    tex = SAMPLE_TEXTURE2D(_MainTex, sampler_MainTex, uv + float2(dx, 0));

    float c = max(contrast, 0.0);
    float base = SsuLuma(tex.rgb) + (1.0 - c) * 0.1;
    float3 holo = pow(abs(base), c) * tint;
    float lineCoord = (_Time.y * lineSpeed + screenY) / screenH * lineFreq;
    float line = pow(abs(sin(lineCoord)), lineGap);
    line = max(line, minAlpha);
    return lerp(tex, float4(holo, tex.a * line), fade);
}

float3 SsuGlitch(float3 rgb, float2 uv, float mask, float3 hue, float brightness) {
    float k = SsuLuma(rgb) * brightness / 6.0 * mask;
    return lerp(rgb, hue, k);
}

float2 SsuPixelateUV(float2 uv, float density, float pixelsPerUnit, float fade) {
    float2 block = (_MainTex_TexelSize.zw / pixelsPerUnit) * density;
    block /= max(fade, 1e-5);
    return saturate(floor((uv + 0.5 / block) * block) / block);
}

float3 SsuSaturation(float3 rgb, float saturation) {
    float luma = SsuLuma(rgb);
    return luma + (rgb - luma) * saturation;
}
```

Le point délicat est le **binding des textures** : dans les variantes sans bruit, `_MainTex` est `t0` ; dans les variantes avec hologramme/glitch/pixelate, `_UberNoiseTexture` est `t0` et `_MainTex` est `t1`. En HLSL nommé, cela n'a pas d'importance ; en reproduction manuelle des slots, il faut respecter la variante.

---

## 8. Pièges et approches qui n'ont pas fonctionné

1. **`m_NameIndices` n'est pas un layout.** C'est une table de noms triée, sans sémantique d'offset. Les offsets réels sont dans les parameter blobs.
2. **`m_CommonParameters` est vide pour le pixel SSU.** Le lire donne 0 constant buffer et des annotations fausses. Le vertex, lui, est complet dans `m_CommonParameters`.
3. **Les offsets changent par variante.** `_AddColorColor` est à 128 dans le blob 73, 192 dans le blob 75, 240 dans le blob 83, 256 dans le blob 77, 272 dans le blob 79. Un offset codé en dur ne marche que pour une variante.
4. **Les slots de texture changent.** `_MainTex` est `t0` dans les variantes de base, InnerOutline, Ping, Shine, AddColor ; mais `t0` devient `_UberNoiseTexture` et `_MainTex` passe à `t1` dans les variantes Hologram/Glitch/Pixelate.
5. **`_SINEGLOWMASKTOGGLE_ON` ne compile rien.** Le DXBC est identique à la base (`b3a47a50` / `cea958d3`). Le matériau `UI_AddColor_LeagueIcon_Glow` référence `_SineGlowMask = UI-Icon-League-Iron`, mais le shader ne l'utilise pas dans cette variante. L'effet visible de ce matériau vient donc de son alpha/additivité, pas d'un masque sinusoïdal.
6. **`_PingPongGlowFade` et `_PingPongGlowContrast` étaient inversés dans les notes précédentes.** Le fade multiplie le glow, le contrast est l'exposant de la luma.
7. **`_InnerOutlineColor.a` est ignoré.** Le contour ne modifie pas l'alpha ; si on copie la couleur avec son alpha, les bords deviennent plus opaques.
8. **`Additive SSU` applique l'alpha deux fois.** Le pixel shader prémultiplie, puis le blend `SrcAlpha/One` remultiplie. Un portage qui utilise `One/One` ou `SrcAlpha/OneMinusSrcAlpha` donnera des bords différents.
9. **Le blend alpha de `GUI SSU` est `One/OneMinusSrcAlpha`.** Ce n'est pas le blend alpha standard ; il faut le reproduire si la cible écrit l'alpha.
10. **Les couleurs sont HDR.** Les valeurs AddColor/Inner/Shine/Holo dépassent 1 (jusqu'à 27.4). Les clamper à 1 casse le rendu des bordures et des récompenses.
11. **Les mots-clés de matériau ne sont pas la liste complète.** `_SHADERSPACE_UV` et `_SHADERFADING_NONE` sont ajoutés par Unity ; les variantes `UNITY_UI_ALPHACLIP` existent mais ne sont pas utilisées par les prefabs UI.
12. **Les propriétés déclarées ne sont pas toutes actives.** `_InnerOutlineTextureToggle`, `_OuterOutline*`, `_PixelOutline*`, `_EnableVibrate`, `_EnableSineMove`, `_EnableSquish`, le tiling monde/écran et le fix sprite sheet ne sont activés par aucun matériau utilisé. Les valeurs sérialisées peuvent être présentes sans effet.

### 8.1 Ce qui n'a pas été prouvé

* Le comportement de `AddColor` **sans** `_ADDCOLORCONTRASTTOGGLE_ON` : aucune variante compilée dans les 28 matériaux. On suppose `c = 1`, mais ce n'est pas dans le bytecode.
* L'effet `_SineGlowMask` : le mot-clé ne change pas le DXBC. Le nom suggère un masque, mais le code ne le lit pas.
* Les modes de fading autres que `_SHADERFADING_NONE` : aucun matériau utilisé ne les active. Le shader déclare `_FadingFade`, `_FadingPosition`, `_FadingWidth`, `_FadingNoiseFactor`, etc., mais les variantes correspondantes ne sont pas compilées dans les matériaux UI.
* Le rendu exact des couleurs HDR dépend de la chaîne HDRP (exposition, tonemap, compositing). La fiche documente les valeurs d'entrée, pas la sortie tonemappée.

---

## 9. Annexe A — layouts complets par variante

Les tableaux ci-dessous sont générés depuis `_ui_ssu_param_blobs.json`. Ils listent les membres réellement sérialisés dans le parameter blob ; les cbuffers Unity vides (vertex) ne sont pas répétés. Pour une variante `UNITY_UI_ALPHACLIP`, utiliser le même tableau que la variante sans alphaclip : le layout est identique (DXBC différent, avec un `clip` ajouté). Pour une variante `UNITY_UI_CLIP_RECT`, utiliser la table de base et ajouter `_ClipRect` à l'offset 64 ; les 14 tableaux ne sont donc pas dupliqués.

### A.1 `GUI SSU` — variantes de base (blobs 70 à 83)

Ces 14 layouts couvrent les variantes sans `UNITY_UI_CLIP_RECT`. Les variantes `UNITY_UI_ALPHACLIP` réutilisent exactement les mêmes blobs et les mêmes offsets ; seul le DXBC change (test `clip` ajouté).

#### Parameter blob 70 — `base`

Aucun constant buffer : le pixel shader ne lit que `_MainTex` et la couleur de vertex.

#### Parameter blob 71 — `_ENABLESHINE_ON, _ENABLEBRIGHTNESS_ON`

`cb0 = $Globals` (208 octets)

| offset | propriété | dim |
|---:|---|---:|
| 80 | `_MainTex_TexelSize` | 4 |
| 104 | `_PixelsPerUnit` | 1 |
| 120 | `_Brightness` | 1 |
| 124 | `_ShineSaturation` | 1 |
| 128 | `_ShineContrast` | 1 |
| 144 | `_ShineColor` | 4 |
| 160 | `_ShineRotation` | 1 |
| 164 | `_ShineFrequency` | 1 |
| 168 | `_ShineSpeed` | 1 |
| 172 | `_ShineWidth` | 1 |
| 176 | `_ShineFade` | 1 |

`cb1 = UnityPerCamera` (144 octets)

| offset | propriété | dim |
|---:|---|---:|
| 0 | `_Time` | 4 |

#### Parameter blob 72 — `_ENABLEPINGPONGGLOW_ON`

`cb0 = $Globals` (176 octets)

| offset | propriété | dim |
|---:|---|---:|
| 128 | `_PingPongGlowFrom` | 4 |
| 144 | `_PingPongGlowTo` | 4 |
| 160 | `_PingPongGlowFrequency` | 1 |
| 164 | `_PingPongGlowFade` | 1 |
| 168 | `_PingPongGlowContrast` | 1 |

`cb1 = UnityPerCamera` (144 octets)

| offset | propriété | dim |
|---:|---|---:|
| 0 | `_Time` | 4 |

#### Parameter blob 73 — `_ADDCOLORCONTRASTTOGGLE_ON, _ENABLEADDCOLOR_ON`

`cb0 = $Globals` (176 octets)

| offset | propriété | dim |
|---:|---|---:|
| 128 | `_AddColorColor` | 4 |
| 160 | `_AddColorContrast` | 1 |
| 164 | `_AddColorFade` | 1 |

#### Parameter blob 74 — `_ADDCOLORCONTRASTTOGGLE_ON, _ENABLESHINE_ON`

`cb0 = $Globals` (192 octets)

| offset | propriété | dim |
|---:|---|---:|
| 80 | `_MainTex_TexelSize` | 4 |
| 104 | `_PixelsPerUnit` | 1 |
| 120 | `_ShineSaturation` | 1 |
| 124 | `_ShineContrast` | 1 |
| 128 | `_ShineColor` | 4 |
| 144 | `_ShineRotation` | 1 |
| 148 | `_ShineFrequency` | 1 |
| 152 | `_ShineSpeed` | 1 |
| 156 | `_ShineWidth` | 1 |
| 160 | `_ShineFade` | 1 |

`cb1 = UnityPerCamera` (144 octets)

| offset | propriété | dim |
|---:|---|---:|
| 0 | `_Time` | 4 |

#### Parameter blob 75 — `_ADDCOLORCONTRASTTOGGLE_ON, _ENABLEADDCOLOR_ON, _ENABLESHINE_ON`

`cb0 = $Globals` (240 octets)

| offset | propriété | dim |
|---:|---|---:|
| 80 | `_MainTex_TexelSize` | 4 |
| 104 | `_PixelsPerUnit` | 1 |
| 120 | `_ShineSaturation` | 1 |
| 124 | `_ShineContrast` | 1 |
| 128 | `_ShineColor` | 4 |
| 144 | `_ShineRotation` | 1 |
| 148 | `_ShineFrequency` | 1 |
| 152 | `_ShineSpeed` | 1 |
| 156 | `_ShineWidth` | 1 |
| 160 | `_ShineFade` | 1 |
| 192 | `_AddColorColor` | 4 |
| 224 | `_AddColorContrast` | 1 |
| 228 | `_AddColorFade` | 1 |

`cb1 = UnityPerCamera` (144 octets)

| offset | propriété | dim |
|---:|---|---:|
| 0 | `_Time` | 4 |

#### Parameter blob 76 — `_ADDCOLORCONTRASTTOGGLE_ON, _ENABLEHOLOGRAM_ON`

`cb0 = $Globals` (192 octets)

| offset | propriété | dim |
|---:|---|---:|
| 80 | `_MainTex_TexelSize` | 4 |
| 120 | `_HologramDistortionSpeed` | 1 |
| 124 | `_HologramDistortionDensity` | 1 |
| 128 | `_HologramDistortionScale` | 1 |
| 132 | `_HologramDistortionOffset` | 1 |
| 136 | `_HologramFade` | 1 |
| 144 | `_HologramTint` | 4 |
| 160 | `_HologramContrast` | 1 |
| 164 | `_HologramLineSpeed` | 1 |
| 168 | `_HologramLineFrequency` | 1 |
| 172 | `_HologramLineGap` | 1 |
| 176 | `_HologramMinAlpha` | 1 |

`cb1 = UnityPerCamera` (144 octets)

| offset | propriété | dim |
|---:|---|---:|
| 0 | `_Time` | 4 |
| 128 | `unity_OrthoParams` | 4 |

#### Parameter blob 77 — `_ADDCOLORCONTRASTTOGGLE_ON, _ENABLEADDCOLOR_ON, _ENABLEGLITCH_ON, _ENABLEHOLOGRAM_ON`

`cb0 = $Globals` (304 octets)

| offset | propriété | dim |
|---:|---|---:|
| 80 | `_MainTex_TexelSize` | 4 |
| 104 | `_PixelsPerUnit` | 1 |
| 120 | `_HologramDistortionSpeed` | 1 |
| 124 | `_HologramDistortionDensity` | 1 |
| 128 | `_HologramDistortionScale` | 1 |
| 132 | `_HologramDistortionOffset` | 1 |
| 136 | `_HologramFade` | 1 |
| 144 | `_GlitchDistortionSpeed` | 2 |
| 152 | `_GlitchDistortionScale` | 2 |
| 160 | `_GlitchDistortion` | 2 |
| 168 | `_GlitchMaskSpeed` | 2 |
| 176 | `_GlitchMaskScale` | 2 |
| 184 | `_GlitchMaskMin` | 1 |
| 188 | `_GlitchFade` | 1 |
| 192 | `_HologramTint` | 4 |
| 208 | `_HologramContrast` | 1 |
| 212 | `_HologramLineSpeed` | 1 |
| 216 | `_HologramLineFrequency` | 1 |
| 220 | `_HologramLineGap` | 1 |
| 224 | `_HologramMinAlpha` | 1 |
| 228 | `_GlitchBrightness` | 1 |
| 232 | `_GlitchNoiseSpeed` | 2 |
| 240 | `_GlitchNoiseScale` | 2 |
| 248 | `_GlitchHueSpeed` | 1 |
| 256 | `_AddColorColor` | 4 |
| 288 | `_AddColorContrast` | 1 |
| 292 | `_AddColorFade` | 1 |

`cb1 = UnityPerCamera` (144 octets)

| offset | propriété | dim |
|---:|---|---:|
| 0 | `_Time` | 4 |
| 128 | `unity_OrthoParams` | 4 |

#### Parameter blob 78 — `_ADDCOLORCONTRASTTOGGLE_ON, _ENABLEADDCOLOR_ON, _ENABLEINNEROUTLINE_ON`

`cb0 = $Globals` (240 octets)

| offset | propriété | dim |
|---:|---|---:|
| 80 | `_MainTex_TexelSize` | 4 |
| 128 | `_InnerOutlineColor` | 4 |
| 152 | `_InnerOutlineFade` | 1 |
| 184 | `_InnerOutlineWidth` | 1 |
| 192 | `_AddColorColor` | 4 |
| 224 | `_AddColorContrast` | 1 |
| 228 | `_AddColorFade` | 1 |

#### Parameter blob 79 — `_ADDCOLORCONTRASTTOGGLE_ON, _ENABLEADDCOLOR_ON, _ENABLEGLITCH_ON, _ENABLEHOLOGRAM_ON, _ENABLEPIXELATE_ON`

`cb0 = $Globals` (320 octets)

| offset | propriété | dim |
|---:|---|---:|
| 80 | `_MainTex_TexelSize` | 4 |
| 104 | `_PixelsPerUnit` | 1 |
| 120 | `_HologramDistortionSpeed` | 1 |
| 124 | `_HologramDistortionDensity` | 1 |
| 128 | `_HologramDistortionScale` | 1 |
| 132 | `_HologramDistortionOffset` | 1 |
| 136 | `_HologramFade` | 1 |
| 144 | `_GlitchDistortionSpeed` | 2 |
| 152 | `_GlitchDistortionScale` | 2 |
| 160 | `_GlitchDistortion` | 2 |
| 168 | `_GlitchMaskSpeed` | 2 |
| 176 | `_GlitchMaskScale` | 2 |
| 184 | `_GlitchMaskMin` | 1 |
| 188 | `_GlitchFade` | 1 |
| 192 | `_PixelatePixelDensity` | 1 |
| 196 | `_PixelatePixelsPerUnit` | 1 |
| 200 | `_PixelateFade` | 1 |
| 208 | `_HologramTint` | 4 |
| 224 | `_HologramContrast` | 1 |
| 228 | `_HologramLineSpeed` | 1 |
| 232 | `_HologramLineFrequency` | 1 |
| 236 | `_HologramLineGap` | 1 |
| 240 | `_HologramMinAlpha` | 1 |
| 244 | `_GlitchBrightness` | 1 |
| 248 | `_GlitchNoiseSpeed` | 2 |
| 256 | `_GlitchNoiseScale` | 2 |
| 264 | `_GlitchHueSpeed` | 1 |
| 272 | `_AddColorColor` | 4 |
| 304 | `_AddColorContrast` | 1 |
| 308 | `_AddColorFade` | 1 |

`cb1 = UnityPerCamera` (144 octets)

| offset | propriété | dim |
|---:|---|---:|
| 0 | `_Time` | 4 |
| 128 | `unity_OrthoParams` | 4 |

#### Parameter blob 80 — `_ADDCOLORCONTRASTTOGGLE_ON, _ENABLEHOLOGRAM_ON, _ENABLESATURATION_ON, _ENABLEPIXELATE_ON`

`cb0 = $Globals` (208 octets)

| offset | propriété | dim |
|---:|---|---:|
| 80 | `_MainTex_TexelSize` | 4 |
| 120 | `_HologramDistortionSpeed` | 1 |
| 124 | `_HologramDistortionDensity` | 1 |
| 128 | `_HologramDistortionScale` | 1 |
| 132 | `_HologramDistortionOffset` | 1 |
| 136 | `_HologramFade` | 1 |
| 140 | `_PixelatePixelDensity` | 1 |
| 144 | `_PixelatePixelsPerUnit` | 1 |
| 148 | `_PixelateFade` | 1 |
| 152 | `_Saturation` | 1 |
| 160 | `_HologramTint` | 4 |
| 176 | `_HologramContrast` | 1 |
| 180 | `_HologramLineSpeed` | 1 |
| 184 | `_HologramLineFrequency` | 1 |
| 188 | `_HologramLineGap` | 1 |
| 192 | `_HologramMinAlpha` | 1 |

`cb1 = UnityPerCamera` (144 octets)

| offset | propriété | dim |
|---:|---|---:|
| 0 | `_Time` | 4 |
| 128 | `unity_OrthoParams` | 4 |

#### Parameter blob 81 — `_ENABLEPINGPONGGLOW_ON, _ADDCOLORCONTRASTTOGGLE_ON, _ENABLEADDCOLOR_ON`

`cb0 = $Globals` (224 octets)

| offset | propriété | dim |
|---:|---|---:|
| 128 | `_PingPongGlowFrom` | 4 |
| 144 | `_PingPongGlowTo` | 4 |
| 160 | `_PingPongGlowFrequency` | 1 |
| 164 | `_PingPongGlowFade` | 1 |
| 168 | `_PingPongGlowContrast` | 1 |
| 176 | `_AddColorColor` | 4 |
| 208 | `_AddColorContrast` | 1 |
| 212 | `_AddColorFade` | 1 |

`cb1 = UnityPerCamera` (144 octets)

| offset | propriété | dim |
|---:|---|---:|
| 0 | `_Time` | 4 |

#### Parameter blob 82 — `_ENABLEPINGPONGGLOW_ON, _ADDCOLORCONTRASTTOGGLE_ON, _ENABLEADDCOLOR_ON, _ENABLESHINE_ON, _ENABLEHOLOGRAM_ON`

`cb0 = $Globals` (352 octets)

| offset | propriété | dim |
|---:|---|---:|
| 80 | `_MainTex_TexelSize` | 4 |
| 104 | `_PixelsPerUnit` | 1 |
| 120 | `_HologramDistortionSpeed` | 1 |
| 124 | `_HologramDistortionDensity` | 1 |
| 128 | `_HologramDistortionScale` | 1 |
| 132 | `_HologramDistortionOffset` | 1 |
| 136 | `_HologramFade` | 1 |
| 144 | `_PingPongGlowFrom` | 4 |
| 160 | `_PingPongGlowTo` | 4 |
| 176 | `_PingPongGlowFrequency` | 1 |
| 180 | `_PingPongGlowFade` | 1 |
| 184 | `_PingPongGlowContrast` | 1 |
| 192 | `_HologramTint` | 4 |
| 208 | `_HologramContrast` | 1 |
| 212 | `_HologramLineSpeed` | 1 |
| 216 | `_HologramLineFrequency` | 1 |
| 220 | `_HologramLineGap` | 1 |
| 224 | `_HologramMinAlpha` | 1 |
| 228 | `_ShineSaturation` | 1 |
| 232 | `_ShineContrast` | 1 |
| 240 | `_ShineColor` | 4 |
| 256 | `_ShineRotation` | 1 |
| 260 | `_ShineFrequency` | 1 |
| 264 | `_ShineSpeed` | 1 |
| 268 | `_ShineWidth` | 1 |
| 272 | `_ShineFade` | 1 |
| 304 | `_AddColorColor` | 4 |
| 336 | `_AddColorContrast` | 1 |
| 340 | `_AddColorFade` | 1 |

`cb1 = UnityPerCamera` (144 octets)

| offset | propriété | dim |
|---:|---|---:|
| 0 | `_Time` | 4 |
| 128 | `unity_OrthoParams` | 4 |

#### Parameter blob 83 — `_ENABLEPINGPONGGLOW_ON, _ADDCOLORCONTRASTTOGGLE_ON, _ENABLEADDCOLOR_ON, _ENABLEINNEROUTLINE_ON`

`cb0 = $Globals` (288 octets)

| offset | propriété | dim |
|---:|---|---:|
| 80 | `_MainTex_TexelSize` | 4 |
| 128 | `_InnerOutlineColor` | 4 |
| 152 | `_InnerOutlineFade` | 1 |
| 184 | `_InnerOutlineWidth` | 1 |
| 192 | `_PingPongGlowFrom` | 4 |
| 208 | `_PingPongGlowTo` | 4 |
| 224 | `_PingPongGlowFrequency` | 1 |
| 228 | `_PingPongGlowFade` | 1 |
| 232 | `_PingPongGlowContrast` | 1 |
| 240 | `_AddColorColor` | 4 |
| 272 | `_AddColorContrast` | 1 |
| 276 | `_AddColorFade` | 1 |

`cb1 = UnityPerCamera` (144 octets)

| offset | propriété | dim |
|---:|---|---:|
| 0 | `_Time` | 4 |

### A.2 `GUI SSU` — variantes `UNITY_UI_CLIP_RECT` (blobs 84 à 97)

Chaque variante `UNITY_UI_CLIP_RECT` a exactement le layout de sa variante de base, plus `_ClipRect` à l'offset **64** dans `cb0 = $Globals`. Les variantes `UNITY_UI_CLIP_RECT + UNITY_UI_ALPHACLIP` réutilisent les mêmes blobs. Il est donc inutile de dupliquer les 14 tableaux : appliquer la table de base et ajouter `_ClipRect`.

| Blob de base | Blob `CLIP_RECT` | Modules |
|---:|---:|---|
| 70 | 84 | base |
| 71 | 85 | Shine, Brightness |
| 72 | 86 | PingPongGlow |
| 73 | 87 | AddColorContrast, AddColor |
| 74 | 88 | AddColorContrast, Shine |
| 75 | 89 | AddColorContrast, AddColor, Shine |
| 76 | 90 | AddColorContrast, Hologram |
| 77 | 91 | AddColorContrast, AddColor, Glitch, Hologram |
| 78 | 92 | AddColorContrast, AddColor, InnerOutline |
| 79 | 93 | AddColorContrast, AddColor, Glitch, Hologram, Pixelate |
| 80 | 94 | AddColorContrast, Hologram, Saturation, Pixelate |
| 81 | 95 | PingPongGlow, AddColorContrast, AddColor |
| 82 | 96 | PingPongGlow, AddColorContrast, AddColor, Shine, Hologram |
| 83 | 97 | PingPongGlow, AddColorContrast, AddColor, InnerOutline |

### A.3 `Additive SSU` (blobs 16 et 17)

#### Parameter blob 16 — `base`

Aucun constant buffer : le pixel shader ne lit que `_MainTex` et la couleur de vertex.

#### Parameter blob 17 — `_ENABLEPINGPONGGLOW_ON, _ENABLESINESCALE_ON, _ENABLEADDCOLOR_ON`

`cb0 = $Globals` (208 octets)

| offset | propriété | dim |
|---:|---|---:|
| 112 | `_PingPongGlowFrom` | 4 |
| 128 | `_PingPongGlowTo` | 4 |
| 144 | `_PingPongGlowFrequency` | 1 |
| 148 | `_PingPongGlowFade` | 1 |
| 152 | `_PingPongGlowContrast` | 1 |
| 160 | `_AddColorColor` | 4 |
| 196 | `_AddColorFade` | 1 |

`cb1 = UnityPerCamera` (144 octets)

| offset | propriété | dim |
|---:|---|---:|
| 0 | `_Time` | 4 |

---

## 10. Annexe B — fichiers et outils

| Fichier | Rôle |
|---|---|
| `serveur/analysis/_ui_ssu_param_blobs.py` | extracteur des layouts, annotation des `.asm`, mise à jour de l'index |
| `serveur/analysis/_ui_ssu_param_blobs.json` | layouts par shader / étape / sous-programme |
| `serveur/analysis/_ui_shader_disasm.py` | désassemblage DXBC et annotations historiques |
| `serveur/analysis/_ui_shader_asm_index.json` | index v3 des variantes et des layouts |
| `serveur/analysis/_ui_shader_asm_annotated/` | 376 `.asm`, dont 70 SSU annotés avec les offsets exacts |
| `serveur/analysis/_ui_material_values.json` | valeurs des matériaux SSU |
| `Documentation/ui_menus/shaders/09_materiaux_et_valeurs.md` | table complète des valeurs |
| `Documentation/ui_menus/shaders/10_recettes_hlsl_et_shadergraph.md` | recettes transverses |

Pour régénérer :

```powershell
cd 'E:\Battle Aces (Beta)\work\serveur\analysis'
python -u _ui_ssu_param_blobs.py --index --annotate
```

La commande réécrit `_ui_ssu_param_blobs.json`, complète `_ui_shader_asm_index.json` et annote les `.asm` SSU. Elle ne touche pas aux autres shaders.
