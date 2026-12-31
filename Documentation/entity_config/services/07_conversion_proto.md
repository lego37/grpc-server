# services/07 — Conversion protobuf

**Namespace** : `Uncapped`. **État** : **complet**. **Types** : 15.

| Type | Base | Champs (offset) | Cible |
|---|---|---|---|
| `IToProtoConverter` | interface | — | contrat |
| ``BaseToProto`2`` | `IToProtoConverter` | — | socle |
| ``OverrideToProto`2`` | `BaseToProto<T,T1>` | `_baseConverter`@`0x0` | chaînage |
| `GameDataConverter` | `ScriptableObject` | `GlobalConfigConverter`@`0x18`, `AbilityConfigConverter`@`0x20`, `ArmiesConverter`@`0x28`, `InitialActionConverter`@`0x30` | point d'entrée |
| `GlobalConfigToProto` | `BaseToProto<GlobalConfigDefinition, GamePb.GlobalConfig>` | `AiAutoJoin`@`0x10`, `ShowDynamicTutorial`@`0x11`, `AllowSkippingPregameCountdown`@`0x12`, `Player0AlwaysWinBalanceOfPower`@`0x13` | `GamePb.GlobalConfig` |
| `DevGlobalConfigToProto` | `OverrideToProto<...>` | `GameLengthOverride`@`0x18`, `StartingAmountPrimaryResource`@`0x1C`, `StartingAmountSecondaryResource`@`0x20` | `GamePb.GlobalConfig` |
| `FTUEGlobalConfigToProto` | `OverrideToProto<...>` | `GameLengthOverride`@`0x18`, `StartingAmount*`@`0x1C`/`0x20`, `SupplyCapacity`@`0x24`, `HqHealthIncreasePerSupply`@`0x28`, `WorkerBuildTime`@`0x2C`, `CallForHelpDistance`@`0x30`, `MaxFollowDistance`@`0x34` | `GamePb.GlobalConfig` |
| `AbilityDefinitionToProto` | `BaseToProto<AbilityDefinition, GamePb.AbilityConfig>` | — | `GamePb.AbilityConfig` |
| `ArmyToProto` | `BaseToProto<ArmySetup, GamePb.ArmyConfig>` | — | `GamePb.ArmyConfig` |
| `FTUEArmyToProto` | `OverrideToProto<...>` | `_clientGlobalConfig`@`0x18`, `PlayerDeck`@`0x20`, `PlayerCosmetics`@`0x28`, `EnemyPlayerName`@`0x30`, `EnemyDeck`@`0x38`, `EnemyCosmetics`@`0x40` | `GamePb.ArmyConfig` |
| `FTUEOneVsOneArmyToProto` | `OverrideToProto<...>` | `_clientGlobalConfig`@`0x18`, `Deck`@`0x20`, `AIName`@`0x28`, `EnemyCosmetics`@`0x30`, `EnemyDeck`@`0x38`, `EnemyAIProfile`@`0x40` | `GamePb.ArmyConfig` |
| `InitialActionToProto` | `BaseToProto<InitialUnitSetup, GamePb.InputAction>` | — | `GamePb.InputAction` |
| `FTUEInitialActionToProto` | `OverrideToProto<...>` | `TotalFundTimeInMin`@`0x18` | `GamePb.InputAction` |
| `UnitDamageTestToProto` | `OverrideToProto<...>` | `AttackerHealthMultipler`@`0x10` | `GamePb.ArmyConfig` |
| `AISmokeTestTwoVsTwoArmyToProto` | `OverrideToProto<...>` | `_clientGlobalConfig`@`0x18`, `Deck`@`0x20`, `AIProfile`@`0x28` | `GamePb.ArmyConfig` |

---

## `IToProtoConverter`

```csharp
void Inject(ClientGlobalConfigDefinition clientGlobalConfig);
object ToProto(object source);
void UpdateDynamicConfig(DynamicGameConfig gameConfig,
    FrontServerIntegration frontServerIntegration, Cosmetics cosmetics);
```

## `BaseToProto<T, T1>`

```csharp
public abstract class BaseToProto<T, T1> : IToProtoConverter
{
    public abstract void Inject(ClientGlobalConfigDefinition clientGlobalConfig);
    public abstract void Inject(Cosmetics cosmetics);
    protected abstract T1 ToProto(T source);
    public abstract void UpdateDynamicConfig(DynamicGameConfig gameConfig,
        FrontServerIntegration frontServerIntegration, Cosmetics cosmetics);
    object IToProtoConverter.ToProto(object source) => ToProto((T)source);
}
```

## `OverrideToProto<T, T1>`

```csharp
[SerializeReference] protected IToProtoConverter _baseConverter;   // 0x0
protected override T1 ToProto(T source)
{
    var list = GetConverterList();   // récupère les convertisseurs
    var cfg = (T1)_baseConverter.ToProto(source);
    // surcharges spécifiques
    return cfg;
}
```

## VA clés

| Méthode | VA |
|---|---|
| `GlobalConfigToProto.ToProto` | `0x183DB25E0` |
| `DevGlobalConfigToProto.ToProto` | `0x183DB2FE0` |
| `FTUEGlobalConfigToProto.ToProto` | `0x183DB3090` |
| `GameDataConverter.GetGlobalConfigTypeList` | `0x183E18130` |
| `GameDataConverter.GetAbilityConfigTypeList` | `0x183E18170` |
| `GameDataConverter.GetArmyConfigTypeList` | `0x183E181B0` |
| `GameDataConverter.GetInitialActionsConfigTypeList` | `0x183E181F0` |

## Réimplémentation (convertisseur)

```csharp
public sealed class MyToProto : BaseToProto<MyDefinition, GamePb.MyConfig>
{
    public override void Inject(ClientGlobalConfigDefinition c) { }
    public override void UpdateDynamicConfig(DynamicGameConfig g,
        FrontServerIntegration s, Cosmetics c) { }
    protected override GamePb.MyConfig ToProto(MyDefinition source)
        => new GamePb.MyConfig { /* mapping */ };
}
```

## Preuves

| Affirmation | Niveau | Preuve |
|---|---|---|
| `GameTimeConversion.FloatTimeToFixed64Time` | prouvé | `0x183AFE3F0` |
| `GlobalConfigToProto.ToProto` | prouvé | `0x183DB25E0` |
| overrides `Dev`/`FTUE` | prouvé | signatures |
| `GameDataConverter` 4 convertisseurs + listes | prouvé | `GameDataConverter.cs` + VA |

**État** : complet.

---

## Voir aussi

- [`../12_conversion_config.md`](../12_conversion_config.md)
- [`../fonctions/05_conversion_global.md`](../fonctions/05_conversion_global.md)