# Shaders et rendu des menus — documentation opérationnelle

**But** : décrire la pile de rendu qui dessine les menus retail et fournir, pour chaque famille de shaders, l'effet visible, les paramètres réels, les constant buffers et une recette de réimplémentation.

**Périmètre** : build `37822`, Unity `2022.3.40f1`, HDRP `17.6.0`, Direct3D 11, export `ripped_2026_2_0_0` + bundles Addressables du build `Battle Aces (Beta) - free`.

**Ce que cette documentation n'est pas** : une copie du code source des shaders. Les `.shader` exportés sont des aplats (`//DummyShaderTextExporter`) ; le code réel n'existe que sous forme de bytecode DXBC dans les bundles. Les fiches s'appuient sur trois preuves complémentaires :

| Preuve | Source | Fiabilité |
|---|---|---|
| Propriétés, mots-clés, passes, états de rendu | `m_ParsedForm` des objets `Shader` | **Prouvé** |
| Valeurs par matériau | `m_SavedProperties` des `Material` | **Prouvé** |
| Algorithme | désassemblage DXBC (`_ui_shader_asm_annotated/`) | **Prouvé** pour les shaders UI critiques ; partiel pour les passes HDRP sans `m_CommonParameters` |

Les formules proposées dans les fiches sont soit recopiées de l'assembleur, soit marquées **Reconstruction** quand elles ne font que reproduire l'effet visible.

---

## Par où commencer

| Besoin | Fiche |
|---|---|
| Comprendre la chaîne caméra → canvas → custom passes → shader | [01_pipeline_et_compositing.md](01_pipeline_et_compositing.md) |
| Reproduire le fond de menu « flouté » | [02_sg_ui_blur.md](02_sg_ui_blur.md) |
| Reproduire l'hologramme | [03_sg_ui_hologram.md](03_sg_ui_hologram.md) |
| Reproduire les portraits d'ace animés | [04_sg_ui_portrait.md](04_sg_ui_portrait.md) |
| Reproduire la minimap et le brouillard de guerre | [05_sg_ui_minimap.md](05_sg_ui_minimap.md) |
| Comprendre les 28 matériaux `UI_AddColor_*` | [06_ssu_sprite_shaders.md](06_ssu_sprite_shaders.md) |
| Comprendre le halo `UI/Glow` | [07_ui_glow.md](07_ui_glow.md) |
| Comprendre les textes SDF et leurs halos | [08_tmp_sdf.md](08_tmp_sdf.md) |
| Trouver la valeur exacte d'un matériau | [09_materiaux_et_valeurs.md](09_materiaux_et_valeurs.md) |
| Écrire le HLSL / le Shader Graph | [10_recettes_hlsl_et_shadergraph.md](10_recettes_hlsl_et_shadergraph.md) |
| Animer les matériaux et les écrans | [11_animations_et_transitions.md](11_animations_et_transitions.md) |
| Éviter les pièges déjà rencontrés | [12_pieges_et_limites.md](12_pieges_et_limites.md) |

---

## Vue d'ensemble des familles

