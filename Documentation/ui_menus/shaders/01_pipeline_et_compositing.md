# 01 — Pipeline et compositing du rendu UI

**Rôle** : savoir où et quand les menus sont dessinés, pour placer correctement un shader de remplacement.

**Sources** : `RGameManagers.unity`, `HDRP.asset`, `Documentation/HDRP/06_hdrp_et_rendu.md`, `_ui_shaders_meta.json`.

---

## 1. Chaîne complète

```
Main Camera (scène)
  ├─ rend la scène 3D (HDRP Medium, TAA)
  ├─ CustomPassVolume priorité 1, injectionPoint 3
  │    0 ProgressBarCustomPass   (Health)
  │    1 ProgressBarCustomPass   (Spawn Worker)
  │    2 ProgressBarCustomPass   (Activation)
  │    3 ProgressBarCustomPass   (Tech)
  │    4 SceneCameraCopy         (copie la couleur vers l'UI Camera)
  │    5 BlurCustomPass          (_radius 16, _sampleCount 25)
  │
  └─ UI Camera (perspective, fileID 12)
       ├─ rend UiLayerMask uniquement
       ├─ script de compositing 1511740246
       │    Priority 0, CameraCompositingMode 0, EnableBloom 0
       │    TargetCameraType 3 → Main Camera (fileID 47)
       └─ composite le résultat UI sur la couleur caméra
```

La `UI Camera` **ne rend pas la scène** : elle rend les canvas UI et les compose au-dessus de l'image de la caméra cible. C'est pour cela qu'un shader UI peut échantillonner la couleur caméra (`t1` dans `SG_UiBlur`) sans avoir de `CameraColor` explicite dans le matériau.

### 1.1 Paramètres prouvés de la `UI Camera`

| Élément | Valeur |
|---|---|
| Projection | perspective (`orthographic: 0`) |
| `clearColorMode` | `0` (Skybox ? en pratique couleur de fond HDR) |
| `backgroundColorHDR` | `(0.025, 0.07, 0.19, 0)` |
| `clearDepth` | `1` |
| `antialiasing` | `0` |
| `SMAAQuality` | `2` |
| `stopNaNs` | `1` |
| Compositing | `UiLayerMask`, priorité `0`, mode `0`, bloom désactivé, cible `Main Camera` |

### 1.2 Le flou réel

`BlurCustomPass` est un `CustomPass` du jeu (assembly `RGame`, absent de HDRP 17.6). Il est injecté **après** `SceneCameraCopy`, avec `_radius: 16` et `_sampleCount: 25`. C'est lui qui produit le fond flou des menus.

`SG_UiBlur` intervient **après** : il relit la couleur déjà copiée/floutée et la multiplie par `_MainTex`. Voir [02_sg_ui_blur.md](02_sg_ui_blur.md).

> **Conséquence pour une reconstruction** : si vous n'implémentez pas `BlurCustomPass`, aucun shader UI ne produira de flou. Il faut soit un blit gaussien séparable (16 px, 25 taps), soit un flou approximé dans le compositeur.

---

## 2. Canvas

Tous les canvas sont enfants de `MainCanvas`. `UIMenuCanvas` est le seul en **World Space** ; les autres sont en `ScreenSpaceCamera` (sauf `UIVideoPlayerCanvas` en overlay).

| Canvas | Rendu | PixelPerfect | SortingOrder | Rôle |
|---|---|---:|---:|---|
| `UIMenuCanvas` | `2` WorldSpace | 1 | 0 | menus, repli des canvas `World*` |
| `UIPopupCanvas` | `1` ScreenSpaceCamera | 1 | 100 | dialogues simples, spinner |
| `UIDialogCanvasLayer` | `1` ScreenSpaceCamera | 1 | 25 | dialogues |
| `UINotificationCanvas` | `1` ScreenSpaceCamera | 1 | 25 | notifications |
| `UIGameCanvas` | `1` ScreenSpaceCamera | 1 | 0 | HUD en jeu |
| `UIOverlayCanvas` | `1` ScreenSpaceCamera | 1 | 1000 | overlay |
| `UIPostGameCanvas` | `1` ScreenSpaceCamera | 0 | 0 | post-partie |
| `UIGameScreenInputCanvas` | `1` ScreenSpaceCamera | 1 | 0 | entrées |
| `UIVideoPlayerCanvas` | `0` Overlay | 1 | 999 | vidéo |
| `UIDebugCanvas` | `1` ScreenSpaceCamera | 1 | 1000 | debug |

