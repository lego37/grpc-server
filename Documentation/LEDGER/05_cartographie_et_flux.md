# Cartographie et flux détaillés (vue inter-domaines)

Ce fichier donne le **détail** de la stack et des flux ; les fiches de domaine
restent la référence pour chaque composant.

---

## 1. Cartographie détaillée

### 1.1 Moteur
- Unity `2022.3.40f1`, IL2CPP, HDRP Medium, D3D11.
- Scènes racines retail : `RGameInit`, `RGameManagers`, `RGame1v1`, `RGame2v2`.
- Le projet Unity 6 (`unity/`) est une **reconstruction**, pas le retail.

### 1.2 Runtime managé (`GameAssembly.dll`, IL2CPP)
Assemblies (détail : `RGame/01_identite_et_structure.md`) :

| Assembly | Rôle |
|---|---|
| `RGame` | FSM, UI, gameplay, replay, services |
| `RGame.Generated` | protobuf + clients gRPC |
| `RGame.Collections` | collections natives, sparse sets |
| `RGame.Util` | FSM générique, helpers |
| `RGame.UI.DoozyRuntime.Bindy` | bindings/transformers UI |
| `RGame.ObjectiveFramework` | objectifs (runtime + types générés) |
| `RGame.Interfaces` | interfaces partagées |
| `RGame.VariableRegister` | variables/options/config |
| `RGame.ConfigLoader` | TOML / ligne de commande |
| `RGame.Const` | constantes |
| `RGame.Instrumentation` | profiling |

Points de couture managés : `RGameInit` (boot), `RGameSingleton` (FSM 14 états),
`ServiceManager`/`ServiceIntegration`, `UIMenuController`, `Simulation` (P/Invoke).

### 1.3 Simulation native (`Simulation.dll`)
- Monde ECS (`Uncapped::BasicEntityRegistry`), composants typés par hash EnTT.
- Systèmes : `SystemPathValidation`, `SystemPathfind`, `SystemPathing` (sous-monde
  de 10 systèmes), `SystemCollisionFilter`, `SystemSpatialClustering`,
  `SystemAreaModifier`, `SystemEntityVelocity`, `SystemLocalSteering`,
  `SystemCircumventObstacles`, `SystemAttackSurround`, `SystemCirclingBehavior`,
  `SystemCollision`, `SystemPositionUpdate`, `SystemHeight`.
- Pathfinding : `PathfindService` (A* sur graphe de coins préconstruit).
- Collisions : broadphase densité → contacts → spéciaux → publication d'événements.
- Carte : protobuf `GamePb.GameData` → `SimCreateWorld` → `MapData` dérivé de
  `MapConfig.CellData` → `MapFrame` (flatbuffer) pour l'IA/le client.
- Temps : pas de simulation `0.025 s` (config-driven), `Fixed` Q32.32.

### 1.4 IA native (`aiprogram.dll`)
- `AIStep`, `SystemFuzzyInput.Step`, `GetAIInputAction`.
- Règles floues : ensembles `A/B/C/D`, opérateurs `And/Or/Or_Post/And_Post`,
  sorties crisp / mutuellement exclusives.
- `fuzzylogicai.dll` : **non chargée en partie** ; ne pas y chercher le moteur.

### 1.5 Backend gRPC
11 services (détail : `reseau_et_steam/services/`) :

| Service | Flux | Appelé par |
|---|---|---|
| `FrontService` | `FrontConnection` | client retail |
| `GameService` | `GameConnection` | client + hôte IA |
| `AccountService` | `AccountConnection` | front |
| `DataService` | `DataConnection` | front |
| `DiscoveryService` | `DiscoveryConnection` | client/front |
| `ExternalService` | `ExternalConnection` | front |
| `GameManagerService` | `GameManagerConnection` | front/matchmaking |
| `GameManagerInternalGameService` | `…InternalGameConnection` | serveur de jeu |
| `MatchmakingService` | `MatchmakingConnection` | front |
| `PartyService` | `PartyConnection` | front |
| `RewardService` | `RewardConnection` | front/serveur |

### 1.6 UI
- Retail : `UIMenuController` + `ShowUIObject` + `UIPrefabTable` + canvas par
  `CanvasType` + ViewModels/Bindy + flow graph Doozy.
- Services UI : bootstrap, tables, Addressables, localisation, `UIPrefabTable`,
  `UIPoolManager`, `UILifecycleOwner`, `UIMenuController`,
  `UIFlowGraphService`, `UIPopupController`, `UILoginFlowController`,
  `Canvas`/rendu, notifications/postgame.
- Shaders : pipeline, blur, hologram, portrait, minimap, sprite shaders, glow,
  TMP SDF, matériaux/valeurs, recettes HLSL/ShaderGraph, animations/transitions.

### 1.7 Données
- protobuf `GamePb.GameData` → `GameConfig` → `MapConfig` (CellData, Alliances),
  `EntityConfig`, `ArmyConfig`, etc.
- flatbuffers `MapFrame`, `MapGridData`, `RegularGridData`, `ConvexCorner`,
  `EdgeData`, `CellShape`.
