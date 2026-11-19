# 12 — Échecs, limites et questions ouvertes

**Rôle** : consigner ce qui n'a pas pu être prouvé, ce qui est cassé, absent
ou incertain dans le build retail, les pièges de lecture du dump, et les
questions qui restent ouvertes. Cette fiche est **vivante** : elle doit être
mise à jour à chaque nouvelle preuve.

**Preuves principales** : l'ensemble des fiches `Documentation/RGame/`, les
dumps `GameAssembly.dll` et `RGame.dll`, les observations du client `37822`,
[`../HDRP/09_etat_et_limites.md`](../HDRP/09_etat_et_limites.md) et
[`../HDRP/10_replays.md`](../HDRP/10_replays.md).

---

## 1. Limite fondatrice : les stubs IL

`serveur/analysis/uint32_test/RGame.dll` est une assembly managée .NET
(PE32 + en-tête CLR, MSIL, version `0.0.0.0`). Ses **corps de méthodes sont
des stubs** : chaque méthode a une longueur de 0 à quelques octets et un corps
vide.

Conséquences :

| Ce qui est fiable | Ce qui ne l'est pas |
|---|---|
| noms de types, champs, méthodes | ordre des instructions |
| signatures et paramètres | valeurs calculées |
| offsets de champs | branches, boucles, conditions |
| attributs (`[CompilerGenerated]`, `[PluginAttr]`…) | appels réels |
| hiérarchie et interfaces | comportement à l'exécution |
| assemblys référencés | constantes non littérales |

Toute affirmation de **comportement** doit venir :

1. d'un désassemblage de `GameAssembly.dll` (adresses `0x18...`) ;
2. d'une observation du client retail ;
3. d'un artefact (`.rep`, log, capture réseau).

Le fait qu'une méthode existe ne prouve pas qu'elle est appelée. Le fait
qu'un champ existe ne prouve pas qu'il est lu.

---

## 2. Provenance de l'artefact

| Question | Réponse | Statut |
|---|---|---|
| D'où vient `RGame.dll` ? | `serveur/analysis/uint32_test/RGame.dll` | prouvé |
| Est-ce le binaire retail ? | `Player.log` : `Build Version: 37822`, `Unity version: 2022.3.40f1`, `Development build: False` | **prouvé** |
| Est-ce le binaire du build `37822` ? | `Player.log` `Build Version: 37822` + `Front` `Build Version match successful ... Client Build = 37822` | **prouvé** |
| Les corps sont-ils volontairement vidés ? | oui, stubs systématiques | prouvé |
| Les adresses RVA viennent-elles du même build ? | `serveur/analysis/names_index.tsv` | **prouvé** : `names_index.tsv` est généré par `serveur/analysis/build_names_index.py` à partir d'`il2cpp.json` (Il2CppInspector sur `GameAssembly.dll`) — même binaire |

**Piège** : un offset de champ lu dans `RGame.dll` n'est pas une adresse
d'exécution. Les offsets `0x...` des fiches sont des offsets de **classe
managée** ; les adresses `0x18...` sont des **RVA** de `GameAssembly.dll`
(base `0x180000000`).

---

## 3. Chemins inférés

### 3.1 Transitions désormais prouvées

Le désassemblage de `GameAssembly.dll` a établi les enchaînements suivants,
qui ne sont donc plus des inférences :