### 2.1 `UIMenuCanvas`

| Propriété | Valeur |
|---|---|
| `RectTransform` | `2086,9565 × 1173,913` |
| `m_LocalScale` | `0,07319689` |
| `m_LocalPosition` | `(0, 0, 100)` |
| `m_Pivot` | `(0,5, 0,5)` |
| `m_RenderMode` | `2` (World Space) |
| `m_Camera` | `UI Camera` |
| `m_PlaneDistance` | `100` |
| `m_PixelPerfect` | `1` |
| `m_SortingLayerID` | `-1836496699` |
| `m_AdditionalShaderChannelsFlag` | `25` |
| `CanvasScaler` | `ScaleWithScreenSize`, `1920 × 1080`, match `0,5` |
| `GraphicRaycaster` | présent |

`25` = `TexCoord1` (1) + `Normal` (8) + `Tangent` (16) dans `AdditionalCanvasShaderChannels`. Ces canaux supplémentaires sont nécessaires aux shaders Canvas HDRP, qui réaffectent les interpolateurs : `v2.xyzw` porte la couleur du vertex (`Graphic.color` × `CanvasRenderer`), `v4.xyzw` la couleur additionnelle et `v5.xz` la position monde. Les shaders UI lisent `v1.xy` (UV0), `v2` (couleur) ; `SG_UI_Portrait` lit aussi `v4`, `SG_UIHologram` lit `v5.xz`.

### 2.2 Conséquence sur les UV

Les shaders Canvas HDRP reçoivent :

