# 12 — Pièges, erreurs corrigées et limites

> **Note de preuve** : les mentions « limite » de cette fiche remplacent « inféré ». Elles portent sur l'association **nom ↔ offset** de paramètres HDRP et le sens de `FadeOut`, lues dans du **bytecode DXBC** compilé ; épuisement dans ../../LEDGER/04_points_ouverts.md §3.13.


**But** : garder la trace des fausses pistes, des valeurs corrigées et des zones encore non prouvées de la pile de rendu UI, pour qu'une session suivante ne refasse pas les mêmes essais. Cette fiche est le **journal de bord** des fiches 01–11.

**Périmètre** : shaders, matériaux, composition HDRP et animations des menus retail (`Battle Aces (Beta) - free`, build `37822`). Les pièges de lancement, de flow graph, de localisation et de GUID sont dans [`../09_echecs_et_pieges.md`](../09_echecs_et_pieges.md) ; cette fiche ne les répète pas.

**Règle de lecture** : chaque affirmation porte un niveau de preuve.

| Niveau | Signification |
|---|---|
| **Prouvé** | lu dans un asset, un DXBC, un parameter blob ou un dump IL |
| **Limite** | déduit d'un ensemble cohérent, mais sans preuve directe |
| **Reconstruction** | proposition pour le projet Unity 6, non retail |

---

## 1. Les cinq erreurs de méthode à ne pas refaire

1. **Lire le `.shader` exporté comme source.** Tous les shaders spécifiques au jeu sont des aplats `//DummyShaderTextExporter`. Le fichier ne contient ni `Blend`, ni `ZWrite`, ni la formule. Il ne sert qu'à récupérer les noms de propriétés.
2. **Lire `m_CommonParameters` pour reconstruire un constant buffer pixel.** Pour SSU et TMP, il est partiel ou vide. Les layouts réels viennent des **parameter blobs** référencés par `m_PlayerSubPrograms[3][i].m_ParameterBlobIndex[3][i]`.
3. **Lire `m_NameIndices` comme un layout.** C'est une table de noms triée, sans offsets. Elle ne dit pas où est `_AddColorColor`.
4. **Prendre le GUID d'export pour le GUID catalogue.** Ce sont deux espaces distincts. `UI_Glow_Menus` : export `f3cdfbdd…`, catalogue `0a2e5d77…`.
5. **Croire qu'un mot-clé suffit à changer le shader.** `_SINEGLOWMASKTOGGLE_ON` compile un pixel identique à la base ; `_UV_Offset` n'est lu par aucun chunk. Un mot-clé ou une propriété peut être sérialisé sans effet.

---

## 2. Journal des corrections

Chaque ligne est une valeur qui a été écrite fausse dans une version précédente de la documentation, puis corrigée par une preuve plus forte.

