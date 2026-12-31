# 03 — `SG_UIHologram` : bruit world-space et émission

**Fiche source** : `Shader Graphs/SG_UIHologram`, bundle `c072…`, `path_id` inconnu dans les fiches actuelles (voir `_ui_shaders_meta.json`).

**Matériau** : `UIHologram` (317 références dans les prefabs UI), file `3000`.

---

## 1. Identité

| Élément | Valeur |
|---|---|
| Cible Shader Graph | `HDCanvasSubTarget` |
| Sous-shaders | 1 |
| Passe | `Default` (index 0) |
| Blend | `SrcAlpha` / `OneMinusSrcAlpha` |
| `ZWrite` | `0` |
| `ZTest` | `[unity_GUIZTestMode]` |
| `Cull` | `Off` |
| Propriétés | 5 utiles : `_Color`, `_Emission`, `_HologramNoiseUV`, `_HologramNoisePanner`, `_NoiseStrength` |
| Textures | `t0=_MainTex`, `t1=_Hologram_Noise` |
| File | `3000` |

Le shader déclare aussi `_MainTex` (texture blanche non utilisée : le motif vient du `Graphic`) et les propriétés HDRP habituelles (`_Stencil*`, `_ClipRect`, `_UIMaskSoftness*`).

---

## 2. Algorithme prouvé

DXBC de référence : `035b84bb…` (3 618 octets), fichier `_ui_shader_asm_annotated/Shader_Graphs_SG_UIHologram__p0_pixel_base_035b84bb.asm`.

```hlsl
// Entrées
float2 uv      : TEXCOORD0;   // v1
float4 vcolor  : COLOR;       // v4
float3 world   : TEXCOORD4;   // v5 (position monde)

// 1. Bruit en espace monde
float2 worldXZ = world.xz + _WorldSpaceCameraPos.xz;
float2 noiseUV = worldXZ * _HologramNoiseUV.xy
               + _HologramNoiseUV.zw
               + _TimeParameters.x * _HologramNoisePanner.xy;
float4 noise = t1.Sample(s1, noiseUV);

// 2. Couleur de base
float4 main = t0.Sample(s0, uv) * _Color * vcolor;

// 3. Application du bruit
float4 rgb = lerp(main, main * noise, _NoiseStrength);

// 4. Émission
rgb.rgb *= 1.0 + exp(_Emission - 3.0);

return float4(rgb.rgb * rgb.a, rgb.a);
```

### 2.1 Détail des opérations

| Étape | Assembleur | Effet |
|---|---|---|
| position monde | `add r0.xy, v5.xzxx, cb0[44].xzxx` | `world.xz + _WorldSpaceCameraPos.xz` |
| UV bruit | `mad r0.xy, r0.xyxx, _HologramNoiseUV.xy, r0.zw` | mise à l'échelle + offset |
| temps | `mad r0.zw, _TimeParameters.x, _HologramNoisePanner.xy, _HologramNoiseUV.zw` | défilement linéaire |
| échantillon bruit | `sample_b t1` | texture de bruit |
| couleur | `mul r1, t0, _Color` puis `mul r1, r1, v4` | teinte et alpha |
| lerp | `mad r0, r1, noise, -r1` puis `mad r0, _NoiseStrength, r0, r1` | `lerp(main, main*noise, strength)` |
| émission | `add r1.x, _Emission, -3` ; `exp` ; `mad r0.xyz, r0, e, r0` | `rgb *= 1 + exp(E-3)` |
| sortie | `mul o0.xyz, r0.w, r0.xyz` ; `mov o0.w, r0.w` | prémultiplication par alpha |

L'émission n'est **pas** un simple `× _Emission` : c'est une exponentielle décalée de 3. Avec `_Emission = 4.66`, le facteur vaut `1 + e^1.66 ≈ 6.26`. C'est ce qui donne le pic HDR blanc-bleu.

### 2.2 Constant buffer

`UnityPerMaterial` est en `cb1` (fragment).

| Offset | Membre | Type |
|---:|---|---|
| 16 | `_Color` | float4 |
| 32 | `_Emission` | float |
| 64 | `_HologramNoiseUV` | float4 |
| 80 | `_HologramNoisePanner` | float2 |
| 88 | `_NoiseStrength` | float |

`cb1[0]` (offset 0) n'est pas lu par le pixel shader : il correspond à `_MainTex_ST`, inutilisé (limite : association nom↔offset).

---

## 3. Valeurs du matériau `UIHologram`

| Propriété | Valeur | Effet |
|---|---|---|
| `_Color` | `(1, 1, 1, 0.8)` | blanc, alpha 0,8 |
| `_Emission` | `4.66` | facteur ≈ 6,26 |
| `_HologramNoiseUV` | `(3, 3, 0, 0)` | bruit répété 3× par unité monde |
| `_HologramNoisePanner` | `(0, 0.02, 0, 0)` | défilement vertical lent |
| `_NoiseStrength` | `0.37` | bruit modéré |
| `_MainTex` | non assignée | blanc par défaut |
| `_Hologram_Noise` | `scanline_distorted.png` | **résolu** (voir §3.1) |