| Registre | Contenu |
|---|---|
| `v1.xy` | UV0 du `Graphic` (sprite ou texte) |
| `v2.xyzw` | couleur du vertex (`Graphic.color` × couleur du `CanvasRenderer`) |
| `v4.xyzw` | couleur additionnelle / masque |
| `v5.xz` | position monde (utilisée par l'hologramme pour stabiliser le bruit) |

Les UV ne sont **pas** les UV écran ; `SG_UiBlur` utilise `SV_Position` pour reconstruire l'UV écran.

---

## 3. États de rendu des shaders UI

### 3.1 Canvas Shader Graph (`SG_UI_Portrait`, `SG_UIHologram`)

| État | Valeur |
|---|---|
| Passe | une seule, `Default` |
| `ZWrite` | `0` |
| `ZTest` | `[unity_GUIZTestMode]` |
| `Cull` | `Off` |
| Blend | `SrcAlpha` / `OneMinusSrcAlpha` (source 5, destination 10) |
| Stencil | exposé par propriétés (`_Stencil`, `_StencilOp`, `_StencilComp`, `_ColorMask`) mais non activé dans l'état sérialisé de la passe |

### 3.2 Unlit HDRP (`SG_UiBlur`, `SG_UiMinimap`)

| État | Valeur |
|---|---|
| Passes | `ShadowCaster`, `META`, `MotionVectors`, `DepthForwardOnly`, `ForwardOnly` |
| Passe utile UI | `ForwardOnly` (index 4) |
| `ZWrite` | `_ZWrite` (matériau : `0`) |
| `ZTest` | `_ZTestDepthEqualForOpaque` (matériau : `4`, `LEqual`) |
| Blend | `_SrcBlend` / `_DstBlend` (matériau : `1` / `10` pour `UI_CustomBlur` et `UI_MinimapFOW`) |

`UI_CustomBlur` et `UI_MinimapFOW` sont en `_SrcBlend: 1`, `_DstBlend: 10` (`One` / `OneMinusSrcAlpha`), avec `renderQueue: 3000`. Pour `UI_CustomBlur`, le pixel shader écrit un alpha de sortie de `1` hors écran, donc le blend se comporte comme un remplacement ; ne pas en déduire que `_DstBlend: 0` est l'état retail.

### 3.3 `UI/Glow`

| État | Valeur |
|---|---|
| Passe | `Default` |
| `ZWrite` | `0` |
| `ZTest` | `[unity_GUIZTestMode]` |
| Blend couleur | `SrcAlpha` / `OneMinusSrcAlpha` (source 5, destination 10) |
| Blend alpha | `SrcAlpha` / `OneMinusSrcAlpha` (source 5, destination 10), `rtSeparateBlend: false` |

### 3.4 SSU

| Shader | `ZTest` | Blend |
|---|---|---|
| `GUI SSU` | `[unity_GUIZTestMode]` | `SrcAlpha` / `OneMinusSrcAlpha` |
| `Additive SSU` | `LEqual` (4) | `SrcAlpha` / `One` |

---

## 4. Ordre de dessin dans un écran

Un écran de menu typique superpose, de l'arrière vers l'avant :

1. **Fond** : `Image` avec `SG_UiBlur` (`UI_CustomBlur`) ou un sprite opaque.
2. **Décors et cadres** : `Image` avec `GUI SSU` (`UI_AddColor_*`).
3. **Portraits** : `RawImage`/`Image` avec `SG_UI_Portrait` (49 matériaux).
4. **Hologrammes** : `Image` avec `SG_UIHologram`.
5. **Halos** : `Image` avec `UI/Glow`.
6. **Textes** : `TextMeshProUGUI` avec `Tomorrow-* SDF`.
7. **Popups et dialogues** : canvas séparés, `SortingOrder` 25 à 100.

Les `CanvasGroup` ne changent pas l'ordre, seulement l'alpha et l'interactivité. Les transitions sont portées par `Doozy.Runtime.Reactor.Animators.UIAnimator` (voir [11](11_animations_et_transitions.md)).

---

## 5. Ce qui manque dans une reconstruction Unity 6

| Élément retail | État dans HDRP 17.6 | Solution |
|---|---|---|
| `BlurCustomPass` | absent de HDRP, présent dans `RGame` | réimplémenter un `CustomPass` gaussien |
| `SceneCameraCopy` | absent | `FullScreenCustomPass` ou `Camera.Render` vers une RT |
| `ProgressBarCustomPass` | absent | uniquement utile en jeu |
| `FogOfWarOverlayPass` | absent | custom post-process ou shader de minimap |
| `SG_UiBlur` | shader factice | reconstruire depuis [02](02_sg_ui_blur.md) |
| `SG_UI_Portrait` | shader factice | reconstruire depuis [04](04_sg_ui_portrait.md) |
| SSU | shader factice | reconstruire depuis [06](06_ssu_sprite_shaders.md) |

Le reste (Canvas, RectTransform, Image, RawImage, TMP, CanvasGroup) est standard et se recrée à l'identique.

---

## 6. Vérifications rapides

- Un menu doit être **World Space** sur `UIMenuCanvas` (échelle ≈ 0,0732, Z = 100), pas en overlay.
- Si le fond est noir au lieu de flouté, c'est que la copie caméra ou le blit manque, pas que `SG_UiBlur` est mal réglé.
- Si les portraits sont inversés verticalement, vérifier l'origine des UV et le `_UVDefault_*` du matériau.
- Si un texte est net mais sans halo, vérifier le matériau `Tomorrow-* SDF Material Glow` et `_GlowColor`.
- Si les halos sont trop faibles, vérifier d'abord `_GlowColor` (il doit être en HDR, > 1) et l'alpha de la texture. Le blend réel de `UI/Glow` est `SrcAlpha/OneMinusSrcAlpha`, donc le terme additif est lui-même multiplié par l'alpha. Un blend `One/OneMinusSrcAlpha` donnerait un halo plus fort, mais ne correspond pas au retail.

Voir [12_pieges_et_limites.md](12_pieges_et_limites.md) pour les erreurs déjà rencontrées.
