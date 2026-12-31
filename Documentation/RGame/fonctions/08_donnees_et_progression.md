# Données et progression — `StaticGameData`, tables, `MatchDataManager`

**Niveau** : **prouvé** (désassemblage annoté).
**Sources** : `GameAssembly.dll`, `names_index.tsv`, `DiffableCs`.
**Renvoi** : tables et unités dans
[`../../HDRP/04_unites_et_donnees.md`](../../HDRP/04_unites_et_donnees.md),
[`../../RGame/06_donnees_tables_et_progression.md`](../06_donnees_tables_et_progression.md).

---

## 1. Rôle et frontière

- `StaticGameData` : vue managée de la configuration de simulation
  (`GameConfig`), indexée par type (`UnitType`, `AbilityType`, …).
- `RGameRequiredTables` / `AsyncAssetTables` : chargement des **tables**
  Addressables (12 pré-menu + 50).
- `MatchDataManager` : données de match, ratings, fin de partie.
- `ProtocolUtil.BuildStaticGameConfig/BuildStaticGameData` : conversion
  `GlobalConfigDefinition` + `MapMeta` → `GameConfig` → `GameData`.

---

## 2. `StaticGameData`

### 2.1 `StaticGameData(Simulation)` — `0x3E70350`

Constructeur : prépare les collections indexées.

### 2.2 `FromProto(GameConfig)` — `0x3E70980`

```text
FromProto(cfg):
  global = new GlobalConfig(cfg.Global)                     # 0x3E6F3F0
  Clear(...) xN
  foreach filter in cfg.TargetPriorityFilters:
      filterConfig.FromProto(...)                           # 0x3E72B10
  foreach ability in cfg.Abilities:
      AbilityConfig.CreateAbilityByType(oneofCase, simulation)   # 0x3E6B150
  foreach entity in cfg.Entities:
      e = new EntityConfig()                                # 0x3E6E200
      e.FromProto(entity, this)                             # 0x3E6CB70
  # hash de config
  md5 = new MD5CryptoServiceProvider()                      # 0x3E3EEB00
  hash = ToString(md5.ComputeHash(cfg.ToByteArray()))
  GameConfigHash = hash.Replace("-", "").ToLowerInvariant()
```

Le **hash MD5 du `GameConfig`** (`GameConfigHash`) sert au contrôle de version
et aux checksums de désync.

### 2.3 `GetEntityConfig(uint)` — `0x3E720B0`

```text
GetEntityConfig(unitType): return GetEntityConfig(new IntKey<UnitType>(unitType))
```

### 2.4 Accès indexés

