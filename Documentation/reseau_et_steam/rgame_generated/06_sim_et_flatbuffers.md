# 06 — Simulation et FlatBuffers

**Rôle** : documenter les types qui ne sont **pas** du protobuf : énumérations
et structures du runtime `Sim`, tables FlatBuffers de `Uncapped.Flatbuffers`,
et le tampon de debug de simulation. Ces types ne transitent pas par les
enveloppes gRPC ; ils servent à lire et écrire la mémoire de simulation, les
replays et les diagnostics.

**Preuves** : `RGame.Generated/Sim` (10 fichiers), `Uncapped.Flatbuffers`
(89 fichiers), `Uncapped.Flatbuffers.Debug` (10 fichiers),
`RGame.Collections/Uncapped/FlatBufferByteBuffer.cs`,
`RGame/Uncapped/SimDebugInfoBuffer.cs`, `RGame/Uncapped/SimPlayersBuffer.cs`,
`RGame/Uncapped/SimPlayer.cs`, `RGame/Uncapped/Simulation.cs`.

**Annexe exhaustive** :
[`annexes/Sim_et_Flatbuffers.md`](annexes/Sim_et_Flatbuffers.md).

---

## 1. Périmètre et chiffres

| Ensemble | Fichiers | Tables | Énumérations | Structures |
|---|---:|---:|---:|---:|
| `Sim` | 10 | — | 6 | 3 `struct` + 1 classe |
| `Uncapped.Flatbuffers` | 89 | 72 | 17 | — |
| `Uncapped.Flatbuffers.Debug` | 10 | 9 | 1 | — |

Ces types sont générés par FlatBuffers, pas par `protoc`. Ils n'ont donc :

- ni `IMessage<T>`, ni `MessageParser<T>` ;
- ni `FileDescriptor`, ni `*Reflection` ;
- ni numéro de champ protobuf : l'ordre est celui du schéma `.fbs` d'origine,
  et l'accès se fait par offset dans un `ByteBuffer`.

Le code C# généré ne contient pas les `.fbs`. Les noms de membres et leurs
types sont prouvés ; l'ordre exact des champs dans le buffer ne l'est pas.

## 2. Namespace `Sim`

### 2.1 Structures

| Type | Nature | Membres |
|---|---|---|
| `SimBuffer` | `struct` | `Data` (`IntPtr`), `DataSize` (`uint`) |
| `SimCellDataHeader` | `struct` | `NumVertsX` (`int`), `NumVertsZ` (`int`), `CellSize` (`long`) |
| `SimSystemIdentificationAttribute` | `struct` | `Name` (`string`) |
| `SimMapData` | classe | `Cells` (`SimBuffer`) |

`SimBuffer` est une vue non gérée : un pointeur et une taille. Ce n'est pas
un tableau managé et ce n'est pas sérialisable tel quel.

`SimCellDataHeader` décrit une grille de carte : nombre de sommets en X et Z,
taille de cellule en unités de simulation. `CellSize` est un `long`, pas un
flottant.

`SimMapData.Cells` pointe vers les cellules ; le format de chaque cellule est
donné par `SimMapCellFlag` (bitmask).

### 2.2 Énumérations

| Énumération | Valeurs | Notes |
|---|---|---|
| `DeckSlotFlags` | 0, 1, 2, 4, 8, 16, 32, 64, 128, 256 | **bitmask**, pas une suite |
| `SimLogFlag` | 0 `None`, 1 `ToFile`, 2 `ToConsole` | bitmask de destination |
| `SimLogType` | 0 `Info`, 1 `Debug`, 2 `Warning`, 3 `Error`, 4 `FatalError` | |
| `SimMapCellFlag` | 0 `None`, 1 `Pathable` | bitmask |
| `TechBuilding` | 0 `None`, 1 `Foundry`, 2 `Starforge`, 3 `Count` | `Count` = 3, pas une valeur de bâtiment |
| `TechTier` | 0 `None`, 1 `ResearchedBasic`, 2 `ResearchedAdvanced`, **2** `MaxResearchLevel` | **doublon 2** |

`DeckSlotFlags` :

