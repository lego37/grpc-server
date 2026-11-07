# 12 — Conversion de la configuration globale

**Rôle** : décrire `GlobalConfigDefinition` → `GamePb.GlobalConfig` →
`GlobalConfig` (runtime), et le socle de conversion (`GameDataConverter`,
`BaseToProto`, `OverrideToProto`).

---

## 1. Chaîne

```text
GlobalConfigDefinition (asset)                          [ScriptableObject]
      │  GlobalConfigToProto.ToProto            0x183DB25E0
      ▼
GamePb.GlobalConfig (proto)                             [généré]
      │  GlobalConfig.FromProto                 0x183E6F820
      ▼
GlobalConfig (runtime Uncapped)                         [objet managé]
```

Overrides : `DevGlobalConfigToProto.ToProto` (`0x183DB2FE0`) et
`FTUEGlobalConfigToProto.ToProto` (`0x183DB3090`) dérivent de
`OverrideToProto` et surchargent quelques champs.

---

## 2. `GameTimeConversion` et fixed64

| Méthode | VA | Rôle |
|---|---|---|
| `FloatTimeToFixed64Time(float)` | `0x183AFE3F0` | convertit un temps en secondes vers l'entier fixed64 du proto |

Primitives sous-jacentes (`Fixed64`) : `FromFloat`, `ToFloat`, `FromDouble`,
`IntoInt`, `Round`, `Ceil`, `Truncate`, `Abs`.

**Règle** : tout champ temps (`GameLength`, `WorkerBuildTime`,
`TimeUntilOutOfCombat`, `IdleTime*`, `VisionLingerTime`, ...) est un `long`
fixed64 côté proto et un `float` côté runtime.

---

## 3. Mapping prouvé (extraits de `ToProto`)

| `GlobalConfigDefinition` | Offset | `GamePb.GlobalConfig` | Offset | N° |
|---|---:|---|---:|---:|
| `_workerUnitType` | `0x20` | `WorkerEntityType` | `0x60` | 10 |
| `_hqUnitType` | `0x24` | `HqEntityType` | `0x98` | 18 |
| `_expansionBuiltUnitType` | `0x28` | `ExpansionBuiltEntityType` | `0x78` | 13 |
| `_expansionDormantUnitType` | `0x2C` | `ExpansionDormantEntityType` | `0x7C` | 14 |
| `_maxQueuedCommands` | `0x48` | `MaxQueuedCommands` | `0x110` | 33 |
| `_inheritLabelsToLingerVision` | `0xC8` | `InheritLabelsToLingerVision` | `0x88` | 16 |
| `_timeUntilOutOfCombat` | `0x80` | `TimeUntilOutOfCombat` | `0xA0` | 19 |
| `_outOfCombat` | `0x78` | `OutOfCombat` | `0xA8` | 20 |
| `_deckConfiguration` | `0x18` | `DeckConfig` | `0xC8` | 24 |
| `_gameLength` | `0x3C` | `GameLength` | `0xC0` | 23 |

Preuves : `mov [rdi+0x60], ebx` avec `ebx = [rbp+0x20]` ; `mov [rdi+0x98],
eax` avec `eax = [rbp+0x24]` ; `mov [rdi+0x78], eax` avec `[rbp+0x28]` ;
`mov [rdi+0x7c], eax` avec `[rbp+0x2c]` ; `mov [rdi+0x110], eax` avec
`[rbp+0x48]` ; `mov byte [rdi+0x88], al` ; `mov [rdi+0xa0], rax` après
`FloatTimeToFixed64Time` ; `TypeInfo:GlobalOutOfCombat` (`0x186B34208`) ;
`TypeInfo:DeckConfig` (`0x186AE13A0`).

**Champs restants** : la correspondance exhaustive se lit champ à champ entre
`GlobalConfigDefinition` (§4) et `GamePb.GlobalConfig` (§5) ; mêmes noms à la
casse et au préfixe `_` près.

---

## 4. `GlobalConfigDefinition` (asset)

