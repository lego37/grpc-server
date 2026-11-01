# 07 — `UI/Glow` : halo additif des menus

**But** : permettre de réécrire le shader `UI/Glow` et de reproduire exactement le halo des barres de séparation et des blocs animés du `LoadingScreen`. Cette fiche donne le contrat du shader, la formule pixel prouvée par le DXBC, les quatre variantes de mots-clés, les valeurs du matériau retail et une recette HLSL complète.

**Périmètre** : build `37822`, Unity `2022.3.40f1`, HDRP `17.6.0`, bundle Addressables `2fa2b6e70fed51f3d26c422052c7443a.bundle`. Le shader est exporté dans `ripped_2026_2_0_0` sous `Assets/Shader/UI_Glow_0.shader`, mais le fichier est un aplat `//DummyShaderTextExporter` : il ne contient ni le blend, ni le ZTest, ni la formule réelle. Tout ce qui suit vient de `m_ParsedForm`, du bytecode DXBC et du matériau brut.

**Sources** :

| Fichier | Contenu | Fiabilité |
|---|---|---|
| `serveur/analysis/_ui_shader_asm_index.json` | état de la passe, cbuffers, variantes, hashes DXBC | **prouvé** |
| `serveur/analysis/_ui_shader_asm_annotated/UI_Glow__p0_*.asm` | désassemblage des 4 pixel shaders et du vertex shader | **prouvé** |
| `serveur/analysis/_ui_material_values.json` | valeurs du matériau filtrées sur les propriétés du shader | **prouvé** |
| `serveur/analysis/_ui_visual_inventory.json` | références du matériau dans les 131 prefabs UI | **prouvé** |
| `unity/ripped_2026_2_0_0/ExportedProject/Assets/LoadingScreen.prefab` | les quatre `Image` qui utilisent le matériau | **prouvé** |
| `unity/ripped_2026_2_0_0/ExportedProject/Assets/UI_Glow_Menus.mat` | matériau brut, avec ses propriétés obsolètes | **prouvé** |

**Validation** : les 4 variantes pixel et les 4 variantes vertex sont désassemblées ; le vertex est identique dans les quatre variantes (`be52686b…`, 828 octets). La formule pixel tient en 4 instructions. Le matériau n'est référencé que par 4 `Image` de `LoadingScreen.prefab`, et aucun code C# ne modifie `_GlowColor`.

---

## 1. Ce que fait le shader en une phrase

`UI/Glow` est un shader UI **additif** : il échantillonne `_MainTex`, la multiplie par la couleur de vertex (elle-même multipliée par `_Color`), puis ajoute `_GlowColor.rgb × alpha de la texture`. Il ne floute pas, ne dessine pas de contour, n'échantillonne pas l'écran et n'utilise ni le temps ni le bruit.

```hlsl
// pixel, formule complète
float4 tex = _MainTex.Sample(s0, uv * _MainTex_ST.xy + _MainTex_ST.zw);
float4 c   = tex * vColor;              // vColor = vertexColor * _Color
c.rgb     += tex.a * _GlowColor.rgb;    // terme additif
c.a        = tex.a * vColor.a;          // _GlowColor.a n'est jamais lu
return c;
```

C'est donc un **halo plat**, uniforme sur toute la surface du sprite ou du quad. L'effet « halo » vient de la forme du sprite (son alpha) et, si un bloom est appliqué en aval, des valeurs HDR de `_GlowColor`. Le shader lui-même ne produit aucune diffusion.

---

## 2. Contrat du shader

### 2.1 Propriétés déclarées

| Propriété | Type | Défaut | Rôle |
|---|---|---|---|
| `_MainTex` | `2D`, `[PerRendererData]` | `"white"` | texture du sprite ; fournie par le `CanvasRenderer` |
| `_Color` | `Vector` (4) | `(1,1,1,1)` | teinte multipliée à la couleur de vertex |
| `_GlowColor` | `Vector` (4), `[HDR]` | `(0,0,0,0)` | couleur du terme additif ; seul `rgb` est lu |
| `_StencilComp` | `Float` | `8` (`Always`) | comparaison de stencil |
| `_Stencil` | `Float` | `0` | référence de stencil |
| `_StencilOp` | `Float` | `0` (`Keep`) | opération de stencil |
| `_StencilWriteMask` | `Float` | `255` | masque d'écriture |
| `_StencilReadMask` | `Float` | `255` | masque de lecture |
| `_ColorMask` | `Float` | `15` | masque de canaux |
| `_UseUIAlphaClip` | `Float`, `[Toggle(UNITY_UI_ALPHACLIP)]` | `0` | active la variante `UNITY_UI_ALPHACLIP` |
| `_texcoord` | `2D`, `[HideInInspector]` | `"white"` | texture auxiliaire inutilisée |