| Nombre | Valeur |
|---:|---|
| 0 | `DeckSlotNone` |
| 1 | `DeckSlotCore` |
| 2 | `DeckSlotAdvancedCore` |
| 4 | `DeckSlotFoundry` |
| 8 | `DeckSlotAdvancedFoundry` |
| 16 | `DeckSlotStarforge` |
| 32 | `DeckSlotAdvancedStarforge` |
| 64 | `DeckSlotWild` |
| 128 | `DeckSlotWildAnyFoundry` |
| 256 | `DeckSlotWildAnyStarforge` |

Ces valeurs sont des **drapeaux de slot de deck** : elles se combinent. Un
deck valide est une union de slots, pas une valeur unique.

`TechTier.MaxResearchLevel = 2` est un alias de
`TechTier.ResearchedAdvanced = 2`. Un `switch` C# sur cette énumération doit
traiter les deux cas ensemble ; un `Dictionary` indexé par valeur écrase
l'un des deux.

## 3. Mécanique des buffers FlatBuffers

### 3.1 `FlatBufferByteBuffer`

Classe de base de tous les tampons :

| Membre | Type | Rôle |
|---|---|---|
| `ByteBuffer` | `NativeArray<byte>` | mémoire brute |
| `Capacity` | `int` | taille allouée |
| `UtilizedSize` | `int` | taille réellement écrite |
| `_byteAllocator` | `NativeByteArrayAllocator` | allocation non gérée |

Méthodes : `CopyFrom(NativeSlice<byte>)`, `GetUnsafeByteBuffer()`,
`GetUnsafeByteBuffer(int size)`, `EnsureSize(int)`, `Dispose()`.

Le tampon est **réutilisé** : `EnsureSize` agrandit, `UtilizedSize` borne la
lecture. Ne pas lire `Capacity` octets : lire `UtilizedSize`.

### 3.2 `SimPlayersBuffer`

Sous-classe de `FlatBufferByteBuffer`, elle expose :

| Membre | Type |
|---|---|
| `PlayerCount` | `int` |
| `Players` | `List<SimPlayer>` |
| `Version` | `int` |

Méthodes : `GetSimPlayerByArmyId(uint)`,
`GetSimPlayerByPlayerHandle(PlayerGameHandle)`, `Reset()`,
`Update(Action<SimPlayer>)`.

`SimPlayer` n'est pas une table : c'est une classe de runtime avec
`Handle` (`SimPlayerHandle`), `ArmyID`, `AllianceID`, `Deck` (`SimDeck`),
`Cosmetics`, `Portrait`, `Banner`, `Rating`, `League`. Elle est alimentée par
`Init(JoinedPlayer, CadenceManager, StaticGameData, ClientGlobalConfigDefinition, ServiceManager)`.

Autrement dit, le buffer FlatBuffers `SimPlayers` ne contient que la version
et les longueurs ; l'état utile est reconstruit dans des objets `SimPlayer`.

## 4. Tables FlatBuffers

### 4.1 Familles

| Famille | Tables représentatives | Rôle |
|---|---|---|
| Frame et état | `SimFrame`, `GameState`, `SimStats`, `SimPlayers` | état d'une frame |
| Entités | `EntityHealthBuffer`, `EntityVec3Buffer`, `EntityVec4Buffer`, `EntityIntBuffer`, `EntityCommands`, `EntityCapacityBuffer` | colonnes par entité |
| Combat | `AttackCycleInfo`, `AttackCycleInfoBuffer`, `HitByBuffer`, `EntityStatusEffectsBuffer` | cycles et impacts |
| Économie | `ArmyResources`, `ArmyResourcesBuffer`, `ResourceBuildingData`, `ResourceBuildingDataBuffer` | ressources |
| Carte | `MapFrame`, `MapGridData`, `RegularGridData`, `ConvexCornerData`, `Rect`, `Vec2`, `Vec3`, `Vec4` | géométrie |
| IA | `AIFuzzyInfo`, `Fuzzy`, `FuzzyRule`, `FuzzySet`, `FuzzySetId`, `CrispWeight`, `CrispWeightValue` | logique floue |
| Stats | `SimStats`, `UnitTrack`, `TechTrack`, `ResourceTrack`, `AbilityUseTrack`, `ExpansionTimeStamp` | compteurs de partie |
| Debug | `SimDebugInfoFrame`, `SystemChecksums`, `DebugResources`, `SimDebugData`, `DrawCommand`, `DrawCommandList` | diagnostic |

### 4.2 `SimFrame`

`SimFrame` est la table centrale d'une frame de simulation. Elle contient :