- Tables Addressables (50 requises), `StaticGameData`, progression.

### 1.8 Outils
- FrontEmu (`serveur/frontemu`) : front gRPC de test.
- REA/Ghidra, scripts Python, pilotes Frida.

---

## 2. Flux d'exécution détaillé

### 2.1 Boot
```
Unity player → GameAssembly (IL2CPP)
  → scène RGameInit
     → RGameInit.Awake/Start : tables Addressables, ServiceManager, FSM
  → RGameSingleton : état Initial → MainMenu
```

### 2.2 Login
```
client → FrontService.FrontConnection
  steam_login_request
    → (front) ExternalService.SteamAuth
    → (front) AccountService.StartSession
    → (front) RewardService.ServiceEvent
  ← login_response / version_response (push) / debug_info_update
  → profile_request / profile_response
```

### 2.3 Menu
```
UIMenuController.Show(screen)
  → UIPrefabTable.Get(prefab)
  → UIPoolManager.Get / instantiate
  → Canvas (CanvasType)
  → ViewModel bind (Bindy)
  → flow graph Doozy (navigation)
```

### 2.4 Matchmaking → partie
```
client → join_matchmaking_queue
  → MatchmakingService.JoinQueue
  → (front) GameManagerService.CreateGame
  ← matchmaking_game_found_notification (adresse/port)
client → GameService.GameConnection
  connect_request → connect_response
  join_game → joined_game (GameData gzip)
  ai_assignment_notification (si IA)
  ready_to_play → game_started
```

### 2.5 Entrée en simulation
```
GameServerIntegration.ProcessJoinedGame
  → Simulation.CreateGame
     → GameData (protobuf) ← GlobalConfigDefinition + MapMeta + GameModeConfig
     → MapManager.Load (scène additive)
     → SimInit / SimCreateWorld
     → SimGetMapFrame / SimGetMapFrameSize
     → Simulation.StartSimThread
```

### 2.6 Boucle de partie
```
SimStep (dt = 0.025 s)
  → systèmes ECS dans l'ordre :
     Height → … → PathValidation → Pathfind → Pathing (sous-monde 10 systèmes)
     → PerformAction → …
  → SystemCollision::Step (2 pas par frame de ~50 ms)
  → aiprogram.dll : AIStep / SystemFuzzyInput / GetAIInputAction
  → HUD (UIInGameContent)
```

### 2.7 Fin de partie
```
game_ended
  → end_of_game_request → end_of_game_response
  → conversion PlayerProgressionData → CommonPb.EndOfGameResponse
  → GameClientConsumer tag 17
```

### 2.8 Replay
```
GamePb.Replay { GameData, repeated InputActions }
  → DEFLATE
  → Replay.Load → playback (32×/16× selon mode)
```

---

## 3. Dépendances (détail)

| Dépendance | Contrat | Preuve |
|---|---|---|
| `RGame` → `RGame.Generated` | types protobuf/gRPC | génération |
| `RGame` → `Simulation.dll` | `SimCreateWorld`, `SimStep`, `SimGetMapFrame`, `SimInit` | `Simulation.cs` (P/Invoke) |
| `RGame` → `aiprogram.dll` | `AIStep`, `GetAIInputAction` | `Simulation.cs` / IA |
| `Simulation.dll` → `aiprogram.dll` | monde IA | `CreateAIWorld` |
| `Simulation.dll` → `fuzzylogicai.dll` | chargement dynamique | non chargée en partie |
| client → `FrontService` | flux bidirectionnel | observé |
| client → `GameService` | flux bidirectionnel | observé |
| client → services | **11** services gRPC (`RGame.Generated`) | canaux **front** et **game** observés (`reseau_et_steam/01_pile_et_boot.md` §5.1) ; `discovery` documenté (§11) |
| front → backend | non observable | **limite externe** : backend non livré (`04_points_ouverts.md` §2) — ne pas la marquer « inféré » |
| UI → services UI | bootstrap/tables/localisation/pools | prouvé |

---

## 4. Points d'entrée par objectif

| Objectif | Fichier/module | Recette |
|---|---|---|
| Backend | `serveur/frontemu` | `services/README.md` |
| Service gRPC | `rgame_generated/annexes` | `services/` |
| Boot/FSM | `RGameInit`, `RGameSingleton` | `RGame/02` |
| Écran/menu | `ui_menus` | `08_recette_menu.md` |
| Unité | `UnitDefinition`/`EntityConfig` | `HDRP/04` |
| Carte | `MapMeta`, `.cells.bytes` | `HDRP/03` |
| IA/physique | `Simulation.dll`, `aiprogram.dll` | `IA_Navigation_Collisions/` |
| Shader | `ui_menus/shaders/` | `10_recettes_hlsl_et_shadergraph.md` |
| Debug/commande | terminal, smoke tests | `RGame/11` |

---

## 5. Contraintes par couche

Voir [`03_preuves_et_versions.md`](03_preuves_et_versions.md) et le hub
[`../README.md`](../README.md) §5. Les plus coûteuses : stubs IL, HDRP 17.6 vs
2022, fixed-point, backend absent, shaders factices.