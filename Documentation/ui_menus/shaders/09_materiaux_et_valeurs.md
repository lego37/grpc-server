# 09 — Matériaux et valeurs exactes

**But** : retrouver en un seul endroit le matériau retail, son shader, son adresse, son GUID, son nombre d'utilisations et les valeurs exactes de ses propriétés. Cette fiche est l'**index de données** de la campagne : les fiches [02](02_sg_ui_blur.md) à [08](08_tmp_sdf.md) expliquent les algorithmes, celle-ci donne les chiffres à recopier dans un matériau Unity.

**Périmètre** : build `37822`, Unity `2022.3.40f1`, HDRP `17.6.0`, bundles Addressables `2fa2b6e70fed51f3d26c422052c7443a.bundle` et `c072a1a956f8f9f33c43dc30422eafb5.bundle`, export `ripped_2026_2_0_0`. Les valeurs viennent de `m_SavedProperties` ; les noms de propriétés lus par le GPU viennent des constant buffers compilés (fiches 02–08).

**Sources** :

| Fichier | Contenu | Fiabilité |
|---|---|---|
| `serveur/analysis/_ui_material_values.json` | 124 matériaux, valeurs sérialisées, textures, mots-clés | **prouvé** |
| `serveur/analysis/_ui_shaders_meta.json` | 130 objets `Material`, `path_id`, shader, propriétés brutes | **prouvé** |
| `serveur/analysis/_ui_visual_inventory.json` | 31 matériaux référencés par les 131 prefabs, GUID export, adresse catalogue | **prouvé** |
| `serveur/analysis/_ui_ssu_param_blobs.json` | layout des constant buffers SSU par variante | **prouvé** |
| `serveur/analysis/_ui_shader_asm_annotated/` | désassemblage des shaders | **prouvé** |
| `unity/ripped_2026_2_0_0/ExportedProject/Assets/*.mat` | YAML source des matériaux | **prouvé** |

**Validation** : les 124 matériaux sont couverts ; les 31 matériaux référencés par les prefabs sont tous résolus sauf une référence nulle ; les valeurs SSU sont ventilées par module actif, pas par module sérialisé.

---

## 1. Périmètre : 124 assets, 130 objets

`_ui_material_values.json` retient **124 matériaux** répartis dans **8 familles**. `_ui_shaders_meta.json` contient **130 objets `Material`** : les 6 objets en plus ne sont pas des assets de la campagne.

| Famille | Bundle | Assets | Fichiers `.mat` | Référencés par les prefabs |
|---|---|---:|---:|---:|
| `Shader Graphs/SG_UiBlur` | `c072…` | 1 | 1 | 1 |
| `Shader Graphs/SG_UIHologram` | `c072…` | 1 | 1 | 1 |
| `Shader Graphs/SG_UI_Portrait` | `c072…` | 49 | 49 | 2 |
| `Shader Graphs/SG_UiMinimap` | `c072…` | 1 | 1 | 1 |
| `UI/Glow` | `2fa2…` | 1 | 1 | 1 |
| `Sprite Shaders Ultimate/GUI SSU` | `2fa2…` | 26 | 26 | 23 |
| `Sprite Shaders Ultimate/Additive SSU` | `2fa2…` | 2 | 2 | 1 |
| `TextMeshPro/Distance Field` | `2fa2…` | 43 noms logiques | **81** | 10 noms `Tomorrow-*` très utilisés |
| **Total** | | **124** | **162** | **31 entrées** |

Les 6 objets écartés :

| Objet | Raison |
|---|---|
| `SG_UiBlur`, `SG_UIHologram`, `SG_UiMinimap`, `SG_UI_Portrait` | matériaux par défaut créés par Unity (`fileID -1`), avec très peu de propriétés ; jamais référencés par un prefab |
| 1 matériau `TextMeshPro/Mobile/Distance Field` | fallback TMP, hors famille `Distance Field` |
| 1 matériau `Sprite Shaders Ultimate/Additive GUI SSU` | autre shader SSU, hors des deux familles utilisées par l'UI |

**TMP** : 43 noms logiques donnent 81 fichiers parce que l'export contient des variantes `_0`, `_1`, `_2`. La famille réelle des prefabs est `Tomorrow-* SDF_0` (voir [08 § 7](08_tmp_sdf.md#7-matériaux-retail)).

**Attention** : les colonnes « référencés » comptent les **références YAML** dans les 131 prefabs de `UIPrefabTable`, pas les draw calls. Un matériau peut être chargé par code ou par adresse sans apparaître dans un prefab. L'absence de référence est un indice, pas une preuve de mort.

---

## 2. Les 31 matériaux référencés par les prefabs UI

`refs` = nombre d'occurrences dans les YAML ; `prefabs` = nombre de prefabs distincts. Toutes les adresses catalogue sont sous `Assets/RGame/Content/UI/Materials/` sauf indication contraire ; `—` signifie qu'aucune adresse catalogue n'a été retrouvée dans les bundles scannés.

