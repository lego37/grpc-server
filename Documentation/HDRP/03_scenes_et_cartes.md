# 03 — Scènes et cartes

**Rôle** : décrire les scènes retail, le rôle de chaque racine, les marqueurs de
spawn, la chaîne `GameSceneSO → GameModeConfig → MapMeta → GameData.MapConfig`,
et donner une recette complète pour fabriquer une nouvelle carte.

**Preuves** : scènes YAML de
`ripped_2026_2_0_0\ExportedProject\Assets` (`RGame1v1.unity`, `RGame2v2.unity`,
`RGameInit.unity`, `RGameManagers.unity`, `RGameMenuScene.unity`,
`RGameTemplate.unity`) ; `RGame1v1_MetaData.asset`, `RGame2v2_MetaData.asset`,
`GameSceneSO.asset`, `GameModeConfig_1v1.asset` ; `DiffableCs\Map.cs`,
`MapManager.cs`, `MapMeta.cs`, `MapBaseFund.cs`, `MapMarkerList.cs`.

---

## 1. Inventaire des scènes

| Scène | GameObjects | Racines | Type | Rôle |
|---|---:|---:|---|---|
| `RGameInit.unity` | 42 | 7 | Initialisation | boot, tables, intro |
| `RGameManagers.unity` | 30 | 3 | PersistentManagers | managers, caméras, audio, input |
| `RGameMenuScene.unity` | 82 | 1 (`Hangar Scene`) | Menu | hangar 3D du menu |
| `RGame1v1.unity` | 1 825 | 21 | Map | carte 1v1 |
| `RGame2v2.unity` | 2 243 | 15 | Map | carte 2v2 |
| `RGamePlane.unity` | — | — | Map | carte de test plate |
| `RGamePlaneLarge.unity` | — | — | Map | carte de test plate grande |
| `RGameTemplate.unity` | 1 674 | — | Map | modèle de carte |
| `RGameFTUE.unity` | — | — | Map | didacticiel |
| `RGameTutorial.unity` | — | — | Map | didacticiel |
| `SmokeTestScene_1.unity` | — | — | Map | test |

`GameSceneType` (source `GameSceneSO.cs`) : `Map=0`, `Menu=1`,
`Initialisation=2`, `PersistentManagers=3`.

**Piège prouvé** : dans l'export, `NewMenu.asset` et
`PersistentManagers.asset` ont `_sceneType: 0` alors que ce sont
respectivement un menu et des managers. Le champ sérialisé est faux ; se fier
au nom, au script et à `GameSceneType` source, pas à la valeur YAML.

---

## 2. `RGame1v1` — anatomie

### 2.1 Racines (21)

```
MapFoundation              MeshCollider (type 65) + Transform
StaticLightingSky
Env_Models                 décor, props, terrain
Overlay Fog Preview
Match Timeline Animation
VisualScripting SceneVariables
GameTimelineDirector       PlayableDirector + InGameTimelineController
Env_VFX
Spawns                     MapBaseFund : HQ + expansions
Skybox
Env_Events
Env_SFX
MapMarker                  MapMarkerList
Env_Lighting
Volumetric Fog of War
StartingEntities           vide (rempli par MapMeta / simulation)
Env1v1_Navmesh
Navmesh_Visual
1v1_Colliders
Quality Controller 1v1
RMapShared                 Map + volumes + audio + lighting rig
```

### 2.2 `MapFoundation`

Un seul `MeshCollider` sur un Transform. C'est la surface de clic et de
pathfinding de la carte. `MapMeta.MapWidth` / `MapHeight` sont dérivées de ce
collider (`MapMeta.cs`, getters de 313 octets).

### 2.3 `Spawns` et `MapBaseFund`

Chaque marqueur porte `MapBaseFund` (script `fileID 1722744935`) avec trois
champs sérialisés :

| Champ | Type | Sens |
|---|---|---|
| `_armyPosition` | `ArmySetupId` | `Army0=0`, `Army1=1`, `Army2=2`, `Army3=3`, `InvalidArmy=31` |
| `_isHQ` | `bool` | `1` = base principale |
| `_expansionOrder` | `ExpansionSetupOrder` | `First=0` … `Eighth=7` |

Marqueurs de `RGame1v1` (prouvés) :