| Transition | Preuve |
|---|---|
| `RGameInitialState → RGameReplayFileState` | `ReplayFiles` (`0x280`) non vide |
| `RGameInitialState → RGameReplaySmokeTestState` | sinon `ReplaySmokeTest` (`0x298`) |
| `RGameInitialState → RGameAiSmokeTestState` | sinon `AISmokeTest` (`0x2A0`) |
| `RGameInitialState → Tutorial01 / Tutorial02 / MainMenu` | `_buildRelease` puis `HasFeatureFlag(1/2)` |
| `RGameMainMenuState → RGameTutorial01State` | FTUE `[state+0x21]` |
| `RGameMainMenuState → RGameJoiningGameState` | `Nullable<int>` en `0x24` écrit par `OnJoiningGame` |
| `RGameMainMenuState → RGamePredictJoiningGameState` | `Nullable<int>` en `0x2C` écrit par `OnPredictJoiningGame` |
| `RGamePredictJoiningGameState → RGameJoiningGameState` | `[state+0x28]` rejoint, mode en `0x2C` |
| `RGamePredictJoiningGameState → RGameMainMenuState` | échec de prédiction |
| `RGameJoiningGameState → RGameLoadingGameState` | `HasActiveGameConnectionInfo()` et `GameInstanceState == 3` |
| `RGameLoadingGameState → RGameLoadingGameUIState` | `Simulation_GamePresentationStartedUIFlow` |
| `RGameLoadingGameUIState → RGameInGameState` | `[state+0x20]` chargé et `UIManager[0x1B0] == 0` |
| `RGameInGameState → PostGame / MainMenu` | `Simulation_SimulationShutdownUIFlow`, flag des args |
| `RGamePostGameState → RGameJoiningGameState` | `[state+0x20]` fin, mode en `0x24` |

Le détail des offsets et des branches est dans
[`02_cycle_de_vie_et_etats.md`](02_cycle_de_vie_et_etats.md) §3–4.

### 3.2 Enchaînements désormais prouvés (2026-11-19)

Les quatre points autrefois marqués « inférés » sont tranchés :

| Chemin | Preuve | Résultat |
|---|---|---|
| `check_client_version` → `get_filtered_environments` → `steam_login_request` | **capture** `serveur/frontemu/front_emu.prev.log` (03:39:28 et 04:07:15, même ordre deux fois) | ordre du client prouvé |
| `FrontServerIntegration.Login` | désassemblage `0x183E3CEA0` → `SteamLoginAsync` (`0x183E3CB70`) → coroutine `d__221.MoveNext` (`0x183E4B430`) : `GetAuthSessionTicketAsync` → `SteamLoginRequestData` → envoi | chaîne prouvée ; le front répond `login_response` **et** `version_response` |
| `Replay.Load` → création de simulation | `LoadFromStream` → `Load` → `Play(speed)` → `ChangeState(PlayReplayState)` ; `ReadyReplayState.Update` (`0x183DDEF40`) → `CreateGame` à `0x183DDF07D`, `recordFrames: true` | **correction** : `CreateReplayGame`/`CreateSpectatorGame` n'ont **aucun appelant** ; le chemin est `CreateGame` |
| `ServiceManager.Init` (`0x183E57470`) | désassemblage : `FrontServerIntegration()` (`0x183E48DA0`) → `FrontServerIntegration.Init` (`0x183E36630`) → `GameServerIntegration.Init` (`0x183E4CDB0`) → `SeasonRuntime.Init` (`0x183DD56C0`) → `ProvingGroundsRuntime.Init` (`0x183E29900`) | ordre **complet** prouvé |
| `GameServerIntegration.AutoSaveReplay` | appelé par `ProcessJoinedGame`, `CleanupGameState`, `HandleApplicationQuit` | prouvé |
| argument CLI → `ReplayFiles` / `ReplayStartFrame` / `ReplayEndFrame` | `--ReplayFiles` etc. (littéraux metadata + `ParseAliases` case-sensitive) | prouvé |

**Correction de nom** : `CreateReplayGame` (`0x3DDC960`) et `CreateSpectatorGame`
(`0x3DDCA20`) existent et appellent `Simulation.CreateGame(_gameData, cb,
recordFrames: false)`, mais **aucun appelant** : ils ne sont pas sur le chemin du
`.rep` fichier ; `BeginSpectate` (`0x3DDCCB0`) appelle directement `CreateGame`.