| Matériau | Shader | refs | prefabs | GUID export | Adresse catalogue |
|---|---|---:|---:|---|---|
| `UI_CustomBlur.mat` | `SG_UiBlur` | 464 | 67 | `8860e1f6b0e3ed242985e2102ac6cbc0` | `UI_CustomBlur.mat` |
| `UIHologram.mat` | `SG_UIHologram` | 317 | 36 | `1e4ffe4bca12b134299fbaf98548d93f` | — |
| `UI_AddColor_MenuButtonsBorder.mat` | `GUI SSU` | 155 | 3 | `37443e7e8d40e9c48b01ab6d3d4efb61` | `UI_AddColor_MenuButtonsBorder.mat` |
| `Portrait_001_Default.mat` | `SG_UI_Portrait` | 77 | 8 | `1c719a87b120bac44aaaa88f28186489` | `Portrait_001_Default` (nom d'adresse, pas un chemin) |
| `UI_AddColor_ButtonCorners.mat` | `GUI SSU` | 56 | 2 | `4fb9e80214be45f46a81dee4a1667b3a` | `UI_AddColor_ButtonCorners.mat` |
| `UI_AddColor_White.mat` | `GUI SSU` | 55 | 12 | `aab7c85ea04865649a46181a8db5b134` | `UI_AddColor_White.mat` |
| `Banner_Ghosts_01.mat` | `SG_UI_Portrait` | 48 | 9 | `5d540a58bd733844fa7ae94becc367eb` | — |
| `UI_AddColor_UIGrid.mat` | `GUI SSU` | 36 | 18 | `c8a7991a9afcade46ba062bfe33d8bf4` | `UI_AddColor_UIGrid.mat` |
| `UI_AddColor_MenuButtonsBg.mat` | `GUI SSU` | 31 | 3 | `0221de2a8104c7f40a2d6790c6a9ec21` | `UI_AddColor_MenuButtonsBg.mat` |
| `UI_AddColor_UnlockUnitPostGame_Bright.mat` | `GUI SSU` | 24 | 3 | `7cd85265215c76e4985afe5023888170` | `UI_AddColor_UnlockUnitPostGame_Bright.mat` |
| `UI_AddColor_UnlockIconReward.mat` | `GUI SSU` | 11 | 5 | `c144d19eb8f013b42b69b7a9cb7755d7` | `UI_AddColor_UnlockIconReward.mat` |
| `UI_AddColor_UnlockUnitPostGame.mat` | `GUI SSU` | 9 | 8 | `d7ca7ff62325e29449d747d367e7cb24` | `UI_AddColor_UnlockUnitPostGame.mat` |
| `UI_AddColor_WhitePlayButton.mat` | `GUI SSU` | 7 | 2 | `ae9d689a55f81674386f844406fe0246` | `UI_AddColor_WhitePlayButton.mat` |
| `UI_AddColor_LeagueIconStarburst.mat` | `Additive SSU` | 6 | 3 | `abc0bdeb557ac4d4ab0e7d12b115e6a4` | `UI_AddColor_LeagueIconStarburst.mat` |
| `UI_AddColor_UnlockCosmeticPostGame.mat` | `GUI SSU` | 6 | 1 | `435ca01bb6733d4419a2cb6774eee136` | `UI_AddColor_UnlockCosmeticPostGame.mat` |
| `UI_AddColor_PlayButtonStatic.mat` | `GUI SSU` | 4 | 1 | `cd3a4cca06e80084abbc108b674c8871` | `UI_AddColor_PlayButtonStatic.mat` |
| `UI_AddColor_ProgressBarGlow.mat` | `GUI SSU` | 4 | 3 | `4214176afd786b140b912c48b61a0b56` | `UI_AddColor_ProgressBarGlow.mat` |
| `UI_Glow_Menus.mat` | `UI/Glow` | 4 | 1 | `f3cdfbdd13a1f5943961d1fcfe57fc62` | `UI_Glow_Menus.mat` |
| `UI_AddColor_UnlockCosmeticShine.mat` | `GUI SSU` | 3 | 1 | `135705875dac84e4b91ada68516e2e88` | `UI_AddColor_UnlockCosmeticShine.mat` |
| `UI_AddColor_UnlockIconShine.mat` | `GUI SSU` | 3 | 2 | `aaf069241fee2df41823444b1fe8e80e` | `UI_AddColor_UnlockIconShine.mat` |
| `UI_AddColor_BackgroundWhite.mat` | `GUI SSU` | 2 | 1 | `5c28b74fc2d82d744bb0b5c06266039c` | `UI_AddColor_BackgroundWhite.mat` |
| `UI_AddColor_PlayButtonPulse.mat` | `GUI SSU` | 2 | 1 | `67f4be7b5bcdecc4d9ed48fc50f19c35` | `UI_AddColor_PlayButtonPulse.mat` |
| `UI_AddColor_UnlockEmotePostGame.mat` | `GUI SSU` | 2 | 1 | `2714263b2fda44443aa819ad1c71bc85` | `UI_AddColor_UnlockEmotePostGame.mat` |
| `UI_AddColor_BlueTeam.mat` | `GUI SSU` | 1 | 1 | `7517e82c7965415478f5ed9af0f2eb1b` | `UI_AddColor_BlueTeam.mat` |
| `UI_AddColor_GreenTeam.mat` | `GUI SSU` | 1 | 1 | `c19faee7c8db985478b5146385e40d83` | `UI_AddColor_GreenTeam.mat` |
| `UI_AddColor_LeagueIcon.mat` | `GUI SSU` | 1 | 1 | `b0a7d3d1932006144a2d2734867224eb` | `UI_AddColor_LeagueIcon.mat` |
| `UI_AddColor_MenuPortraitBorder.mat` | `GUI SSU` | 1 | 1 | `e01e16ecbd31fe745b84b8f24c24fe06` | `UI_AddColor_MenuPortraitBorder.mat` |
| `UI_AddColor_OrangeTeam.mat` | `GUI SSU` | 1 | 1 | `0903a53a1f866b44f96437279f1cae13` | `UI_AddColor_OrangeTeam.mat` |
| `UI_AddColor_RedTeam.mat` | `GUI SSU` | 1 | 1 | `74ec2bfc7b073964b90776f86a4553b0` | `UI_AddColor_RedTeam.mat` |
| `UI_MinimapFOW.mat` | `SG_UiMinimap` | 1 | 1 | `b2b2c245e6eabb949a8b4bf2a7304c98` | `UI_MinimapFOW.mat` |
| *(référence nulle)* | — | 1 | 1 | `0000000000000000f000000000000000` | — |

La dernière ligne est une **référence manquante** dans `UIInGameContent.prefab` : `m_Shader`/`m_Material` pointe sur le GUID nul `0000…f000…`. Ce n'est pas un matériau. Elle doit être traitée comme un cas d'erreur à la reconstruction, pas comme un matériau invisible à recréer.

**GUID** : ceux du tableau sont les GUID **export** (fichier `.mat.meta`). Les GUID **catalogue** des assets Addressables sont différents ; pour `UI_Glow_Menus`, par exemple, l'export donne `f3cdfbdd…` et le catalogue `0a2e5d77bc662794b82a96b2c8f9acba`. Comparer les adresses par nom/chemin, pas par GUID inter-fichiers.

---

## 3. Matériaux non-SSU

### 3.1 `SG_UiBlur` — `UI_CustomBlur.mat`

Voir [02](02_sg_ui_blur.md) pour l'algorithme. Valeurs du seul matériau :

| Propriété | Valeur | Rôle |
|---|---|---|
| `_Color` | `(1, 1, 1, 1)` | teinte |
| `_UV_Offset` | `(1, 1, 0, 0)` | **non référencé par les chunks compilés** ; ne pas l'utiliser pour déduire un décalage |
| `_SrcBlend` / `_DstBlend` | `1` / `10` | `One` / `OneMinusSrcAlpha` |
| `_AlphaSrcBlend` / `_AlphaDstBlend` | `1` / `10` | idem pour l'alpha |
| `_ZWrite` / `_ZTestDepthEqualForOpaque` | `0` / `4` | `LEqual` |
| `_CullMode` | `2` | `Back` |
| `_RenderQueueType` | `4` | transparent |
| `_TransparentDepthPostpassEnable` | `1` | propriété HDRP résiduelle ; aucune passe `TransparentDepthPostpass` dans le sous-shader 0 |
| `render_queue` | `3000` | Transparent |
| mot-clé | `_SURFACE_TYPE_TRANSPARENT` | — |

Le matériau est référencé **464 fois dans 67 prefabs** : c'est le matériau de fond le plus utilisé des menus. Il ne floute pas lui-même ; le flou vient de `BlurCustomPass` (fiche 01).

### 3.2 `SG_UIHologram` — `UIHologram.mat`

Voir [03](03_sg_ui_hologram.md). Valeurs :

| Propriété | Valeur |
|---|---|
| `_Color` | `(1, 1, 1, 0.8)` |
| `_Emission` | `4.66` |
| `_NoiseStrength` | `0.37` |
| `_HologramNoiseUV` | `(3, 3, 0, 0)` |
| `_HologramNoisePanner` | `(0, 0.02, 0, 0)` |
| `_SrcBlend` / `_DstBlend` | `1` / `1` (`One` / `One`) |
| `_ZWrite` / `_ZTestTransparent` | `0` / `4` |
| `render_queue` | `3000` |

`_Hologram_Noise` est une dépendance externe (`path_id 3391648567594732240`, `file_id 4`) absente de **tous** les bundles (scan brut des deux builds) ; son nom d'asset est inconnu. En reconstruction, utiliser un bruit 2D tilable ; le matériau ne sérialise pas la texture.

Référencé **317 fois dans 36 prefabs**.

### 3.3 `SG_UiMinimap` — `UI_MinimapFOW.mat`

Voir [05](05_sg_ui_minimap.md). Valeurs :

| Propriété | Valeur |
|---|---|
| `_Color` | `(1, 1, 1, 1)` |
| `_UV_Tile_Offset` | `(1, 1, 0, 0)` |
| `_MipBlur` | `1` |
| `_SrcBlend` / `_DstBlend` | `1` / `10` |
| `_ZWrite` / `_ZTestTransparent` | `0` / `4` |
| `_EnableFogOnTransparent` | `1` |
| `_EnableBlendModePreserveSpecularLighting` | `1` |
| `render_queue` | `3000` |
| mots-clés | `_ENABLE_FOG_ON_TRANSPARENT`, `_SURFACE_TYPE_TRANSPARENT` |

`_FOWImage` est nul dans le matériau : la RenderTexture `MinimapFogOfWar` est assignée par code. Un seul prefab l'utilise (`UIInGameContent`).

### 3.4 `UI/Glow` — `UI_Glow_Menus.mat`

Voir [07](07_ui_glow.md) pour la formule et les 4 variantes. Seule valeur non triviale :

| Propriété | Valeur |
|---|---|
| `_GlowColor` | `(2.3392336, 2.6832972, 2.828427, 1)` |
| `_Color` | `(1, 1, 1, 1)` |
| `_MainTex` | vide (`white`) |
| `_UseUIAlphaClip` | `0` |
| `_StencilComp` / `_StencilOp` | `8` / `0` |
| `_StencilWriteMask` / `_ColorMask` | `6` / `15` |

Les propriétés HDRP (`_SrcBlend: 1`, `_DstBlend: 0`, `_ZWrite: 1`, `_CullMode: 2`, `_BaseColor`, etc.) présentes dans le YAML sont des **résidus non déclarés** par `UI/Glow`. Ne pas les utiliser : le blend réel est `SrcAlpha` / `OneMinusSrcAlpha` (5/10) et `_GlowColor.a` n'est jamais lu.

Le matériau est utilisé par **4 `Image` de `LoadingScreen.prefab`** uniquement.

### 3.5 `SG_UI_Portrait` — 49 matériaux

Voir [04](04_sg_ui_portrait.md) pour l'algorithme. La famille contient **48 portraits** (12 personnages × 4 émotions) et **1 bannière** (`Banner_Ghosts_01`).

#### Valeurs partagées

La plupart des 49 matériaux sont identiques. Les valeurs les plus fréquentes :

| Propriété | Valeur la plus fréquente | Occurrences |
|---|---|---:|
| `_Zoom` | `1` | 49/49 |
| `_Parallex_Movement` | `0` | 49/49 |
| `_Effect_Noise_Speed` | `0.01` | 49/49 |
| `_Effect_Opacity` | `1` | 49/49 |
| `_Opacity_Mask_Intensity` | `1` | 49/49 |
| `_BGFX_Opacity` | `1` | 49/49 |
| `_BackgroundMult` | `(1, 1, 1, 0)` | 49/49 |
| `_AceMult` | `(1, 1, 1, 0)` | 49/49 |
| `_EffectMult` | `(1, 1, 1, 0)` | 49/49 |
| `_Background_Effects_Distance` | `0.5` | 21/49 |
| `_Background_Tint` | `(1, 1, 1, 0)` | 38/49 |
| `_CA_Center_Offset` | `(0.5, 0.5, 0, 0)` | 40/49 |
| `_CA_Strength` | `0` | 41/49 |
| `_CA_Thickness` | `0` | 40/49 |
| `_Distortion` | `0` | 48/49 |
| `_Distortion_FX_Only` | `0` | 40/49 |
| `_Effect_Noise` | `0` | 44/49 |
| `_Effect_Pulse` | `0` | 22/49 |
| `_Effect_Tint` | `(1, 1, 1, 0)` | 48/49 |
| `_Glitch` | `0` | 45/49 |
| `_Scanline_Intensity` | `0` | 36/49 |
| `_UVDefault_Ace` | `(0.82, 0.82, 0.09, 0.18)` | 17/49 |
| `_UVDefault_BG` | `(0.82, 0.82, 0.09, 0.18)` | 29/49 |

Les textures des portraits sont **1024 × 1024** pour `_Ace`, `_Background` et `_Effect_Layer` ; **256 × 256** pour `_ScreenDistortion` (`UV_distort_sub2`) et `_GlitchDistortion` (`UV_glitch_sub`). La bannière utilise trois textures **2048 × 512** (`Banner_Ghosts_01_BG/BX/FX`).

Chaque personnage partage le même `_Background` entre ses quatre émotions ; `_Ace` et `_Effect_Layer` changent par émotion. Exemple `Portrait_001` : `Portrait_GenericMale04_Default_BG` pour les quatre, `Portrait_GenericMale04_{Default,Happy,Mad,Special}_{FG,FX}` pour les autres.

#### Exceptions par personnage

Chaque ligne ne liste que les propriétés **différentes** de la valeur la plus fréquente. `D`/`H`/`M`/`S` = Default/Happy/Mad/Special.

| Personnage | Émotion | Propriétés différentes |
|---|---|---|
| `001` | D, H, M, S | `_Effect_Pulse = 0.125` pour les quatre |
| `001` | H | + `_Background_Tint = (1, 0.635353, 0, 0.721569)` |
| `001` | M | + `_Background_Tint = (1, 0.022481, 0, 0.529412)` |
| `006` | D, H, M, S | `_Background_Effects_Distance = 0.456` ; `_Effect_Pulse = 0.088` ; `_UVDefault_Ace = _UVDefault_BG = (0.8, 0.8, 0.1, 0.18)` |
| `006` | M | + `_Background_Tint = (1, 0.073755, 0.066038, 1)` |
| `007` | D, H, M, S | `_Scanline_Intensity = 0.047` ; `_UVDefault_Ace = _UVDefault_BG = (0.8, 0.8, 0.1, 0.18)` |
| `009` | D, H, M, S | `_Background_Effects_Distance = 0.981` ; `_Effect_Pulse = 0.125` ; `_UVDefault_Ace = _UVDefault_BG = (0.82, 0.82, 0.04, 0.18)` |
| `012` | D, H, M, S | `_Effect_Pulse = 0.319` |
| `012` | M | + `_Background_Tint = (1, 0.037534, 0, 1)` |
| `013` | D, H, M | aucune (tout est à la valeur fréquente) |
| `013` | M | `_Background_Tint = (1, 0.103773, 0.282258, 1)` |
| `014` | D, H, M, S | `_Background_Effects_Distance = 0.831` ; `_Distortion_FX_Only = 1` ; `_UVDefault_Ace = (0.82, 0.82, 0.09, 0.13)` |
| `014` | H | + `_Background_Tint = (1, 0.507121, 0, 0.709804)` |
| `014` | S | + `_Background_Tint = (0.727213, 1, 0, 0.909804)` |
| `016` | D, H, S | `_CA_Center_Offset = (0.5, 0.56, 0, 0)` ; `_CA_Strength = 7.29` ; `_CA_Thickness = 1.14` ; `_Effect_Pulse = 0.701` |
| `016` | H | + `_Background_Tint = (0, 0.666667, 0.277415, 0.454902)` ; `_UVDefault_Ace = (0.82, 0.82, 0.09, 0.12)` |
| `016` | M | `_CA_Center_Offset = (0.5, 0.56, 0, 0)` ; `_Background_Tint = (0, 0.666667, 0.277415, 0)` ; `_UVDefault_Ace = (0.82, 0.82, 0.09, 0.12)` — **pas** de force/épaisseur/pulse |
| `016` | S | `_CA_Center_Offset = (0.5, 0.56, 0, 0)` ; `_CA_Thickness = 1.14` ; `_Effect_Pulse = 0.701` ; `_UVDefault_Ace = (0.82, 0.82, 0.09, 0.12)` |
| `020` | D | `_Background_Effects_Distance = 0.304` ; `_CA_Center_Offset = (0.45, 0.55, 0, 0)` ; `_CA_Strength = 0.56` ; `_CA_Thickness = 1.92` ; `_Effect_Pulse = 0.359` ; `_Scanline_Intensity = 0.138` ; `_UVDefault_Ace = _UVDefault_BG = (0.82, 0.82, 0.08, 0.18)` |
| `020` | H | idem D sauf `_UVDefault_Ace = (0.82, 0.82, 0.04, 0.18)` |
| `020` | M | idem D + `_Effect_Tint = (1, 0, 0, 0.352941)` ; `_UVDefault_Ace = (0.82, 0.82, 0.14, 0.18)` |
| `020` | S | idem D sauf `_Scanline_Intensity = 0.034` ; `_UVDefault_Ace = (0.82, 0.82, 0.1, 0.18)` ; `_UVDefault_BG` revient à la valeur fréquente |
| `022` | D, H, S | `_Background_Effects_Distance = 0.54` ; `_UVDefault_Ace = (0.82, 0.82, 0.06, 0.18)` |
| `022` | M | + `_BGFXMult = (1, 0.782894, 0.745283, 1)` ; `_Background_Tint = (1, 0.056409, 0, 0.129412)` |
| `023` | D, H, M, S | `_Background_Effects_Distance = 0.92` ; `_Scanline_Intensity = 0.115` ; `_UVDefault_Ace = (0.82, 0.82, 0.07, 0.18)` ; `_UVDefault_BG = (0.82, 0.82, 0, 0.16)` |
| `023` | M | + `_CA_Strength = 7.29` ; `_CA_Thickness = -0.92` ; `_UVDefault_Ace = (0.82, 0.82, 0.14, 0.18)` |
| `023` | S | + `_UVDefault_Ace = (0.82, 0.82, 0.1, 0.18)` |
| `NP1` | D, H, M, S | `_Background_Effects_Distance = 0.486` ; `_Distortion_FX_Only = 1` ; `_Effect_Noise = 0.0063` ; `_Effect_Pulse = 0.738` ; `_Glitch = 0.122` |

`Portrait_016_Mad` est le piège de la famille : il conserve le cadrage `_CA_Center_Offset` mais perd l'aberration chromatique et la pulsation. Ne pas appliquer les valeurs de `016_Default` par défaut.

#### `Banner_Ghosts_01`

| Propriété | Valeur |
|---|---|
| `_Background_Tint` | `(2.670157, 2.670157, 2.670157, 0)` |
| `_CA_Center_Offset` | `(0.5, 0.29, 0, 0)` |
| `_CA_Strength` | `0.3` |
| `_CA_Thickness` | `1` |
| `_Distortion` | `0.224` |
| `_Distortion_FX_Only` | `1` |
| `_Effect_Noise` | `0.0028` |
| `_Scanline_Intensity` | `0.453` |
| `_UVDefault_Ace` | `(1, 1, 0, 0)` |
| `_UVDefault_BG` | `(1, 1, 0, 0)` |

Tout le reste est à la valeur fréquente.

### 3.6 `TextMeshPro/Distance Field` — 43 noms logiques

Les formules, les cbuffers, les 8 variantes DXBC et les valeurs des 10 matériaux `Tomorrow-*` sont dans [08](08_tmp_sdf.md). Cette fiche ne duplique pas les valeurs TMP ; elle donne l'index des 43 noms et les règles d'asset.

Trois familles coexistent dans l'export :

| Famille | Chemin | Usage |
|---|---|---|
| A — canonique | `Assets/MonoBehaviour/Tomorrow-* SDF.asset` + `Assets/Material/Tomorrow-* SDF Material.mat` + `Assets/Texture2D/Tomorrow-* SDF Atlas.png` | référence de lecture |
| B — `_0` | `Tomorrow-* SDF_0.asset` + `*_0.mat` + `*Atlas_0.png` | **celle que les prefabs utilisent** pour Bold, Medium, MediumItalic |
| C — `Resources` | `Assets/Resources/fonts & materials/*` | préchargée par `RGameInit.unity` |

Les atlas `Atlas.png` et `Atlas_0.png` sont **identiques octet pour octet** (SHA-256 dans [08 § 7](08_tmp_sdf.md#7-matériaux-retail)) ; seuls les GUID changent. Ne pas dédupliquer les matériaux sur le contenu de l'atlas : `_MainTex` pointe sur deux assets distincts, et les font assets `_0` sont ceux référencés par les prefabs.

Index des 43 noms logiques (le nom du matériau est le nom logique ; les fichiers `_0/_1/_2` sont des variantes) :

| Groupe | Noms |
|---|---|
| `Tomorrow` (10) | `Bold`, `Bold Ability`, `Bold Glow`, `Bold Glow Dark`, `BoldItalic`, `ExtraLight`, `Medium`, `Medium Glow`, `Medium Glow Dark`, `MediumItalic` |
| `Goldman` (2) | `Goldman-Regular SDF Material`, `Goldman-Regular SDF Material Ability` |
| `NotoSans` latin (4) | `NotoSans-Bold-GlobalSettings`, `NotoSans-Medium-GlobalSettings`, `NotoSans-Medium-GlobalSettings-Fallback`, `NotoSans-Symbols` |
| `NotoSansJP` (6) | `NotoSansJP-Medium`, `NotoSansJP-Medium-Fallback`, `NotoSansJP_jaJP-Black-Fallback`, `NotoSansJP_jaJP-Bold-Fallback`, `NotoSansJP_jpJP-Black`, `NotoSansJP_jpJP-Bold` |
| `NotoSansKR` (6) | `NotoSansKR_koKR-Black`, `-Black-Fallback`, `-Bold`, `-Bold-Fallback`, `-Medium`, `-Medium-Fallback` |
| `NotoSansSC` (6) | `NotoSansSC-Black Atlas`, `NotoSansSC-Bold`, `NotoSansSC-Medium`, `NotoSansSC_zhCN-Bold-Fallback`, `NotoSansSC_zhCN-Medium-Fallback`, `NotoSansSC_zhCN_2-Black-Fallback` |
| `NotoSansTC` (6) | `NotoSansTC_zhHK-Black`, `-Black-Fallback`, `-Bold`, `-Bold-Fallback`, `-Medium`, `-Medium-Fallback` |
| `NotoSans_ruRU` (3) | `NotoSans_ruRU-Black`, `NotoSans_ruRU-Bold`, `NotoSans_ruRU-Medium` |

Les 4 matériaux glow (`Bold Glow`, `Bold Glow Dark`, `Medium Glow`, `Medium Glow Dark`) ne sont utilisés que par les **5 textes de `LoadingScreen`**. `Bold Ability` est le matériau de contour le plus utilisé (29 textes, 74 références dans 7 fichiers) ; son `_OutlineWidth` vaut `0.27` et il n'a aucun mot-clé, ce qui n'empêche pas le contour : `GetColor` le calcule toujours.

---

## 4. SSU — matériaux et modules actifs

Voir [06](06_ssu_sprite_shaders.md) pour les formules et l'ordre des opérations. Les tableaux ci-dessous ne contiennent que les propriétés des modules **activés par mot-clé**. Les valeurs des modules désactivés restent sérialisées dans le YAML mais ne sont jamais lues : ne pas les recopier.

Correspondance matériau → variante (blob) : [06 § 6.2](06_ssu_sprite_shaders.md#62-correspondance-matériau--variante).

### 4.1 Couleur de base `_Color`

| Matériau | `_Color` |
|---|---|
| `UI_AddColor_BackgroundWhite` | `(0.21216, 0.32205, 0.43528, 1)` |
| `UI_AddColor_Blue` | `(1, 1, 1, 1)` |
| `UI_AddColor_BlueTeam` | `(1, 1, 1, 1)` |
| `UI_AddColor_ButtonCorners` | `(1, 1, 1, 1)` |
| `UI_AddColor_GreenTeam` | `(1, 1, 1, 1)` |
| `UI_AddColor_LeagueIcon` | `(1, 1, 1, 1)` |
| `UI_AddColor_MenuButtonsBg` | `(1, 1, 1, 1)` |
| `UI_AddColor_MenuButtonsBorder` | `(1, 1, 1, 1)` |
| `UI_AddColor_MenuPortraitBorder` | `(1, 1, 1, 1)` |
| `UI_AddColor_Orange` | `(1, 1, 1, 1)` |
| `UI_AddColor_OrangeTeam` | `(1, 1, 1, 1)` |
| `UI_AddColor_PlayButtonPulse` | `(1, 0.94693, 0.51572, 1)` |
| `UI_AddColor_PlayButtonStatic` | `(1, 1, 1, 1)` |
| `UI_AddColor_ProgressBarGlow` | `(1, 1, 1, 1)` |
| `UI_AddColor_RedTeam` | `(1, 1, 1, 1)` |
| `UI_AddColor_UIGrid` | `(1, 1, 1, 1)` |
| `UI_AddColor_UnlockCosmeticPostGame` | `(1, 1, 1, 1)` |
| `UI_AddColor_UnlockCosmeticShine` | `(1, 1, 1, 1)` |
| `UI_AddColor_UnlockEmotePostGame` | `(0.31447, 0.31447, 0.31447, 1)` |
| `UI_AddColor_UnlockIconReward` | `(1, 1, 1, 1)` |
| `UI_AddColor_UnlockIconShine` | `(1, 1, 1, 1)` |
| `UI_AddColor_UnlockUnitPostGame` | `(1, 1, 1, 1)` |
| `UI_AddColor_UnlockUnitPostGame_Bright` | `(1, 1, 1, 1)` |
| `UI_AddColor_White` | `(0, 0.89844, 1, 1)` |
| `UI_AddColor_WhitePlayButton` | `(1, 1, 1, 1)` |
| `UI_AddColor_YellowWin` | `(1, 1, 0, 1)` |
| `UI_AddColor_LeagueIconStarburst` | `(1, 1, 1, 1)` |
| `UI_AddColor_LeagueIcon_Glow` | `(1, 1, 1, 1)` |

### 4.2 AddColor

`_AddColorColor` est HDR ; `fade` = `_AddColorFade`, `c` = `_AddColorContrast`. Tous les matériaux listés ont `_ADDCOLORCONTRASTTOGGLE_ON`.

| Matériau | `_AddColorColor` | fade | c |
|---|---|---:|---:|
| `UI_AddColor_BackgroundWhite` | `(7.1755, 8.66181, 9.42896)` | 0.34 | 1.5 |
| `UI_AddColor_Blue` | `(0, 3.86056, 8.50424)` | 0.89 | 2 |
| `UI_AddColor_BlueTeam` | `(0, 0.29676, 0.94739)` | 0.22 | 1.5 |
| `UI_AddColor_ButtonCorners` | `(4.11439, 5.09726, 5.34031)` | 0.45 | 1.25 |
| `UI_AddColor_GreenTeam` | `(0, 0.94902, 0.24823)` | 0.22 | 1.5 |
| `UI_AddColor_MenuButtonsBg` | `(4.11439, 5.09726, 5.34031)` | 0.15 | 1.5 |
| `UI_AddColor_MenuButtonsBorder` | `(2.97906, 4.79418, 6.35798)` | 0.53 | 1.25 |
| `UI_AddColor_MenuPortraitBorder` | `(6.03113, 6.92535, 7.12974)` | 0.1 | 1 |
| `UI_AddColor_Orange` | `(4.11439, 5.09726, 5.34031)` | 0.38 | **0** |
| `UI_AddColor_OrangeTeam` | `(0.94902, 0.15197, 0)` | 0.22 | 1.5 |
| `UI_AddColor_PlayButtonStatic` | `(2.20489, 3.97084, 5.74718)` | 0.52 | 1.5 |
| `UI_AddColor_ProgressBarGlow` | `(0, 0.40696, 2.12606)` | 1 | 2 |
| `UI_AddColor_RedTeam` | `(0.94902, 0, 0.00845)` | 0.22 | 1.5 |
| `UI_AddColor_UIGrid` | `(0, 1.63494, 4.38309)` | 0.31 | 1 |
| `UI_AddColor_UnlockIconReward` | `(0, 1.07986, 4.38309)` | 0.31 | 1 |
| `UI_AddColor_UnlockIconShine` | `(0, 1.07986, 4.38309)` | 0.31 | 1 |
| `UI_AddColor_UnlockUnitPostGame` | `(0, 1.07986, 4.38309)` | 0.68 | 1 |
| `UI_AddColor_White` | `(0, 0.76776, 6.37577)` | 1 | 1 |
| `UI_AddColor_WhitePlayButton` | `(4.11439, 5.09726, 5.34031)` | 0.85 | 1.5 |
| `UI_AddColor_YellowWin` | `(11.3538, 7.60296, 0.23778)` | 0.09 | 1.5 |
| `UI_AddColor_LeagueIconStarburst` (Additive) | `(6.97726, 7.39294, 7.81257)` | 0.21 | 0.5 |

`UI_AddColor_Orange` a `_AddColorContrast = 0` : dans la formule, l'ajout devient une constante `color * fade`, sans modulation par la luma. C'est volontaire et visible sur les bords.

### 4.3 InnerOutline

`_InnerOutlineColor` est HDR ; `w` = `_InnerOutlineWidth`, `fade` = `_InnerOutlineFade`.

| Matériau | `_InnerOutlineColor` | w | fade |
|---|---|---:|---:|
| `UI_AddColor_Blue` | `(3.61379, 12.4423, 20.5211, 1)` | 0.01 | 0.21 |
| `UI_AddColor_BlueTeam` | `(0, 0.55154, 6.84934, 1)` | 0.2 | 0.1 |
| `UI_AddColor_GreenTeam` | `(0, 1.71233, 0.2062, 1)` | 0.2 | 0.1 |
| `UI_AddColor_Orange` | `(9.30817, 15.8038, 16, 1)` | 0.02 | 0.47 |
| `UI_AddColor_OrangeTeam` | `(6.84934, 0.77857, 0, 1)` | 0.2 | 0.1 |
| `UI_AddColor_RedTeam` | `(6.84934, 0.12535, 0, 1)` | 0.2 | 0.1 |
| `UI_AddColor_White` | `(0, 9.79544, 21.3612, 1)` | 0.02 | 0.47 |
| `UI_AddColor_YellowWin` | `(27.3974, 6.73628, 0, 1)` | 0.2 | 0.11 |

L'alpha de `_InnerOutlineColor` n'est pas lu.

### 4.4 PingPongGlow

`from` = `_PingPongGlowFrom`, `to` = `_PingPongGlowTo`, `freq` = `_PingPongGlowFrequency`, `fade` = `_PingPongGlowFade`, `c` = `_PingPongGlowContrast`.

| Matériau | from → to | freq | fade | c |
|---|---|---:|---:|---:|
| `UI_AddColor_BlueTeam` | `(0, 0, 8)` → `(0.00686, 0.04245, 0.18725)` | 2 | 0.29 | 1 |
| `UI_AddColor_GreenTeam` | `(0, 0, 8)` → `(0.00686, 0.04245, 0.18725)` | 2 | 0.29 | 1 |
| `UI_AddColor_MenuButtonsBorder` | `(0, 4.24522, 8)` → `(0.18824, 2.07091, 5.99216)` | 1 | 0.47 | 0.5 |
| `UI_AddColor_MenuPortraitBorder` | `(7.01966, 8.97473, 10.6806)` → `(5.4088, 6.25376, 8)` | 1 | 0.11 | 0.5 |
| `UI_AddColor_OrangeTeam` | `(8, 0, 0)` → `(0.18824, 0.01601, 0.00784)` | 2 | 0.29 | 1 |
| `UI_AddColor_PlayButtonPulse` | `(3.56487, 2.16092, 0)` → `(10.6806, 10.2639, 6.41509)` | 0.5 | 0.15 | 0.5 |
| `UI_AddColor_ProgressBarGlow` | `(5.99216, 0.18824, 0.18824)` → `(0.18824, 0.18824, 5.99216)` | 0 | 0.43 | 1 |
| `UI_AddColor_RedTeam` | `(8, 0, 0)` → `(0.18824, 0.01601, 0.00784)` | 2 | 0.29 | 1 |
| `UI_AddColor_UIGrid` | `(0, 3.38396, 8)` → `(0.18824, 0.18824, 5.99216)` | 0 | 0.36 | 1 |
| `UI_AddColor_UnlockUnitPostGame_Bright` | `(8, 8, 8)` → `(8, 8, 8)` | 1 | 1 | 1 |
| `UI_AddColor_White` | `(0, 1.27829, 2.67016)` → `(5.63522, 5.63522, 8)` | 0.5 | 0.12 | 0.5 |
| `UI_AddColor_WhitePlayButton` | `(4.57862, 6.75263, 8)` → `(2.04889, 4.07111, 7.32075)` | 1 | 1 | 1.5 |
| `UI_AddColor_YellowWin` | `(8, 0.9642, 0)` → `(5.99216, 0.32413, 0.18824)` | 2 | 0.48 | 1 |
| `UI_AddColor_LeagueIconStarburst` (Additive) | `(11.6587, 13.4926, 14.2595)` → `(0, 1.71393, 8)` | 0 | 1 | 1 |

`freq = 0` fige le ping : la couleur reste `from` (le sinus vaut 0.5, donc le lerp vaut la moitié, mais `pow(luma, c)` peut annuler l'effet). Pour un glow statique, préférer `from = to`.

### 4.5 Shine et Brightness

`color` = `_ShineColor`, `fade` = `_ShineFade`, `freq` = `_ShineFrequency`, `w` = `_ShineWidth`, `sat` = `_ShineSaturation`, `c` = `_ShineContrast`, `rot` = `_ShineRotation`, `speed` = `_ShineSpeed`, `bright` = `_Brightness`.

| Matériau | color | fade | freq | w | sat | c | rot | speed | bright |
|---|---|---:|---:|---:|---:|---:|---:|---:|---:|
| `UI_AddColor_LeagueIcon` | `(11.9843, 11.9843, 11.9843)` | 0.55 | 0.2 | 0.17 | 0.61 | 2 | 30 | 12 | 1.5 |
| `UI_AddColor_UIGrid` | `(11.9843, 11.9843, 11.9843)` | 0.14 | 0.3 | 0.1 | 0.5 | 2 | 23 | 2 | 1 |
| `UI_AddColor_UnlockCosmeticShine` | `(11.9843, 11.9843, 11.9843)` | 0.59 | 0.05 | 0.14 | 0.5 | 1 | 30 | 40 | 1 |
| `UI_AddColor_UnlockIconShine` | `(11.9843, 11.9843, 11.9843)` | 0.59 | 0.1 | 0.01 | 0.5 | 1 | 30 | 15 | 1 |

`UI_AddColor_LeagueIcon` est le seul matériau de la famille avec `_ENABLEBRIGHTNESS_ON` ; `_Brightness = 1.5` y multiplie la texture avant la brillance. Les trois autres n'ont pas ce mot-clé, donc `_Brightness = 1` effectif.

### 4.6 Hologram

`tint` = `_HologramTint`, `fade` = `_HologramFade`, `c` = `_HologramContrast`, `line` = `_HologramLineSpeed / _HologramLineFrequency / _HologramLineGap`, `min` = `_HologramMinAlpha`, `dist` = `_HologramDistortionSpeed / Density / Scale / Offset`.

| Matériau | tint | fade | c | line | min | dist |
|---|---|---:|---:|---|---:|---|
| `UI_AddColor_PlayButtonStatic` | `(0.83482, 1.41472, 1.98113, 1)` | 0.47 | 0.5 | `0.01 / 300 / 3` | 0.2 | `2 / 0.5 / 10 / 0.5` |
| `UI_AddColor_UIGrid` | `(0.16471, 0.50434, 1.49804, 1)` | 0.73 | 1 | `1 / 200 / 1.13` | 0.21 | `0.01 / 0.05 / 1 / 0.05` |
| `UI_AddColor_UnlockCosmeticPostGame` | `(2.16352, 2.16352, 2.16352, 1)` | 0.22 | 1 | `1 / 500 / 1.33` | 0.13 | `0.02 / 0.1 / 0.5 / 0.1` |
| `UI_AddColor_UnlockEmotePostGame` | `(0.09256, 0.13051, 0.15094, 1)` | 0.31 | 1 | `0.1 / 500 / 1.33` | 0.29 | `0.02 / 0.1 / 0.5 / 0.1` |
| `UI_AddColor_UnlockIconReward` | `(0.32941, 2.10327, 2.99608, 1)` | 0.27 | 1 | `1 / 500 / 1.33` | 0.13 | `0.02 / 0.1 / 0.5 / 0.1` |
| `UI_AddColor_UnlockUnitPostGame` | `(0.32941, 2.10327, 2.99608, 1)` | 0.61 | 1 | `1 / 500 / 1.33` | 0.13 | `0.02 / 0.1 / 0.5 / 0.1` |

### 4.7 Glitch

`dist` = `_GlitchDistortionSpeed / _GlitchDistortionScale / _GlitchDistortion`, `mask` = `_GlitchMaskSpeed / _GlitchMaskScale / _GlitchMaskMin`, `noise` = `_GlitchNoiseSpeed / _GlitchNoiseScale`.

| Matériau | dist | mask | fade | bright | noise | hue |
|---|---|---|---:|---:|---|---:|
| `UI_AddColor_PlayButtonStatic` | `(0,0.1,0) / (0,1,0) / (0.1,0,0)` | `(0,1,0) / (0,0.2,0) / 0.4` | 0.08 | 1 | `(0.02,0.1,0) / (0,1,0)` | 0.5 |
| `UI_AddColor_UnlockIconReward` | `(0,0.1,0) / (0,5,0) / (0.05,0,0)` | `(0,2,0) / (0,0.2,0) / 0.47` | 0.16 | 2 | `(0,0.1,0) / (0,3,0)` | 0 |
| `UI_AddColor_UnlockUnitPostGame` | `(0,1,0) / (0,3,0) / (0.1,0,0)` | `(0,4,0) / (0,0.2,0) / 0.4` | 0.15 | 4 | `(0,1,0) / (0,3,0)` | 1 |

### 4.8 Pixelate et Saturation

`density` = `_PixelatePixelDensity`, `ppu` = `_PixelatePixelsPerUnit`, `fade` = `_PixelateFade`.

| Matériau | density | ppu | fade | `_Saturation` |
|---|---:|---:|---:|---:|
| `UI_AddColor_PlayButtonStatic` | 100 | 100 | 0.51 | — |
| `UI_AddColor_UnlockCosmeticPostGame` | 20 | 150 | 0.22 | 0.1 |
| `UI_AddColor_UnlockUnitPostGame` | 20 | 150 | 0.59 | — |

### 4.9 SineScale (Additive)

| Matériau | `_SineScaleFrequency` | `_SineScaleFactor` |
|---|---:|---|
| `UI_AddColor_LeagueIconStarburst` | 0.5 | `(0.1, 0.1, 0)` |

`UI_AddColor_LeagueIcon_Glow` n'a **aucun module pixel actif** : son seul mot-clé est `_SINEGLOWMASKTOGGLE_ON`, et le pixel shader compilé est identique à la base (`cea958d3`). `_SineGlowMask` n'est pas lu. L'effet voulu reste inexpliqué ; ne pas l'inventer.

---

## 5. Matériaux présents mais non référencés

### 5.1 SSU

| Matériau | Shader | GUID export | Remarque |
|---|---|---|---|
| `UI_AddColor_Blue` | `GUI SSU` | `7c733c6cb568d88449bed164dbcef1ff` | variante AddColor + InnerOutline, 0 référence |
| `UI_AddColor_Orange` | `GUI SSU` | `f051525241aadcb4e98337cec0a4ccd2` | `_AddColorContrast = 0`, 0 référence |
| `UI_AddColor_YellowWin` | `GUI SSU` | `436103735ef107943a905f2fb7b3d592` | 0 référence |
| `UI_AddColor_LeagueIcon_Glow` | `Additive SSU` | `1a80a595ffd6adb4580a1466882ffd32` | 0 référence, SineGlowMask non lu |

Les 23 autres `GUI SSU` et l'autre `Additive SSU` sont référencés.

### 5.2 Portraits

Sur les 49 matériaux, **2 seulement** sont référencés par les prefabs : `Portrait_001_Default` (77 références, 8 prefabs) et `Banner_Ghosts_01` (48 références, 9 prefabs). Les 47 autres portraits existent dans le bundle et sont probablement sélectionnés par code (émotion, personnage), mais aucun lien sérialisé ne le prouve dans les 131 prefabs. Ne pas les supprimer sur la seule base du comptage.

### 5.3 TMP

Les 43 noms logiques sont documentés, mais l'inventaire des prefabs n'utilise qu'une partie des matériaux `Tomorrow-*` ; les matériaux Noto/Goldman servent de fallback de localisation. Voir [08 § 7.6](08_tmp_sdf.md#76-usages-dans-les-131-prefabs-ui) pour le décompte exact des 4 478 composants TMP.

### 5.4 Objets hors famille

Les 4 matériaux `SG_*` auto-créés, le matériau TMP Mobile et le matériau Additive GUI SSU sont hors périmètre. Ils ne doivent pas être recréés : Unity les régénère à l'import du Shader Graph.

---

## 6. Commandes de régénération

```powershell
cd 'E:\Battle Aces (Beta)\work\serveur\analysis'
python -u _ui_material_values.py        # 124 matériaux + valeurs
python -u _ui_visual_inventory.py       # 31 matériaux référencés, GUID, adresses
python -u _ui_shader_inventory.py       # 130 objets Material, path_id, shaders
python -u _ui_shader_disasm.py          # 392 .asm annotés
python -u _ui_ssu_param_blobs.py --index --annotate
```

Pour retrouver le blob d'un matériau SSU, comparer **l'ensemble exact des mots-clés** du matériau à `keywords` des sous-programmes de `_ui_ssu_param_blobs.json` (`stages.pixel[0].subprograms`). Ne pas choisir un sous-programme par simple inclusion : les variantes `UNITY_UI_CLIP_RECT` ont les mêmes modules plus un mot-clé, et le layout change (`_ClipRect` apparaît à l'offset 64).

```python
import json
blobs = json.load(open('_ui_ssu_param_blobs.json', encoding='utf-8'))
vals  = json.load(open('_ui_material_values.json', encoding='utf-8'))
progs = blobs['shaders']['Sprite Shaders Ultimate/GUI SSU']['stages']['pixel'][0]['subprograms']
mat   = vals['families']['Sprite Shaders Ultimate/GUI SSU']['materials']['UI_AddColor_UIGrid']
kw    = set(mat['keywords'])
hit   = [p for p in progs if set(p['keywords']) == kw]
print(hit[0]['blob_index'], hit[0]['keywords'])
```

Pour un matériau dont les mots-clés contiennent `UNITY_UI_CLIP_RECT` ou `UNITY_UI_ALPHACLIP`, utiliser le sous-programme correspondant : les blobs 84–97 sont les variantes clip des blobs 70–83 (annexe A.2 de la fiche 06), et le packing des constantes n'est pas le même.

---

## 7. Pièges et limites

1. **Ne pas lire les propriétés des modules désactivés.** Un matériau SSU sérialise toutes les propriétés du shader, y compris celles des modules éteints. Seuls les mots-clés `_ENABLE*_ON` et les booléens `_Enable*` disent ce qui est compilé. Exemple : `UI_AddColor_UIGrid` sérialise `_GlitchBrightness = 4` et `_GlitchFade = 0.36` alors que `_ENABLEGLITCH_ON` est absent.
2. **Ne pas clamper les couleurs HDR.** `_AddColorColor`, `_InnerOutlineColor`, `_ShineColor`, `_HologramTint`, `_PingPongGlowFrom/To` et `_GlowColor` dépassent 1 ; c'est voulu. La caméra UI a le bloom désactivé dans le compositing retail, mais les valeurs restent > 1 et sont tonemappées par HDRP.
3. **Le matériau n'est pas le shader.** `UIHologram.mat` (317 refs) n'est pas `SG_UIHologram.mat` (matériau par défaut, 0 ref) ; `UI_CustomBlur.mat` n'est pas `SG_UiBlur.mat` ; `UI_MinimapFOW.mat` n'est pas `SG_UiMinimap.mat`.
4. **Les propriétés HDRP résiduelles ne sont pas des preuves.** `UI_Glow_Menus.mat` contient `_SrcBlend`, `_DstBlend`, `_ZWrite`, `_CullMode`, `_BaseColor`, etc. que `UI/Glow` ne déclare pas. Le blend réel vient de `m_ParsedForm` (5/10), pas du YAML du matériau.
5. **`_UV_Offset` de `UI_CustomBlur` n'est lu par aucun chunk compilé.** Ne pas l'utiliser pour reconstruire un décalage d'écran.
6. **Les couleurs de `_Color` sont multipliées par la couleur de vertex.** Dans SSU, le vertex shader fait déjà `vcol = i.color * _Color` ; dans `UI/Glow`, `vColor = vertexColor * _Color`. Une couleur blanche dans le matériau ne signifie pas que le rendu est blanc : le `Image.color` du prefab peut teinter.
7. **Les GUID export et catalogue sont deux espaces différents.** `UI_Glow_Menus` : export `f3cdfbdd…`, catalogue `0a2e5d77…`. `Portrait_001_Default` a une adresse catalogue qui est un simple nom (`Portrait_001_Default`), pas un chemin `Assets/...`.
8. **TMP `_0`** : les prefabs utilisent `Tomorrow-Bold SDF_0`, `Tomorrow-Medium SDF_0` et `Tomorrow-MediumItalic SDF_0`, pas les canoniques. Les atlas sont identiques octet pour octet, mais les GUID de `_MainTex` diffèrent ; une comparaison de matériaux qui ignore `_MainTex` conclura à tort qu'ils sont identiques.
9. **Le 31e matériau référencé est nul.** Le GUID `0000000000000000f000000000000000` dans `UIInGameContent` n'est pas un matériau : c'est une référence cassée. La recréer comme un matériau invisible masquerait un bug de données.
10. **Le comptage des références n'est pas un comptage d'instances.** `refs` compte les occurrences YAML ; un même prefab peut référencer 20 fois le même matériau, et un matériau chargé par code n'apparaît pas.
11. **`_ui_material_values.py` ne choisit qu'un layout par shader.** Pour SSU, `used_properties` peut être faux si on le réexécute sans passer par `_ui_ssu_param_blobs.json` : les offsets dépendent de la variante de mots-clés. Les tableaux de cette fiche utilisent les layouts par variante, pas le layout unique de l'outil.
12. **`UI_AddColor_Orange` a `_AddColorContrast = 0`.** La formule `pow(abs(luma + 0.1), 0)` vaut 1, donc l'ajout est constant. Ce n'est pas une valeur oubliée.
13. **`Portrait_016_Mad` n'a pas l'aberration chromatique** malgré le même cadrage que les autres émotions. Ne pas appliquer les valeurs de `016_Default` par défaut.
14. **`UI_AddColor_LeagueIcon_Glow`** a `_SINEGLOWMASKTOGGLE_ON` mais un pixel shader identique à la base et `_EnableSineGlow = 0`. Le masque n'est pas lu. L'effet attendu reste inconnu ; le documenter comme anomalie, pas comme recette.
15. **Les valeurs TMP de cette fiche renvoient à 08.** Les 43 noms logiques ne doivent pas être recréés à partir des seules valeurs `m_SavedProperties` : les programmes compilés ne lisent qu'un sous-ensemble des propriétés (`_ShaderFlags`, `_MaskCoord`, `_TextureWidth/Height`, `_ScaleRatioC` ne sont pas lus ; `_GlowColor.a` l'est).

---

## 8. Ce que cette fiche ne remplace pas

| Besoin | Fiche |
|---|---|
| Algorithme de `SG_UiBlur`, `SG_UIHologram`, `SG_UI_Portrait`, `SG_UiMinimap` | [02](02_sg_ui_blur.md), [03](03_sg_ui_hologram.md), [04](04_sg_ui_portrait.md), [05](05_sg_ui_minimap.md) |
| Modules SSU, ordre des opérations, layouts complets | [06](06_ssu_sprite_shaders.md) |
| Formule de `UI/Glow` et de ses 4 variantes | [07](07_ui_glow.md) |
| Formule TMP, glow, clip rect, 8 variantes DXBC | [08](08_tmp_sdf.md) |
| Recettes HLSL et Shader Graph | [10](10_recettes_hlsl_et_shadergraph.md) |
| Animations et transitions | [11](11_animations_et_transitions.md) |

---

## 9. Annexe — preuves et fichiers

| Fichier | Contenu |
|---|---|
| `serveur/analysis/_ui_material_values.json` | 124 matériaux, valeurs, textures, `render_queue` |
| `serveur/analysis/_ui_shaders_meta.json` | 130 objets `Material`, `path_id`, `shader_path_id`, propriétés brutes |
| `serveur/analysis/_ui_visual_inventory.json` | 31 matériaux référencés, 747 sprites, 4 textures |
| `serveur/analysis/_ui_ssu_param_blobs.json` | layouts SSU par sous-programme |
| `work/Documentation/ui_menus/shaders/06_ssu_sprite_shaders.md` | annexe A : blobs 70–97 |
| `work/Documentation/ui_menus/shaders/08_tmp_sdf.md` | trois familles TMP, 10 noms `Tomorrow-*`, 5 textes glow |

Dernière mise à jour : 2026-11-01.