`_MainTex_ST` n'est pas une propriété déclarée : Unity l'ajoute automatiquement pour `_MainTex` et la place dans `$Globals`.

### 2.2 Tags et état de rendu

| Élément | Valeur | Preuve |
|---|---|---|
| Subshaders | 1 | `m_ParsedForm` |
| Passes | 1, `Default` | `m_ParsedForm` |
| Tags du subshader | `CanUseSpriteAtlas=true`, `IGNOREPROJECTOR=true`, `PreviewType=Plane`, `QUEUE=Transparent`, `RenderType=Transparent` | `m_State.m_Tags` |
| File de rendu | `Transparent` → **3000** | tag `QUEUE` ; `m_CustomRenderQueue: -1` |
| `Cull` | `Off` (`culling: 0`) | `m_State` |
| `ZWrite` | `0` | `m_State.zWrite` |
| `ZTest` | `[unity_GUIZTestMode]` | `m_State.zTest.name` |
| `ZClip` | `1` | `m_State.zClip` |
| Blend couleur | `SrcAlpha` (5) / `OneMinusSrcAlpha` (10) | `m_State.rtBlend0` |
| Blend alpha | `SrcAlpha` (5) / `OneMinusSrcAlpha` (10) | `m_State.rtBlend0` |
| `rtSeparateBlend` | `false` | `m_State` |
| `AlphaToMask` | `0` | `m_State` |
| `Offset` | `0, 0` | `m_State` |
| Stencil | piloté par `_Stencil`, `_StencilComp`, `_StencilOp`, `_StencilReadMask`, `_StencilWriteMask` ; défauts `0 / Always / Keep / 255 / 255` | `m_State.stencilOp` + `m_Props` |
| `ColorMask` | `[_ColorMask]` | `m_State.rtBlend0.colMask` |

> **Correction importante** : le blend réel est `SrcAlpha/OneMinusSrcAlpha` (5/10), **pas** `One/OneMinusSrcAlpha` (1/10). La valeur 1/10 avait été écrite dans une première version de la fiche 01 ; elle est fausse. Le state sérialisé de la passe et le DXBC concordent : la source est multipliée par son alpha avant d'être ajoutée à la destination. Voir § 7 pour la conséquence visuelle.

Le `ZTest` sérialisé porte le **nom** `unity_GUIZTestMode` et non une valeur fixe : c'est le `Canvas` qui fournit la comparaison réelle au moment du rendu. Ne pas remplacer ce nom par `Always` ou `LEqual` dans une reconstruction si le canvas doit rester cohérent avec les autres shaders UI.

### 2.3 Constant buffers

Les constant buffers sont **propres à chaque étape**. Le vertex et le pixel n'utilisent pas les mêmes slots.

| Étape | Slot | Nom | Taille | Membres utiles |
|---|---:|---|---:|---|
| Vertex | `cb0` | `$Globals` | 112 | `_Color` à l'offset **32** |
| Vertex | `cb1` | `UnityPerDraw` | 176 | `unity_ObjectToWorld` à l'offset **0** (matrice 4×4, 64 octets) |
| Vertex | `cb2` | `UnityPerFrame` | 368 | `unity_MatrixVP` à l'offset **272** (matrice 4×4, 64 octets) |
| Pixel | `cb0` | `$Globals` | 112 | `_MainTex_ST` à l'offset **80**, `_GlowColor` à l'offset **96** |
| Pixel | `cb0[4]` | `$Globals` (implicite) | — | `_ClipRect` à l'offset **64**, lu uniquement par les variantes `UNITY_UI_CLIP_RECT` |

Conversion : `cbN[i]` correspond à l'octet `i × 16`. Donc `_ClipRect` = `cb0[4]`, `_MainTex_ST` = `cb0[5]`, `_GlowColor` = `cb0[6]`.