**Ce qui reste hors de portée** : l'ordre **côté serveur** entre services backend
(front → data/external/game-manager/matchmaking/party/reward). Aucune capture
retail n'existe ; c'est une **limite externe**, pas une inférence
([`../LEDGER/04_points_ouverts.md`](../LEDGER/04_points_ouverts.md) §2).

### 3.3 Chargement des tables désormais prouvé

`RGameInit.Start` (`RGameInit+<Start>d__20.MoveNext`, RVA `0x3DFE460`) appelle,
dans cet ordre :

1. `AsyncAssetTables.LoadTableInBackground` (`0x1381620`) ;
2. `RGameRequiredTables.LoadAllPreMenuTable` (`0x3E19CD0`), qui charge
   12 tables pré-menu ;
3. `RGameRequiredTables.LoadAll` (`0x3E1A340`), qui charge les 50 tables ;
4. `Task.WhenAll` sur les deux listes de tâches.

`RGameRequiredTables.LoadInBackground` (`0x3E19C60`) existe séparément et délègue
à `AsyncAssetTables.LoadTableInBackground`. Le détail et la liste des 12 tables
sont dans [`06_donnees_tables_et_progression.md`](06_donnees_tables_et_progression.md) §2.3.

**Règle** : ne pas transformer une inférence en fait dans une fiche voisine.
Si une fiche affirme un enchaînement, elle doit le marquer **inféré**.

---

## 4. Faux amis et doublons

### 4.1 `RGame.FMath`

`DiffableCs/RGame.FMath` (15 fichiers) contient `F32`, `F64`, `Fixed32`,
`Fixed64`, vecteurs et quaternions en virgule fixe.

**Fait** : `RGame.dll` **ne référence pas** `RGame.FMath`.
**Conséquence** : ce n'est pas une dépendance runtime du client managé. Il est
utilisé par la simulation native ou par un autre assembly, ou il s'agit d'un
reliquat. Ne pas l'inclure dans la chaîne de boot.

### 4.2 `RGame.OdinInspector.Attributes`

`DiffableCs/RGame.OdinInspector.Attributes` (10 fichiers) contient des
attributs editor (`CaptureParentValues`, `HexNumeric`, `ShowTranslation`…).

**Fait** : `RGame.dll` référence `Sirenix.OdinInspector.Attributes`, pas
`RGame.OdinInspector.Attributes`.
**Conséquence** : c'est un **doublon source** ou une assembly editor, pas une
dépendance runtime.

### 4.3 Deux `Replay`

- `GamePb.Replay` : message protobuf.
- `Uncapped.Replay` : lecteur/écrivain.

Les deux portent le même nom dans des namespaces différents. Une recherche
textuelle sur « Replay » renvoie les deux ; vérifier le namespace avant de
conclure.

### 4.4 Deux `ObjectiveFramework`

- `DiffableCs/RGame/Uncapped/ObjectiveFramework/` : 92 fichiers, compilés
  dans `RGame.dll`.
- `DiffableCs/RGame.ObjectiveFramework/` : 24 fichiers, assembly séparée.

Ne pas déduire le contenu de l'un du contenu de l'autre.

### 4.5 Deux `SteamInventory`

- `SteamInventory` (statique, dans `RGame`) : cache et API de haut niveau.
- `Steamworks.SteamInventory` (package Facepunch) : API native.

Les traces d'appel mélangent les deux.

### 4.6 `RGameLegacyTutorial02State`

`RGameLegacyTutorial02State` existe dans `RGameSingleton.cs` avec
`TransitionIn` (`0x3DF3560`), `Update` (`0x3DF3F50`) et `TransitionOut`
(`0x3DF4070`), mais **aucun champ dédié** dans le singleton.

**Fait** : la classe est compilée.
**Prouvé (négatif)** : aucune transition de la FSM actuelle ne la cible ; c'est un reliquat.
**Question** : est-elle référencée par une transition déclarée ailleurs ?

### 4.7 14 états pour 13 champs