La texture `_Hologram_Noise` est une dépendance externe : sa résolution est donnée en §3.1.

### 3.1 `_Hologram_Noise` = `scanline_distorted.png` — résolu

Le matériau référence l'asset GUID `31a687e3be1413e47a5488f173651893`
(`path_id 3391648567594732240`, `file_id 4`). Cet asset est **présent** :

| Élément | Valeur |
|---|---|
| Nom | `scanline_distorted.png` |
| GUID export (AssetRipper) | `31a687e3be1413e47a5488f173651893` |
| GUID catalogue (Addressables) | `60dca22f7df858242b36f138e37f82ac` |
| Adresse | `Assets/RGame/Content/Basic/Textures/scanline_distorted.png` |
| Bundle | `c072a1a956f8f9f33c43dc30422eafb5.bundle` |
| Fichiers | `ripped_2022_3_40f1` et `ripped_2026_2_0_0` (142 305 o) |

Importeur (identique 2022/2026) : `textureType 0` (Default), `textureShape 1`
(2D), mips activés, `sRGB 1`, `wrapU/V/W 0` (**Repeat**), `filterMode 1`
(bilinéaire), `aniso 1`, `maxTextureSize 2048`, `textureFormat 10`,
`alphaIsTransparency 1`, `spriteMode 1`.

> **Correction** : les fiches précédentes indiquaient « absente de tous les
> bundles ». C'était faux : le nom n'apparaît pas dans les métadonnées du
> matériau (seul le GUID y est), mais l'asset est bien dans `c072...` sous son
> adresse. Le scan brut précédent cherchait le **nom de propriété**
> `_Hologram_Noise` au lieu du **nom d'asset** `scanline_distorted.png`.

Preuve : `serveur/analysis/_catalog_guid_addr.tsv` (ligne `60dca22f…`),
`assets_map.json` (`scanline_distorted.png -> c072a1a9…bundle`),
`scanline_distorted.png.meta` (GUID `31a687e3…`, importeur).

---

## 4. Reconstruction

### 4.1 HLSL Canvas

```hlsl
float2 worldXZ = IN.worldPos.xz + _WorldSpaceCameraPos.xz;
float2 noiseUV = worldXZ * _HologramNoiseUV.xy
               + _HologramNoiseUV.zw
               + _Time.y * _HologramNoisePanner.xy;
float4 noise = SAMPLE_TEXTURE2D(_Hologram_Noise, sampler_Hologram_Noise, noiseUV);
float4 main  = SAMPLE_TEXTURE2D(_MainTex, sampler_MainTex, IN.uv) * _Color * IN.color;
float4 rgb   = lerp(main, main * noise, _NoiseStrength);
rgb.rgb *= 1.0 + exp(_Emission - 3.0);
return float4(rgb.rgb * rgb.a, rgb.a);
```

### 4.2 Shader Graph

1. `Position (World)` → `Split` → `XZ` → `Add` avec `Camera Position (XZ)`.
2. `Multiply` par `_HologramNoiseUV.xy` ; `Add` `_HologramNoiseUV.zw` ; `Add` `Time × _HologramNoisePanner.xy`.
3. `Sample Texture 2D LOD 0` sur `_Hologram_Noise`.
4. `Sample Texture 2D` sur `_MainTex` → `Multiply` par `_Color` et `Vertex Color`.
5. `Lerp(A=main, B=main*noise, T=_NoiseStrength)`.
6. `Multiply` RGB par `1 + Exponential(_Emission - 3)`.
7. `Multiply` RGB par alpha ; alpha en sortie.
8. Blend `Alpha`, `ZWrite Off`, `ZTest` = `unity_GUIZTestMode`, file `3000`.

### 4.3 Pièges

- Le bruit est **world-space** : si vous utilisez l'UV du `Graphic`, l'hologramme « colle » au rectangle et ne donne pas le même rendu.
- `_HologramNoiseUV.zw` sert d'offset de base ; ne pas l'oublier.
- Le facteur d'émission est exponentiel : `_Emission = 4.66` n'est pas « 4,66× plus clair », c'est ≈ 6,26×.
- La sortie est prémultipliée ; avec un blend `SrcAlpha/OneMinusSrcAlpha`, cela double l'alpha. Le shader retail le fait volontairement pour obtenir un halo plus dense. Pour un rendu identique, garder la prémultiplication.
- `_MainTex` n'est pas le motif : le motif vient du sprite du `Graphic`.

---

## 5. Vérification

- L'hologramme doit scintiller même quand le `RectTransform` ne bouge pas (bruit world-space + temps).
- Il doit être plus lumineux que blanc (pic HDR) et baver sur le fond grâce au blend alpha.
- Avec `_NoiseStrength = 0`, il doit rester un aplat blanc émissif.
- Avec `_HologramNoisePanner = (0,0,0,0)`, le bruit doit être figé.
