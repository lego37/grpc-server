# 04 — Unités et données de jeu

**Rôle** : documenter les `UnitDefinition`, leur conversion en `EntityConfig`
protobuf, les unités exportées et la recette d'ajout d'une unité.

**Preuves** : 64 `UnitDefinition_*.asset` dans
`Assets/RGame/ScriptableObject/UnitDefinitions/` ; `DiffableCs\UnitDefinition.cs` ;
`RGame.Generated\GamePb\EntityConfig.cs` ;
`RGame1v1_MetaData.asset` ; `GlobalConfigDefinition.asset`.

---

## 1. `UnitDefinition` — champs

`UnitDefinition : ScriptableObject`, menu
`Scriptable Objects/Unit Definition`.

| Champ | Offset | Type | Rôle |
|---|---|---|---|
| `UnitRadius` | `0x18` | `float` | rayon de collision/sélection |
| `UnitType` | `0x1C` | `IntKey<UnitType>` | **identifiant de simulation** |
| `DisplayOrder` | `0x20` | `int` | ordre d'affichage |
| `_castType` | `0x24` | `AbilityCastType` | type de placement |
| `_unitPlacementRules` | `0x28` | `UnitPlacementRules` | règles de placement |
| `_resourceCost` | `0x30` | `ResourceCost` | coût |
| `_prerequisite` | `0x38` | `Prerequisite` | prérequis |
| `_charges` | `0x40` | `Charges` | charges |
| `_deckSlotFlags` | `0x48` | `DeckSlotFlags` | type de slot de deck |
| `_createUnitAbilityVisualAsset` | `0x4C` | `IntKey<AbilityPresentationElement>` | visuel de création |
| `_unitPreview` | `0x50` | `IntKey<UnitPreviewElement>` | aperçu |
| `_factoryArmyColors` | `0x54` | `IntKey<CosmeticItem>` | couleurs |
| `_faction` | `0x58` | `IntKey<FactionType>` | faction |
| `PreviewFOVOffset` | `0x5C` | `float` | caméra d'aperçu |
| `_previewGenerationCameraRotation` | `0x60` | `Quaternion` | rotation d'aperçu |
| `_previewPoseClip` | `0x70` | `AnimationClip` | pose d'aperçu |
| `PrefabAsset` | `0x78` | `AssetReference` | prefab de l'unité |
| `InGamePreviewFOVOffset` | `0x80` | `float` | FOV en jeu |
| `Render3DUIPosition` | `0x84` | `Vector3` | position rendu 3D UI |
| `Render3DUIEulerAnglesOffset` | `0x90` | `Vector3` | rotation rendu 3D UI |
| `Render3DUIScale` | `0x9C` | `float` | échelle rendu 3D UI |
| `Selectable` | `0xA0` | `bool` | sélectionnable |
| `Targetable` | `0xA1` | `bool` | ciblable |
| `SupplyCost` | `0xA4` | `float` | supply |
| `OverrideGlobalActivationTime` | `0xA8` | `bool` | override |
| `ActivationTime` | `0xAC` | `float` | temps d'activation |
| `LeaderPriority` | `0xB0` | `int` | priorité de leader |
| `UnitRotationConfig` | `0xB8` | `UnitRotationConfig` | rotation |
| `_visionRange` | `0xC0` | `float` | vision |
| `_attributes` | `0xC8` | `GameAttribute[]` | PV, armure, vitesse… |
| `AttackConfig` | `0xD0` | `AttackDefinition` | attaque |
| `_abilities` | `0xD8` | `IntKey<Ability>[]` | capacités |
| `_upgrades` | `0xE0` | `UnitUpgrade[]` | améliorations |
| `_outOfCombatUpgrades` | `0xE8` | `OutOfCombatUpgrade[]` | améliorations hors combat |
| `_labels` | `0xF0` | `IntKey<EntityLabel>[]` | labels |
| `_countersOverride` | `0xF8` | `IntKey<UnitType>[]` | counters |
| `_counteredByOverride` | `0x100` | `IntKey<UnitType>[]` | countered by |
| `_counterNeutralOverride` | `0x108` | `IntKey<UnitType>[]` | neutres |
| `_fowPersistence` | `0x110` | `FoWPersistenceType` | persistance FOW |
| `EntityMinimapIcon` | `0x114` | `IntKey<EntitySprite>` | icône minimap |
| `MinimapIconSize` | `0x118` | `int` | taille d'icône |
| `_localizedName` | `0x120` | `LocalizedString` | nom |
| `_localizedDesc` | `0x128` | `LocalizedString` | description |
| `_localizedLore` | `0x130` | `LocalizedString` | lore |
| `OverrideUnitTypeName` | `0x138` | `LocalizedString` | type affiché |
| `EntitlementKey` | `0x140` | `IntKey<Entitlement>` | déblocage |
| `AIDataList` | `0x148` | `IAIUnitData[]` | données IA |