| Membre | Type |
|---|---|
| `Frame` | `int` |
| `GameState` | `GameState` |
| `SimStats` | `SimStats` |
| `LocalAlliance` | `uint` |
| `Activation` | `ActivationDataBuffer` |
| `Hq` | `EntityHQDataBuffer` |
| `Positions` | `EntityVec3Buffer` |
| `Rotations` | `EntityVec4Buffer` |
| `AimingRotations` | `EntityVec4Buffer` |
| `Velocities` | `EntityVec3Buffer` |
| `Health` | `EntityHealthBuffer` |
| `Capacities` | `EntityCapacityBuffer` |
| `Charges` | `EntityAbilityChargesBuffer` |
| `StatusEffects` | `EntityStatusEffectsBuffer` |
| `TechInfos` | `EntityTechInfoBuffer` |
| `ArmyResources` | `ArmyResourcesBuffer` |
| `ArmyIds` | `EntityIntBuffer` |
| `Labels` | `EntityIntBuffer` |
| `PresentationLabels` | `EntityIntBuffer` |
| `Types` | `EntityIntBuffer` |
| `States` | `EntityIntBuffer` |
| `Targets` | `EntityIntBuffer` |
| `Commands` | `EntityCommands` |
| `AttackCycles` | `AttackCycleInfoBuffer` |
| `HitEvents` | `HitByBuffer` |
| `Insufficiencies` | `InsufficienciesBuffer` |
| `SetupTimes` | `SetupTimeBuffer` |
| `SelfDestructAuthorizations` | `SelfDestructAuthorizationBuffer` |
| `SpatialClusters` | `EntityIntBuffer` |
| `BalanceOfPower` | `BalanceOfPower` |
| `ResouceBuildings` | `ResourceBuildingDataBuffer` |

Le membre s'écrit `ResouceBuildings` (faute de frappe dans le code généré),
pas `ResourceBuildings`. `ByteBufferPosition` est présent dans toutes les
tables : c'est l'offset de la table dans le buffer, pas une donnée de jeu.

### 4.3 `GameState`

| Membre | Type |
|---|---|
| `GameComplete` | `bool` |
| `GameOverChecksum` | `ulong` |
| `GameOverFrame` | `int` |
| `WinningAlliance` | `uint` |
| `ArmyConcededFlag` | `uint` |

C'est l'état autoritaire de fin de partie côté simulation. Il ne doit pas être
confondu avec `EndOfGameRequest` (protobuf) : le premier est local, le second
est envoyé au serveur.

### 4.4 `SimStats`

`SimStats` ne contient que des **longueurs** (`*Length`) et un
`ByteBufferPosition`. Les séries réelles (`Resources`, `Kills`, `Losses`,
`Built`, `Tech`, `ArmySupply`, `MaxArmySupply`, `AbilityUse`, `TechTimestamps`,
`ExpansionTimestamps`, `DestroyedExpansionTimestamps`, `ResourcesSpent`,
`TotalArmyActions`, `EffectiveArmyActions`) sont des vecteurs stockés à la
suite. Un décodeur doit utiliser la longueur, pas la capacité.

### 4.5 `MapFrame`

`MapFrame` : `Rect`, `GridData` (`MapGridData`), `ConvexCornerData`
(`ConvexCornerData`), `MinObstacleWidth`, `MinObstacleWidthInv`,
`MapBoundaryEdgesLength`. La carte est une grille irrégulière
(`RegularGridData`) avec des coins convexes et des arêtes de frontière.

`MapGridData` et `RegularGridData` ne portent que des dimensions et des
offsets ; les cellules sont dans `SimMapData.Cells` (vue non gérée).

### 4.6 IA et logique floue

`Fuzzy` contient les longueurs des règles et des ensembles :
`FuzzesetsLength`, `HqRulesLength`, `UnitRulesLength`, `UnitAbilityRulesLength`,
`TacticalGroupRulesLength`, `CrispWeightsLength`, `AiunitdataFloatsLength`,
`AiunitdataTagsLength`, `AllowedBuildUnitTypeLength`.

`FuzzyRule` : `Input` (`uint`), `Operator` (`OperatorMode`), `FuzzySetId`,
`A`, `B`, `C`, `D` (`float`). `FuzzySet` : `FuzzySetId`, `A`–`D`.
`CrispWeightValue` porte le poids de sortie.

