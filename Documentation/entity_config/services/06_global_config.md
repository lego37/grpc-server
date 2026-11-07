# services/06 — Configuration globale

**Namespace** : `Uncapped` / `GamePb`. **État** : **complet**. **Types** : 4.

| Type | Namespace | Base | Rôle |
|---|---|---|---|
| `GlobalConfigDefinition` | `Uncapped` | `ScriptableObject` | asset de configuration de partie |
| `ClientGlobalConfigDefinition` | `Uncapped` | `ScriptableObject` | asset de configuration **client** |
| `GlobalConfig` | `Uncapped` | class | configuration runtime |
| `GlobalConfig` | `GamePb` | message protobuf | DTO de transport |

---

## `GlobalConfigDefinition`

43 champs (`0x18`–`0xE8`) : voir
[`../12_conversion_config.md`](../12_conversion_config.md) §4.
`FromProto` n'existe pas (c'est une source) ; conversion via
`GlobalConfigToProto.ToProto`.

## `ClientGlobalConfigDefinition`

57 champs (`0x18`–`0x1A0`) : couleurs d'armée, retailers, groupes de capacités,
slots cosmétiques, `ProvingGrounds`, `UnitSlotClientConfig`,
`UnitCounterClientConfig`, `DamageModifierDisplayConfig`, `RecommendedDecks`, ...

Points d'entrée : `DeathRagdollPercentage` (`get_DeathRagdollPercentage`),
`SelectionVisualConfig`.

## `GlobalConfig` (runtime)

23 champs (`0x10`–`0x80`) : voir
[`../12_conversion_config.md`](../12_conversion_config.md) §6.

| Méthode | VA |
|---|---|
| `FromProto(GamePb.GlobalConfig)` | `0x183E6F820` |
| `GlobalConfig(GlobalConfig)` (copie) | — |

`FromProto` appelle `GenericLabelFilter.FromProto` (`0x1817D11F0`) pour
`IncludeInSelectAllArmy`, `ImmobileFilter`, `FlyingFilter`.

## `GamePb.GlobalConfig`

47 champs / `FieldNumber` 1–50 : voir
[`../12_conversion_config.md`](../12_conversion_config.md) §5. Temps `long`
fixed64, `DeckConfig`, `CadenceRules`, `GameFilters`, `GlobalOutOfCombat`,
`RepeatedField<SuddenDeathRules>`.

---

## Réimplémentation

```csharp
public class GlobalConfig
{
    public int GameLength;                       // 0x10
    public int PregameCountdownLength;           // 0x14
    public int BalanceOfPowerLength;             // 0x18
    public IntKey<UnitType> HQUnitType;          // 0x1C
    public IntKey<UnitType> ExpansionBuiltUnitType;    // 0x20
    public IntKey<UnitType> ExpansionDormantEntityType; // 0x24
    public IntKey<UnitType> WorkerEntityType;    // 0x28
    public LabelFilter IncludeInSelectAllArmy;   // 0x30
    public LabelFilter ImmobileFilter;           // 0x38
    public LabelFilter FlyingFilter;             // 0x40
    public DeckConfiguration DeckConfiguration;  // 0x48
    // ... cadences, commandes, booléens
    public void FromProto(GamePb.GlobalConfig p)
    {
        GameLength = (int)p.GameLength;              // [rsi+0x10] = low32 [rdi+0xC0]
        // PregameCountdownLength = (int)p.GameStartShowDecksLength  (0xE0)
        // BalanceOfPowerLength  = (int)p.BalanceOfPowerLength       (0xD0)
        // HQUnitType / Expansion* / WorkerEntityType = IntKey(proto uint)
        // IncludeInSelectAllArmy.FromProto(p.GameFilters.IncludeInSelectAllArmy)
        // ImmobileFilter.FromProto(...) ; FlyingFilter.FromProto(...)
        MaxQueuedCommands = p.MaxQueuedCommands;
        SupplyCapacity = (int)p.SupplyCapacity;
        HideGameClock = p.HideGameClock;
        IsFtueMode = p.IsFtueMode;
        AIAutoJoin = p.AiAutoJoin;
        ShowDynamicTutorial = p.ShowDynamicTutorial;
        AllowDualResearch = p.AllowDualResearch;
    }
}
```

## Preuves

| Affirmation | Niveau | Preuve |
|---|---|---|
| champs/offsets | prouvé | `_entityconfig_api.txt` |
| `FromProto` 3 filtres | prouvé | `0x183E6F820` |
| `ClientGlobalConfigDefinition` 57 champs | prouvé | table `01_cartographie_stack` |

**État** : complet.

---

## Voir aussi

- [`../12_conversion_config.md`](../12_conversion_config.md)
- [`07_conversion_proto.md`](07_conversion_proto.md)