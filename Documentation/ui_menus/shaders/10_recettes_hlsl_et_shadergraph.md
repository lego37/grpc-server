# 10 — Recettes HLSL et Shader Graph

**But** : passer des fiches d'analyse à un projet Unity qui rend les mêmes menus. Cette fiche fournit le **squelette commun** des shaders UI, la bibliothèque de fonctions partagées, l'assemblage de chaque famille, le code des custom passes manquants et un protocole de validation. Les formules détaillées restent dans les fiches 02–08 ; ici, on les branche.

**Périmètre** : reconstruction Unity 6 / HDRP 17.x. Le build retail est en Unity `2022.3.40f1` / HDRP `17.6.0`, mais les shaders Canvas et les Shader Graph se reconstruisent dans le projet Unity 6 qui charge déjà les scènes et les prefabs.

**Ce que cette fiche n'est pas** : une seconde copie des algorithmes. Pour le détail d'un effet, suivre le lien de la famille. Pour les valeurs exactes, utiliser [09](09_materiaux_et_valeurs.md).

---

## 1. Choisir la stratégie de reproduction

| Besoin visible | Technique | Pourquoi | Fiche |
|---|---|---|---|
| Fond de menu flouté | `BlurCustomPass` + compositeur `SG_UiBlur` | un `Image` ne peut pas lire la caméra ; le flou est fait avant l'UI | [01](01_pipeline_et_compositing.md), [02](02_sg_ui_blur.md) |
| Fond de menu non flouté | `Image` opaque ou `SG_UiBlur` avec `_MainTex` | `SG_UiBlur` multiplie la couleur caméra, il ne floute pas | [02](02_sg_ui_blur.md) |
| Hologramme | `SG_UIHologram` sur un `Image`/`RawImage` | bruit world-space + émission exponentielle | [03](03_sg_ui_hologram.md) |
| Portrait d'ace animé | `SG_UI_Portrait` sur un `RawImage` | 7 textures, distorsion, aberration, scanlines | [04](04_sg_ui_portrait.md) |
| Minimap + brouillard | `SG_UiMinimap` + RenderTexture de FOW | échantillonne les mips de la RT | [05](05_sg_ui_minimap.md) |
| Bordure, bouton, grille, glow de bouton | `GUI SSU` (`UI_AddColor_*`) | 26 variantes, modules activés par mots-clés | [06](06_ssu_sprite_shaders.md) |
| Halo plat | `UI/Glow` | 4 instructions pixel, additif | [07](07_ui_glow.md) |
| Texte SDF | `TextMeshPro/Distance Field` + matériaux `Tomorrow-*` | ne pas réécrire TMP | [08](08_tmp_sdf.md) |
| Transition d'écran | `Doozy.Runtime.Reactor.Animators.UIAnimator` | pas d'`AnimationClip` dans les prefabs | [11](11_animations_et_transitions.md) |

**Règle** : un effet qui dépend de l'écran (flou, copie caméra) va dans un `CustomPass` ; un effet qui dépend d'un sprite va dans un matériau UI ; un effet qui dépend de la position monde va dans un shader Canvas.

---

## 2. Squelette commun d'un shader UI

Ce squelette reprend l'état retail des shaders Canvas : `ZWrite Off`, `ZTest [unity_GUIZTestMode]`, `Cull Off`, blend alpha, stencil UI, clip rect. Il sert de base à `UI/Glow`, aux variantes SSU manuelles et à un remplacement de `SG_UIHologram` / `SG_UI_Portrait` si on ne veut pas utiliser Shader Graph.

