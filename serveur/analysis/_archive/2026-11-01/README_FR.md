# Archive du 01/11/2026 — sondes UI shaders et services

Sondes `_tmp_*` utilisées pendant la campagne **shaders UI / services UI** puis
remplacées par les fiches. Elles ne sont pas détruites : elles sont ici pour
reproduire un résultat si une fiche est contestée.

**Comment les réutiliser** : les relire avant de les lancer. Plusieurs codent un
chemin absolu (`E:\Battle Aces (Beta)\...`) et un échantillon d'ids. Leurs
sorties ont été consolidées dans `Documentation/ui_menus/shaders/` (fiches
01–12) et `Documentation/ui_menus/services/` (README + fiches 01–13).

## Sondes déplacées

| Sonde | Question traitée | Résultat consolidé dans |
|---|---|---|
| `_tmp_tmp_inventory.py` | inventaire des matériaux, polices et atlas TMP | `shaders/08_tmp_sdf.md`, `shaders/09_materiaux_et_valeurs.md` |
| `_tmp_tmp_usage.py` | usage des matériaux TMP par prefab | `shaders/08_tmp_sdf.md` |
| `_tmp_loading_tmp.py` | textes TMP de `LoadingScreen` | `shaders/08_tmp_sdf.md` |
| `_tmp_loading_anim.py` | animations de `LoadingScreen` | `shaders/11_animations_et_transitions.md` |
| `_tmp_loading_glow.py` | matériaux `UI_Glow_Menus` de `LoadingScreen` | `shaders/07_ui_glow.md` |
| `_tmp_loading_tree.py` | arbre de `LoadingScreen` | `shaders/07_ui_glow.md` |
| `_tmp_glow_refs.py`, `_tmp_glow_shader.py`, `_tmp_glow_state.py` | références, bits de passe et état de `UI/Glow` | `shaders/07_ui_glow.md` |
| `_tmp_dump_ssu_values.py` | valeurs de matériaux SSU | `shaders/06_ssu_sprite_shaders.md` |
| `_tmp_ssu_layouts.py` | layouts de constant buffers SSU | `shaders/06_ssu_sprite_shaders.md` |
| `_tmp_ssu_materials.py` | liste des matériaux SSU | `shaders/09_materiaux_et_valeurs.md` |
| `_tmp_validate_ssu.py` | contrôle de cohérence des valeurs SSU | `shaders/06_ssu_sprite_shaders.md` |
| `_tmp_cmp_layouts.py` | comparaison de layouts entre variantes | `shaders/12_pieges_et_limites.md` |
| `_tmp_inject_layouts.py`, `_tmp_gen_layout_md.py`, `_tmp_gen_material_table.py` | génération des tableaux de valeurs | `shaders/09_materiaux_et_valeurs.md` |
| `_tmp_shader_check.py` | contrôle des passes HDRP | `shaders/01_pipeline_et_compositing.md` |
| `_tmp_shadergraph_list.py`, `_tmp_shadergraph_inspect.py` | cibles et propriétés des ShaderGraph UI | `shaders/02` à `05` |
| `_tmp_show_asm.py` | extraction d'un chunk DXBC | `shaders/10_recettes_hlsl_et_shadergraph.md` |
| `_tmp_dxbc_test.py` | test de `D3DDisassemble` | `shaders/12_pieges_et_limites.md` |
| `_tmp_blob_dump.py` | décodage de la table de blobs | `shaders/12_pieges_et_limites.md` |
| `_tmp_common.py`, `_tmp_common_add.py` | helpers partagés des sondes précédentes | — |
| `_tmp_analyze.py` | analyse ponctuelle d'un prefab | — |
| `_tmp_dump_screens.py` | couverture des 131 écrans | `shaders/11_animations_et_transitions.md` |
| `_tmp_behaviour_stats.py` | répartition des comportements d'animation | `shaders/11_animations_et_transitions.md` |
| `_tmp_intro_parse.py` | `IntroDirector` | `shaders/11_animations_et_transitions.md` |
| `_tmp_container_stats.py` | statistiques des `UIContainer` | `shaders/11_animations_et_transitions.md` |
| `_tmp_dump_additive.py` | blobs `Additive SSU` | `shaders/06_ssu_sprite_shaders.md` |
| `_tmp_dump_vertex.py` | parameter blobs vertex | `shaders/06_ssu_sprite_shaders.md` |

## Dumps bruts déplacés

Ces fichiers sont des sorties intermédiaires (IL, blobs, layouts, journaux de
scène) sans valeur de preuve directe : les fiches citent les valeurs, pas ces
fichiers.