| Objet | Armée | HQ | Ordre | Position locale |
|---|---|---:|---:|---|
| `HQ_MapPlacement_1v1` | 0 | 1 | 0 | `(103.78, 0, 80.85)` |
| `HQ_MapPlacement_1v1 (1)` | 1 | 1 | 0 | `(-103.78, 0, -80.85)` |
| `Expansion_MapPlacement_0_1` | 0 | 0 | 0 | `(108.58, 0, 30.64)` |
| `Expansion_MapPlacement_0_2` | 0 | 0 | 1 | `(45.93, 0, 15.20)` |
| `Expansion_MapPlacement_0_3` | 0 | 0 | 2 | `(71.03, 0, -85.63)` |
| `Expansion_MapPlacement_0_4` | 0 | 0 | 3 | `(-12.73, 0, -78.97)` |
| `Expansion_MapPlacement_1_1` | 1 | 0 | 0 | `(-108.58, 0, -30.64)` |
| `Expansion_MapPlacement_1_2` | 1 | 0 | 1 | `(-45.93, 0, -15.20)` |
| `Expansion_MapPlacement_1_3` | 1 | 0 | 2 | `(-71.03, 0, 85.63)` |
| `Expansion_MapPlacement_1_4` | 1 | 0 | 3 | `(12.73, 0, 78.97)` |

Chaque marqueur est parent de quatre `Ore_*` (gisements) et d'un
`Resource_Small`. Les coordonnées sont **symétriques par rotation de 180°**
entre l'armée 0 et l'armée 1.

`StartingEntities` est vide : les unités de départ ne sont pas dans la scène,
elles viennent de `MapMeta.InitialState`.

### 2.4 `MapMarker`

`MapMarkerList` (script `-1897237161`) expose `public List<Marker> Markers`.

Les 23 marqueurs de `RGame1v1` sont des GameObjects à **Transform seul** :

```
Team_0_HQ, Team_1_HQ
Team_0_HQ_core, Team_1_HQ_core
Team_0_Choke, Team_1_Choke
Team_0_Choke_Engagement, Team_0_Choke_AttackTarget
Team_0_Expansion_1, Team_0_Expansion_2, Team_1_Expansion_1, Team_1_Expansion_2
Team_0_Expansion_2_Forward, Team_1_Expansion_2_Forward
Team_0_Expansion_2_CameraTarget, Team_0_Expansion1_1_CameraTarget
Team_1_HQ_Forward
Team_0_FTUE_Attack_2, Team_0_FTUE_Attack_2_AttackTarget
Team_0_FTUE_Attack_3 Air Unit, Team_0_FTUE_Attack_3 Air Unit_AttackTarget
Team_0_FTUE_Attack_Expansion, Team_0_FTUE_Attack_Expansion_AttackTarget
Team_0_FTUE2_Enemy_Spawn
```

**Limite** : les consommateurs de ces marqueurs (IA, objectifs, caméra,
didacticiel) ne sont pas prouvés dans le code managé ; leur lecture dépend du
contenu natif/scénario. Ils ne sont pas nécessaires à une partie « sandbox »,
mais leur absence peut casser les profils d'IA et les scripts Ftue.

### 2.5 `RMapShared`

Porte le composant `Map` (script `-140518680`) :

| Champ | Valeur dans `RGame1v1` |
|---|---|
| `MetaDataAsset` | vide dans la scène (référence Addressables) |
| `_lightingRigPrefab` | `0f8ea96f2705ac94f95e4192dd518d3d` |
| `AmbientSFXCollection` | `fileID 1220` |
| `PostProcessingVolume` | `fileID 4984` |
| `FogOfWarVolume` | `fileID 5233` |
| `FtueFocusPosition` | `fileID 2365` |

`Map.cs` ajoute : `AllianceArmies` `0x58`, `_mapWidth` `0x48`,
`_mapDepth` `0x4C`, `_perspectiveByAlliance` `0x50`, `TechBuildings`, et les
propriétés `LightingRig`, `ReplayDistortionVolume`.

Sous `RMapShared` : `EditorColdStart` avec `OverrideSettings`.

### 2.6 Autres racines utiles

- `GameTimelineDirector` : `PlayableDirector` + `InGameTimelineController`
  (`_inGamePlayableDirector`). C'est le directeur de la timeline de partie.
- `Quality Controller 1v1` : qualité graphique par carte.
- `Env1v1_Navmesh` + `Navmesh_Visual` : navmesh de la carte.
- `1v1_Colliders` : colliders décoratifs.
- `Volumetric Fog of War` : volume de brouillard.

---

## 3. `RGame2v2` — différences

15 racines, 2 243 GameObjects :

```
MapFoundation
Quality Controller 2v2
StaticLightingSky
EnvMars2v2_Lighting
MapMarker
EnvMars2v2_Spawns
EnvMars2v2_SFX
Overlay Fog Preview
EnvMars2v2_Proxies
Navmesh_Visual
EnvMars2v2_Environment
EnvMars2v2_Tech
FogOfWar_2v2
RMapShared
EnvMars2v2_Dynamics
```