`m_CommonParameters` du pixel ne déclare que `_MainTex_ST` et `_GlowColor` ; il ne déclare pas `_ClipRect`. C'est normal : Unity injecte `_ClipRect` pour les variantes UI qui utilisent le clipping, sans le faire apparaître dans les paramètres communs. Le DXBC des variantes `CLIP_RECT` lit pourtant bien `cb0[4].xy` et `cb0[4].zw`. L'en-tête des fichiers `.asm` correspondants ne liste donc pas `_ClipRect` ; l'offset 64 est prouvé par l'instruction `ge r0.xy, v3.xyxx, cb0[4].xyxx`.

---

## 3. Vertex shader

Le vertex shader est identique dans les quatre variantes de mots-clés (`be52686b8ddd1173c8037a9f87bf93e9682d2c3c050cea2ac876aab29d3d4fca`, 828 octets). Il fait quatre choses :

```hlsl
float4 worldPos = mul(unity_ObjectToWorld, v.position);
o.position      = mul(unity_MatrixVP, worldPos);
o.color         = v.color * _Color;   // teinte appliquée ici, pas dans le pixel
o.uv            = v.uv;               // TEXCOORD0
o.objectPos     = v.position;         // TEXCOORD1, position objet non transformée
```

Le dernier varying est important : le pixel shader ne reçoit pas la position monde, mais la **position objet** `v0.xyzw` telle que fournie par le `CanvasRenderer`. Les variantes `UNITY_UI_CLIP_RECT` comparent `v3.xy` à `_ClipRect` ; `v3` est ce varying `TEXCOORD1`.

Le nom `worldPosition` utilisé dans `UI-Default.shader` de Unity est trompeur : dans le shader standard, `o.worldPosition = v.vertex`, c'est aussi la position objet. Le DXBC de `UI/Glow` fait exactement la même chose.

---

## 4. Pixel shader

### 4.1 Formule de base

Le pixel shader de base fait 4 instructions utiles :

```
mad   r0.xy, v2.xyxx, cb0[5].xyxx, cb0[5].zwzz   // uv * _MainTex_ST.xy + _MainTex_ST.zw
sample r0.xyzw, r0.xyxx, t0.xyzw, s0             // _MainTex
mul   r1.xyz, r0.wwww, cb0[6].xyzx                // tex.a * _GlowColor.rgb
mov   r1.w, l(0)                                  // _GlowColor.a ignoré
mad   o0.xyzw, r0.xyzw, v1.xyzw, r1.xyzw          // tex * vertexColor + (glow, 0)
```

Ce qui donne, en HLSL :

```hlsl
float2 uv  = v.uv * _MainTex_ST.xy + _MainTex_ST.zw;
float4 tex = _MainTex.Sample(s0, uv);
float4 c   = tex * v.color;             // v.color = vertexColor * _Color
c.rgb     += tex.a * _GlowColor.rgb;
// c.a reste tex.a * v.color.a, car r1.w = 0
return c;
```

Points importants :

* `_GlowColor.a` n'est **jamais** lu : le shader force `r1.w = 0` avant l'addition. Mettre `_GlowColor.a` à 0 ou 1 ne change rien.
* Le terme additif est proportionnel à **l'alpha de la texture**, pas à `1 - tex.a`, pas à la luminance, pas à la distance au bord. Un pixel noir opaque reçoit autant de glow qu'un pixel blanc opaque.
* `v.color` contient déjà `_Color` : le pixel shader ne relit pas `_Color`.
* Le sampler est `s0` (mode `default`), la texture `t0`.
* `_MainTex_ST` vaut par défaut `(1,1,0,0)` ; le matériau retail ne le sérialise pas. Le `CanvasRenderer` fournit `_MainTex`, mais pas de transformation d'UV.

### 4.2 Conséquence du blend `SrcAlpha/OneMinusSrcAlpha`

Le blend n'est pas un simple « add ». La couleur écrite est d'abord multipliée par son propre alpha :

```text
srcA = tex.a * vColor.a
src.rgb = tex.rgb * vColor.rgb + tex.a * _GlowColor.rgb

contribution = src.rgb * srcA + dst.rgb * (1 - srcA)
```

Le terme de glow après blending vaut donc :

```text
glow_effectif = tex.a² * vColor.a * _GlowColor.rgb
```

C'est un point contre-intuitif : le glow est multiplié **deux fois** par l'alpha de la texture (une fois dans `tex.a * _GlowColor`, une fois dans le facteur `srcA`). Pour un sprite opaque (`tex.a = 1`), il reste proportionnel à `vColor.a`. Pour un sprite semi-transparent, il décroît quadratiquement.

