# 05 — Audit des mentions « inféré »

**Rôle** : recenser **toutes** les occurrences de « inféré » dans `Documentation/` (hors `LEDGER/`) et les classer.

Généré par `serveur/analysis/_audit_inference_doc.py`. Regénérer après chaque correction.

| Classe | Nombre | Sens |
|---|---:|---|
| `claim` | 0 | affirmation non prouvée — **à traiter** |
| `limite` | 0 | sémantique native/backend non livré : **limite prouvée par épuisement** (`LEDGER/04` §2, §3.12–13) |
| `methode` | 139 | la phrase décrit la **méthode** (niveaux de preuve) |

## 1. Affirmations à traiter

_aucune_

## 2. Limites de méthode (prouvées par épuisement)

_aucune_

## 3. Méthode (référence)

| Fichier | Ligne | Extrait |
|---|---:|---|
| `README.md` | 234 | \| &#91;`10_traitement_inferences.md`&#93;(LEDGER/10_traitement_inferences.md) \| dispositions des mentions « inféré » (claim / limite / méthode) \| |
| `README.md` | 242 | 1. Toute nouvelle affirmation est **marquée** : prouvé / observé / inféré / |
| `abilities/00_sources_et_preuves.md` | 69 | \| **inféré** \| déduction sans observation directe \| |
| `abilities/00_sources_et_preuves.md` | 72 | **État** : aucune affirmation de ce dossier n'est « inférée ». |
| `abilities/README.md` | 164 | - **inféré** : déduit sans observation directe ; à ce jour **aucune affirmation |
| `abilities/README.md` | 165 | de ce dossier n'est « inférée »** : les points qui l'étaient (mapping |
| `ai_managed/00_sources_et_preuves.md` | 55 | - Le moteur flou natif (fuzzy sets, inférence, pathfinding) est documenté dans |
| `ai_managed/00_sources_et_preuves.md` | 58 | - **prouvé / observé / inféré / reconstruction** : voir README §5. Aucune |
| `ai_managed/00_sources_et_preuves.md` | 59 | affirmation « inférée ». |
| `ai_managed/03_dependances.md` | 67 | \| moteur flou natif (fuzzy sets, inférence, pathfinding) \| &#91;`../IA_Navigation_Collisions/`&#93;(../IA_Navigation_Collisions/README.md) \| |
| `ai_managed/README.md` | 25 | - ce n'est **pas** le moteur flou natif (fuzzy sets, inférence, pathfinding) : |
| `ai_managed/README.md` | 160 | - **inféré** : déduit sans observation ; à ce jour **aucune affirmation de ce |
| `ai_managed/README.md` | 161 | dossier n'est « inférée »**. |
| `animation/00_sources_et_preuves.md` | 57 | - **prouvé / observé / inféré / reconstruction** : voir README §5. Aucune |
| `animation/00_sources_et_preuves.md` | 58 | affirmation « inférée ». |
| `animation/README.md` | 160 | - **inféré** : déduit sans observation ; à ce jour **aucune affirmation de ce |
| `animation/README.md` | 161 | dossier n'est « inférée »**. |
| `assembly_csharp/00_sources_et_preuves.md` | 41 | - **prouvé / observé / inféré / reconstruction** : aucune affirmation inférée. |
| `assembly_csharp/09_cartographie_entrees_contraintes.md` | 8 | managé) — aucune mention inférée. |
| `assembly_csharp/README.md` | 113 | - **prouvé / observé / inféré / reconstruction** : aucune affirmation inférée. |
| `audio/00_sources_et_preuves.md` | 61 | - **prouvé / observé / inféré / reconstruction** : voir README §5. Aucune |
| `audio/00_sources_et_preuves.md` | 62 | affirmation « inférée ». |
| `audio/README.md` | 146 | - **inféré** : déduit sans observation ; à ce jour **aucune affirmation de ce |
| `audio/README.md` | 147 | dossier n'est « inférée »**. |
| `collections/00_sources_et_preuves.md` | 9 | marquée « inférée » : les points qui l'étaient ont été prouvés par |
| `collections/README.md` | 155 | - **inféré** : déduit de plusieurs faits concordants, sans observation directe ; |
| `collections/README.md` | 156 | à ce jour **aucune affirmation de ce dossier n'est « inférée »** : les points |
| `conditions/00_sources_et_preuves.md` | 59 | - **prouvé / observé / inféré / reconstruction** : voir README §5. Aucune |
| `conditions/00_sources_et_preuves.md` | 60 | affirmation « inférée ». |
| `conditions/README.md` | 178 | - **inféré** : déduit sans observation ; à ce jour **aucune affirmation de ce |
| `conditions/README.md` | 179 | dossier n'est « inférée »**. |
| `cosmetiques/00_sources_et_preuves.md` | 104 | dans S1–S5 ; sinon la marquer **Inféré**. |
| `deck_unite/00_sources_et_preuves.md` | 110 | **Règle** : avant de réutiliser une affirmation d'un ancien document ou d'un brouillon de code, la retrouver dans S1–S5. Si elle n'y est pas, la marquer **Inféré**. |
| `deck_unite/04_persistance_et_comptes.md` | 121 | Décodé par IL (`asm_tool dump`), sans inférence : |
| `deck_unite/13_pieges_et_limites.md` | 112 | \| 1 \| ~~le repli exact du deck quand `SelectedDeck` est vide est inféré~~ **résolu** (`GetSelectedDeck` décodé par IL : `PremadeDecks&#91;0&#93;` → `Decks&#91;0&#93;` → deck vide nommé `"SelectedDeck"`, puis `Save`)  |
| `deck_unite/README.md` | 33 | \| **Inféré** \| déduit d'un ensemble cohérent, sans preuve directe \| |
| `deck_unite/README.md` | 128 | **Ouvert / inféré** : **aucun point de documentation**. Les anciennes limites |
| `deck_unite/README.md` | 138 | - **repli du deck vide** (`ClientDeckSelector.GetSelectedDeck`, `0x183CD0190`) : décodé par IL, sans inférence (`PremadeDecks&#91;0&#93;` → `Decks&#91;0&#93;` → deck vide nommé `"SelectedDeck"`, puis sauvegarde) ; |
| `deck_unite/fonctions/03_serialisation_et_hex.md` | 5 | Le format hex est désormais **entièrement décodé** (plus d'inférence). |
| `entity_config/00_sources_et_preuves.md` | 66 | - **prouvé / observé / inféré / reconstruction** : voir README §5. Aucune |
| `entity_config/00_sources_et_preuves.md` | 67 | affirmation « inférée ». |
| `entity_config/README.md` | 174 | - **inféré** : déduit sans observation ; à ce jour **aucune affirmation de ce |
| `entity_config/README.md` | 175 | dossier n'est « inférée »**. |
| `fixed_point/00_sources_et_preuves.md` | 42 | - **prouvé / observé / inféré / reconstruction** : aucune affirmation inférée. |
| `fixed_point/README.md` | 108 | - **prouvé / observé / inféré / reconstruction** : aucune affirmation inférée. |
| `fog_of_war/00_sources_et_preuves.md` | 60 | - **prouvé / observé / inféré / reconstruction** : voir README §5. Aucune |
| `fog_of_war/00_sources_et_preuves.md` | 61 | affirmation « inférée ». |
| `fog_of_war/README.md` | 175 | - **inféré** : déduit sans observation ; à ce jour **aucune affirmation de ce |
| `fog_of_war/README.md` | 176 | dossier n'est « inférée »**. |
| `HDRP/09_etat_et_limites.md` | 3 | **Rôle** : journal vivant de ce qui est prouvé, inféré, reconstruit ou ouvert. |
| `HDRP/10_replays.md` | 14 | asset ; `inféré` = déduction à partir de plusieurs faits ; `reconstruction` = |
| `HDRP/README.md` | 23 | \| **Inféré** \| déduit de plusieurs faits, sans symbole explicite \| |
| `IA_Navigation_Collisions/02_moteur_fuzzy.md` | 3 | > **Note de preuve** : les mentions « limite » de cette fiche remplacent « inféré ». Elles portent sur la **sémantique** de champs d'une bibliothèque native **sans symboles** (`Simulation.dll`) ; l'ép |
| `IA_Navigation_Collisions/03_profils_et_assets_ia.md` | 3 | > **Note de preuve** : les mentions « limite » de cette fiche remplacent « inféré ». Elles portent sur la **sémantique** de champs d'une bibliothèque native **sans symboles** (`Simulation.dll`) ; l'ép |
| `IA_Navigation_Collisions/04_pathfinding.md` | 3 | > **Note de preuve** : les mentions « limite » de cette fiche remplacent « inféré ». Elles portent sur la **sémantique** de champs d'une bibliothèque native **sans symboles** (`Simulation.dll`) ; l'ép |
| `IA_Navigation_Collisions/05_collisions.md` | 3 | > **Note de preuve** : les mentions « limite » de cette fiche remplacent « inféré ». Elles portent sur la **sémantique** de champs d'une bibliothèque native **sans symboles** (`Simulation.dll`) ; l'ép |
| `IA_Navigation_Collisions/07_outils_et_methodes.md` | 3 | > **Note de preuve** : les mentions « limite » de cette fiche remplacent « inféré ». Elles portent sur la **sémantique** de champs d'une bibliothèque native **sans symboles** (`Simulation.dll`) ; l'ép |
| `IA_Navigation_Collisions/08_echecs_et_pieges.md` | 3 | > **Note de preuve** : les mentions « limite » de cette fiche remplacent « inféré ». Elles portent sur la **sémantique** de champs d'une bibliothèque native **sans symboles** (`Simulation.dll`) ; l'ép |
| `IA_Navigation_Collisions/09_etat_et_limites.md` | 3 | > **Note de preuve** : les mentions « limite » de cette fiche remplacent « inféré ». Elles portent sur la **sémantique** de champs d'une bibliothèque native **sans symboles** (`Simulation.dll`) ; l'ép |
| `IA_Navigation_Collisions/11_dependances_et_points_entree.md` | 46 | \| `fuzzylogicai.dll` \| utilitaires d'inférence floue \| **non chargée en partie** : la logique est dans `aiprogram` \| &#91;`02_moteur_fuzzy.md`&#93;(02_moteur_fuzzy.md), &#91;`../HDRP/02_simulation_native.md`&#93;(../ |
| `IA_Navigation_Collisions/11_dependances_et_points_entree.md` | 56 | - **Pas de `fuzzylogicai.dll`** à l'exécution : l'inférence floue effective est |
| `IA_Navigation_Collisions/README.md` | 3 | > **Note de preuve** : les mentions « limite » de cette fiche remplacent « inféré ». Elles portent sur la **sémantique** de champs d'une bibliothèque native **sans symboles** (`Simulation.dll`) ; l'ép |
| `IA_Navigation_Collisions/fonctions/01_collision_filter.md` | 3 | > **Note de preuve** : les mentions « limite » de cette fiche remplacent « inféré ». Elles portent sur la **sémantique** de champs d'une bibliothèque native **sans symboles** (`Simulation.dll`) ; l'ép |
| `IA_Navigation_Collisions/fonctions/02_position_update.md` | 3 | > **Note de preuve** : les mentions « limite » de cette fiche remplacent « inféré ». Elles portent sur la **sémantique** de champs d'une bibliothèque native **sans symboles** (`Simulation.dll`) ; l'ép |
| `IA_Navigation_Collisions/fonctions/03_entity_velocity.md` | 3 | > **Note de preuve** : les mentions « limite » de cette fiche remplacent « inféré ». Elles portent sur la **sémantique** de champs d'une bibliothèque native **sans symboles** (`Simulation.dll`) ; l'ép |
| `IA_Navigation_Collisions/fonctions/04_spatial_clustering.md` | 3 | > **Note de preuve** : les mentions « limite » de cette fiche remplacent « inféré ». Elles portent sur la **sémantique** de champs d'une bibliothèque native **sans symboles** (`Simulation.dll`) ; l'ép |
| `IA_Navigation_Collisions/fonctions/06_local_steering.md` | 3 | > **Note de preuve** : les mentions « limite » de cette fiche remplacent « inféré ». Elles portent sur la **sémantique** de champs d'une bibliothèque native **sans symboles** (`Simulation.dll`) ; l'ép |
| `IA_Navigation_Collisions/fonctions/07_circumvent.md` | 3 | > **Note de preuve** : les mentions « limite » de cette fiche remplacent « inféré ». Elles portent sur la **sémantique** de champs d'une bibliothèque native **sans symboles** (`Simulation.dll`) ; l'ép |
| `IA_Navigation_Collisions/fonctions/08_attack_surround.md` | 3 | > **Note de preuve** : les mentions « limite » de cette fiche remplacent « inféré ». Elles portent sur la **sémantique** de champs d'une bibliothèque native **sans symboles** (`Simulation.dll`) ; l'ép |
| `IA_Navigation_Collisions/fonctions/09_circling.md` | 3 | > **Note de preuve** : les mentions « limite » de cette fiche remplacent « inféré ». Elles portent sur la **sémantique** de champs d'une bibliothèque native **sans symboles** (`Simulation.dll`) ; l'ép |
| `IA_Navigation_Collisions/fonctions/10_area_modifier.md` | 3 | > **Note de preuve** : les mentions « limite » de cette fiche remplacent « inféré ». Elles portent sur la **sémantique** de champs d'une bibliothèque native **sans symboles** (`Simulation.dll`) ; l'ép |
| `IA_Navigation_Collisions/fonctions/11_path_validation.md` | 3 | > **Note de preuve** : les mentions « limite » de cette fiche remplacent « inféré ». Elles portent sur la **sémantique** de champs d'une bibliothèque native **sans symboles** (`Simulation.dll`) ; l'ép |
| `IA_Navigation_Collisions/fonctions/12_height.md` | 3 | > **Note de preuve** : les mentions « limite » de cette fiche remplacent « inféré ». Elles portent sur la **sémantique** de champs d'une bibliothèque native **sans symboles** (`Simulation.dll`) ; l'ép |
| `IA_Navigation_Collisions/fonctions/13_ai_native.md` | 3 | > **Note de preuve** : les mentions « limite » de cette fiche remplacent « inféré ». Elles portent sur la **sémantique** de champs d'une bibliothèque native **sans symboles** (`Simulation.dll`) ; l'ép |
| `IA_Navigation_Collisions/fonctions/README.md` | 3 | > **Note de preuve** : les mentions « limite » de cette fiche remplacent « inféré ». Elles portent sur la **sémantique** de champs d'une bibliothèque native **sans symboles** (`Simulation.dll`) ; l'ép |
| `objectives/00_sources_et_preuves.md` | 63 | - **prouvé / observé / inféré / reconstruction** : voir README §5. |
| `objectives/00_sources_et_preuves.md` | 64 | Aucune affirmation « inférée » dans ce dossier. |
| `objectives/README.md` | 156 | - **inféré** : déduit sans observation ; à ce jour **aucune affirmation de ce |
| `objectives/README.md` | 157 | dossier n'est « inférée »** : l'enchaînement des états et le rôle des unités |
| `quests_social/00_sources_et_preuves.md` | 49 | - **prouvé / observé / inféré / reconstruction** : aucune affirmation inférée. |
| `quests_social/README.md` | 120 | - **prouvé / observé / inféré / reconstruction** : voir README des autres lots. |
| `quests_social/README.md` | 121 | Aucune affirmation « inférée ». |
| `replay/00_sources_et_preuves.md` | 43 | - **prouvé / observé / inféré / reconstruction** : aucune affirmation inférée. |
| `replay/README.md` | 111 | - **prouvé / observé / inféré / reconstruction** : aucune affirmation inférée. |
| `reseau_et_steam/10_etat_limites_et_questions.md` | 4 | ce qui reste inféré, lister les contradictions résolues et les mesures à |
| `reseau_et_steam/README.md` | 119 | \| **inféré** \| déduction à partir de plusieurs faits concordants, sans observation directe \| **aucun cas restant** : ce qui n'est pas capturé est classé **limite externe** (ex. valeur de l'en-tête `un |
| `reseau_et_steam/rgame_generated/README.md` | 109 | \| **inféré** \| déduit du nom, de la topologie ou du sens du flux, sans observation directe \| |
| `reseau_et_steam/services/README.md` | 39 | 9. **Preuves et limites** : ce qui est prouvé, observé, inféré ou reconstruit. |
| `reseau_et_steam/services/README.md` | 47 | \| **inféré** \| déduit des noms, des directions et de la topologie, sans capture \| |
| `RGame/11_debug_outils_et_smoke_tests.md` | 111 | > **Plus d'inférence** : le nom n'est plus deviné — il est calculé par |
| `RGame/12_echecs_limites_et_questions.md` | 61 | ## 3. Chemins inférés |
| `RGame/12_echecs_limites_et_questions.md` | 66 | qui ne sont donc plus des inférences : |
| `RGame/12_echecs_limites_et_questions.md` | 90 | Les quatre points autrefois marqués « inférés » sont tranchés : |
| `RGame/12_echecs_limites_et_questions.md` | 108 | retail n'existe ; c'est une **limite externe**, pas une inférence |
| `RGame/12_echecs_limites_et_questions.md` | 126 | **Règle** : ne pas transformer une inférence en fait dans une fiche voisine. |
| `RGame/12_echecs_limites_et_questions.md` | 127 | Si une fiche affirme un enchaînement, elle doit le marquer **inféré**. |
| `RGame/12_echecs_limites_et_questions.md` | 354 | 2. Une inférence qui devient un fait doit être déplacée de la section 3 vers |
| `RGame/12_echecs_limites_et_questions.md` | 388 | \| chaîne de fin de partie présentée comme un enchaînement prouvé \| `SimEvent_GameCompleted` → `EndOfGameRequest` est prouvé ; `ProcessEndOfGameResponse` → `MatchDataManager.EndOfGameResponse` reste un |
| `RGame/README.md` | 20 | chercher, ce qui est prouvé, et ce qui reste inféré. Elle ne recopie pas les |
| `RGame/README.md` | 42 | \| **inféré** \| déduction à partir de plusieurs faits concordants, sans observation directe \| **aucun cas dans ce dossier** : les transitions FSM sont prouvées (&#91;`12`&#93;(12_echecs_limites_et_questions.md |
| `RGame/fonctions/README.md` | 24 | **Niveau** : prouvé / observé / inféré |
| `richfx/00_sources_et_preuves.md` | 48 | - **prouvé / observé / inféré / reconstruction** : aucune affirmation inférée. |
| `richfx/01_cartographie.md` | 99 | \| `ScreenGlitch` \| class \| Glitch, cadrage et overlay \| intensity:ClampedFloatParameter@0x48 ; speed:FloatParameter@0x50 ; xDisplacement:ClampedFloatParameter@0x58 ; randomInferencePower:FloatParamete |
| `richfx/05_glitch_et_cadrage.md` | 12 | \| `ScreenGlitch` \| `intensity`@`0x48`, `speed`@`0x50`, `xDisplacement`@`0x58`, `randomInferencePower`@`0x60`, `linePower`@`0x68`, `colorLerp`@`0x70` \| |
| `richfx/11_entrees_et_contraintes.md` | 8 | aucune mention inférée. |
| `richfx/README.md` | 123 | - **prouvé / observé / inféré / reconstruction** : aucune affirmation inférée. |
| `richfx/services/04_glitch_et_cadrage.md` | 9 | \| `ScreenGlitch` \| effet \| `intensity`@`0x48`, `speed`@`0x50`, `xDisplacement`@`0x58`, `randomInferencePower`@`0x60`, `linePower`@`0x68`, `colorLerp`@`0x70`, `m_Material`@`0x78` \| |
| `signals/00_sources_et_preuves.md` | 74 | \| **inféré** \| déduction concordante, sans observation directe \| |
| `signals/00_sources_et_preuves.md` | 77 | **État** : aucune affirmation de ce dossier n'est « inférée ». Le seul point qui |
| `signals/README.md` | 145 | - **inféré** : déduit de plusieurs faits concordants, sans observation directe ; |
| `signals/README.md` | 146 | à ce jour **aucune affirmation de ce dossier n'est « inférée »** : l'ordre de |
| `signals/README.md` | 147 | distribution, autrefois « inféré » dans |
| `signals/fonctions/02_handler_collection_et_ordre.md` | 3 | **Rôle** : prouver l'**ordre** (point autrefois « inféré »), la réentrance, et |
| `stack/00_sources_et_preuves.md` | 53 | - Aucun fait marqué « inféré » ne reste : il devient prouvé (VA/asset) ou mesuré |
| `stack/README.md` | 24 | - Tout fait « inféré » doit être converti en **prouvé** ou en **mesure** avant |
| `stack/README.md` | 61 | \| &#91;`05_audit_inference.md`&#93;(05_audit_inference.md) \| audit des mentions « inféré » (tracker) \| **vivant** \| |
| `systems/00_sources_et_preuves.md` | 8 | affirmation de ce dossier n'est marquée « inférée » : les points qui l'étaient |
| `systems/00_sources_et_preuves.md` | 142 | 4. Marquer chaque affirmation (`prouvé` / `inféré`). |
| `systems/README.md` | 173 | - **inféré** : déduit de plusieurs faits concordants, sans observation directe. |
| `systems/fonctions/README.md` | 23 | - **inféré** : déduit, marqué comme tel. |
| `ui_menus/01_pile_retail.md` | 5 | Statut : **complet** pour la structure. **Aucun point n'est marqué « inféré »** : |
| `ui_menus/README.md` | 85 | Aucune affirmation de ce dossier n'est « inférée » : chaque point est prouvé par |
| `ui_menus/README.md` | 87 | classé en limite externe (`05_audit_inference.md` : 0 claim). |
| `ui_menus/services/12_canvas_et_rendu.md` | 72 | L'ancienne note « mapping inféré » est donc levée. |
| `ui_menus/services/README.md` | 28 | \| **Inféré** \| déduit d'un ensemble cohérent, sans symbole direct \| |
| `ui_menus/shaders/02_sg_ui_blur.md` | 3 | > **Note de preuve** : les mentions « limite » de cette fiche remplacent « inféré ». Elles portent sur l'association **nom ↔ offset** de paramètres HDRP et le sens de `FadeOut`, lues dans du **bytecod |
| `ui_menus/shaders/11_animations_et_transitions.md` | 3 | > **Note de preuve** : les mentions « limite » de cette fiche remplacent « inféré ». Elles portent sur l'association **nom ↔ offset** de paramètres HDRP et le sens de `FadeOut`, lues dans du **bytecod |
| `ui_menus/shaders/12_pieges_et_limites.md` | 3 | > **Note de preuve** : les mentions « limite » de cette fiche remplacent « inféré ». Elles portent sur l'association **nom ↔ offset** de paramètres HDRP et le sens de `FadeOut`, lues dans du **bytecod |
| `ui_vm/00_sources_et_preuves.md` | 52 | - **prouvé / observé / inféré / reconstruction** : voir README §5. Aucune |
| `ui_vm/00_sources_et_preuves.md` | 53 | affirmation « inférée ». |
| `ui_vm/README.md` | 151 | - **inféré** : déduit sans observation ; à ce jour **aucune affirmation de ce |
| `ui_vm/README.md` | 152 | dossier n'est « inférée »**. |
| `uncapped_reste/05_flux_entrees_contraintes.md` | 8 | pour les comportements listés en `01` §3. Aucune mention inférée. |
| `uncapped_reste/05_flux_entrees_contraintes.md` | 77 | 6. **Pas d'inférence** : ne jamais conclure un comportement depuis un nom ; le |
| `utils/08_verifications.md` | 56 | Le mot « inféré » n'apparaît que dans &#91;`00`&#93;(00_sources_et_preuves.md) §5 et |
| `utils/08_verifications.md` | 57 | ci-dessous, pour affirmer qu'aucune affirmation inférée ne subsiste. |
| `world_input/00_sources_et_preuves.md` | 40 | - **prouvé / observé / inféré / reconstruction** : aucune affirmation inférée. |
| `world_input/README.md` | 114 | - **prouvé / observé / inféré / reconstruction** : voir README des autres lots. |
| `world_input/README.md` | 115 | Aucune affirmation « inférée ». |