### Exemple prouvé : `UnitDefinition_Crab`

```
UnitRadius: 1.3
UnitType._id: 75
DisplayOrder: 1
_castType: 2
_resourceCost: { _primaryResource: 100, _secondaryResource: 0 }
_deckSlotFlags: 1
_faction._id: 8
PrefabAsset.m_AssetGUID: a58393920d03b224b9a4ca0685632875
Selectable: 1
Targetable: 1
SupplyCost: 2
LeaderPriority: 100
UnitRotationConfig.TurnSpeed: 1400
```

**Piège prouvé** : le GUID `PrefabAsset` de `Crab` ne correspond à aucun
`.meta` exporté, alors que le prefab `Crab_Prefab.prefab` existe et a pour GUID
`018cb33a0c21be74b96856cc7418863f`. La référence pointe vers une entrée
Addressables, pas vers le `.meta` du prefab. Pour retrouver le prefab réel, se
fier au nom et au dossier `Assets/RGame/Content/Units/...`, pas au GUID.

---

## 2. Les 64 unités exportées

| id | Nom | id | Nom | id | Nom | id | Nom |
|---:|---|---:|---|---:|---|---:|---|
| 1 | Gunbot | 2 | Wasp | 3 | HQ | 6 | MissileBot |
| 7 | Worker | 8 | Bomber | 9 | Mortar | 10 | MissileTwoStage |
| 11 | Dragonfly | 12 | Shade | 13 | Falcon | 14 | Predator |
| 17 | Crusader | 18 | ExpansionBuilt | 19 | ExpansionDormant | 20 | Turret |
| 23 | DragonFly_Missile | 24 | Beetle | 25 | Hornet | 26 | Blaster |
| 27 | Scorpion | 29 | Katbus | 30 | Valkyrie | 32 | Sniper |
| 34 | Recall | 35 | BlinkHunter | 37 | Advancedbot | 38 | HeavyHunter |
| 39 | Assaultbot | 40 | RecallHunter | 41 | Shocker | 42 | Blink |
| 47 | Bulwark | 48 | Kraken | 49 | Artillery | 51 | Mammoth |
| 52 | AdvancedBlink | 53 | FlakTurret | 54 | Locust | 57 | Behemoth |
| 58 | Destroyer | 61 | AdvancedRecall | 64 | SwiftShocker | 65 | MissileOnestage |
| 68 | RecallShocker | 69 | AdvancedMortar | 70 | Stinger | 72 | Airship |
| 73 | Butterfly | 74 | Hunter | 75 | Crab | 76 | Ballista |
| 77 | HeavyBallista | 80 | KingCrab | 83 | Knight | 84 | Crossbow |
| 85 | AdvancedDestroyer | 86 | Gargantua | 88 | AirBlockerUnit | 89 | GroundBlockerUnit |
| 95 | GargantuaMissile | 96 | ValkyrieMissile | 99 | HeavyHunter_Missile | 105 | GuardianShield |

Identifiants structurants (utilisés dans les données de carte et la config
globale) :

| Id | Rôle |
|---:|---|
| 3 | HQ |
| 7 | Worker |
| 18 | Expansion construite |
| 19 | Expansion dormante |
| 75 | Crab (exemple) |