| # | Sujet | Version fausse | Valeur prouvée | Preuve | Conséquence si on garde l'erreur |
|---:|---|---|---|---|---|
| 1 | Blend de `UI/Glow` | `One / OneMinusSrcAlpha` (1/10) | `SrcAlpha / OneMinusSrcAlpha` (5/10), `rtSeparateBlend: 0` | `m_ParsedForm` de la passe `Default` | glow trop lumineux, base non atténuée |
| 2 | `UI_CustomBlur._DstBlend` | `0` | `10` (`OneMinusSrcAlpha`) | `m_SavedProperties` du matériau | fond noir au lieu d'un composite |
| 3 | `UI_MinimapFOW._DstBlend` | `0` | `10` | `m_SavedProperties` du matériau | minimap opaque |
| 4 | Ease Doozy 15 | `OutQuint` | `OutQuart` | IL de `QuarticEaseOutEasing.Calculate` | courbes trop agressives |
| 5 | Ease Doozy 18 | confondu avec 15 | `OutQuint` | table de l'enum + IL | mauvais lissage |
| 6 | TMP `cb0[21]` | `.y = _GlowInner`, `.z = _GlowOuter` | `.y = _GlowOuter`, `.z = _GlowInner` | DXBC + ordre du cginc | halo inversé (contour externe/interne) |
| 7 | Layout pixel SSU | déduit de `m_CommonParameters` | parameter blobs par variante de mots-clés | `_ui_ssu_param_blobs.json` | offsets faux, valeurs d'un autre matériau |
| 8 | Crop d'atlas | `atlasRectOffset` | `m_RD.textureRect` | objets `Sprite` du bundle | bande voisine dans les icônes |
| 9 | Namespace des transitions | `Doozy.UIManager.UIAnimator` | `Doozy.Runtime.Reactor.Animators.UIAnimator` | `UIAnimator.cs` + GUID `4e759da7…` | type introuvable, animations perdues |
| 10 | Cast des eases | `(DG.Tweening.Ease)doozyEase` | table de correspondance explicite | ordres d'enum différents | easings décalés |
| 11 | `atlasRectOffset` | considéré comme un offset de rect | simple métadonnée d'import | `Sprite` sérialisés | sprites rognés au mauvais endroit |
| 12 | Rôle de `SG_UiBlur` | « shader de flou » | compositeur screen-space | DXBC `efad6a3c` | aucun flou reproduit |
| 13 | `_UV_Offset` de `UI_CustomBlur` | utilisé pour décaler l'UV | jamais lu par les chunks compilés | index des constant buffers | décalage inexistant |
| 14 | `_GlowColor.a` de `UI/Glow` | utilisé comme intensité | forcé à 0 dans le shader | DXBC `88feda80` | glow multiplié à tort |
| 15 | `m_IsActive` | état d'affichage runtime | état sérialisé de repos | ViewModels + `UIContainer` | écrans crus cachés alors qu'ils sont pilotés |
| 16 | `Ease 15` dans les tableaux d'animations | `OutQuint` | `OutQuart` | IL | 1 161 canaux mal nommés |
| 17 | TMP bold 2022 | `texcoord0.w` (source U6) | `texcoord1.y` / `v4.y` | DXBC 2022 | bold et échelle faux |
| 18 | `UIAnimator` / `UIContainer` | types interchangeables | l'un anime, l'autre ouvre/ferme | IL de `UIContainer.Show()` | transitions cherchées au mauvais endroit |
| 19 | Formule `Spring` | `1 - exp(-6t)·cos(10t)` (approximation) | `(sin((2.5·t³+0.2)·π·t)·(1-t)^2.2 + t)·(1.2·(1-t)+1)` | désassemblage `SpringEasing.Calculate` `0x180934510` (`powf` + `sinf`) | ressort visuellement faux |

> **Leçon** : une valeur de matériau n'est jamais une preuve d'état de rendu. L'état vient de `m_ParsedForm` ; la valeur vient de `m_SavedProperties` ; l'algorithme vient du DXBC. Les trois doivent concorder.

---

## 3. Pièges d'extraction

### 3.1 Le `.shader` exporté est un aplat

`Assets/Shader/*.shader` contient les propriétés, puis un `SubShader` généré par `DummyShaderTextExporter` :

```hlsl
Tags { "RenderType"="Opaque" }
LOD 200
// un seul _MainTex.Sample
```

Aucun `Blend`, aucun `ZWrite`, aucune passe réelle. Ne jamais compiler ce fichier pour juger du rendu, et ne jamais conclure « le shader est opaque » à partir de son tag.

**Ce qu'on peut encore y lire** : les noms et types de propriétés, les mots-clés déclarés, l'éditeur (`TMP_SDFShaderGUI`), le fallback. Le reste est dans le bundle.

### 3.2 `m_CommonParameters` n'est pas le layout

Pour les shaders UI intégrés (SSU, TMP), `m_CommonParameters` ne liste qu'une partie des uniformes. Exemple TMP : il contient `_FaceColor`, `_OutlineWidth`, `_ScaleRatioA`, mais **ni** `_GlowColor`, **ni** `_ClipRect`, **ni** `_ScaleRatioB`. Pourtant le pixel shader les lit.