`RGameSingleton` a 13 champs `_rgame*State` (`0x2B8`–`0x318`), mais 14 classes
d'état : `RGameTutorialState` (abstraite) et `RGameLegacyTutorial02State`
(sans champ) complètent la liste. Le chiffre « 14 états » est un compte de
**classes**, pas de champs.

---

## 5. Ce qui est cassé, absent ou incertain en retail

| Élément | État | Preuve |
|---|---|---|
| `ReplayFiles` | **prouvé** | lu par `RGameReplayFileState.TransitionIn` ; argument `--ReplayFiles` (littéral 13952, casse exacte) |
| `ReplaySmokeTest` | **prouvé** | lu par `RGameInitialState.Update` ; argument `--ReplaySmokeTest` (littéral 13954) |
| `ReplayStartFrame` / `ReplayEndFrame` | **prouvé** | validés par `ShouldCapture`, consommés par `RunSmokeTestReplayUpdate` |
| `RGameReplayFileState` | **prouvé** | déclenché si `ReplayFiles` est non vide |
| `RGameReplaySmokeTestState` | **prouvé** | déclenché si `ReplayFiles` est vide et `ReplaySmokeTest` vrai |
| `RunSmokeTestReplayUpdate` | **prouvé** | deux appelants : états replay fichier et smoke test |
| `ReplayBrowser` | **absent** | aucun écran de navigation de replays |
| `UIDebugController` | **vide** | aucun champ, aucune méthode |
| `-frontoverride` | **prioritaire** | le TOML client ne suffit pas |
| émulateur Steam | **non requis au boot** | le menu se lance sans Steam |
| login front | **dépend de Steam** | `AuthTicket` |

**Piège** : la **variable** et le **nom d'argument** sont désormais tous deux
prouvés (littéraux `ReplayFiles`/`ReplaySmokeTest` dans `global-metadata.dat`,
comparaison case-sensitive de `ParseAliases`). Les messages
`-replaystartframe` de `ShouldCapture` sont historiques : ils ne prouvent pas
que la variable est inerte.

---

## 6. Ce que le client ne fait pas

- Il n'y a **aucun RPC replay** dans `front_pb`. Le replay est local.
- Il n'y a **pas de navigateur de replays**.
- Le replay ne contient **pas l'état de la simulation** : seulement
  `GameData` + les inputs frame par frame.
- Le client ne dépend pas d'un émulateur Steam pour démarrer.
- Les services `Matchmaking`, `Party`, `Reward`, `Discovery`, `External` et
  `GameManager` sont générés mais leur usage runtime n'est pas tous prouvé.
- Les commandes `Command*` ne sont pas annotées `[RegisterCommand]` dans le
  dump : leur enregistrement réel n'est pas lisible.

---

## 7. Échecs rencontrés pendant la documentation

| Échec | Cause | Contournement |
|---|---|---|
| lire le comportement dans `RGame.dll` | corps stubs | désassembler `GameAssembly.dll` |
| retrouver `Terminal` dans `RGame` | il est dans `CommandTerminal` | chercher dans les assemblys référencés |
| retrouver `ReplayBrowser` | il n'existe pas | documenter `UIInGameReplayController` |
| prouver le nom d'argument de `ReplayFiles` | `ReadVariables` pointe vers `0x6AF170`, adresse partagée | variable **prouvée** (littéral `global-metadata.dat` 13952) ; nom CLI **prouvé** |
| énumérer les 154 ViewModels | volume | renvoyer au catalogue `ui_menus` |
| lire les chemins TOML | tableau statique initialisé dans le constructeur | renvoyer à `demarrage/` |
| prouver le thread de simulation | pas de trace d'exécution | champs + méthodes + locks |
| identifier le type `Replay` | deux types homonymes | qualifier le namespace |
| trouver `RGameLegacyTutorial02State` dans la FSM | pas de champ | documenter comme reliquat |
| caster un `RGame.dll` complet | stubs | ne pas s'en servir pour l'exécution |