`GetAttackModifierConfig` (`0x3E72180`), `GetTargetPriorityFilterConfig`
(`0x3E72250`), `GetAbilityConfig` (`0x3E722D0`), etc. : même schéma
(encapsulation d'un `IntKey`).

---

## 3. Tables

### 3.1 `RGameRequiredTables.LoadAllPreMenuTable()` — `0x3E19CD0`

Retourne la liste des 12 tâches pré-menu (chargées avant l'affichage du menu).

### 3.2 `RGameRequiredTables.LoadAll()` — `0x3E1A340`

Retourne la liste des **50 tables** requises.

### 3.3 `AsyncAssetTables.LoadTableInBackground<T>(...)` — `0x1381620`

Charge une table par nom via Addressables ; vérifie que la donnée est
disponible (`"Cannot access the data as it is not available"`) et que l'index de
couche est valide (`"Layer index is out of range {0} / {1}"`).

### 3.4 Séquence `RGameInit+<Start>d__20.MoveNext` (`0x3DFE460`)

```text
LoadTableInBackground(...)              # 0x1381620
LoadAllPreMenuTable()                   # 0x3E19CD0
LoadAll()                               # 0x3E1A340
await Task.WhenAll(...)
```

---

## 4. `MatchDataManager`

### 4.1 `MatchDataManager(IGameDependenciesProvider)` — `0x3DB6D70`

Constructeur.

### 4.2 `Simulation_GameCreated(object, GameCreatedEventArgs)` — `0x3DB7B00`

```text
GameCreated():
  ResetData()                            # 0x3DB7990
  if HasActiveGameConnectionInfo(): ...  # infos réseau
```

### 4.3 `EndOfGameResponse(EndOfGameResponse, Error)` — `0x3DB8500`

```text
EndOfGameResponse(response, error):
  Clear(...) x2
  progression = response.ProgressionReward          # 0x1838F7790
  gameplayed  = response.GamePlayedReward           # 0x1838F77F0
  PopulatePlayerRatings(response)                   # 0x3DB8980
```

### 4.4 Autres

| Méthode | RVA | Comportement |
|---|---:|---|
| `Simulation_OnPlayerJoined` | `0x3DB7E90` | rejoint un joueur. |
| `Simulation_GameCompleted` | `0x3DB8300` | fin de partie. |
| `PopulatePlayerRatings` | `0x3DB8980` | calcule les ratings. |
| `ShouldShowPostGameRewardFlow` | `0x3DB8CB0` | décide d'afficher les récompenses. |
| `OnCrashAddGameInfo` | `0x3DB8CF0` | métadonnées de crash. |

---

## 5. `ProtocolUtil` — conversion en `GameData`

### 5.1 `BuildStaticGameConfig(GameDataConverter, GlobalConfigDefinition, MapMeta, MapConfig, GameMode)` — `0x3DC9840`

```text
BuildStaticGameConfig(converter, globalCfg, mapMeta, mapCfg, mode):
  gameConfig = new GameConfig()
  # unités
  foreach unitDef:
      prefab = GetLoadedUnitAsset(unitType)                       # 0x3B1D280
      launch = prefab.GetTransformByLabel(label, true)            # 0x180891420
      if launch == null: LogWarning("Unit prefab <n> has missing launch transform")
      hardpoints = ... ; si invalide: LogWarning("... has invalid hardpoint label")
      entity = new EntityConfig()                                 # 0x183806740
      entity.OutOfCombatUpgrades = ToProto(...)                   # 0x3DC8690
      entity.Upgrades            = ToProto(...)                   # 0x3DC83C0
      entity.Attributes          = ToProto(...)                   # 0x3DC76B0
      entity.Attack              = AttackDefinition.ToProto()     # 0x3DCACBD
      entity.Modifiers           = ToProto(...)                   # 0x3DC7BC0
      entity.AttackModifiers     = ToProto(...)                   # 0x3DC7ED0
      entity.StatusEffects       = StatusEffectConfig.ToProto()   # 0x3DCB252
      entity.Label               = new EntityLabel()              # 0x3DA5F120
  # temps
  fixedTime = FloatTimeToFixed64Time(seconds)                      # 0x3BAFE3F0
  # filtres de priorité
  foreach filter: new TargetPriorityFilterConfig(); filter.ToProto()   # 0x3DC9DD0
  return gameConfig
```

> Les `set_*` rip-relative (`set_UIGameController`, `set_envLightData`, …) sont
> des **annotations IL2CPP parasites** (résolution de chaînes voisines), pas des
> appels de cette méthode.

### 5.2 `BuildStaticGameData(GameDataConverter, ClientGlobalConfigDefinition, GlobalConfigDefinition, MapMeta, MapConfig, GameMode)` — `0x3DC91E0`

```text
BuildStaticGameData(...):
  if mapMeta == null: LogWarning("Map was Null! will not have any initial unit state!")
  gameData = new GameData()                                        # 0x3DA1E0E0
  gameData.GameConfig = BuildStaticGameConfig(...)                 # 0x3DC9840
  BuildGameData(gameData, converter)                               # 0x3DBF310
  return gameData
```

Point d'entrée : c'est ce `GameData` qui est passé à
`Simulation.CreateGame` → `SimCreateWorld`.

---

## 6. Dépendances

| Méthode | Dépend de |
|---|---|
| `StaticGameData.FromProto` | `GlobalConfig`, `AbilityConfig`, `EntityConfig`, `MD5` |
| `RGameInit.Start` | `AsyncAssetTables`, `RGameRequiredTables` |
| `BuildStaticGameData` | `GameDataConverter`, `MapMeta`, `GameConfig` |
| `MatchDataManager` | `Simulation` (événements), `GameServerIntegration` |

---

## 7. Points d'entrée

- **Ajouter une unité** : `UnitDefinition` → `EntityConfig` (via
  `BuildStaticGameConfig`).
- **Changer les tables** : `RGameRequiredTables.LoadAll` / `LoadAllPreMenuTable`.
- **Comprendre une erreur de données** : logs de `BuildStaticGameConfig`
  (`Unit prefab ... has missing launch transform` / `invalid hardpoint label` /
  `unassigned hardpoint`) et `Map was Null!`.

---

## 8. Contraintes

1. **`GameConfigHash` = MD5** du `GameConfig` sérialisé, sans `-`, minuscules :
   il doit être identique côté client et serveur (anti-désync).
2. **`GameData` protobuf** : `BuildStaticGameData` produit le message ;
   `SimCreateWorld` le parse.
3. **Tables Addressables** : le chargement est asynchrone (`Task`), pas
   synchrone.

---

## 9. Exemples techniques

```csharp
GameData BuildGame(GameMode mode) {
    var mapCfg = ProtocolUtil.BuildMapConfig(mapMeta, mapId);
    return ProtocolUtil.BuildStaticGameData(converter, clientCfg, globalCfg,
                                            mapMeta, mapCfg, mode);
}

void FromProto(GameConfig cfg) {
    global = new GlobalConfig(cfg.Global);
    foreach (var a in cfg.Abilities) abilities.Add(AbilityConfig.Create(a));
    foreach (var e in cfg.Entities)  entities.Add(new EntityConfig(e, this));
    GameConfigHash = MD5.Hash(cfg).Replace("-","").ToLowerInvariant();
}
```

---

## 10. Preuves

| Affirmation | Preuve |
|---|---|
| MD5 du `GameConfig` | `il2cpp_disasm.py 0x3e70980` (`MD5CryptoServiceProvider`) |
| Validation prefab/launch/hardpoint | `0x3dc9840` (chaînes) |
| `BuildStaticGameData` → `GameData` | `0x3dc91e0` (`Map was Null!`) |
| 12 + 50 tables | `0x3e19cd0`, `0x3e1a340` |

```powershell
cd 'E:\Battle Aces (Beta)\work\serveur\analysis'
python il2cpp_disasm.py 0x3e70980 0x3dc9840 0x3dc91e0 0x3db8500
```