Méthode correcte :

1. lire `m_PlayerSubPrograms[3][i].m_ParameterBlobIndex[3][i]` (index par étape) ;
2. extraire l'entrée correspondante de la table de blobs ;
3. décoder le blob de paramètres (section `8` = cbuffers chaînés, section `0` = textures) ;
4. annoter les registres lus dans le DXBC.

Les blobs vertex et pixel sont **différents** et ne se déduisent pas l'un de l'autre.

### 3.3 Le packing SSU change à chaque variante

`_AddColorColor` est à l'offset `128` dans une variante, `192`, `240`, `256` ou `272` dans d'autres. Un offset codé en dur ne vaut que pour **une** combinaison de mots-clés.

Conséquence : un script qui prend « le layout du shader » et l'applique à tous les matériaux produit des valeurs fausses. Utiliser `_ui_ssu_param_blobs.json`, qui indexe par sous-programme et par variante.

### 3.4 Les slots de texture changent aussi

| Variante SSU | `t0` | `t1` | `t2` |
|---|---|---|---|
| base / InnerOutline / Ping / Shine / AddColor | `_MainTex` | — | — |
| Hologram / Glitch / Pixelate | `_UberNoiseTexture` | `_MainTex` | — |
| Minimap retail | `_MainTex` | — | `_FOWImage` (variante transparente) |

Un binding fixe `t0 = _MainTex` est faux pour la moitié des matériaux.

### 3.5 Le blob shader a un format précis

Le blob décompressé commence par un `uint32 count`, suivi de `count` entrées de 12 octets `(offset, taille, 0)`. Chaque entrée pointe soit un DXBC, soit un blob de paramètres.

`D3DDisassemble` de `d3dcompiler_47.dll` exige un DXBC de **taille exacte** : passer tout le blob ou tronquer à 4 octets près renvoie `E_INVALIDARG`. `m_BlobIndex` référence l'entrée ; `m_KeywordIndices` référence `m_ParsedForm.m_KeywordNames`, pas la table de blobs.

### 3.6 Les en-têtes `.asm` n'annoteront pas tout

Les variantes `UNITY_UI_CLIP_RECT` de `UI/Glow` et de TMP lisent un `_ClipRect` implicite (`cb0[4]`, offset 64 ; `cb0[26]`, offset 416 pour TMP). Il n'est pas dans `m_CommonParameters`, donc l'outil ne l'annote pas. Ne pas conclure que le layout est faux : vérifier l'instruction (`mov` depuis `cb0[4]`).

### 3.7 Le source TMP Unity 6 n'est pas le DXBC 2022

Le dépôt contient `Assets/TextMesh Pro/Shaders/` en U6. Le DXBC 2022 est identique **sauf** le packing échelle/bold :

- U6 : `texcoord0.w` ;
- 2022 : `v4.y` (`TEXCOORD1`).

Copier le shader U6 sur un mesh 2022 donne un bold et une échelle faux. La formule TMP de la fiche 08 est celle du DXBC 2022.

### 3.8 UnityPy ne lit pas 95 555 `MonoBehaviour` d'un coup

Le bundle `2fa2b6e70fed51f3d26c422052c7443a.bundle` (1,1 Go, 265 728 objets) provoque un `access violation` (`exit=-1073741819`) en lecture massive. Cibler par :

- type (`SpriteAtlas`, `Shader`, `Material`, `FontAsset`) ;
- `container` / `PathID` ;
- petit lot, écriture immédiate, libération.

Voir [`../09_echecs_et_pieges.md`](../09_echecs_et_pieges.md) §3.

### 3.9 Les dumps PowerShell sont en UTF-16LE

`python script.py > dump.json` sous PowerShell 5.1 écrit UTF-16LE avec BOM. `json.load(..., encoding='utf-8')` échoue sur `0xff in position 0` alors que le dump est complet. Convertir avant analyse (voir `../09_echecs_et_pieges.md` §16).

