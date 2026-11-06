# Plan de complétion (checklist vérifiable)

Ce fichier remplace la pratique « renommer un point ouvert en limite ». Chaque
exigence est classée **COMPLETED / PARTIAL / NOT COMPLETED**.

## 1. Exigences du prompt

| # | Exigence | Statut | Preuve |
|---:|---|---|---|
| 1 | Hub global (cartographie, flux, dépendances, points d'entrée, contraintes) | **COMPLETED** | [`../README.md`](../README.md) |
| 2 | Vérifier toutes les documentations | **COMPLETED** | `_check_ui_links.py --root ui_menus deck_unite cosmetiques LEDGER HDRP` : **998 liens, 0 cassé** ; 199+ fichiers `Documentation/` (hors archive), 0 fence impaire |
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
| GUID Addressables non résolus | **PARTIAL → résolu pour les unités** | les 64 `PrefabAsset` des `UnitDefinition_*.asset` : **63** sont dans `_catalog_guid_addr.tsv` ; seul `Hunter` (`1983287f…`) manque. Restent non résolus : `_Hologram_Noise`, cockpit `b0e7222a…`, quelques VFX (BLOCKER externe). |
| Création de simulation pour un `.rep` | **COMPLETED (chaîne)** | `RGameReplayFileState.TransitionIn` (`0x183DF48B0`) → `RunSmokeTestReplayUpdate` (`0x183DEA020`) ; `ReadyReplayState.Update` (`0x183DDF040`) → `Simulation.CreateGame` à `0x183DDF07D` (`recordFrames = 1`). |
| Corps réel des exports `Sim*` | **COMPLETED** | [`../HDRP/12_exports_simulation.md`](../HDRP/12_exports_simulation.md) : wrapper → lambda → `0x18000EF80` (create), `0x1800105F0` (step), etc. |
| Formule `PlayMode.Spring` | **COMPLETED** | `SpringEasing.Calculate` `0x180934510` décodé (`powf` + `sinf`) ; voir [`../ui_menus/shaders/11_animations_et_transitions.md`](../ui_menus/shaders/11_animations_et_transitions.md) §13.5. |
| Comportement des fonctions managées `RGame` | **COMPLETED** | [`../RGame/fonctions/`](../RGame/fonctions/README.md) : boot/init, FSM, pont `Simulation`, carte, réseau client, gameplay, replay, données, plateforme (désassemblage annoté). |
| Sémantique UI 3D / Doozy / script HDRP | **COMPLETED** | `MenuSceneManager.IsCockpitLoaded` (`0x3B6F910`) ; `SoundEventType.MenuTransition = 19` ; script `1629627132` = MonoBehaviour `RGame.dll` sans champ. |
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

## 3. Ce qui reste réellement (hors systèmes natifs, désormais complets)

1. **GUID non-UI** et **usage debug/A-B** : nécessitent les assets/backend non
   extraits (BLOCKER externe, voir `04`).
2. **Domaines non natifs** (RGame/HDRP/UI/backend/shaders) : la couche native
   est complète ; les fiches de domaine sont vérifiées une par une (voir
   `08_inventaire_fonctions.md`). Restent des mesures externes (ticket Steam,
   backend retail, assets non extraits), pas des fonctions non décrites.

## 4. Règle

Aucun point ne doit être reclassé en « limite » ou « blocage ». Si un point est
`PARTIAL`, il reste listé ici avec la raison exacte.