| Famille | Bundle | Cible Shader Graph | Passes utiles | Mélange | Matériaux UI |
|---|---|---|---:|---|---:|
| `Shader Graphs/SG_UiBlur` | `c072…` | `HDUnlitSubTarget` | 5 (0–4) | `_SrcBlend`/`_DstBlend` sur `ForwardOnly` | 1 |
| `Shader Graphs/SG_UiMinimap` | `c072…` | `HDUnlitSubTarget` | 5 (0–4) | idem | 1 |
| `Shader Graphs/SG_UIHologram` | `c072…` | `HDCanvasSubTarget` | 1 (`Default`) | SrcAlpha / OneMinusSrcAlpha | 1 |
| `Shader Graphs/SG_UI_Portrait` | `c072…` | `HDCanvasSubTarget` | 1 (`Default`) | SrcAlpha / OneMinusSrcAlpha | 49 |
| `UI/Glow` | `2fa2…` | shader main | 1 (`Default`) | SrcAlpha / OneMinusSrcAlpha | 1 |
| `Sprite Shaders Ultimate/GUI SSU` | `2fa2…` | shader main | 1 par sous-shader | SrcAlpha / OneMinusSrcAlpha | 26 |
| `Sprite Shaders Ultimate/Additive SSU` | `2fa2…` | shader main | 1 par sous-shader | SrcAlpha / One | 2 |
| `TextMeshPro/Distance Field` | `2fa2…` | shader main | 1 | **One / OneMinusSrcAlpha** (sortie prémultipliée) | 43 noms logiques, dont **10 `Tomorrow-*`** (81 fichiers `.mat` dans l'export) |

Chiffres issus de `_ui_shaders_meta.json` (22 shaders scannés) et `_ui_visual_inventory.json` (31 matériaux distincts référencés par les 131 prefabs UI : 23 `GUI SSU`, 1 `Additive SSU`, 2 `SG_UI_Portrait`, 1 `SG_UiBlur`, 1 `SG_UIHologram`, 1 `UI/Glow`, 1 `SG_UiMinimap`, 1 entrée sans shader). Les 28 matériaux `UI_AddColor_*` existent dans le bundle, mais 24 seulement sont référencés par les prefabs UI.

**Important** : `SG_UiBlur` ne floute rien. Le flou réel des menus vient de `BlurCustomPass` (rayon 16, 25 échantillons) injecté sur la caméra joueur. `SG_UiBlur` est un **compositeur screen-space** qui mélange la couleur caméra déjà rendue avec `_MainTex`. Voir [01](01_pipeline_et_compositing.md) et [02](02_sg_ui_blur.md).

---

## Fichiers d'analyse associés

Tous dans `work/serveur/analysis/` :

| Fichier | Contenu |
|---|---|
| `_ui_shaders_meta.json` | 22 shaders : propriétés, mots-clés, passes, états, dépendances, export factice |
| `_ui_shader_asm_index.json` | index v3 : passes → blob → DXBC, `parameter_blob`, cbuffers par étape, textures, mots-clés |
| `_ui_shader_asm_annotated/` | **392** fichiers `.asm` annotés (un par passe × étape × variante de mots-clés), pour **8 shaders** : 5 Shader Graph / shaders main UI, `UI/Glow` (4 pixel + 1 vertex), SSU (70 sous-programmes annotés) et TMP (16 DXBC : 8 vertex + 8 pixel) |
| `_ui_ssu_param_blobs.py` | extraction des parameter blobs SSU, annotation des `.asm`, mise à jour de l'index |
| `_ui_ssu_param_blobs.json` | layouts exacts des constant buffers SSU par sous-programme |
| `_ui_material_values.json` | valeurs utiles par famille, valeurs constantes et variables, matériaux par défaut exclus |
| `_ui_visual_inventory.json` | sprites, matériaux, textures et RenderTextures référencés par les 131 prefabs UI |
| `_ui_shader_inventory.py` | extraction des shaders/matériaux depuis les bundles |
| `_ui_shader_disasm.py` | blob → DXBC → désassemblage → annotation des constant buffers |
| `_ui_material_values.py` | extraction compacte des valeurs de matériaux |

Régénération :

```powershell
cd 'E:\Battle Aces (Beta)\work\serveur\analysis'
python -u _ui_shader_inventory.py      # 14 s
python -u _ui_shader_disasm.py         # 20 s, écrit les .asm
python -u _ui_ssu_param_blobs.py --index --annotate  # layouts SSU + annotations
python -u _ui_material_values.py       # 2 s
python -u _ui_animation_inventory.py   # 5 s
```

---

## Conventions de lecture

- `cbN[i]` = registre `i` du constant buffer lié au slot `N` ; `i × 16` = offset en octets.
- Les slots sont **propres à chaque étape**. Dans `SG_UI_Portrait` : vertex `cb0=$Globals`, `cb1=ShaderVariablesGlobal`, `cb2=UnityPerDraw` ; fragment `cb0=ShaderVariablesGlobal`, `cb1=UnityPerMaterial`. Ne jamais fusionner les deux tables.
- `tN` = texture, `sN` = sampler.
- Les couleurs HDR dépassent 1 : `(2.34, 2.68, 2.83)` n'est pas une erreur, c'est un pic lumineux.
- Les valeurs sont arrondies dans les fiches ; les valeurs exactes sont dans `_ui_material_values.json`.
- Les noms de matériaux sont sensibles à la casse (`UI_AddColor_White`, `UI_AddColor_WhitePlayButton`).

---

## État des fiches

| Fiche | État | Preuve principale |
|---|---|---|
| `01_pipeline_et_compositing.md` | Complet | caméras, canvas, custom passes |
| `02_sg_ui_blur.md` | Complet | DXBC `efad6a3c` |
| `03_sg_ui_hologram.md` | Complet | DXBC `035b84bb` |
| `04_sg_ui_portrait.md` | Complet | DXBC `bc55afb1` + 49 matériaux |
| `05_sg_ui_minimap.md` | Complet | DXBC `b3e31de7` et `0e40568d` |
| `06_ssu_sprite_shaders.md` | Complet (formules DXBC + valeurs) | 28 matériaux, 70 sous-programmes annotés |
| `07_ui_glow.md` | Complet | DXBC `88feda80` + 4 variantes |
| `08_tmp_sdf.md` | Complet | 8 variantes DXBC + 2 vertex ; 13 fichiers `Tomorrow-*` dans `Assets/Material` (10 noms + 3 `_0`) et 10 copies `Resources` |
| `09_materiaux_et_valeurs.md` | Complet | 124 assets, 31 référencés, valeurs SSU par module actif, 49 portraits, index TMP |
| `10_recettes_hlsl_et_shadergraph.md` | Complet | squelette HLSL, assemblages, `BlurCustomPass`, protocole de validation |
| `11_animations_et_transitions.md` | Complet | 3 043 `UIAnimator`, 3 383 canaux ; cycle de vie IL, enums, presets `MainMenu`/`LoadingScreen`, recette C# |
| `12_pieges_et_limites.md` | Complet | 18 corrections, 5 erreurs de méthode, 12 approches abandonnées, 13 limites (dont `Spring` résolue) |

Dernière mise à jour : 2026-11-01.

---

## Reconstruction dans le projet Unity

Les corps HLSL sont reconstruits **dans les `.shader` exportés** (le bloc
`Properties` d'origine est conservé, donc les 26 matériaux `UI_AddColor_*`
gardent leurs valeurs et leurs mots-clés). État d'avancement, pièges de
compilation et écarts constatés : [`work/unity/SHADERS_FR.md`](../../../unity/SHADERS_FR.md).

| Shader | État |
|---|---|
| `GUI SSU` | Fait (AddColor, InnerOutline, PingPongGlow, Shine, Hologram, Glitch, Pixelate, Saturation) |
| `Additive SSU` | Fait (AddColor, PingPongGlow, SineScale, sortie prémultipliée) |
| `UI/Glow` | Fait |
| `SG_UiBlur` | **Recette fournie** (fiche 02) ; le flou amont est le `BlurCustomPass` (`HDRP/06` § custom passes, `_radius: 16`, `_sampleCount: 25`) |
| `SG_UIHologram` | **Recette fournie** (fiche 03) ; `_Hologram_Noise` absente du build → fallback documenté |
| `SG_UI_Portrait` | **Recette fournie** (fiche 04) ; 7 textures remplaçables par vos portraits |
| `SG_UiMinimap` | **Recette fournie** (fiche 05) ; HUD in-game |
| TMP | Inchangé (ne pas réécrire, fiche 08) |

---

## Checklist « reproduire n'importe quel shader »

1. Identifier le shader (`m_Shader` du matériau, nom exact) et sa famille
   (voir « Vue d'ensemble des familles »).
2. Ouvrir la fiche de famille (02–08) : paramètres, mots-clés, passes, états.
3. Récupérer les valeurs par matériau dans `_ui_material_values.json` (ou
   [09_materiaux_et_valeurs.md](09_materiaux_et_valeurs.md)).
4. Récupérer l'algorithme dans `_ui_shader_asm_annotated/` (DXBC annoté) ; si
   absent, suivre la recette de reconstruction de
   [10_recettes_hlsl_et_shadergraph.md](10_recettes_hlsl_et_shadergraph.md).
5. Reconstruire en Shader Graph **ou** en HLSL avec le squelette de `10`.
6. Respecter les états de rendu (blend, `ZTest`, stencil, keyword) de la fiche.
7. Valider avec le protocole de `10` (rendu de référence, passes, captures).
8. Si une texture/paramètre manque, appliquer le contournement de
   [12_pieges_et_limites.md](12_pieges_et_limites.md).
