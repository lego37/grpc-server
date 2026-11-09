# 02 — Simulation native et données de partie

**Rôle** : documenter les DLL natives, la création d'un monde de simulation,
le thread de simulation, le protobuf `GameData` et l'intégration IA.

**Preuves** : exports PE de `Simulation.dll`, `aiprogram.dll`,
`fuzzylogicai.dll` ; `GameAssembly.dll` désassemblé (`Simulation.CreateGame`
`0x183E67540`, `Simulation.DestroySimulationWorld` `0x183E64D00`,
`MapManager.LoadCoroutine` `0x183DBCF80`, `MapManager.InitMap.MoveNext`
`0x183DBBFE0`) ; `DiffableCs\RGame\Uncapped\Simulation.cs`, `AIProgram.cs`,
`AIManager.cs`, `GameServerIntegration.cs` ; protobuf
`DiffableCs\RGame.Generated\GamePb\*`.

---

## 1. Les DLL natives

Chemins retail :
`E:\Battle Aces (Beta)\Battle Aces (Beta) - free\Battle Aces_Data\Plugins\x86_64\`

| DLL | Taille | ImageBase | Exports | Dépendances |
|---|---:|---|---:|---|
| `Simulation.dll` | 4 751 872 | `0x180000000` | 26 | `KERNEL32.dll` |
| `aiprogram.dll` | 3 616 256 | `0x180000000` | 14 | `KERNEL32.dll` |
| `fuzzylogicai.dll` | 1 545 216 | `0x180000000` | 7 | `KERNEL32.dll` |

### 1.1 `Simulation.dll`

| Export | Adresse | Rôle |
|---|---|---|
| `SimInit` | `0x13EA0` | initialise le moteur de simulation (`bool enableProfiling`) |
| `SimCreateWorld` | `0x13770` | crée un monde, retourne un handle `ulong` et un buffer |
| `SimDestroyWorld` | `0x13890` | détruit un monde |
| `SimDestroy` | `0x13820` | détruit le moteur |
| `SimStep` | `0x14180` | avance d'un pas (`uint dt`, `ref int currentGameTime`) |
| `SimProcessMsg` | `0x13FD0` | injecte un message/commande dans le monde |
| `SimGetSimFrameBuffer` | `0x13CD0` | récupère la frame de simulation |
| `SimMakeSimFrame` | `0x13F20` | fabrique une frame pour une alliance |
| `SimGetMapFrameSize` | `0x13C40` | taille du tampon de carte |
| `SimGetMapFrame` | `0x13BB0` | tampon de carte (utilisé par l'IA) |
| `SimGetLabelsFrameBuffer` | `0x13A50` | tampon de labels |
| `SimGetLabelsFrameBufferSize` | `0x13B00` | taille du tampon de labels |
| `SimGetConnectedPlayers` | `0x13910` | joueurs connectés |
| `SimGetConnectedPlayersSizeAndVersion` | `0x139A0` | taille/version des joueurs |
| `SimGetSystemCount` | `0x13D60` | nombre de systèmes |
| `SimGetSystemIDAttributes` | `0x13DF0` | attributs d'un système |
| `SimCrashOnCommand` | `0x13700` | crash volontaire (debug) |
| `SimSetLogCallBack` | `0x14080` | log |
| `SimSetLogFlags` | `0x14100` | verbosité |
| `SimGetDebugDrawCommandBuffer` | `0x136F0` | no-op |
| `SimGetDebugDrawCommandBufferCount` | `0x136F0` | no-op |
| `SimGetDebugDrawCommandBufferSize` | `0x136F0` | no-op |
| `SimClearAllDebugDrawCommandBuffers` | `0x136F0` | no-op |
| `SimGetSimDebugInfoFrameBuffer` | `0x136F0` | no-op |
| `SimMakeSimDebugInfoFrame` | `0x136F0` | no-op |
| `SimSetDebugDrawCommandListsActive` | `0x136F0` | no-op |

**Prouvé** : sept exports de debug partagent exactement l'adresse `0x136F0`.
C'est un stub commun (`ret`), pas sept fonctions distinctes. Ne pas bâtir de
diagnostic sur ces exports.

> **Comportement réel des exports** (corps derrière le wrapper + trampoline,
> logs, contrat) : [`12_exports_simulation.md`](12_exports_simulation.md).
> Les adresses ci-dessus sont des **RVA** ; le corps réel (`SimCreateWorld` →
> `0x18000EF80`, `SimStep` → `0x1800105F0`) y est documenté en pseudocode.

### 1.2 `aiprogram.dll`

| Export | Adresse |
|---|---|
| `AIAddAIArmyId` | `0xD960` |
| `AICreateWorld` | `0xD9F0` |
| `AIDestroy` | `0xDAF0` |
| `AIDestroyWorld` | `0xDB60` |
| `AIInit` | `0xDBE0` |
| `AIRemoveAIArmyId` | `0xDC60` |
| `AISetLogCallBack` | `0xDCF0` |
| `AISetLogFlags` | `0xDD70` |
| `AISpyOnSimFrame` | `0xDDF0` |
| `AIStep` | `0xDEE0` |
| `AIUpdateLabel` | `0xDF70` |
| `AIUpdateRule` | `0xE060` |
| `AIUpdateSimFrame` | `0xE110` |
| `GetAIInputAction` | `0xE200` |

### 1.3 `fuzzylogicai.dll`

| Export | Adresse |
|---|---|
| `AIInit` | `0x2B30` |
| `AIDestroy` | `0x2BB0` |
| `AICreateWorld` | `0x3170` |
| `AIDestroyWorld` | `0x3700` |
| `AISetLogCallBack` | `0x2DF0` |
| `AISetLogFlags` | `0x30F0` |
| `AIStep` | `0x3A90` |

`fuzzylogicai.dll` expose un sous-ensemble de `aiprogram.dll` : sept fonctions
communes, sans `AIAddAIArmyId`, `AIUpdateSimFrame` ni `GetAIInputAction`.
**Prouvé (par la table d'exports)** : `fuzzylogicai.dll` (7 exports strictement
contenus dans les 14 de `aiprogram.dll`) est le **noyau de logique floue** ; il
lui manque les points d'intégration à la simulation (`AIUpdateSimFrame`,
`AIUpdateLabel`, `AIUpdateRule`, `AISpyOnSimFrame`) et l'entrée d'action
(`GetAIInputAction`), donc ce n'est pas un moteur d'IA complet. Il est chargé
dynamiquement et **n'est pas chargé en partie**.

---

## 2. Signatures managées (prouvées)

`Simulation.cs` déclare chaque export comme un `MulticastDelegate` statique,
résolu par `[PluginFunctionAttr]` :

| Délégué | Signature |
|---|---|
| `SimInitDelegate` | `int Invoke(bool enableProfiling)` |
| `SimDestroyDelegate` | `int Invoke()` |
| `SimSetLogCallBackDelegate` | callback `(SimLogType, string)` |
| `SimSetLogFlagsDelegate` | flags de log |
| `SimCreateWorldDelegate` | `int Invoke(out byte[] buffer, uint bytes, ref ulong handle)` |
| `SimDestroyWorldDelegate` | `int Invoke(ulong worldHandle)` |
| `SimStepDelegate` | `int Invoke(ulong worldHandle, uint dt, ref int currentGameTime)` |
| `SimProcessMsgDelegate` | `int Invoke(ulong worldHandle, out byte[] buffer, uint bytes)` |
| `SimGetSimFrameBufferDelegate` | `int Invoke(ulong worldHandle, out IntPtr dst)` |
| `SimMakeSimFrameDelegate` | `int Invoke(ulong worldHandle, uint viewerAllianceId, ref uint size)` |
| `SimGetLabelsFrameBufferSizeDelegate` | `int Invoke(ulong worldHandle, ref uint size)` |
| `SimGetLabelsFrameBufferDelegate` | `int Invoke(ulong worldHandle, out IntPtr dst)` |
| `SimGetConnectedPlayersSizeAndVersionDelegate` | taille/version |
| `SimGetConnectedPlayersDelegate` | `int Invoke(ulong worldHandle, out IntPtr dst)` |
| `SimGetMapFrameSizeDelegate` | `int Invoke(ulong worldHandle, ref int size)` |
| `SimGetMapFrameDelegate` | `int Invoke(ulong worldHandle, out byte[] dst)` |
| `SimCrashOnCommandDelegate` | `int Invoke()` |

Champs statiques (offsets dans `Simulation`) :

- `PluginOptions` `0x8`, `PluginIdx` `0x10` ;
- `SimInit` `0x18`, `SimDestroy` `0x20` ;
- `SimSetLogCallBack` `0x28`, `SimSetLogFlags` `0x30` ;
- `SimCreateWorld` `0x38`, `SimDestroyWorld` `0x40` ;
- `SimStep` `0x48`, `SimProcessMsg` `0x50` ;
- `SimGetSimFrameBuffer` `0x58`, `SimMakeSimFrame` `0x60` ;
- `SimGetLabelsFrameBufferSize` `0x68`, `SimGetLabelsFrameBuffer` `0x70` ;
- `SimGetConnectedPlayersSizeAndVersion` `0x78`,
  `SimGetConnectedPlayers` `0x80` ;
- `SimGetMapFrameSize` `0x88`, `SimGetMapFrame` `0x90` ;
- `SimCrashOnCommand` `0x98`, puis les delegates de debug.

Constantes : `DllIdx = "?SimulationDllPathIdxStandAlone"`,
`InitialSimFrameComponentBuffersSize = 262144`,
`InitialAllocatedSimPlayersBufferSize = 65536`,
`CaughtUpFrameDeltaThreshold = 3`.

---

## 3. `Simulation.CreateGame` — la chaîne complète

Signature managée :

```csharp
public void CreateGame(GameData gameData, Action onGameCreated, bool recordFrames)
```

Adresse `0x183E67540`. Déroulé prouvé par désassemblage :

```
CreateGame(gameData, onGameCreated, recordFrames)
 1. valide gameData
 2. lit [gameData + 0x30] -> GameSceneSO.SceneAddress (AssetReference)
 3. construit AssetReference(string)              (0x18459D480)
 4. appelle MapManager.OnLoadMapStarted(assetRef)  ([MapManager + 0x50])
 5. appelle MapManager.Load(assetRef)              (inliné dans CreateGame)
 6. callback <CreateGame>b__0 :
      - Simulation.CreateSimulationWorld
      - SimInit / SimCreateWorld
      - SimGetMapFrameSize + SimGetMapFrame
      - StartSimThread
      - onGameCreated()
