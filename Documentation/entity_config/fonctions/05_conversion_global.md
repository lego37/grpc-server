# fonctions/05 — Conversion globale

**Rôle** : prouver `GlobalConfigToProto.ToProto` et `GlobalConfig.FromProto`.
**État** : **complet**.

---

## 1. `GlobalConfigToProto.ToProto` — `0x183DB25E0`

```text
new GamePb.GlobalConfig()                         0x183943CA0
GameTimeConversion.FloatTimeToFixed64Time(f)      0x183AFE3F0
    pour gameLength, idleTime*, visionLingerTime, workerBuildTime,
    timeUntilOutOfCombat, hqFundBaseMultiplier, ...
IntKey<UnitType> -> uint :
    [rdi+0x60] = [rbp+0x20]   (WorkerEntityType)
    [rdi+0x98] = [rbp+0x24]   (HqEntityType)
    [rdi+0x78] = [rbp+0x28]   (ExpansionBuiltEntityType)
    [rdi+0x7c] = [rbp+0x2c]   (ExpansionDormantEntityType)
directs :
    [rdi+0x110] = [rbp+0x48]  (MaxQueuedCommands)
    [rdi+0x88] = al           (InheritLabelsToLingerVision)
ProtocolUtil + GenericLabelFilter.ToProto  -> GamePb.LabelFilter
GlobalOutOfCombat (TypeInfo 0x186B34208)   -> proto
DeckConfig (TypeInfo 0x186AE13A0)          -> proto
```

## 2. `GlobalConfig.FromProto` — `0x183E6F820`

Appelle `GenericLabelFilter.FromProto` (`0x1817D11F0`) **3 fois** :
`IncludeInSelectAllArmy`, `ImmobileFilter`, `FlyingFilter`, puis copie les
champs scalaires (conversion `Fixed64` → `float`).

## 3. `GameTimeConversion.FloatTimeToFixed64Time` — `0x183AFE3F0`

Convertit un temps `float` (secondes) en `long` fixed64 pour le proto.
Primitives : `Fixed64.FromFloat` / `Fixed64.ToFloat`.

## 4. `EntityConfig.GetActiveAbility` — `0x183E6DEE0`

Parcourt `Abilities` (`+0x80`), filtre sur `abilityGroup` (`+0x10`), résout
`ActiveAbilityGroup` via `StaticTables`.

## 5. `EntityConfig.IsValidInBuildReleaseForSlot` — `0x183E6DE60`

`(DeckSlotFlags & slot) == slot` puis résolution par `UnitType`.

## 6. Réimplémentation

Voir [`../12_conversion_config.md`](../12_conversion_config.md) §8.

## 7. Preuves

| Affirmation | Niveau | Preuve |
|---|---|---|
| temps float → fixed64 | prouvé | `0x183AFE3F0` |
| mapping unités/queues | prouvé | `0x183DB25E0` |
| `FromProto` 3 filtres | prouvé | `0x183E6F820` |
| `(flags & slot)==slot` | prouvé | `0x183E6DE60` |

**État** : complet.

---

## 8. Voir aussi

- [`../12_conversion_config.md`](../12_conversion_config.md)
- [`../services/07_conversion_proto.md`](../services/07_conversion_proto.md)