# HDRP, scènes et simulation — documentation fragmentée

**But** : documenter toute la pile qui construit une partie de Battle Aces
(démarrage, menus, chargement de carte, simulation native, unités, HUD), puis
donner les recettes permettant de fabriquer n'importe quelle scène, carte ou
unité dans le projet Unity 6 / HDRP.

**Périmètre de preuve**

| Source | Rôle |
|---|---|
| `E:\Battle Aces (Beta)\Battle Aces (Beta) - free` | build retail de référence : Unity `2022.3.40f1`, IL2CPP, build `37822`, HDRP Medium, D3D11 |
| `E:\Battle Aces (Beta)\unity\ripped_2026_2_0_0\ExportedProject` | export AssetRipper des scènes, prefabs et ScriptableObjects retail |
| `E:\Battle Aces (Beta)\unity\ripped_2026_2_0_0_level2_u6` | projet cible Unity `6000.6.7f1`, HDRP `17.6`, reconstruction |
| `work\DiffableCs` | assemblies retail décompilées (signatures, champs, offsets) |
| `GameAssembly.dll` désassemblé via REA | preuve d'exécution réelle (les corps IL de `RGame.dll` exporté sont des stubs) |

**Niveaux de preuve utilisés dans toutes les fiches**

| Niveau | Signification |
|---|---|
| **Prouvé** | lu dans un asset, un dump, un désassemblage ou un export natif |
| **Inféré** | déduit de plusieurs faits, sans symbole explicite |
| **Reconstruction** | code du projet Unity 6, utile pour tester mais non retail |

---

## Index

| Fiche | Contenu | État |
|---|---|---|
| [01_pile_et_boot.md](01_pile_et_boot.md) | Couches du client, `RGameInit`, tables, Addressables, FSM de haut niveau | Complet |
| [02_simulation_native.md](02_simulation_native.md) | `Simulation.dll`, `aiprogram.dll`, `fuzzylogicai.dll`, `CreateGame`, thread de simulation, protobuf `GameData` | Complet |
| [03_scenes_et_cartes.md](03_scenes_et_cartes.md) | Scènes retail, rôle de chaque racine, marqueurs de spawn, fabrication d'une carte | Complet |
| [04_unites_et_donnees.md](04_unites_et_donnees.md) | `UnitDefinition`, `EntityConfig`, `GlobalConfigDefinition`, ajout d'une unité | Complet |
| [05_menus_et_ui.md](05_menus_et_ui.md) | Menus retail + reconstruction Unity 6, HUD in-game, recettes d'écran | Complet |
| [06_hdrp_et_rendu.md](06_hdrp_et_rendu.md) | HDRP 17.6, caméras, volumes, custom passes, état des shaders | Complet |
| [07_outils.md](07_outils.md) | Outils d'analyse, commandes, pièges, archivage | Complet |
| [08_echecs_et_pieges.md](08_echecs_et_pieges.md) | Chemins déjà cassés et fausses pistes | Complet |
| [09_etat_et_limites.md](09_etat_et_limites.md) | Journal d'état, preuves, questions ouvertes | Vivant |
| [10_replays.md](10_replays.md) | Format `.rep`, création, stockage, chargement, parsing, playback retail | Complet |
| [12_exports_simulation.md](12_exports_simulation.md) | Corps réel des exports natifs (`SimInit`, `SimCreateWorld`, `SimStep`, `SimProcessMsg`, `SimGetMapFrame`, `SimGetSimFrameBuffer`) | Complet |
| [13_unites_addressables.md](13_unites_addressables.md) | 64 `UnitDefinition` → prefab Addressables (GUID → adresse/chemin), `UnitType` id | Complet |
| [14_dependances_et_points_entree.md](14_dependances_et_points_entree.md) | Graphe de dépendances, flux de boot, points d'entrée par objectif, contraintes moteur | Complet |
| [`../IA_Navigation_Collisions/README.md`](../IA_Navigation_Collisions/README.md) | IA de combat, pathfinding et collisions (11 fiches + 14 fiches de fonctions) | Complet |