| Offset | Champ | Offset | Champ |
|---|---:|---|---:|---|
| `0x18` | `_deckConfiguration` | `0x84` | `_workerBuildTime` |
| `0x20` | `_workerUnitType` | `0x88` | `_hqHealthIncreasePerSupply` |
| `0x24` | `_hqUnitType` | `0x8C` | `_supplyCapacity` |
| `0x28` | `_expansionBuiltUnitType` | `0x90` | `_hqResourceBaseMultiplier` |
| `0x2C` | `_expansionDormantUnitType` | `0x94` | `_primaryFundPerWorkerPerMinute` |
| `0x30` | `_unitHitByAttackLabel` | `0x98` | `_secondaryFundPerWorkerPerMinute` |
| `0x34` | `_delayedCommandTime` | `0x9C` | `_startingAmountPrimaryResource` |
| `0x38` | `_pregameCountdownLength` | `0xA0` | `_startingAmountSecondaryResource` |
| `0x3C` | `_gameLength` | `0xA4` | `_maxEntityFollowDistance` |
| `0x40` | `_surrenderCooldownTime` | `0xA8` | `_minEntityAgroRange` |
| `0x44` | `_balanceOfPowerLength` | `0xAC` | `_stickyTargetForgetRange` |
| `0x48` | `_maxQueuedCommands` | `0xB0` | `_callForHelpDistance` |
| `0x50` | `_suddenDeathRules` | `0xB4` | `_fleeDistance` |
| `0x58` | `_pingCadenceRules` | `0xB8` | `_activationTime` |
| `0x60` | `_pingAdditionalCadenceRules` | `0xBC` | `_idleTimeBeforeReturningToOrigin` |
| `0x68` | `_sprayCadenceRules` | `0xC0` | `_idleTimeAfterArrivalAcceptingDisplacement` |
| `0x70` | `_emoteCadenceRules` | `0xC4` | `_visionLingerTime` |
| `0x78` | `_outOfCombat` | `0xC8` | `_inheritLabelsToLingerVision` |
| `0x80` | `_timeUntilOutOfCombat` | `0xCC` | `_flyingHeight` |
| | | `0xD0`–`0xD8` | `_hqShockWaveRadius/Speed/Delay` |
| | | `0xE0` | `_gameFilters` |
| | | `0xE8` | `_allowDualResearch` |

---

## 5. `GamePb.GlobalConfig` (proto)

N° de champ et offsets : voir [`09_modele_entityconfig.md`](09_modele_entityconfig.md)
§3 (même style). Champs booléens : `IsFtueMode` (38), `AiAutoJoin` (40),
`ShowDynamicTutorial` (41), `Player0AlwaysWinBalanceOfPower` (42),
`AllowSpawnCheat` (34), `AllowResourcesCheat` (39),
`AllowBuildAnyArmyExpansion` (35), `AllowIssueAnyArmyCommand` (49),
`AllowDualResearch` (47), `HideGameClock` (36), `GameStartShowDecks` (28).

---

## 6. `GlobalConfig` (runtime)

| Offset | Champ | Offset | Champ |
|---|---:|---|---:|---|
| `0x10` | `GameLength` | `0x50` | `PingCadenceRules` |
| `0x14` | `PregameCountdownLength` | `0x58` | `PingAdditionalCadenceRules` |
| `0x18` | `BalanceOfPowerLength` | `0x60` | `SprayCadenceRules` |
| `0x1C` | `HQUnitType` | `0x68` | `EmoteCadenceRules` |
| `0x20` | `ExpansionBuiltUnitType` | `0x70` | `MaxQueuedCommands` |
| `0x24` | `ExpansionDormantEntityType` | `0x74` | `ActivationTime` |
| `0x28` | `WorkerEntityType` | `0x78` | `SupplyCapacity` |
| `0x30` | `IncludeInSelectAllArmy` | `0x7C` | `HideGameClock` |
| `0x38` | `ImmobileFilter` | `0x7D` | `IsFtueMode` |
| `0x40` | `FlyingFilter` | `0x7E` | `AIAutoJoin` |
| `0x48` | `DeckConfiguration` | `0x7F` | `ShowDynamicTutorial` |
| | | `0x80` | `AllowDualResearch` |

`FromProto` (`0x183E6F820`) appelle `GenericLabelFilter.FromProto` (`0x1817D11F0`)
pour `IncludeInSelectAllArmy`, `ImmobileFilter`, `FlyingFilter`.

### 6.1 Mapping prouvé de `FromProto`