| Cas | `tex.a` | `vColor.a` | Glow effectif (après blend) |
|---|---:|---:|---|
| Quad opaque, tint opaque | 1 | 1 | `1,0 × _GlowColor` |
| Barre opaque, tint alpha 0,2549 | 1 | 0,2549 | `0,2549 × _GlowColor` |
| Sprite alpha 0,5, tint opaque | 0,5 | 1 | `0,25 × _GlowColor` |
| Sprite alpha 0,5, tint alpha 0,5 | 0,5 | 0,5 | `0,125 × _GlowColor` |

C'est cette double multiplication qui distingue `UI/Glow` d'un shader additif classique en `One/OneMinusSrcAlpha`. Si vous portez le shader avec `Blend One OneMinusSrcAlpha`, le glow sera plus fort et la base ne sera plus atténuée par l'alpha ; le résultat ne correspondra pas au retail.

### 4.3 Variantes de mots-clés

Le shader déclare six mots-clés : quatre pour la stéréo (`STEREO_INSTANCING_ON`, `UNITY_SINGLE_PASS_STEREO`, `STEREO_MULTIVIEW_ON`, `STEREO_CUBEMAP_RENDER_ON`), plus `UNITY_UI_CLIP_RECT` et `UNITY_UI_ALPHACLIP`. Le vertex est commun aux quatre variantes UI ; seul le pixel change.

| Variante | Blob | DXBC | Taille | Ce qui change |
|---|---:|---|---:|---|
| base | 7 | `88feda80e35ce04cc87b7978cf449ddf94c025c9eda4b636a0ceeb9d6d6e7578` | 512 | formule de base |
| `UNITY_UI_ALPHACLIP` | 8 | `365072d44fddf5e5f970e93f8a74bb30e8081ca501b1554dd1784d3ca9fef67a` | 588 | `discard` si alpha < 0,001 |
| `UNITY_UI_CLIP_RECT` | 9 | `96f1c33d56ec66bad8d88b78a38290a6154b1c92e6de4c00989dfaa43abd73d9` | 732 | alpha multiplié par le test `_ClipRect` |
| `CLIP_RECT + ALPHACLIP` | 10 | `d9530bdfbf1ff9f6e1c389e13e0d7147bec7d618dadefdd500b9ca0a5dfc9ca0` | 828 | les deux |

#### Alpha clip

```hlsl
// mad r1.x, r0.w, v1.w, -0.001 ; lt / discard_nz
if (tex.a * v.color.a - 0.001 < 0.0)
    discard;
```

Le test porte sur l'alpha **final** (texture × couleur de vertex, donc × `_Color`). Le seuil est `0.001`, pas `0.5`.

#### Clip rect

```hlsl
// ge r0.xy, v3.xyxx, cb0[4].xyxx
// ge r0.zw, cb0[4].zzzw, v3.xxxy
// and/mul : produit des quatre comparaisons
float inside = (v3.x >= _ClipRect.x) * (v3.y >= _ClipRect.y)
             * (_ClipRect.z >= v3.x) * (_ClipRect.w >= v3.y);
c.a *= inside;
```

Le RGB n'est pas modifié ; seul l'alpha est mis à zéro hors du rectangle. Comme le blend est `SrcAlpha/OneMinusSrcAlpha`, un alpha nul annule aussi la contribution RGB. `_ClipRect` est à `cb0[4]` (offset 64), non déclaré dans `m_CommonParameters` (voir § 2.3).

#### Ordre des opérations dans la variante double

```text
échantillonnage -> couleur de base + glow -> test _ClipRect (alpha)
                -> test alpha clip (discard) -> sortie
```

L'alpha clip est appliqué **après** le clip rect. C'est cohérent avec le DXBC : `o0.w = inside * r1.w`, puis `discard` si `inside * r1.w < 0.001`.

---

## 5. Matériau et usages retail

### 5.1 `UI_Glow_Menus.mat`