---

## 4. Pièges par famille

### 4.1 `SG_UiBlur` (fiche 02)

- Ce n'est **pas** un flou : c'est un compositeur `t1 + _MainTex`, avec `_OffScreenRendering`, `_RTScale`, `_DeExposureMultiplier`.
- Le flou réel vient de `BlurCustomPass` (rayon 16, 25 échantillons).
- Le subshader 1 est vide ; seules les passes HDRP du subshader 0 existent.
- `_UV_Offset` n'est lu par aucun chunk.

### 4.2 `SG_UiHologram` (fiche 03)

- L'UV de bruit est `_HologramNoiseUV.zw + time * _HologramNoisePanner.xy + world.xz * _HologramNoiseUV.xy`.
- La sortie est **prémultipliée** ; le blend `1/1` du matériau n'est pas un blend UI standard.
- `_Hologram_Noise` = `scanline_distorted.png` (bundle `c072a1a9…`) ; voir [03 §3.1](03_sg_ui_hologram.md).

### 4.3 `SG_UI_Portrait` (fiche 04)

- Ne pas utiliser `_MainTex` : aucune texture n'y est assignée.
- `_Distortion_FX_Only = 1` inverse la logique d'UV : fond et ace en UV brute, seule la couche d'effets est déformée.
- Le glitch est un atlas 4×4, pas un bruit continu.
- `_CA_Thickness` négatif inverse le décalage ; ne pas le clamper.
- La prémultiplication finale est obligatoire avec le blend 5/10.
- `Portrait_016_Mad` n'a pas d'aberration chromatique alors que `016_Default` en a une.

### 4.4 `SG_UiMinimap` (fiche 05)

- `_MainTex` n'est pas toujours `t0` : la variante transparente utilise `t2`, `_FOWImage` passe `t3`.
- `_MipBlur = 1` est le **maximum** de flou, pas « net ».
- Sans mips, `_MipBlur` ne fait rien.
- La RenderTexture FOW est linéaire (`sRGB: 0`), 256×256, avec mips.
- `Hidden/MinimapFogOfWar` **écrit** la RT ; il ne l'affiche pas.

### 4.5 SSU (fiche 06)