| Destination runtime | Offset | Source proto | Offset |
|---|---:|---|---:|
| `GameLength` | `0x10` | `gameLength_` | `0xC0` |
| `PregameCountdownLength` | `0x14` | `gameStartShowDecksLength_` | `0xE0` |
| `BalanceOfPowerLength` | `0x18` | `balanceOfPowerLength_` | `0xD0` |
| `HQUnitType` | `0x1C` | `hqEntityType_` | `0x98` |
| `ExpansionBuiltUnitType` | `0x20` | `expansionBuiltEntityType_` | `0x78` |
| `ExpansionDormantEntityType` | `0x24` | `expansionDormantEntityType_` | `0x7C` |
| `WorkerEntityType` | `0x28` | `workerEntityType_` | `0x60` |
| `IncludeInSelectAllArmy` | `0x30` | `gameFilters_.field@0x50` | `0x108` |
| `ImmobileFilter` | `0x38` | `gameFilters_.field@0x30` | `0x108` |
| `FlyingFilter` | `0x40` | `gameFilters_.field@0x40` | `0x108` |
| `PingCadenceRules` | `0x50` | `pingCadenceRules_` | `0x100` |
| `PingAdditionalCadenceRules` | `0x58` | `pingAdditionalCadenceRules_` | `0x160` |
| `SprayCadenceRules` | `0x60` | `sprayCadenceRules_` | `0x118` |
| `EmoteCadenceRules` | `0x68` | `emoteCadenceRules_` | `0x150` |
| `MaxQueuedCommands` | `0x70` | `maxQueuedCommands_` | `0x110` |
| `SupplyCapacity` | `0x78` | `supplyCapacity_` | `0x70` |

> **Piège vérifié** : `PregameCountdownLength` est alimenté par
> `GameStartShowDecksLength` (`+0xE0`), pas par un champ « pregame » distinct.
> Les valeurs temps sont lues en **tronquant le `long` en `int`** (`mov eax,
> [rdi+..]`), pas via un `ToFloat`.

---

## 7. Interfaces et socle

```csharp
public interface IToProtoConverter
{
    void Inject(ClientGlobalConfigDefinition clientGlobalConfig);
    object ToProto(object source);
    void UpdateDynamicConfig(DynamicGameConfig gameConfig,
        FrontServerIntegration frontServerIntegration, Cosmetics cosmetics);
}

public abstract class BaseToProto<TSource, TProto> : IToProtoConverter
{
    public abstract void Inject(ClientGlobalConfigDefinition clientGlobalConfig);
    public abstract void Inject(Cosmetics cosmetics);
    protected abstract TProto ToProto(TSource source);
    public abstract void UpdateDynamicConfig(DynamicGameConfig gameConfig,
        FrontServerIntegration frontServerIntegration, Cosmetics cosmetics);
}

public abstract class OverrideToProto<T, T1> : BaseToProto<T, T1>
{
    [SerializeReference] protected IToProtoConverter _baseConverter;   // 0x0
    protected override T1 ToProto(T source) { /* chaîne _baseConverter */ }
}
```

`GameDataConverter` : `GlobalConfigConverter`@`0x18`,
`AbilityConfigConverter`@`0x20`, `ArmiesConverter`@`0x28`,
`InitialActionConverter`@`0x30`.

---

## 8. Réimplémentation (convertisseur global, extrait)

```csharp
protected override GamePb.GlobalConfig ToProto(GlobalConfigDefinition def)
{
    var p = new GamePb.GlobalConfig();
    p.GameLength      = GameTimeConversion.FloatTimeToFixed64Time(def.GameLength);
    p.SupplyCapacity  = GameTimeConversion.FloatTimeToFixed64Time(def.SupplyCapacity);
    p.WorkerEntityType = def.WorkerUnitType.ToProto();          // IntKey -> uint
    p.HqEntityType     = def.HQUnitType.ToProto();
    p.ExpansionBuiltEntityType   = def.ExpansionBuiltUnitType.ToProto();
    p.ExpansionDormantEntityType = def.ExpansionDormantUnitType.ToProto();
    p.MaxQueuedCommands = def.MaxQueuedCommands;
    p.InheritLabelsToLingerVision = def.InheritLabelsToLingerVision;
    p.TimeUntilOutOfCombat = GameTimeConversion.FloatTimeToFixed64Time(def.TimeUntilOutOfCombat);
    p.OutOfCombat = ToProto(def.OutOfCombat);
    p.DeckConfig  = ToProto(def.DeckConfiguration);
    // ... champs restants (voir §3/§4/§5)
    return p;
}
```

---

## 9. Preuves

| Affirmation | Niveau | Preuve |
|---|---|---|
| temps float → fixed64 | prouvé | `0x183AFE3F0` |
| mapping unités/queues/overs | prouvé | `0x183DB25E0` (offsets) |
| `FromProto` 3 filtres | prouvé | `0x183E6F820` (`0x1817D11F0` x3) |
| overrides | prouvé | signatures `Dev*`/`FTUE*` |
| `GameDataConverter` 4 convertisseurs | prouvé | `GameDataConverter.cs` |

**État** : complet.

---

## 10. Voir aussi

- [`09_modele_entityconfig.md`](09_modele_entityconfig.md)
- [`services/06_global_config.md`](services/06_global_config.md)
- [`services/07_conversion_proto.md`](services/07_conversion_proto.md)
- [`fonctions/05_conversion_global.md`](fonctions/05_conversion_global.md)