`AIFuzzyInfo` est le tampon de debug de l'IA : longueurs des commandes
(`AiIssuedCommendsLength`), des points de déplacement, du QG, des groupes
tactiques, des groupes d'unités et de leurs aptitudes
(`UnitGroupsAbilityLength`), pour une armée donnée (`Armyid`).

`AIUnitDataFloatType` : `AirPower = 0`, `AntiAirPower = 1`,
`GroundPower = 2`, `SupplyOverrideForBuilding = 3`.
`AIUnitDataTagType` : `AntiAirOnly = 0` (une seule valeur).

### 4.7 Énumérations FlatBuffers

17 énumérations dans `Uncapped.Flatbuffers` :

| Énumération | Valeurs |
|---|---|
| `AIUnitDataFloatType` | 0–3 |
| `AIUnitDataTagType` | 0 |
| `Arithmetic` | opérations arithmétiques |
| `AttackCycleState` | état d'un cycle d'attaque |
| `CellShape` | forme de cellule |
| `CrispWeight` | type de poids |
| `FuzzySetId` | identifiants d'ensembles flous |
| `HQDecisionOutputs` | sorties de décision du QG |
| `HQFuzzyInput` | entrées floues du QG |
| `OperatorMode` | opérateur flou |
| `TacticalGroupInput` | entrées de groupe tactique |
| `TacticalGroupOutput` | sorties de groupe tactique |
| `TechBuilding` | bâtiment technique |
| `TechTier` | palier technique |
| `UnitGroupAbilityOutput` | sortie d'aptitude de groupe |
| `UnitGroupInput` | entrée de groupe |
| `UnitMutuallyExclusiveOutput` | sortie mutuellement exclusive |

`Uncapped.Flatbuffers.Debug` ajoute `ShapeType` (type de forme de dessin).

Les valeurs exactes sont dans l'annexe. Comme pour protobuf, les libellés C#
peuvent différer des noms `.fbs` ; se fier aux nombres.

## 5. Debug de simulation

### 5.1 `SimDebugInfoBuffer`

`SimDebugInfoBuffer` étend `FlatBufferByteBuffer` et expose :

| Membre | Type | Rôle |
|---|---|---|
| `Inited` | `bool` | tampon initialisé |
| `SampledFrame` | `int` | frame échantillonnée |
| `DebugResources` | `DebugResourcesBuffer?` | ressources de debug |
| `SimDebugData` | `SimDebugData?` | données de debug |
| `SystemChecksums` | `Span<ulong>` | checksums par système |

`Update(int frame)` échantillonne la frame. `SystemChecksums` est un
`Span<ulong>` : c'est une vue, pas une copie.

`SimDebugInfoFrame` (table) : `DebugResources`, `SimDebugData`,
`SystemChecksum` (`SystemChecksums`). `SystemChecksums` ne contient qu'une
longueur (`ChecksumsLength`) et un offset.

`DebugResources` : `PrimaryGathered`, `PrimaryLost`, `SecondaryGathered`,
`SecondaryLost`, tous `int`.

### 5.2 Checksums : deux mécanismes distincts

| Mécanisme | Type | Transport |
|---|---|---|
| `PlayerInput.debug_system_checksums` | repeated `uint64` (protobuf) | client → serveur, dans le flux jeu |
| `InputActions.debug_system_checksum_mismatches` | repeated `bool` (protobuf) | serveur → client, dans la trame |
| `SimDebugInfoBuffer.SystemChecksums` | `Span<ulong>` (FlatBuffers) | **local**, jamais envoyé |

Le serveur ne reçoit donc que les checksums de `PlayerInput`. Il ne peut pas
lire le `SimDebugInfoBuffer` du client : ce tampon est un outil de diagnostic
local (overlay, replay, logs).

### 5.3 Tables de debug

9 tables : `Color`, `DebugResources`, `DebugResourcesBuffer`, `DrawCommand`,
`DrawCommandList`, `DrawingStateObject`, `SimDebugData`, `SimDebugInfoFrame`,
`SystemChecksums`. `ShapeType` est l'unique énumération de ce dossier.

`DrawCommandList` et `DrawCommand` décrivent des primitives de dessin
(lignes, formes, couleurs) pour l'overlay de debug. Ce ne sont pas des ordres
envoyés au serveur.