```

`MapManager.Load` n'a **aucun appelant direct** dans le dump : IL2CPP l'a
inliné dans `CreateGame`. Ne pas conclure qu'il est inutilisé.

### 3.1 `MapManager.Load` et `LoadCoroutine`

- `MapManager.Load` (`0x183DBC...`) démarre une coroutine si aucun chargement
  n'est en cours, sinon mémorise la demande (`_existingLoadRunning`).
- `MapManager.LoadCoroutine.MoveNext` (`0x183DBCF80`) :
  1. charge la scène Addressables en additif ;
  2. active la scène (`SceneManager.SetActiveScene`) ;
  3. `LightProbes.Tetrahedralize` ;
  4. attend `InitMap`.
- `MapManager.InitMap.MoveNext` (`0x183DBBFE0`) :
  1. `Map.Init(MapMeta)` (`0x183DB9540`) ;
  2. parcourt les `GetComponentsInChildren` de la scène ;
  3. poste `UIObjectRequestSignal<object>` pour demander le HUD ;
  4. expose `CurrentMap`.

Champs de `MapManager` : `OnLoadMapStarted` `0x50`,
`_loadedSceneRootGameObjects` `0x58`, `CurrentMap` `0x60`,
`_lastLoadedMapAsset` `0x68`, `_existingLoadRunning` `0x70`,
`_minimumLoadingScreenTime` `0x74`.

### 3.2 `Simulation.CreateSimulationWorld`

**Prouvé** (`Simulation.CreateGame` `0x3E67540` → `<CreateGame>b__0`
`0x3E69C70`) : la lambda convertit le `GameData` (`StaticGameData.FromProto`
`0x3E70980`), invoque les délégués `Sim*` puis `StartSimThread` (`0x3E60DD0`,
appel `0x183E6A9E9`), et arme `CheckForCatchUp` (`0x183E6A680`,
`IsCatchingUp` `+0x1B0`).

```
SimInit(enableProfiling)
SimCreateWorld(out mapFrameBuffer, bytes, ref worldHandle)
SimGetMapFrameSize(worldHandle, ref size)
SimGetMapFrame(worldHandle, out mapFrame)
StartSimThread(worldHandle, recordFrames)
```

`SimGetMapFrame` sert à transmettre la carte à l'IA (`AICreateWorld` prend
`in IntPtr mapFrame, uint mapFrameSize`). Ce n'est pas un chemin de rendu.

### 3.3 Thread de simulation

`StartSimThread` crée un thread qui boucle :

```
SimStep(worldHandle, dt, ref currentGameTime)
SimProcessMsg(...)      // commandes entrantes
SimGetSimFrameBuffer(...)
```

`GameServerIntegration.DefaultSimTickRate = 20` (50 ms par tick). La constante
`DefaultTimescale = 1` est aussi dans `GameServerIntegration`.

`Simulation.DestroySimulationWorld` (`0x183E64D00`) appelle
`Simulation.StopSimThread` (`0x183E61140`) puis détruit le monde natif.

---

## 4. Le protobuf `GameData`

`GameData` est le contrat complet d'une partie : il est construit côté client
avant `CreateGame`, puis envoyé/reçu par gRPC.

```
GameData
├─ GameConfig gameConfig        = 1
└─ repeated InputAction initialActions = 2
```

### 4.1 `GameConfig`

| Champ | N° | Type |
|---|---:|---|
| `Entities` | 1 | repeated `EntityConfig` |
| `Armies` | 2 | repeated `ArmyConfig` |
| `Global` | 3 | `GlobalConfig` |
| `Map` | 4 | `MapConfig` |
| `Modifiers` | 5 | repeated `ModifierConfig` |
| `LabelTable` | 6 | `LabelTable` |
| `AttackModifiers` | 7 | repeated `AttackModifierConfig` |
| `StatusEffects` | 8 | repeated `StatusEffectConfig` |
| `TargetPriorityFilters` | 9 | repeated `TargetPriorityFilterConfig` |
| `Abilities` | 10 | repeated `AbilityConfig` |
| `ServerPortNumber` | 31 | `int` |
| `VersionConfig` | 32 | version |
| `VersionBuild` | 33 | version |
| `DllProfile` | 34 | profil |
| `DevelopmentEnvironment` | 35 | env |
| `GameMode` | 36 | `GameMode` |
| `IsCustomGame` | 37 | `bool` |
| `RngSeedValue` | 38 | `ulong` |

### 4.2 `MapConfig`

| Champ | N° | Type |
|---|---:|---|
| `AssetRuntimeKey` | 1 | `string` |
| `DisplayName` | 2 | `string` |
| `CheckSum` | 3 | `uint` |
| `CellData` | 5 | `ByteString` |
| `Alliances` | 6 | repeated `Alliance` |

`MapMeta.BuildGameData(GameData, GameDataConverter)` remplit ce bloc à partir
de l'asset `MapMeta` de la scène. `MapMeta.ComputeCheckSum()` produit le
`CheckSum` ; `MapMeta.CellData` est la grille de pathfinding/FOW.

### 4.3 `EntityConfig`

| Champ | N° | Champ | N° |
|---|---:|---|---:|
| `EntityType` | 1 | `ResourceCost` | 16 |
| `UnitRadius` | 2 | `Prerequisite` | 17 |
| `SupplyCost` | 4 | `Charges` | 18 |
| `TurnSpeed` | 5 | `ValidPlacementRadius` | 20 |
| `VisionRange` | 6 | `DeckSlotFlags` | 21 |
| `Abilities` | 7 | `AimingTurnSpeed` | 22 |
| `Attributes` | 8 | `AimingReturnDelay` | 23 |
| `Labels` | 9 | `LeaderPriority` | 24 |
| `Upgrades` | 10 | `Selectable` | 25 |
| `Hardpoints` | 11 | `Targetable` | 26 |
| `OutOfCombatUpgrades` | 12 | `PlacementRandomRotation` | 27 |
| `FowPersistence` | 13 | `AttackConfig` | 28 |
| `PlacementRadius` | 14 | `CastType` | 29 |
| `OverrideActivationTime` | 15 | `PlacementNeedsVision` | 30 |
|  |  | `UseGridLockedPlacementRules` | 31 |

### 4.4 `StaticGameData`

`StaticGameData.FromProto(GameConfig)` construit :

- `_globalConfig` `0x10` ;
- `_entityConfigs` `0x18` (`Dictionary<IntKey<UnitType>, EntityConfig>`) ;
- `_attackModifierConfigs` `0x20` ;
- `_abilityConfigs` `0x28` ;
- `_targetPriorityFilters` `0x30` ;
- `ArmyCount` `0x38` ;
- `_armyAlliances` `0x40` (tableau `UInt32[]` par armée) ;
- `_allianceArmies` `0x48` (`List<List<UInt32>>`) ;
- `_armyModifiers` `0x50` ;
- `_simulation` `0x58` ;
- `GameConfigHash` `0x60`.

C'est la source de vérité côté client pour les unités, alliances et
modificateurs. Une unité absente de `_entityConfigs` n'existe pas pour la
simulation, même si son prefab existe.

---

## 5. Construction des données avant la partie

`RGameInitialState.Update` :

```
ProtocolUtil.BuildStaticGameConfig(
    GameDataConverter,
    GlobalConfigDefinition,
    MapMeta,
    MapConfig,
    GameMode)
  -> GameConfig
  -> StaticGameData.FromProto(GameConfig)