Les ids ne sont pas contigus : un id libre peut être choisi, mais il doit
rester stable entre l'asset, le protobuf et les replays.

---

## 3. De `UnitDefinition` à `EntityConfig`

```
UnitDefinition.asset
  -> GameDataConverter (asset MatchMaking Mode)
  -> GameConfig.Entities[] (EntityConfig protobuf)
  -> StaticGameData._entityConfigs
  -> Simulation
```

Correspondances prouvées :

| `UnitDefinition` | `EntityConfig` |
|---|---|
| `UnitType._id` | `EntityType` (1) |
| `UnitRadius` | `UnitRadius` (2) |
| `SupplyCost` | `SupplyCost` (4) |
| `UnitRotationConfig.TurnSpeed` | `TurnSpeed` (5) |
| `_visionRange` | `VisionRange` (6) |
| `_abilities` | `Abilities` (7) |
| `_attributes` | `Attributes` (8) |
| `_labels` | `Labels` (9) |
| `_upgrades` | `Upgrades` (10) |
| `_outOfCombatUpgrades` | `OutOfCombatUpgrades` (12) |
| `_fowPersistence` | `FowPersistence` (13) |
| `_unitPlacementRules._validPlacementRadius` | `PlacementRadius` (14) / `ValidPlacementRadius` (20) |
| `ActivationTime` | `OverrideActivationTime` (15) |
| `_resourceCost` | `ResourceCost` (16) |
| `_prerequisite` | `Prerequisite` (17) |
| `_charges` | `Charges` (18) |
| `_deckSlotFlags` | `DeckSlotFlags` (21) |
| `LeaderPriority` | `LeaderPriority` (24) |
| `Selectable` | `Selectable` (25) |
| `Targetable` | `Targetable` (26) |
| `AttackConfig` | `AttackConfig` (28) |
| `_castType` | `CastType` (29) |
| `_unitPlacementRules._placementNeedsVision` | `PlacementNeedsVision` (30) |
| `_unitPlacementRules._useGridLockedPlacementRules` | `UseGridLockedPlacementRules` (31) |

**Prouvé** : `StaticGameData.FromProto` remplit
`_entityConfigs` (`Dictionary<IntKey<UnitType>, EntityConfig>`, offset `0x18`).
Une unité absente de ce dictionnaire n'existe pas pour la simulation.

---

## 4. `GlobalConfigDefinition`

Asset global référencé par `RGameManagers` (GUID
`6712cd495be1de34d9cf4a7f1cbbb569` dans la scène).

| Champ | Offset | Valeur `GlobalConfigDefinition.asset` |
|---|---|---|
| `_deckConfiguration` | `0x18` | deck de 8 unités |
| `_workerUnitType` | `0x20` | `7` |
| `_hqUnitType` | `0x24` | `3` |
| `_expansionBuiltUnitType` | `0x28` | `18` |
| `_expansionDormantUnitType` | `0x2C` | `19` |
| `_unitHitByAttackLabel` | `0x30` | label |
| `_delayedCommandTime` | `0x34` | `5` |
| `_pregameCountdownLength` | `0x38` | `6` |
| `_gameLength` | `0x3C` | `540` |
| `_surrenderCooldownTime` | `0x40` | `60` |
| `_balanceOfPowerLength` | `0x44` | — |
| `_maxQueuedCommands` | `0x48` | `20` |
| `_suddenDeathRules` | `0x50` | règles de mort subite |
| `_pingCadenceRules` | `0x58` | pings |
| `_workerBuildTime` | `0x84` | — |
| `_supplyCapacity` | `0x8C` | — |

**Conséquence** : les types `Worker`, `HQ`, `ExpansionBuilt`,
`ExpansionDormant` sont **codés dans la config globale**. Changer ces ids dans
les `UnitDefinition` sans changer `GlobalConfigDefinition` casse la partie.

---

## 5. Recette : nouvelle unité

### Étape 1 — Choisir un `UnitType`