**Ce qui n'a pas marché** : tenter de déduire les transitions FSM à partir des
seuls noms de méthodes. Les noms donnent l'intention, pas l'ordre. Il a fallu
désassembler les `Update` et les handlers de signaux dans
`GameAssembly.dll` pour fixer les branches et les champs `Nullable<int>`.

---

## 8. Limites (registre : ../LEDGER/04_points_ouverts.md)

> **Statut** : limites de méthode, pas des TODO. Registre : [LEDGER/04](../LEDGER/04_points_ouverts.md).



### 8.1 Boot et FSM

1. Qui écrit les indicateurs `[RGamePredictJoiningGameState+0x28]` (rejoint)
   et `+0x24` (échec de prédiction) ?
2. `RGameInitialState.TransitionIn` fixe `state+0x20 = 1` quand `AISmokeTest`
   est vrai : cet indicateur est-il lu ailleurs que pour couper l'abonnement
   tutoriel ?
3. `RGameLegacyTutorial02State` est-il encore accessible ?
4. Pourquoi `RGameTutorial02State` et `RGameLegacyTutorial02State` coexistent-ils ?

### 8.2 Réseau

5. Le client utilise-t-il `MatchmakingService`, `PartyService` ou
   `RewardService` directement, ou seulement via le front ?
6. Quelle est la politique de retry exacte de `FrontServerIntegration`
   (`_steamLoginRetryBackoff`) ?
7. Que contient `DisconnectContext` et comment est-il rempli ?
8. Le client peut-il se reconnecter à une partie après un crash ?

### 8.3 Simulation

9. Quelle est la cadence réelle de la boucle `SimThread` ?
10. Comment `CaughtUpFrameDeltaThreshold = 3` est-il appliqué ?
11. Les checksums couvrent-ils tous les systèmes ou seulement une liste ?
12. `Simulation.CreateGame` appelle-t-il `SimInit` une fois par processus ou
    par partie ?

### 8.4 Replay

13. **Partiellement résolu** : `ReadyReplayState.Update` (`0x183DDEF40`)
    appelle `Simulation.CreateGame` à `0x183DDF07D` (`recordFrames: true`) ;
    l'état exact qui précède reste une **limite** (`LEDGER/04` §2, backend/FSM non observés).
14. **Résolu** : les noms sont `--ReplayFiles`, `--ReplaySmokeTest`,
    `--ReplayStartFrame`, `--ReplayEndFrame` (littéraux `global-metadata.dat`
    13952/13954/13955/13951, comparaison case-sensitive).
15. **Résolu** : `Replay.AutoSaveReplay` (`0x183DDDC10`) purge les plus anciens
    au-delà de 100 fichiers (voir [`../HDRP/10_replays.md`](../HDRP/10_replays.md)).
16. **Résolu** : dans le flux fichier, `ReadyReplayState.Update`
    (`0x3DDEF40`) crée la simulation (`Simulation.CreateGame` à `0x3DDF07D`,
    `recordFrames: true`), puis `Play(speed)` appelle
    `ChangeState(PlayReplayState)` ; `PlayReplayState.Update` fait
    `StepTo(frame)` + `LockStepAdvanceFrame()`. Voir
    [`fonctions/07_replay.md`](fonctions/07_replay.md) §4.22.
17. **Résolu (négatif)** : aucun chemin UI ; `ReplayUI` est un overlay in-game,
    pas un sélecteur.

### 8.5 Données

18. **Résolu (31/10/2026)** : les 50 tables sont demandées au boot par
    `RGameInit.Start` via `RGameRequiredTables.LoadAll`; 12 d'entre elles sont
    en plus demandées plus tôt par `LoadAllPreMenuTable`. `LoadInBackground`
    reste une entrée séparée pour un chargement à la demande. Preuve :
    `GameAssembly.dll`, `RGameInit+<Start>d__20.MoveNext` (`0x3DFE460`),
    `LoadAllPreMenuTable` (`0x3E19CD0`), `LoadAll` (`0x3E1A340`).
