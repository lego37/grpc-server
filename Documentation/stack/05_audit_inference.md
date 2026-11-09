# 05 — Audit des mentions « inféré »

**Rôle** : recenser **toutes** les occurrences de « inféré » dans `Documentation/` (hors `LEDGER/`) et les classer.

Généré par `serveur/analysis/_audit_inference_doc.py`. Regénérer après chaque correction.

| Classe | Nombre | Sens |
|---|---:|---|
| `claim` | 100 | affirmation non prouvée — **à traiter** |
| `limite` | 9 | sémantique de natif sans symboles / bytecode : **limite prouvée par épuisement** (`LEDGER/04` §3.12–13) |
| `methode` | 93 | la phrase décrit la **méthode** (niveaux de preuve) |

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
| `HDRP/01_pile_et_boot.md` | 181 | **Inféré** : `&#91;singleton+0x30&#93; → &#91;+0x1B0&#93;` est la porte « présentation de la |
| `HDRP/02_simulation_native.md` | 100 | **Inféré** : c'est la couche de logique floue utilisée par `aiprogram` quand |
| `HDRP/02_simulation_native.md` | 201 | **Inféré à partir des délégués et de `CreateGame`** : |
| `HDRP/03_scenes_et_cartes.md` | 130 | **Inféré** : ces marqueurs sont consommés par l'IA, les objectifs, la caméra et |
| `HDRP/09_etat_et_limites.md` | 3 | **Rôle** : journal vivant de ce qui est prouvé, inféré, reconstruit ou ouvert. |
| `HDRP/09_etat_et_limites.md` | 148 | ## 3. Ce qui est inféré |
| `HDRP/10_replays.md` | 14 | asset ; `inféré` = déduction à partir de plusieurs faits ; `reconstruction` = |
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
| `RGame/12_echecs_limites_et_questions.md` | 61 | ## 3. Chemins inférés |
| `RGame/12_echecs_limites_et_questions.md` | 88 | ### 3.2 Chemins encore inférés |
| `RGame/12_echecs_limites_et_questions.md` | 114 | Si une fiche affirme un enchaînement, elle doit le marquer **inféré**. |
| `RGame/12_echecs_limites_et_questions.md` | 337 | 2. Une inférence qui devient un fait doit être déplacée de la section 3 vers |
| `RGame/README.md` | 20 | chercher, ce qui est prouvé, et ce qui reste inféré. Elle ne recopie pas les |
| `RGame/README.md` | 42 | \| **inféré** \| déduction à partir de plusieurs faits concordants, sans observation directe \| ordre exact de deux transitions FSM \| |
| `RGame/README.md` | 110 | \| &#91;07_options_variables_et_config.md&#93;(07_options_variables_et_config.md) \| `VariableRegister`, TOML, ligne de commande, options \| variables prouvées, CLI inférée \| |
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
| `stack/README.md` | 24 | - Tout fait « inféré » doit être converti en **prouvé** ou en **mesure** avant |
| `stack/README.md` | 59 | \| &#91;`05_audit_inference.md`&#93;(05_audit_inference.md) \| audit des mentions « inféré » (tracker) \| **vivant** \| |
| `steam/06_craft_et_doublons.md` | 136 | La rareté vient de `EntitlementConfig` (`ExplicitRarity` ou inférée). |
| `systems/README.md` | 173 | - **inféré** : déduit de plusieurs faits concordants, sans observation directe. |
| `systems/fonctions/README.md` | 23 | - **inféré** : déduit, marqué comme tel. |
| `ui_menus/01_pile_retail.md` | 5 | Statut : **complet** pour la structure. Les points marqués « inféré » sont |
| `ui_menus/02_boot.md` | 6 | branche `UpdateVisibility` restent partiellement inférées. |
| `ui_menus/04_canvas_et_prefabs.md` | 426 | prouvés ou inférés. |
| `ui_menus/05_runtime.md` | 83 | Le booléen `&#91;+0x30&#93;&#91;+0x10&#93;` est **inféré** comme l'état « UI 3D / cockpit |
| `ui_menus/11_etat_et_verifications.md` | 83 | \| choix du type de pool \| création **prouvée** dans `UIPoolManager.Init` ; condition `IsModal` inférée \| `Init` construit `UIObjectCollectionPool` et `UIObjectModalPool` ; seules deux sous-classes \| c |
| `ui_menus/11_etat_et_verifications.md` | 84 | \| affectation concrète des buckets \| inférée \| constantes inlinées dans le binaire \| granularité de libération \| |
| `ui_menus/15_dialogues_secondaires.md` | 800 | \| `-518163228` \| `Doozy.UIManager.UIContainer` (inféré) \| les 22 \| conteneur Doozy, pas un VM de jeu \| |
| `ui_menus/README.md` | 85 | Les fiches signalent explicitement les inférences. En cas de doute, la source retail (asset 2026 ou désassemblage) prime. |
| `ui_menus/services/03_addressables_et_memoire.md` | 52 | **Preuve** : l'énumération est dans `RGame.Const/Uncapped/RGameConsts.cs`. L'affectation concrète des chargements est **inférée** : les constantes sont inlinées dans le binaire, aucun appel `AssetMemo |
| `ui_menus/services/04_localisation_service.md` | 152 | **Inféré** : `LocalizeStringBindTMP` ne s'abonne pas à `LocalizationSettings.SelectedLocaleChanged`. Si on change de locale à chaud, les textes déjà affichés peuvent rester dans l'ancienne langue jusq |
| `ui_menus/services/06_uipoolmanager_et_pools.md` | 141 | les deux constructeurs est **inféré** de `IsModal`, mais les deux `newobj` et |
| `ui_menus/services/08_uimenucontroller_et_navigation.md` | 70 | Le booléen `&#91;+0x30&#93;&#91;+0x10&#93;` est **inféré** comme « UI 3D / cockpit actif ». `OnCockpitLoaded` et `On3dUIEnabledChanged` rappellent `UpdateVisibility(true)`. |
| `ui_menus/services/12_canvas_et_rendu.md` | 72 | L'ancienne note « mapping inféré » est donc levée. |
| `ui_menus/services/README.md` | 122 | **Reste inféré** : |
| `ui_menus/services/README.md` | 124 | - le choix exact du type de pool (`IsModal` → `UIObjectModalPool`, sinon `UIObjectCollectionPool`) : les deux constructeurs et les deux seules sous-classes sont prouvés dans `Init`, la condition exact |
| `ui_vm/00_sources_et_preuves.md` | 53 | affirmation « inférée ». |
| `utils/08_verifications.md` | 56 | Le mot « inféré » n'apparaît que dans &#91;`00`&#93;(00_sources_et_preuves.md) §5 et |
| `world_input/README.md` | 113 | - **prouvé / observé / inféré / reconstruction** : voir README des autres lots. |