Quatre armées (`Army0..3`), deux alliances. `RGame2v2_MetaData` contient quatre
`InitialUnits` HQ (type `3`) aux positions des quatre bases, puis les
expansions dormantes (type `19`).

**Prouvé** : les positions 2v2 ne sont pas une simple rotation des positions
1v1 ; chaque carte a ses propres coordonnées dans son `MapMeta`.

---

## 4. Données de carte

### 4.1 `MapMeta` (ScriptableObject)

Champs (offsets `MapMeta.cs`) :

| Champ | Offset | Exemple `RGame1v1` |
|---|---|---|
| `GameMode` | `0x18` | `1` (1v1) |
| `FOWMinCellsPerMeter` | `0x1C` | `4` |
| `FOWMaxSize` | `0x20` | `256` |
| `FOWPadding` | `0x24` | `2` |
| `MinimapBGImage` | `0x28` | texture |
| `MinimapImage` | `0x30` | texture |
| `MinimapFogMask` | `0x38` | texture |
| `MinimapHoverOverlay` | `0x40` | texture |
| `CellSize` | `0x48` | `0.5` |
| `PathfindTexture` | `0x50` | texture |
| `EdgeAirSpace` | `0x58` | `(5.5, 28)` |
| `_mapDataFileName` | `0x60` | `RGame1v1.unity` |
| `InitialState` | `0x68` | `InitialSceneSetup` |
| `_cellData` | `0x70` | `byte[]` |
| `ArmiesSetup` | `0x78` | 2 entrées pour 1v1 |
| `_flippedPerspectiveAlliances` | `0x80` | `[1]` |

`InitialState.InitialUnits` : chaque entrée porte
`EntityUnitType._id`, `ArmyId`, `Location`, `Rotation`, `UnitSetupData` (RIDs
vers des `WorkerLocationMeta`, `SpawnLocations`).

Exemple 1v1 : `_id: 3` = HQ, `_id: 19` = expansion dormante.

`ArmiesSetup` (1v1) :

```
ArmyId 0, AllianceId 0, FlippedArmyPosition 1
ArmyId 1, AllianceId 1, FlippedArmyPosition 0
```

`_flippedPerspectiveAlliances: 01000000` : tableau contenant `1`. La caméra et
l'UI sont retournées pour l'alliance 1.

`MapMeta.BuildGameData(GameData, GameDataConverter)` remplit `GameConfig.Map` :
`AssetRuntimeKey`, `DisplayName`, `CheckSum`, `CellData`, `Alliances`.

### 4.2 `GameSceneSO`

| Champ | Offset | Rôle |
|---|---|---|
| `_sceneType` | `0x28` | `Map/Menu/Initialisation/PersistentManagers` |
| `SceneAddress` | `0x30` | `AssetReference` vers la scène |
| `MetaData` | `0x38` | `AssetReference` vers le `MapMeta` |
| `InGameUITimeline` | `0x40` | `AssetReferenceT<TimelineAsset>` |

`RGame1v1.asset` :

```
_sceneType: 0
SceneAddress.m_AssetGUID: e5faefada0b4fb94dac8a23c675ab696
MetaData.m_AssetGUID:     4bbdd9969bbb71b43977164bdf88a140
InGameUITimeline.m_AssetGUID: 0b1847b94b992394fb6313991576a1a0
```

### 4.3 `GameModeConfig`

| Champ | Offset |
|---|---|
| `GameMode` | `0x18` |
| `GameDataProvider` | `0x20` |
| `PrimaryGameScene` | `0x28` |
| `AlternateScenes` | `0x30` |

`GameModeConfig_1v1.asset` :

```
GameMode: 1
GameDataProvider: 0d0f0170f7b61074092a15e5e291a21d  (MatchMaking Mode.asset)
PrimaryGameScene: dd7cc8f993e4b2d4a98d59ea4f4de1d7  (RGame1v1.asset)
AlternateScenes: 6 entrées (RGame1v1_A/B/C/D, Evening, Night)
```

La sélection de la carte se fait donc par `GameModeConfig`, pas par un nom de
scène codé en dur.

---

## 5. Recette : nouvelle carte

### Étape 1 — Scène