## 6. Rapport au réseau

**Aucune table FlatBuffers n'est sérialisée dans un message protobuf.** Les
enveloppes gRPC ne contiennent que des `bytes` opaques pour :

- `JoinedGame.game_data_encoded` : **gzip de `GamePb.GameData`**, pas du
  FlatBuffers ;
- `InputActionsEncoded.input_actions` : **protobuf brut `GamePb.InputActions`**,
  pas du FlatBuffers ;
- `MapConfig.cell_data` : `SimCellDataHeader` + cellules ; le format binaire est
  décodé dans [`../../IA_Navigation_Collisions/04_pathfinding.md`](../../IA_Navigation_Collisions/04_pathfinding.md)
  §2 (ici, seul le transport protobuf est décrit).

Les buffers FlatBuffers restent dans le processus de simulation : ils
alimentent le rendu, l'IA, les stats et le debug. Un serveur qui rejoue une
partie n'a pas besoin de les décoder ; il rejoue les `InputAction` protobuf.

**Conséquence** : ne pas chercher un `SimFrame` dans une capture gRPC. Il n'y
en a pas. Les seules données de simulation qui sortent sont les actions, les
checksums et les statistiques agrégées (`GameStatTracker`,
`GameAnalyticsStatTracker`, `ClientStatTracker`).

## 7. Pièges

| Piège | Symptôme | Correctif |
|---|---|---|
| lire `Capacity` au lieu de `UtilizedSize` | octets parasites en fin de buffer | borner à `UtilizedSize` |
| traiter `DeckSlotFlags` comme une valeur | deck invalide | combiner les bits |
| `switch` sur `TechTier` avec deux `case 2` | erreur de compilation ou cas mort | fusionner les deux cas |
| confondre `GameState.GameOverChecksum` et `PlayerInput.debug_system_checksums` | checksums incomparables | ce sont deux mécanismes distincts |
| chercher un `FileDescriptor` pour `SimFrame` | aucun résultat | FlatBuffers n'en a pas |
| supposer `SimFrame.ResouceBuildings` bien orthographié | erreur de compilation | respecter la faute du code généré |
| décoder `SimStats` sans les longueurs | lecture hors buffer | utiliser `*Length` |
| croire que `SimDebugInfoBuffer` est envoyé | aucune trace réseau | c'est local |

## 8. Règles d'implémentation

1. **Ne pas mélanger protobuf et FlatBuffers** : les deux ont leurs propres
   parseurs et leurs propres buffers.
2. **Lire `UtilizedSize`**, jamais `Capacity`.
3. **Les longueurs `*Length` sont autoritaires** pour les vecteurs de tables.
4. **`ByteBufferPosition` est un offset**, pas une donnée de jeu.
5. **Les énumérations `Sim` sont des bitmasks** quand leurs valeurs sont des
   puissances de deux (`DeckSlotFlags`, `SimLogFlag`, `SimMapCellFlag`).
6. **Les checksums FlatBuffers restent locaux** ; seuls ceux de `PlayerInput`
   sont réseau.
7. **Ne pas déduire le schéma `.fbs`** de l'ordre des membres C# : l'ordre
   d'une table FlatBuffers est défini par le schéma, pas par la classe.
8. **Les noms de membres sont prouvés, pas les identifiants de champ** : il
   n'y a pas d'identifiant numérique dans une table FlatBuffers.

## 9. Limites

- Les fichiers `.fbs` ne sont pas livrés : l'ordre des champs et les valeurs
  par défaut ne sont pas prouvés.
- Les 72 tables et 9 tables de debug ne sont pas décrites champ par champ ici ;
  l'annexe donne les membres et leurs types.
- Le code généré ne décrit pas le format binaire de `MapConfig.cell_data` ni de
  `SimMapData.Cells` ; il est décodé dans
  [`../../IA_Navigation_Collisions/04_pathfinding.md`](../../IA_Navigation_Collisions/04_pathfinding.md)
  §2 (header, cellules, `CellShape`).
- Les checksums ne sont pas comparés par FrontEmu ; leur sémantique exacte
  (par système, par frame) est une **limite (native)** — non prouvée par
  l'exécution.
- Les valeurs des 17 énumérations FlatBuffers sont dans l'annexe, mais leurs
  combinaisons et leurs plages valides ne sont pas prouvées.