---

## Documentation existante à lire avant celle-ci

Cette documentation **complète** les dossiers déjà écrits ; elle ne les
remplace pas.

| Dossier | À lire pour |
|---|---|
| [`../ui_menus/README.md`](../ui_menus/README.md) | architecture complète des menus retail (15 fiches : boot, flow Doozy, canvas, prefabs, ViewModels, données, recette, échecs) |
| [`../RGame/README.md`](../RGame/README.md) | cartographie de l'assembly managée `RGame` (FSM, services, réseau, replay, UI, audio, debug) |
| [`../../unity/README_FR.md`](../../unity/README_FR.md) | projet Unity 6, migration, UI retail, replay, HDRP |
| [`../../demarrage/README_FR.md`](../../demarrage/README_FR.md) | pile retail, chronologie de démarrage, contrats front, diagnostic |
| [`../../README_QA_FR.md`](../../README_QA_FR.md) | campagne QA, tests de menus et de parties |

Règle : si une information est déjà prouvée dans `ui_menus`, cette
documentation y renvoie au lieu de la recopier.

---

## Réponse courte aux questions du prompt

### « Qu'est-ce qui charge quand on entre en partie ? »

```
menu (RGameMainMenuState)
  -> RGameJoiningGameState        (ShowLoadingScreenSignal, attente GameServerIntegration)
  -> GameServerIntegration.ProcessJoinedGame
  -> Simulation.CreateGame
       -> GameData (protobuf) déjà construit depuis GlobalConfigDefinition + MapMeta + GameModeConfig
       -> MapManager.Load (inliné) -> Addressables charge la scène de carte en additif
       -> MapManager.LoadCoroutine -> MapManager.InitMap -> Map.Init(MapMeta)
       -> Simulation.CreateSimulationWorld -> SimInit / SimCreateWorld
       -> SimGetMapFrame + SimGetMapFrameSize -> tampon de carte pour l'IA
       -> Simulation.StartSimThread
  -> RGameLoadingGameState        (GamePresentationStartedEvent)
  -> RGameLoadingGameUIState      (HUD chargé, OnLoadedGameUI)
  -> RGameInGameState
```

Détail et adresses : [02_simulation_native.md](02_simulation_native.md).

### « Comment les menus sont-ils construits ? »

Deux couches à ne pas confondre :

1. **Retail** : `UIMenuController` + `ShowUIObject.Show` + `UIPrefabTable` +
   canvas par `CanvasType` + ViewModels/Bindy. Voir
   [`../ui_menus/02_boot.md`](../ui_menus/02_boot.md) et
   [`../ui_menus/04_canvas_et_prefabs.md`](../ui_menus/04_canvas_et_prefabs.md).
2. **Reconstruction Unity 6** : `MenuController` construit caméra, canvas,
   EventSystem et instancie les prefabs retail via `ScreenCatalog`. Voir
   [05_menus_et_ui.md](05_menus_et_ui.md).

### « Comment créer une nouvelle carte / unité / scène ? »

- Carte : [03_scenes_et_cartes.md](03_scenes_et_cartes.md), section
  « Recette : nouvelle carte ».
- Unité : [04_unites_et_donnees.md](04_unites_et_donnees.md), section
  « Recette : nouvelle unité ».
- Écran ou menu : [05_menus_et_ui.md](05_menus_et_ui.md), section
  « Recette : nouvel écran ».

### « Comment un replay est-il créé et relu ? »

- Création : pendant la partie vivante, `Replay.Load(..., shouldAutoSave:
  true, inputs: null)` puis `AddReplayInputActions` frame par frame. La
  sauvegarde se fait dans `AutoSaveReplays` à la fin de partie, au changement
  de partie ou au quit.
- Format : DEFLATE brut → protobuf `GamePb.Replay { GameData,
  repeated InputActions }`.