| Propriété | Valeur | Remarque |
|---|---|---|
| Shader | `UI/Glow` (GUID export `2c1489bce55aea84897db39e89858677`) | le `.shader` exporté est un aplat |
| `_GlowColor` | `(2,3392336, 2,6832972, 2,828427, 1)` | HDR, blanc froid |
| `_Color` | `(1, 1, 1, 1)` | teinte neutre |
| `_MainTex` | aucune texture (`fileID: 0`) | le défaut `white` s'applique |
| `_MainTex_ST` | non sérialisé → `(1,1,0,0)` | pas de tiling |
| `_UseUIAlphaClip` | `0` | variante de base |
| `_StencilComp` | `8` (`Always`) | pas de test |
| `_Stencil` | `0` | — |
| `_StencilOp` | `0` (`Keep`) | pas d'écriture |
| `_StencilReadMask` | `255` | — |
| `_StencilWriteMask` | `6` (valeur sérialisée) | sans effet tant que `_StencilOp` = Keep |
| `_ColorMask` | `15` | tous les canaux |
| `m_ValidKeywords` | `[]` | aucun mot-clé UI actif au repos |
| `m_InvalidKeywords` | `_DISABLE_SSR_TRANSPARENT`, `_NORMALMAP_TANGENT_SPACE` | résidus HDRP |
| `m_CustomRenderQueue` | `-1` | utilise la queue du shader (3000) |
| Adresse Addressables | `Assets/RGame/Content/UI/Materials/UI_Glow_Menus.mat` | GUID catalogue `0a2e5d77bc662794b82a96b2c8f9acba` |
| GUID export | `f3cdfbdd13a1f5943961d1fcfe57fc62` | utilisé par les prefabs, distinct du GUID catalogue |

Le matériau brut contient aussi `_SrcBlend: 1`, `_DstBlend: 0`, `_ZWrite: 1`, `_CullMode: 2`, `_BaseColor`, `_Smoothness`, etc. **Ces propriétés ne sont pas déclarées par `UI/Glow`** : ce sont des résidus d'un matériau HDRP Lit antérieur. Si on les lit naïvement, on croit que le matériau est opaque avec `One/Zero` et `ZWrite 1`, ce qui est faux. L'état réel de la passe est `SrcAlpha/OneMinusSrcAlpha`, `ZWrite 0`, `Cull Off`.

Le matériau est addressable ; le shader ne l'est pas (il est dans le même bundle, mais sans adresse courte). Les quatre `Image` du prefab référencent le matériau par son GUID d'export `f3cdfbdd…`, pas par le GUID catalogue.

### 5.2 Les quatre `Image` qui l'utilisent

Le matériau n'a que **4 références**, toutes dans `LoadingScreen.prefab`. Aucun autre prefab, scène ou asset ne le référence, et aucun code C# ne modifie `_GlowColor`.

| Chemin | Taille | Couleur | Animation |
|---|---|---|---|
| `LoadingScreen/LoadingTextContainer/LoadingTextText/LoadingTextAnim` | 10 × 26 | `(1,1,1,1)` | Doozy `Fade` 0,75 s, boucle infinie, `play_mode 1` (ping-pong) |
| `LoadingScreen/WaitingForPlayersContainer/GameObject/TopBar` | largeur étirée × 4 | `(0,92156863, 0,9647059, 1, 0,25490198)` | aucune animation propre ; le parent `GameObject` a un `Fade` de 1 s (délai 0,15) et un `Scale` X de 0 à 1 en 2 s |
| `LoadingScreen/WaitingForPlayersContainer/GameObject/BottomBar` | largeur étirée × 4 | idem | idem |
| `LoadingScreen/WaitingForPlayersContainer/Text/LoadingTextAnim` | 10 × 26, position x = 342,46 | `(1,1,1,1)` | Doozy `Fade` 0,75 s, boucle infinie, ping-pong |

Les deux `LoadingTextAnim` sont des **blocs de 10 × 26 px** sans sprite : le glow est donc un rectangle plein, animé en opacité. Les deux barres sont des séparateurs de 4 px dans le panneau « Waiting for players ». Le panneau parent a une `Image` à alpha 0,0509 ; les barres sont les seuls éléments lumineux de ce panneau.

Le prefab contient aussi des copies « shadow » de ces blocs (`LoadingTextShadow/LoadingTextAnim` et `WaitingForPlayersContainer/TextShadow/LoadingTextAnim`) qui **n'utilisent pas** `UI_Glow_Menus` : elles prennent le matériau UI par défaut, avec un alpha de 1 ou 0,0509. Seules les versions de premier plan brillent. C'est un piège de lecture : le nom `LoadingTextAnim` apparaît quatre fois dans le prefab, mais deux seulement portent le glow.

### 5.3 Pourquoi un matériau HDRP Lit a des résidus

