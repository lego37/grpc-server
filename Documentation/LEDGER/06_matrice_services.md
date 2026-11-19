# Matrice des services, modules et systèmes

**Colonnes** : `Fiche` = documentation de référence ; `État` = `complet`
(fiche détaillée + recette) / `cartographie` (vue d'ensemble) ; `Template` =
présence des rubriques demandées (C=cartographie, F=flux, D=dépendances,
E=points d'entrée, X=contraintes, T=exemples techniques, R=recette).

Les fiches de domaine restent la **référence** ; cette matrice sert à trouver la
bonne fiche et à voir ce qui manque.

---

## 1. Backend gRPC (11 services)

| Service | Fiche | État | Template |
|---|---|---|---|
| `FrontService` | [`reseau_et_steam/services/01_front_service.md`](../reseau_et_steam/services/01_front_service.md) | complet | C F D E X T R |
| `GameService` | [`…/02_game_service.md`](../reseau_et_steam/services/02_game_service.md) | complet | C F D E X T R |
| `AccountService` | [`…/03_account_service.md`](../reseau_et_steam/services/03_account_service.md) | complet | C F D E X T R |
| `DataService` | [`…/04_data_service.md`](../reseau_et_steam/services/04_data_service.md) | complet | C F D E X T R |
| `DiscoveryService` | [`…/05_discovery_service.md`](../reseau_et_steam/services/05_discovery_service.md) | complet | C F D E X T R |
| `ExternalService` | [`…/06_external_service.md`](../reseau_et_steam/services/06_external_service.md) | complet | C F D E X T R |
| `GameManagerService` | [`…/07_game_manager_service.md`](../reseau_et_steam/services/07_game_manager_service.md) | complet | C F D E X T R |
| `GameManagerInternalGameService` | [`…/08_game_manager_internal_game_service.md`](../reseau_et_steam/services/08_game_manager_internal_game_service.md) | complet | C F D E X T R |
| `MatchmakingService` | [`…/09_matchmaking_service.md`](../reseau_et_steam/services/09_matchmaking_service.md) | complet | C F D E X T R |
| `PartyService` | [`…/10_party_service.md`](../reseau_et_steam/services/10_party_service.md) | complet | C F D E X T R |
| `RewardService` | [`…/11_reward_service.md`](../reseau_et_steam/services/11_reward_service.md) | complet | C F D E X T R |

Contrats générés exhaustifs : [`reseau_et_steam/rgame_generated/annexes/`](../reseau_et_steam/rgame_generated/annexes/README.md).

**Comportement du serveur de référence** (FrontEmu, handler par handler, avec
code) : [`services/12_serveur_de_reference.md`](../reseau_et_steam/services/12_serveur_de_reference.md).

---

## 2. Services UI (13)

| Service | Fiche | État |
|---|---|---|
| Bootstrap / ordre de chargement | [`ui_menus/services/01_bootstrap_et_ordre_de_chargement.md`](../ui_menus/services/01_bootstrap_et_ordre_de_chargement.md) | complet |
| Tables de données | [`…/02_tables_de_donnees.md`](../ui_menus/services/02_tables_de_donnees.md) | complet |
| Addressables / mémoire | [`…/03_addressables_et_memoire.md`](../ui_menus/services/03_addressables_et_memoire.md) | complet |
| Localisation | [`…/04_localisation_service.md`](../ui_menus/services/04_localisation_service.md) | complet |
| `UIPrefabTable` / catalogue | [`…/05_uiprefabtable_et_catalogue.md`](../ui_menus/services/05_uiprefabtable_et_catalogue.md) | complet |
| `UIPoolManager` / pools | [`…/06_uipoolmanager_et_pools.md`](../ui_menus/services/06_uipoolmanager_et_pools.md) | complet |
| `UILifecycleOwner` / ViewModels | [`…/07_uilifecycleowner_et_viewmodels.md`](../ui_menus/services/07_uilifecycleowner_et_viewmodels.md) | complet |
| `UIMenuController` / navigation | [`…/08_uimenucontroller_et_navigation.md`](../ui_menus/services/08_uimenucontroller_et_navigation.md) | complet |
| Flow graph | [`…/09_flow_graph_service.md`](../ui_menus/services/09_flow_graph_service.md) | complet |
| `UIPopupController` / dialogues | [`…/10_uipopupcontroller_et_dialogues.md`](../ui_menus/services/10_uipopupcontroller_et_dialogues.md) | complet |
| `UILoginFlowController` | [`…/11_uiloginflowcontroller.md`](../ui_menus/services/11_uiloginflowcontroller.md) | complet |
| Canvas / rendu | [`…/12_canvas_et_rendu.md`](../ui_menus/services/12_canvas_et_rendu.md) | complet |
| Notifications / postgame | [`…/13_notifications_et_postgame.md`](../ui_menus/services/13_notifications_et_postgame.md) | complet |

**Fonctions runtime UI** (méthode par méthode) : [`ui_menus/fonctions/README.md`](../ui_menus/fonctions/README.md) — pools/prefabs, lifecycle/navigation, popups/login.

---

## 3. Shaders (12 fiches + recettes)

| Famille / sujet | Fiche | État | Recette |
|---|---|---|---|
| Pipeline / compositing | [`shaders/01_pipeline_et_compositing.md`](../ui_menus/shaders/01_pipeline_et_compositing.md) | complet | oui |
| `SG_UiBlur` | [`…/02_sg_ui_blur.md`](../ui_menus/shaders/02_sg_ui_blur.md) | complet | oui |
| `SG_UIHologram` | [`…/03_sg_ui_hologram.md`](../ui_menus/shaders/03_sg_ui_hologram.md) | complet | oui |
| `SG_UI_Portrait` | [`…/04_sg_ui_portrait.md`](../ui_menus/shaders/04_sg_ui_portrait.md) | complet | oui |
| `SG_UiMinimap` | [`…/05_sg_ui_minimap.md`](../ui_menus/shaders/05_sg_ui_minimap.md) | complet | oui |
| `Sprite Shaders Ultimate` | [`…/06_ssu_sprite_shaders.md`](../ui_menus/shaders/06_ssu_sprite_shaders.md) | complet | oui |
| `UI/Glow` | [`…/07_ui_glow.md`](../ui_menus/shaders/07_ui_glow.md) | complet | oui |
| `TMP SDF` | [`…/08_tmp_sdf.md`](../ui_menus/shaders/08_tmp_sdf.md) | complet | oui |
| Matériaux / valeurs | [`…/09_materiaux_et_valeurs.md`](../ui_menus/shaders/09_materiaux_et_valeurs.md) | complet | valeurs |
| Recettes HLSL / ShaderGraph | [`…/10_recettes_hlsl_et_shadergraph.md`](../ui_menus/shaders/10_recettes_hlsl_et_shadergraph.md) | complet | **générique** |
| Animations / transitions | [`…/11_animations_et_transitions.md`](../ui_menus/shaders/11_animations_et_transitions.md) | complet | oui |
| Pièges / limites | [`…/12_pieges_et_limites.md`](../ui_menus/shaders/12_pieges_et_limites.md) | complet | — |

---

## 4. Systèmes de simulation / IA

| Système / module | Fiche | État |
|---|---|---|
| `SystemPathValidation` | [`IA_Navigation_Collisions/04_pathfinding.md`](../IA_Navigation_Collisions/04_pathfinding.md) | complet |
| `SystemPathfind` / `PathfindService` / A* | idem | complet |
| `SystemPathing` + sous-monde (10) | idem | complet |
| `SystemCollision` / composants / événements | [`…/05_collisions.md`](../IA_Navigation_Collisions/05_collisions.md) | complet |
| `SystemLocalSteering` / `PositionUpdate` | `05` + `04` | complet |
| IA native (`AIStep`, `SystemFuzzyInput`) | [`…/01_architecture_ia.md`](../IA_Navigation_Collisions/01_architecture_ia.md) | complet |
| Moteur flou / trapèze | [`…/02_moteur_fuzzy.md`](../IA_Navigation_Collisions/02_moteur_fuzzy.md) | complet |
| Profils / assets IA | [`…/03_profils_et_assets_ia.md`](../IA_Navigation_Collisions/03_profils_et_assets_ia.md) | complet |
| Commandes / authoring | [`…/06_flux_commandes_et_authoring.md`](../IA_Navigation_Collisions/06_flux_commandes_et_authoring.md) | complet |

---

## 5. HDRP / scènes / unités / replays

| Sujet | Fiche | État |
|---|---|---|
| Pile et boot | [`HDRP/01_pile_et_boot.md`](../HDRP/01_pile_et_boot.md) | complet |
| Simulation native | [`…/02_simulation_native.md`](../HDRP/02_simulation_native.md) | complet |
| Scènes et cartes | [`…/03_scenes_et_cartes.md`](../HDRP/03_scenes_et_cartes.md) | complet |
| Unités et données | [`…/04_unites_et_donnees.md`](../HDRP/04_unites_et_donnees.md) | complet |
| Menus et HUD | [`…/05_menus_et_ui.md`](../HDRP/05_menus_et_ui.md) | complet |
| HDRP et rendu | [`…/06_hdrp_et_rendu.md`](../HDRP/06_hdrp_et_rendu.md) | complet |
| Outils | [`…/07_outils.md`](../HDRP/07_outils.md) | complet |
| Replays | [`…/10_replays.md`](../HDRP/10_replays.md) | complet |

---

## 6. Assembly RGame (12 fiches)

`RGame/01` → `12` : identité, cycle de vie/FSM, services, réseau, partie,
données, options, UI, replay, plateforme, debug, échecs/limites. Voir
[`RGame/README.md`](../RGame/README.md).

---

## 7. Synthèse

- **Aucun service sans fiche** dans les 11 services backend et les 13 services UI.
- **Aucune famille de shader sans recette** : 12 fiches + recette générique.
- Les modules IA/pathfinding/collisions sont couverts par 11 fiches + 14 fiches de fonctions + outils.
  Les dépendances et points d'entrée sont explicités dans `IA_Navigation_Collisions/11`.
- Les shaders sont couverts globalement par `shaders_globaux/` (9 fiches,
  729 fichiers / 540 noms / 10 familles) ; les recettes UI détaillées restent
  dans `ui_menus/shaders/`.
- Les points réellement bloqués sont dans
  [`04_points_ouverts.md`](04_points_ouverts.md) (statut `BLOCKER` ou
  `PARTIAL`) ; aucun système natif n'y figure.

---

## 8. Fonctions natives (couche comportement)

Toutes les fiches de systèmes natifs sont **complètes** (rôle, E/S, algorithme,
effets, pseudo-code de réimplémentation, pièges, preuves).

| Fiche | Système | État |
|---|---|---|
| [`fonctions/00_math_fixed.md`](../IA_Navigation_Collisions/fonctions/00_math_fixed.md) | primitives `fmath::Fixed` | **complet** |
| [`fonctions/01_collision_filter.md`](../IA_Navigation_Collisions/fonctions/01_collision_filter.md) | `SystemCollisionFilter::Step` | **complet** |
| [`fonctions/02_position_update.md`](../IA_Navigation_Collisions/fonctions/02_position_update.md) | `SystemPositionUpdate::Step` | **complet** |
| [`fonctions/03_entity_velocity.md`](../IA_Navigation_Collisions/fonctions/03_entity_velocity.md) | `SystemEntityVelocity::Step` | **complet** |
| [`fonctions/04_spatial_clustering.md`](../IA_Navigation_Collisions/fonctions/04_spatial_clustering.md) | `SystemSpatialClustering::Step` | **complet** |
| [`fonctions/06_local_steering.md`](../IA_Navigation_Collisions/fonctions/06_local_steering.md) | `SystemLocalSteering::Step` | **complet** |
| [`fonctions/07_circumvent.md`](../IA_Navigation_Collisions/fonctions/07_circumvent.md) | `SystemCircumventObstacles::Step` | **complet** |
| [`fonctions/08_attack_surround.md`](../IA_Navigation_Collisions/fonctions/08_attack_surround.md) | `SystemAttackSurround::Step` | **complet** |
| [`fonctions/09_circling.md`](../IA_Navigation_Collisions/fonctions/09_circling.md) | `SystemCirclingBehavior::Step` | **complet** |
| [`fonctions/10_area_modifier.md`](../IA_Navigation_Collisions/fonctions/10_area_modifier.md) | `SystemAreaModifier::Step` | **complet** |
| [`fonctions/11_path_validation.md`](../IA_Navigation_Collisions/fonctions/11_path_validation.md) | `SystemPathValidation::Step` | **complet** |
| [`fonctions/12_height.md`](../IA_Navigation_Collisions/fonctions/12_height.md) | `SystemHeight::Step` | **complet** |
| [`fonctions/13_ai_native.md`](../IA_Navigation_Collisions/fonctions/13_ai_native.md) | IA native (`aiprogram.dll`) | **complet** |
| [`fonctions/05_pipeline_mouvement.md`](../IA_Navigation_Collisions/fonctions/05_pipeline_mouvement.md) | ordre du sous-monde | index |

`SystemPathfind`, `SystemPathing`, `SystemCollision` restent détaillés dans
[`04_pathfinding.md`](../IA_Navigation_Collisions/04_pathfinding.md) et
[`05_collisions.md`](../IA_Navigation_Collisions/05_collisions.md) (algorithmes,
graines, layouts, événements).

---

## 9. Fonctions managées `RGame`

Comportement méthode par méthode : [`RGame/fonctions/README.md`](../RGame/fonctions/README.md).

| Fiche | Sous-système | État |
|---|---|---|
| `01_boot_et_init.md` | boot, `RGameSingleton.Init`, `ServiceManager` | **complet** |
| `02_fsm_etats.md` | 14 états FSM | **complet** |
| `03_pont_simulation.md` | `Simulation`, thread, frames | **complet** |
| `04_carte.md` | `MapManager`, `Map` | **complet** |
| `05_reseau_client.md` | front/game integration | **complet** |
| `06_gameplay.md` | 30 systèmes, unités, FOW, sélection, IA | **complet** |
| `07_replay.md` | `Replay`, smoke tests | **complet** |
| `08_donnees_et_progression.md` | `StaticGameData`, tables | **complet** |
| `09_plateforme.md` | Steam, audio, télémétrie | **complet** |

---

## 10. Deck d'unité (14 fiches + 11 fonctions)

Index : [`deck_unite/README.md`](../deck_unite/README.md). Couvre le deck de bout
en bout (modèle, persistance, écrans, sélection, 3D UI, scène Hangar, chargement
des unités 3D). Le **comportement par méthode** est dans
[`deck_unite/fonctions/README.md`](../deck_unite/fonctions/README.md) (11 fiches,
algorithme prouvé + code propre).

| Sujet | Fiche | État | Template |
|---|---|---|---|
| Sources et preuves | [`deck_unite/00`](../deck_unite/00_sources_et_preuves.md) | complet | C F D E X T R |
| Cartographie de la stack | [`.../01_cartographie_stack.md`](../deck_unite/01_cartographie_stack.md) | complet | C F D E X |
| Flux d'exécution S0–S12 | [`.../02_flux_execution.md`](../deck_unite/02_flux_execution.md) | complet | F D E T |
| Modèle de données (`Deck`, flags) | [`.../03_modele_de_donnees.md`](../deck_unite/03_modele_de_donnees.md) | complet | C F D X T R |
| Persistance (`LocalDeckStorage`, TOML, compte) | [`.../04_persistance_et_comptes.md`](../deck_unite/04_persistance_et_comptes.md) | complet | C F D E X T R |
| Sélection / validation des unités | [`.../05_selection_et_validation.md`](../deck_unite/05_selection_et_validation.md) | complet | C F D X T R |
| Écran de deck (`EditDeckScreen`) | [`.../06_ui_edit_deck.md`](../deck_unite/06_ui_edit_deck.md) | complet | C F D E X T R |
| Écran de sélection (`SelectDeckUnitScreen`) | [`.../07_ui_selection_unite.md`](../deck_unite/07_ui_selection_unite.md) | complet | C F D E X T R |
| Aperçu 3D dans l'UI (`3DUnit`, layer 5) | [`.../08_apercu_3d_dans_ui.md`](../deck_unite/08_apercu_3d_dans_ui.md) | complet | C F D E X T R |
| Scène Hangar + `UnitPreviewRT` | [`.../09_scene_hangar_et_preview_rt.md`](../deck_unite/09_scene_hangar_et_preview_rt.md) | complet | C F D E X T R |
| Chargement des unités 3D | [`.../10_chargement_unites_3d.md`](../deck_unite/10_chargement_unites_3d.md) | complet | C F D E X T R |
| Points d'entrée / extensions | [`.../11_points_entree_et_extensions.md`](../deck_unite/11_points_entree_et_extensions.md) | complet | E X |
| Recettes | [`.../12_recettes.md`](../deck_unite/12_recettes.md) | complet | R |
| Pièges et limites | [`.../13_pieges_et_limites.md`](../deck_unite/13_pieges_et_limites.md) | complet | X |
| Vérifications | [`.../14_verifications.md`](../deck_unite/14_verifications.md) | complet | R |
| **Comportement par méthode** | [`.../fonctions/README.md`](../deck_unite/fonctions/README.md) | complet | C F D E X T R |

Points PARTIAL/inférés associés : [`04_points_ouverts.md`](04_points_ouverts.md) §4.

---

## 11. Cosmétiques (15 fiches + 9 fonctions)

Index : [`cosmetiques/README.md`](../cosmetiques/README.md). Couvre le modèle
(slots/labels/items), le loadout, l'écran de sélection, les aperçus, les
couleurs d'armée et les emotes/sprays.

| Sujet | Fiche | État |
|---|---|---|
| Sources et preuves | [`cosmetiques/00`](../cosmetiques/00_sources_et_preuves.md) | complet |
| Cartographie | [`.../01_cartographie_stack.md`](../cosmetiques/01_cartographie_stack.md) | complet |
| Flux C0–C10 | [`.../02_flux_execution.md`](../cosmetiques/02_flux_execution.md) | complet |
| Modèle (slots/labels/items/définitions) | [`.../03_modele_de_donnees.md`](../cosmetiques/03_modele_de_donnees.md) | complet |
| Persistance (loadout 12 slots) | [`.../04_persistance_et_compte.md`](../cosmetiques/04_persistance_et_compte.md) | complet |
| Écran de sélection | [`.../05_ui_selection_cosmetic.md`](../cosmetiques/05_ui_selection_cosmetic.md) | complet |
| Aperçus et scènes | [`.../06_apercu_et_rendu.md`](../cosmetiques/06_apercu_et_rendu.md) | complet |
| Couleurs d'armée | [`.../07_couleurs_d_armee.md`](../cosmetiques/07_couleurs_d_armee.md) | complet |
| Emotes et sprays | [`.../08_emotes_et_sprays.md`](../cosmetiques/08_emotes_et_sprays.md) | complet |
| Collection et entrées | [`.../09_collection_et_entrees.md`](../cosmetiques/09_collection_et_entrees.md) | complet |
| Points d'entrée | [`.../10_points_entree_et_extensions.md`](../cosmetiques/10_points_entree_et_extensions.md) | complet |
| Recettes | [`.../11_recettes.md`](../cosmetiques/11_recettes.md) | complet |
| Pièges et limites | [`.../12_pieges_et_limites.md`](../cosmetiques/12_pieges_et_limites.md) | complet |
| Vérifications | [`.../13_verifications.md`](../cosmetiques/13_verifications.md) | complet |
| Comportement par méthode | [`.../fonctions/README.md`](../cosmetiques/fonctions/README.md) | complet |

Aucun point `PARTIAL` : [`04_points_ouverts.md`](04_points_ouverts.md) §5.

---

## 12. Steam (17 fiches + 5 fonctions)

Index : [`steam/README.md`](../steam/README.md). Couvre l'init, l'auth,
l'inventaire, les générateurs, le craft, l'achat, le Cloud, les amis, la
rich presence, la locale, l'identité, le watermark et les scènes.

| Sujet | Fiche | État |
|---|---|---|
| Sources et preuves | [`steam/00`](../steam/00_sources_et_preuves.md) | complet |
| Cartographie | [`.../01_cartographie_stack.md`](../steam/01_cartographie_stack.md) | complet |
| Init et callbacks | [`.../02_initialisation_et_callbacks.md`](../steam/02_initialisation_et_callbacks.md) | complet |
| Authentification | [`.../03_authentification_et_login.md`](../steam/03_authentification_et_login.md) | complet |
| Inventaire | [`.../04_inventaire_et_entitlements.md`](../steam/04_inventaire_et_entitlements.md) | complet |
| Générateurs | [`.../05_generators_et_lootbox.md`](../steam/05_generators_et_lootbox.md) | complet |
| Craft et doublons | [`.../06_craft_et_doublons.md`](../steam/06_craft_et_doublons.md) | complet |
| Achat et micro-txn | [`.../07_achat_et_microtransactions.md`](../steam/07_achat_et_microtransactions.md) | complet |
| Remote storage | [`.../08_remote_storage.md`](../steam/08_remote_storage.md) | complet |
| Amis / rich presence / join | [`.../09_amis_richpresence_et_join.md`](../steam/09_amis_richpresence_et_join.md) | complet |
| Locale / identité / watermark | [`.../10_locale_identite_watermark.md`](../steam/10_locale_identite_watermark.md) | complet |
| Scènes et chargement | [`.../11_scenes_et_chargement.md`](../steam/11_scenes_et_chargement.md) | complet |
| Points d'entrée | [`.../12_points_entree_et_extensions.md`](../steam/12_points_entree_et_extensions.md) | complet |
| Recettes | [`.../13_recettes.md`](../steam/13_recettes.md) | complet |
| Pièges et limites | [`.../14_pieges_et_limites.md`](../steam/14_pieges_et_limites.md) | complet |
| Vérifications | [`.../15_verifications.md`](../steam/15_verifications.md) | complet |
| Comportement par méthode | [`.../fonctions/README.md`](../steam/fonctions/README.md) | complet |

---

## 13. Warpath (13 fiches + 5 fonctions)

Index : [`warpath/README.md`](../warpath/README.md). Warpath est le nom in-game
du battle pass.

| Sujet | Fiche | État |
|---|---|---|
| Sources et preuves | [`warpath/00`](../warpath/00_sources_et_preuves.md) | complet |
| Cartographie | [`.../01_cartographie_stack.md`](../warpath/01_cartographie_stack.md) | complet |
| Flux d'exécution | [`.../02_flux_execution.md`](../warpath/02_flux_execution.md) | complet |
| Modèle de données | [`.../03_modele_de_donnees.md`](../warpath/03_modele_de_donnees.md) | complet |
| Progression et niveaux | [`.../04_progression_et_niveaux.md`](../warpath/04_progression_et_niveaux.md) | complet |
| Récompenses et claim | [`.../05_recompenses_et_claim.md`](../warpath/05_recompenses_et_claim.md) | complet |
| Premium et achat de niveaux | [`.../06_premium_et_achat_de_niveaux.md`](../warpath/06_premium_et_achat_de_niveaux.md) | complet |
| UI et scènes | [`.../07_ui_et_scenes.md`](../warpath/07_ui_et_scenes.md) | complet |
| Acquisition cosmétiques | [`.../08_acquisition_cosmetiques.md`](../warpath/08_acquisition_cosmetiques.md) | complet |
| Recettes | [`.../09_recettes.md`](../warpath/09_recettes.md) | complet |
| Pièges et limites | [`.../10_pieges_et_limites.md`](../warpath/10_pieges_et_limites.md) | complet |
| Vérifications | [`.../11_verifications.md`](../warpath/11_verifications.md) | complet |
| Comportement par méthode | [`.../fonctions/README.md`](../warpath/fonctions/README.md) | complet |

Implémentation de référence : [`../../serveur/steam_emu/README_FR.md`](../../serveur/steam_emu/README_FR.md)
(31 tests, serveur HTTP, émulation Steam + Warpath).

---

## 14. VFX (16 fiches + 5 fonctions)

Index : [`vfx/README.md`](../vfx/README.md). Couvre le pipeline d'événements,
`VisualEffectManager`/pool, `InstancedVFXSystem`/binders GPU, tracers,
décalques/sprays/emotes, matériaux, VFX UI, assets et scènes.

| Sujet | Fiche | État |
|---|---|---|
| Sources et preuves | [`vfx/00`](../vfx/00_sources_et_preuves.md) | complet |
| Cartographie | [`.../01_cartographie_stack.md`](../vfx/01_cartographie_stack.md) | complet |
| Flux d'exécution | [`.../02_flux_execution.md`](../vfx/02_flux_execution.md) | complet |
| Événements / EventOwner | [`.../03_evenements_et_eventowner.md`](../vfx/03_evenements_et_eventowner.md) | complet |
| `VisualEffectManager` / pool | [`.../04_visual_effect_manager_et_pool.md`](../vfx/04_visual_effect_manager_et_pool.md) | complet |
| Instanced VFX / binders | [`.../05_instanced_vfx_et_binders.md`](../vfx/05_instanced_vfx_et_binders.md) | complet |
| Tracers / projectiles / impacts | [`.../06_tracers_projectiles_et_impacts.md`](../vfx/06_tracers_projectiles_et_impacts.md) | complet |
| Décalques / sprays / emotes | [`.../07_decals_sprays_et_emotes.md`](../vfx/07_decals_sprays_et_emotes.md) | complet |
| Matériaux / shader properties | [`.../08_materiaux_et_shader_properties.md`](../vfx/08_materiaux_et_shader_properties.md) | complet |
| VFX UI / shaders | [`.../09_ui_vfx_et_shaders.md`](../vfx/09_ui_vfx_et_shaders.md) | complet |
| Assets / Addressables | [`.../10_assets_et_addressables.md`](../vfx/10_assets_et_addressables.md) | complet |
| Scènes / chargement | [`.../11_scenes_et_chargement.md`](../vfx/11_scenes_et_chargement.md) | complet |
| Points d'entrée | [`.../12_points_entree_et_extensions.md`](../vfx/12_points_entree_et_extensions.md) | complet |
| Recettes | [`.../13_recettes.md`](../vfx/13_recettes.md) | complet |
| Pièges et limites | [`.../14_pieges_et_limites.md`](../vfx/14_pieges_et_limites.md) | complet |
| Vérifications | [`.../15_verifications.md`](../vfx/15_verifications.md) | complet |
| Comportement par méthode | [`.../fonctions/README.md`](../vfx/fonctions/README.md) | complet |

---

## 15. Systemes de gameplay (9 fiches + 31 systemes + 5 fonctions)

Index : [`systems/README.md`](../systems/README.md). Couvre le contrat
`IGameplaySystem`, l'ordre exact d'`InitSystems`, les boucles, les 31 systemes
enregistres, les 2 non enregistres, les settings et les helpers.

| Sujet | Fiche | Etat |
|---|---|---|
| Sources et preuves | [`systems/00`](../systems/00_sources_et_preuves.md) | complet |
| Cartographie | [`.../01_cartographie_stack.md`](../systems/01_cartographie_stack.md) | complet |
| Contrat et ordre | [`.../02_contrat_et_ordre.md`](../systems/02_contrat_et_ordre.md) | complet |
| Dependances | [`.../03_dependances_et_services.md`](../systems/03_dependances_et_services.md) | complet |
| Points d'entree | [`.../04_points_entree_et_extensions.md`](../systems/04_points_entree_et_extensions.md) | complet |
| Contraintes | [`.../05_contraintes.md`](../systems/05_contraintes.md) | complet |
| Recettes | [`.../06_recettes.md`](../systems/06_recettes.md) | complet |
| Pieges et limites | [`.../07_pieges_et_limites.md`](../systems/07_pieges_et_limites.md) | complet |
| Verifications | [`.../08_verifications.md`](../systems/08_verifications.md) | complet |
| 31 fiches systeme | [`.../services/README.md`](../systems/services/README.md) | complet |
| Systems non enregistres | [`.../services/32_debugdrawsystem.md`](../systems/services/32_debugdrawsystem.md), [`.../33_profilingsystem.md`](../systems/services/33_profilingsystem.md) | complet |
| Settings | [`.../settings/README.md`](../systems/settings/README.md) | complet |
| Comportement par methode | [`.../fonctions/README.md`](../systems/fonctions/README.md) | complet |

---

## 16. Collections et component buffers (14 fiches + 5 fonctions)

Index : [`collections/README.md`](../collections/README.md). Couvre les 77 types
de `Uncapped.Collections` (56) et `Uncapped.Collections.ComponentBuffers` (21) :
sparse sets, sparse data sets, entity IDs versionnés, buffers de composants
indexés par entité, buffers de frame de simulation, sélection d'unités et
structures génériques.

| Sujet | Fiche | État |
|---|---|---|
| Sources et preuves | [`collections/00`](../collections/00_sources_et_preuves.md) | complet |
| Cartographie de la stack | [`.../01_cartographie_stack.md`](../collections/01_cartographie_stack.md) | complet |
| Flux d'exécution | [`.../02_flux_execution.md`](../collections/02_flux_execution.md) | complet |
| Dépendances | [`.../03_dependances.md`](../collections/03_dependances.md) | complet |
| Points d'entrée | [`.../04_points_entree_et_extensions.md`](../collections/04_points_entree_et_extensions.md) | complet |
| Contraintes | [`.../05_contraintes.md`](../collections/05_contraintes.md) | complet |
| Recettes | [`.../06_recettes.md`](../collections/06_recettes.md) | complet |
| Pièges et limites | [`.../07_pieges_et_limites.md`](../collections/07_pieges_et_limites.md) | complet |
| Vérifications | [`.../08_verifications.md`](../collections/08_verifications.md) | complet |
| 14 fiches de service (77 types) | [`.../services/README.md`](../collections/services/README.md) | complet |
| Comportement par méthode | [`.../fonctions/README.md`](../collections/fonctions/README.md) | complet |
| Couverture des 77 types | `_audit_roadmap_types.py Uncapped.Collections Uncapped.Collections.ComponentBuffers` → 77, 0 absent | complet |

---

## 17. Signaux (12 fiches de service + 5 fonctions)

Index : [`signals/README.md`](../signals/README.md). Couvre les **86 types** de
`Uncapped.Signals` + le mécanisme `Uncapped.SignalRouter` : bus typé,
`HandlerCollection<T>`, ordre de distribution, cycle d'abonnement, carte
producteurs/abonnés, signaux morts et génériques.

| Sujet | Fiche | État |
|---|---|---|
| Sources et preuves | [`signals/00`](../signals/00_sources_et_preuves.md) | complet |
| Cartographie de la stack | [`.../01_cartographie_stack.md`](../signals/01_cartographie_stack.md) | complet |
| Flux d'exécution | [`.../02_flux_execution.md`](../signals/02_flux_execution.md) | complet |
| Dépendances | [`.../03_dependances.md`](../signals/03_dependances.md) | complet |
| Points d'entrée | [`.../04_points_entree_et_extensions.md`](../signals/04_points_entree_et_extensions.md) | complet |
| Contraintes | [`.../05_contraintes.md`](../signals/05_contraintes.md) | complet |
| Recettes | [`.../06_recettes.md`](../signals/06_recettes.md) | complet |
| Pièges et limites | [`.../07_pieges_et_limites.md`](../signals/07_pieges_et_limites.md) | complet |
| Vérifications | [`.../08_verifications.md`](../signals/08_verifications.md) | complet |
| 12 fiches de service (86 types) | [`.../services/README.md`](../signals/services/README.md) | complet |
| Comportement par fonction | [`.../fonctions/README.md`](../signals/fonctions/README.md) | complet |
| Couverture des 86 types | `_audit_roadmap_types.py Uncapped.Signals` → 86, 0 absent | complet |

---

## 18. Capacités et combat (12 fiches de service + 6 fonctions)

Index : [`abilities/README.md`](../abilities/README.md). Couvre **118 types**
`Uncapped` + **57 messages** `GamePb` : définitions, configs, groupes, casters,
ciblage, coûts/charges, statuts, commandes, UI.

| Sujet | Fiche | État |
|---|---|---|
| Sources et preuves | [`abilities/00`](../abilities/00_sources_et_preuves.md) | complet |
| Cartographie | [`.../01_cartographie_stack.md`](../abilities/01_cartographie_stack.md) | complet |
| Flux d'exécution | [`.../02_flux_execution.md`](../abilities/02_flux_execution.md) | complet |
| Dépendances | [`.../03_dependances.md`](../abilities/03_dependances.md) | complet |
| Points d'entrée | [`.../04_points_entree_et_extensions.md`](../abilities/04_points_entree_et_extensions.md) | complet |
| Contraintes | [`.../05_contraintes.md`](../abilities/05_contraintes.md) | complet |
| Recettes | [`.../06_recettes.md`](../abilities/06_recettes.md) | complet |
| Pièges et limites | [`.../07_pieges_et_limites.md`](../abilities/07_pieges_et_limites.md) | complet |
| Vérifications | [`.../08_verifications.md`](../abilities/08_verifications.md) | complet |
| Modèle de données | [`.../09_modele_de_donnees.md`](../abilities/09_modele_de_donnees.md) | complet |
| Assets et chargement | [`.../10_assets_et_chargement.md`](../abilities/10_assets_et_chargement.md) | complet |
| Ciblage | [`.../11_ciblage_et_filtres.md`](../abilities/11_ciblage_et_filtres.md) | complet |
| Coûts et charges | [`.../12_couts_charges_et_cooldowns.md`](../abilities/12_couts_charges_et_cooldowns.md) | complet |
| Statuts | [`.../13_statuts_et_modifiers.md`](../abilities/13_statuts_et_modifiers.md) | complet |
| Aptitudes | [`.../14_aptitudes_specifiques.md`](../abilities/14_aptitudes_specifiques.md) | complet |
| 12 fiches de service | [`.../services/README.md`](../abilities/services/README.md) | complet |
| 6 fonctions | [`.../fonctions/README.md`](../abilities/fonctions/README.md) | complet |
| Protos + flatbuffers | [`.../annexes/`](../abilities/annexes/protos.md) | complet |
| Couverture | `_audit_roadmap_types.py --types-file _abilities_types.txt` → 118, 0 absent | complet |

## 36. Packages tiers : usage réel (11 fiches de package + 4 fonctions)

Index : [`packages/README.md`](../packages/README.md). Couvre **82 assemblies**
(35 utilisés, 13 inertes) sur **114 880 `MonoBehaviour`** (114 857 résolus).

| Sujet | Fiche | État |
|---|---|---|
| Sources et preuves | [`packages/00`](../packages/00_sources_et_preuves.md) | complet |
| Inventaire des 82 assemblies | [`.../01_inventaire_packages.md`](../packages/01_inventaire_packages.md) | complet |
| Méthode de preuve (asset + code) | [`.../02_methode_de_preuve.md`](../packages/02_methode_de_preuve.md) | complet |
| Résultats et verdicts | [`.../03_resultats_et_verdicts.md`](../packages/03_resultats_et_verdicts.md) | complet |
| Packages utilisés | [`.../04_packages_utilises.md`](../packages/04_packages_utilises.md) | complet |
| Packages non utilisés | [`.../05_packages_non_utilises.md`](../packages/05_packages_non_utilises.md) | complet |
| Librairies code-seulement | [`.../06_librairies_code_seulement.md`](../packages/06_librairies_code_seulement.md) | complet |
| Recettes | [`.../07_recettes.md`](../packages/07_recettes.md) | complet |
| Pièges et limites | [`.../08_pieges_et_limites.md`](../packages/08_pieges_et_limites.md) | complet |
| Vérifications | [`.../09_verifications.md`](../packages/09_verifications.md) | complet |
| 11 fiches de package | [`.../services/README.md`](../packages/services/README.md) | complet |
| 4 fonctions | [`.../fonctions/README.md`](../packages/fonctions/README.md) | complet |
| Script | `_audit_prefab_scripts.py` -> 114 857/114 880 résolus | complet |

## 37. Types `Uncapped` restants (8 fiches de service, 276 types)

Index : [`uncapped_reste/README.md`](../uncapped_reste/README.md). Couvre les
276 types du namespace catch-all `Uncapped` (7 assemblies) non rattachés aux
lots précédents.

| Sujet | Fiche | État |
|---|---|---|
| Sources et preuves | [`uncapped_reste/00`](../uncapped_reste/00_sources_et_preuves.md) | complet |
| Cartographie + comportements prouvés | [`.../01_cartographie.md`](../uncapped_reste/01_cartographie.md) | complet |
| Recettes | [`.../02_recettes.md`](../uncapped_reste/02_recettes.md) | complet |
| Pièges et limites | [`.../03_pieges_et_limites.md`](../uncapped_reste/03_pieges_et_limites.md) | complet |
| Vérifications | [`.../04_verifications.md`](../uncapped_reste/04_verifications.md) | complet |
| RGame.Util (25) | [`.../services/01_rgame_util.md`](../uncapped_reste/services/01_rgame_util.md) | complet |
| Const + VariableRegister (11) | [`.../services/02`](../uncapped_reste/services/02_const_variableregister.md) | complet |
| Collections + Interfaces (10) | [`.../services/03`](../uncapped_reste/services/03_collections_interfaces.md) | complet |
| Assembly-CSharp (2) | [`.../services/04`](../uncapped_reste/services/04_assembly_csharp.md) | complet |
| RGame A–F (69) | [`.../services/05`](../uncapped_reste/services/05_rgame_a_f.md) | complet |
| RGame G–M (60) | [`.../services/06`](../uncapped_reste/services/06_rgame_g_m.md) | complet |
| RGame N–S (64) | [`.../services/07`](../uncapped_reste/services/07_rgame_n_s.md) | complet |
| RGame T–Z (35) | [`.../services/08`](../uncapped_reste/services/08_rgame_t_z.md) | complet |

---

## 19. Objectifs, FTUE et Proving Grounds (11 fiches de service + 7 fonctions)

Index : [`objectives/README.md`](../objectives/README.md). Couvre **119 types**
`Uncapped.ObjectiveFramework` + **207 assets** (dont 2 StateGraph Visual
Scripting) : définitions, exécution, unités de graphe, UI, popups.

| Sujet | Fiche | État |
|---|---|---|
| Sources et preuves | [`objectives/00`](../objectives/00_sources_et_preuves.md) | complet |
| Cartographie | [`.../01_cartographie_stack.md`](../objectives/01_cartographie_stack.md) | complet |
| Flux d'exécution | [`.../02_flux_execution.md`](../objectives/02_flux_execution.md) | complet |
| Dépendances | [`.../03_dependances.md`](../objectives/03_dependances.md) | complet |
| Points d'entrée | [`.../04_points_entree_et_extensions.md`](../objectives/04_points_entree_et_extensions.md) | complet |
| Contraintes | [`.../05_contraintes.md`](../objectives/05_contraintes.md) | complet |
| Recettes | [`.../06_recettes.md`](../objectives/06_recettes.md) | complet |
| Pièges et limites | [`.../07_pieges_et_limites.md`](../objectives/07_pieges_et_limites.md) | complet |
| Vérifications | [`.../08_verifications.md`](../objectives/08_verifications.md) | complet |
| Modèle de données | [`.../09_modele_de_donnees.md`](../objectives/09_modele_de_donnees.md) | complet |
| Assets et graphes | [`.../10_assets_et_graphes.md`](../objectives/10_assets_et_graphes.md) | complet |
| Cycle de vie | [`.../11_cycle_de_vie_objectif.md`](../objectives/11_cycle_de_vie_objectif.md) | complet |
| Unités de graphe | [`.../12_unites_visual_scripting.md`](../objectives/12_unites_visual_scripting.md) | complet |
| UI et popups | [`.../13_ui_et_popups.md`](../objectives/13_ui_et_popups.md) | complet |
| 11 fiches de service | [`.../services/README.md`](../objectives/services/README.md) | complet |
| 7 fonctions | [`.../fonctions/README.md`](../objectives/fonctions/README.md) | complet |
| Dump des graphes | [`.../annexes/graphes.md`](../objectives/annexes/graphes.md) | complet |
| Couverture | `_audit_roadmap_types.py --types-file _objectives_types.txt` → 119, 0 absent | complet |

---

## 20. Animation, Animancer et événements (8 fiches de service + 5 fonctions)

Index : [`animation/README.md`](../animation/README.md). Couvre **51 types**
`Uncapped` : configs/événements, clips, pont Animancer, timeline, sync,
composants, audio playable.

| Sujet | Fiche | État |
|---|---|---|
| Sources et preuves | [`animation/00`](../animation/00_sources_et_preuves.md) | complet |
| Cartographie | [`.../01_cartographie_stack.md`](../animation/01_cartographie_stack.md) | complet |
| Flux d'exécution | [`.../02_flux_execution.md`](../animation/02_flux_execution.md) | complet |
| Dépendances | [`.../03_dependances.md`](../animation/03_dependances.md) | complet |
| Points d'entrée | [`.../04_points_entree_et_extensions.md`](../animation/04_points_entree_et_extensions.md) | complet |
| Contraintes | [`.../05_contraintes.md`](../animation/05_contraintes.md) | complet |
| Recettes | [`.../06_recettes.md`](../animation/06_recettes.md) | complet |
| Pièges et limites | [`.../07_pieges_et_limites.md`](../animation/07_pieges_et_limites.md) | complet |
| Vérifications | [`.../08_verifications.md`](../animation/08_verifications.md) | complet |
| Modèle de données | [`.../09_modele_de_donnees.md`](../animation/09_modele_de_donnees.md) | complet |
| Pont Animancer | [`.../10_animancer_et_bridge.md`](../animation/10_animancer_et_bridge.md) | complet |
| Événements/timeline | [`.../11_evenements_et_timeline.md`](../animation/11_evenements_et_timeline.md) | complet |
| Composants/audio | [`.../12_composants_et_audio.md`](../animation/12_composants_et_audio.md) | complet |
| 8 fiches de service | [`.../services/README.md`](../animation/services/README.md) | complet |
| 5 fonctions | [`.../fonctions/README.md`](../animation/fonctions/README.md) | complet |
| Annexe Animancer | [`.../annexes/animancer.md`](../animation/annexes/animancer.md) | complet |
| Couverture | `_audit_roadmap_types.py --types-file _anim_types.txt` → 51, 0 absent | complet |

---

## 21. Audio, mixage, announcer et musique (10 fiches de service + 6 fonctions)

Index : [`audio/README.md`](../audio/README.md). Couvre **79 types** `Uncapped` :
conteneurs, collections, playback, canaux, mixage, announcer, musique,
localisation.

| Sujet | Fiche | État |
|---|---|---|
| Sources et preuves | [`audio/00`](../audio/00_sources_et_preuves.md) | complet |
| Cartographie | [`.../01_cartographie_stack.md`](../audio/01_cartographie_stack.md) | complet |
| Flux d'exécution | [`.../02_flux_execution.md`](../audio/02_flux_execution.md) | complet |
| Dépendances | [`.../03_dependances.md`](../audio/03_dependances.md) | complet |
| Points d'entrée | [`.../04_points_entree_et_extensions.md`](../audio/04_points_entree_et_extensions.md) | complet |
| Contraintes | [`.../05_contraintes.md`](../audio/05_contraintes.md) | complet |
| Recettes | [`.../06_recettes.md`](../audio/06_recettes.md) | complet |
| Pièges et limites | [`.../07_pieges_et_limites.md`](../audio/07_pieges_et_limites.md) | complet |
| Vérifications | [`.../08_verifications.md`](../audio/08_verifications.md) | complet |
| Modèle de données | [`.../09_modele_de_donnees.md`](../audio/09_modele_de_donnees.md) | complet |
| Chargement et assets | [`.../10_chargement_et_assets.md`](../audio/10_chargement_et_assets.md) | complet |
| Mixage et canaux | [`.../11_mixage_et_canaux.md`](../audio/11_mixage_et_canaux.md) | complet |
| Announcer et musique | [`.../12_announcer_et_musique.md`](../audio/12_announcer_et_musique.md) | complet |
| Composants et événements | [`.../13_composants_et_evenements.md`](../audio/13_composants_et_evenements.md) | complet |
| 10 fiches de service | [`.../services/README.md`](../audio/services/README.md) | complet |
| 6 fonctions | [`.../fonctions/README.md`](../audio/fonctions/README.md) | complet |
| Couverture | `_audit_roadmap_types.py --types-file _audio_types.txt` → 79, 0 absent | complet |

---

## 22. EntityConfig, données et prédicats (8 fiches de service + 6 fonctions)

Index : [`entity_config/README.md`](../entity_config/README.md). Couvre **89 types**
`Uncapped` + `GamePb` : EntityConfig, valeurs, prédicats, tables, labels,
configuration globale, conversion, définitions.

| Sujet | Fiche | État |
|---|---|---|
| Sources et preuves | [`entity_config/00`](../entity_config/00_sources_et_preuves.md) | complet |
| Cartographie | [`.../01_cartographie_stack.md`](../entity_config/01_cartographie_stack.md) | complet |
| Flux d'exécution | [`.../02_flux_execution.md`](../entity_config/02_flux_execution.md) | complet |
| Dépendances | [`.../03_dependances.md`](../entity_config/03_dependances.md) | complet |
| Points d'entrée | [`.../04_points_entree_et_extensions.md`](../entity_config/04_points_entree_et_extensions.md) | complet |
| Contraintes | [`.../05_contraintes.md`](../entity_config/05_contraintes.md) | complet |
| Recettes | [`.../06_recettes.md`](../entity_config/06_recettes.md) | complet |
| Pièges et limites | [`.../07_pieges_et_limites.md`](../entity_config/07_pieges_et_limites.md) | complet |
| Vérifications | [`.../08_verifications.md`](../entity_config/08_verifications.md) | complet |
| Modèle EntityConfig | [`.../09_modele_entityconfig.md`](../entity_config/09_modele_entityconfig.md) | complet |
| Valeurs et prédicats | [`.../10_valeurs_calculees_et_predicats.md`](../entity_config/10_valeurs_calculees_et_predicats.md) | complet |
| Tables et clés | [`.../11_tables_et_integer_element.md`](../entity_config/11_tables_et_integer_element.md) | complet |
| Conversion | [`.../12_conversion_config.md`](../entity_config/12_conversion_config.md) | complet |
| Définitions | [`.../13_definitions_transverses.md`](../entity_config/13_definitions_transverses.md) | complet |
| Assets | [`.../14_assets_et_chargement.md`](../entity_config/14_assets_et_chargement.md) | complet |
| 8 fiches de service | [`.../services/README.md`](../entity_config/services/README.md) | complet |
| 6 fonctions | [`.../fonctions/README.md`](../entity_config/fonctions/README.md) | complet |
| Couverture | `_audit_roadmap_types.py --types-file _entityconfig_types.txt` → 89, 0 absent | complet |

---

## 23. Fog of War, minimap et volumétrique (6 fiches de service + 5 fonctions)

Index : [`fog_of_war/README.md`](../fog_of_war/README.md). Couvre **33 types**
`Uncapped.FogOfWar` + `Uncapped` + `LQT`.

| Sujet | Fiche | État |
|---|---|---|
| Sources et preuves | [`fog_of_war/00`](../fog_of_war/00_sources_et_preuves.md) | complet |
| Cartographie | [`.../01_cartographie_stack.md`](../fog_of_war/01_cartographie_stack.md) | complet |
| Flux d'exécution | [`.../02_flux_execution.md`](../fog_of_war/02_flux_execution.md) | complet |
| Dépendances | [`.../03_dependances.md`](../fog_of_war/03_dependances.md) | complet |
| Points d'entrée | [`.../04_points_entree_et_extensions.md`](../fog_of_war/04_points_entree_et_extensions.md) | complet |
| Contraintes | [`.../05_contraintes.md`](../fog_of_war/05_contraintes.md) | complet |
| Recettes | [`.../06_recettes.md`](../fog_of_war/06_recettes.md) | complet |
| Pièges et limites | [`.../07_pieges_et_limites.md`](../fog_of_war/07_pieges_et_limites.md) | complet |
| Vérifications | [`.../08_verifications.md`](../fog_of_war/08_verifications.md) | complet |
| FogOfWarManager | [`.../09_fogofwar_manager.md`](../fog_of_war/09_fogofwar_manager.md) | complet |
| Compute de visibilité | [`.../10_visibility_compute.md`](../fog_of_war/10_visibility_compute.md) | complet |
| Overlay et blur | [`.../11_overlay_et_blur.md`](../fog_of_war/11_overlay_et_blur.md) | complet |
| Volumétrique | [`.../12_volumetrique.md`](../fog_of_war/12_volumetrique.md) | complet |
| Minimap | [`.../13_minimap.md`](../fog_of_war/13_minimap.md) | complet |
| Modèle de données | [`.../14_modele_de_donnees.md`](../fog_of_war/14_modele_de_donnees.md) | complet |
| 6 fiches de service | [`.../services/README.md`](../fog_of_war/services/README.md) | complet |
| 5 fonctions | [`.../fonctions/README.md`](../fog_of_war/fonctions/README.md) | complet |
| Couverture | `_audit_roadmap_types.py --types-file _fog_types.txt` → 33, 0 absent | complet |

---

## 24. IA managée, règles et lien natif (6 fiches de service + 5 fonctions)

Index : [`ai_managed/README.md`](../ai_managed/README.md). Couvre **57 types**
`Uncapped.AI` + runtime/authoring.

| Sujet | Fiche | État |
|---|---|---|
| Sources et preuves | [`ai_managed/00`](../ai_managed/00_sources_et_preuves.md) | complet |
| Cartographie | [`.../01_cartographie_stack.md`](../ai_managed/01_cartographie_stack.md) | complet |
| Flux d'exécution | [`.../02_flux_execution.md`](../ai_managed/02_flux_execution.md) | complet |
| Dépendances | [`.../03_dependances.md`](../ai_managed/03_dependances.md) | complet |
| Points d'entrée | [`.../04_points_entree_et_extensions.md`](../ai_managed/04_points_entree_et_extensions.md) | complet |
| Contraintes | [`.../05_contraintes.md`](../ai_managed/05_contraintes.md) | complet |
| Recettes | [`.../06_recettes.md`](../ai_managed/06_recettes.md) | complet |
| Pièges et limites | [`.../07_pieges_et_limites.md`](../ai_managed/07_pieges_et_limites.md) | complet |
| Vérifications | [`.../08_verifications.md`](../ai_managed/08_verifications.md) | complet |
| Modèle de données | [`.../09_modele_de_donnees.md`](../ai_managed/09_modele_de_donnees.md) | complet |
| Règles et organisers | [`.../10_regles_et_organizers.md`](../ai_managed/10_regles_et_organizers.md) | complet |
| Lien natif | [`.../11_lien_natif.md`](../ai_managed/11_lien_natif.md) | complet |
| Runtime | [`.../12_runtime_aiplayer.md`](../ai_managed/12_runtime_aiplayer.md) | complet |
| 6 fiches de service | [`.../services/README.md`](../ai_managed/services/README.md) | complet |
| 5 fonctions | [`.../fonctions/README.md`](../ai_managed/fonctions/README.md) | complet |
| Couverture | `_audit_roadmap_types.py --types-file _ai_types.txt` → 57, 0 absent | complet |

---

## 25. Conditions, exigences et labels (6 fiches de service + 5 fonctions)

Index : [`conditions/README.md`](../conditions/README.md). Couvre **135 types**
`Uncapped` + `Uncapped.Collections`.

| Sujet | Fiche | État |
|---|---|---|
| Sources et preuves | [`conditions/00`](../conditions/00_sources_et_preuves.md) | complet |
| Cartographie | [`.../01_cartographie_stack.md`](../conditions/01_cartographie_stack.md) | complet |
| Flux d'exécution | [`.../02_flux_execution.md`](../conditions/02_flux_execution.md) | complet |
| Dépendances | [`.../03_dependances.md`](../conditions/03_dependances.md) | complet |
| Points d'entrée | [`.../04_points_entree_et_extensions.md`](../conditions/04_points_entree_et_extensions.md) | complet |
| Contraintes | [`.../05_contraintes.md`](../conditions/05_contraintes.md) | complet |
| Recettes | [`.../06_recettes.md`](../conditions/06_recettes.md) | complet |
| Pièges et limites | [`.../07_pieges_et_limites.md`](../conditions/07_pieges_et_limites.md) | complet |
| Vérifications | [`.../08_verifications.md`](../conditions/08_verifications.md) | complet |
| Contrat | [`.../09_contrat_conditions.md`](../conditions/09_contrat_conditions.md) | complet |
| Conditions | [`.../10_conditions_par_domaine.md`](../conditions/10_conditions_par_domaine.md) | complet |
| Labels et caches | [`.../11_labels_et_caches.md`](../conditions/11_labels_et_caches.md) | complet |
| Exigences | [`.../12_exigences_evenement.md`](../conditions/12_exigences_evenement.md) | complet |
| 6 fiches de service | [`.../services/README.md`](../conditions/services/README.md) | complet |
| 5 fonctions | [`.../fonctions/README.md`](../conditions/fonctions/README.md) | complet |
| Couverture | `_audit_roadmap_types.py --types-file _cond_types.txt` → 135, 0 absent | complet |

---

## 26. ViewModels et écrans restants (6 fiches de service + 5 fonctions)

Index : [`ui_vm/README.md`](../ui_vm/README.md). Couvre **202 types**
`Uncapped.UI`.

| Sujet | Fiche | État |
|---|---|---|
| Sources et preuves | [`ui_vm/00`](../ui_vm/00_sources_et_preuves.md) | complet |
| Cartographie | [`.../01_cartographie_stack.md`](../ui_vm/01_cartographie_stack.md) | complet |
| Flux d'exécution | [`.../02_flux_execution.md`](../ui_vm/02_flux_execution.md) | complet |
| Dépendances | [`.../03_dependances.md`](../ui_vm/03_dependances.md) | complet |
| Points d'entrée | [`.../04_points_entree_et_extensions.md`](../ui_vm/04_points_entree_et_extensions.md) | complet |
| Contraintes | [`.../05_contraintes.md`](../ui_vm/05_contraintes.md) | complet |
| Recettes | [`.../06_recettes.md`](../ui_vm/06_recettes.md) | complet |
| Pièges et limites | [`.../07_pieges_et_limites.md`](../ui_vm/07_pieges_et_limites.md) | complet |
| Vérifications | [`.../08_verifications.md`](../ui_vm/08_verifications.md) | complet |
| ViewModels | [`.../09_viewmodels.md`](../ui_vm/09_viewmodels.md) | complet |
| Models et réglages | [`.../10_models_et_reglages.md`](../ui_vm/10_models_et_reglages.md) | complet |
| Binding/convertisseurs | [`.../11_binding_et_convertisseurs.md`](../ui_vm/11_binding_et_convertisseurs.md) | complet |
| Composants/Accessors | [`.../12_composants_ui_et_accessors.md`](../ui_vm/12_composants_ui_et_accessors.md) | complet |
| 6 fiches de service | [`.../services/README.md`](../ui_vm/services/README.md) | complet |
| 5 fonctions | [`.../fonctions/README.md`](../ui_vm/fonctions/README.md) | complet |
| Couverture | `_audit_roadmap_types.py --types-file _uivm_types.txt` → 202, 0 absent | complet |

---

## 27. Carte, caméra et entrées (3 fiches de service + 2 fonctions)

Index : [`world_input/README.md`](../world_input/README.md). Couvre **13 types**
`Uncapped`.

| Sujet | Fiche | État |
|---|---|---|
| Sources et preuves | [`world_input/00`](../world_input/00_sources_et_preuves.md) | complet |
| Carte et marqueurs | [`.../01_carte_et_marqueurs.md`](../world_input/01_carte_et_marqueurs.md) | complet |
| Caméra | [`.../02_camera.md`](../world_input/02_camera.md) | complet |
| Entrées et bindings | [`.../03_entrees_et_bindings.md`](../world_input/03_entrees_et_bindings.md) | complet |
| Dépendances et flux | [`.../04_dependances_et_flux.md`](../world_input/04_dependances_et_flux.md) | complet |
| Recettes | [`.../05_recettes.md`](../world_input/05_recettes.md) | complet |
| Pièges et limites | [`.../06_pieges_et_limites.md`](../world_input/06_pieges_et_limites.md) | complet |
| Vérifications | [`.../07_verifications.md`](../world_input/07_verifications.md) | complet |
| 3 fiches de service | [`.../services/README.md`](../world_input/services/README.md) | complet |
| 2 fonctions | [`.../fonctions/README.md`](../world_input/fonctions/README.md) | complet |
| Couverture | `_audit_roadmap_types.py --types-file _world_types.txt` → 13, 0 absent | complet |

---

## 28. Quêtes, alertes et social (3 fiches de service + 2 fonctions)

Index : [`quests_social/README.md`](../quests_social/README.md). Couvre
**20 types** `Uncapped`.

| Sujet | Fiche | État |
|---|---|---|
| Sources et preuves | [`quests_social/00`](../quests_social/00_sources_et_preuves.md) | complet |
| Quêtes et filtres | [`.../01_quetes_et_filtres.md`](../quests_social/01_quetes_et_filtres.md) | complet |
| Alertes et pings | [`.../02_alertes_et_pings.md`](../quests_social/02_alertes_et_pings.md) | complet |
| Données joueur | [`.../03_donnees_joueur.md`](../quests_social/03_donnees_joueur.md) | complet |
| Dépendances et flux | [`.../04_dependances_et_flux.md`](../quests_social/04_dependances_et_flux.md) | complet |
| Recettes | [`.../05_recettes.md`](../quests_social/05_recettes.md) | complet |
| Pièges et limites | [`.../06_pieges_et_limites.md`](../quests_social/06_pieges_et_limites.md) | complet |
| Vérifications | [`.../07_verifications.md`](../quests_social/07_verifications.md) | complet |
| 3 fiches de service | [`.../services/README.md`](../quests_social/services/README.md) | complet |
| 2 fonctions | [`.../fonctions/README.md`](../quests_social/fonctions/README.md) | complet |
| Couverture | `_audit_roadmap_types.py --types-file _quest_types.txt` -> 20, 0 absent | complet |

---

## 29. Protos secondaires (annexes complétées)

Index : [`reseau_et_steam/rgame_generated/annexes/README.md`](../reseau_et_steam/rgame_generated/annexes/README.md).
Couvre **248 types** sur 9 namespaces secondaires.

| Namespace | Messages | Enums | Oneofs | Services | État |
|---|---:|---:|---:|---:|---|
| `GameManagerPb` | 8 | 0 | 4 | 2 | complet |
| `MatchmakingPb` | 2 | 0 | 2 | 1 | complet |
| `DiscoveryPb` | 4 | 0 | 2 | 1 | complet |
| `PartyPb` | 7 | 0 | 2 | 1 | complet |
| `RewardPb` | 5 | 0 | 2 | 1 | complet |
| `ExternalPb` | 18 | 0 | 4 | 2 | complet |
| `AccountPb` | ~30 | 0 | 2 | 2 | complet |
| `DataPb` | ~45 | 0 | 2 | 1 | complet |
| `BusinessIntelligencePb` | ~35 | 0 | 2 | 1 | complet |

Détail des types : `annexes/<Namespace>.md` section « Inventaire des types ».

---

## 30. Replay et spectateur (2 fiches de service + 2 fonctions)

Index : [`replay/README.md`](../replay/README.md). Couvre **3 types**
`Uncapped`.

| Sujet | Fiche | État |
|---|---|---|
| Sources et preuves | [`replay/00`](../replay/00_sources_et_preuves.md) | complet |
| Spectateur | [`.../01_spectateur.md`](../replay/01_spectateur.md) | complet |
| Replay UI | [`.../02_replay_ui.md`](../replay/02_replay_ui.md) | complet |
| Dépendances et flux | [`.../03_dependances_et_flux.md`](../replay/03_dependances_et_flux.md) | complet |
| Recettes | [`.../04_recettes.md`](../replay/04_recettes.md) | complet |
| Pièges et limites | [`.../05_pieges_et_limites.md`](../replay/05_pieges_et_limites.md) | complet |
| Vérifications | [`.../06_verifications.md`](../replay/06_verifications.md) | complet |
| 2 fiches de service | [`.../services/README.md`](../replay/services/README.md) | complet |
| 2 fonctions | [`.../fonctions/README.md`](../replay/fonctions/README.md) | complet |
| Couverture | `_audit_roadmap_types.py --types-file _replay_types.txt` -> 3, 0 absent | complet |

---

## 31. Assembly-CSharp global (2 fiches de service + 2 fonctions)

Index : [`assembly_csharp/README.md`](../assembly_csharp/README.md). Couvre
**92 types** de `(global)` (13 noms uniques).

| Sujet | Fiche | État |
|---|---|---|
| Sources et preuves | [`assembly_csharp/00`](../assembly_csharp/00_sources_et_preuves.md) | complet |
| Scripts globaux | [`.../01_scripts_globaux.md`](../assembly_csharp/01_scripts_globaux.md) | complet |
| Colorblindness | [`.../02_colorblindness.md`](../assembly_csharp/02_colorblindness.md) | complet |
| Plein écran | [`.../03_fullscreen.md`](../assembly_csharp/03_fullscreen.md) | complet |
| Infrastructure générée | [`.../04_infrastructure_generee.md`](../assembly_csharp/04_infrastructure_generee.md) | complet |
| Dépendances et flux | [`.../05_dependances_et_flux.md`](../assembly_csharp/05_dependances_et_flux.md) | complet |
| Recettes | [`.../06_recettes.md`](../assembly_csharp/06_recettes.md) | complet |
| Pièges et limites | [`.../07_pieges_et_limites.md`](../assembly_csharp/07_pieges_et_limites.md) | complet |
| Vérifications | [`.../08_verifications.md`](../assembly_csharp/08_verifications.md) | complet |
| 2 fiches de service | [`.../services/README.md`](../assembly_csharp/services/README.md) | complet |
| 2 fonctions | [`.../fonctions/README.md`](../assembly_csharp/fonctions/README.md) | complet |
| Couverture | `_audit_roadmap_types.py "(global)"` -> 92, 0 absent | complet |

---

## 32. IE.RichFX (5 fiches de service + 2 fonctions)

Index : [`richfx/README.md`](../richfx/README.md). Couvre **60 types**
(63 occurrences).

| Sujet | Fiche | État |
|---|---|---|
| Sources et preuves | [`richfx/00`](../richfx/00_sources_et_preuves.md) | complet |
| Cartographie | [`.../01_cartographie.md`](../richfx/01_cartographie.md) | complet |
| Bloom et streaks | [`.../02_bloom_et_streaks.md`](../richfx/02_bloom_et_streaks.md) | complet |
| Filtres couleur | [`.../03_filtres_couleur.md`](../richfx/03_filtres_couleur.md) | complet |
| Blur et déformation | [`.../04_blur_et_deformation.md`](../richfx/04_blur_et_deformation.md) | complet |
| Glitch et cadrage | [`.../05_glitch_et_cadrage.md`](../richfx/05_glitch_et_cadrage.md) | complet |
| Gradient et utilitaires | [`.../06_gradient_et_utilitaires.md`](../richfx/06_gradient_et_utilitaires.md) | complet |
| Dépendances et flux | [`.../07_dependances_et_flux.md`](../richfx/07_dependances_et_flux.md) | complet |
| Recettes | [`.../08_recettes.md`](../richfx/08_recettes.md) | complet |
| Pièges et limites | [`.../09_pieges_et_limites.md`](../richfx/09_pieges_et_limites.md) | complet |
| Vérifications | [`.../10_verifications.md`](../richfx/10_verifications.md) | complet |
| 5 fiches de service | [`.../services/README.md`](../richfx/services/README.md) | complet |
| 2 fonctions | [`.../fonctions/README.md`](../richfx/fonctions/README.md) | complet |
| Couverture | `_audit_roadmap_types.py IE.RichFX` -> 63, 0 absent | complet |

---

## 33. Fixed-point et maths (2 fiches de service + 2 fonctions)

Index : [`fixed_point/README.md`](../fixed_point/README.md). Couvre **17 types**
(FixMath 9, FixPointCS 3, FTS 5).

| Sujet | Fiche | État |
|---|---|---|
| Sources et preuves | [`fixed_point/00`](../fixed_point/00_sources_et_preuves.md) | complet |
| Représentation | [`.../01_representation.md`](../fixed_point/01_representation.md) | complet |
| Vecteurs et quaternions | [`.../02_vecteurs_et_quaternions.md`](../fixed_point/02_vecteurs_et_quaternions.md) | complet |
| Fonctions math | [`.../03_fonctions_math.md`](../fixed_point/03_fonctions_math.md) | complet |
| Conversions | [`.../04_conversions.md`](../fixed_point/04_conversions.md) | complet |
| Usage simulation | [`.../05_usage_simulation.md`](../fixed_point/05_usage_simulation.md) | complet |
| Plugins natifs FTS | [`.../06_ftes_native_plugins.md`](../fixed_point/06_ftes_native_plugins.md) | complet |
| Dépendances et flux | [`.../07_dependances_et_flux.md`](../fixed_point/07_dependances_et_flux.md) | complet |
| Recettes | [`.../08_recettes.md`](../fixed_point/08_recettes.md) | complet |
| Pièges et limites | [`.../09_pieges_et_limites.md`](../fixed_point/09_pieges_et_limites.md) | complet |
| Vérifications | [`.../10_verifications.md`](../fixed_point/10_verifications.md) | complet |
| 2 fiches de service | [`.../services/README.md`](../fixed_point/services/README.md) | complet |
| 2 fonctions | [`.../fonctions/README.md`](../fixed_point/fonctions/README.md) | complet |
| Couverture | `_audit_roadmap_types.py FixMath FixPointCS FTS` -> 17, 0 absent | complet |


## 34. Utilitaires et extensions (12 fiches de service + 5 fonctions)

Index : [`utils/README.md`](../utils/README.md). Couvre **48 types**
(`Uncapped.Extensions` 19, `Uncapped.Utils` 4, `Uncapped.Instrumentation` 6,
`Uncapped.FuzzyLogicAI.Debug` 14, `Folder` 4, `FolderInternal` 1).

| Sujet | Fiche | État |
|---|---|---|
| Sources et preuves | [`utils/00`](../utils/00_sources_et_preuves.md) | complet |
| Cartographie de la stack | [`.../01_cartographie_stack.md`](../utils/01_cartographie_stack.md) | complet |
| Flux d'exécution | [`.../02_flux_execution.md`](../utils/02_flux_execution.md) | complet |
| Dépendances | [`.../03_dependances.md`](../utils/03_dependances.md) | complet |
| Points d'entrée et extensions | [`.../04_points_entree_et_extensions.md`](../utils/04_points_entree_et_extensions.md) | complet |
| Contraintes | [`.../05_contraintes.md`](../utils/05_contraintes.md) | complet |
| Recettes | [`.../06_recettes.md`](../utils/06_recettes.md) | complet |
| Pièges et limites | [`.../07_pieges_et_limites.md`](../utils/07_pieges_et_limites.md) | complet |
| Vérifications | [`.../08_verifications.md`](../utils/08_verifications.md) | complet |
| API exhaustive | [`.../09_extensions_api.md`](../utils/09_extensions_api.md) | complet |
| Dossier éditeur `Folder` | [`.../10_dossier_folder_editor.md`](../utils/10_dossier_folder_editor.md) | complet |
| 12 fiches de service | [`.../services/README.md`](../utils/services/README.md) | complet |
| 5 fonctions | [`.../fonctions/README.md`](../utils/fonctions/README.md) | complet |
| Couverture | `_audit_roadmap_types.py Uncapped.Extensions Uncapped.Utils Uncapped.Instrumentation Uncapped.FuzzyLogicAI.Debug Folder FolderInternal` -> 48, 0 absent | complet |


## 35. Intégrations tierces (13 fiches de service + 6 fonctions)

Index : [`integrations/README.md`](../integrations/README.md). Couvre **96 types**
(DOTween/UI tween 24, Bindy base 8, Bindy transformeurs 42, convertisseurs 9,
runtime Doozy 2, WebView 2, TextAnimator 1, Odin 8).

| Sujet | Fiche | État |
|---|---|---|
| Sources et preuves | [`integrations/00`](../integrations/00_sources_et_preuves.md) | complet |
| Cartographie de la stack | [`.../01_cartographie_stack.md`](../integrations/01_cartographie_stack.md) | complet |
| Flux d'exécution | [`.../02_flux_execution.md`](../integrations/02_flux_execution.md) | complet |
| Dépendances | [`.../03_dependances.md`](../integrations/03_dependances.md) | complet |
| Points d'entrée et extensions | [`.../04_points_entree_et_extensions.md`](../integrations/04_points_entree_et_extensions.md) | complet |
| Contraintes | [`.../05_contraintes.md`](../integrations/05_contraintes.md) | complet |
| Recettes | [`.../06_recettes.md`](../integrations/06_recettes.md) | complet |
| Pièges et limites | [`.../07_pieges_et_limites.md`](../integrations/07_pieges_et_limites.md) | complet |
| Vérifications | [`.../08_verifications.md`](../integrations/08_verifications.md) | complet |
| Animancer / SoloAnimation | [`.../09_animancer_et_soloanimation.md`](../integrations/09_animancer_et_soloanimation.md) | complet |
| 13 fiches de service | [`.../services/README.md`](../integrations/services/README.md) | complet |
| 6 fonctions | [`.../fonctions/README.md`](../integrations/fonctions/README.md) | complet |
| Couverture | `_audit_roadmap_types.py …` -> 58 ; `_integ_coverage_check.py` -> 38 ; **96, 0 absent** | complet |