- Relecture retail : smoke test `StreamingAssets/SmokeTestReplay/*.rep`
  (variables lues par la FSM ; argument `--ReplaySmokeTest` prouvé ; patch
  Frida pour forcer la branche et la vitesse 1×).
- Aucun navigateur de replays ni RPC de replay n'a été trouvé.

Détail : [10_replays.md](10_replays.md). Pour le rendu Unity 6, voir
[`../../unity/REPLAY_FR.md`](../../unity/REPLAY_FR.md).

---

## Conventions

- Les chemins `Assets/...` sont ceux de l'export
  `ripped_2026_2_0_0\ExportedProject` sauf mention contraire.
- Les adresses `0x18...` sont des adresses `GameAssembly.dll` (base
  `0x180000000`), pas des RVA de fichier.
- Les offsets `+0x...` sont des offsets de champ dans les objets managés
  IL2CPP, tels que dumpés dans `DiffableCs`.
- Un `fileID` de script AssetRipper identifie une classe stable entre l'export
  2022 et le projet 2026 ; il est utilisé quand le GUID ne résout pas.
- Les GUID `AssetReference` des assets exportés ne correspondent pas toujours
  aux `.meta` présents : ces références pointent souvent vers des entrées
  Addressables non extraites. Ne pas en conclure qu'un asset est absent du
  build retail.

---

## Ce qui est prouvé, ce qui est une limite

**Prouvé**

- Rôle et exports des trois DLL natives.
- **Corps réel des exports** `SimInit`, `SimCreateWorld`, `SimStep`,
  `SimProcessMsg`, `SimGetMapFrame`, `SimGetMapFrameSize`,
  `SimGetSimFrameBuffer`, `SimDestroyWorld` : voir
  [12_exports_simulation.md](12_exports_simulation.md).
- Chaîne `ProcessJoinedGame -> CreateGame -> MapManager -> SimCreateWorld ->
  StartSimThread` par désassemblage.
- Structure des scènes `RGameInit`, `RGameManagers`, `RGame1v1`, `RGame2v2`.
- Champs et offsets de `RGameInit`, `Simulation`, `MapManager`, `Map`,
  `MapBaseFund`, `MapMarkerList`, `UnitDefinition`, `GameSceneSO`,
  `GameModeConfig`, `MapMeta`, `GlobalConfigDefinition`.
- Protobuf `GameData`, `GameConfig`, `MapConfig`, `EntityConfig`.
- Structure du HUD `UIInGameContent` et des 13 écrans du projet Unity 6.
- Format `.rep` : DEFLATE brut → protobuf `GamePb.Replay` (`GameData` +
  `InputActions`) ; auto-save dans `AutoSaveReplays`, purge à 100 fichiers.
- Appels à `Replay.Load` réellement câblés : `ProcessJoinedGame` (partie live)
  et le smoke test `StreamingAssets/SmokeTestReplay` (fichier).

**Limites de méthode** (statuts réels : [`../LEDGER/07_plan_de_completion.md`](../LEDGER/07_plan_de_completion.md))

- DLL natives : **retail** `Battle Aces_Data/Plugins/x86_64/` ; le player
  reconstruit n'a pas la même disposition (ce n'est pas le retail).
- `RGame.dll` exporté = stubs ; le comportement se lit dans `GameAssembly.dll`.
- Shaders : les `.shader` exportés sont des aplats, le code réel est en **DXBC**
  (8 familles UI décodées).
- GUID Addressables : les GUID UI sont résolus ; les **64 unités** aussi
  ([13](13_unites_addressables.md)). Restent externes : VFX/scènes 3D hors
  unités, et 3 cibles de rendu runtime (`ui_menus/07` §3.2).
- Replay `.rep` : `RGameReplayFileState.TransitionIn` → `RunSmokeTestReplayUpdate`
  → `ReadyReplayState.Update` → `Simulation.CreateGame(recordFrames=1)`.
- Sélecteur replay : aucun (overlay uniquement).

Voir [09_etat_et_limites.md](09_etat_et_limites.md).