Le matériau a probablement été dupliqué depuis un matériau HDRP puis son shader a été remplacé par `UI/Glow`. Unity conserve les propriétés sérialisées qui ne sont plus déclarées, et les mots-clés invalides (`m_InvalidKeywords`). C'est fréquent dans ce build : ne jamais déduire l'état d'un matériau UI de la liste complète de ses propriétés. Il faut recouper avec :

1. les propriétés déclarées dans `m_PropInfo` du shader ;
2. les layouts `m_CommonParameters` / parameter blobs ;
3. l'état `m_State` de la passe ;
4. le DXBC.

---

## 6. Recette de réimplémentation

### 6.1 Shader UI complet (HLSL/CG)

Le shader suivant reproduit le comportement retail, y compris le blend, le ZTest de canvas, le stencil, le clip rect et l'alpha clip. Il fonctionne dans un projet Unity 2022 ou Unity 6 avec un canvas HDRP, car il ne dépend d'aucune API HDRP : c'est un shader UI classique.

```hlsl
Shader "UI/Glow"
{
    Properties
    {
        [PerRendererData] _MainTex ("Sprite Texture", 2D) = "white" {}
        _Color ("Tint", Color) = (1,1,1,1)
        [HDR] _GlowColor ("Glow Color", Vector) = (0,0,0,0)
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
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #pragma target 2.0
            #pragma multi_compile_local _ UNITY_UI_CLIP_RECT
            #pragma multi_compile_local _ UNITY_UI_ALPHACLIP

            #include "UnityCG.cginc"
            #include "UnityUI.cginc"

            struct appdata_t
            {
                float4 vertex   : POSITION;
                float4 color    : COLOR;
                float2 texcoord : TEXCOORD0;
                UNITY_VERTEX_INPUT_INSTANCE_ID
            };

            struct v2f
            {
                float4 vertex        : SV_POSITION;
                float4 color         : COLOR;
                float2 texcoord      : TEXCOORD0;
                float4 worldPosition : TEXCOORD1;
                UNITY_VERTEX_OUTPUT_STEREO
            };

            sampler2D _MainTex;
            float4 _MainTex_ST;
            float4 _Color;
            float4 _GlowColor;
            float4 _ClipRect;

            v2f vert (appdata_t v)
            {
                v2f o;
                UNITY_SETUP_INSTANCE_ID(v);
                UNITY_INITIALIZE_VERTEX_OUTPUT_STEREO(o);
                o.worldPosition = v.vertex;              // position objet, comme le DXBC
                o.vertex        = UnityObjectToClipPos(v.vertex);
                o.color         = v.color * _Color;
                o.texcoord      = TRANSFORM_TEX(v.texcoord, _MainTex);
                return o;
            }

            float4 frag (v2f i) : SV_Target
            {
                float4 tex   = tex2D(_MainTex, i.texcoord);
                float4 color = tex * i.color;
                color.rgb   += tex.a * _GlowColor.rgb;

                #ifdef UNITY_UI_CLIP_RECT
                color.a *= UnityGet2DClipping(i.worldPosition.xy, _ClipRect);
                #endif

                #ifdef UNITY_UI_ALPHACLIP
                clip(color.a - 0.001);
                #endif

                return color;
            }
            ENDCG
        }
    }
}
```

Différences volontaires avec le shader retail :

* le nom de la passe `Default` est conservé ; Unity n'en dépend pas ;
* `UnityGet2DClipping` utilise `i.worldPosition.xy`, qui contient `v.vertex` comme dans le DXBC ;
* `_GlowColor` est déclaré en `float4` (pas `fixed4`) pour conserver les valeurs HDR ;
* `Blend SrcAlpha OneMinusSrcAlpha` est le point le plus important : ne pas le remplacer par `Blend One OneMinusSrcAlpha`.

### 6.2 Équivalent Shader Graph

Un Shader Graph Canvas (HDRP) peut reproduire la formule, mais il faut vérifier manuellement le blend et le ZTest :

1. `Sample Texture 2D` sur `_MainTex`, UV0.
2. `Vertex Color` × `_Color` → couleur de vertex.
3. `Sample × Vertex Color` → couleur de base.
4. `Split` de l'alpha du sample × `_GlowColor` → ajout au RGB.
5. Alpha de sortie = alpha du sample × alpha de vertex.
6. Surface `Transparent`, blend `Alpha` (qui donne `SrcAlpha/OneMinusSrcAlpha`), `ZWrite Off`.
7. `Alpha Clip` avec seuil `0.001` pour la variante `UNITY_UI_ALPHACLIP`.
8. `Clip Rect` via une `Custom Function` qui appelle `UnityGet2DClipping(position, _ClipRect)` ; le Canvas target de Shader Graph n'expose pas toujours `_ClipRect`.
9. Stencil et `ZTest [unity_GUIZTestMode]` ne sont pas exposés par le Canvas target ; pour une fidélité complète, utiliser le shader HLSL ci-dessus.