`_tmp_premenu_il.txt`, `_tmp_loadall_il.txt`, `_tmp_bg_il.txt`,
`_tmp_pool_il.txt`, `_tmp_rgi_TriggerUIFinish.txt`,
`_tmp_rgi_TryToTransit.txt`, `_tmp_rgi_SetupIntroCinematicOnCondition.txt`,
`_tmp_ulo_Create.txt`, `_tmp_ulo_Initialize.txt`, `_tmp_ulo_Release.txt`,
`_tmp_ulo_TransitionIn.txt`, `_tmp_ulo_TransitionOut.txt`,
`_tmp_ulo_UpdateSerializableModel.txt`,
`_tmp_cg.txt`, `_tmp_cg2.txt`, `_tmp_initmap.txt`, `_tmp_ingame_tin.txt`,
`_tmp_joining_update.txt`, `_tmp_loading_main.txt`, `_tmp_loading_tin.txt`,
`_tmp_pjg.txt`, `_tmp_siminit.txt`, `_tmp_simthread.txt`,
`_tmp_parseform.json`, `_tmp_ssu_layouts.txt`, `_tmp_ssu_layout_tables.md`,
`_tmp_tables.md`, `_tmp_portrait_clip.json`, `_tmp_portrait_ps.dxbc`,
`_tmp_one.dxbc`, `_tmp_uiblur.blob`, `_tmp_special_anim.txt`,
`_tmp_popup_ShowSimpleDialog.txt`, `_tmp_popup_HandleShowSimpleDialog.txt`,
`_tmp_popup_HandleShowPurchaseErrorDialog.txt`,
`_tmp_popup_HandleShowServerErrorDialog.txt` (désassemblage du 01/11 : les deux
erreurs passent par `ShowSimpleDialog` → id `89`, prouvé).

## Conservés (sortie citée par une fiche)

| Fichier | Cité par |
|---|---|
| `_tmp_anim_stats.py` + `_tmp_anim_stats.txt` | `shaders/11_animations_et_transitions.md` |
| `_tmp_animator_records.json` | `shaders/11_animations_et_transitions.md` |
| `_tmp_screen_presets.py` + `_tmp_screen_presets.txt` | `shaders/11_animations_et_transitions.md` |
| `_tmp_special_anim.py` + `_tmp_special_anim_utf8.txt` | `shaders/11_animations_et_transitions.md` |

## Sortie superseded

| Élément | Raison |
|---|---|
| `_ui_shader_asm/` (53 fichiers) | première passe de désassemblage, remplacée par `_ui_shader_asm_annotated/` (392 fichiers, annotés). Aucune fiche ne cite le dossier non annoté. |

## Déclencheurs de dialogue (01/11/2026)

Désassemblages et dumps IL qui ont servi à prouver `33`, `35`, `37`, `41` et à
établir que `38`, `43`, `44`, `45`, `75` ne sont pas ouverts :

- `_dis_dlg_shop.txt`, `_dis_dlg2.txt`, `_dis_lootbox.txt`,
  `_dis_purchaselevel.txt`, `_dis_levelup.txt` ;
- `_tmp_dlg_OnClickLegendaryLootBoxDropInfo.txt`,
  `_tmp_dlg_OnClickNormalLootBoxDropInfo.txt`, `_tmp_dlg_OnClickOpenNormalLootBox.txt`,
  `_tmp_dlg_OnClickViewAllSeasonItems.txt`, `_tmp_dlg_OnPurchaseLevelClicked.txt`,
  `_tmp_dlg_ShowChestOpenResultUI.txt`, `_tmp_dlg_OpenOneLootBox.txt`,
  `_tmp_dlg_OpenAllLootBoxes.txt`, `_tmp_dlg_OnSkipButtonClicked.txt`,
  `_tmp_dlg_OnOk.txt`.

Résultat consolidé dans `Documentation/ui_menus/15_dialogues_secondaires.md`
§ 8. Le dump réutilisable `_ui_showuiobject_refs.json` reste dans
`serveur/analysis/` (cité par `10_outils.md`).

## Canvas et pools (01/11/2026)

- `_dis_getcanvasroot.txt` : `switch` natif de `RGameSingleton.GetCanvasRoot`
  (`Popup→0xE8`, `Menu→0xC8`, `Dialog→0xD0`, `Notification→0xF0`,
  `World*→IMenuSceneManager 0xF8`) ;
- `_dis_getpool.txt`, `_dis_getpool_type.txt`, `_dis_pool_init.txt` :
  messages `UIPoolConfig does not exist for ...` et création des deux pools
  dans `UIPoolManager.Init`.

Consolidé dans `Documentation/ui_menus/services/06_...` et `12_...`.

Règle : un dump cité par une fiche garde son producteur (voir
`ui_menus/10_outils.md` §5). C'est pourquoi ces quatre-là restent dans
`serveur/analysis/`.
