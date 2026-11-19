# Plan de complétion (checklist vérifiable)

Ce fichier remplace la pratique « renommer un point ouvert en limite ». Chaque
exigence est classée **COMPLETED / PARTIAL / NOT COMPLETED**.

## 1. Exigences du prompt

| # | Exigence | Statut | Preuve |
|---:|---|---|---|
| 1 | Hub global (cartographie, flux, dépendances, points d'entrée, contraintes) | **COMPLETED** | [`../README.md`](../README.md) |
| 2 | Vérifier toutes les documentations | **COMPLETED** | `_check_ui_links.py --root E:\Battle Aces (Beta)\work\Documentation` : **5 216 liens, 0 cassé** ; 718 fichiers `Documentation/`, 0 fence impaire ; `_audit_inference_doc.py` : **0 claim** |
| 3 | Détail par service (backend 11) | **COMPLETED** | `reseau_et_steam/services/01..11` + §10 dépendances/entrées/contraintes + `12_serveur_de_reference.md` (FrontEmu handler par handler). |
| 4 | Détail par service (UI 13) | **COMPLETED** | `ui_menus/services/01..13` + section dépendances/entrées/contraintes |
| 5 | Comportement des fonctions natives (pas seulement l'adresse) | **COMPLETED** | `IA_Navigation_Collisions/fonctions/` : 00 (primitives Fixed) + 01–13 (14 systèmes + IA native), chacun avec rôle, E/S, algorithme, effets, pseudo-code, pièges, preuves. |
| 5b | Comportement des fonctions managées (`RGame` + runtime UI) | **COMPLETED** | `RGame/fonctions/` (9 fiches) + `ui_menus/fonctions/` (3 fiches) : désassemblage annoté. |
| 6 | Recettes pour reproduire n'importe quel shader | **COMPLETED** | `ui_menus/shaders/01..12` + checklist ; 8 familles, DXBC annoté |
| 7 | Documentation fragmentée avec avancement | **COMPLETED** | index par domaine + `fonctions/README.md` + cette checklist |
| 8 | Ne pas répéter les erreurs entre sessions | **COMPLETED** | `LEDGER/00..08` (contrat, journal, erreurs, preuves, points ouverts, cartographie, matrice, plan, inventaire) |

## 2. Points anciennement « limites » — statut réel

| Sujet | Statut | Preuve |
|---|---|---|
| Corps réels de `RGame.dll` | **COMPLETED (méthode)** | l'export = stubs ; le comportement se lit dans `GameAssembly.dll` (Capstone/REA). Ce n'est pas un point ouvert, c'est la source de preuve. |
| 710/728 shaders « factices » | **COMPLETED** | les `.shader` texte sont des aplats ; le code réel est en **DXBC** dans les bundles, décodé pour les 8 familles UI (`shaders/`). Les 710 restants sont des shaders HDRP/Unity internes, hors familles UI. |
| GUID Addressables non résolus | **COMPLETED (64/64 + assets speciaux)** | les 64 `PrefabAsset` des `UnitDefinition_*.asset` : **64** dans `_catalog_guid_path.tsv` (carte regeneree ; `Hunter` → `Hunter_Prefab.prefab`). `_Hologram_Noise` = `scanline_distorted.png` (bundle `c072a1a9...`) ; cockpit = repli `UIMenuCanvas` (scène absente du catalogue). |
| Création de simulation pour un `.rep` | **COMPLETED (chaîne)** | `RGameReplayFileState.TransitionIn` (`0x183DF48B0`) → `RunSmokeTestReplayUpdate` (`0x183DEA020`) ; `ReadyReplayState.Update` (`0x183DDF040`) → `Simulation.CreateGame` à `0x183DDF07D` (`recordFrames = 1`). |
| Corps réel des exports `Sim*` | **COMPLETED** | [`../HDRP/12_exports_simulation.md`](../HDRP/12_exports_simulation.md) : wrapper → lambda → `0x18000EF80` (create), `0x1800105F0` (step), etc. |
| Formule `PlayMode.Spring` | **COMPLETED** | `SpringEasing.Calculate` `0x180934510` décodé (`powf` + `sinf`) ; voir [`../ui_menus/shaders/11_animations_et_transitions.md`](../ui_menus/shaders/11_animations_et_transitions.md) §13.5. |
| Comportement des fonctions managées `RGame` | **COMPLETED** | [`../RGame/fonctions/`](../RGame/fonctions/README.md) : boot/init, FSM, pont `Simulation`, carte, réseau client, gameplay, replay, données, plateforme (désassemblage annoté). |
| Sémantique UI 3D / Doozy / script HDRP | **COMPLETED** | `MenuSceneManager.IsCockpitLoaded` (`0x3B6F910`) ; `SoundEventType.MenuTransition = 19` ; script `1629627135` = MonoBehaviour `RGame.dll` sans champ. |
| Sélecteur retail de replay | **COMPLETED (négatif)** | `ReplayUI` est un overlay ; aucun écran de sélection n'est référencé par le flow graph. |
| Propriétaire de `RewardConnection` | **COMPLETED (les deux)** | front (FrontEmu) ou serveur de jeu ; les deux montages sont documentés dans `services/11`. |
| Frontière `AccountService`/`DataService` | **COMPLETED** | `Account` = session/identité, `Data` = persistance/social (contrats + FrontEmu). |
| Usage debug / A-B | **BLOCKER (externe)** | champs protobuf documentés ; usage retail non observable (backend absent). |
| Noms d'arguments CLI replay | **COMPLETED** | `--ReplayFiles` / `--ReplaySmokeTest` / `--ReplayStartFrame` / `--ReplayEndFrame`, casse exacte ; littéraux `global-metadata.dat` 13952/13954/13955/13951 + `ParseAliases` case-sensitive. |
| `MinObstacleWidthInv` | **COMPLETED** | champ exporté, aucun lecteur runtime. |
| Bits `CollisionFilter` | **COMPLETED** | bits utilisés prouvés ; pas d'enum. |
| Pliage `OperatorMode` / `_Post` | **COMPLETED (authoring)** | `_Post` sans effet retail (1 entrée) ; l'ordre gauche→droite est une convention d'authoring ; les mouvements (steering, pas impulsion) sont désormais décrits dans `fonctions/`. |

## 2b. Deck d'unité (nouveau domaine)

| # | Exigence | Statut | Preuve |
|---:|---|---|---|
| D1 | Modèle du deck (8 unités + 4 capacités, flags) | **COMPLETED** | [`../deck_unite/03_modele_de_donnees.md`](../deck_unite/03_modele_de_donnees.md) |
| D2 | Persistance (TOML `[account] decks`, `LocalDeckStorage`) | **COMPLETED** | [`../deck_unite/04_persistance_et_comptes.md`](../deck_unite/04_persistance_et_comptes.md) + TOML réel |
| D3 | Sélection / validation des unités | **COMPLETED** | [`../deck_unite/05_selection_et_validation.md`](../deck_unite/05_selection_et_validation.md) |
| D4 | Écran de deck et écran de sélection | **COMPLETED** | [`../deck_unite/06`](../deck_unite/06_ui_edit_deck.md), [`../deck_unite/07`](../deck_unite/07_ui_selection_unite.md) |
| D5 | Aperçu 3D dans l'UI (`3DUnit`, layer 5, caméra UI) | **COMPLETED** | [`../deck_unite/08_apercu_3d_dans_ui.md`](../deck_unite/08_apercu_3d_dans_ui.md) |
| D6 | Scène Hangar + `UnitPreviewRT` | **COMPLETED** | [`../deck_unite/09_scene_hangar_et_preview_rt.md`](../deck_unite/09_scene_hangar_et_preview_rt.md) + UnityPy |
| D7 | Chargement des unités 3D (Addressables + pools) | **COMPLETED** | [`../deck_unite/10_chargement_unites_3d.md`](../deck_unite/10_chargement_unites_3d.md) |
| D8 | Recettes et pièges | **COMPLETED** | [`../deck_unite/12`](../deck_unite/12_recettes.md), [`../deck_unite/13`](../deck_unite/13_pieges_et_limites.md) |
| D9 | Formule FOV exacte (`CalculateViewParams`) | **COMPLETED** | [`../deck_unite/09_scene_hangar_et_preview_rt.md`](../deck_unite/09_scene_hangar_et_preview_rt.md) §2.2.1 ; constante `.rdata` `57,29578` |
| D10 | Repli du deck vide (`GetSelectedDeck`) | **COMPLETED** | [`../deck_unite/04_persistance_et_comptes.md`](../deck_unite/04_persistance_et_comptes.md) §3.2 (IL) |
| D11 | Layout réel des 8 slots (`_deck`) | **COMPLETED** | [`../deck_unite/03_modele_de_donnees.md`](../deck_unite/03_modele_de_donnees.md) §2.2 (asset 2022/2026) |
| D12 | Format hexadécimal (`ToHexString`/`LoadFromHexString`) | **COMPLETED** | [`../deck_unite/fonctions/03_serialisation_et_hex.md`](../deck_unite/fonctions/03_serialisation_et_hex.md) |
| D13 | `RenderContextId` + assignation `UnitPreviewRT` | **COMPLETED** | [`../deck_unite/fonctions/08_scene_preview.md`](../deck_unite/fonctions/08_scene_preview.md), [`../deck_unite/09`](../deck_unite/09_scene_hangar_et_preview_rt.md) §4 |
| D14 | Comportement **méthode par méthode** du deck | **COMPLETED** | [`../deck_unite/fonctions/README.md`](../deck_unite/fonctions/README.md) (11 fiches) |
| D15 | Correction grille de sélection (1 ou 2 colonnes) | **COMPLETED** | [`../deck_unite/fonctions/10_ui_selection.md`](../deck_unite/fonctions/10_ui_selection.md) §1.4 |

---

## 2c. Cosmétiques (nouveau domaine)

| # | Exigence | Statut | Preuve |
|---:|---|---|---|
| C1 | Modèle (12 labels, 17 slots, 107 items, définitions/métadonnées) | **COMPLETED** | [`../cosmetiques/03_modele_de_donnees.md`](../cosmetiques/03_modele_de_donnees.md) |
| C2 | Persistance (loadout 12 slots, profil, proto, Steam) | **COMPLETED** | [`../cosmetiques/04_persistance_et_compte.md`](../cosmetiques/04_persistance_et_compte.md) |
| C3 | Écran de sélection (catégories, conteneurs, cartes, filtres) | **COMPLETED** | [`../cosmetiques/05_ui_selection_cosmetic.md`](../cosmetiques/05_ui_selection_cosmetic.md) |
| C4 | Aperçus 2D/3D/vidéo + scènes + RenderTextures | **COMPLETED** | [`../cosmetiques/06_apercu_et_rendu.md`](../cosmetiques/06_apercu_et_rendu.md) |
| C5 | Couleurs d'armée | **COMPLETED** | [`../cosmetiques/07_couleurs_d_armee.md`](../cosmetiques/07_couleurs_d_armee.md) |
| C6 | Emotes/sprays en jeu | **COMPLETED** | [`../cosmetiques/08_emotes_et_sprays.md`](../cosmetiques/08_emotes_et_sprays.md) |
| C7 | Collection et points d'entrée | **COMPLETED** | [`../cosmetiques/09_collection_et_entrees.md`](../cosmetiques/09_collection_et_entrees.md) |
| C8 | Comportement méthode par méthode | **COMPLETED** | [`../cosmetiques/fonctions/README.md`](../cosmetiques/fonctions/README.md) (8 fiches) |
| C9 | Recettes et pièges | **COMPLETED** | [`../cosmetiques/11`](../cosmetiques/11_recettes.md), [`../cosmetiques/12`](../cosmetiques/12_pieges_et_limites.md) |

---

## 2d. Steam (nouveau domaine)

| # | Exigence | Statut | Preuve |
|---:|---|---|---|
| S1 | Cartographie de la stack Steam | **COMPLETED** | [`../steam/01_cartographie_stack.md`](../steam/01_cartographie_stack.md) |
| S2 | Init, callbacks, pompe | **COMPLETED** | [`../steam/02_initialisation_et_callbacks.md`](../steam/02_initialisation_et_callbacks.md) |
| S3 | Auth / ticket / login | **COMPLETED** | [`../steam/03_authentification_et_login.md`](../steam/03_authentification_et_login.md) |
| S4 | Inventaire / entitlements | **COMPLETED** | [`../steam/04_inventaire_et_entitlements.md`](../steam/04_inventaire_et_entitlements.md) |
| S5 | Générateurs / craft / achat | **COMPLETED** | [`../steam/05`](../steam/05_generators_et_lootbox.md), [`06`](../steam/06_craft_et_doublons.md), [`07`](../steam/07_achat_et_microtransactions.md) |
| S6 | Remote storage / Cloud | **COMPLETED** | [`../steam/08_remote_storage.md`](../steam/08_remote_storage.md) |
| S7 | Amis / rich presence / join | **COMPLETED** | [`../steam/09_amis_richpresence_et_join.md`](../steam/09_amis_richpresence_et_join.md) |
| S8 | Locale / identité / watermark | **COMPLETED** | [`../steam/10_locale_identite_watermark.md`](../steam/10_locale_identite_watermark.md) |
| S9 | Scènes et chargement | **COMPLETED** | [`../steam/11_scenes_et_chargement.md`](../steam/11_scenes_et_chargement.md) |
| S10 | Points d'entrée et extensions | **COMPLETED** | [`../steam/12_points_entree_et_extensions.md`](../steam/12_points_entree_et_extensions.md) |
| S11 | Recettes / pièges / vérifications | **COMPLETED** | [`13`](../steam/13_recettes.md), [`14`](../steam/14_pieges_et_limites.md), [`15`](../steam/15_verifications.md) |
| S12 | Comportement par méthode | **COMPLETED** | [`../steam/fonctions/README.md`](../steam/fonctions/README.md) (5 fiches) |
| S13 | Émulation Steam | **COMPLETED** | [`../../serveur/steam_emu/README_FR.md`](../../serveur/steam_emu/README_FR.md) |

---

## 2e. Warpath (nouveau domaine)

| # | Exigence | Statut | Preuve |
|---:|---|---|---|
| W1 | Modèle saison / pass / tracks / paliers | **COMPLETED** | [`../warpath/03_modele_de_donnees.md`](../warpath/03_modele_de_donnees.md) |
| W2 | Flux d'initialisation et de mise à jour | **COMPLETED** | [`../warpath/02_flux_execution.md`](../warpath/02_flux_execution.md) |
| W3 | Progression et calcul des niveaux | **COMPLETED** | [`../warpath/04_progression_et_niveaux.md`](../warpath/04_progression_et_niveaux.md) |
| W4 | Récompenses et claim | **COMPLETED** | [`../warpath/05_recompenses_et_claim.md`](../warpath/05_recompenses_et_claim.md) |
| W5 | Premium et achat de niveaux | **COMPLETED** | [`../warpath/06_premium_et_achat_de_niveaux.md`](../warpath/06_premium_et_achat_de_niveaux.md) |
| W6 | UI et scènes | **COMPLETED** | [`../warpath/07_ui_et_scenes.md`](../warpath/07_ui_et_scenes.md) |
| W7 | Acquisition de cosmétiques | **COMPLETED** | [`../warpath/08_acquisition_cosmetiques.md`](../warpath/08_acquisition_cosmetiques.md) |
| W8 | Recettes / pièges / vérifications | **COMPLETED** | [`09`](../warpath/09_recettes.md), [`10`](../warpath/10_pieges_et_limites.md), [`11`](../warpath/11_verifications.md) |
| W9 | Comportement par méthode | **COMPLETED** | [`../warpath/fonctions/README.md`](../warpath/fonctions/README.md) (5 fiches) |
| W10 | Implémentation de référence | **COMPLETED** | [`../../serveur/steam_emu/README_FR.md`](../../serveur/steam_emu/README_FR.md) |
| W11 | `BattlePassRuntime.Init` résolu (VA + IL) | **COMPLETED** | [`../warpath/00_sources_et_preuves.md`](../warpath/00_sources_et_preuves.md) §2.3 |
| W12 | `UpgradeBattlePassLevel` résolu (négatif : aucune transaction) | **COMPLETED** | [`../warpath/06_premium_et_achat_de_niveaux.md`](../warpath/06_premium_et_achat_de_niveaux.md) §3.5–3.6 |

---

## 2f. VFX (nouveau domaine)

| # | Exigence | Statut | Preuve |
|---:|---|---|---|
| V1 | Pipeline d'événements (`UnitStateEvent`, `EventCollection`, `EventRunner`) | **COMPLETED** | [`../vfx/03_evenements_et_eventowner.md`](../vfx/03_evenements_et_eventowner.md) |
| V2 | `VisualEffectManager` / pool / `ActiveVisualEffect` | **COMPLETED** | [`../vfx/04_visual_effect_manager_et_pool.md`](../vfx/04_visual_effect_manager_et_pool.md) |
| V3 | `InstancedVFXSystem` / binders GPU | **COMPLETED** | [`../vfx/05_instanced_vfx_et_binders.md`](../vfx/05_instanced_vfx_et_binders.md) |
| V4 | Tracers / projectiles / impacts | **COMPLETED** | [`../vfx/06_tracers_projectiles_et_impacts.md`](../vfx/06_tracers_projectiles_et_impacts.md) |
| V5 | Décalques / sprays / emotes | **COMPLETED** | [`../vfx/07_decals_sprays_et_emotes.md`](../vfx/07_decals_sprays_et_emotes.md) |
| V6 | Matériaux / shader properties | **COMPLETED** | [`../vfx/08_materiaux_et_shader_properties.md`](../vfx/08_materiaux_et_shader_properties.md) |
| V7 | VFX UI / shaders | **COMPLETED** | [`../vfx/09_ui_vfx_et_shaders.md`](../vfx/09_ui_vfx_et_shaders.md) |
| V8 | Assets / Addressables (1 098 entrées) | **COMPLETED** | [`../vfx/10_assets_et_addressables.md`](../vfx/10_assets_et_addressables.md) |
| V9 | Scènes / chargement (173 `VisualEffect`) | **COMPLETED** | [`../vfx/11_scenes_et_chargement.md`](../vfx/11_scenes_et_chargement.md) |
| V10 | Recettes / pièges / vérifications | **COMPLETED** | [`13`](../vfx/13_recettes.md), [`14`](../vfx/14_pieges_et_limites.md), [`15`](../vfx/15_verifications.md) |
| V11 | Comportement par méthode | **COMPLETED** | [`../vfx/fonctions/README.md`](../vfx/fonctions/README.md) (5 fiches) |

---

## 2g. Systèmes de gameplay (nouveau domaine)

| # | Exigence | Statut | Preuve |
|---:|---|---|---|
| S1 | Contrat (`IGameplaySystem`, `IUpdateGameSystem`, `ILateUpdateGameSystem`, `IJobUpdate`, `ResetMode`) | **COMPLETED** | [`../systems/02_contrat_et_ordre.md`](../systems/02_contrat_et_ordre.md), [`fonctions/04`](../systems/fonctions/04_contrats_par_interface.md) |
| S2 | Ordre exact d'`InitSystems` (31 systèmes) | **COMPLETED** | [`fonctions/01`](../systems/fonctions/01_initsystems.md) |
| S3 | Boucles (`ProcessUpdate`, `ProcessLateUpdate`, `ResetSystems`, `Dispose`) | **COMPLETED** | [`fonctions/02`](../systems/fonctions/02_boucles.md) |
| S4 | Les 31 systèmes (rôle, champs, flux, dépendances) | **COMPLETED** | [`../systems/services/`](../systems/services/README.md) (31 fiches) |
| S5 | Systèmes non enregistrés (`DebugDraw`, `Profiling`) | **COMPLETED** | [`services/32`](../systems/services/32_debugdrawsystem.md), [`services/33`](../systems/services/33_profilingsystem.md) |
| S6 | Settings (6 classes) | **COMPLETED** | [`../systems/settings/README.md`](../systems/settings/README.md) |
| S7 | Dépendances et matrice service → système | **COMPLETED** | [`../systems/03_dependances_et_services.md`](../systems/03_dependances_et_services.md) |
| S8 | Points d'entrée et extensions | **COMPLETED** | [`../systems/04_points_entree_et_extensions.md`](../systems/04_points_entree_et_extensions.md) |
| S9 | Contraintes (Unity, IL2CPP, Burst, HDRP, threading) | **COMPLETED** | [`../systems/05_contraintes.md`](../systems/05_contraintes.md) |
| S10 | Recettes reproductibles | **COMPLETED** | [`../systems/06_recettes.md`](../systems/06_recettes.md) |
| S11 | Pièges et limites | **COMPLETED** | [`../systems/07_pieges_et_limites.md`](../systems/07_pieges_et_limites.md) |
| S12 | Vérifications exécutables | **COMPLETED** | [`../systems/08_verifications.md`](../systems/08_verifications.md) |
| S13 | Couverture des 105 types | **COMPLETED** | `_audit_roadmap_types.py Uncapped.Systems Uncapped.Systems.Settings` → 105, 0 absent |

---

## 2h. Collections et component buffers (nouveau domaine)

| # | Exigence | Statut | Preuve |
|---:|---|---|---|
| L1 | Cartographie de la stack (77 types, champs, offsets) | **COMPLETED** | [`../collections/01_cartographie_stack.md`](../collections/01_cartographie_stack.md) |
| L2 | Flux d'exécution (création, remplissage, lecture, reset) | **COMPLETED** | [`../collections/02_flux_execution.md`](../collections/02_flux_execution.md) |
| L3 | Dépendances et contrats implicites | **COMPLETED** | [`../collections/03_dependances.md`](../collections/03_dependances.md) |
| L4 | Points d'entrée et extensions | **COMPLETED** | [`../collections/04_points_entree_et_extensions.md`](../collections/04_points_entree_et_extensions.md) |
| L5 | Contraintes (Unity, NativeArray, IL2CPP, threading) | **COMPLETED** | [`../collections/05_contraintes.md`](../collections/05_contraintes.md) |
| L6 | Recettes reproductibles | **COMPLETED** | [`../collections/06_recettes.md`](../collections/06_recettes.md) |
| L7 | Pièges et limites | **COMPLETED** | [`../collections/07_pieges_et_limites.md`](../collections/07_pieges_et_limites.md) |
| L8 | Vérifications exécutables | **COMPLETED** | [`../collections/08_verifications.md`](../collections/08_verifications.md) |
| L9 | 14 fiches de service (77 types) | **COMPLETED** | [`../collections/services/README.md`](../collections/services/README.md) |
| L10 | Comportement par méthode | **COMPLETED** | [`../collections/fonctions/README.md`](../collections/fonctions/README.md) (5 fiches) |
| L11 | Couverture des 77 types | **COMPLETED** | `_audit_roadmap_types.py Uncapped.Collections Uncapped.Collections.ComponentBuffers` → 77, 0 absent |
| L12 | Aucune affirmation « inférée » non prouvée | **COMPLETED** | offsets génériques prouvés par instanciations concrètes ; limites explicites en `04` §5f |

---

## 2i. Signaux (nouveau domaine)

| # | Exigence | Statut | Preuve |
|---:|---|---|---|
| G1 | Cartographie de la stack (86 types + routeur, champs, offsets) | **COMPLETED** | [`../signals/01_cartographie_stack.md`](../signals/01_cartographie_stack.md) |
| G2 | Flux d'exécution (boot, post, distribution, cycle) | **COMPLETED** | [`../signals/02_flux_execution.md`](../signals/02_flux_execution.md) |
| G3 | Dépendances et propriété du bus | **COMPLETED** | [`../signals/03_dependances.md`](../signals/03_dependances.md) |
| G4 | Points d'entrée et extensions | **COMPLETED** | [`../signals/04_points_entree_et_extensions.md`](../signals/04_points_entree_et_extensions.md) |
| G5 | Contraintes (struct/class, boxing, thread, Unity) | **COMPLETED** | [`../signals/05_contraintes.md`](../signals/05_contraintes.md) |
| G6 | Recettes reproductibles | **COMPLETED** | [`../signals/06_recettes.md`](../signals/06_recettes.md) |
| G7 | Pièges et limites | **COMPLETED** | [`../signals/07_pieges_et_limites.md`](../signals/07_pieges_et_limites.md) |
| G8 | Vérifications exécutables | **COMPLETED** | [`../signals/08_verifications.md`](../signals/08_verifications.md) |
| G9 | 12 fiches de service (86 types) | **COMPLETED** | [`../signals/services/README.md`](../signals/services/README.md) |
| G10 | Comportement par fonction (+ carte producteurs/abonnés) | **COMPLETED** | [`../signals/fonctions/README.md`](../signals/fonctions/README.md) (5 fiches) |
| G11 | Couverture des 86 types | **COMPLETED** | `_audit_roadmap_types.py Uncapped.Signals` → 86, 0 absent |
| G12 | Ordre de distribution prouvé (ex-« inféré ») | **COMPLETED** | `HandlerCollection<T>.Handle` `0x1817E67A0` |
| G13 | Aucune affirmation « inférée » non prouvée | **COMPLETED** | 0 « inféré » dans `signals/` ; limites explicites en `07` §3 |

---

## 2j. Capacités et combat (nouveau domaine)

| # | Exigence | Statut | Preuve |
|---:|---|---|---|
| A1 | Cartographie (118 types + enums) | **COMPLETED** | [`../abilities/01_cartographie_stack.md`](../abilities/01_cartographie_stack.md) |
| A2 | Flux d'exécution (asset → commande) | **COMPLETED** | [`../abilities/02_flux_execution.md`](../abilities/02_flux_execution.md) |
| A3 | Dépendances | **COMPLETED** | [`../abilities/03_dependances.md`](../abilities/03_dependances.md) |
| A4 | Points d'entrée et extensions | **COMPLETED** | [`../abilities/04_points_entree_et_extensions.md`](../abilities/04_points_entree_et_extensions.md) |
| A5 | Contraintes (Unity, protobuf, fixed-point) | **COMPLETED** | [`../abilities/05_contraintes.md`](../abilities/05_contraintes.md) |
| A6 | Recettes reproductibles | **COMPLETED** | [`../abilities/06_recettes.md`](../abilities/06_recettes.md) |
| A7 | Pièges et limites | **COMPLETED** | [`../abilities/07_pieges_et_limites.md`](../abilities/07_pieges_et_limites.md) |
| A8 | Vérifications exécutables | **COMPLETED** | [`../abilities/08_verifications.md`](../abilities/08_verifications.md) |
| A9 | Modèle de données + assets | **COMPLETED** | [`../abilities/09`](../abilities/09_modele_de_donnees.md), [`10`](../abilities/10_assets_et_chargement.md) |
| A10 | Ciblage, coûts, statuts, aptitudes | **COMPLETED** | [`../abilities/11`](../abilities/11_ciblage_et_filtres.md) … [`14`](../abilities/14_aptitudes_specifiques.md) |
| A11 | 12 fiches de service + 6 fonctions | **COMPLETED** | [`../abilities/services/README.md`](../abilities/services/README.md), [`fonctions/README.md`](../abilities/fonctions/README.md) |
| A12 | Protos + flatbuffers | **COMPLETED** | [`../abilities/annexes/protos.md`](../abilities/annexes/protos.md) |
| A13 | Couverture des 118 types | **COMPLETED** | `_audit_roadmap_types.py --types-file _abilities_types.txt` → 118, 0 absent |
| A14 | Mapping `CastType` prouvé | **COMPLETED** | `0x18379DF10` |
| A15 | Aucune affirmation inférée | **COMPLETED** | 0 « inféré » dans `abilities/` |

---

## 2k. Objectifs, FTUE et Proving Grounds (nouveau domaine)

| # | Exigence | Statut | Preuve |
|---:|---|---|---|
| O1 | Cartographie (119 types + enums) | **COMPLETED** | [`../objectives/01_cartographie_stack.md`](../objectives/01_cartographie_stack.md) |
| O2 | Flux d'exécution (mission → graphe → objectif) | **COMPLETED** | [`../objectives/02_flux_execution.md`](../objectives/02_flux_execution.md) |
| O3 | Dépendances | **COMPLETED** | [`../objectives/03_dependances.md`](../objectives/03_dependances.md) |
| O4 | Points d'entrée et extensions | **COMPLETED** | [`../objectives/04_points_entree_et_extensions.md`](../objectives/04_points_entree_et_extensions.md) |
| O5 | Contraintes (Unity, Visual Scripting) | **COMPLETED** | [`../objectives/05_contraintes.md`](../objectives/05_contraintes.md) |
| O6 | Recettes reproductibles | **COMPLETED** | [`../objectives/06_recettes.md`](../objectives/06_recettes.md) |
| O7 | Pièges et limites | **COMPLETED** | [`../objectives/07_pieges_et_limites.md`](../objectives/07_pieges_et_limites.md) |
| O8 | Vérifications exécutables | **COMPLETED** | [`../objectives/08_verifications.md`](../objectives/08_verifications.md) |
| O9 | Modèle + assets + graphes | **COMPLETED** | [`../objectives/09`](../objectives/09_modele_de_donnees.md) … [`10`](../objectives/10_assets_et_graphes.md) |
| O10 | Cycle de vie + unités + UI | **COMPLETED** | [`../objectives/11`](../objectives/11_cycle_de_vie_objectif.md) … [`13`](../objectives/13_ui_et_popups.md) |
| O11 | 11 fiches de service + 7 fonctions | **COMPLETED** | [`../objectives/services/README.md`](../objectives/services/README.md), [`../objectives/fonctions/README.md`](../objectives/fonctions/README.md) |
| O12 | Couverture des 119 types | **COMPLETED** | `_audit_roadmap_types.py --types-file _objectives_types.txt` → 119, 0 absent |
| O13 | 207 assets prouvés | **COMPLETED** | `_objectives_assets.py` (fileID + GUID) |
| O14 | Aucune affirmation inférée | **COMPLETED** | 0 « inféré » dans `objectives/` |

---

## 2l. Animation, Animancer et événements (nouveau domaine)

| # | Exigence | Statut | Preuve |
|---:|---|---|---|
| N1 | Cartographie (51 types + enums) | **COMPLETED** | [`../animation/01_cartographie_stack.md`](../animation/01_cartographie_stack.md) |
| N2 | Flux d'exécution (événement → Animancer) | **COMPLETED** | [`../animation/02_flux_execution.md`](../animation/02_flux_execution.md) |
| N3 | Dépendances | **COMPLETED** | [`../animation/03_dependances.md`](../animation/03_dependances.md) |
| N4 | Points d'entrée et extensions | **COMPLETED** | [`../animation/04_points_entree_et_extensions.md`](../animation/04_points_entree_et_extensions.md) |
| N5 | Contraintes (Unity, Animancer) | **COMPLETED** | [`../animation/05_contraintes.md`](../animation/05_contraintes.md) |
| N6 | Recettes reproductibles | **COMPLETED** | [`../animation/06_recettes.md`](../animation/06_recettes.md) |
| N7 | Pièges et limites | **COMPLETED** | [`../animation/07_pieges_et_limites.md`](../animation/07_pieges_et_limites.md) |
| N8 | Vérifications exécutables | **COMPLETED** | [`../animation/08_verifications.md`](../animation/08_verifications.md) |
| N9 | Modèle + pont + événements + composants | **COMPLETED** | [`../animation/09`](../animation/09_modele_de_donnees.md) … [`12`](../animation/12_composants_et_audio.md) |
| N10 | 8 fiches de service + 5 fonctions | **COMPLETED** | [`../animation/services/README.md`](../animation/services/README.md), [`../animation/fonctions/README.md`](../animation/fonctions/README.md) |
| N11 | Couverture des 51 types | **COMPLETED** | `_audit_roadmap_types.py --types-file _anim_types.txt` → 51, 0 absent |
| N12 | Aucune affirmation inférée | **COMPLETED** | 0 « inféré » dans `animation/` |

---

## 2m. Audio, mixage, announcer et musique (nouveau domaine)

| # | Exigence | Statut | Preuve |
|---:|---|---|---|
| O1 | Cartographie (79 types + enums) | **COMPLETED** | [`../audio/01_cartographie_stack.md`](../audio/01_cartographie_stack.md) |
| O2 | Flux d'exécution (init → PlayAudio → pool → canaux) | **COMPLETED** | [`../audio/02_flux_execution.md`](../audio/02_flux_execution.md) |
| O3 | Dépendances | **COMPLETED** | [`../audio/03_dependances.md`](../audio/03_dependances.md) |
| O4 | Points d'entrée et extensions | **COMPLETED** | [`../audio/04_points_entree_et_extensions.md`](../audio/04_points_entree_et_extensions.md) |
| O5 | Contraintes (Unity, pool, canaux) | **COMPLETED** | [`../audio/05_contraintes.md`](../audio/05_contraintes.md) |
| O6 | Recettes reproductibles | **COMPLETED** | [`../audio/06_recettes.md`](../audio/06_recettes.md) |
| O7 | Pièges et limites | **COMPLETED** | [`../audio/07_pieges_et_limites.md`](../audio/07_pieges_et_limites.md) |
| O8 | Vérifications exécutables | **COMPLETED** | [`../audio/08_verifications.md`](../audio/08_verifications.md) |
| O9 | Modèle + assets + mixage + announcer + composants | **COMPLETED** | [`../audio/09`](../audio/09_modele_de_donnees.md) ... [`13`](../audio/13_composants_et_evenements.md) |
| O10 | 10 fiches de service + 6 fonctions | **COMPLETED** | [`../audio/services/README.md`](../audio/services/README.md), [`../audio/fonctions/README.md`](../audio/fonctions/README.md) |
| O11 | Couverture des 79 types | **COMPLETED** | `_audit_roadmap_types.py --types-file _audio_types.txt` → 79, 0 absent |
| O12 | Aucune affirmation inférée | **COMPLETED** | 0 « inféré » dans `audio/` |

---

## 2n. EntityConfig, valeurs, prédicats, tables et conversion (nouveau domaine)

| # | Exigence | Statut | Preuve |
|---:|---|---|---|
| P1 | Cartographie (89 types + enums) | **COMPLETED** | [`../entity_config/01_cartographie_stack.md`](../entity_config/01_cartographie_stack.md) |
| P2 | Flux d'exécution (asset → proto → runtime) | **COMPLETED** | [`../entity_config/02_flux_execution.md`](../entity_config/02_flux_execution.md) |
| P3 | Dépendances | **COMPLETED** | [`../entity_config/03_dependances.md`](../entity_config/03_dependances.md) |
| P4 | Points d'entrée et extensions | **COMPLETED** | [`../entity_config/04_points_entree_et_extensions.md`](../entity_config/04_points_entree_et_extensions.md) |
| P5 | Contraintes (Unity, protobuf, tables) | **COMPLETED** | [`../entity_config/05_contraintes.md`](../entity_config/05_contraintes.md) |
| P6 | Recettes reproductibles | **COMPLETED** | [`../entity_config/06_recettes.md`](../entity_config/06_recettes.md) |
| P7 | Pièges et limites | **COMPLETED** | [`../entity_config/07_pieges_et_limites.md`](../entity_config/07_pieges_et_limites.md) |
| P8 | Vérifications exécutables | **COMPLETED** | [`../entity_config/08_verifications.md`](../entity_config/08_verifications.md) |
| P9 | Modèle + valeurs + tables + conversion + définitions | **COMPLETED** | [`../entity_config/09`](../entity_config/09_modele_entityconfig.md) ... [`14`](../entity_config/14_assets_et_chargement.md) |
| P10 | 8 fiches de service + 6 fonctions | **COMPLETED** | [`../entity_config/services/README.md`](../entity_config/services/README.md), [`../entity_config/fonctions/README.md`](../entity_config/fonctions/README.md) |
| P11 | Couverture des 89 types | **COMPLETED** | `_audit_roadmap_types.py --types-file _entityconfig_types.txt` → 89, 0 absent |
| P12 | Aucune affirmation inférée | **COMPLETED** | 0 « inféré » dans `entity_config/` |

---

## 2o. Fog of War, minimap et volumétrique (nouveau domaine)

| # | Exigence | Statut | Preuve |
|---:|---|---|---|
| Q1 | Cartographie (33 types + enums) | **COMPLETED** | [`../fog_of_war/01_cartographie_stack.md`](../fog_of_war/01_cartographie_stack.md) |
| Q2 | Flux d'exécution (init → tracking → masque → overlay/minimap) | **COMPLETED** | [`../fog_of_war/02_flux_execution.md`](../fog_of_war/02_flux_execution.md) |
| Q3 | Dépendances | **COMPLETED** | [`../fog_of_war/03_dependances.md`](../fog_of_war/03_dependances.md) |
| Q4 | Points d'entrée et extensions | **COMPLETED** | [`../fog_of_war/04_points_entree_et_extensions.md`](../fog_of_war/04_points_entree_et_extensions.md) |
| Q5 | Contraintes (HDRP, compute, buffers) | **COMPLETED** | [`../fog_of_war/05_contraintes.md`](../fog_of_war/05_contraintes.md) |
| Q6 | Recettes reproductibles | **COMPLETED** | [`../fog_of_war/06_recettes.md`](../fog_of_war/06_recettes.md) |
| Q7 | Pièges et limites | **COMPLETED** | [`../fog_of_war/07_pieges_et_limites.md`](../fog_of_war/07_pieges_et_limites.md) |
| Q8 | Vérifications exécutables | **COMPLETED** | [`../fog_of_war/08_verifications.md`](../fog_of_war/08_verifications.md) |
| Q9 | Manager + compute + overlay + volumétrique + minimap | **COMPLETED** | [`../fog_of_war/09`](../fog_of_war/09_fogofwar_manager.md) ... [`14`](../fog_of_war/14_modele_de_donnees.md) |
| Q10 | 6 fiches de service + 5 fonctions | **COMPLETED** | [`../fog_of_war/services/README.md`](../fog_of_war/services/README.md), [`../fog_of_war/fonctions/README.md`](../fog_of_war/fonctions/README.md) |
| Q11 | Couverture des 33 types | **COMPLETED** | `_audit_roadmap_types.py --types-file _fog_types.txt` → 33, 0 absent |
| Q12 | Aucune affirmation inférée | **COMPLETED** | 0 « inféré » dans `fog_of_war/` |

---

## 2p. IA managée, règles et lien natif (nouveau domaine)

| # | Exigence | Statut | Preuve |
|---:|---|---|---|
| R1 | Cartographie (57 types + enums) | **COMPLETED** | [`../ai_managed/01_cartographie_stack.md`](../ai_managed/01_cartographie_stack.md) |
| R2 | Flux d'exécution (profil → règles → natif → input) | **COMPLETED** | [`../ai_managed/02_flux_execution.md`](../ai_managed/02_flux_execution.md) |
| R3 | Dépendances | **COMPLETED** | [`../ai_managed/03_dependances.md`](../ai_managed/03_dependances.md) |
| R4 | Points d'entrée et extensions | **COMPLETED** | [`../ai_managed/04_points_entree_et_extensions.md`](../ai_managed/04_points_entree_et_extensions.md) |
| R5 | Contraintes (flatbuffers, P/Invoke, assets) | **COMPLETED** | [`../ai_managed/05_contraintes.md`](../ai_managed/05_contraintes.md) |
| R6 | Recettes reproductibles | **COMPLETED** | [`../ai_managed/06_recettes.md`](../ai_managed/06_recettes.md) |
| R7 | Pièges et limites | **COMPLETED** | [`../ai_managed/07_pieges_et_limites.md`](../ai_managed/07_pieges_et_limites.md) |
| R8 | Vérifications exécutables | **COMPLETED** | [`../ai_managed/08_verifications.md`](../ai_managed/08_verifications.md) |
| R9 | Données + règles + lien natif + runtime | **COMPLETED** | [`../ai_managed/09`](../ai_managed/09_modele_de_donnees.md) ... [`12`](../ai_managed/12_runtime_aiplayer.md) |
| R10 | 6 fiches de service + 5 fonctions | **COMPLETED** | [`../ai_managed/services/README.md`](../ai_managed/services/README.md), [`../ai_managed/fonctions/README.md`](../ai_managed/fonctions/README.md) |
| R11 | Couverture des 57 types | **COMPLETED** | `_audit_roadmap_types.py --types-file _ai_types.txt` → 57, 0 absent |
| R12 | Aucune affirmation inférée | **COMPLETED** | 0 « inféré » dans `ai_managed/` |

---

## 2q. Conditions, exigences et labels (nouveau domaine)

| # | Exigence | Statut | Preuve |
|---:|---|---|---|
| S1 | Contrat (`IEvaluateContext`, `Condition`) | **COMPLETED** | [`../conditions/09_contrat_conditions.md`](../conditions/09_contrat_conditions.md) |
| S2 | Combineur AND/OR prouvé | **COMPLETED** | `0x183BD1650` |
| S3 | 55 conditions documentées | **COMPLETED** | [`../conditions/10_conditions_par_domaine.md`](../conditions/10_conditions_par_domaine.md) |
| S4 | Labels + caches | **COMPLETED** | [`../conditions/11_labels_et_caches.md`](../conditions/11_labels_et_caches.md) |
| S5 | Exigences d'événement | **COMPLETED** | [`../conditions/12_exigences_evenement.md`](../conditions/12_exigences_evenement.md) |
| S6 | Lien IA natif | **COMPLETED** | `0x183B972B0` |
| S7 | Points d'entrée et recettes | **COMPLETED** | [`../conditions/04`](../conditions/04_points_entree_et_extensions.md), [`../conditions/06`](../conditions/06_recettes.md) |
| S8 | 6 fiches de service + 5 fonctions | **COMPLETED** | [`../conditions/services/README.md`](../conditions/services/README.md), [`../conditions/fonctions/README.md`](../conditions/fonctions/README.md) |
| S9 | Couverture des 135 types | **COMPLETED** | `_audit_roadmap_types.py --types-file _cond_types.txt` → 135, 0 absent |
| S10 | Aucune affirmation inférée | **COMPLETED** | 0 « inféré » dans `conditions/` |

---

## 2r. ViewModels et écrans restants (nouveau domaine)

| # | Exigence | Statut | Preuve |
|---:|---|---|---|
| T1 | Cartographie des 202 types | **COMPLETED** | [`../ui_vm/01_cartographie_stack.md`](../ui_vm/01_cartographie_stack.md) |
| T2 | Flux d'exécution (VM, models, réglages) | **COMPLETED** | [`../ui_vm/02_flux_execution.md`](../ui_vm/02_flux_execution.md) |
| T3 | Dépendances | **COMPLETED** | [`../ui_vm/03_dependances.md`](../ui_vm/03_dependances.md) |
| T4 | Points d'entrée et extensions | **COMPLETED** | [`../ui_vm/04_points_entree_et_extensions.md`](../ui_vm/04_points_entree_et_extensions.md) |
| T5 | Contraintes | **COMPLETED** | [`../ui_vm/05_contraintes.md`](../ui_vm/05_contraintes.md) |
| T6 | Recettes reproductibles | **COMPLETED** | [`../ui_vm/06_recettes.md`](../ui_vm/06_recettes.md) |
| T7 | Pièges et limites | **COMPLETED** | [`../ui_vm/07_pieges_et_limites.md`](../ui_vm/07_pieges_et_limites.md) |
| T8 | Vérifications exécutables | **COMPLETED** | [`../ui_vm/08_verifications.md`](../ui_vm/08_verifications.md) |
| T9 | VMs, models, réglages, binding, composants | **COMPLETED** | [`../ui_vm/09`](../ui_vm/09_viewmodels.md) ... [`12`](../ui_vm/12_composants_ui_et_accessors.md) |
| T10 | 6 fiches de service + 5 fonctions | **COMPLETED** | [`../ui_vm/services/README.md`](../ui_vm/services/README.md), [`../ui_vm/fonctions/README.md`](../ui_vm/fonctions/README.md) |
| T11 | Couverture des 202 types | **COMPLETED** | `_audit_roadmap_types.py --types-file _uivm_types.txt` → 202, 0 absent |
| T12 | Aucune affirmation inférée | **COMPLETED** | 0 « inféré » dans `ui_vm/` |

---

## 2s. Carte, caméra et entrées (nouveau domaine)

| # | Exigence | Statut | Preuve |
|---:|---|---|---|
| U1 | Cartographie (13 types) | **COMPLETED** | [`../world_input/01_carte_et_marqueurs.md`](../world_input/01_carte_et_marqueurs.md) |
| U2 | Flux (carte → événements, entrée → signal) | **COMPLETED** | [`../world_input/04_dependances_et_flux.md`](../world_input/04_dependances_et_flux.md) |
| U3 | Dépendances | **COMPLETED** | [`../world_input/04_dependances_et_flux.md`](../world_input/04_dependances_et_flux.md) |
| U4 | Caméra | **COMPLETED** | [`../world_input/02_camera.md`](../world_input/02_camera.md) |
| U5 | Entrées/bindings | **COMPLETED** | [`../world_input/03_entrees_et_bindings.md`](../world_input/03_entrees_et_bindings.md) |
| U6 | Recettes | **COMPLETED** | [`../world_input/05_recettes.md`](../world_input/05_recettes.md) |
| U7 | Pièges et limites | **COMPLETED** | [`../world_input/06_pieges_et_limites.md`](../world_input/06_pieges_et_limites.md) |
| U8 | Vérifications | **COMPLETED** | [`../world_input/07_verifications.md`](../world_input/07_verifications.md) |
| U9 | 3 services + 2 fonctions | **COMPLETED** | [`../world_input/services/README.md`](../world_input/services/README.md), [`../world_input/fonctions/README.md`](../world_input/fonctions/README.md) |
| U10 | Couverture des 13 types | **COMPLETED** | `_audit_roadmap_types.py --types-file _world_types.txt` → 13, 0 absent |
| U11 | Aucune affirmation inférée | **COMPLETED** | 0 « inféré » dans `world_input/` |

---

## 2t. Quêtes, alertes et social (nouveau domaine)

| # | Exigence | Statut | Preuve |
|---:|---|---|---|
| V1 | Cartographie (20 types) | **COMPLETED** | [`../quests_social/01_quetes_et_filtres.md`](../quests_social/01_quetes_et_filtres.md) |
| V2 | Flux (alertes, quêtes, joueur) | **COMPLETED** | [`../quests_social/04_dependances_et_flux.md`](../quests_social/04_dependances_et_flux.md) |
| V3 | Dépendances | **COMPLETED** | [`../quests_social/04_dependances_et_flux.md`](../quests_social/04_dependances_et_flux.md) |
| V4 | Alertes et pings | **COMPLETED** | [`../quests_social/02_alertes_et_pings.md`](../quests_social/02_alertes_et_pings.md) |
| V5 | Données joueur/social | **COMPLETED** | [`../quests_social/03_donnees_joueur.md`](../quests_social/03_donnees_joueur.md) |
| V6 | Recettes | **COMPLETED** | [`../quests_social/05_recettes.md`](../quests_social/05_recettes.md) |
| V7 | Pièges et limites | **COMPLETED** | [`../quests_social/06_pieges_et_limites.md`](../quests_social/06_pieges_et_limites.md) |
| V8 | Vérifications | **COMPLETED** | [`../quests_social/07_verifications.md`](../quests_social/07_verifications.md) |
| V9 | 3 services + 2 fonctions | **COMPLETED** | [`../quests_social/services/README.md`](../quests_social/services/README.md), [`../quests_social/fonctions/README.md`](../quests_social/fonctions/README.md) |
| V10 | Couverture des 20 types | **COMPLETED** | `_audit_roadmap_types.py --types-file _quest_types.txt` -> 20, 0 absent |
| V11 | Aucune affirmation inférée | **COMPLETED** | 0 « inféré » dans `quests_social/` |

---

## 2u. Protos secondaires (LOT-15)

| # | Exigence | Statut | Preuve |
|---:|---|---|---|
| W1 | Table message/champ/numéro/oneof | **COMPLETED** | annexes `*Pb.md` régénérées |
| W2 | Usage client | **COMPLETED** | section « Usage client » par message |
| W3 | Énumérations oneof | **COMPLETED** | section « Énumérations `oneof` » |
| W4 | Services + RPC | **COMPLETED** | section « Services » |
| W5 | Infrastructure gRPC | **COMPLETED** | section « Infrastructure gRPC » |
| W6 | 9 namespaces à 100 % | **COMPLETED** | `_audit_roadmap_types.py <9 ns>` -> 248, 0 absent |
| W7 | Aucune affirmation inférée | **COMPLETED** | noms proto dérivés marqués `†` ; valeurs par numéro |

---

## 2v. Replay et spectateur (LOT-16)

| # | Exigence | Statut | Preuve |
|---:|---|---|---|
| X1 | Scaling de lecture | **COMPLETED** | `0x183DE1290` |
| X2 | Sélection du joueur spectaté | **COMPLETED** | `SpectatedPlayerOption` |
| X3 | Compteur de spectateurs | **COMPLETED** | `0x183B76E60` |
| X4 | Caméra spectateur | **COMPLETED** | `0x183DDA830` / `0x183DDB200` |
| X5 | 2 services + 2 fonctions | **COMPLETED** | [`../replay/services/README.md`](../replay/services/README.md), [`../replay/fonctions/README.md`](../replay/fonctions/README.md) |
| X6 | Couverture des 3 types | **COMPLETED** | `_replay_types.txt` -> 3, 0 absent |
| X7 | Aucune affirmation inférée | **COMPLETED** | 0 « inféré » dans `replay/` |

---

## 2w. Assembly-CSharp global (LOT-17)

| # | Exigence | Statut | Preuve |
|---:|---|---|---|
| Y1 | Post-process colorblind | **COMPLETED** | `0x1807CE4A0` / `0x1807CE680` |
| Y2 | Sélecteur plein écran | **COMPLETED** | `0x1807CFA50` |
| Y3 | Scripts de scène | **COMPLETED** | `0x1807CEEC0` / `0x1807D03D0` |
| Y4 | Infrastructure générée | **COMPLETED** | `MonoScriptData` / `__StaticArrayInitTypeSize` / `__JobReflectionRegistrationOutput` |
| Y5 | 2 services + 2 fonctions | **COMPLETED** | [`../assembly_csharp/services/README.md`](../assembly_csharp/services/README.md), [`../assembly_csharp/fonctions/README.md`](../assembly_csharp/fonctions/README.md) |
| Y6 | Couverture des 92 types | **COMPLETED** | `_audit_roadmap_types.py "(global)"` -> 92, 0 absent |
| Y7 | Aucune affirmation inférée | **COMPLETED** | 0 « inféré » dans `assembly_csharp/` |

---

## 2x. IE.RichFX (LOT-18)

| # | Exigence | Statut | Preuve |
|---:|---|---|---|
| Z1 | Cartographie (60 types) | **COMPLETED** | [`../richfx/01_cartographie.md`](../richfx/01_cartographie.md) |
| Z2 | Bloom et streaks | **COMPLETED** | [`../richfx/02_bloom_et_streaks.md`](../richfx/02_bloom_et_streaks.md) |
| Z3 | Filtres couleur | **COMPLETED** | [`../richfx/03_filtres_couleur.md`](../richfx/03_filtres_couleur.md) |
| Z4 | Blur et déformation | **COMPLETED** | [`../richfx/04_blur_et_deformation.md`](../richfx/04_blur_et_deformation.md) |
| Z5 | Glitch, cadrage et overlay | **COMPLETED** | [`../richfx/05_glitch_et_cadrage.md`](../richfx/05_glitch_et_cadrage.md) |
| Z6 | Gradient et utilitaires | **COMPLETED** | [`../richfx/06_gradient_et_utilitaires.md`](../richfx/06_gradient_et_utilitaires.md) |
| Z7 | Dépendances/flux/recettes/pièges/vérifs | **COMPLETED** | [`../richfx/07`](../richfx/07_dependances_et_flux.md) ... [`10`](../richfx/10_verifications.md) |
| Z8 | 5 services + 2 fonctions | **COMPLETED** | [`../richfx/services/README.md`](../richfx/services/README.md), [`../richfx/fonctions/README.md`](../richfx/fonctions/README.md) |
| Z9 | Couverture des 60 types | **COMPLETED** | `_audit_roadmap_types.py IE.RichFX` -> 63, 0 absent |
| Z10 | Aucune affirmation inférée | **COMPLETED** | 0 « inféré » dans `richfx/` |

---

## 2y. Fixed-point et maths (LOT-19)

| # | Exigence | Statut | Preuve |
|---:|---|---|---|
| AA1 | Représentation Q16.16 / Q32.32 | **COMPLETED** | [`../fixed_point/01_representation.md`](../fixed_point/01_representation.md) |
| AA2 | Vecteurs et quaternions | **COMPLETED** | [`../fixed_point/02_vecteurs_et_quaternions.md`](../fixed_point/02_vecteurs_et_quaternions.md) |
| AA3 | Fonctions math + approximations | **COMPLETED** | [`../fixed_point/03_fonctions_math.md`](../fixed_point/03_fonctions_math.md) |
| AA4 | Conversions | **COMPLETED** | [`../fixed_point/04_conversions.md`](../fixed_point/04_conversions.md) |
| AA5 | Usage simulation (fixed64) | **COMPLETED** | [`../fixed_point/05_usage_simulation.md`](../fixed_point/05_usage_simulation.md) |
| AA6 | Plugins natifs FTS | **COMPLETED** | [`../fixed_point/06_ftes_native_plugins.md`](../fixed_point/06_ftes_native_plugins.md) |
| AA7 | 2 services + 2 fonctions | **COMPLETED** | [`../fixed_point/services/README.md`](../fixed_point/services/README.md), [`../fixed_point/fonctions/README.md`](../fixed_point/fonctions/README.md) |
| AA8 | Couverture des 17 types | **COMPLETED** | `_audit_roadmap_types.py FixMath FixPointCS FTS` -> 17, 0 absent |
| AA9 | Aucune affirmation inférée | **COMPLETED** | 0 « inféré » dans `fixed_point/` |


## 2z. Utilitaires et extensions (LOT-20)

| # | Exigence | Statut | Preuve |
|---:|---|---|---|
| AB1 | Extensions : tableaux, listes, énumérables | **COMPLETED** | [`../utils/services/01_array_et_listes.md`](../utils/services/01_array_et_listes.md), [`../utils/services/03_enumerables.md`](../utils/services/03_enumerables.md) |
| AB2 | Géométrie et tests de vue | **COMPLETED** | [`../utils/services/02_bounds_et_geometrie.md`](../utils/services/02_bounds_et_geometrie.md) |
| AB3 | GameObject / Transform | **COMPLETED** | [`../utils/services/04_gameobject.md`](../utils/services/04_gameobject.md) |
| AB4 | Maths, hachage, CRC | **COMPLETED** | [`../utils/services/05_mathf_et_hash.md`](../utils/services/05_mathf_et_hash.md) |
| AB5 | Sérialisation JSON et clone | **COMPLETED** | [`../utils/services/06_serialisation_json_deepclone.md`](../utils/services/06_serialisation_json_deepclone.md) |
| AB6 | RefLinq et Timeline | **COMPLETED** | [`../utils/services/07_reflinq_et_timeline.md`](../utils/services/07_reflinq_et_timeline.md) |
| AB7 | Listener stacks | **COMPLETED** | [`../utils/services/08_listeners.md`](../utils/services/08_listeners.md) |
| AB8 | Profilage (`ProfilerTimings`) | **COMPLETED** | [`../utils/services/09_profilertimings.md`](../utils/services/09_profilertimings.md) |
| AB9 | Débogage IA floue (14 types + assets) | **COMPLETED** | [`../utils/services/10_fuzzy_debug.md`](../utils/services/10_fuzzy_debug.md) |
| AB10 | Cosmétiques, joueurs, jobs | **COMPLETED** | [`../utils/services/11_cosmetic_pb_jobs.md`](../utils/services/11_cosmetic_pb_jobs.md) |
| AB11 | Éditeur `Folder` | **COMPLETED** | [`../utils/10_dossier_folder_editor.md`](../utils/10_dossier_folder_editor.md), [`../utils/services/12_folder_editor.md`](../utils/services/12_folder_editor.md) |
| AB12 | 12 services + 5 fonctions + 11 transverses | **COMPLETED** | [`../utils/README.md`](../utils/README.md) |
| AB13 | Couverture des 48 types | **COMPLETED** | `_audit_roadmap_types.py … Folder FolderInternal` -> 48, 0 absent |
| AB14 | Liens et fences | **COMPLETED** | `_check_ui_links.py` broken 0 ; `_check_fences.py` odd_fences 0 |
| AB15 | Points résiduels délimités (3) | **COMPLETED** | [`04_points_ouverts.md`](04_points_ouverts.md) §5decies |


## 2aa. Intégrations tierces (LOT-21)

| # | Exigence | Statut | Preuve |
|---:|---|---|---|
| AC1 | Tweening DOTween (cœur, données, cibles) | **COMPLETED** | [`../integrations/services/01_uitween_core.md`](../integrations/services/01_uitween_core.md), [`02`](../integrations/services/02_uitween_data.md), [`03`](../integrations/services/03_uitween_targets.md) |
| AC2 | Binding Bindy (base + lifecycle) | **COMPLETED** | [`../integrations/services/04_bindy_binding.md`](../integrations/services/04_bindy_binding.md) |
| AC3 | 42 transformeurs Bindy | **COMPLETED** | [`05`](../integrations/services/05_bindy_transformers_boolean.md), [`06`](../integrations/services/06_bindy_transformers_enum.md), [`07`](../integrations/services/07_bindy_transformers_intkey_int.md), [`08`](../integrations/services/08_bindy_transformers_string_time.md) |
| AC4 | 9 convertisseurs implicites | **COMPLETED** | [`../integrations/services/09_bindy_converters.md`](../integrations/services/09_bindy_converters.md) |
| AC5 | WebView Vuplex (conformité KR) | **COMPLETED** | [`../integrations/services/10_webview_vuplex.md`](../integrations/services/10_webview_vuplex.md) |
| AC6 | TextAnimator Febucci (emotes) | **COMPLETED** | [`../integrations/services/11_textanimator_febucci.md`](../integrations/services/11_textanimator_febucci.md) |
| AC7 | Runtime Doozy | **COMPLETED** | [`../integrations/services/12_doozy_runtime.md`](../integrations/services/12_doozy_runtime.md) |
| AC8 | Attributs Odin (éditeur) | **COMPLETED** | [`../integrations/services/13_odin_sirenix.md`](../integrations/services/13_odin_sirenix.md) |
| AC9 | Animancer / SoloAnimation | **COMPLETED** | [`../integrations/09_animancer_et_soloanimation.md`](../integrations/09_animancer_et_soloanimation.md) |
| AC10 | 13 services + 6 fonctions + 10 transverses | **COMPLETED** | [`../integrations/README.md`](../integrations/README.md) |
| AC11 | Couverture des 96 types | **COMPLETED** | audit 58 + `_integ_coverage_check.py` 38 → **96, 0 absent** |
| AC12 | Liens et fences | **COMPLETED** | `broken 0` ; `odd_fences 0` |
| AC13 | Points résiduels délimités (3) | **COMPLETED** | [`04_points_ouverts.md`](04_points_ouverts.md) §5undecies |


## 2ab. Packages tiers : usage réel (LOT-22)

| # | Exigence | Statut | Preuve |
|---:|---|---|---|
| AD1 | Inventaire des 82 assemblies (version, #classes, nature) | **COMPLETED** | [`../packages/01_inventaire_packages.md`](../packages/01_inventaire_packages.md) |
| AD2 | Méthode de preuve asset (PPtr → MonoScript) | **COMPLETED** | [`../packages/02_methode_de_preuve.md`](../packages/02_methode_de_preuve.md) |
| AD3 | Résolution inter-bundle | **COMPLETED** | 853 références résolues après coup |
| AD4 | Preuve code (types uniques cités) | **COMPLETED** | `_lot22_asm_refs.py` |
| AD5 | `MagicaClothV2` utilisé | **COMPLETED** | 21 composants sur Kraken / RecallShocker |
| AD6 | `Flexalon` utilisé | **COMPLETED** | 1 253 composants |
| AD7 | `VolumetricWarFogRuntime` utilisé | **COMPLETED** | 12 composants + code |
| AD8 | `ALINE`, `MEC`, `Tommy`, Steamworks utilisés (code) | **COMPLETED** | types cités |
| AD9 | Packages inertes prouvés | **COMPLETED** | 0 composant **et** 0 type : [`../packages/05`](../packages/05_packages_non_utilises.md) |
| AD10 | Documents : 10 transverses + 11 services + 4 fonctions | **COMPLETED** | [`../packages/README.md`](../packages/README.md) |
| AD11 | 23 références non résolues expliquées | **COMPLETED** | 21 `{0,0}` + 2 *builtin* |
| AD12 | Liens et fences | **COMPLETED** | `broken 0` ; `odd_fences 0` |


## 2ac. Types `Uncapped` restants (LOT-23)

| # | Exigence | Statut | Preuve |
|---:|---|---|---|
| AE1 | Inventaire des 276 types (déclaration, champs+offset, membres) | **COMPLETED** | `serveur/analysis/_lot23_inventory.json` |
| AE2 | 8 fiches de service générées, 276 types couverts | **COMPLETED** | [`../uncapped_reste/services/README.md`](../uncapped_reste/services/README.md) |
| AE3 | Comportements prouvés (AudioUtil, BitOperations) | **COMPLETED** | [`../uncapped_reste/01_cartographie.md`](../uncapped_reste/01_cartographie.md) §3 |
| AE4 | Types sans `il2cpp.json` expliqués (inlinés) | **COMPLETED** | [`../uncapped_reste/03_pieges_et_limites.md`](../uncapped_reste/03_pieges_et_limites.md) §3 |
| AE5 | Couverture `Uncapped` à 100 % | **COMPLETED** | `_audit_doc_coverage.py` : plus aucun type `Uncapped` absent |
| AE6 | 44 types restants classés hors périmètre avec preuve | **COMPLETED** | [`09_roadmap_documentation.md`](09_roadmap_documentation.md) §13 |

---

## 2ad. Pont d'inventaire Steam natif (2026-11-09)

| # | Exigence | Statut | Preuve |
|---:|---|---|---|
| AF1 | Clé d'entitlement = `itemdefid` prouvée | **COMPLETED** | `EntitlementConfig.get_Key` `0x183E76280` |
| AF2 | `k_iCallback` de `SteamInventoryFullUpdate_t` prouvé | **COMPLETED** | `0x125D` (`4701`), `get_CallbackType` `0x180AC2F90` |
| AF3 | Cause du blocage de login identifiée | **COMPLETED** | dispatch **manuel** ; callback absent → `HasReceivedFirstInventoryUpdate` jamais posé |
| AF4 | `GetResultItems(NULL) -> true` | **COMPLETED** | sinon `ItemCount = 0` |
| AF5 | Proxy natif : 17 exports + 2 `ManualDispatch` | **COMPLETED** | `relay/shim/src/proxy.c` ; build 1 065 exports + probe OK |
| AF6 | Clés des cosmétiques (74) | **COMPLETED** | `_entitlements_cosmetics.py` (2026 + revérif retail) |
| AF7 | Clés des unités (46) | **COMPLETED** | `_entitlements_units.py` ; `UnitDefinition + 0x140` |
| AF8 | Clés de monnaie (2) | **COMPLETED** | `ToEntitlement` `0x183E7AC60` (identité) |
| AF9 | Inventaire servi : 122 itemdefs | **COMPLETED** | `inventory loaded: 122 item(s)` |
| AF10 | Déblocage mesuré en jeu | **COMPLETED** | Frida `ba_unlock.js` : `GetUnitUnlockedFlags` **90/90 `Owned`**, `firstUpdate 0→1` |
| AF11 | Login aboutit | **COMPLETED** | `[Front] FinalizeLoginResponse Login successful!` |
| AF12 | Recette reproductible | **COMPLETED** | [`../steam/16_pont_inventaire_steam.md`](../steam/16_pont_inventaire_steam.md) §8.3 |
| AF13 | Limites consignées | **COMPLETED** | `steam/16` §8.6 ; `04` §5b |
| AF14 | Bundles/generators retail : existence tranchée | **COMPLETED (négatif)** | `steam/16` §8.7 : export 0 `EntitlementDefinition`, Addressables 0, runtime 49 tables sans `EntitlementTable` (`ba_enttable.js`) ; boutique mock (`_shop_entitlements_check.py` : 2/10, 0 bundle/generator) |
| AF15 | `EntitlementCache` rempli (boutique/collection) | **COMPLETED** | `GetItemDefinitionIDs(NULL) -> true` + callback 4702 ; **126 clés** (`ba_entcache.js`) |
| AF16 | Entrées de la boutique mock résolvables | **COMPLETED** | 4 entrées mock (`12, 13, 14, 25`) servies en `type=Bundle` de monnaie ; `_shop_entitlements_check.py` : 10/10 résolvables (`steam/16` §8.7) |

---

## 2ae. Stack Steam native (2026-11-09)

| # | Exigence | Statut | Preuve |
|---:|---|---|---|
| AG1 | Cartographie (couches, types, offsets, VAs) | **COMPLETED** | [`../steam_stack/01_cartographie_stack.md`](../steam_stack/01_cartographie_stack.md) |
| AG2 | Flux d'exécution (boot → login → inventaire → définitions → UI) | **COMPLETED** | [`../steam_stack/02_flux_execution.md`](../steam_stack/02_flux_execution.md) |
| AG3 | Dépendances et ordre | **COMPLETED** | [`../steam_stack/03_dependances.md`](../steam_stack/03_dependances.md) |
| AG4 | Points d'entrée et extensions | **COMPLETED** | [`../steam_stack/04_points_entree_et_extensions.md`](../steam_stack/04_points_entree_et_extensions.md) |
| AG5 | Contraintes (ABI, IL2CPP, encodages, threads) | **COMPLETED** | [`../steam_stack/05_contraintes.md`](../steam_stack/05_contraintes.md) |
| AG6 | Recettes reproductibles | **COMPLETED** | [`../steam_stack/06_recettes.md`](../steam_stack/06_recettes.md) |
| AG7 | Pièges et limites | **COMPLETED** | [`../steam_stack/07_pieges_et_limites.md`](../steam_stack/07_pieges_et_limites.md) |
| AG8 | Vérifications exécutables | **COMPLETED** | [`../steam_stack/08_verifications.md`](../steam_stack/08_verifications.md) |
| AG9 | 10 fiches de service | **COMPLETED** | [`../steam_stack/services/README.md`](../steam_stack/services/README.md) |
| AG10 | 4 fiches de fonction | **COMPLETED** | [`../steam_stack/fonctions/README.md`](../steam_stack/fonctions/README.md) |
 **COMPLETED** | ids `12,13,14,25` émis (reconstruction marquée) ; `_shop_entitlements_check.py` → **10/10** |









---

## 2af. Stack du jeu, par service (2026-11-09)

| # | Exigence | Statut | Preuve |
|---:|---|---|---|
| AH1 | Sources et méthode | **COMPLETED** | [`../stack/00_sources_et_preuves.md`](../stack/00_sources_et_preuves.md) |
| AH2 | Boot et chargement (ordre, VAs) | **COMPLETED** | [`../stack/01_boot_et_chargement.md`](../stack/01_boot_et_chargement.md) |
| AH3 | Transport et services (gRPC, configs) | **COMPLETED** | [`../stack/02_transport_et_services.md`](../stack/02_transport_et_services.md) |
| AH4 | Service loader | **COMPLETED** | [`../stack/services/00_loader.md`](../stack/services/00_loader.md) |
| AH5 | Service front | **COMPLETED** | [`../stack/services/01_front.md`](../stack/services/01_front.md) |
| AH6 | Service game | **COMPLETED** | [`../stack/services/02_game.md`](../stack/services/02_game.md) |
| AH7 | Service discovery | **COMPLETED** | [`../stack/services/03_discovery.md`](../stack/services/03_discovery.md) |
| AH8 | Services 04–14 (account, data, external, game manager, matchmaking, party, reward, BI, données, simulation, présentation) | **COMPLETED** | [`../stack/services/README.md`](../stack/services/README.md) |

## 2ag. Audit de complétude des domaines (LOT-28, 2026-11-09)

| # | Exigence | Statut | Preuve |
|---:|---|---|---|
| AI1 | Chaque domaine couvre les 10 thèmes du contrat (identité, rôle, cartographie, flux, dépendances, points d'entrée, contraintes, exemples, recettes, preuves) | **COMPLETED** | `serveur/analysis/_audit_lot28.py` : **34/34 domaines OK** |
| AI2 | Les 23 lots ont `services/` (et `fonctions/` quand il y a un comportement métier) | **COMPLETED** | audit `services`/`fonctions` ; `uncapped_reste/fonctions/README.md` explique l'absence de méthode métier |
| AI3 | Fiches transverses manquantes ajoutées (cartographie / points d'entrée / contraintes) | **COMPLETED** | 10 fiches : `assembly_csharp/09`, `fixed_point/11`, `quests_social/08`, `replay/07`, `world_input/08`, `richfx/11`, `uncapped_reste/05`, `cosmetiques/14`, `deck_unite/15`, `warpath/12` |
| AI4 | Aucune affirmation inférée dans les domaines | **COMPLETED** | `stack/05_audit_inference.md` : **0 claim** ; `_check_ui_links.py` 0 cassé |

## 2ah. LOT-24/25/26 — backend, achat, rareté (2026-11-09)

| # | Exigence | Statut | Preuve |
|---:|---|---|---|
| AJ1 | Émuler `data`, `external`, `game manager`, `matchmaking`, `party`, `reward` (+ account/internal) | **COMPLETED** | `serveur/frontemu/backend_services.py` ; `smoke_backend_services.py` → **9/9** |
| AJ2 | Exposer les servicers et partager l'état | **COMPLETED** | `add_to_server` dans `front_emu.build_server` (`bound 10159`) ; `BackendState` |
| AJ3 | Achat réel : `StartPurchase` mute `g_inventory_items` + 4701/4702 | **COMPLETED** | `smoke_steam_inventory.py` (122→123→122) ; `ba_purchase_test.js` (`present:true`, `updates:1`) |
| AJ4 | Consommation réelle : `ConsumeItem` retire la quantité | **COMPLETED** | `smoke_steam_inventory.py` |
| AJ5 | Rareté : mécanisme retail prouvé (`tags` → `RarityType`) | **COMPLETED** | `EntitlementConfig(InventoryDef)` `0x183E74AF0` |
| AJ6 | Raretés **réelles** servies (source serveur Valve) | **COMPLETED** | `_steam_itemdefs_from_cache.py` (fusion C:/D:) → `_steam_itemdefs_real.json` (168 itemdefs) ; `ba_entcfg_fields.js` → 8 Legendary / 15 Epic / 8 Rare / 6 Common |
| AJ8 | Menu groupé par rareté retail | **COMPLETED** | `SelectCosmeticItemComparer` trie par `Rarity` ; tags réels `rarity:*` |
| AJ7 | Aucune régression du client | **COMPLETED** | login + menu OK ; liens 0 cassé |

## 2ai. LOT-27 — validation multijoueur (2026-11-09)

| # | Exigence | Statut | Preuve |
|---:|---|---|---|
| AK1 | Identités distinctes pour plusieurs clients sur un même `steam_id` | **COMPLETED** | `front_emu.identity_for` (l. 1665) ; mesuré `1111` → `1112` → `1113` |
| AK2 | Salon 1v1, ready, lancement, même `create_game_response` | **COMPLETED** | `smoke_lan.py` → **TEST LAN : OK** (2 armées, alliances 0/1) |
| AK3 | Groupe (party) 2 et 3 joueurs, dissolution, départ du chef | **COMPLETED** | `smoke_party.py` → **TEST PARTY : OK** |
| AK4 | Actions de salon (slot, promotion d'hôte, exclusion, ré-invitation) | **COMPLETED** | `smoke_lobby_actions.py` → **TEST ACTIONS SALON : OK** |
| AK5 | Capacité 1v1=2 / 2v2=4, dissolution, `DISBANDED` | **COMPLETED** | `smoke_lobby_capacity.py` → **TEST CAPACITE SALON : OK** |
| AK6 | `create_lobby_response` non vide (évite la `NullReferenceException`) | **COMPLETED** | `smoke_lobby.py` → **TEST SALON : OK** |
| AK7 | Hôte **Unity réel** + invités simulés (2v2) | **COMPLETED (backend)** | `smoke_custom_guest.py` (recette fiche `16` §4) |
| AK8 | Deux instances Unity / deux comptes Steam réels | **LIMITE d'environnement** | non disponible (un seul compte, même `steam_api64`/dossier) ; remplacé par 2–4 clients distincts + hôte Unity réel ; fiche [`../stack/services/16_multijoueur_validation.md`](../stack/services/16_multijoueur_validation.md) §7 |

## 2aj. LOT-29 — Warpath réel (2026-11-10)

| # | Exigence | Statut | Preuve |
|---:|---|---|---|
| AL1 | Extraire les paliers réels CBT2 (free/paid) des assets | **COMPLETED** | `_battlepass_from_assets.py` → `_battlepass_real.json` |
| AL2 | 9 paliers gratuits + 11 payants, entitlements et seuils exacts | **COMPLETED** | `CBT2Free/PaidBattlePassDefinition.asset` |
| AL3 | `front_emu.fill_battle_pass` sert ces paliers au login | **COMPLETED** | log : `battle pass gratuit (reel, id 2) : 9 palier(s)` |
| AL4 | Rewards = entitlements réels (résolus par `EntitlementCache`) | **COMPLETED** | 168 itemdefs servis par le proxy |
| AL5 | Piste payante débloquée (CBT gratuite) | **COMPLETED** | `battle_pass_entitlement_id = 3` (possédé) |
| AL6 | Fiche de données réelles | **COMPLETED** | [`../warpath/12_donnees_reelles_battlepass.md`](../warpath/12_donnees_reelles_battlepass.md) |

## 2ak. LOT-30 — boutique et grant d'achat (2026-11-10)

| # | Exigence | Statut | Preuve |
|---:|---|---|---|
| AM1 | Boutique non vide / non invocable par Frida « à vide » | **COMPLETED** | `12/13/14/25` servis en `type=Bundle` (branche `HandleBundleType` `0x183D41EF0`) ; `_shop_entitlements_check.py` 10/10 |
| AM2 | Entrées affichables (nom, rareté, prix SC/HC, prix Steam) | **COMPLETED** | defs `bundle`/`exchange`/`price_category`/`tags` ; `ba_entcfg_fields.js` → `type=1`, rarity 2/3/4/1 |
| AM3 | Grant d'achat en monnaie du jeu | **COMPLETED** | proxy `ExchangeItems` ; `inventory_probe.exe` OK ; `ba_exchange_test.js` `present25=true` |
| AM4 | Expédition des bundles accordés (contenus possédés) | **COMPLETED** | `inventory_grant_def_locked` ; SC 10000→13000 en jeu |
| AM5 | Fiche boutique | **COMPLETED** | [`../steam_stack/services/12_boutique.md`](../steam_stack/services/12_boutique.md) |

## 2al. LOT-31 — persistance de la sélection cosmétique (2026-11-10)

| # | Exigence | Statut | Preuve |
|---:|---|---|---|
| AN1 | Stocker le loadout reçu (`save_cosmetic_loadout_request`) | **COMPLETED** | `cosmetic_loadout.json` (`FrontEmu`) ; log `save_cosmetic_loadout_request : … (persiste)` |
| AN2 | Re-servir au login | **COMPLETED** | `LoginResponse.cosmetic_loadout` + `ProfileData.cosmetic_loadout` ; `smoke_cosmetic_loadout.py` 3/3 |
| AN3 | Vérification sur le serveur réel | **COMPLETED** | `smoke_cosmetic_live.py` 2/2 (gRPC :10148) |
| AN4 | Documentation | **COMPLETED** | [`../cosmetiques/04_persistance_et_compte.md`](../cosmetiques/04_persistance_et_compte.md) §7.4 |

## 2am. LOT-32 — achat d'unité avec la monnaie du jeu (2026-11-10)

| # | Exigence | Statut | Preuve |
|---:|---|---|---|
| AO1 | Flux `PurchaseUnitVM` → `ShopPurchaseItemVM` SC/HC → `CraftItems` | **COMPLETED** | `PurchaseUnitVM.RefreshViewModel` `0x183D40C80` : `ItemPurchaseModel(unitEntitlement, 3|2, 1)` |
| AO2 | Unités achetables servies (non possédées + prix SC/HC) | **COMPLETED** | `_steam_inventory_gen.py` `PURCHASABLE_UNITS` (78/84/87/114/118) |
| AO2b | Unités vendues **hors rotation** (sinon jamais « locked ») | **COMPLETED** | `front_emu.free_unit_ids` retire `PURCHASABLE_UNIT_TYPES` ; log : `62 unite(s)` (avant 67) |
| AO3 | Prix lus par le client | **COMPLETED** | `EntitlementConfig` : `87 sc=1500 hc=75`, etc. |
| AO4 | Achat réel en jeu | **COMPLETED** | `ba_exchange_test.js` : `target=87 present=true, SC 65535→64035, updates=2` |
| AO5 | Documentation | **COMPLETED** | [`../steam_stack/services/05_monnaie.md`](../steam_stack/services/05_monnaie.md) §6 |

## 2an. LOT-33 — piste Proving Grounds réelle (2026-11-10)

| # | Exigence | Statut | Preuve |
|---:|---|---|---|
| AP1 | Plus d'écran « Proving Grounds » parasite après un 1v1 | **COMPLETED** | piste réelle 6 paliers → `MaxLevelProgress=5` ; `ShowProvingGroundsPostGameUI` (`0x183DD5260`) devient faux |
| AP2 | Plus de `18446744073709551615/0 victoire(s)` | **COMPLETED** | `progression_state.items` non vide → `count-1` n'est plus `-1` |
| AP3 | Extraire la piste PG des assets | **COMPLETED** | `_provinggrounds_from_assets.py` → `_provinggrounds_real.json` (6 paliers) |
| AP4 | Daily login : clé `track_id` correcte + 7 jours réels | **COMPLETED** | `_dailylogin_from_assets.py` → `_dailylogin_real.json` ; `_dailylogin_fill_state` |
| AP5 | Tests + doc | **COMPLETED** | `smoke_proving_grounds.py` 4/4 (dont `end_of_game_response` PG=6/BP=9+11/daily=7) ; [`../steam_stack/services/13_proving_grounds_et_daily_login.md`](../steam_stack/services/13_proving_grounds_et_daily_login.md) |

## 2ao. LOT-34 — RewardService monolithique (2026-11-10)

| # | Exigence | Statut | Preuve |
|---:|---|---|---|
| AQ1 | Extraire les 65 quêtes réelles + planning journalier | **COMPLETED** | `_quests_from_assets.py` → `_quests_real.json` (65) + `_dailyquests_schedule.json` (21) |
| AQ2 | XP de saison depuis les récompenses de quête (stat 2) | **COMPLETED** | `reward_service.apply_end_of_game` ; `smoke : XP 0→1500` |
| AQ3 | Quêtes journalières réelles servies au login + progression | **COMPLETED** | 4 quêtes (25/6/11/60) ; `lr.daily_quests` + `pd.progression.daily_quests` |
| AQ4 | Victoires déduites de `army_conceded` (le client n'envoie rien) | **COMPLETED** | dump `resultats/20261110-205841_partie.json` `armyConceded=[false,true,…]` |
| AQ5 | Notes persistées (Elo, reconstruction) | **COMPLETED** | `smoke : mmr 1500→1516` ; relogin → 1516 |
| AQ6 | Idempotence par `(game_handle, joueur)` | **COMPLETED** | `smoke : meme game_handle -> XP inchangee` |
| AQ7 | Login quotidien + `service_event_notification` | **COMPLETED** | journal : `service_event_notification : 4 quete(s)`, 5 hebdo |
| AQ8 | Quêtes **hebdomadaires** réelles (assets) | **COMPLETED** | `_weeklyquests_schedule.json` (3 semaines) ; semaine 2, ids 31/32/33/41/42 servis |
| AQ9 | Tests + doc | **COMPLETED** | `smoke_reward_service.py` 6/6 (dont `process_game` + hebdo) ; [`../reseau_et_steam/services/12_reward_service_mise_en_oeuvre.md`](../reseau_et_steam/services/12_reward_service_mise_en_oeuvre.md) |

## 3. Ce qui reste réellement (hors systèmes natifs, désormais complets)

1. **GUID non-UI** et **usage debug/A-B** : nécessitent les assets/backend non
   extraits (BLOCKER externe, voir `04`).
2. **Domaines non natifs** (RGame/HDRP/UI/backend/shaders) : la couche native
   est complète ; les fiches de domaine sont vérifiées une par une (voir
   `08_inventaire_fonctions.md`). Restent des mesures externes (backend retail,
   assets non extraits), pas des fonctions non décrites. Le **ticket Steam réel**
   et le **pont d'inventaire natif** sont désormais **résolus** (`§2ad`,
   [`../steam/16_pont_inventaire_steam.md`](../steam/16_pont_inventaire_steam.md)).
3. **Sujets du jeu non encore documentés** : la liste, les priorités et les
   dépendances sont désormais dans
   [`09_roadmap_documentation.md`](09_roadmap_documentation.md) (22 lots P0–P3,
   mesurés par `serveur/analysis/_audit_doc_coverage.py`). Ce fichier ne les
   duplique pas : il renvoie à la feuille de route.

## 4. Règle

Aucun point ne doit être reclassé en « limite » ou « blocage ». Si un point est
`PARTIAL`, il reste listé ici avec la raison exacte.