```

`GameDataConverter` est l'asset `MatchMaking Mode.asset` référencé par
`GameModeConfig_1v1.GameDataProvider` (GUID `0d0f0170f7b61074092a15e5e291a21d`).
Il porte les règles de conversion des `UnitDefinition` et des tables vers le
protobuf.

**Conséquence** : ajouter une unité ou une carte ne suffit pas à la voir en
partie. Il faut que l'asset soit pris en compte par le `GameDataConverter` du
`GameModeConfig` utilisé, puis que le `GameConfig` soit reconstruit.

---

## 6. `GameServerIntegration`

`GameServerIntegration : ServiceIntegration<GameClientConsumer,
GameServerConsumer, GameServiceClient>`.

| Champ | Offset | Rôle |
|---|---|---|
| `_currentConnectionInfo` | `0xC8` | connexion courante |
| `_mapLoadInProgress` | `0xD8` | chargement de carte en cours |
| `_currentSimTickRate` | `0xEC` | tick rate effectif |
| `_timescale` | `0xFC` | timescale |
| `_gameSimulation` | `0x140` | `Simulation` |
| `IsJoining` (interne) | `0x19C` | `1` = en cours de join, `3` = connecté |

`ProcessJoinedGame(Error, JoinedGame)` :

1. reçoit le `GameData` du serveur ;
2. crée la `Simulation` ;
3. appelle `CreateGame(gameData, onGameCreated, recordFrames)` ;
4. déclenche `SucceededToJoinGame`.

Le flux est un **gRPC bidirectionnel** : `GameClientConsumer` reçoit les
messages, `GameServerConsumer` envoie les commandes. `ProcessUpdate` avance la
connexion à chaque frame Unity.

**Piège** : le `GameData` reçu du serveur peut différer de celui construit
localement (équipes, deck, seed). Toujours journaliser le `GameData` reçu
avant de conclure qu'un échange d'équipes est un bug d'UI.

---

## 7. IA

`AIProgram.cs` est un binding statique :

```csharp
[PluginAttr("?aiprogramDllPathIdxStandAlone")]
public static class AIProgram
{
    [PluginFunctionAttr("AIInit")]          public static AIInitDelegate AIInit;
    [PluginFunctionAttr("AICreateWorld")]   public static AICreateWorldDelegate AICreateWorld;
    [PluginFunctionAttr("AIAddAIArmyId")]   public static AIAddAIArmyIdDelegate AIAddAIArmyId;
    [PluginFunctionAttr("AIStep")]          public static AIStepDelegate AIStep;
    [PluginFunctionAttr("GetAIInputAction")]public static GetAIInputActionDelegate GetAIInputAction;
    // ...
}
```

Signatures clés :

```csharp
int AICreateWorld(out byte[] buffer, uint bytes, ref ulong handle,
                  in IntPtr mapFrame, uint mapFrameSize);