```hlsl
Shader "UI/RetailTemplate"
{
    Properties
    {
        [PerRendererData] _MainTex ("Sprite Texture", 2D) = "white" {}
        _Color ("Tint", Color) = (1,1,1,1)
        _StencilComp ("Stencil Comparison", Float) = 8
        _Stencil ("Stencil ID", Float) = 0
        _StencilOp ("Stencil Operation", Float) = 0
        _StencilWriteMask ("Stencil Write Mask", Float) = 255
        _StencilReadMask ("Stencil Read Mask", Float) = 255
        _ColorMask ("Color Mask", Float) = 15
        [Toggle(UNITY_UI_ALPHACLIP)] _UseUIAlphaClip ("Use Alpha Clip", Float) = 0
    }

    SubShader
    {
        Tags
        {
            "Queue" = "Transparent"
            "IgnoreProjector" = "True"
            "RenderType" = "Transparent"
            "PreviewType" = "Plane"
            "CanUseSpriteAtlas" = "True"
        }

        Stencil
        {
            Ref [_Stencil]
            Comp [_StencilComp]
            Pass [_StencilOp]
            ReadMask [_StencilReadMask]
            WriteMask [_StencilWriteMask]
        }

        Cull Off
        Lighting Off
        ZWrite Off
        ZTest [unity_GUIZTestMode]
        Blend SrcAlpha OneMinusSrcAlpha
        ColorMask [_ColorMask]

        Pass
        {
            Name "Default"
        HLSLPROGRAM
            #pragma vertex Vert
            #pragma fragment Frag
            #pragma target 3.0
            #pragma multi_compile_local _ UNITY_UI_CLIP_RECT
            #pragma multi_compile_local _ UNITY_UI_ALPHACLIP

            #include "Packages/com.unity.render-pipelines.core/ShaderLibrary/Common.hlsl"
            #include "Packages/com.unity.render-pipelines.core/ShaderLibrary/SpaceTransforms.hlsl"

            TEXTURE2D(_MainTex);
            SAMPLER(sampler_MainTex);
            float4 _MainTex_ST;
            float4 _Color;
            float4 _ClipRect;
            float4 _ClipSoftness;

            struct Attributes
            {
                float4 positionOS : POSITION;
                float4 color      : COLOR;
                float2 uv         : TEXCOORD0;
            };

            struct Varyings
            {
                float4 positionCS : SV_POSITION;
                float4 color      : COLOR;
                float2 uv         : TEXCOORD0;
                float4 worldPosition : TEXCOORD1;
            };

            Varyings Vert(Attributes input)
            {
                Varyings output = (Varyings)0;
                output.worldPosition = input.positionOS;
                output.positionCS = TransformObjectToHClip(input.positionOS.xyz);
                output.uv = TRANSFORM_TEX(input.uv, _MainTex);
                output.color = input.color * _Color;
                return output;
            }

            float4 Frag(Varyings input) : SV_Target
            {
                float4 tex = SAMPLE_TEXTURE2D(_MainTex, sampler_MainTex, input.uv);
                float4 col = tex * input.color;

                #ifdef UNITY_UI_CLIP_RECT
                float2 inside = step(_ClipRect.xy, input.worldPosition.xy)
                              * step(input.worldPosition.xy, _ClipRect.zw);
                col.a *= inside.x * inside.y;
                #endif

                #ifdef UNITY_UI_ALPHACLIP
                clip(col.a - 0.001);
                #endif

                return col;
            }
        ENDHLSL
        }
    }
}
```

Points importants :

- `unity_GUIZTestMode` est une variable globale fournie par le `Canvas`. La coder en dur à `LEqual` change le tri des éléments UI.
- `_ClipRect` est fourni par `MaskableGraphic` quand le `Graphic` est masqué ; il est en **coordonnées monde**. Le test ci-dessus est le test standard de `UI-Default` ; pour un adoucissement, utiliser `_ClipSoftness` et une rampe, pas un `step` brut.
- Le stencil est **déclaré** mais l'état retail des shaders Canvas HDRP ne l'active pas dans la passe sérialisée ; si on ajoute un `Mask`, il faut l'activer explicitement.
- `UNITY_UI_CLIP_RECT` et `UNITY_UI_ALPHACLIP` sont des mots-clés **locaux** activés au runtime par `MaskableGraphic` / `Image`, pas par le matériau. Les variantes doivent être compilées.
- Le blend retail des shaders Canvas est `SrcAlpha` / `OneMinusSrcAlpha` (5/10). `UI/Glow` et TMP ont leurs propres états (voir 07 et 08).

### 2.1 Variante « sortie prémultipliée »

Pour `SG_UIHologram`, `SG_UI_Portrait` et TMP, la sortie est prémultipliée : `rgb *= a`. Le blend reste `SrcAlpha` / `OneMinusSrcAlpha` pour les Canvas HDRP, ce qui applique l'alpha **deux fois**. C'est volontaire dans le retail ; si on « corrige » en `One` / `OneMinusSrcAlpha`, le rendu change.

