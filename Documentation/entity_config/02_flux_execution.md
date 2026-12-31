# 02 — Flux d'exécution

**Rôle** : de l'asset `ScriptableObject` au protobuf, puis du protobuf au
runtime et aux valeurs calculées.

---

## 1. Vue d'ensemble

```text
[Assets ScriptableObject]
  GlobalConfigDefinition, ClientGlobalConfigDefinition,
  *Definition (quêtes, saisons, progression…)
        │
        ▼  (GameDataConverter / *ToProto)
[Protobuf GamePb]
  GlobalConfig, ServiceDataConfig, AbilityConfig, ArmyConfig, InputAction
        │  (envoi au serveur, persistance, persistance serveur)
        ▼
[Runtime Uncapped]
  GlobalConfig.FromProto(GamePb.GlobalConfig)              0x183E6F820
  EntityConfig.FromProto(GamePb.EntityConfig, StaticGameData) 0x183E6CB70
        │
        ▼
  EntityConfig.GetAttributeValue / GetActiveAbility / ...
  IEntityConfigFieldValueCalculator / IEntityConfigPredicate / ...
```

---

## 2. Conversion assets → protobuf

`GlobalConfigToProto.ToProto(GlobalConfigDefinition)` — `0x183DB25E0` :

```text
1. new GamePb.GlobalConfig()                      0x183943CA0
2. GameTimeConversion.FloatTimeToFixed64Time(f)   0x183AFE3F0  (temps float -> fixed64)
      gameLength, idleTime*, visionLingerTime, workerBuildTime, ...
3. IntKey<UnitType> -> uint  (WorkerEntityType, HqEntityType, ...)
4. ProtocolUtil + GenericLabelFilter.ToProto -> GamePb.LabelFilter
5. GlobalOutOfCombat -> GamePb.GlobalOutOfCombat
6. DeckConfig, CadenceRules x4, GameFilters, SuddenDeathRules[]
7. drapeaux booléens (IsFtueMode, AiAutoJoin, ...)
```

`DevGlobalConfigToProto.ToProto` (`0x183DB2FE0`) et
`FTUEGlobalConfigToProto.ToProto` (`0x183DB3090`) surchargent des champs précis
(`GameLengthOverride`, `StartingAmount*`, `SupplyCapacity`, ...).

`GameDataConverter` porte 4 convertisseurs (`GlobalConfigConverter`,
`AbilityConfigConverter`, `ArmiesConverter`, `InitialActionConverter`) et leurs
listes de types (`GetGlobalConfigTypeList` `0x183E18130`,
`GetAbilityConfigTypeList` `0x183E18170`, `GetArmyConfigTypeList` `0x183E181B0`,
`GetInitialActionsConfigTypeList` `0x183E181F0`).

