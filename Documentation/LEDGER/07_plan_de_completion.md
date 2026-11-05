# Plan de complétion (checklist vérifiable)

Ce fichier remplace la pratique « renommer un point ouvert en limite ». Chaque
exigence est classée **COMPLETED / PARTIAL / NOT COMPLETED**, avec preuve ou
blocage réel.

## 1. Exigences du prompt

| # | Exigence | Statut | Preuve / blocage |
|---:|---|---|---|
| 1 | Hub global (cartographie, flux, dépendances, points d'entrée, contraintes) | **COMPLETED** | [`../README.md`](../README.md) |
| 2 | Vérifier toutes les documentations | **COMPLETED** | `doccheck_repo.py` : 190 fichiers, 0 lien cassé, 0 tableau irrégulier, 0 fence |
| 3 | Détail par service (backend 11) | **COMPLETED** | `reseau_et_steam/services/01..11` + §10 dépendances/entrées/contraintes |
| 4 | Détail par service (UI 13) | **COMPLETED** | `ui_menus/services/01..13` + section dépendances/entrées/contraintes |
| 5 | Comportement des fonctions natives (pas seulement l'adresse) | **PARTIAL** | `IA_Navigation_Collisions/fonctions/` : 1 fiche complète, 5 contrats+orchestration, 10 contrats. Reste : sous-fonctions des catégories. |
| 6 | Recettes pour reproduire n'importe quel shader | **COMPLETED** | `ui_menus/shaders/01..12` + checklist ; 8 familles, DXBC annoté |
| 7 | Documentation fragmentée avec avancement | **COMPLETED** | index par domaine + `fonctions/README.md` + cette checklist |
| 8 | Ne pas répéter les erreurs entre sessions | **COMPLETED** | `LEDGER/00..06` (contrat, journal, erreurs, preuves) |

## 2. Points anciennement « limites » — statut réel

| Sujet | Statut | Preuve / blocage |
|---|---|---|
| Emplacement de chargement des DLL | **COMPLETED** | retail : `Battle Aces_Data/Plugins/x86_64/{Simulation,aiprogram,fuzzylogicai}.dll` ; attributs `[PluginFunctionAttr]` dans `Simulation.cs`. Le player reconstruit n'a pas la même disposition (ce n'est pas le retail). |
| Corps réels de `RGame.dll` | **COMPLETED (méthode)** | l'export = stubs ; le comportement se lit dans `GameAssembly.dll` (Capstone/REA). Ce n'est pas un point ouvert, c'est la source de preuve. |
| 710/728 shaders « factices » | **COMPLETED** | les `.shader` texte sont des aplats ; le code réel est en **DXBC** dans les bundles, décodé pour les 8 familles UI (`shaders/`). Les 710 restants sont des shaders HDRP/Unity internes, hors familles UI. |
| GUID Addressables non résolus | **PARTIAL** | les GUID des prefabs UI résolus sont dans `ui_menus/14`, `15`, `shaders/09` ; les GUID externes (non extraits) sont listés par `_ui_visual_inventory.json`. Reste : résoudre les GUID non-UI. |
| Création de simulation pour un `.rep` | **COMPLETED (chaîne)** | `RGameReplayFileState.TransitionIn` (`0x183DF48B0`) → `RunSmokeTestReplayUpdate` (`0x183DEA020`) ; `ReadyReplayState.Update` (`0x183DDF040`) → `Simulation.CreateGame` à `0x183DDF07D` (`recordFrames = 1`). |
| Sélecteur retail de replay | **COMPLETED (négatif)** | `ReplayUI` est un overlay ; aucun écran de sélection n'est référencé par le flow graph. |
| Ordre des appels backend retail | **BLOCKER** | le backend retail n'est pas dans les artefacts ; le client n'expose que `FrontConnection`/`GameConnection`. Documenté : ordre **client → front** (observé) + ordre **FrontEmu** (référence) + contrats. |
| Propriétaire de `RewardConnection` | **COMPLETED (les deux)** | front (FrontEmu) ou serveur de jeu ; les deux montages sont documentés dans `services/11`. |
| Frontière `AccountService`/`DataService` | **COMPLETED** | `Account` = session/identité, `Data` = persistance/social (contrats + FrontEmu). |
| Usage debug / A-B | **PARTIAL** | champs protobuf documentés ; usage retail non observable (backend absent). |
| Noms d'arguments CLI replay | **PARTIAL** | syntaxe `--<Clé> <valeur>` + `-frontoverride` prouvée ; clés `ReplayFiles`, `ReplaySmokeTest`, `ReplayStartFrame`, `ReplayEndFrame`, etc. Reste : casse exacte par argument. |
| `MinObstacleWidthInv` | **COMPLETED** | champ exporté, aucun lecteur runtime. |
| Bits `CollisionFilter` | **COMPLETED** | bits utilisés prouvés ; pas d'enum. |
| Pliage `OperatorMode` / `_Post` | **PARTIAL** | `_Post` sans effet retail (1 entrée) ; ordre gauche→droite = convention. |

## 3. Ce qui reste réellement à faire (PARTIAL)

1. **Sous-fonctions natives** : décoder les 6 catégories de `PositionUpdate`,
   8 de `LocalSteering`, 5 d'`EntityVelocity`, puis `CircumventObstacles`,
   `AttackSurround`, `CirclingBehavior`, `AreaModifier`, `PathValidation`,
   `Height` (template `fonctions/README.md`). C'est un travail de
   décompilation, pas un blocage.
2. **GUID non-UI** et **usage debug/A-B** : nécessitent les assets/backend non
   extraits.
3. **Arguments CLI** : confirmer la casse exacte par argument.

## 4. Règle

Aucun point ne doit être reclassé en « limite » sans preuve. Si un point est
`PARTIAL` ou `BLOCKER`, il reste listé ici avec la raison exacte.