```hlsl
float4 Premultiply(float4 c) { return float4(c.rgb * c.a, c.a); }
```

---

## 3. Fonctions partagées

Les fonctions SSU (`SsuLuma`, `SsuSrgbEncode`, `SsuAddColor`, etc.) sont dans [06 § 7](06_ssu_sprite_shaders.md#7-recette-hlsl). Ne pas les dupliquer ici. Ajouter ces helpers communs :

```hlsl
float UiLuma(float3 rgb) { return dot(rgb, float3(2, 3, 1) / 6.0); }

float UiSrgbEncode(float x)
{
    x = max(x, 0.0);
    return max(1.055 * pow(x, 1.0 / 2.4) - 0.055, 0.0);
}

// Hash 2D → [0,1], pour le bruit procédural du portrait et du glitch.
float UiHash21(float2 p)
{
    p = frac(p * float2(123.34, 456.21));
    p += dot(p, p + 45.32);
    return frac(p.x * p.y);
}

// Bruit de valeur bilinéaire, équivalent visuel du bruit 512×512 du portrait.
float UiValueNoise(float2 p)
{
    float2 i = floor(p);
    float2 f = frac(p);
    float2 u = f * f * (3.0 - 2.0 * f);
    float a = UiHash21(i);
    float b = UiHash21(i + float2(1, 0));
    float c = UiHash21(i + float2(0, 1));
    float d = UiHash21(i + float2(1, 1));
    return lerp(lerp(a, b, u.x), lerp(c, d, u.x), u.y);
}

// TSV, utilisé par SG_UI_Portrait et par les conversions de franges.
float3 UiRgbToHsv(float3 c)
{
    float4 K = float4(0.0, -1.0 / 3.0, 2.0 / 3.0, -1.0);
    float4 p = lerp(float4(c.bg, K.wz), float4(c.gb, K.xy), step(c.b, c.g));
    float4 q = lerp(float4(p.xyw, c.r), float4(c.r, p.yzx), step(p.x, c.r));
    float d = q.x - min(q.w, q.y);
    float e = 1.0e-10;
    return float3(abs(q.z + (q.w - q.y) / (6.0 * d + e)), d / (q.x + e), q.x);
}

float3 UiHsvToRgb(float3 c)
{
    float4 K = float4(1.0, 2.0 / 3.0, 1.0 / 3.0, 3.0);
    float3 p = abs(frac(c.xxx + K.xyz) * 6.0 - K.www);
    return c.z * lerp(K.xxx, saturate(p - K.xxx), c.y);
}

float3 UiHueShift(float3 rgb, float phase)
{
    float3 hsv = UiRgbToHsv(rgb);
    hsv.x = frac(hsv.x + phase);
    return UiHsvToRgb(hsv);
}

// Échantillon caméra HDRP : texture2darray, slice 0.
TEXTURE2D_X(_CameraColorTexture);
SAMPLER(sampler_CameraColorTexture);

float3 UiSampleCamera(float2 uv)
{
    return SAMPLE_TEXTURE2D_X(_CameraColorTexture, sampler_CameraColorTexture, uv).rgb;
}
```

**Attention** : `UiValueNoise` est une **reconstruction** (hash + interpolation lisse), pas le hash LCG exact du portrait. Pour une correspondance bit à bit, recopier la fonction du DXBC de `04` ; pour un rendu visuel proche, celle-ci suffit. Le bruit du portrait déforme l'UV de quelques millièmes, l'écart est invisible.

---

## 4. Assemblage par famille

### 4.1 `UI/Glow`

La formule complète est dans [07](07_ui_glow.md). Le pixel shader tient en une passe :

```hlsl
float4 Frag(Varyings input) : SV_Target
{
    float4 tex = SAMPLE_TEXTURE2D(_MainTex, sampler_MainTex, input.uv);
    float4 c = tex * input.color;                 // input.color = vertexColor * _Color
    c.rgb += tex.a * _GlowColor.rgb;              // terme additif
    c.a = tex.a * input.color.a;
    return c;
}
```

État : `Blend SrcAlpha OneMinusSrcAlpha` (5/10) pour la couleur **et** l'alpha, `ZWrite Off`, `ZTest [unity_GUIZTestMode]`, `Cull Off`, file 3000. `_GlowColor.a` n'est pas lu.

Le glow effectif après blend vaut `tex.a² × vertexAlpha × _GlowColor.rgb` : l'alpha est appliqué une fois dans `c.a`, une fois par le blend.

### 4.2 SSU

Utiliser les fonctions de [06 § 7](06_ssu_sprite_shaders.md#7-recette-hlsl) et composer dans l'ordre de la variante. Squelette pour la variante la plus courante (`AddColor + InnerOutline + Ping`, blob 83) :

```hlsl
float4 Frag(Varyings input) : SV_Target
{
    float2 uv = input.uv;
    float4 tex = SAMPLE_TEXTURE2D(_MainTex, sampler_MainTex, uv);
    float3 rgb = tex.rgb;

    rgb = SsuInnerOutline(rgb, uv, _InnerOutlineWidth, _InnerOutlineFade, _InnerOutlineColor.rgb);
    rgb = SsuPing(rgb, _PingPongGlowFrom.rgb, _PingPongGlowTo.rgb,
                  _PingPongGlowFrequency, _PingPongGlowFade, _PingPongGlowContrast);
    rgb = SsuAddColor(rgb, _AddColorColor.rgb, _AddColorFade, _AddColorContrast);

    return float4(rgb, tex.a) * input.color; // GUI SSU : alpha droit
}
```

Pour `Additive SSU`, remplacer la sortie par :

```hlsl
float a = tex.a * input.color.a;
return float4(rgb * input.color.rgb * a, a);
```

Ne pas activer un module dont le mot-clé n'est pas dans le matériau : le résultat ne serait pas la variante retail. Les 26 matériaux et leurs modules sont dans [06 § 6.2](06_ssu_sprite_shaders.md#62-correspondance-matériau--variante).

### 4.3 `SG_UiBlur`

Le shader retail est un **compositeur**, pas un flou. Pour le refaire en HLSL plein écran :

```hlsl
TEXTURE2D_X(_CameraColorTexture);
SAMPLER(sampler_CameraColorTexture);
TEXTURE2D(_MainTex);
SAMPLER(sampler_MainTex);
float4 _Color;

float4 Frag(Varyings input) : SV_Target
{
    float3 scene = SAMPLE_TEXTURE2D_X(_CameraColorTexture, sampler_CameraColorTexture, input.uv).rgb;
    float4 tex   = SAMPLE_TEXTURE2D(_MainTex, sampler_MainTex, input.uv);
    float4 main  = tex * _Color * input.color;
    float3 rgb   = lerp(scene, scene * main.rgb, main.a);
    return float4(rgb * _DeExposureMultiplier, 1.0);
}
```

Le flou doit être fait **avant**, par un custom pass (voir § 6). `_UV_Offset` n'a aucun effet. `_OffScreenRendering` met l'alpha à 0 quand le rendu est hors écran.

### 4.4 `SG_UiMinimap`

Le pixel shader retail échantillonne `_FOWImage` à trois niveaux de mip et combine :

```hlsl
float mip0 = SAMPLE_TEXTURE2D_LOD(_FOWImage, sampler_FOWImage, input.uv, 0).a;
float mip1 = SAMPLE_TEXTURE2D_LOD(_FOWImage, sampler_FOWImage, input.uv, 1).a;
float mip2 = SAMPLE_TEXTURE2D_LOD(_FOWImage, sampler_FOWImage, input.uv, 2).a;
float fow = lerp(saturate(mip0 * 100.0), saturate(mip1 + mip2), _MipBlur);
col.a *= fow;
col.rgb *= col.a; // sortie prémultipliée
```

La RenderTexture doit avoir des mips, un filtre bilinéaire, un wrap clamp, `sRGB = 0`, 256×256. Détail dans [05](05_sg_ui_minimap.md).

### 4.5 `SG_UIHologram`

Pixel shader minimal, si on ne passe pas par Shader Graph :

```hlsl
float2 worldXZ = input.worldPos.xz + _WorldSpaceCameraPos.xz;
float2 noiseUV = worldXZ * _HologramNoiseUV.xy
               + _HologramNoiseUV.zw
               + _Time.y * _HologramNoisePanner.xy;
float4 noise = SAMPLE_TEXTURE2D(_Hologram_Noise, sampler_Hologram_Noise, noiseUV);
float4 main  = SAMPLE_TEXTURE2D(_MainTex, sampler_MainTex, input.uv) * _Color * input.color;
float4 rgb   = lerp(main, main * noise, _NoiseStrength);
rgb.rgb *= 1.0 + exp(_Emission - 3.0);
return float4(rgb.rgb * rgb.a, rgb.a);
```

Le bruit est **world-space** ; utiliser l'UV du `Graphic` casse l'effet. `_Hologram_Noise` est absente de **tous** les bundles (scan brut des deux builds) : utiliser un bruit 2D tilable, et vérifier le rendu avec les valeurs de [09 § 3.2](09_materiaux_et_valeurs.md#32-sg_uihologram--uihologrammat).

### 4.6 `SG_UI_Portrait`

La composition complète est dans [04 § 6](04_sg_ui_portrait.md#6-recette-de-réimplémentation). Ordre à respecter :

```text
UV de base
  → distorsion écran + glitch (2 taps)
  → UV ace (zoom, offset, parallaxe, wrap)
  → bruit procédural sur l'UV FX
  → échantillonnage _Effect_Layer
  → teinte + TSV + _EffectMult
  → aberration chromatique (2e tap _Effect_Layer)
  → pulsation + scanlines
  → fond + effets de fond + ace
  → composition, teinte vertex, alpha prémultiplié
```

Les points qui changent le rendu : `_Distortion_FX_Only` saute la distorsion sur le fond et l'ace ; `_CA_Thickness` peut être négatif ; `_Zoom` et `_UVDefault_*` sont appliqués dans un ordre précis (`+0.5 - 0.5*_Zoom`).

### 4.7 TMP

**Ne pas réécrire TMP.** Utiliser la source réelle `Assets/TextMesh Pro/Shaders/TMP_SDF.shader` (famille `unity/ripped_2026_2_0_0_level2_u6`) et les matériaux `Tomorrow-*`. La fiche [08 § 8.1](08_tmp_sdf.md#81-utiliser-le-shader-tmp-réel-recommandé) donne la procédure. Si le shader doit être modifié, repartir du source et conserver :

- le blend `One` / `OneMinusSrcAlpha` (sortie prémultipliée) ;
- `ZTest [unity_GUIZTestMode]`, `ZWrite 0`, `Cull [_CullMode]` ;
- le packing `v3` / `v4` / `v6` ;
- les 8 variantes de mots-clés.

---

## 5. Shader Graph : reconstruire les quatre graphes

Les shaders `SG_*` ont été compilés depuis Shader Graph. Pour les refaire dans Unity 6 :

1. Créer un **Shader Graph** avec la cible `HDRP/Canvas` pour `SG_UIHologram` et `SG_UI_Portrait`, `HDRP/Unlit` pour `SG_UiBlur` et `SG_UiMinimap`.
2. Ajouter les propriétés du Blackboard avec **les mêmes noms et types** que le retail (voir le layout `UnityPerMaterial` de la fiche correspondante). Les noms sont utilisés par les matériaux existants ; un renommage casse les références.
3. Brancher `Vertex Color` × `_Color` sur la couleur de base. Sans ce nœud, les `Image.color` et les `CanvasGroup` n'ont plus d'effet.
4. Pour les maths non triviales, préférer un nœud **Custom Function** qui appelle les fonctions HLSL des fiches 02–08. Les nœuds `Noise`, `Lerp` et `Power` de Shader Graph ne reproduisent pas toujours les mêmes constantes (bruit, `srgb_encode`, hash) ; un Custom Function garantit la formule.
5. Régler le blend et l'état de passe dans les **Graph Settings** : `Alpha` pour les Canvas, `ZWrite Off`, `ZTest` = `unity_GUIZTestMode` (ou `LEqual` pour les Unlit HDRP), file 3000.
6. Pour `SG_UiBlur`, ne pas essayer de lire la caméra avec un nœud `Scene Color` dans une cible Canvas : le graphe retail utilise une texture2darray globale fournie par le compositeur. La lecture caméra doit passer par un custom pass ou un `FullScreenCustomPass`.

Les listes de nœuds par shader sont dans [02 § 5.2](02_sg_ui_blur.md#52-version-ui-image-si-vous-navez-pas-de-copie-caméra), [03 § 4.2](03_sg_ui_hologram.md#42-shader-graph), [04 § 6.2](04_sg_ui_portrait.md#62-version-shader-graph) et [05 § 5.2](05_sg_ui_minimap.md#52-shader-graph).

**Piège de version** : un Shader Graph `HDCanvasSubTarget` ne génère pas les mêmes passes qu'un `HDUnlitSubTarget`. `SG_UiBlur` et `SG_UiMinimap` ont 5 passes HDRP (dont `ForwardOnly`) ; les Canvas en ont une seule. Choisir la mauvaise cible change le blend, le ZTest et la possibilité d'échantillonner la caméra.

---

## 6. Custom passes manquants

### 6.1 `BlurCustomPass`

Le flou retail est un custom pass gaussien séparable, `_radius: 16`, `_sampleCount: 25`, injecté après `SceneCameraCopy`. Squelette de reconstruction :

```csharp
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.HighDefinition;
using UnityEngine.Experimental.Rendering;

public class BlurCustomPass : CustomPass
{
    public int radius = 16;
    public int sampleCount = 25;

    Material m_Material;
    RTHandle m_Temp;

    protected override void Setup(ScriptableRenderContext renderContext, CommandBuffer cmd)
    {
        m_Material = CoreUtils.CreateEngineMaterial(Shader.Find("Hidden/UI/Blur"));
    }

    protected override void Execute(CustomPassContext ctx)
    {
        var camera = ctx.hdCamera.camera;
        if (m_Temp == null)
        {
            m_Temp = RTHandles.Alloc(
                camera.pixelWidth, camera.pixelHeight,
                colorFormat: GraphicsFormat.R16G16B16A16_SFloat,
                name: "UI_Blur_Temp");
        }

        m_Material.SetFloat("_BlurRadius", radius);
        m_Material.SetInt("_SampleCount", Mathf.Max(sampleCount, 3));

        // Horizontal : caméra -> temp
        m_Material.SetVector("_BlurDirection", new Vector4(1, 0, 0, 0));
        ctx.cmd.SetGlobalTexture("_BlurSource", ctx.cameraColorBuffer);
        HDUtils.DrawFullScreen(ctx.cmd, m_Material, m_Temp, (RTHandle)null, 0);

        // Vertical : temp -> caméra
        m_Material.SetVector("_BlurDirection", new Vector4(0, 1, 0, 0));
        ctx.cmd.SetGlobalTexture("_BlurSource", m_Temp);
        HDUtils.DrawFullScreen(ctx.cmd, m_Material, ctx.cameraColorBuffer, (RTHandle)null, 0);
    }

    protected override void Cleanup()
    {
        CoreUtils.Destroy(m_Material);
        m_Temp?.Release();
        m_Temp = null;
    }
}
```

Shader plein écran associé :

```hlsl
Shader "Hidden/UI/Blur"
{
    SubShader
    {
        Cull Off ZWrite Off ZTest Always
        Pass
        {
        HLSLPROGRAM
            #pragma vertex Vert
            #pragma fragment Frag
            #include "Packages/com.unity.render-pipelines.core/ShaderLibrary/Common.hlsl"
            #include "Packages/com.unity.render-pipelines.high-definition/Runtime/ShaderLibrary/ShaderVariables.hlsl"

            TEXTURE2D_X(_BlurSource);
            SAMPLER(sampler_BlurSource);
            float4 _BlurDirection;
            float _BlurRadius;
            int _SampleCount;

            struct Attributes { uint vertexID : SV_VertexID; };
            struct Varyings
            {
                float4 positionCS : SV_POSITION;
                float2 uv : TEXCOORD0;
            };

            Varyings Vert(Attributes input)
            {
                Varyings o;
                o.positionCS = GetFullScreenTriangleVertexPosition(input.vertexID);
                o.uv = GetFullScreenTriangleTexCoord(input.vertexID);
                return o;
            }

            float4 Frag(Varyings input) : SV_Target
            {
                float2 texel = _BlurDirection.xy * _BlurRadius / _ScreenParams.xy;
                float4 sum = 0;
                float wsum = 0;
                [loop]
                for (int k = 0; k < _SampleCount; k++)
                {
                    float t = (k / max(_SampleCount - 1.0, 1.0)) * 2.0 - 1.0;
                    float w = exp(-t * t * 2.5);
                    sum += SAMPLE_TEXTURE2D_X(_BlurSource, sampler_BlurSource, input.uv + texel * t) * w;
                    wsum += w;
                }
                return sum / max(wsum, 1e-5);
            }
        ENDHLSL
        }
    }
}
```

Montage :

```csharp
var volume = gameObject.AddComponent<CustomPassVolume>();
volume.isGlobal = true;
volume.injectionPoint = CustomPassInjectionPoint.BeforePostProcess; // valeur 3 du retail
volume.customPasses.Add(new BlurCustomPass { radius = 16, sampleCount = 25 });
```

`SceneCameraCopy` doit être exécuté **avant** ce pass : il copie la couleur de la caméra principale dans la cible que lit l'UI. Dans une reconstruction minimale, on peut rendre la caméra principale dans une RT, flouter la RT, puis la donner à `SG_UiBlur` / au compositeur.

### 6.2 Compositeur UI

Le retail compose la `UI Camera` sur la `Main Camera` via un script de compositing (`1511740246`, priorité 0, bloom off). Deux reconstructions possibles :

| Option | Avantage | Inconvénient |
|---|---|---|
| Camera stacking HDRP | proche du retail, pas de blit manuel | demande de configurer `HDAdditionalCameraData` et la cible |
| `RenderTexture` + `RawImage` plein écran | simple, portable | un draw full-screen de plus, gestion du format HDR |

Si on choisit la RT : rendre la caméra UI dans une RT HDR (`R16G16B16A16_SFloat`), puis un `RawImage` sur un canvas overlay avec un shader `Blend One OneMinusSrcAlpha` (ou un compositeur dédié qui fait `dst = src.rgb + dst.rgb * (1 - src.a)`). Ne pas utiliser un `RawImage` avec le blend alpha standard si la RT contient déjà un alpha prémultiplié.

---

## 7. Scène de test et validation

### 7.1 Scène minimale

1. Une caméra HDRP plein écran, un fond coloré ou une scène 3D simple.
2. `UIMenuCanvas` en World Space, `2086.9565 × 1173.913`, scale `0.07319689`, position `(0, 0, 100)`, `planeDistance 100`, `pixelPerfect 1`, `CanvasScaler` 1920×1080 match 0.5, `additionalShaderChannels = TexCoord1 | Normal | Tangent`.
3. Un `Image` par famille, avec le matériau et le sprite retail.
4. Un `TextMeshProUGUI` avec `Tomorrow-Bold SDF_0` et un texte glow.
5. Un `RawImage` pour le portrait et la minimap.
6. Un `CustomPassVolume` avec `BlurCustomPass` si on teste le fond flouté.

### 7.2 Contrôles numériques

| Contrôle | Attendu |
|---|---|
| `UI/Glow` avec `_MainTex` blanc, `_GlowColor = (1,0,0,1)`, vertex blanc | pixel = `(1,0,0)` avec alpha 1 ; pas de halo autour du quad |
| `UI/Glow` avec texture alpha 0.5 | couleur ajoutée = `0.5 × _GlowColor` ; alpha = 0.5 |
| TMP `_OutlineWidth = 0.27`, `_OutlineColor` noir | contour visible même sans mot-clé `OUTLINE_ON` |
| TMP `GLOW_ON` | glow additif après le clip rect, avant le facteur de clip |
| SSU `UI_AddColor_Orange` | AddColor constant (contraste 0), pas de modulation par la luma |
| `SG_UI_Portrait` `Portrait_016_Mad` | pas d'aberration chromatique malgré le cadrage |
| `SG_UiMinimap` avec FOW uniforme | alpha = `lerp(saturate(100×a), saturate(2×a), _MipBlur)` |
| `SG_UiBlur` avec `_MainTex` blanc | scène inchangée (multipliée par 1) |
| `SG_UiBlur` avec `_MainTex` noir | scène éteinte (multipliée par 0) |

### 7.3 Validation des variantes

- **SSU** : activer les mots-clés du matériau (pas plus), compiler, vérifier que le nombre de variantes correspond à `_ui_ssu_param_blobs.json` (60 sous-programmes pixel pour `GUI SSU`, 4 pour `Additive`).
- **TMP** : 8 variantes pixel (`base`, `GLOW_ON`, `CLIP`, `ALPHA`, combinaisons) et 2 vertex. Vérifier que `UNITY_UI_CLIP_RECT` et `UNITY_UI_ALPHACLIP` sont bien compilés au runtime.
- **`UI/Glow`** : 4 variantes pixel (base, alpha clip, clip rect, les deux).
- **Shader Graph** : vérifier le nombre de passes (1 pour Canvas, 5 pour Unlit) et le blend dans le frame debugger.

### 7.4 Capture retail

Pour comparer, capturer le retail avec RenderDoc sur `LoadingScreen` (glow + TMP), `MainMenu` (SSU + portrait) et `UIInGameContent` (minimap + hologramme). Les hash DXBC et les cbuffers sont dans les fiches ; un shader qui ne matche pas le hash peut quand même être visuellement correct, mais un cbuffer décalé ne l'est jamais.

---

## 8. Performance

| Élément | Coût retail | Remarque |
|---|---|---|
| `BlurCustomPass` | 25 taps × 2 passes plein écran | le poste le plus cher ; envisager une demi-résolution seulement si le rendu le permet |
| `SG_UI_Portrait` | 7 textures + 1 tap d'aberration + bruit procédural | 49 matériaux, mais 2 utilisés dans les prefabs |
| `SG_UIHologram` | 2 textures, bruit world-space | 317 références, overdraw élevé |
| `GUI SSU` | 1 texture, 8 taps seulement si InnerOutline | 23 matériaux référencés |
| `UI/Glow` | 1 texture, 4 instructions | négligeable |
| TMP | 1 à 3 textures selon les mots-clés | 4 478 composants, le poste CPU/overdraw principal |

Les matériaux UI ne sont pas batchés entre eux : chaque `UI_AddColor_*` different casse le batch. Le retail utilise des atlas pour limiter les changements de texture ; conserver les sprites dans les mêmes atlas (voir `Documentation/ui_menus/07_donnees_et_localisation.md`).

---

## 9. Checklist de portage

- [ ] Les 124 matériaux sont recréés avec les noms exacts et les mêmes mots-clés (09).
- [ ] Les shaders Canvas utilisent `ZTest [unity_GUIZTestMode]`, `ZWrite Off`, `Cull Off`, blend 5/10.
- [ ] `UIMenuCanvas` est en World Space avec `additionalShaderChannels = 25`.
- [ ] Les sorties prémultipliées (TMP, Hologram, Portrait) gardent le blend retail.
- [ ] `BlurCustomPass` est présent avant le compositeur, avec `radius 16` et `sampleCount 25`.
- [ ] `SG_UiBlur` ne floute pas : il multiplie la couleur caméra.
- [ ] Les 8 variantes TMP et les 4 variantes `UI/Glow` sont compilées.
- [ ] Les 60 sous-programmes SSU sont couverts par les mots-clés des 28 matériaux.
- [ ] Les portraits `_0` / `Tomorrow-*` pointent sur les bons atlas.
- [ ] La scène de test passe les contrôles numériques du § 7.2.

---

## 10. Renvois

| Sujet | Fiche |
|---|---|
| Pipeline, canvas, custom passes | [01](01_pipeline_et_compositing.md) |
| `SG_UiBlur` | [02](02_sg_ui_blur.md) |
| `SG_UIHologram` | [03](03_sg_ui_hologram.md) |
| `SG_UI_Portrait` | [04](04_sg_ui_portrait.md) |
| `SG_UiMinimap` | [05](05_sg_ui_minimap.md) |
| SSU, modules, layouts | [06](06_ssu_sprite_shaders.md) |
| `UI/Glow` | [07](07_ui_glow.md) |
| TMP | [08](08_tmp_sdf.md) |
| Valeurs exactes | [09](09_materiaux_et_valeurs.md) |
| Animations et transitions | [11](11_animations_et_transitions.md) |
| Pièges et limites | [12](12_pieges_et_limites.md) |

Dernière mise à jour : 2026-11-01.