int AIStep(ulong worldHandle, int gameTimeMS);
int GetAIInputAction(ulong worldHandle, uint armyId,
                     in IntPtr buffer, uint bufferSize);
```

`AIManager` :

- `_aiWorld` `0xC0` (handle `ulong`) ;
- `_lastUpdatedFrame` `0xC8` ;
- `AIWorld` propriété publique ;
- `InitForGame`, `PlayerSimulation_GameCreatedEvent`, `AIHostGame`,
  `AddLocalAI`, `AddSpyArmy`, `AIUpdateSimData`.

Séquence d'une IA locale :

```
AIInit()
AICreateWorld(out buffer, bytes, ref worldHandle, mapFrame, mapFrameSize)
AIAddAIArmyId(worldHandle, armyId)      // une par armée IA
  puis à chaque tick :
AIUpdateSimFrame(worldHandle, ...)
AIStep(worldHandle, gameTimeMS)
GetAIInputAction(worldHandle, armyId, buffer, bufferSize)
  -> commandes injectées dans SimProcessMsg
```

**Prouvé** : `aiprogram.dll` a déjà provoqué un crash au didacticiel 2 à
`+0xE383`, dans `GetAIInputAction`. Voir
[`../../serveur/frontemu/README_FR.md`](../../serveur/frontemu/README_FR.md).
Ne pas réactiver l'IA DLL sans isolation (try/catch natif impossible : tester
dans un processus séparé ou avec un mode « IA désactivée »).

---

## 8. Ce qu'il faut pour rejouer une partie dans Unity 6

Minimum viable, sans serveur :

1. construire un `GameData` valide (protobuf) à partir de
   `GlobalConfigDefinition` + `MapMeta` + `GameModeConfig` ;
2. charger la scène de carte Addressables (ou la scène exportée) ;
3. appeler `SimInit` puis `SimCreateWorld` ;
4. appeler `SimGetMapFrameSize`/`SimGetMapFrame` ;
5. lancer une boucle `SimStep` à 20 Hz ;
6. lire `SimGetSimFrameBuffer` pour l'affichage ;
7. appeler `SimDestroyWorld` + `SimDestroy` à la sortie.

Sans `GameData` valide, `SimCreateWorld` échoue ou crée un monde vide. Le
`GameData` n'est pas optionnel : c'est le contrat d'initialisation.

Suite : [03_scenes_et_cartes.md](03_scenes_et_cartes.md).

**Pour approfondir** : l'IA de combat (`aiprogram.dll`), le pathfinding et les
collisions sont documentés dans
[`../IA_Navigation_Collisions/README.md`](../IA_Navigation_Collisions/README.md).