Le Shader Graph n'apporte rien ici : le shader fait quatre instructions et doit contrôler finement le blend, le stencil et le clip. Le HLSL est plus court et plus fidèle.

---

## 7. Pièges et limites

1. **Blend réel = 5/10, pas 1/10.** Le state de la passe donne `srcBlend: 5`, `destBlend: 10`, `srcBlendAlpha: 5`, `destBlendAlpha: 10`, `rtSeparateBlend: false`. La valeur `One/OneMinusSrcAlpha` était une erreur de la première fiche 01. Avec `One/OneMinusSrcAlpha`, la base n'est plus atténuée par l'alpha et le glow n'est multiplié qu'une fois : le rendu est plus lumineux et plus « plein ».
2. **Le glow est multiplié deux fois par l'alpha.** Voir § 4.2. C'est la conséquence directe du blend 5/10 et de `c.rgb += tex.a * glow`.
3. **`_GlowColor.a` est ignoré.** Le shader force `r1.w = 0`. La valeur 1 du matériau n'a aucun effet.
4. **Le glow n'est pas un halo.** Il n'y a ni blur, ni kernel, ni distance au bord. La forme vient de l'alpha du sprite ; le flou éventuel vient de `BlurCustomPass` ou d'un bloom, pas de ce shader.
5. **`_MainTex` est blanche dans `LoadingScreen`.** Les quatre `Image` n'ont pas de sprite (`m_Sprite: {fileID: 0}`) et le matériau n'assigne pas `_MainTex`. Le glow est donc un rectangle plein. Si vous assignez un sprite, le glow suivra son alpha, pas son contour.
6. **Les propriétés HDRP du matériau sont des résidus.** `_SrcBlend: 1`, `_DstBlend: 0`, `_ZWrite: 1`, `_CullMode: 2` ne sont pas déclarées par `UI/Glow` et ne doivent pas être utilisées pour déduire l'état. Le matériau contient aussi `_BaseColor`, `_Smoothness`, `_NormalMap`, etc.
7. **Le `.shader` exporté est un aplat.** Il déclare `Tags { "RenderType"="Opaque" }`, `LOD 200`, et ne contient ni `Blend` ni `ZWrite`. Le code réel n'existe que dans le DXBC du bundle.
8. **`_ClipRect` n'est pas dans `m_CommonParameters`.** Les variantes `CLIP_RECT` lisent `cb0[4]` (offset 64), mais l'en-tête `.asm` ne le liste pas. C'est un cas particulier des shaders UI intégrés ; ne pas en conclure que le layout est faux.
9. **Le ZTest dépend du canvas.** Le state sérialise le nom `unity_GUIZTestMode`, pas une valeur. La comparaison réelle est fournie par le `Canvas` ; un shader qui code `ZTest Always` en dur peut changer l'ordre de dessin des éléments UI.
10. **Le matériau est addressable, le shader ne l'est pas.** L'adresse catalogue du matériau est `Assets/RGame/Content/UI/Materials/UI_Glow_Menus.mat` (GUID `0a2e5d77…`) ; le prefab utilise le GUID d'export `f3cdfbdd…`. Ne pas confondre les deux.
11. **Le shader n'est utilisé que par le `LoadingScreen`.** Malgré son nom générique, il n'y a qu'un matériau et quatre `Image` dans tout le build UI scanné. Ne pas le prendre pour le shader de halo général des menus ; les halos des boutons et des cadres viennent de `GUI SSU` (`_ENABLEPINGPONGGLOW_ON`, `_ENABLESHINE_ON`, `_ENABLEHOLOGRAM_ON`). Voir [06](06_ssu_sprite_shaders.md).
12. **Le bloom n'est pas dans le shader.** La `UI Camera` a `EnableBloom: 0` dans son compositing (voir [01](01_pipeline_et_compositing.md)). Les valeurs > 1 de `_GlowColor` sont donc surtout une marge de saturation ; si vous ajoutez un bloom en reconstruction, elles produiront un halo, mais ce ne sera pas le comportement retail exact.

---

## 8. Vérifications rapides

