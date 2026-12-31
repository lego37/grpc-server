# 02 — `SG_UiBlur` : compositeur screen-space

> **Note de preuve** : les mentions « limite » de cette fiche remplacent « inféré ». Elles portent sur l'association **nom ↔ offset** de paramètres HDRP et le sens de `FadeOut`, lues dans du **bytecode DXBC** compilé ; épuisement dans ../../LEDGER/04_points_ouverts.md §3.13.


**Fiche source** : `Shader Graphs/SG_UiBlur`, bundle `c072a1a956f8f9f33c43dc30422eafb5`, `path_id` `1935105966387435023`.

**Idée fausse à corriger** : ce shader ne floute pas. Il relit la couleur de la caméra déjà rendue et la mélange avec `_MainTex`. Le flou vient de `BlurCustomPass` (voir [01](01_pipeline_et_compositing.md)).

---

## 1. Identité

| Élément | Valeur |
|---|---|
| Cible Shader Graph | `HDUnlitSubTarget` |
| Sous-shaders | 2 : index 0 avec 5 passes, index 1 vide (tags seuls) |
| Passes | `ShadowCaster`, `META`, `MotionVectors`, `DepthForwardOnly`, `ForwardOnly` |
| Passe utile | `ForwardOnly` (index 4) |
| Mots-clés | 14, dont `_SURFACE_TYPE_TRANSPARENT`, `INSTANCING_ON`, `DEBUG_DISPLAY` |
| Propriétés déclarées | 47 |
| Matériau | `UI_CustomBlur` |
| File de rendu | `3000` |
| Blend matériau | `_SrcBlend: 1`, `_DstBlend: 10` (`One` / `OneMinusSrcAlpha`) |
| `ZWrite` | `0` |
| `ZTest` | `4` (`LEqual`) |

Le sous-shader 1 n'a aucune passe : il ne sert qu'à déclarer les tags HDRP. Ne cherchez pas de variante cachée dedans.

---

## 2. Ce que fait le pixel shader

DXBC de référence : `efad6a3c5ae209f542a11480d53cb24530da23be98949e930729f0c00bde31c6` (1 104 octets), fichier `_ui_shader_asm_annotated/Shader_Graphs_SG_UiBlur__p4_pixel_base_efad6a3c.asm`.

### 2.1 Pseudo-code prouvé

```hlsl
// Entrées
float4 pos      : SV_POSITION;   // v0
float2 uv       : TEXCOORD0;     // v1
float4 vcolor   : COLOR;         // v2

// 1. Reconstruction de l'UV écran
float2 p = pos.xy * cb1[176].x;
p = round(p);                    // snap optionnel
if (cb1[176].y == 0) p = pos.xy; // sinon on garde la position brute
float2 uvScreen = float2(p.x, 1.0 - p.y) * cb0[0].xy;
uvScreen.y = 1.0 - uvScreen.y;   // flip vertical (origine D3D)

// 2. Couleur caméra (texture2darray, slice 0)
float3 scene = t1.Sample(s1, float3(uvScreen, 0)).rgb;

// 3. Couleur UI
float4 tex = t0.Sample(s0, uv);
float4 main = tex * cb2[1] * vcolor;   // cb2[1] = _Color

// 4. Composition
float3 rgb = lerp(scene, scene * main.rgb, main.a);
rgb *= cb1[179].w;                     // _DeExposureMultiplier

// 5. Alpha
float a = (cb1[176].y != 0) ? 0.0 : 1.0;  // _OffScreenRendering
return float4(rgb, a);
```

Points importants :

- l'échantillon caméra est une **texture2darray** (`t1`), pas une `Texture2D` ; le slice est `0` ;
- `_MainTex` est échantillonné avec les UV du `Graphic`, pas avec l'UV écran ;
- la couleur UI est **multipliée** à la couleur caméra, pas ajoutée : un `_MainTex` blanc laisse la scène intacte, un `_MainTex` noir l'éteint ;
- l'alpha de sortie vaut `0` quand le rendu est hors écran, ce qui évite de polluer la copie caméra.

### 2.2 Constant buffers

| Slot | Taille | Rôle | Accès observés |
|---|---:|---|---|
| `CB0` | 1 registre | paramètres de blit | `cb0[0].xy` (échelle UV écran) |
| `CB1` | 180 registres | `ShaderVariablesGlobal` | `cb1[54].x`, `cb1[56].xy`, `cb1[75].x`, `cb1[79].y`, `cb1[176].x/.y`, `cb1[179].w` |
| `CB2` | 2 registres | constant buffer matériau | `cb2[1].xyzw` = `_Color` |

`m_CommonParameters` est **vide** pour cette passe : les noms ne sont pas attachés aux offsets. La table de noms de la passe contient néanmoins `_RTScale`, `_OffScreenDownsampleFactor`, `_OffScreenRendering`, `_DeExposureMultiplier`, `_Color`. L'association exacte nom ↔ offset est **limite** :