Prendre un id non utilisé dans la table ci-dessus. Éviter `3`, `7`, `18`,
`19` (réservés par `GlobalConfigDefinition`).

### Étape 2 — Créer l'asset

1. `Create > Scriptable Objects > Unit Definition`.
2. Nommer `UnitDefinition_MonUnite.asset` dans
   `Assets/RGame/ScriptableObject/UnitDefinitions/`.
3. Renseigner :
   - `UnitType._id` ;
   - `UnitRadius`, `SupplyCost`, `_visionRange` ;
   - `_resourceCost`, `_prerequisite`, `_charges`, `_deckSlotFlags` ;
   - `Selectable`, `Targetable`, `LeaderPriority` ;
   - `_castType`, `_unitPlacementRules` ;
   - `PrefabAsset` ;
   - `_attributes`, `AttackConfig`, `_abilities` ;
   - `_localizedName`, `_localizedDesc` ;
   - `AIDataList` si l'unité doit être jouée par l'IA.

### Étape 3 — Prefab

Le prefab doit contenir au minimum :

- un `Transform` racine ;
- les visuels (mesh/skinned mesh) ;
- un collider ou une forme de sélection cohérente avec `UnitRadius` ;
- les composants de présentation attendus par
  `UnitPresentationFactory` (santé, sélection, animations) ;
- si l'unité attaque : les points de muzzle/hardpoints référencés par
  `AttackConfig`.

Partir de `Crab_Prefab.prefab` ou `GunBot_Prefab.prefab` est plus sûr que de
créer un prefab vide : ces prefabs contiennent déjà les composants retail.

### Étape 4 — Capacités et attaque

- `_abilities` référence des `Ability` (`IntKey<Ability>`), pas des prefabs.
- `AttackConfig` est un `AttackDefinition` : portée, cadence, dégâts,
  projectile, ciblage.
- Les capacités doivent exister dans `GameConfig.Abilities` ; sinon la
  simulation ignore l'entrée.

### Étape 5 — Deck et conversion

1. Ajouter l'unité au deck de `GlobalConfigDefinition` si elle doit être
   jouable.
2. Vérifier que le `GameDataConverter` du `GameModeConfig` inclut bien le
   nouveau `UnitDefinition` (sinon `EntityConfig` absent).
3. Ajouter les clés de localisation (`units_*.json` dans le projet Unity 6,
   tables retail dans l'export).
4. Ajouter l'icône dans `UnitIconCatalog` (projet Unity 6) ou
   `EntityMinimapIcon` (retail).

### Étape 6 — Validation

| Point | Preuve attendue |
|---|---|
| Asset chargé | `UnitDefinition` non nul |
| Conversion | `EntityConfig` avec `EntityType == id` |
| `StaticGameData` | `_entityConfigs` contient l'id |
| Simulation | l'unité peut être créée par une capacité `CreateUnit` |
| UI | nom, description, icône, coût corrects |
| Replay | l'id apparaît dans les frames |

**Piège** : un `UnitDefinition` valide mais non référencé par le
`GameDataConverter` ne produit aucun `EntityConfig`. L'unité est alors
invisible pour la simulation même si son prefab est correct.

---

## 6. Limites actuelles

- **Résolu** : les 64 `PrefabAsset` sont résolus par le catalogue
  Addressables (63 adresses + 1 chemin) ; table complète dans
  [`13_unites_addressables.md`](13_unites_addressables.md).
- Les `Ability`, `AttackDefinition`, `GameAttribute` et tables de labels sont
  des assets séparés ; ils ne sont pas tous inventoriés ici.
- Le rendu 3D des unités dépend des shaders : **729/729** shaders exportés
  sont des dumps (corps synthétisé). Une unité peut être logiquement correcte
  et visuellement invisible. Voir [`../shaders_globaux/`](../shaders_globaux/README.md).
- `aiprogram.dll` a déjà crashé sur `GetAIInputAction` au didacticiel 2 :
  tester une nouvelle unité IA avec l'IA désactivée d'abord.

Suite : [05_menus_et_ui.md](05_menus_et_ui.md).