## 2. Limites de méthode (prouvées par épuisement)

| Fichier | Ligne | Extrait |
|---|---:|---|
| `ai_managed/00_sources_et_preuves.md` | 55 | - Le moteur flou natif (fuzzy sets, inférence, pathfinding) est documenté dans |
| `ai_managed/03_dependances.md` | 67 | \| moteur flou natif (fuzzy sets, inférence, pathfinding) \| &#91;`../IA_Navigation_Collisions/`&#93;(../IA_Navigation_Collisions/README.md) \| |
| `deck_unite/README.md` | 127 | **Ouvert / inféré** : **aucun point de documentation**. Les anciennes limites |
| `HDRP/README.md` | 23 | \| **Inféré** \| déduit de plusieurs faits, sans symbole explicite \| |
| `reseau_et_steam/services/README.md` | 39 | 9. **Preuves et limites** : ce qui est prouvé, observé, inféré ou reconstruit. |
| `reseau_et_steam/services/README.md` | 391 | ## 9. Limites (inférées) |
| `ui_menus/shaders/02_sg_ui_blur.md` | 3 | > **Note de preuve** : les mentions « limite » de cette fiche remplacent « inféré ». Elles portent sur l'association **nom ↔ offset** de paramètres HDRP et le sens de `FadeOut`, lues dans du **bytecod |
| `ui_menus/shaders/11_animations_et_transitions.md` | 3 | > **Note de preuve** : les mentions « limite » de cette fiche remplacent « inféré ». Elles portent sur l'association **nom ↔ offset** de paramètres HDRP et le sens de `FadeOut`, lues dans du **bytecod |
| `ui_menus/shaders/12_pieges_et_limites.md` | 3 | > **Note de preuve** : les mentions « limite » de cette fiche remplacent « inféré ». Elles portent sur l'association **nom ↔ offset** de paramètres HDRP et le sens de `FadeOut`, lues dans du **bytecod |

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
| `deck_unite/13_pieges_et_limites.md` | 112 | \| 1 \| ~~le repli exact du deck quand `SelectedDeck` est vide est inféré~~ **résolu** (`GetSelectedDeck` décodé par IL : `PremadeDecks&#91;0&#93;` → `Decks&#91;0&#93;` → deck vide nommé `"SelectedDeck"`, puis `Save`)  |
| `deck_unite/README.md` | 33 | \| **Inféré** \| déduit d'un ensemble cohérent, sans preuve directe \| |
| `deck_unite/README.md` | 137 | - **repli du deck vide** (`ClientDeckSelector.GetSelectedDeck`, `0x183CD0190`) : décodé par IL, sans inférence (`PremadeDecks&#91;0&#93;` → `Decks&#91;0&#93;` → deck vide nommé `"SelectedDeck"`, puis sauvegarde) ; |
| `deck_unite/fonctions/03_serialisation_et_hex.md` | 5 | Le format hex est désormais **entièrement décodé** (plus d'inférence). |
| `entity_config/00_sources_et_preuves.md` | 66 | - **prouvé / observé / inféré / reconstruction** : voir README §5. Aucune |
| `entity_config/README.md` | 174 | - **inféré** : déduit sans observation ; à ce jour **aucune affirmation de ce |
| `entity_config/README.md` | 175 | dossier n'est « inférée »**. |
| `fixed_point/00_sources_et_preuves.md` | 42 | - **prouvé / observé / inféré / reconstruction** : aucune affirmation inférée. |
| `fixed_point/README.md` | 107 | - **prouvé / observé / inféré / reconstruction** : aucune affirmation inférée. |
| `fog_of_war/00_sources_et_preuves.md` | 60 | - **prouvé / observé / inféré / reconstruction** : voir README §5. Aucune |
| `fog_of_war/README.md` | 175 | - **inféré** : déduit sans observation ; à ce jour **aucune affirmation de ce |
| `fog_of_war/README.md` | 176 | dossier n'est « inférée »**. |
| `IA_Navigation_Collisions/02_moteur_fuzzy.md` | 3 | > **Note de preuve** : les mentions « limite » de cette fiche remplacent « inféré ». Elles portent sur la **sémantique** de champs d'une bibliothèque native **sans symboles** (`Simulation.dll`) ; l'ép |
| `IA_Navigation_Collisions/03_profils_et_assets_ia.md` | 3 | > **Note de preuve** : les mentions « limite » de cette fiche remplacent « inféré ». Elles portent sur la **sémantique** de champs d'une bibliothèque native **sans symboles** (`Simulation.dll`) ; l'ép |
| `IA_Navigation_Collisions/04_pathfinding.md` | 3 | > **Note de preuve** : les mentions « limite » de cette fiche remplacent « inféré ». Elles portent sur la **sémantique** de champs d'une bibliothèque native **sans symboles** (`Simulation.dll`) ; l'ép |
| `IA_Navigation_Collisions/05_collisions.md` | 3 | > **Note de preuve** : les mentions « limite » de cette fiche remplacent « inféré ». Elles portent sur la **sémantique** de champs d'une bibliothèque native **sans symboles** (`Simulation.dll`) ; l'ép |
| `IA_Navigation_Collisions/07_outils_et_methodes.md` | 3 | > **Note de preuve** : les mentions « limite » de cette fiche remplacent « inféré ». Elles portent sur la **sémantique** de champs d'une bibliothèque native **sans symboles** (`Simulation.dll`) ; l'ép |
| `IA_Navigation_Collisions/08_echecs_et_pieges.md` | 3 | > **Note de preuve** : les mentions « limite » de cette fiche remplacent « inféré ». Elles portent sur la **sémantique** de champs d'une bibliothèque native **sans symboles** (`Simulation.dll`) ; l'ép |
| `IA_Navigation_Collisions/09_etat_et_limites.md` | 3 | > **Note de preuve** : les mentions « limite » de cette fiche remplacent « inféré ». Elles portent sur la **sémantique** de champs d'une bibliothèque native **sans symboles** (`Simulation.dll`) ; l'ép |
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
| `RGame/12_echecs_limites_et_questions.md` | 371 | \| chaîne de fin de partie présentée comme un enchaînement prouvé \| `SimEvent_GameCompleted` → `EndOfGameRequest` est prouvé ; `ProcessEndOfGameResponse` → `MatchDataManager.EndOfGameResponse` reste un |
| `RGame/fonctions/README.md` | 24 | **Niveau** : prouvé / observé / inféré |
| `richfx/00_sources_et_preuves.md` | 48 | - **prouvé / observé / inféré / reconstruction** : aucune affirmation inférée. |
| `richfx/README.md` | 122 | - **prouvé / observé / inféré / reconstruction** : aucune affirmation inférée. |
| `signals/00_sources_et_preuves.md` | 77 | **État** : aucune affirmation de ce dossier n'est « inférée ». Le seul point qui |
| `signals/README.md` | 146 | à ce jour **aucune affirmation de ce dossier n'est « inférée »** : l'ordre de |
| `systems/00_sources_et_preuves.md` | 8 | affirmation de ce dossier n'est marquée « inférée » : les points qui l'étaient |
| `systems/00_sources_et_preuves.md` | 142 | 4. Marquer chaque affirmation (`prouvé` / `inféré`). |
| `ui_menus/15_dialogues_secondaires.md` | 192 | Chaîne inférée, cohérente avec les champs et les méthodes : |
| `ui_menus/README.md` | 82 | \| **Inféré** \| Déduit de plusieurs faits, sans symbole explicite \| Le cockpit n'est pas chargé dans ce build ; `CanvasType.World*` retombe sur `UIMenuCanvas` \| |
| `ui_menus/services/README.md` | 28 | \| **Inféré** \| déduit d'un ensemble cohérent, sans symbole direct \| |
| `ui_vm/00_sources_et_preuves.md` | 52 | - **prouvé / observé / inféré / reconstruction** : voir README §5. Aucune |
| `ui_vm/README.md` | 151 | - **inféré** : déduit sans observation ; à ce jour **aucune affirmation de ce |
| `ui_vm/README.md` | 152 | dossier n'est « inférée »**. |
| `utils/08_verifications.md` | 57 | ci-dessous, pour affirmer qu'aucune affirmation inférée ne subsiste. |
| `world_input/00_sources_et_preuves.md` | 40 | - **prouvé / observé / inféré / reconstruction** : aucune affirmation inférée. |
| `world_input/README.md` | 114 | Aucune affirmation « inférée ». |