19. Quel est le format exact des éléments de table (`IntegerElement`) ?
20. Comment `GlobalConfigDefinition` est-il converti en `GameConfig` ?

### 8.6 Plateforme

21. Que se passe-t-il si Steam est absent au login ?
22. La synchronisation Steam Cloud écrase-t-elle le fichier local ou
    l'inverse ?
23. Quels entitlements sont réellement vérifiés côté client ?

### 8.7 Outils

24. Quels hotkeys ouvrent le terminal ?
25. Les commandes `Command*` sont-elles toutes enregistrées en retail ?
26. `UIDebugController` a-t-il perdu son contenu à la compilation ou était-il
    déjà vide ?
27. Les smoke tests écrivent-ils un journal exploitable sans UI ?

---

## 9. Ce qu'il faudrait pour aller plus loin

| Besoin | Moyen |
|---|---|
| prouver une transition FSM | trace d'exécution ou désassemblage ciblé de `Update` |
| prouver un appel | breakpoint sur l'adresse RVA |
| prouver le format d'un message | capture réseau + décodage protobuf |
| prouver le contenu d'un `.rep` | décodage avec `serveur/frontemu/replay_dec.py` |
| prouver les tables | dump des assets Addressables |
| prouver l'inventaire | logs Steam + `SteamInventory` |
| prouver le profiling | CSV de `ProfilerTimings` |
| prouver le terminal | hotkey + commande `help` |

---

## 10. Règles de mise à jour

1. Toute nouvelle preuve doit être datée et sourcée (fichier, adresse, log).
2. Une inférence qui devient un fait doit être déplacée de la section 3 vers
   la fiche concernée, avec sa preuve.
3. Un échec ne doit pas être supprimé : il doit être conservé comme piège.
4. Ne pas dupliquer ici ce qui est déjà prouvé ailleurs : renvoyer à la fiche.
5. Ne pas conclure qu'une option fonctionne parce qu'elle est déclarée.

---

## 11. Corrections et précisions d'audit (31/10/2026)

Les affirmations suivantes ont été **retirées, contredites ou précisées** par un
comptage source ou un désassemblage. Les valeurs corrigées ne doivent pas être
remplacées par les anciennes.

