# 05 — Audit des mentions « inféré »

**Rôle** : recenser **toutes** les occurrences de « inféré » dans `Documentation/` (hors `LEDGER/`) et les classer.

Généré par `serveur/analysis/_audit_inference_doc.py`. Regénérer après chaque correction.

| Classe | Nombre | Sens |
|---|---:|---|
| `claim` | 284 | affirmation non prouvée — **à traiter** |
| `limite` | 32 | sémantique de natif sans symboles / bytecode : **limite prouvée par épuisement** (`LEDGER/04` §3.12–13) |
| `methode` | 198 | la phrase décrit la **méthode** (niveaux de preuve) |

## 1. Affirmations à traiter

| Fichier | Ligne | Extrait |
|---|---:|---|
| `README.md` | 110 | \| front \| 9 services backend \| gRPC (topologie inférée, non capturée) \| |
| `README.md` | 236 | 1. Toute nouvelle affirmation est **marquée** : prouvé / observé / inféré / |
| `abilities/00_sources_et_preuves.md` | 69 | \| **inféré** \| déduction sans observation directe \| |
| `ai_managed/00_sources_et_preuves.md` | 59 | affirmation « inférée ». |
| `animation/00_sources_et_preuves.md` | 58 | affirmation « inférée ». |
| `audio/00_sources_et_preuves.md` | 62 | affirmation « inférée ». |
| `collections/README.md` | 155 | - **inféré** : déduit de plusieurs faits concordants, sans observation directe ; |
| `conditions/00_sources_et_preuves.md` | 60 | affirmation « inférée ». |
| `cosmetiques/00_sources_et_preuves.md` | 104 | dans S1–S5 ; sinon la marquer **Inféré**. |
| `entity_config/00_sources_et_preuves.md` | 67 | affirmation « inférée ». |
| `fog_of_war/00_sources_et_preuves.md` | 61 | affirmation « inférée ». |
| `HDRP/01_pile_et_boot.md` | 181 | **Inféré** : `[singleton+0x30] → [+0x1B0]` est la porte « présentation de la |
| `HDRP/02_simulation_native.md` | 100 | **Inféré** : c'est la couche de logique floue utilisée par `aiprogram` quand |
| `HDRP/02_simulation_native.md` | 201 | **Inféré à partir des délégués et de `CreateGame`** : |
| `HDRP/03_scenes_et_cartes.md` | 130 | **Inféré** : ces marqueurs sont consommés par l'IA, les objectifs, la caméra et |
| `HDRP/09_etat_et_limites.md` | 3 | **Rôle** : journal vivant de ce qui est prouvé, inféré, reconstruit ou ouvert. |
| `HDRP/09_etat_et_limites.md` | 148 | ## 3. Ce qui est inféré |
| `HDRP/10_replays.md` | 14 | asset ; `inféré` = déduction à partir de plusieurs faits ; `reconstruction` = |
| `IA_Navigation_Collisions/02_moteur_fuzzy.md` | 25 | inférence est signalée. |
| `IA_Navigation_Collisions/02_moteur_fuzzy.md` | 284 | inférée. |
| `IA_Navigation_Collisions/02_moteur_fuzzy.md` | 296 | **Sémantique inférée** : les entrées sont pliées de gauche à droite, et |
| `IA_Navigation_Collisions/02_moteur_fuzzy.md` | 416 | Interprétation (inférée) : l'activation est multipliée par le poids, puis |
| `IA_Navigation_Collisions/03_profils_et_assets_ia.md` | 163 | (inféré). |
| `IA_Navigation_Collisions/04_pathfinding.md` | 30 | **inférés** la sémantique exacte des seuils d'arête et la **dérivation client** |
| `IA_Navigation_Collisions/04_pathfinding.md` | 152 | et la zone jouable » reste **inférée** et sans effet sur la physique. |
| `IA_Navigation_Collisions/04_pathfinding.md` | 346 | Un `bool` par **arête** de cellule (et non par cellule). Sémantique inférée : |
| `IA_Navigation_Collisions/04_pathfinding.md` | 381 | \| `+0x268`, `+0x368` \| objets de travail (rôle inféré) \| |
| `IA_Navigation_Collisions/04_pathfinding.md` | 413 | stride `0x30`. Le lien exact de ce tableau avec `MapData+0x80` est **inféré** : |
| `IA_Navigation_Collisions/04_pathfinding.md` | 493 | worker → file `+0x250` → solveur est **inféré**). |
| `IA_Navigation_Collisions/05_collisions.md` | 30 | (impulsion, projection, pénétration) sont **inférées** : les structures natives |
| `IA_Navigation_Collisions/05_collisions.md` | 82 | \| Collecteur \| Usage inféré \| |
| `IA_Navigation_Collisions/05_collisions.md` | 175 | « plusieurs threads » est une **inférence** (présence d'un exécuteur et d'un |
| `IA_Navigation_Collisions/05_collisions.md` | 199 | Rôles (prouvés par les noms, inférés pour le détail) : |
| `IA_Navigation_Collisions/05_collisions.md` | 396 | Ce qui est **inféré** : `CollisionComponent` décrit un cercle |
| `IA_Navigation_Collisions/05_collisions.md` | 551 | exemple simulation et présentation — le rôle exact de `+0x48` est **inféré**). |
| `IA_Navigation_Collisions/05_collisions.md` | 618 | mouvement / correction de position ; **inféré**). |
| `IA_Navigation_Collisions/05_collisions.md` | 877 | \| Collision 2D par cercles \| **inféré** (aucun symbole de capsule/polygone ; `FCircle` présent) \| |
| `IA_Navigation_Collisions/05_collisions.md` | 893 | \| Écriture d'une intention de `0x28` o par le handler ancré \| **prouvée** en taille, **inférée** en sémantique \| |
| `IA_Navigation_Collisions/05_collisions.md` | 897 | \| Exécution parallèle \| **inféré** (exécuteur + compteur) \| |
| `IA_Navigation_Collisions/08_echecs_et_pieges.md` | 297 | \| **Symptôme** \| une note concluait que `0x1801710A0` / `0x180171260` / `0x180172594` n'étaient référencées que par des tables de données, donc que le routage depuis les tâches était inféré \| |
| `IA_Navigation_Collisions/08_echecs_et_pieges.md` | 317 | \| **Correctif** \| parler du « bloc `0x18013D3D0` » et non d'une fonction ; le tableau source exact (lien avec `MapData+0x80`) reste inféré \| |
| `IA_Navigation_Collisions/08_echecs_et_pieges.md` | 349 | > « inconnu ». Une relecture qui transforme une inférence en certitude est un |
| `IA_Navigation_Collisions/09_etat_et_limites.md` | 23 | \| Sémantique `OperatorMode` / `Arithmetic` \| **valeurs prouvées**, pliage **inféré** \| ordre exact, précédence \| |
| `IA_Navigation_Collisions/09_etat_et_limites.md` | 95 | ## 3. Ce qui est inféré |
| `IA_Navigation_Collisions/README.md` | 45 | \| **inféré** \| déduction à partir de plusieurs faits concordants, sans observation directe \| sémantique exacte de `OperatorMode.Or_Post` \| |
| `IA_Navigation_Collisions/README.md` | 107 | \| [04_pathfinding.md](04_pathfinding.md) \| `MapData`, `MapFrame`, `CellShape`, `PathfindService`, `SystemPathfind`/`Pathing`/`PathValidation` \| prouvé + inféré \| |
| `IA_Navigation_Collisions/README.md` | 108 | \| [05_collisions.md](05_collisions.md) \| composants, événements, `SystemCollision`, broadphase, sous-monde physique, rayon/footprint \| prouvé + inféré \| |
| `IA_Navigation_Collisions/fonctions/01_collision_filter.md` | 71 | # conditions (détail inféré) : présence de 0x5823025F / 0x1D659654 / |
| `IA_Navigation_Collisions/fonctions/02_position_update.md` | 39 | \| `0x58715FF1` \| composant d'état de mouvement \| `0x10` \| écrit ; **label inféré** \| |
| `IA_Navigation_Collisions/fonctions/03_entity_velocity.md` | 35 | \| `0x3548B443` \| service/évitement \| **inféré** : fournit l'impulsion de correction \| |
| `IA_Navigation_Collisions/fonctions/04_spatial_clustering.md` | 85 | ## 4. Algorithme d'affectation (inféré, cohérent avec les pools) |
| `IA_Navigation_Collisions/fonctions/06_local_steering.md` | 43 | \| `0x350FC0AA` \| ancre / cible de formation \| **inféré** \| |
| `IA_Navigation_Collisions/fonctions/06_local_steering.md` | 45 | \| `0x3548B443` \| service d'évitement \| **inféré** \| |
| `IA_Navigation_Collisions/fonctions/08_attack_surround.md` | 86 | ## 4. Algorithme de répartition (inféré, cohérent avec les noyaux) |
| `IA_Navigation_Collisions/fonctions/10_area_modifier.md` | 70 | ## 4. Sémantique de l'application (inférée) |
| `IA_Navigation_Collisions/fonctions/README.md` | 56 | > composants non nommés sont explicitement marqués **inféré**. |
| `IA_Navigation_Collisions/fonctions/README.md` | 96 | \| `0x58715FF1` \| état de mouvement (label inféré) \| `0x10` \| |
| `IA_Navigation_Collisions/fonctions/README.md` | 99 | \| `0x350FC0AA` \| ancre / rayon de cible (inféré) \| — \| |
| `objectives/00_sources_et_preuves.md` | 63 | - **prouvé / observé / inféré / reconstruction** : voir README §5. |
| `quests_social/README.md` | 119 | - **prouvé / observé / inféré / reconstruction** : voir README des autres lots. |
| `reseau_et_steam/README.md` | 119 | \| **inféré** \| déduction à partir de plusieurs faits concordants, sans observation directe \| valeur exacte de l'en-tête `unified-build-version` non capturée \| |
| `reseau_et_steam/rgame_generated/01_modele_des_echanges.md` | 64 | **Qui ouvre quoi** (observé pour le client, inféré pour le serveur à serveur) : |
| `reseau_et_steam/rgame_generated/01_modele_des_echanges.md` | 238 | leur topologie est inférée des enveloppes et du code appelant. |
| `reseau_et_steam/rgame_generated/04_common_et_config.md` | 581 | (export éditeur, base interne, autre service) est **inféré**. |
| `reseau_et_steam/rgame_generated/04_common_et_config.md` | 587 | les bits sont inférés des tests du client. |
| `reseau_et_steam/rgame_generated/05_services_serveur_et_bi.md` | 51 | est inférée des enveloppes et de `FrontServerIntegration` ; elle n'a pas été |
| `reseau_et_steam/rgame_generated/05_services_serveur_et_bi.md` | 751 | **inférée** des enveloppes et du code client ; elle n'a pas été capturée. |
| `reseau_et_steam/rgame_generated/05_services_serveur_et_bi.md` | 756 | - `DispatchBase` n'a aucun référent C# ; son rôle de base BI est inféré. |
| `reseau_et_steam/rgame_generated/06_sim_et_flatbuffers.md` | 381 | (par système, par frame) est inférée. |
| `reseau_et_steam/rgame_generated/07_messages_sans_descripteur.md` | 311 | - `DispatchBase` n'a aucun référent : son rôle de base BI est inféré. |
| `reseau_et_steam/rgame_generated/07_messages_sans_descripteur.md` | 315 | décompilé ; son usage réel est inféré. |
| `reseau_et_steam/rgame_generated/README.md` | 109 | \| **inféré** \| déduit du nom, de la topologie ou du sens du flux, sans observation directe \| |
| `reseau_et_steam/services/01_front_service.md` | 444 | **Inféré** : le routage exact vers Account/Data/Party/Matchmaking/Reward. |
| `reseau_et_steam/services/02_game_service.md` | 367 | **Inféré** : l'appel à `RewardService` depuis le serveur de jeu. |
| `reseau_et_steam/services/03_account_service.md` | 234 | d'envoyer `EndOfGameRequest` à Reward. C'est une **inférence forte** : les noms |
| `reseau_et_steam/services/03_account_service.md` | 380 | **Inféré** : le routage front → Account, et l'usage des dépendances de fin de |
| `reseau_et_steam/services/04_data_service.md` | 288 | **Inféré** : le rôle de magasin et le routage front → Data. |
| `reseau_et_steam/services/05_discovery_service.md` | 178 | **Inféré** : l'usage par un launcher ou un outil de découverte. |
| `reseau_et_steam/services/06_external_service.md` | 308 | **Inféré** : le routage front → External au login et pour l'inventaire. |
| `reseau_et_steam/services/07_game_manager_service.md` | 213 | **Inféré** : le routage front/matchmaking → GameManager. |
| `reseau_et_steam/services/08_game_manager_internal_game_service.md` | 220 | **Inféré** : la séquence de démarrage et l'usage de `GameServiceConfig` pour |
| `reseau_et_steam/services/09_matchmaking_service.md` | 293 | **Inféré** : le routage front → Matchmaking et Matchmaking → GameManager. |
| `reseau_et_steam/services/10_party_service.md` | 345 | **Inféré** : le routage front → Party et Party → front pour les validations. |
| `reseau_et_steam/services/11_reward_service.md` | 827 | **Inféré** : |
| `reseau_et_steam/services/README.md` | 47 | \| **inféré** \| déduit des noms, des directions et de la topologie, sans capture \| |
| `reseau_et_steam/services/README.md` | 50 | Quand une fiche dit « le front appelle… », c'est une **inférence de |
| `RGame/03_services_et_composition.md` | 158 | **Prouvé** : champs, signatures, files et mutex. **Inféré** : ordre exact des |
| `RGame/03_services_et_composition.md` | 312 | **Prouvé** : interfaces et propriétés. **Inféré** : moment exact de l'appel |
| `RGame/04_reseau_front_et_game.md` | 332 | **Inféré** : la suite de la chaîne de réception. |
| `RGame/04_reseau_front_et_game.md` | 428 | **Prouvé** : les callbacks et les types. **Inféré** : la stratégie de retry |
| `RGame/05_partie_simulation_et_gameplay.md` | 91 | `SimThread`, les verrous et l'outbox. **Inféré** : la cadence exacte de la |
| `RGame/05_partie_simulation_et_gameplay.md` | 210 | **Prouvé** : les champs et les types. **Inféré** : l'ordre d'application des |
| `RGame/05_partie_simulation_et_gameplay.md` | 409 | - L'ordre exact des systèmes dans `InitSystems` est inféré. |
| `RGame/06_donnees_tables_et_progression.md` | 241 | **Prouvé** : les champs et leurs offsets. **Inféré** : quels champs sont |
| `RGame/06_donnees_tables_et_progression.md` | 370 | champs est inféré. |
| `RGame/08_ui_et_viewmodels.md` | 388 | - L'ordre exact des handlers dans `UILifecycleOwner` est inféré à partir des |
| `RGame/10_plateforme_audio_et_telemetrie.md` | 122 | > « hors du thread Unity » est une inférence cohérente avec le modèle Steamworks, |
| `RGame/10_plateforme_audio_et_telemetrie.md` | 449 | > « replay » sont **inférés** ; seul `Replay.GenerateCrashMetadata()` et |
| `RGame/11_debug_outils_et_smoke_tests.md` | 510 | des display classes. **Inféré** : les conditions exactes de succès. |
| `RGame/12_echecs_limites_et_questions.md` | 52 | \| Les adresses RVA viennent-elles du même build ? \| `serveur/analysis/names_index.tsv` \| prouvé pour les noms, inféré pour la correspondance exacte \| |
| `RGame/12_echecs_limites_et_questions.md` | 61 | ## 3. Chemins inférés |
| `RGame/12_echecs_limites_et_questions.md` | 88 | ### 3.2 Chemins encore inférés |
| `RGame/12_echecs_limites_et_questions.md` | 114 | Si une fiche affirme un enchaînement, elle doit le marquer **inféré**. |
| `RGame/12_echecs_limites_et_questions.md` | 228 | \| prouver le nom d'argument de `ReplayFiles` \| `ReadVariables` pointe vers `0x6AF170`, adresse partagée \| prouver la variable, marquer le nom CLI comme inféré \| |
| `RGame/12_echecs_limites_et_questions.md` | 280 | l'état exact qui précède reste inféré. |
| `RGame/12_echecs_limites_et_questions.md` | 286 | 16. **Inféré** : `ReadyReplayState` précède `PlayReplayState` dans le flux |
| `RGame/12_echecs_limites_et_questions.md` | 337 | 2. Une inférence qui devient un fait doit être déplacée de la section 3 vers |
| `RGame/README.md` | 20 | chercher, ce qui est prouvé, et ce qui reste inféré. Elle ne recopie pas les |
| `RGame/README.md` | 42 | \| **inféré** \| déduction à partir de plusieurs faits concordants, sans observation directe \| ordre exact de deux transitions FSM \| |
| `RGame/README.md` | 110 | \| [07_options_variables_et_config.md](07_options_variables_et_config.md) \| `VariableRegister`, TOML, ligne de commande, options \| variables prouvées, CLI inférée \| |
| `RGame/fonctions/01_boot_et_init.md` | 4 | **inféré** (rôle de quelques `Init` sans `;=`). |
| `RGame/fonctions/09_plateforme.md` | 167 | provenance du thread inférée. |
| `richfx/01_cartographie.md` | 99 | \| `ScreenGlitch` \| class \| Glitch, cadrage et overlay \| intensity:ClampedFloatParameter@0x48 ; speed:FloatParameter@0x50 ; xDisplacement:ClampedFloatParameter@0x58 ; randomInferencePower:FloatParamete |
| `richfx/05_glitch_et_cadrage.md` | 12 | \| `ScreenGlitch` \| `intensity`@`0x48`, `speed`@`0x50`, `xDisplacement`@`0x58`, `randomInferencePower`@`0x60`, `linePower`@`0x68`, `colorLerp`@`0x70` \| |
| `richfx/services/04_glitch_et_cadrage.md` | 9 | \| `ScreenGlitch` \| effet \| `intensity`@`0x48`, `speed`@`0x50`, `xDisplacement`@`0x58`, `randomInferencePower`@`0x60`, `linePower`@`0x68`, `colorLerp`@`0x70`, `m_Material`@`0x78` \| |
| `signals/00_sources_et_preuves.md` | 74 | \| **inféré** \| déduction concordante, sans observation directe \| |
| `signals/07_pieges_et_limites.md` | 64 | \| `RGame/03` §8 : « ordre de distribution **inféré** » \| **prouvé** : ordre d'abonnement (`HandlerCollection.Handle` `0x1817E67A0`) \| |
| `signals/README.md` | 145 | - **inféré** : déduit de plusieurs faits concordants, sans observation directe ; |
| `signals/README.md` | 147 | distribution, autrefois « inféré » dans |
| `signals/fonctions/02_handler_collection_et_ordre.md` | 3 | **Rôle** : prouver l'**ordre** (point autrefois « inféré »), la réentrance, et |
| `stack/00_sources_et_preuves.md` | 53 | - Aucun fait marqué « inféré » ne reste : il devient prouvé (VA/asset) ou mesuré |
| `stack/05_audit_inference.md` | 1 | # 05 — Audit des mentions « inféré » |
| `stack/05_audit_inference.md` | 3 | **Rôle** : recenser **toutes** les occurrences de « inféré » dans `Documentation/` (hors `LEDGER/`) et les classer. |
| `stack/05_audit_inference.md` | 5 | Généré par `serveur/analysis/_audit_inference_doc.py`. Regénérer après chaque correction. |
| `stack/05_audit_inference.md` | 17 | \| `README.md` \| 110 \| \\| front \\| 9 services backend \\| gRPC (topologie inférée, non capturée) \\| \| |
| `stack/05_audit_inference.md` | 18 | \| `README.md` \| 236 \| 1. Toute nouvelle affirmation est **marquée** : prouvé / observé / inféré / \| |
| `stack/05_audit_inference.md` | 19 | \| `abilities/00_sources_et_preuves.md` \| 69 \| \\| **inféré** \\| déduction sans observation directe \\| \| |
| `stack/05_audit_inference.md` | 24 | \| `ai_managed/00_sources_et_preuves.md` \| 59 \| affirmation « inférée ». \| |
| `stack/05_audit_inference.md` | 28 | \| `animation/00_sources_et_preuves.md` \| 58 \| affirmation « inférée ». \| |
| `stack/05_audit_inference.md` | 34 | \| `audio/00_sources_et_preuves.md` \| 62 \| affirmation « inférée ». \| |
| `stack/05_audit_inference.md` | 38 | \| `collections/README.md` \| 155 \| - **inféré** : déduit de plusieurs faits concordants, sans observation directe ; \| |
| `stack/05_audit_inference.md` | 41 | \| `conditions/00_sources_et_preuves.md` \| 60 \| affirmation « inférée ». \| |
| `stack/05_audit_inference.md` | 44 | \| `cosmetiques/00_sources_et_preuves.md` \| 104 \| dans S1–S5 ; sinon la marquer **Inféré**. \| |
| `stack/05_audit_inference.md` | 51 | \| `entity_config/00_sources_et_preuves.md` \| 67 \| affirmation « inférée ». \| |
| `stack/05_audit_inference.md` | 57 | \| `fog_of_war/00_sources_et_preuves.md` \| 61 \| affirmation « inférée ». \| |
| `stack/05_audit_inference.md` | 60 | \| `HDRP/01_pile_et_boot.md` \| 181 \| **Inféré** : `[singleton+0x30] → [+0x1B0]` est la porte « présentation de la \| |
| `stack/05_audit_inference.md` | 61 | \| `HDRP/02_simulation_native.md` \| 100 \| **Inféré** : c'est la couche de logique floue utilisée par `aiprogram` quand \| |
| `stack/05_audit_inference.md` | 62 | \| `HDRP/02_simulation_native.md` \| 201 \| **Inféré à partir des délégués et de `CreateGame`** : \| |
| `stack/05_audit_inference.md` | 63 | \| `HDRP/03_scenes_et_cartes.md` \| 130 \| **Inféré** : ces marqueurs sont consommés par l'IA, les objectifs, la caméra et \| |
| `stack/05_audit_inference.md` | 66 | \| `HDRP/10_replays.md` \| 14 \| asset ; `inféré` = déduction à partir de plusieurs faits ; `reconstruction` = \| |
| `stack/05_audit_inference.md` | 67 | \| `IA_Navigation_Collisions/02_moteur_fuzzy.md` \| 25 \| inférence est signalée. \| |
| `stack/05_audit_inference.md` | 68 | \| `IA_Navigation_Collisions/02_moteur_fuzzy.md` \| 284 \| inférée. \| |
| `stack/05_audit_inference.md` | 69 | \| `IA_Navigation_Collisions/02_moteur_fuzzy.md` \| 296 \| **Sémantique inférée** : les entrées sont pliées de gauche à droite, et \| |
| `stack/05_audit_inference.md` | 70 | \| `IA_Navigation_Collisions/02_moteur_fuzzy.md` \| 416 \| Interprétation (inférée) : l'activation est multipliée par le poids, puis \| |
| `stack/05_audit_inference.md` | 71 | \| `IA_Navigation_Collisions/03_profils_et_assets_ia.md` \| 163 \| (inféré). \| |
| `stack/05_audit_inference.md` | 73 | \| `IA_Navigation_Collisions/04_pathfinding.md` \| 30 \| **inférés** la sémantique exacte des seuils d'arête et la **dérivation client** \| |
| `stack/05_audit_inference.md` | 74 | \| `IA_Navigation_Collisions/04_pathfinding.md` \| 152 \| et la zone jouable » reste **inférée** et sans effet sur la physique. \| |
| `stack/05_audit_inference.md` | 75 | \| `IA_Navigation_Collisions/04_pathfinding.md` \| 346 \| Un `bool` par **arête** de cellule (et non par cellule). Sémantique inférée : \| |
| `stack/05_audit_inference.md` | 76 | \| `IA_Navigation_Collisions/04_pathfinding.md` \| 381 \| \\| `+0x268`, `+0x368` \\| objets de travail (rôle inféré) \\| \| |
| `stack/05_audit_inference.md` | 77 | \| `IA_Navigation_Collisions/04_pathfinding.md` \| 413 \| stride `0x30`. Le lien exact de ce tableau avec `MapData+0x80` est **inféré** : \| |
| `stack/05_audit_inference.md` | 78 | \| `IA_Navigation_Collisions/04_pathfinding.md` \| 493 \| worker → file `+0x250` → solveur est **inféré**). \| |
| `stack/05_audit_inference.md` | 79 | \| `IA_Navigation_Collisions/05_collisions.md` \| 30 \| (impulsion, projection, pénétration) sont **inférées** : les structures natives \| |
| `stack/05_audit_inference.md` | 80 | \| `IA_Navigation_Collisions/05_collisions.md` \| 82 \| \\| Collecteur \\| Usage inféré \\| \| |
| `stack/05_audit_inference.md` | 81 | \| `IA_Navigation_Collisions/05_collisions.md` \| 175 \| « plusieurs threads » est une **inférence** (présence d'un exécuteur et d'un \| |
| `stack/05_audit_inference.md` | 82 | \| `IA_Navigation_Collisions/05_collisions.md` \| 199 \| Rôles (prouvés par les noms, inférés pour le détail) : \| |
| `stack/05_audit_inference.md` | 83 | \| `IA_Navigation_Collisions/05_collisions.md` \| 396 \| Ce qui est **inféré** : `CollisionComponent` décrit un cercle \| |
| `stack/05_audit_inference.md` | 84 | \| `IA_Navigation_Collisions/05_collisions.md` \| 551 \| exemple simulation et présentation — le rôle exact de `+0x48` est **inféré**). \| |
| `stack/05_audit_inference.md` | 85 | \| `IA_Navigation_Collisions/05_collisions.md` \| 618 \| mouvement / correction de position ; **inféré**). \| |
| `stack/05_audit_inference.md` | 86 | \| `IA_Navigation_Collisions/05_collisions.md` \| 877 \| \\| Collision 2D par cercles \\| **inféré** (aucun symbole de capsule/polygone ; `FCircle` présent) \\| \| |
| `stack/05_audit_inference.md` | 88 | \| `IA_Navigation_Collisions/05_collisions.md` \| 893 \| \\| Écriture d'une intention de `0x28` o par le handler ancré \\| **prouvée** en taille, **inférée** en sémantique \\| \| |
| `stack/05_audit_inference.md` | 89 | \| `IA_Navigation_Collisions/05_collisions.md` \| 897 \| \\| Exécution parallèle \\| **inféré** (exécuteur + compteur) \\| \| |
| `stack/05_audit_inference.md` | 90 | \| `IA_Navigation_Collisions/08_echecs_et_pieges.md` \| 297 \| \\| **Symptôme** \\| une note concluait que `0x1801710A0` / `0x180171260` / `0x180172594` n'étaient référencées que par des tables de données, |
| `stack/05_audit_inference.md` | 91 | \| `IA_Navigation_Collisions/08_echecs_et_pieges.md` \| 317 \| \\| **Correctif** \\| parler du « bloc `0x18013D3D0` » et non d'une fonction ; le tableau source exact (lien avec `MapData+0x80`) reste inféré |
| `stack/05_audit_inference.md` | 93 | \| `IA_Navigation_Collisions/08_echecs_et_pieges.md` \| 349 \| > « inconnu ». Une relecture qui transforme une inférence en certitude est un \| |
| `stack/05_audit_inference.md` | 96 | \| `IA_Navigation_Collisions/README.md` \| 45 \| \\| **inféré** \\| déduction à partir de plusieurs faits concordants, sans observation directe \\| sémantique exacte de `OperatorMode.Or_Post` \\| \| |
| `stack/05_audit_inference.md` | 97 | \| `IA_Navigation_Collisions/README.md` \| 107 \| \\| [04_pathfinding.md](04_pathfinding.md) \\| `MapData`, `MapFrame`, `CellShape`, `PathfindService`, `SystemPathfind`/`Pathing`/`PathValidation` \\| prouvé |
| `stack/05_audit_inference.md` | 98 | \| `IA_Navigation_Collisions/README.md` \| 108 \| \\| [05_collisions.md](05_collisions.md) \\| composants, événements, `SystemCollision`, broadphase, sous-monde physique, rayon/footprint \\| prouvé + inféré |
| `stack/05_audit_inference.md` | 99 | \| `IA_Navigation_Collisions/fonctions/01_collision_filter.md` \| 71 \| # conditions (détail inféré) : présence de 0x5823025F / 0x1D659654 / \| |
| `stack/05_audit_inference.md` | 100 | \| `IA_Navigation_Collisions/fonctions/02_position_update.md` \| 39 \| \\| `0x58715FF1` \\| composant d'état de mouvement \\| `0x10` \\| écrit ; **label inféré** \\| \| |
| `stack/05_audit_inference.md` | 101 | \| `IA_Navigation_Collisions/fonctions/03_entity_velocity.md` \| 35 \| \\| `0x3548B443` \\| service/évitement \\| **inféré** : fournit l'impulsion de correction \\| \| |
| `stack/05_audit_inference.md` | 102 | \| `IA_Navigation_Collisions/fonctions/04_spatial_clustering.md` \| 85 \| ## 4. Algorithme d'affectation (inféré, cohérent avec les pools) \| |
| `stack/05_audit_inference.md` | 103 | \| `IA_Navigation_Collisions/fonctions/06_local_steering.md` \| 43 \| \\| `0x350FC0AA` \\| ancre / cible de formation \\| **inféré** \\| \| |
| `stack/05_audit_inference.md` | 104 | \| `IA_Navigation_Collisions/fonctions/06_local_steering.md` \| 45 \| \\| `0x3548B443` \\| service d'évitement \\| **inféré** \\| \| |
| `stack/05_audit_inference.md` | 105 | \| `IA_Navigation_Collisions/fonctions/08_attack_surround.md` \| 86 \| ## 4. Algorithme de répartition (inféré, cohérent avec les noyaux) \| |
| `stack/05_audit_inference.md` | 106 | \| `IA_Navigation_Collisions/fonctions/10_area_modifier.md` \| 70 \| ## 4. Sémantique de l'application (inférée) \| |
| `stack/05_audit_inference.md` | 107 | \| `IA_Navigation_Collisions/fonctions/README.md` \| 56 \| > composants non nommés sont explicitement marqués **inféré**. \| |
| `stack/05_audit_inference.md` | 108 | \| `IA_Navigation_Collisions/fonctions/README.md` \| 96 \| \\| `0x58715FF1` \\| état de mouvement (label inféré) \\| `0x10` \\| \| |
| `stack/05_audit_inference.md` | 109 | \| `IA_Navigation_Collisions/fonctions/README.md` \| 99 \| \\| `0x350FC0AA` \\| ancre / rayon de cible (inféré) \\| — \\| \| |
| `stack/05_audit_inference.md` | 110 | \| `objectives/00_sources_et_preuves.md` \| 63 \| - **prouvé / observé / inféré / reconstruction** : voir README §5. \| |
| `stack/05_audit_inference.md` | 115 | \| `quests_social/README.md` \| 119 \| - **prouvé / observé / inféré / reconstruction** : voir README des autres lots. \| |
| `stack/05_audit_inference.md` | 120 | \| `reseau_et_steam/README.md` \| 119 \| \\| **inféré** \\| déduction à partir de plusieurs faits concordants, sans observation directe \\| valeur exacte de l'en-tête `unified-build-version` non capturée \\| |
| `stack/05_audit_inference.md` | 121 | \| `reseau_et_steam/rgame_generated/01_modele_des_echanges.md` \| 64 \| **Qui ouvre quoi** (observé pour le client, inféré pour le serveur à serveur) : \| |
| `stack/05_audit_inference.md` | 122 | \| `reseau_et_steam/rgame_generated/01_modele_des_echanges.md` \| 238 \| leur topologie est inférée des enveloppes et du code appelant. \| |
| `stack/05_audit_inference.md` | 123 | \| `reseau_et_steam/rgame_generated/04_common_et_config.md` \| 581 \| (export éditeur, base interne, autre service) est **inféré**. \| |
| `stack/05_audit_inference.md` | 124 | \| `reseau_et_steam/rgame_generated/04_common_et_config.md` \| 587 \| les bits sont inférés des tests du client. \| |
| `stack/05_audit_inference.md` | 125 | \| `reseau_et_steam/rgame_generated/05_services_serveur_et_bi.md` \| 51 \| est inférée des enveloppes et de `FrontServerIntegration` ; elle n'a pas été \| |
| `stack/05_audit_inference.md` | 126 | \| `reseau_et_steam/rgame_generated/05_services_serveur_et_bi.md` \| 751 \| **inférée** des enveloppes et du code client ; elle n'a pas été capturée. \| |
| `stack/05_audit_inference.md` | 127 | \| `reseau_et_steam/rgame_generated/05_services_serveur_et_bi.md` \| 756 \| - `DispatchBase` n'a aucun référent C# ; son rôle de base BI est inféré. \| |
| `stack/05_audit_inference.md` | 128 | \| `reseau_et_steam/rgame_generated/06_sim_et_flatbuffers.md` \| 381 \| (par système, par frame) est inférée. \| |
| `stack/05_audit_inference.md` | 129 | \| `reseau_et_steam/rgame_generated/07_messages_sans_descripteur.md` \| 311 \| - `DispatchBase` n'a aucun référent : son rôle de base BI est inféré. \| |
| `stack/05_audit_inference.md` | 130 | \| `reseau_et_steam/rgame_generated/07_messages_sans_descripteur.md` \| 315 \| décompilé ; son usage réel est inféré. \| |
| `stack/05_audit_inference.md` | 131 | \| `reseau_et_steam/rgame_generated/README.md` \| 109 \| \\| **inféré** \\| déduit du nom, de la topologie ou du sens du flux, sans observation directe \\| \| |
| `stack/05_audit_inference.md` | 132 | \| `reseau_et_steam/services/01_front_service.md` \| 444 \| **Inféré** : le routage exact vers Account/Data/Party/Matchmaking/Reward. \| |
| `stack/05_audit_inference.md` | 133 | \| `reseau_et_steam/services/02_game_service.md` \| 367 \| **Inféré** : l'appel à `RewardService` depuis le serveur de jeu. \| |
| `stack/05_audit_inference.md` | 134 | \| `reseau_et_steam/services/03_account_service.md` \| 234 \| d'envoyer `EndOfGameRequest` à Reward. C'est une **inférence forte** : les noms \| |
| `stack/05_audit_inference.md` | 135 | \| `reseau_et_steam/services/03_account_service.md` \| 380 \| **Inféré** : le routage front → Account, et l'usage des dépendances de fin de \| |
| `stack/05_audit_inference.md` | 136 | \| `reseau_et_steam/services/04_data_service.md` \| 288 \| **Inféré** : le rôle de magasin et le routage front → Data. \| |
| `stack/05_audit_inference.md` | 137 | \| `reseau_et_steam/services/05_discovery_service.md` \| 178 \| **Inféré** : l'usage par un launcher ou un outil de découverte. \| |
| `stack/05_audit_inference.md` | 138 | \| `reseau_et_steam/services/06_external_service.md` \| 308 \| **Inféré** : le routage front → External au login et pour l'inventaire. \| |
| `stack/05_audit_inference.md` | 139 | \| `reseau_et_steam/services/07_game_manager_service.md` \| 213 \| **Inféré** : le routage front/matchmaking → GameManager. \| |
| `stack/05_audit_inference.md` | 140 | \| `reseau_et_steam/services/08_game_manager_internal_game_service.md` \| 220 \| **Inféré** : la séquence de démarrage et l'usage de `GameServiceConfig` pour \| |
| `stack/05_audit_inference.md` | 141 | \| `reseau_et_steam/services/09_matchmaking_service.md` \| 293 \| **Inféré** : le routage front → Matchmaking et Matchmaking → GameManager. \| |
| `stack/05_audit_inference.md` | 142 | \| `reseau_et_steam/services/10_party_service.md` \| 345 \| **Inféré** : le routage front → Party et Party → front pour les validations. \| |
| `stack/05_audit_inference.md` | 143 | \| `reseau_et_steam/services/11_reward_service.md` \| 827 \| **Inféré** : \| |
| `stack/05_audit_inference.md` | 144 | \| `reseau_et_steam/services/README.md` \| 47 \| \\| **inféré** \\| déduit des noms, des directions et de la topologie, sans capture \\| \| |
| `stack/05_audit_inference.md` | 145 | \| `reseau_et_steam/services/README.md` \| 50 \| Quand une fiche dit « le front appelle… », c'est une **inférence de \| |
| `stack/05_audit_inference.md` | 147 | \| `RGame/03_services_et_composition.md` \| 158 \| **Prouvé** : champs, signatures, files et mutex. **Inféré** : ordre exact des \| |
| `stack/05_audit_inference.md` | 148 | \| `RGame/03_services_et_composition.md` \| 312 \| **Prouvé** : interfaces et propriétés. **Inféré** : moment exact de l'appel \| |
| `stack/05_audit_inference.md` | 149 | \| `RGame/04_reseau_front_et_game.md` \| 332 \| **Inféré** : la suite de la chaîne de réception. \| |
| `stack/05_audit_inference.md` | 150 | \| `RGame/04_reseau_front_et_game.md` \| 428 \| **Prouvé** : les callbacks et les types. **Inféré** : la stratégie de retry \| |
| `stack/05_audit_inference.md` | 151 | \| `RGame/05_partie_simulation_et_gameplay.md` \| 91 \| `SimThread`, les verrous et l'outbox. **Inféré** : la cadence exacte de la \| |
| `stack/05_audit_inference.md` | 152 | \| `RGame/05_partie_simulation_et_gameplay.md` \| 210 \| **Prouvé** : les champs et les types. **Inféré** : l'ordre d'application des \| |
| `stack/05_audit_inference.md` | 153 | \| `RGame/05_partie_simulation_et_gameplay.md` \| 409 \| - L'ordre exact des systèmes dans `InitSystems` est inféré. \| |
| `stack/05_audit_inference.md` | 154 | \| `RGame/06_donnees_tables_et_progression.md` \| 241 \| **Prouvé** : les champs et leurs offsets. **Inféré** : quels champs sont \| |
| `stack/05_audit_inference.md` | 156 | \| `RGame/06_donnees_tables_et_progression.md` \| 370 \| champs est inféré. \| |
| `stack/05_audit_inference.md` | 157 | \| `RGame/08_ui_et_viewmodels.md` \| 388 \| - L'ordre exact des handlers dans `UILifecycleOwner` est inféré à partir des \| |
| `stack/05_audit_inference.md` | 158 | \| `RGame/10_plateforme_audio_et_telemetrie.md` \| 122 \| > « hors du thread Unity » est une inférence cohérente avec le modèle Steamworks, \| |
| `stack/05_audit_inference.md` | 159 | \| `RGame/10_plateforme_audio_et_telemetrie.md` \| 449 \| > « replay » sont **inférés** ; seul `Replay.GenerateCrashMetadata()` et \| |
| `stack/05_audit_inference.md` | 161 | \| `RGame/11_debug_outils_et_smoke_tests.md` \| 510 \| des display classes. **Inféré** : les conditions exactes de succès. \| |
| `stack/05_audit_inference.md` | 173 | \| `RGame/README.md` \| 20 \| chercher, ce qui est prouvé, et ce qui reste inféré. Elle ne recopie pas les \| |
| `stack/05_audit_inference.md` | 174 | \| `RGame/README.md` \| 42 \| \\| **inféré** \\| déduction à partir de plusieurs faits concordants, sans observation directe \\| ordre exact de deux transitions FSM \\| \| |
| `stack/05_audit_inference.md` | 175 | \| `RGame/README.md` \| 110 \| \\| [07_options_variables_et_config.md](07_options_variables_et_config.md) \\| `VariableRegister`, TOML, ligne de commande, options \\| variables prouvées, CLI inférée \\| \| |
| `stack/05_audit_inference.md` | 176 | \| `RGame/fonctions/01_boot_et_init.md` \| 4 \| **inféré** (rôle de quelques `Init` sans `;=`). \| |
| `stack/05_audit_inference.md` | 177 | \| `RGame/fonctions/09_plateforme.md` \| 167 \| provenance du thread inférée. \| |
| `stack/05_audit_inference.md` | 179 | \| `richfx/01_cartographie.md` \| 99 \| \\| `ScreenGlitch` \\| class \\| Glitch, cadrage et overlay \\| intensity:ClampedFloatParameter@0x48 ; speed:FloatParameter@0x50 ; xDisplacement:ClampedFloatParameter@ |
| `stack/05_audit_inference.md` | 180 | \| `richfx/05_glitch_et_cadrage.md` \| 12 \| \\| `ScreenGlitch` \\| `intensity`@`0x48`, `speed`@`0x50`, `xDisplacement`@`0x58`, `randomInferencePower`@`0x60`, `linePower`@`0x68`, `colorLerp`@`0x70` \\| \| |
| `stack/05_audit_inference.md` | 182 | \| `richfx/services/04_glitch_et_cadrage.md` \| 9 \| \\| `ScreenGlitch` \\| effet \\| `intensity`@`0x48`, `speed`@`0x50`, `xDisplacement`@`0x58`, `randomInferencePower`@`0x60`, `linePower`@`0x68`, `colorLer |
| `stack/05_audit_inference.md` | 183 | \| `signals/00_sources_et_preuves.md` \| 74 \| \\| **inféré** \\| déduction concordante, sans observation directe \\| \| |
| `stack/05_audit_inference.md` | 186 | \| `signals/README.md` \| 145 \| - **inféré** : déduit de plusieurs faits concordants, sans observation directe ; \| |
| `stack/05_audit_inference.md` | 188 | \| `signals/README.md` \| 147 \| distribution, autrefois « inféré » dans \| |
| `stack/05_audit_inference.md` | 189 | \| `signals/fonctions/02_handler_collection_et_ordre.md` \| 3 \| **Rôle** : prouver l'**ordre** (point autrefois « inféré »), la réentrance, et \| |
| `stack/05_audit_inference.md` | 190 | \| `stack/00_sources_et_preuves.md` \| 53 \| - Aucun fait marqué « inféré » ne reste : il devient prouvé (VA/asset) ou mesuré \| |
| `stack/05_audit_inference.md` | 191 | \| `stack/README.md` \| 24 \| - Tout fait « inféré » doit être converti en **prouvé** ou en **mesure** avant \| |
| `stack/05_audit_inference.md` | 192 | \| `steam/06_craft_et_doublons.md` \| 136 \| La rareté vient de `EntitlementConfig` (`ExplicitRarity` ou inférée). \| |
| `stack/05_audit_inference.md` | 194 | \| `systems/README.md` \| 173 \| - **inféré** : déduit de plusieurs faits concordants, sans observation directe. \| |
| `stack/05_audit_inference.md` | 195 | \| `systems/fonctions/README.md` \| 23 \| - **inféré** : déduit, marqué comme tel. \| |
| `stack/05_audit_inference.md` | 196 | \| `ui_menus/01_pile_retail.md` \| 5 \| Statut : **complet** pour la structure. Les points marqués « inféré » sont \| |
| `stack/05_audit_inference.md` | 197 | \| `ui_menus/02_boot.md` \| 6 \| branche `UpdateVisibility` restent partiellement inférées. \| |
| `stack/05_audit_inference.md` | 198 | \| `ui_menus/04_canvas_et_prefabs.md` \| 426 \| prouvés ou inférés. \| |
| `stack/05_audit_inference.md` | 199 | \| `ui_menus/05_runtime.md` \| 83 \| Le booléen `[+0x30][+0x10]` est **inféré** comme l'état « UI 3D / cockpit \| |
| `stack/05_audit_inference.md` | 200 | \| `ui_menus/11_etat_et_verifications.md` \| 83 \| \\| choix du type de pool \\| création **prouvée** dans `UIPoolManager.Init` ; condition `IsModal` inférée \\| `Init` construit `UIObjectCollectionPool` et |
| `stack/05_audit_inference.md` | 201 | \| `ui_menus/11_etat_et_verifications.md` \| 84 \| \\| affectation concrète des buckets \\| inférée \\| constantes inlinées dans le binaire \\| granularité de libération \\| \| |
| `stack/05_audit_inference.md` | 202 | \| `ui_menus/15_dialogues_secondaires.md` \| 800 \| \\| `-518163228` \\| `Doozy.UIManager.UIContainer` (inféré) \\| les 22 \\| conteneur Doozy, pas un VM de jeu \\| \| |
| `stack/05_audit_inference.md` | 203 | \| `ui_menus/README.md` \| 85 \| Les fiches signalent explicitement les inférences. En cas de doute, la source retail (asset 2026 ou désassemblage) prime. \| |
| `stack/05_audit_inference.md` | 204 | \| `ui_menus/services/03_addressables_et_memoire.md` \| 52 \| **Preuve** : l'énumération est dans `RGame.Const/Uncapped/RGameConsts.cs`. L'affectation concrète des chargements est **inférée** : les const |
| `stack/05_audit_inference.md` | 205 | \| `ui_menus/services/04_localisation_service.md` \| 152 \| **Inféré** : `LocalizeStringBindTMP` ne s'abonne pas à `LocalizationSettings.SelectedLocaleChanged`. Si on change de locale à chaud, les textes |
| `stack/05_audit_inference.md` | 206 | \| `ui_menus/services/06_uipoolmanager_et_pools.md` \| 141 \| les deux constructeurs est **inféré** de `IsModal`, mais les deux `newobj` et \| |
| `stack/05_audit_inference.md` | 207 | \| `ui_menus/services/08_uimenucontroller_et_navigation.md` \| 70 \| Le booléen `[+0x30][+0x10]` est **inféré** comme « UI 3D / cockpit actif ». `OnCockpitLoaded` et `On3dUIEnabledChanged` rappellent `Up |
| `stack/05_audit_inference.md` | 208 | \| `ui_menus/services/12_canvas_et_rendu.md` \| 72 \| L'ancienne note « mapping inféré » est donc levée. \| |
| `stack/05_audit_inference.md` | 209 | \| `ui_menus/services/README.md` \| 122 \| **Reste inféré** : \| |
| `stack/05_audit_inference.md` | 212 | \| `ui_menus/shaders/11_animations_et_transitions.md` \| 16 \| \\| Ordre exact aller/retour d'un cycle PingPong \\| IL de `GetAdjustedProgress` + données \\| **Inféré** \\| \| |
| `stack/05_audit_inference.md` | 213 | \| `ui_menus/shaders/11_animations_et_transitions.md` \| 336 \| 4. **`Initialize()` est différé.** Il démarre la coroutine `InitializeLater` ; les références et la validation du `CanvasGroup` sont donc p |
| `stack/05_audit_inference.md` | 222 | \| `ui_vm/00_sources_et_preuves.md` \| 53 \| affirmation « inférée ». \| |
| `stack/05_audit_inference.md` | 225 | \| `utils/08_verifications.md` \| 56 \| Le mot « inféré » n'apparaît que dans [`00`](00_sources_et_preuves.md) §5 et \| |
| `stack/05_audit_inference.md` | 228 | \| `world_input/README.md` \| 113 \| - **prouvé / observé / inféré / reconstruction** : voir README des autres lots. \| |
| `stack/README.md` | 24 | - Tout fait « inféré » doit être converti en **prouvé** ou en **mesure** avant |
| `steam/06_craft_et_doublons.md` | 136 | La rareté vient de `EntitlementConfig` (`ExplicitRarity` ou inférée). |
| `systems/README.md` | 173 | - **inféré** : déduit de plusieurs faits concordants, sans observation directe. |
| `systems/fonctions/README.md` | 23 | - **inféré** : déduit, marqué comme tel. |
| `ui_menus/01_pile_retail.md` | 5 | Statut : **complet** pour la structure. Les points marqués « inféré » sont |
| `ui_menus/02_boot.md` | 6 | branche `UpdateVisibility` restent partiellement inférées. |
| `ui_menus/04_canvas_et_prefabs.md` | 426 | prouvés ou inférés. |
| `ui_menus/05_runtime.md` | 83 | Le booléen `[+0x30][+0x10]` est **inféré** comme l'état « UI 3D / cockpit |
| `ui_menus/11_etat_et_verifications.md` | 83 | \| choix du type de pool \| création **prouvée** dans `UIPoolManager.Init` ; condition `IsModal` inférée \| `Init` construit `UIObjectCollectionPool` et `UIObjectModalPool` ; seules deux sous-classes \| c |
| `ui_menus/11_etat_et_verifications.md` | 84 | \| affectation concrète des buckets \| inférée \| constantes inlinées dans le binaire \| granularité de libération \| |
| `ui_menus/15_dialogues_secondaires.md` | 800 | \| `-518163228` \| `Doozy.UIManager.UIContainer` (inféré) \| les 22 \| conteneur Doozy, pas un VM de jeu \| |
| `ui_menus/README.md` | 85 | Les fiches signalent explicitement les inférences. En cas de doute, la source retail (asset 2026 ou désassemblage) prime. |
| `ui_menus/services/03_addressables_et_memoire.md` | 52 | **Preuve** : l'énumération est dans `RGame.Const/Uncapped/RGameConsts.cs`. L'affectation concrète des chargements est **inférée** : les constantes sont inlinées dans le binaire, aucun appel `AssetMemo |
| `ui_menus/services/04_localisation_service.md` | 152 | **Inféré** : `LocalizeStringBindTMP` ne s'abonne pas à `LocalizationSettings.SelectedLocaleChanged`. Si on change de locale à chaud, les textes déjà affichés peuvent rester dans l'ancienne langue jusq |
| `ui_menus/services/06_uipoolmanager_et_pools.md` | 141 | les deux constructeurs est **inféré** de `IsModal`, mais les deux `newobj` et |
| `ui_menus/services/08_uimenucontroller_et_navigation.md` | 70 | Le booléen `[+0x30][+0x10]` est **inféré** comme « UI 3D / cockpit actif ». `OnCockpitLoaded` et `On3dUIEnabledChanged` rappellent `UpdateVisibility(true)`. |
| `ui_menus/services/12_canvas_et_rendu.md` | 72 | L'ancienne note « mapping inféré » est donc levée. |
| `ui_menus/services/README.md` | 122 | **Reste inféré** : |
| `ui_menus/services/README.md` | 124 | - le choix exact du type de pool (`IsModal` → `UIObjectModalPool`, sinon `UIObjectCollectionPool`) : les deux constructeurs et les deux seules sous-classes sont prouvés dans `Init`, la condition exact |
| `ui_menus/shaders/11_animations_et_transitions.md` | 16 | \| Ordre exact aller/retour d'un cycle PingPong \| IL de `GetAdjustedProgress` + données \| **Inféré** \| |
| `ui_menus/shaders/11_animations_et_transitions.md` | 336 | 4. **`Initialize()` est différé.** Il démarre la coroutine `InitializeLater` ; les références et la validation du `CanvasGroup` sont donc prêtes au plus tôt à la frame suivante (**Inféré** à partir du |
| `ui_menus/shaders/11_animations_et_transitions.md` | 414 | `Loops = 0` signifie **une seule passe**. `Loops = -1` signifie **infini**. `Loops = 5` produit 5 cycles : c'est ce que montrent les `CountdownTimer` (5 brackets qui pulsent 5 fois sur 5 secondes) et  |
| `ui_menus/shaders/11_animations_et_transitions.md` | 868 | Le câblage est prouvé dans `UIInGameContent.prefab`. Le corps IL exact qui les joue n'a pas été récupéré (`Invalid instruction` sur `CommandPanel`), mais `PlayTechResearchChangedAnim` est appelé par ` |
| `ui_menus/shaders/12_pieges_et_limites.md` | 264 | \| Sondes `CommandPanel` \| récupérer le corps IL qui joue `FadeOut` \| `Invalid instruction` / `Jump target not found` \| câblage prouvé + lecture reverse inférée \| |
| `ui_menus/shaders/12_pieges_et_limites.md` | 277 | \| 2 \| `m_CommonParameters` manque pour les passes HDRP de `SG_UiBlur` / `SG_UiMinimap` \| association nom ↔ offset **inférée** \| noms lus dans les instructions et l'ordre du graphe \| parameter blob HDR |
| `ui_menus/shaders/12_pieges_et_limites.md` | 285 | \| 10 \| Les déclencheurs des dialogues `33`, `35`, `37`, `38`, `41`, `43`, `44`, `45`, `75` sont inférés \| enchaînement non prouvé \| suivre `UIPrefabTable` et les clés de suite \| désassembler les handl |
| `ui_vm/00_sources_et_preuves.md` | 53 | affirmation « inférée ». |
| `utils/08_verifications.md` | 56 | Le mot « inféré » n'apparaît que dans [`00`](00_sources_et_preuves.md) §5 et |
| `world_input/README.md` | 113 | - **prouvé / observé / inféré / reconstruction** : voir README des autres lots. |