- `m_NameIndices` n'est pas un layout.
- Les offsets et les slots changent par variante.
- `_PingPongGlowFade` multiplie ; `_PingPongGlowContrast` est l'exposant de la luma.
- `_InnerOutlineColor.a` est ignoré.
- `Additive SSU` prémultiplie puis re-multiplie par l'alpha (blend `SrcAlpha/One`) : l'alpha est appliqué deux fois.
- Le blend alpha de `GUI SSU` est `One/OneMinusSrcAlpha`, pas le blend standard.
- Les couleurs sont HDR (jusqu'à 27,4) : ne pas clamper.
- Les modules désactivés sérialisent quand même leurs valeurs (`UI_AddColor_UIGrid` : `_GlitchBrightness = 4` sans `_ENABLEGLITCH_ON`).

### 4.6 `UI/Glow` (fiche 07)

- Blend réel 5/10 ; le glow effectif vaut `tex.a² × vertexAlpha × _GlowColor.rgb`.
- Ce n'est ni un blur ni un contour : la forme vient de l'alpha du sprite.
- `_GlowColor.a` est forcé à 0.
- `_MainTex` est vide dans `LoadingScreen` : le glow est un rectangle plein.
- Les propriétés HDRP du matériau (`_SrcBlend: 1`, `_DstBlend: 0`, `_ZWrite: 1`) sont des résidus.
- Le shader n'est utilisé que par 4 `Image` de `LoadingScreen`, pas par tous les halos des menus.

### 4.7 TMP SDF (fiche 08)

- Blend `One / OneMinusSrcAlpha` (1/10) avec sortie prémultipliée. Ne pas le remplacer par 5/10.
- `_GlowColor.a` **est** lu ici (`saturate(2 * a * glow)`), contrairement à `UI/Glow`.
- `_GlowInner` et `_GlowOuter` sont inversés entre le bloc `Properties` et le cginc ; le DXBC lit `.y = Outer`, `.z = Inner`.
- `_MainTex_ST` n'est pas lu : l'UV d'atlas est brute.
- `OUTLINE_ON`, `BEVEL_ON`, `UNDERLAY_ON` ne sont pas compilés : `_OutlineWidth` dessine toujours un contour.
- Les mots-clés UI (`UNITY_UI_CLIP_RECT`, `UNITY_UI_ALPHACLIP`) sont ajoutés par uGUI au runtime, pas dans `m_ValidKeywords`.
- Les trois familles d'assets (canonique, `_0`, `Resources`) ne sont pas interchangeables : les GUID de police et d'atlas diffèrent.
- `_ShaderFlags`, `_MaskCoord`, `_TextureWidth/Height`, `_ScaleRatioC` ne sont pas lus par les programmes compilés.

### 4.8 Matériaux et valeurs (fiche 09)

- Le matériau n'est pas le shader : `UIHologram.mat` ≠ `SG_UIHologram.mat`, `UI_CustomBlur.mat` ≠ `SG_UiBlur.mat`.
- Les matériaux `SG_*` créés par Unity (file `-1`, peu de propriétés) ne sont pas utilisés.
- Ne pas compter les références YAML comme des instances : un prefab peut référencer 20 fois le même matériau, et un chargement par code n'apparaît pas.
- Le 31e matériau « référencé » est un GUID nul (`0000000000000000f000000000000000`) : référence cassée, pas matériau invisible.
- `_ui_material_values.py` ne choisit qu'un layout par shader ; pour SSU, utiliser les layouts par variante.

---

## 5. Pièges de composition et de canvas

| Piège | Réalité | Source |
|---|---|---|
| `UIMenuCanvas` est un canvas écran | **World Space**, `2086,9565 × 1173,913`, scale `0,07319689`, position `(0,0,100)`, plane distance 100 | `UIMenuCanvas.prefab` |
| Les canaux de vertex sont suffisants par défaut | `m_AdditionalShaderChannelsFlag: 25` = `TexCoord1 \| Normal \| Tangent`, requis par TMP et SSU | `Canvas` |
| Le bloom fait briller les halos | `EnableBloom: 0` sur la `UI Camera` | compositing HDRP |
| `ZTest` vient du shader | `ZTest [unity_GUIZTestMode]` : la valeur réelle vient du `Canvas` | `m_ParsedForm` |
| Un `CanvasGroup` règle l'ordre | Il ne change que l'alpha et l'interactivité ; l'ordre vient de la hiérarchie / `sortingOrder` | `CanvasGroup` |
| Le stencil est optionnel | `_StencilComp: 8` (`Always`), `_StencilWriteMask: 6`, `_ColorMask: 15` : les masques UI en dépendent | matériaux |
| `UI_Glow_Menus` est un halo général | 4 références, toutes dans `LoadingScreen` | `_ui_visual_inventory.json` |

**Custom passes manquantes en HDRP 17.6** : `ProgressBarCustomPass`, `BlurCustomPass`, `SceneCameraCopy`, `FogOfWarOverlayPass`. Elles sont propres au jeu et doivent être réécrites ; ne pas les chercher dans le package HDRP.

---

## 6. Pièges d'animation

Les détails sont dans [11](11_animations_et_transitions.md) ; voici les erreurs qui coûtent le plus de temps.

1. **`OnStartBehaviour` vaut 1 par défaut**, pas 0 : la plupart des composants jouent au `Start` **et** à chaque `OnEnable`.
2. **`AnimationType` est un label**, pas le canal : seul `Move.Enabled` / `Fade.Enabled` décide.
3. **`FromValue` / `ToValue` font foi** ; les champs `Start*`, `*CustomValue`, offsets et directions peuvent être périmés.
4. **Les catégories désactivées contiennent des valeurs fausses** (`Vignette.Move.FromValue.x = -3860`).
5. **`CanvasGroup.m_Alpha` sérialisé est l'état de repos**, pas l'état final.
6. **`UIContainer.Show()` ne joue aucun `UIAnimator`** ; les 170 `UIContainer` ont leurs progressors vides. Les transitions viennent de `OnEnable`.
7. **`PingPong` avec `Loops: 0` fait un aller-retour complet** : `Grid` revient à 1, il ne reste pas à 1,3.
8. **`Loops: -1` est infini**, `0`/`1` = une passe. Ne pas convertir `-1` en `0`.
9. **`Spring` sur `Fade` est souvent un no-op** : 86 des 113 canaux ont `1 → 1`.
10. **Les animations sont non scalées** (`Time.realtimeSinceStartup`) : un menu de pause avec `timeScale = 0` continue de bouger.
11. **Ne pas caster les entiers Doozy vers `DG.Tweening.Ease`** : les ordres diffèrent (`OutQuart = 15` côté Doozy).
12. **Un seul `Animator` avec contrôleur** (`WarningIcon`) et **un seul `PlayableDirector`** (`IntroDirector`) : les 369 autres `Animator` sont vides.
13. **`ResearchAnims` ne se déclenche jamais seul** (`OnStart = OnEnable = 0`) et `FadeOut` doit être joué en **reverse**.
14. **`TimelineControlledCommandPanel.TransitionIn.Fade` est un no-op** (`1 → 1` en Spring) ; seul le `Move` est visible.
15. **Les `_outroUIAnimators` sont des sorties** : ne pas les jouer à l'ouverture.

---

## 7. Approches qui n'ont pas fonctionné

| Approche | Ce qui a été tenté | Résultat | Remplacement |
|---|---|---|---|
| Sondes Frida UI | `FindObjectsOfType`, `GameObject.Find`, hook `SetActive` | `access violation` (`0x8`, `0xa`, `0x2a`), exports `il2cpp_method_is_static` / `get_pointer` absents | lecture des prefabs, scènes et flow graph |
| SmartSteamEmu | lancer le build sans vrai Steam | identité `lego37` au lieu de `ilego37`, registre détourné | vrai Steam, App ID `480`, relais `steam_api64.dll`, `-frontoverride` |
| Clavier synthétique | `SendInput`, `keybd_event`, macros | aucune touche reçue par le retail | pilotage à la souris uniquement |
| Lecture UnityPy massive | parcourir 95 555 `MonoBehaviour` | `access violation`, `exit=-1073741819` | cibler par type / container / `PathID` |
| Décompilation des `.shader` | compiler l'export pour obtenir le code | aplats `DummyShaderTextExporter` | DXBC + blobs + `m_ParsedForm` |
| `atlasRectOffset` | découper les atlas avec cet offset | bandes voisines | `m_RD.textureRect` |
| `m_IsActive` | déduire l'écran affiché | faux : les ViewModels pilotent l'état | lecture des VM + `UIContainer` |
| `m_CommonParameters` | reconstruire les cbuffers pixel | partiel/vide, annotations fausses | parameter blobs par étape |
| `m_NameIndices` | déduire les offsets | table triée sans sémantique | blobs + registres DXBC |
| `Doozy.UIManager.UIAnimator` | type supposé des transitions | type inexistant | `Doozy.Runtime.Reactor.Animators.UIAnimator` |
| `SG_UiBlur` comme flou | reproduire le flou avec le shader | ne floute pas | `BlurCustomPass` + compositeur |
| Cast Doozy → DOTween | `(DG.Tweening.Ease)15` | mauvaise courbe | table explicite |
| Sondes `CommandPanel` | récupérer le corps IL qui joue `FadeOut` | `Invalid instruction` / `Jump target not found` | câblage prouvé + lecture reverse limite |
| **Corps HLSL dans l'export** | recompiler les `.shader` tels quels | aplats ; le `Properties` est complet mais le corps est factice | **remplacer le corps en place** : le `Properties` d'origine est conservé, les matériaux gardent leurs valeurs et leurs mots-clés (fait le 06/11, voir `work/unity/SHADERS_FR.md`) |
| `TransformObjectToWorld` dans un shader Canvas | utiliser SpaceTransforms.hlsl (SRP) | `undeclared identifier 'UNITY_MATRIX_M'` | déclarer `unity_ObjectToWorld` / `unity_MatrixVP` et faire `mul(vp, mul(obj, pos))` |
| `float line` en HLSL | nommer une variable `line` | `unexpected token 'line'` (`line` = mot réservé geometry shader) | renommer (`scanline`) |
| `_Time` avec `Common.hlsl` seul | utiliser `_Time.y` | `undeclared identifier '_Time'` | déclarer `float4 _Time;` |

---

## 8. Limites connues

| # | Limite | Impact | Contournement | Pour débloquer |
|---:|---|---|---|---|
| 1 | Le code source réel des shaders du jeu est absent (`DummyShaderTextExporter`) | pas de source HLSL officielle | reconstruction depuis `m_ParsedForm`, matériaux, DXBC, blobs | désassembler d'autres variantes ou retrouver un build non strippé |
| 2 | `m_CommonParameters` manque pour les passes HDRP de `SG_UiBlur` / `SG_UiMinimap` | association nom ↔ offset **limite** | noms lus dans les instructions et l'ordre du graphe | parameter blob HDRP complet |
| 3 | ~~La texture `_Hologram_Noise` ... absente de tous les bundles~~ **résolu le 2026-11-06** : `scanline_distorted.png`, bundle `c072a1a9…` | — | — | voir [03 §3.1](03_sg_ui_hologram.md) |
| 4 | Le GUID de la RenderTexture `MinimapFogOfWar` (`23ac192175d0f694f99e50906ca3d24e`) n'est référencé par aucun asset sérialisé | assignation par code (confirmé) ; l'asset existe dans les bundles | recréer la RT (256×256, `MipMap: 1`, `sRGB: 0`, bilinéaire, clamp) et l'assigner | dump runtime de `FogOfWarManager` |
| 5 | `_SINEGLOWMASKTOGGLE_ON` compile un pixel identique à la base (`cea958d3`) | effet du masque inexpliqué | traiter le matériau comme additif simple | autre variante ou documentation Sprite Shaders Ultimate |
| 6 | Les en-têtes `.asm` n'annotent pas `_ClipRect` implicite (64 / 416) | offset à vérifier à la main | lire l'instruction `cb0[4]` / `cb0[26]` | étendre `_ui_shader_disasm.py` |
| 7 | ~~La formule exacte de `PlayMode.Spring` n'est pas décodée~~ **résolu le 2026-11-05** | formule exacte : `(sin((2.5·t³+0.2)·π·t)·(1-t)^2.2 + t)·(1.2·(1-t)+1)`, bornes 0→0 et 1→1 | désassemblage `0x180934510` (`powf` + `sinf`) | voir [11](11_animations_et_transitions.md) §13.5 |
| 8 | Le corps IL de `CommandPanel` qui joue `_fadeInTechAnimations` / `_fadeOutTechAnimations` n'est pas récupéré | sens de `FadeOut` limite | `PlayReverse()` pour sortir | autre découpage IL |
| 9 | ~~Trois `RenderTexture` de prévisualisation ne sont ni dans l'export ni dans le catalogue~~ **résolu le 01/11** | UnityPy a trouvé **deux** RT de prévisualisation + le FOW dans les bundles (noms, tailles, formats, GUID catalogue) | `CosmeticPreviewRenderTexture` 1440×1440 et `UnitPreviewRT` 1024×1024 ; voir [05_sg_ui_minimap.md](05_sg_ui_minimap.md) et fiche 14 | — |
| 10 | Les déclencheurs des dialogues `33`, `35`, `37`, `38`, `41`, `43`, `44`, `45`, `75` sont limite(s) | enchaînement non prouvé | suivre `UIPrefabTable` et les clés de suite | désassembler les handlers |
| 11 | ~~L'usage effectif de `89` par `HandleShowPurchaseErrorDialog` / `HandleShowServerErrorDialog` est limite~~ **résolu le 01/11** | désassemblage des deux méthodes : `GetTitle(PurchaseError = 0)` / `GetTitle(ServerError = 1)` puis `ShowSimpleDialog` → `_simpleDialog` id `89` | — | — |
| 12 | La scène cockpit `b0e7222a4cba37e4db5597f48c5ec133` est introuvable | les canvas `World*` retombent sur `UIMenuCanvas` | utiliser `UIMenuCanvas` | aucun besoin pour les menus |
| 13 | Le statut réel de `PlayMainScreen` reste incertain | écran hérité | utiliser `MainMenu` | preuve d'un chargement runtime |

**Règle** : une limite listée ici ne doit pas être transformée en affirmation dans une fiche. Si une session ultérieure la résout, déplacer la ligne dans le journal des corrections (§2) et mettre à jour la fiche concernée.

---

## 9. Checklist anti-régression

Avant de publier une fiche ou un portage :

1. **Source** : la valeur vient-elle d'un asset, d'un DXBC ou d'un dump IL ? Sinon, la marquer **Limite**.
2. **Blend** : lue dans `m_ParsedForm`, pas dans le YAML du matériau.
3. **Layout** : lu dans le parameter blob de la **bonne** variante et de la **bonne** étape.
4. **Texture** : le slot `tN` est-il celui de cette variante ?
5. **Ease** : la valeur numérique Doozy est-elle convertie par table, pas par cast ?
6. **Animation** : `FromValue`/`ToValue` sont-ils utilisés à la place des champs d'auteur ?
7. **Canvas** : le `ZTest`, le stencil et les canaux de vertex viennent-ils du canvas ?
8. **GUID** : export ou catalogue ? Le préciser.
9. **Référence** : le matériau est-il réellement référencé, ou juste présent dans le bundle ?
10. **Limite** : si un point reste inconnu, le dire dans §8 au lieu de l'inventer.

---

## 10. Index des outils

| Outil | Répond à | Piège associé |
|---|---|---|
| `_ui_shader_inventory.py` | quels shaders, propriétés, mots-clés, passes | l'export `.shader` est factice |
| `_ui_shader_disasm.py` | passe → blob → DXBC → `.asm` annoté | taille exacte du DXBC ; `_ClipRect` implicite |
| `_ui_ssu_param_blobs.py` | layouts SSU par variante | offsets variables ; ne pas lire `m_CommonParameters` |
| `_ui_material_values.py` | valeurs compactes par famille | un seul layout par shader ; ne pas clamper le HDR |
| `_ui_visual_inventory.json` | sprites, matériaux, textures, RT référencés | références YAML ≠ instances |
| `_ui_animation_inventory.py` | `UIAnimator`, canaux, réglages | `UIAnimator` ≠ `UIContainer` ; namespace |
| `asm_tool` | IL de `DoozyRuntime.dll` / `RGame.dll` | certains corps sont illisibles (`cpp2il`) |

Régénération complète :

```powershell
cd 'E:\Battle Aces (Beta)\work\serveur\analysis'
python -u _ui_shader_inventory.py
python -u _ui_shader_disasm.py
python -u _ui_ssu_param_blobs.py --index --annotate
python -u _ui_material_values.py
python -u _ui_animation_inventory.py
```

---

## Liens

- Vue d'ensemble et état des fiches : [README.md](README.md)
- Chaîne de rendu : [01_pipeline_et_compositing.md](01_pipeline_et_compositing.md)
- Pièges retail (Frida, Steam, localisation, GUID) : [`../09_echecs_et_pieges.md`](../09_echecs_et_pieges.md)
- Outils d'analyse UI : [`../10_outils.md`](../10_outils.md)
- État des vérifications : [`../11_etat_et_verifications.md`](../11_etat_et_verifications.md)