* Le matériau doit avoir `_GlowColor` ≈ `(2.339, 2.683, 2.828, 1)` ; si `_GlowColor` est `(0,0,0,0)`, aucun glow.
* Le blend doit être `SrcAlpha/OneMinusSrcAlpha` (5/10) sur la couleur **et** l'alpha.
* `ZWrite` doit être `0`, `Cull Off`, `ZTest [unity_GUIZTestMode]`.
* `_MainTex` doit être blanche ou avoir un alpha ; sinon le glow est nul.
* Si le glow est trop fort : vérifier qu'on n'a pas mis `Blend One OneMinusSrcAlpha` ni oublié que le terme est multiplié par `tex.a²`.
* Si le glow ne suit pas un masque : vérifier que la variante `UNITY_UI_CLIP_RECT` est active et que `_ClipRect` est bien à `cb0[4]` (offset 64).
* Si le glow ne s'affiche pas du tout : vérifier que le matériau n'est pas resté sur un shader HDRP Lit (le shader doit être `UI/Glow`, GUID `2c1489bc…`).

---

## 9. Annexe — preuves et fichiers

### 9.1 Variantes DXBC

| Étape | Blob | Hash | Taille | Fichier |
|---|---:|---|---:|---|
| Vertex | 1–4 | `be52686b8ddd1173c8037a9f87bf93e9682d2c3c050cea2ac876aab29d3d4fca` | 828 | `UI_Glow__p0_vertex_*.asm` |
| Pixel base | 7 | `88feda80e35ce04cc87b7978cf449ddf94c025c9eda4b636a0ceeb9d6d6e7578` | 512 | `UI_Glow__p0_pixel_base_88feda80.asm` |
| Pixel ALPHACLIP | 8 | `365072d44fddf5e5f970e93f8a74bb30e8081ca501b1554dd1784d3ca9fef67a` | 588 | `UI_Glow__p0_pixel_UNITY_UI_ALPHACLIP_365072d4.asm` |
| Pixel CLIP_RECT | 9 | `96f1c33d56ec66bad8d88b78a38290a6154b1c92e6de4c00989dfaa43abd73d9` | 732 | `UI_Glow__p0_pixel_UNITY_UI_CLIP_RECT_96f1c33d.asm` |
| Pixel CLIP+ALPHA | 10 | `d9530bdfbf1ff9f6e1c389e13e0d7147bec7d618dadefdd500b9ca0a5dfc9ca0` | 828 | `UI_Glow__p0_pixel_UNITY_UI_CLIP_RECT-UNITY_UI_ALPHACLIP_d9530bdf.asm` |

Le shader a `blob_size: 7292`, `blob_entries: 11`, `dxbc_entries: 8` : 4 vertex + 4 pixel, plus 3 entrées de paramètres.

### 9.2 Commandes de reproduction

```powershell
cd 'E:\Battle Aces (Beta)\work\serveur\analysis'

# état de la passe + variantes + hashes
python -u -c "import json; d=json.load(open('_ui_shader_asm_index.json',encoding='utf-8')); print(json.dumps(d['shaders']['UI/Glow'],ensure_ascii=False,indent=1))"

# désassemblage (écrit les .asm)
python -u _ui_shader_disasm.py

# valeurs du matériau
python -u _ui_material_values.py
```

### 9.3 Fichiers liés

| Fiche | Contenu |
|---|---|
| [01_pipeline_et_compositing.md](01_pipeline_et_compositing.md) | caméras, canvas, custom passes ; le blend de `UI/Glow` y est corrigé |
| [06_ssu_sprite_shaders.md](06_ssu_sprite_shaders.md) | les vrais halos et effets des boutons/cadres (`GUI SSU`) |
| [08_tmp_sdf.md](08_tmp_sdf.md) | halos des textes TMP (`_GlowColor`, `_GlowPower`) |
| [10_recettes_hlsl_et_shadergraph.md](10_recettes_hlsl_et_shadergraph.md) | recettes transverses |
| [12_pieges_et_limites.md](12_pieges_et_limites.md) | journal des pièges |

Le shader `UI/Glow` n'a **aucun** lien avec `SG_UiBlur`, `SG_UIHologram`, `SG_UI_Portrait` ou `SG_UiMinimap` : il ne fait pas partie des Shader Graphs HDRP et n'utilise pas `ShaderVariablesGlobal`. Il ne dépend que de `$Globals`, `UnityPerDraw` et `UnityPerFrame`.