`ServiceDataConfigDefinition.ToProto()` (`0x183E14C20`) agrège les configs de
service (progression, quêtes, régions, social, sondages, IA, rotation d'unités).

---

## 3. Conversion protobuf → runtime

### 3.1 `EntityConfig.FromProto(proto, staticGameData)` — `0x183E6CB70`

```text
1. copie les champs proto :
      proto.EntityType          -> UnitType
      proto.UnitRadius          -> UnitRadius
      proto.SupplyCost          -> SupplyCost
      proto.VisionRange         -> VisionRange
      proto.LeaderPriority      -> LeaderPriority
      proto.Selectable/Targetable
      proto.OverrideActivationTime, TurnSpeed, FowPersistence, DeckSlotFlags
2. UnitPlacementRules (radius / overrideActivationTime ...)
3. Labels[] (proto.RepeatedField<uint>) -> IntKey<EntityLabel>[]
   + construction du LabelSet (SparseSet)      // via StaticTables
4. Attributes : proto.EntityAttribute -> GameAttribute[] (type + value)
5. Abilities : proto.RepeatedField<uint> -> AbilityConfig[]
      StaticTables.GetAbilityConfig(uint)     0x183E722D0
6. AttackConfig.FromProto(proto.AttackConfig, staticGameData)  0x1837AFAD0
7. si unit type introuvable :
      Debug.LogWarning("unit type id {0} not found - perhaps mainline server
      has a new version? Elements of {1} and {2} are ...")
```

### 3.2 `GlobalConfig.FromProto(proto)` — `0x183E6F820`

Appelle `GenericLabelFilter.FromProto` (`0x1817D11F0`) **3 fois** :
`IncludeInSelectAllArmy`, `ImmobileFilter`, `FlyingFilter`, puis copie les
champs scalaires.

---

## 4. Lecture des valeurs — `EntityConfig`

| Méthode | VA | Comportement prouvé |
|---|---|---|
| `GetAttributeValue(AttributeType)` | `0x183E6DD90` | parcourt `Attributes` (`+0x50`), renvoie `value` (`+0x14`) du `GameAttribute` dont `type` (`+0x10`) == demandé ; sinon `0` |
| `TryGetAttributeValue(AttributeType, out float)` | `0x183E6DDF0` | idem mais `out` + bool |
| `IsValidInBuildReleaseForSlot(DeckSlotFlags)` | `0x183E6DE60` | `(DeckSlotFlags & slotType) == slotType` puis résolution `StaticTables` par `UnitType` |
| `GetActiveAbility()` | `0x183E6DEE0` | parcourt `Abilities` (`+0x80`), filtre par `abilityGroup` (`+0x10`), résout `ActiveAbilityGroup` |
| `GetActiveAbilityGroups()` | `0x183E6E150` | itère `Abilities`, filtre par `AbilityGroup` |
| `get_LabelSet` | `0x1807049A0` | renvoie le `SparseSet` de labels mis en cache |

---

## 5. Évaluation des valeurs et prédicats

```text
IEntityConfigFieldValueCalculator.GetValue(entity) -> float
    EntityConfigAttributeFieldValue   : attribut typé (_attributeType)
    EntityConfigAttackDpsFieldValue   : agrégation des abilities d'attaque
    EntityConfigAttackRangeFieldValue : AttackConfig.TargetAbilityConstraint.Range

IEntityConfigPredicate.PassesCondition(entity) -> bool
    EntityConfigAlwaysFailsPredicate        : false
    EntityConfigCanTargetLabelPredicate     : TargetFilter vs _mustTargetLabels/_cannotTargetLabels
    EntityConfigHasLabelPredicate           : _labels + PassCriteria
    EntityConfigDoesBonusDamageToLabelPredicate : bonus dégâts > 0
    EntityConfigDoesSplashDamagePredicate   : AttrSplashDamageRadius > 0

IEntityConfigValueModifier.ModifyValue(entity, value) -> float
    EntityConfigConditionalValueMultiplier  : if condition then value *= _multiply
    EntityConfigPerCostValueModifier        : value /= (primary + secondary)
    EntityConfigPerSupplyValueModifier      : value /= supplyCost

IEntityConfigRangeModifier.ModifyRange(entity, range) -> int
    EntityConfigOverrideUnitRange           : si UnitType == _unitType -> _overrideRange
```

Détails et adresses : [`10_valeurs_calculees_et_predicats.md`](10_valeurs_calculees_et_predicats.md).

---

## 6. Table de prédicats

`EntityConfigPredicateTable : IntTable<EntityConfigPredicateElement, ...>`
(`[CreateAssetMenu]`) mappe un id (`uint`) vers un `EntityConfigPredicateElement`
(`Name`@`0x18`, `Predicate` (`IEntityConfigPredicate`, `[SerializeReference]`)@`0x20`).

`EntityConfigPredicateElement.GetName()` — `0x183E1CA80` : renvoie `Name`.

---

## 7. Ordre d'initialisation (déduit des appels, prouvé)

```text
1. chargement des assets (GlobalConfigDefinition, ServiceDataConfigDefinition,
   *Definition)
2. GameDataConverter + *ToProto -> GamePb.* (envoi au serveur)
3. le client reçoit GamePb.EntityConfig / GamePb.GlobalConfig
4. EntityConfig.FromProto / GlobalConfig.FromProto (StaticTables requis)
5. lecture runtime : GetAttributeValue, GetActiveAbility, IsValid…
```

`EntityConfig.FromProto` **exige** `StaticGameData` : sans tables chargées, les
abilities et labels ne peuvent pas être résolus (warning « mainline server has a
new version? »).

---

## 8. Voir aussi

- [`09_modele_entityconfig.md`](09_modele_entityconfig.md)
- [`12_conversion_config.md`](12_conversion_config.md)
- [`fonctions/README.md`](fonctions/README.md)