| Ancienne affirmation | Réalité prouvée | Preuve |
|---|---|---|
| `IGameDependenciesProvider` : 97 propriétés | **48 propriétés** | `IGameDependenciesProvider.cs` |
| `IMenuDependenciesProvider` : 64 propriétés | **31 propriétés** | `UI/IMenuDependenciesProvider.cs` |
| `FrontServerIntegration` : 156 méthodes publiques | **155 méthodes métier**, 181 déclarations publiques dont 26 accesseurs | comptage `_audit_counts.py` |
| `GameServerIntegration` : 48 méthodes publiques | **47 méthodes métier**, 52 déclarations publiques dont 5 accesseurs | comptage `_audit_counts.py` |
| `CameraController` implémente `ICameraControllerModifier` | il **détient** `ICameraControllerModifier _cameraModifier` (`0xA8`) ; c'est `VariableRegister` qui implémente l'interface | `CameraController.cs`, `VariableRegister.cs` |
| `MapManager` expose `InitMap` / `LoadCoroutine` | ces coroutines sont **privées** ; l'API publique est `Init`, `Load`, `IsTrackingLoadedMap`, `CurrentMap`, `IsLoading` et le champ `OnLoadMapStarted` | `MapManager.cs` |
| `FogOfWarManager` s'appuie sur `VolumetricWarFogRuntime` | utilise `VolumetricFogOfWar` (`0xA0`) et `FogOfWarOverlayPass` (`0x98`), avec `VisibilityRendererCompute` | `FogOfWar/FogOfWarManager.cs` |
| `GlobalConfigDefinition` : 88 membres | **43 champs sérialisés** + 43 accesseurs | `GlobalConfigDefinition.cs` |
| `ClientGlobalConfigDefinition` : 59 membres | **55 champs**, dont 2 exposés par accesseurs | `ClientGlobalConfigDefinition.cs` |
| `*Accessor` : 16 fichiers | **18 fichiers** | `Uncapped/UI` |
| `UIPostGameController` : FSM à 7 états | **6 états concrets** + base abstraite `BasePostGameFSMState` | `UIPostGameController.cs` |
| ordre des tables « piloté par `RGameInit.Start` » (avant vérification) | ordre **prouvé** dans `RGameInit.Start` : `LoadAllPreMenuTable` puis `LoadAll`, suivis de `Task.WhenAll` | `0x3DFE460`, `0x3E19CD0`, `0x3E1A340` |
| `FuzzyLogicAI.Debug` : dossier de 14 fichiers | chemin exact : `RGame/Uncapped/FuzzyLogicAI/Debug` (14 fichiers, namespace `Uncapped.FuzzyLogicAI.Debug`) | arborescence source |
| `IGameDependenciesProvider` expose `UIMenuController`, `UIGameController`, `UIPostGameController`, `NavigationStack`, `UIPoolManager`, `PlayerGameInstance`, `CommandPanel`, `StaticGameData`, `GameSettingsController`, `DeckSelector`, `LocalDeckStorage`, `SteamManager`, `TelemetryDataProvider`, `Terminal`, `MockDataProvider`, `ProfilerTimings` | ces propriétés **n'existent pas** dans l'interface ; elles sont exposées ailleurs | `IGameDependenciesProvider.cs` |
| `RGame` utilise directement « le front, le game, l'account et le data » | seuls `FrontServiceClient` et `GameServiceClient` sont référencés dans `RGame` ; `AccountServiceClient` et `DataServiceClient` ne le sont pas | recherche des `*ServiceClient` hors `RGame.Generated` |
| namespace généré « `Uncapped` » : 99 fichiers | `Uncapped.Flatbuffers` (89) + `Uncapped.Flatbuffers.Debug` (10) ; 3 fichiers sans namespace | comptage de `RGame.Generated` |
| `ProtocolUtil.BuildReconcileProgressionRequest` | la méthode existe sous le nom exact `BuildReconileProgressionRequest` (faute de frappe dans la source) | `ProtocolUtil.cs` |
| tableau des services sans `GameManagerInternalGame` | le flux `GameManagerInternalGameConnection` existe dans `GameManagerPb` et a été ajouté | `GameManagerPb/GameManagerInternalGameService.cs` |
| chaîne de fin de partie présentée comme un enchaînement prouvé | `SimEvent_GameCompleted` → `EndOfGameRequest` est prouvé ; `ProcessEndOfGameResponse` → `MatchDataManager.EndOfGameResponse` reste une **limite** (backend absent, `LEDGER/04` §2) ; inféré (signal générique non résolu) | `0x3E50680`, `0x3E54620`, `0x3E51620` |
| sections Bugsnag « game », « config », « replay » | exemples **non prouvables** : valeurs absentes des stubs — **limite** (`LEDGER/04` §3) | `CrashMetadata.cs`, `BugsnagCrashReporter.cs` |
| callbacks Steam « hors du thread Unity » | file `ConcurrentQueue<object>` prouvée ; provenance **prouvée** : `ba_thread.js` mesure le **même tid (10116)** pour `RGameSingleton.Awake`, `RGameSingleton.Init`, `RGameInstance.InitSystems`, `OnSteamInventoryUpdated` et `OnSteamDefinitionsUpdated` ; les callbacks tournent donc sur le **thread principal Unity** | `SteamInventory.cs` |

Ces corrections portent sur la **description** ; elles ne changent pas le
comportement observé du client `37822`.

---

Dernière mise à jour : **31/10/2026**.