## 2. Limites de méthode (prouvées par épuisement)

| Fichier | Ligne | Extrait |
|---|---:|---|
| `ai_managed/00_sources_et_preuves.md` | 55 | - Le moteur flou natif (fuzzy sets, inférence, pathfinding) est documenté dans |
| `ai_managed/03_dependances.md` | 67 | \| moteur flou natif (fuzzy sets, inférence, pathfinding) \| [`../IA_Navigation_Collisions/`](../IA_Navigation_Collisions/README.md) \| |
| `deck_unite/README.md` | 127 | **Ouvert / inféré** : **aucun point de documentation**. Les anciennes limites |
| `HDRP/README.md` | 23 | \| **Inféré** \| déduit de plusieurs faits, sans symbole explicite \| |
| `IA_Navigation_Collisions/02_moteur_fuzzy.md` | 24 | l'arbitrage final restent **inférés** (corps IL stubs, natif strippé). Chaque |
| `reseau_et_steam/services/README.md` | 39 | 9. **Preuves et limites** : ce qui est prouvé, observé, inféré ou reconstruit. |
| `reseau_et_steam/services/README.md` | 391 | ## 9. Limites (inférées) |
| `stack/05_audit_inference.md` | 64 | \| `HDRP/09_etat_et_limites.md` \| 3 \| **Rôle** : journal vivant de ce qui est prouvé, inféré, reconstruit ou ouvert. \| |
| `stack/05_audit_inference.md` | 65 | \| `HDRP/09_etat_et_limites.md` \| 148 \| ## 3. Ce qui est inféré \| |
| `stack/05_audit_inference.md` | 94 | \| `IA_Navigation_Collisions/09_etat_et_limites.md` \| 23 \| \\| Sémantique `OperatorMode` / `Arithmetic` \\| **valeurs prouvées**, pliage **inféré** \\| ordre exact, précédence \\| \| |
| `stack/05_audit_inference.md` | 95 | \| `IA_Navigation_Collisions/09_etat_et_limites.md` \| 95 \| ## 3. Ce qui est inféré \| |
| `stack/05_audit_inference.md` | 162 | \| `RGame/12_echecs_limites_et_questions.md` \| 52 \| \\| Les adresses RVA viennent-elles du même build ? \\| `serveur/analysis/names_index.tsv` \\| prouvé pour les noms, inféré pour la correspondance exact |
| `stack/05_audit_inference.md` | 163 | \| `RGame/12_echecs_limites_et_questions.md` \| 61 \| ## 3. Chemins inférés \| |
| `stack/05_audit_inference.md` | 165 | \| `RGame/12_echecs_limites_et_questions.md` \| 88 \| ### 3.2 Chemins encore inférés \| |
| `stack/05_audit_inference.md` | 166 | \| `RGame/12_echecs_limites_et_questions.md` \| 114 \| Si une fiche affirme un enchaînement, elle doit le marquer **inféré**. \| |
| `stack/05_audit_inference.md` | 168 | \| `RGame/12_echecs_limites_et_questions.md` \| 228 \| \\| prouver le nom d'argument de `ReplayFiles` \\| `ReadVariables` pointe vers `0x6AF170`, adresse partagée \\| prouver la variable, marquer le nom CLI |
| `stack/05_audit_inference.md` | 169 | \| `RGame/12_echecs_limites_et_questions.md` \| 280 \| l'état exact qui précède reste inféré. \| |
| `stack/05_audit_inference.md` | 170 | \| `RGame/12_echecs_limites_et_questions.md` \| 286 \| 16. **Inféré** : `ReadyReplayState` précède `PlayReplayState` dans le flux \| |
| `stack/05_audit_inference.md` | 171 | \| `RGame/12_echecs_limites_et_questions.md` \| 337 \| 2. Une inférence qui devient un fait doit être déplacée de la section 3 vers \| |
| `stack/05_audit_inference.md` | 185 | \| `signals/07_pieges_et_limites.md` \| 64 \| \\| `RGame/03` §8 : « ordre de distribution **inféré** » \\| **prouvé** : ordre d'abonnement (`HandlerCollection.Handle` `0x1817E67A0`) \\| \| |
| `stack/05_audit_inference.md` | 217 | \| `ui_menus/shaders/12_pieges_et_limites.md` \| 264 \| \\| Sondes `CommandPanel` \\| récupérer le corps IL qui joue `FadeOut` \\| `Invalid instruction` / `Jump target not found` \\| câblage prouvé + lecture |
| `stack/05_audit_inference.md` | 218 | \| `ui_menus/shaders/12_pieges_et_limites.md` \| 277 \| \\| 2 \\| `m_CommonParameters` manque pour les passes HDRP de `SG_UiBlur` / `SG_UiMinimap` \\| association nom ↔ offset **inférée** \\| noms lus dans l |
| `stack/05_audit_inference.md` | 220 | \| `ui_menus/shaders/12_pieges_et_limites.md` \| 285 \| \\| 10 \\| Les déclencheurs des dialogues `33`, `35`, `37`, `38`, `41`, `43`, `44`, `45`, `75` sont inférés \\| enchaînement non prouvé \\| suivre `UIP |
| `stack/05_audit_inference.md` | 235 | \| `ai_managed/00_sources_et_preuves.md` \| 55 \| - Le moteur flou natif (fuzzy sets, inférence, pathfinding) est documenté dans \| |
| `stack/05_audit_inference.md` | 236 | \| `ai_managed/03_dependances.md` \| 67 \| \\| moteur flou natif (fuzzy sets, inférence, pathfinding) \\| [`../IA_Navigation_Collisions/`](../IA_Navigation_Collisions/README.md) \\| \| |
| `stack/05_audit_inference.md` | 238 | \| `deck_unite/README.md` \| 127 \| **Ouvert / inféré** : **aucun point de documentation**. Les anciennes limites \| |
| `stack/05_audit_inference.md` | 239 | \| `HDRP/README.md` \| 23 \| \\| **Inféré** \\| déduit de plusieurs faits, sans symbole explicite \\| \| |
| `stack/05_audit_inference.md` | 240 | \| `IA_Navigation_Collisions/02_moteur_fuzzy.md` \| 24 \| l'arbitrage final restent **inférés** (corps IL stubs, natif strippé). Chaque \| |
| `stack/05_audit_inference.md` | 241 | \| `reseau_et_steam/services/README.md` \| 39 \| 9. **Preuves et limites** : ce qui est prouvé, observé, inféré ou reconstruit. \| |
| `stack/05_audit_inference.md` | 242 | \| `reseau_et_steam/services/README.md` \| 391 \| ## 9. Limites (inférées) \| |
| `stack/05_audit_inference.md` | 246 | \| `ui_menus/shaders/12_pieges_et_limites.md` \| 298 \| 1. **Source** : la valeur vient-elle d'un asset, d'un DXBC ou d'un dump IL ? Sinon, la marquer **Inféré**. \| |
| `ui_menus/shaders/12_pieges_et_limites.md` | 298 | 1. **Source** : la valeur vient-elle d'un asset, d'un DXBC ou d'un dump IL ? Sinon, la marquer **Inféré**. |

## 3. Méthode (référence)

| Fichier | Ligne | Extrait |
|---|---:|---|
| `abilities/00_sources_et_preuves.md` | 72 | **État** : aucune affirmation de ce dossier n'est « inférée ». |
| `abilities/README.md` | 164 | - **inféré** : déduit sans observation directe ; à ce jour **aucune affirmation |
| `abilities/README.md` | 165 | de ce dossier n'est « inférée »** : les points qui l'étaient (mapping |
| `ai_managed/00_sources_et_preuves.md` | 58 | - **prouvé / observé / inféré / reconstruction** : voir README §5. Aucune |
| `ai_managed/README.md` | 25 | - ce n'est **pas** le moteur flou natif (fuzzy sets, inférence, pathfinding) : |
| `ai_managed/README.md` | 160 | - **inféré** : déduit sans observation ; à ce jour **aucune affirmation de ce |
| `ai_managed/README.md` | 161 | dossier n'est « inférée »**. |
| `animation/00_sources_et_preuves.md` | 57 | - **prouvé / observé / inféré / reconstruction** : voir README §5. Aucune |
| `animation/README.md` | 160 | - **inféré** : déduit sans observation ; à ce jour **aucune affirmation de ce |
| `animation/README.md` | 161 | dossier n'est « inférée »**. |
| `assembly_csharp/00_sources_et_preuves.md` | 41 | - **prouvé / observé / inféré / reconstruction** : aucune affirmation inférée. |
| `assembly_csharp/README.md` | 112 | - **prouvé / observé / inféré / reconstruction** : aucune affirmation inférée. |
| `audio/00_sources_et_preuves.md` | 61 | - **prouvé / observé / inféré / reconstruction** : voir README §5. Aucune |
| `audio/README.md` | 146 | - **inféré** : déduit sans observation ; à ce jour **aucune affirmation de ce |
| `audio/README.md` | 147 | dossier n'est « inférée »**. |
| `collections/00_sources_et_preuves.md` | 9 | marquée « inférée » : les points qui l'étaient ont été prouvés par |
| `collections/README.md` | 156 | à ce jour **aucune affirmation de ce dossier n'est « inférée »** : les points |
| `conditions/00_sources_et_preuves.md` | 59 | - **prouvé / observé / inféré / reconstruction** : voir README §5. Aucune |
| `conditions/README.md` | 178 | - **inféré** : déduit sans observation ; à ce jour **aucune affirmation de ce |
| `conditions/README.md` | 179 | dossier n'est « inférée »**. |
| `deck_unite/00_sources_et_preuves.md` | 110 | **Règle** : avant de réutiliser une affirmation d'un ancien document ou d'un brouillon de code, la retrouver dans S1–S5. Si elle n'y est pas, la marquer **Inféré**. |
| `deck_unite/04_persistance_et_comptes.md` | 121 | Décodé par IL (`asm_tool dump`), sans inférence : |
| `deck_unite/13_pieges_et_limites.md` | 112 | \| 1 \| ~~le repli exact du deck quand `SelectedDeck` est vide est inféré~~ **résolu** (`GetSelectedDeck` décodé par IL : `PremadeDecks[0]` → `Decks[0]` → deck vide nommé `"SelectedDeck"`, puis `Save`)  |
| `deck_unite/README.md` | 33 | \| **Inféré** \| déduit d'un ensemble cohérent, sans preuve directe \| |
| `deck_unite/README.md` | 137 | - **repli du deck vide** (`ClientDeckSelector.GetSelectedDeck`, `0x183CD0190`) : décodé par IL, sans inférence (`PremadeDecks[0]` → `Decks[0]` → deck vide nommé `"SelectedDeck"`, puis sauvegarde) ; |
| `deck_unite/fonctions/03_serialisation_et_hex.md` | 5 | Le format hex est désormais **entièrement décodé** (plus d'inférence). |
| `entity_config/00_sources_et_preuves.md` | 66 | - **prouvé / observé / inféré / reconstruction** : voir README §5. Aucune |
| `entity_config/README.md` | 174 | - **inféré** : déduit sans observation ; à ce jour **aucune affirmation de ce |
| `entity_config/README.md` | 175 | dossier n'est « inférée »**. |
| `fixed_point/00_sources_et_preuves.md` | 42 | - **prouvé / observé / inféré / reconstruction** : aucune affirmation inférée. |
| `fixed_point/README.md` | 107 | - **prouvé / observé / inféré / reconstruction** : aucune affirmation inférée. |
| `fog_of_war/00_sources_et_preuves.md` | 60 | - **prouvé / observé / inféré / reconstruction** : voir README §5. Aucune |
| `fog_of_war/README.md` | 175 | - **inféré** : déduit sans observation ; à ce jour **aucune affirmation de ce |
| `fog_of_war/README.md` | 176 | dossier n'est « inférée »**. |
| `IA_Navigation_Collisions/03_profils_et_assets_ia.md` | 366 | 3. Le matchmaking choisit un deck au hasard parmi `_decks` (inféré : aucune |
| `IA_Navigation_Collisions/04_pathfinding.md` | 926 | ## 9. Preuves vs inférences |
| `IA_Navigation_Collisions/05_collisions.md` | 866 | ## 11. Preuves vs inférences |
| `IA_Navigation_Collisions/05_collisions.md` | 878 | \| Résolution par steering, pas par impulsion \| **inféré** (aucun symbole de solveur ; ordre des systèmes) \| |
| `IA_Navigation_Collisions/07_outils_et_methodes.md` | 451 | 8. Marquer chaque affirmation **prouvé / inféré / reconstruction** dans la |
| `IA_Navigation_Collisions/08_echecs_et_pieges.md` | 338 | \| Sémantique exacte de `OperatorMode.Or_Post` / `And_Post` \| **inférée** (pliage gauche→droite, `Default` = assignation) \| aucun symbole, aucune doc \| |
| `IA_Navigation_Collisions/08_echecs_et_pieges.md` | 348 | > **Règle** : toute fiche doit marquer ces points comme « inféré » ou |
| `IA_Navigation_Collisions/09_etat_et_limites.md` | 3 | **Rôle** : photographie honnête de ce qui est **établi**, **inféré**, |
| `IA_Navigation_Collisions/README.md` | 105 | \| [02_moteur_fuzzy.md](02_moteur_fuzzy.md) \| inputs, sets, opérateurs, règles, crisp outputs, défuzzification, tables d'enums \| prouvé + inféré \| |
| `IA_Navigation_Collisions/README.md` | 112 | \| [09_etat_et_limites.md](09_etat_et_limites.md) \| ce qui est prouvé, inféré, résolu ; limites de méthode \| vivant \| |
| `IA_Navigation_Collisions/fonctions/01_collision_filter.md` | 5 | **Niveau** : prouvé (calls, pools, écriture de flag) + inféré (sémantique exacte |
| `IA_Navigation_Collisions/fonctions/02_position_update.md` | 5 | **Niveau** : **prouvé** (orchestration, pools, formules, primitives) + **inféré** |
| `IA_Navigation_Collisions/fonctions/03_entity_velocity.md` | 5 | **Niveau** : **prouvé** (orchestration, noyau, formules) + **inféré** (labels |
| `IA_Navigation_Collisions/fonctions/04_spatial_clustering.md` | 5 | **Niveau** : **prouvé** (orchestration, pools, taskflow) + **inféré** |
| `IA_Navigation_Collisions/fonctions/06_local_steering.md` | 5 | **Niveau** : **prouvé** (orchestration, deux noyaux, primitives) + **inféré** |
| `IA_Navigation_Collisions/fonctions/07_circumvent.md` | 5 | **Niveau** : **prouvé** (orchestration, pools, noyau) + **inféré** (labels |
| `IA_Navigation_Collisions/fonctions/08_attack_surround.md` | 5 | **Niveau** : **prouvé** (orchestration, pools, deux dispatcheurs) + **inféré** |
| `IA_Navigation_Collisions/fonctions/09_circling.md` | 5 | **Niveau** : **prouvé** (orchestration, reset, trois passes) + **inféré** |
| `IA_Navigation_Collisions/fonctions/11_path_validation.md` | 5 | **Niveau** : **prouvé** (orchestration, pools, noyau) + **inféré** (labels des |
| `IA_Navigation_Collisions/fonctions/12_height.md` | 5 | **Niveau** : **prouvé** (orchestration, pools, deux passes) + **inféré** |
| `IA_Navigation_Collisions/fonctions/13_ai_native.md` | 9 | **Niveau** : **prouvé** (signatures, boucle, ordre, appels) + **inféré** |
| `IA_Navigation_Collisions/fonctions/README.md` | 18 | **Adresse** : 0x...  **Signature** : ...  **Niveau** : prouvé/inféré |
| `objectives/00_sources_et_preuves.md` | 64 | Aucune affirmation « inférée » dans ce dossier. |
| `objectives/README.md` | 156 | - **inféré** : déduit sans observation ; à ce jour **aucune affirmation de ce |
| `objectives/README.md` | 157 | dossier n'est « inférée »** : l'enchaînement des états et le rôle des unités |
| `quests_social/00_sources_et_preuves.md` | 49 | - **prouvé / observé / inféré / reconstruction** : aucune affirmation inférée. |
| `quests_social/README.md` | 120 | Aucune affirmation « inférée ». |
| `replay/00_sources_et_preuves.md` | 43 | - **prouvé / observé / inféré / reconstruction** : aucune affirmation inférée. |
| `replay/README.md` | 110 | - **prouvé / observé / inféré / reconstruction** : aucune affirmation inférée. |
| `reseau_et_steam/10_etat_limites_et_questions.md` | 4 | ce qui reste inféré, lister les contradictions résolues et les mesures à |
| `RGame/02_cycle_de_vie_et_etats.md` | 64 | \| Méthode \| Rôle inféré \| |
| `RGame/02_cycle_de_vie_et_etats.md` | 317 | `Simulation_SimulationShutdownUIFlow`. **Inféré** : il n'est plus atteint par |
| `RGame/04_reseau_front_et_game.md` | 318 | **Prouvé** : les types et la méthode. **Inféré** : la politique de sanction |
| `RGame/06_donnees_tables_et_progression.md` | 194 | **Prouvé** : les types et la méthode `FromProto`. **Inféré** : l'ordre exact |
| `RGame/06_donnees_tables_et_progression.md` | 316 | **Inféré** : la stratégie de résolution de conflit entre cache local et |
| `RGame/07_options_variables_et_config.md` | 211 | **Prouvé** : classes, méthodes, clés. **Inféré** : ordre de priorité exact |
| `RGame/07_options_variables_et_config.md` | 327 | « désabonner → charger → réabonner ». **Inféré** : la règle exacte « la |
| `RGame/10_plateforme_audio_et_telemetrie.md` | 172 | **Prouvé** : classes, champs, constantes, méthodes, adresses. **Inféré** : la |
| `RGame/10_plateforme_audio_et_telemetrie.md` | 411 | **Prouvé** : les méthodes et les types protobuf. **Inféré** : la cadence |
| `RGame/10_plateforme_audio_et_telemetrie.md` | 506 | **Prouvé** : le handler, les configurations et les méthodes. **Inféré** : la |
| `RGame/11_debug_outils_et_smoke_tests.md` | 111 | > **Plus d'inférence** : le nom n'est plus deviné — il est calculé par |
| `RGame/12_echecs_limites_et_questions.md` | 66 | qui ne sont donc plus des inférences : |
| `RGame/12_echecs_limites_et_questions.md` | 113 | **Règle** : ne pas transformer une inférence en fait dans une fiche voisine. |
| `RGame/12_echecs_limites_et_questions.md` | 171 | **Inféré** : elle n'est plus atteinte par la FSM actuelle ; c'est un reliquat. |
| `RGame/12_echecs_limites_et_questions.md` | 371 | \| chaîne de fin de partie présentée comme un enchaînement prouvé \| `SimEvent_GameCompleted` → `EndOfGameRequest` est prouvé ; `ProcessEndOfGameResponse` → `MatchDataManager.EndOfGameResponse` reste in |
| `RGame/12_echecs_limites_et_questions.md` | 372 | \| sections Bugsnag « game », « config », « replay » \| exemples **inférés** : les valeurs ne sont pas lisibles dans les stubs \| `CrashMetadata.cs`, `BugsnagCrashReporter.cs` \| |
| `RGame/fonctions/README.md` | 24 | **Niveau** : prouvé / observé / inféré |
| `richfx/00_sources_et_preuves.md` | 48 | - **prouvé / observé / inféré / reconstruction** : aucune affirmation inférée. |
| `richfx/README.md` | 122 | - **prouvé / observé / inféré / reconstruction** : aucune affirmation inférée. |
| `signals/00_sources_et_preuves.md` | 77 | **État** : aucune affirmation de ce dossier n'est « inférée ». Le seul point qui |
| `signals/README.md` | 146 | à ce jour **aucune affirmation de ce dossier n'est « inférée »** : l'ordre de |
| `stack/05_audit_inference.md` | 20 | \| `abilities/00_sources_et_preuves.md` \| 72 \| **État** : aucune affirmation de ce dossier n'est « inférée ». \| |
| `stack/05_audit_inference.md` | 21 | \| `abilities/README.md` \| 164 \| - **inféré** : déduit sans observation directe ; à ce jour **aucune affirmation \| |
| `stack/05_audit_inference.md` | 22 | \| `abilities/README.md` \| 165 \| de ce dossier n'est « inférée »** : les points qui l'étaient (mapping \| |
| `stack/05_audit_inference.md` | 23 | \| `ai_managed/00_sources_et_preuves.md` \| 58 \| - **prouvé / observé / inféré / reconstruction** : voir README §5. Aucune \| |
| `stack/05_audit_inference.md` | 25 | \| `ai_managed/README.md` \| 160 \| - **inféré** : déduit sans observation ; à ce jour **aucune affirmation de ce \| |
| `stack/05_audit_inference.md` | 26 | \| `ai_managed/README.md` \| 161 \| dossier n'est « inférée »**. \| |
| `stack/05_audit_inference.md` | 27 | \| `animation/00_sources_et_preuves.md` \| 57 \| - **prouvé / observé / inféré / reconstruction** : voir README §5. Aucune \| |
| `stack/05_audit_inference.md` | 29 | \| `animation/README.md` \| 160 \| - **inféré** : déduit sans observation ; à ce jour **aucune affirmation de ce \| |
| `stack/05_audit_inference.md` | 30 | \| `animation/README.md` \| 161 \| dossier n'est « inférée »**. \| |
| `stack/05_audit_inference.md` | 31 | \| `assembly_csharp/00_sources_et_preuves.md` \| 41 \| - **prouvé / observé / inféré / reconstruction** : aucune affirmation inférée. \| |
| `stack/05_audit_inference.md` | 32 | \| `assembly_csharp/README.md` \| 112 \| - **prouvé / observé / inféré / reconstruction** : aucune affirmation inférée. \| |
| `stack/05_audit_inference.md` | 33 | \| `audio/00_sources_et_preuves.md` \| 61 \| - **prouvé / observé / inféré / reconstruction** : voir README §5. Aucune \| |
| `stack/05_audit_inference.md` | 35 | \| `audio/README.md` \| 146 \| - **inféré** : déduit sans observation ; à ce jour **aucune affirmation de ce \| |
| `stack/05_audit_inference.md` | 36 | \| `audio/README.md` \| 147 \| dossier n'est « inférée »**. \| |
| `stack/05_audit_inference.md` | 37 | \| `collections/00_sources_et_preuves.md` \| 9 \| marquée « inférée » : les points qui l'étaient ont été prouvés par \| |
| `stack/05_audit_inference.md` | 39 | \| `collections/README.md` \| 156 \| à ce jour **aucune affirmation de ce dossier n'est « inférée »** : les points \| |
| `stack/05_audit_inference.md` | 40 | \| `conditions/00_sources_et_preuves.md` \| 59 \| - **prouvé / observé / inféré / reconstruction** : voir README §5. Aucune \| |
| `stack/05_audit_inference.md` | 42 | \| `conditions/README.md` \| 178 \| - **inféré** : déduit sans observation ; à ce jour **aucune affirmation de ce \| |
| `stack/05_audit_inference.md` | 43 | \| `conditions/README.md` \| 179 \| dossier n'est « inférée »**. \| |
| `stack/05_audit_inference.md` | 45 | \| `deck_unite/04_persistance_et_comptes.md` \| 121 \| Décodé par IL (`asm_tool dump`), sans inférence : \| |
| `stack/05_audit_inference.md` | 46 | \| `deck_unite/13_pieges_et_limites.md` \| 112 \| \\| 1 \\| ~~le repli exact du deck quand `SelectedDeck` est vide est inféré~~ **résolu** (`GetSelectedDeck` décodé par IL : `PremadeDecks[0]` → `Decks[0]`  |
| `stack/05_audit_inference.md` | 47 | \| `deck_unite/README.md` \| 33 \| \\| **Inféré** \\| déduit d'un ensemble cohérent, sans preuve directe \\| \| |
| `stack/05_audit_inference.md` | 48 | \| `deck_unite/README.md` \| 137 \| - **repli du deck vide** (`ClientDeckSelector.GetSelectedDeck`, `0x183CD0190`) : décodé par IL, sans inférence (`PremadeDecks[0]` → `Decks[0]` → deck vide nommé `"Sele |
| `stack/05_audit_inference.md` | 49 | \| `deck_unite/fonctions/03_serialisation_et_hex.md` \| 5 \| Le format hex est désormais **entièrement décodé** (plus d'inférence). \| |
| `stack/05_audit_inference.md` | 50 | \| `entity_config/00_sources_et_preuves.md` \| 66 \| - **prouvé / observé / inféré / reconstruction** : voir README §5. Aucune \| |
| `stack/05_audit_inference.md` | 52 | \| `entity_config/README.md` \| 174 \| - **inféré** : déduit sans observation ; à ce jour **aucune affirmation de ce \| |
| `stack/05_audit_inference.md` | 53 | \| `entity_config/README.md` \| 175 \| dossier n'est « inférée »**. \| |
| `stack/05_audit_inference.md` | 54 | \| `fixed_point/00_sources_et_preuves.md` \| 42 \| - **prouvé / observé / inféré / reconstruction** : aucune affirmation inférée. \| |
| `stack/05_audit_inference.md` | 55 | \| `fixed_point/README.md` \| 107 \| - **prouvé / observé / inféré / reconstruction** : aucune affirmation inférée. \| |
| `stack/05_audit_inference.md` | 56 | \| `fog_of_war/00_sources_et_preuves.md` \| 60 \| - **prouvé / observé / inféré / reconstruction** : voir README §5. Aucune \| |
| `stack/05_audit_inference.md` | 58 | \| `fog_of_war/README.md` \| 175 \| - **inféré** : déduit sans observation ; à ce jour **aucune affirmation de ce \| |
| `stack/05_audit_inference.md` | 59 | \| `fog_of_war/README.md` \| 176 \| dossier n'est « inférée »**. \| |
| `stack/05_audit_inference.md` | 72 | \| `IA_Navigation_Collisions/03_profils_et_assets_ia.md` \| 366 \| 3. Le matchmaking choisit un deck au hasard parmi `_decks` (inféré : aucune \| |
| `stack/05_audit_inference.md` | 87 | \| `IA_Navigation_Collisions/05_collisions.md` \| 878 \| \\| Résolution par steering, pas par impulsion \\| **inféré** (aucun symbole de solveur ; ordre des systèmes) \\| \| |
| `stack/05_audit_inference.md` | 92 | \| `IA_Navigation_Collisions/08_echecs_et_pieges.md` \| 338 \| \\| Sémantique exacte de `OperatorMode.Or_Post` / `And_Post` \\| **inférée** (pliage gauche→droite, `Default` = assignation) \\| aucun symbole, |
| `stack/05_audit_inference.md` | 111 | \| `objectives/00_sources_et_preuves.md` \| 64 \| Aucune affirmation « inférée » dans ce dossier. \| |
| `stack/05_audit_inference.md` | 112 | \| `objectives/README.md` \| 156 \| - **inféré** : déduit sans observation ; à ce jour **aucune affirmation de ce \| |
| `stack/05_audit_inference.md` | 113 | \| `objectives/README.md` \| 157 \| dossier n'est « inférée »** : l'enchaînement des états et le rôle des unités \| |
| `stack/05_audit_inference.md` | 114 | \| `quests_social/00_sources_et_preuves.md` \| 49 \| - **prouvé / observé / inféré / reconstruction** : aucune affirmation inférée. \| |
| `stack/05_audit_inference.md` | 116 | \| `quests_social/README.md` \| 120 \| Aucune affirmation « inférée ». \| |
| `stack/05_audit_inference.md` | 117 | \| `replay/00_sources_et_preuves.md` \| 43 \| - **prouvé / observé / inféré / reconstruction** : aucune affirmation inférée. \| |
| `stack/05_audit_inference.md` | 118 | \| `replay/README.md` \| 110 \| - **prouvé / observé / inféré / reconstruction** : aucune affirmation inférée. \| |
| `stack/05_audit_inference.md` | 119 | \| `reseau_et_steam/10_etat_limites_et_questions.md` \| 4 \| ce qui reste inféré, lister les contradictions résolues et les mesures à \| |
| `stack/05_audit_inference.md` | 146 | \| `RGame/02_cycle_de_vie_et_etats.md` \| 317 \| `Simulation_SimulationShutdownUIFlow`. **Inféré** : il n'est plus atteint par \| |
| `stack/05_audit_inference.md` | 155 | \| `RGame/06_donnees_tables_et_progression.md` \| 316 \| **Inféré** : la stratégie de résolution de conflit entre cache local et \| |
| `stack/05_audit_inference.md` | 160 | \| `RGame/11_debug_outils_et_smoke_tests.md` \| 111 \| > **Plus d'inférence** : le nom n'est plus deviné — il est calculé par \| |
| `stack/05_audit_inference.md` | 164 | \| `RGame/12_echecs_limites_et_questions.md` \| 66 \| qui ne sont donc plus des inférences : \| |
| `stack/05_audit_inference.md` | 167 | \| `RGame/12_echecs_limites_et_questions.md` \| 171 \| **Inféré** : elle n'est plus atteinte par la FSM actuelle ; c'est un reliquat. \| |
| `stack/05_audit_inference.md` | 178 | \| `richfx/00_sources_et_preuves.md` \| 48 \| - **prouvé / observé / inféré / reconstruction** : aucune affirmation inférée. \| |
| `stack/05_audit_inference.md` | 181 | \| `richfx/README.md` \| 122 \| - **prouvé / observé / inféré / reconstruction** : aucune affirmation inférée. \| |
| `stack/05_audit_inference.md` | 184 | \| `signals/00_sources_et_preuves.md` \| 77 \| **État** : aucune affirmation de ce dossier n'est « inférée ». Le seul point qui \| |
| `stack/05_audit_inference.md` | 187 | \| `signals/README.md` \| 146 \| à ce jour **aucune affirmation de ce dossier n'est « inférée »** : l'ordre de \| |
| `stack/05_audit_inference.md` | 193 | \| `systems/00_sources_et_preuves.md` \| 8 \| affirmation de ce dossier n'est marquée « inférée » : les points qui l'étaient \| |
| `stack/05_audit_inference.md` | 216 | \| `ui_menus/shaders/12_pieges_et_limites.md` \| 12 \| \\| **Inféré** \\| déduit d'un ensemble cohérent, mais sans preuve directe \\| \| |
| `stack/05_audit_inference.md` | 219 | \| `ui_menus/shaders/12_pieges_et_limites.md` \| 283 \| \\| 8 \\| Le corps IL de `CommandPanel` qui joue `_fadeInTechAnimations` / `_fadeOutTechAnimations` n'est pas récupéré \\| sens de `FadeOut` inféré \\| |
| `stack/05_audit_inference.md` | 221 | \| `ui_vm/00_sources_et_preuves.md` \| 52 \| - **prouvé / observé / inféré / reconstruction** : voir README §5. Aucune \| |
| `stack/05_audit_inference.md` | 223 | \| `ui_vm/README.md` \| 151 \| - **inféré** : déduit sans observation ; à ce jour **aucune affirmation de ce \| |
| `stack/05_audit_inference.md` | 224 | \| `ui_vm/README.md` \| 152 \| dossier n'est « inférée »**. \| |
| `stack/05_audit_inference.md` | 226 | \| `utils/08_verifications.md` \| 57 \| ci-dessous, pour affirmer qu'aucune affirmation inférée ne subsiste. \| |
| `stack/05_audit_inference.md` | 227 | \| `world_input/00_sources_et_preuves.md` \| 40 \| - **prouvé / observé / inféré / reconstruction** : aucune affirmation inférée. \| |
| `stack/05_audit_inference.md` | 229 | \| `world_input/README.md` \| 114 \| Aucune affirmation « inférée ». \| |
| `stack/05_audit_inference.md` | 237 | \| `ai_managed/README.md` \| 25 \| - ce n'est **pas** le moteur flou natif (fuzzy sets, inférence, pathfinding) : \| |
| `stack/05_audit_inference.md` | 243 | \| `RGame/12_echecs_limites_et_questions.md` \| 372 \| \\| sections Bugsnag « game », « config », « replay » \\| exemples **inférés** : les valeurs ne sont pas lisibles dans les stubs \\| `CrashMetadata.cs` |
| `stack/05_audit_inference.md` | 244 | \| `ui_menus/README.md` \| 82 \| \\| **Inféré** \\| Déduit de plusieurs faits, sans symbole explicite \\| Le cockpit n'est pas chargé dans ce build ; `CanvasType.World*` retombe sur `UIMenuCanvas` \\| \| |
| `stack/05_audit_inference.md` | 245 | \| `ui_menus/services/README.md` \| 28 \| \\| **Inféré** \\| déduit d'un ensemble cohérent, sans symbole direct \\| \| |
| `stack/05_audit_inference.md` | 252 | \| `deck_unite/00_sources_et_preuves.md` \| 110 \| **Règle** : avant de réutiliser une affirmation d'un ancien document ou d'un brouillon de code, la retrouver dans S1–S5. Si elle n'y est pas, la marquer |
| `stack/05_audit_inference.md` | 253 | \| `IA_Navigation_Collisions/04_pathfinding.md` \| 926 \| ## 9. Preuves vs inférences \| |
| `stack/05_audit_inference.md` | 254 | \| `IA_Navigation_Collisions/05_collisions.md` \| 866 \| ## 11. Preuves vs inférences \| |
| `stack/05_audit_inference.md` | 255 | \| `IA_Navigation_Collisions/07_outils_et_methodes.md` \| 451 \| 8. Marquer chaque affirmation **prouvé / inféré / reconstruction** dans la \| |
| `stack/05_audit_inference.md` | 256 | \| `IA_Navigation_Collisions/08_echecs_et_pieges.md` \| 348 \| > **Règle** : toute fiche doit marquer ces points comme « inféré » ou \| |
| `stack/05_audit_inference.md` | 257 | \| `IA_Navigation_Collisions/09_etat_et_limites.md` \| 3 \| **Rôle** : photographie honnête de ce qui est **établi**, **inféré**, \| |
| `stack/05_audit_inference.md` | 258 | \| `IA_Navigation_Collisions/README.md` \| 105 \| \\| [02_moteur_fuzzy.md](02_moteur_fuzzy.md) \\| inputs, sets, opérateurs, règles, crisp outputs, défuzzification, tables d'enums \\| prouvé + inféré \\| \| |
| `stack/05_audit_inference.md` | 259 | \| `IA_Navigation_Collisions/README.md` \| 112 \| \\| [09_etat_et_limites.md](09_etat_et_limites.md) \\| ce qui est prouvé, inféré, résolu ; limites de méthode \\| vivant \\| \| |
| `stack/05_audit_inference.md` | 260 | \| `IA_Navigation_Collisions/fonctions/01_collision_filter.md` \| 5 \| **Niveau** : prouvé (calls, pools, écriture de flag) + inféré (sémantique exacte \| |
| `stack/05_audit_inference.md` | 261 | \| `IA_Navigation_Collisions/fonctions/02_position_update.md` \| 5 \| **Niveau** : **prouvé** (orchestration, pools, formules, primitives) + **inféré** \| |
| `stack/05_audit_inference.md` | 262 | \| `IA_Navigation_Collisions/fonctions/03_entity_velocity.md` \| 5 \| **Niveau** : **prouvé** (orchestration, noyau, formules) + **inféré** (labels \| |
| `stack/05_audit_inference.md` | 263 | \| `IA_Navigation_Collisions/fonctions/04_spatial_clustering.md` \| 5 \| **Niveau** : **prouvé** (orchestration, pools, taskflow) + **inféré** \| |
| `stack/05_audit_inference.md` | 264 | \| `IA_Navigation_Collisions/fonctions/06_local_steering.md` \| 5 \| **Niveau** : **prouvé** (orchestration, deux noyaux, primitives) + **inféré** \| |
| `stack/05_audit_inference.md` | 265 | \| `IA_Navigation_Collisions/fonctions/07_circumvent.md` \| 5 \| **Niveau** : **prouvé** (orchestration, pools, noyau) + **inféré** (labels \| |
| `stack/05_audit_inference.md` | 266 | \| `IA_Navigation_Collisions/fonctions/08_attack_surround.md` \| 5 \| **Niveau** : **prouvé** (orchestration, pools, deux dispatcheurs) + **inféré** \| |
| `stack/05_audit_inference.md` | 267 | \| `IA_Navigation_Collisions/fonctions/09_circling.md` \| 5 \| **Niveau** : **prouvé** (orchestration, reset, trois passes) + **inféré** \| |
| `stack/05_audit_inference.md` | 268 | \| `IA_Navigation_Collisions/fonctions/11_path_validation.md` \| 5 \| **Niveau** : **prouvé** (orchestration, pools, noyau) + **inféré** (labels des \| |
| `stack/05_audit_inference.md` | 269 | \| `IA_Navigation_Collisions/fonctions/12_height.md` \| 5 \| **Niveau** : **prouvé** (orchestration, pools, deux passes) + **inféré** \| |
| `stack/05_audit_inference.md` | 270 | \| `IA_Navigation_Collisions/fonctions/13_ai_native.md` \| 9 \| **Niveau** : **prouvé** (signatures, boucle, ordre, appels) + **inféré** \| |
| `stack/05_audit_inference.md` | 271 | \| `IA_Navigation_Collisions/fonctions/README.md` \| 18 \| **Adresse** : 0x...  **Signature** : ...  **Niveau** : prouvé/inféré \| |
| `stack/05_audit_inference.md` | 272 | \| `RGame/02_cycle_de_vie_et_etats.md` \| 64 \| \\| Méthode \\| Rôle inféré \\| \| |
| `stack/05_audit_inference.md` | 273 | \| `RGame/04_reseau_front_et_game.md` \| 318 \| **Prouvé** : les types et la méthode. **Inféré** : la politique de sanction \| |
| `stack/05_audit_inference.md` | 274 | \| `RGame/06_donnees_tables_et_progression.md` \| 194 \| **Prouvé** : les types et la méthode `FromProto`. **Inféré** : l'ordre exact \| |
| `stack/05_audit_inference.md` | 275 | \| `RGame/07_options_variables_et_config.md` \| 211 \| **Prouvé** : classes, méthodes, clés. **Inféré** : ordre de priorité exact \| |
| `stack/05_audit_inference.md` | 276 | \| `RGame/07_options_variables_et_config.md` \| 327 \| « désabonner → charger → réabonner ». **Inféré** : la règle exacte « la \| |
| `stack/05_audit_inference.md` | 277 | \| `RGame/10_plateforme_audio_et_telemetrie.md` \| 172 \| **Prouvé** : classes, champs, constantes, méthodes, adresses. **Inféré** : la \| |
| `stack/05_audit_inference.md` | 278 | \| `RGame/10_plateforme_audio_et_telemetrie.md` \| 411 \| **Prouvé** : les méthodes et les types protobuf. **Inféré** : la cadence \| |
| `stack/05_audit_inference.md` | 279 | \| `RGame/10_plateforme_audio_et_telemetrie.md` \| 506 \| **Prouvé** : le handler, les configurations et les méthodes. **Inféré** : la \| |
| `stack/05_audit_inference.md` | 280 | \| `RGame/12_echecs_limites_et_questions.md` \| 113 \| **Règle** : ne pas transformer une inférence en fait dans une fiche voisine. \| |
| `stack/05_audit_inference.md` | 281 | \| `RGame/fonctions/README.md` \| 24 \| **Niveau** : prouvé / observé / inféré \| |
| `stack/05_audit_inference.md` | 282 | \| `systems/00_sources_et_preuves.md` \| 142 \| 4. Marquer chaque affirmation (`prouvé` / `inféré`). \| |
| `stack/05_audit_inference.md` | 283 | \| `ui_menus/15_dialogues_secondaires.md` \| 192 \| Chaîne inférée, cohérente avec les champs et les méthodes : \| |
| `stack/05_audit_inference.md` | 284 | \| `ui_menus/shaders/12_pieges_et_limites.md` \| 286 \| \\| 11 \\| ~~L'usage effectif de `89` par `HandleShowPurchaseErrorDialog` / `HandleShowServerErrorDialog` est inféré~~ **résolu le 01/11** \\| désasse |
| `systems/00_sources_et_preuves.md` | 8 | affirmation de ce dossier n'est marquée « inférée » : les points qui l'étaient |
| `systems/00_sources_et_preuves.md` | 142 | 4. Marquer chaque affirmation (`prouvé` / `inféré`). |
| `ui_menus/15_dialogues_secondaires.md` | 192 | Chaîne inférée, cohérente avec les champs et les méthodes : |
| `ui_menus/README.md` | 82 | \| **Inféré** \| Déduit de plusieurs faits, sans symbole explicite \| Le cockpit n'est pas chargé dans ce build ; `CanvasType.World*` retombe sur `UIMenuCanvas` \| |
| `ui_menus/services/README.md` | 28 | \| **Inféré** \| déduit d'un ensemble cohérent, sans symbole direct \| |
| `ui_menus/shaders/02_sg_ui_blur.md` | 79 | `m_CommonParameters` est **vide** pour cette passe : les noms ne sont pas attachés aux offsets. La table de noms de la passe contient néanmoins `_RTScale`, `_OffScreenDownsampleFactor`, `_OffScreenRen |
| `ui_menus/shaders/12_pieges_et_limites.md` | 12 | \| **Inféré** \| déduit d'un ensemble cohérent, mais sans preuve directe \| |
| `ui_menus/shaders/12_pieges_et_limites.md` | 283 | \| 8 \| Le corps IL de `CommandPanel` qui joue `_fadeInTechAnimations` / `_fadeOutTechAnimations` n'est pas récupéré \| sens de `FadeOut` inféré \| `PlayReverse()` pour sortir \| autre découpage IL \| |
| `ui_menus/shaders/12_pieges_et_limites.md` | 286 | \| 11 \| ~~L'usage effectif de `89` par `HandleShowPurchaseErrorDialog` / `HandleShowServerErrorDialog` est inféré~~ **résolu le 01/11** \| désassemblage des deux méthodes : `GetTitle(PurchaseError = 0)` |
| `ui_vm/00_sources_et_preuves.md` | 52 | - **prouvé / observé / inféré / reconstruction** : voir README §5. Aucune |
| `ui_vm/README.md` | 151 | - **inféré** : déduit sans observation ; à ce jour **aucune affirmation de ce |
| `ui_vm/README.md` | 152 | dossier n'est « inférée »**. |
| `utils/08_verifications.md` | 57 | ci-dessous, pour affirmer qu'aucune affirmation inférée ne subsiste. |
| `world_input/00_sources_et_preuves.md` | 40 | - **prouvé / observé / inféré / reconstruction** : aucune affirmation inférée. |
| `world_input/README.md` | 114 | Aucune affirmation « inférée ». |