| Offset | Usage prouvé | Nom probable |
|---|---|---|
| `cb1[176].x` | facteur de snap des coordonnées pixel | `_RTScale` ou `_OffScreenDownsampleFactor` |
| `cb1[176].y` | mode hors écran (alpha 0) | `_OffScreenRendering` |
| `cb1[179].w` | multiplicateur final de couleur | `_DeExposureMultiplier` |
| `cb2[1]` | couleur du matériau | `_Color` |

Ces uniforms sont **globaux** : ils ne figurent pas dans `Properties` et ne se règlent pas dans l'inspecteur du matériau.

---

## 3. Textures

| Slot | Nom | Type | Rôle |
|---|---|---|---|
| `t0` | `_MainTex` | `Texture2D` | motif UI (dégradé, vignette, cadre) |
| `t1` | couleur caméra | `Texture2DArray` | image de la caméra cible, slice 0 |

Aucun sampler custom : `s0` et `s1` sont en `mode_default`.

---

## 4. Propriétés et valeurs du matériau `UI_CustomBlur`

Valeurs prouvées dans `_ui_material_values.json` :

| Propriété | Valeur | Commentaire |
|---|---|---|
| `_Color` | `(1, 1, 1, 1)` | neutre ; le motif vient de `_MainTex` |
| `_UV_Offset` | `(1, 1, 0, 0)` | **propriété morte** : aucun chunk compilé ne la lit |
| `_BaseColor` | `(0, 0, 0, 0.49)` | héritée du shader HDRP, inutilisée par la passe UI |
| `_UnlitColor` | `(0, 0, 0, 0.44)` | idem |
| `_EmissionColor` | `(1, 1, 1, 1)` | non lue dans la variante de base |
| `_RenderQueueType` | `4` | transparence |
| `_SurfaceType` | `1` | transparent |
| `_BlendMode` | `0` | alpha |
| `_SrcBlend` / `_DstBlend` | `1` / `10` | `One` / `OneMinusSrcAlpha` ; alpha de sortie 1 hors écran, donc remplacement effectif |
| `_ZWrite` | `0` | pas d'écriture profondeur |
| `_CullMode` / `_CullModeForward` | `2` / `2` | `Back` |
| `_AlphaCutoffEnable` | `0` | pas de clip |

Le matériau a 140 floats et 20 couleurs sérialisés parce que le shader HDRP expose toutes ses propriétés. Seules `_Color`, `_MainTex` et les états ci-dessus comptent.

---

## 5. Recette de réimplémentation

### 5.1 Version HDRP `CustomPass` / blit plein écran

```hlsl
TEXTURE2D_X(_CameraColorTexture);
SAMPLER(sampler_CameraColorTexture);
TEXTURE2D(_MainTex);
SAMPLER(sampler_MainTex);
float4 _Color;

float4 Frag(Varyings i) : SV_Target
{
    float3 scene = SAMPLE_TEXTURE2D_X(_CameraColorTexture, sampler_CameraColorTexture, i.uv).rgb;
    float4 tex   = SAMPLE_TEXTURE2D(_MainTex, sampler_MainTex, i.uv);
    float4 main  = tex * _Color * i.color;
    float3 rgb   = lerp(scene, scene * main.rgb, main.a);
    return float4(rgb * _DeExposureMultiplier, 1.0);
}
```

### 5.2 Version UI `Image` (si vous n'avez pas de copie caméra)

Un `Image` classique ne peut pas lire la caméra. Deux options :

1. rendre la scène dans une `RenderTexture`, la passer en `_MainTex` d'un `RawImage`, et composer en shader ;
2. conserver `BlurCustomPass` + un `FullScreenCustomPass` qui fait le mélange.

### 5.3 Pièges

- Ne pas appliquer un flou gaussien dans ce shader : le coût est inutile, le flou est déjà fait en amont.
- Ne pas oublier le flip vertical de l'UV écran sur D3D.
- Ne pas utiliser `_UV_Offset` : elle n'a aucun effet.
- Le matériau retail est en `_DstBlend: 10`, pas `0`. Comme le pixel shader écrit un alpha de sortie valant `1` hors écran (`0` en offscreen), le résultat est un remplacement ; si votre compositeur écrit un alpha inférieur à 1, forcez l'alpha à `1` ou passez à `One` / `Zero`.
- Vérifier que la texture caméra est bien un `Texture2DArray` en HDRP ; une `Texture2D` simple renvoie une erreur de binding.

---

## 6. Vérification

Un `UI_CustomBlur` correct doit :

- laisser l'imageinchangée si `_MainTex` est blanc et `_Color` blanc ;
- assombrir l'image si `_MainTex` est noir ;
- ne rien dessiner si le rendu est hors écran (`_OffScreenRendering != 0`) ;
- ne pas produire de flou : le flou doit venir de la passe amont.

Voir [10_recettes_hlsl_et_shadergraph.md](10_recettes_hlsl_et_shadergraph.md) pour la version Shader Graph.