1. Dupliquer `RGame1v1.unity` (ou `RGameTemplate.unity` pour partir plus léger).
2. Renommer la scène, par exemple `RGameMyMap.unity`.
3. Conserver au minimum :
   - `MapFoundation` avec un `MeshCollider` couvrant la zone jouable ;
   - `Spawns` avec les `MapBaseFund` (HQ + expansions) ;
   - `MapMarker` avec `MapMarkerList` ;
   - `RMapShared` avec le composant `Map` ;
   - `StaticLightingSky`, `Env_Lighting`, `Skybox` ;
   - `Env1v1_Navmesh` ou un navmesh recuit ;
   - `Quality Controller` ;
   - `GameTimelineDirector` si la carte utilise une timeline.
4. Placer les marqueurs aux coordonnées de la nouvelle carte. Pour chaque
   armée : un HQ (`_isHQ=1`, `_expansionOrder=0`) et autant d'expansions que
   voulu (`_isHQ=0`, ordre croissant).
5. Ajouter les gisements (`Ore_*`, `Resource_Small`) comme enfants des
   marqueurs.

### Étape 2 — `MapMeta`

1. `Create > Scene Data > MapMeta`.
2. Renseigner `GameMode`, `FOWMinCellsPerMeter`, `FOWMaxSize`, `FOWPadding`,
   `CellSize` (0.5 dans les cartes retail), les quatre textures de minimap et
   `PathfindTexture`.
3. `_mapDataFileName` = nom du fichier de scène.
4. Remplir `InitialState.InitialUnits` :
   - un HQ `_id: 3` par armée, à la position du marqueur HQ ;
   - les expansions dormantes `_id: 19` aux positions des marqueurs
     d'expansion.
5. Remplir `ArmiesSetup` : `ArmyId`, `AllianceId`, `FlippedArmyPosition`.
6. Renseigner `_flippedPerspectiveAlliances`.

### Étape 3 — `GameSceneSO`

1. Dupliquer `RGame1v1.asset`.
2. `_sceneType: 0` (Map).
3. `SceneAddress` → GUID de la nouvelle scène.
4. `MetaData` → GUID du nouveau `MapMeta`.
5. `InGameUITimeline` → timeline de HUD (réutiliser celle de `RGame1v1` si la
   carte n'a pas de timeline propre).

### Étape 4 — `GameModeConfig`

1. Dupliquer `GameModeConfig_1v1.asset`.
2. `PrimaryGameScene` → nouveau `GameSceneSO`, ou l'ajouter à
   `AlternateScenes`.
3. Garder le même `GameDataProvider` si les règles de jeu sont identiques.

### Étape 5 — Enregistrement

1. Ajouter la scène aux Build Settings (ou au groupe Addressables utilisé par
   `SceneAddress`).
2. Vérifier que le GUID `SceneAddress` résout bien vers la scène.
3. Lancer une partie et vérifier :
   - la carte se charge en additif ;
   - `Map.Init` trouve le `MapMeta` ;
   - le HUD apparaît (`UIObjectRequestSignal`) ;
   - les unités de départ apparaissent aux marqueurs.

### Étape 6 — Validation

| Point | Comment vérifier |
|---|---|
| CheckSum | `MapMeta.ComputeCheckSum()` non nul et stable |
| Dimensions | `MapWidth`/`MapHeight` cohérentes avec le collider |
| FOW | pas de trou ni de débordement |
| Minimap | les 4 textures sont assignées |
| Spawns | une unité par `InitialUnits`, aux bonnes positions |
| Alliances | `ArmyCount` et `AllianceArmies` corrects dans `StaticGameData` |
| IA | `AICreateWorld` reçoit un `mapFrame` non vide |

**Piège** : une scène sans `MapMeta` se charge mais `Map.Init` échoue ou laisse
`CurrentMap` nul. Une scène sans `MeshCollider` sur `MapFoundation` donne une
carte sans pathfinding.

---

## 6. `RGameTemplate` et les cartes de test

- `RGameTemplate.unity` : 1 674 GameObjects, 1 184 MonoBehaviours. C'est la
  base de départ la plus complète pour une nouvelle carte.
- `RGamePlane.unity` / `RGamePlaneLarge.unity` : cartes planes, utiles pour
  tester la simulation sans décor.
- `RGameEnvTemplate.asset` / `RGameEnvPrototype.asset` : `GameSceneSO`
  d'environnement.
- `CuevasTestMap.asset` / `DEP RGamePlayTest.asset` : cartes de test.

Ces scènes sont des points de départ, pas des preuves de ce qui est requis en
production. La liste minimale est celle de l'étape 1.

Suite : [04_unites_et_donnees.md](04_unites_et_donnees.md).

**Pour approfondir** : la structure exacte du `MapFrame` (grille, coins
convexes, arêtes de bord) et les contraintes de pathfinding sont dans
[`../IA_Navigation_Collisions/04_pathfinding.md`](../IA_Navigation_Collisions/04_pathfinding.md).
