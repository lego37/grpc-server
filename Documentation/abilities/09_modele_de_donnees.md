# 09 — Modèle de données

**Rôle** : décrire la hiérarchie `AbilityDefinition` → `AbilityConfig` → proto
et les données partagées (coûts, prérequis, charges).

---

## 1. `AbilityDefinition` (asset, abstraite)

`ScriptableObject`, champs communs (`DiffableCs` + offsets) :

| Offset | Champ | Type | Rôle |
|---:|---|---|---|
| `+0x18` | `_showSecondaryGroup` | bool | affichage |
| `+0x19` | `_showGroup` | bool | affichage |
| `+0x1A` | `_showResourceCost` | bool | affichage |
| `+0x1B` | `_showPrerequisite` | bool | affichage |
| `+0x1C` | `_showCharges` | bool | affichage |
| `+0x1D` | `_delayable` | bool | cast différé |
| `+0x20` | `_resourceCost` | `ResourceCost` | coût |
| `+0x28` | `_prerequisite` | `Prerequisite` | tech requise |
| `+0x30` | `_charges` | `Charges` | charges/cooldown |
| `+0x38` | `_group` | `AbilityGroup` | groupe principal |
| `+0x40` | `_secondaryGroup` | `AbilityGroup` | groupe secondaire |

Méthodes : `ToProto()` (virtuelle, `0x1837AF4D0`), getters.

Sous-classes (24) : `AttackAbilityDefinition`, `ApplyStatusEffectAbilityDefinition`,
`AttachUnitArmyAbilityDefinition`, `BuildExpansionAbilityDefinition`,
`BuildUnitFromDeckAbilityDefinition`, `ContinuesAreaDamageAbility`,
`DespawnAbility`, `EnterTargetAbilityDefinition`, `GrantImmunityArmyAbilityDefinition`,
`GrantModifierArmyAbilityDefinition`, `HoldPositionAbilityDefinition`,
`LoadTargetAbilityDefinition`, `MoveAbilityDefinition`, `PerformActionAbilityDefinition`,
`RallyPointAbilityDefinition`, `SelfDestructAbilityDefinition`,
`SelfDestructDeniedAbilityDefinition`, `SetupAbilityDefinition`,
`SpawnWorkerAbilityDefinition`, `UnloadAbilityDefinition`,
`UpgradeTechBuildingAbilityDefinition`, `WorkerAbilityDefinition`.

Champs propres (exemples) :

| Type | Champs spécifiques |
|---|---|
| `ApplyStatusEffectAbilityDefinition` | `_statusEffects` `IntKey<StatusEffect>[]` `+0x48`, `_eventData` `IUnitEventData` `+0x50` |
| `BuildUnitFromDeckAbilityDefinition` | `_deckSlot` `Slot` `+0x48` (`SpawnLocationTag = "SpawnLocation"`) |
| `EnterTargetAbilityDefinition` | `_targetAbilityConstraint` `+0x48`, `_loadSize` int `+0x50` |
| `LoadTargetAbilityDefinition` | `_whileContainingModifier` `+0x48`, `_targetAbilityConstraint` `+0x50`, `_loadCapacity` int `+0x58` |
| `PerformActionAbilityDefinition` | `_targetAbilityConstraint` `+0x48`, `PerformTime`/`PerformArc` `+0x50`/`+0x54`, `PerformActions[]` `+0x58`, 4 tableaux de modificateurs `+0x60..+0x78` |
| `SetupAbilityDefinition` | `_setupTime` `+0x48`, 4 tableaux de modificateurs `+0x50..+0x68` |
| `UnloadAbilityDefinition` | `_unloadRange` `+0x48`, `_unloadDelay` `+0x4C` |
| `UpgradeTechBuildingAbilityDefinition` | `_building` `+0x48`, `_tier` `+0x4C`, `_researchTime` `+0x50` |
| `ContinuesAreaDamageAbility` | `TargetAbilityConstraint` `+0x48`, `DamagePerSecond` `+0x50`, `PulseTimeGap` `+0x54`, `AllowStacking` `+0x58` |
| `AttachUnitArmyAbilityDefinition` | `_unit` `IntKey<UnitType>` `+0x48`, `_targetFilter` `LabelFilter` `+0x50` |
| `GrantImmunityArmyAbilityDefinition` | `_immunityTargetFilter` `+0x48` |
| `GrantModifierArmyAbilityDefinition` | `_modifier` `+0x48`, `_modifierTargetFilter` `+0x50` |
| `DespawnAbility` | `TimeToDespawn` `+0x48` |

---

## 2. `AbilityConfig` (runtime)

Champs de base :

| Offset | Champ | Type |
|---:|---|---|
| `+0x10` | `_resourceCost` | `ResourceCost` |
| `+0x18` | `_prerequisite` | `Prerequisite` |
| `+0x20` | `_charges` | `Charges` |
| `+0x28` | `<TargetAbilityConstraint>` | `TargetAbilityConstraintConfig` |
| `+0x30` | `Delayable` | bool |
| `+0x34` | `Key` | `IntKey<Ability>` |
| `+0x38` | `_unitLabelCache` | `UnitLabelCache` |

Méthodes clés :

| Méthode | VA |
|---|---|
| `CreateAbilityByType(AbilityOneofCase, Simulation)` | `0x183E6B150` |
| `FromProto(AbilityConfig, StaticGameData)` | `0x183E6B810` |
| `GetResourceCost(armyId)` / `GetPrerequisite` / `GetCharges` / `GetSupplyCost` | `0x180717FA0` / `0x18070F380` / `0x1806EA1F0` / `0x18090FD70` |
| `MetCost(resources, armyId)` / `MetCost(..., out)` | `0x183E6BA80` / `0x183E6BB90` |
| `CanCast(buffers, entityId)` / `CanCast(..., armyId)` | `0x183E6BCC0` / `0x183E6BEE0` |

Sous-classes : `AttackAbilityConfig`, `ApplyStatusEffectsAbilityConfig`,
`BuildExpansionAbilityConfig`, `CreateUnitFromDeckAbilityConfig`,
`EnterTargetAbilityConfig`, `LoadTargetAbilityConfig`, `MoveAbilityConfig`,
`PerformActionAbilityConfig`, `SelfDestructAbilityConfig`,
`SelfDestructDeniedAbilityConfig`, `UpgradeTechBuildingAbilityConfig`.

---

## 3. Proto `AbilityConfig` (oneof) — correspondance

Un **oneof** `ability` sélectionne le type. Champs communs + numéros :

| Numéro | Champ | Type |
|---:|---|---|
| 1 | `canExecuteImmediately` | bool |
| 2 | `resourceCost` | `ResourceCost` |
| 3 | `prerequisite` | `Prerequisite` |
| 4 | `charges` | `Charges` |
| 5 | `optionalTargetAbilityConstraint` | `TargetAbilityConstraint` |
| 6 | `delayable` | bool |
| 7 | `executeImmediately` | bool |
| 8 | `key` | uint |

Aptitudes du oneof (numéro → message → classe runtime) :

| # | Proto | Classe runtime |
|---:|---|---|
| 10 | `MoveAbility` | `MoveAbilityConfig` |
| 11 | `AttackAbility` | `AttackAbilityConfig` |
| 12 | `ApplyStatusEffectsAbility` | `ApplyStatusEffectsAbilityConfig` |
| 13 | `HoldPositionAbility` | — |
| 14 | `UpgradeAbility` | `UpgradeTechBuildingAbilityConfig` |
| 15 | `RallyPointAbility` | — |
| 16 | `PatrolAbility` | — |
| 17 | `SpawnWorkerAbility` | — |
| 18 | `WorkerAbility` | — |
| 19 | `BuildExpansionAbility` | `BuildExpansionAbilityConfig` |
| 20 | `SetupAbility` | — |
| 21 | `LoadtargetAbility` | `LoadTargetAbilityConfig` |
| 22 | `EntertargetAbility` | `EnterTargetAbilityConfig` |
| 23 | `UnloadAbility` | — |
| 24 | `SelfDestructAbility` | `SelfDestructAbilityConfig` |
| 25 | `CreateUnitFromDeckAbility` | `CreateUnitFromDeckAbilityConfig` |
| 26 | `PerformActionAbility` | `PerformActionAbilityConfig` |
| 27 | `ContinuesAreaDamageAbility` | — |
| 28 | `DespawnAbility` | — |
| 29 | `CancelDelayedCommandAbility` | — |
| 30 | `SelfDestructDeniedAbility` | `SelfDestructDeniedAbilityConfig` |
| 31 | `AttachUnitArmyAbility` | — |
| 32 | `GrantImmunityArmyAbility` | — |
| 33 | `GrantModifierArmyAbility` | — |

Preuve : `_abilities_protos.txt` (`AbilityConfig`) + `AbilityConfig.cs`
(`AbilityOneofCase`).

---

## 4. Données partagées

### 4.1 `ResourceCost` (classe, `Uncapped`)

| Offset | Champ | Type |
|---:|---|---|
| `+0x10` | `_healthPercent` | float |
| `+0x14` | `_primaryResource` | int |
| `+0x18` | `_secondaryResource` | int |

Constantes : `PrimaryResourceMax = SecondaryResourceMax = 10000`.
Proto `ResourceCost` : `healthPercent` 1, `primaryResource` 2,
`secondaryResource` 3 (`long`).

### 4.2 `Charges` (classe, `Uncapped`)

| Offset | Champ | Type | Contrainte |
|---:|---|---|---|
| `+0x10` | `_maxNumberOfCharges` | int | `[Range(0,10)]` |
| `+0x14` | `_startingNumberOfCharges` | int | `[Range(0,10)]` |
| `+0x18` | `_chargeCooldownTime` | float | `[Range(0,1000)]` |
| `+0x1C` | `_useLifetimeLimit` | bool | — |
| `+0x20` | `_lifetimeRecharges` | int | `[Range(0,1000)]` |

Proto `Charges` : `maxAmount` 1, `startCount` 2, `cooldown` 3,
`lifetimeMaxRecharges` 4.

### 4.3 `Prerequisite` (classe, `Uncapped`)

| Offset | Champ | Type |
|---:|---|---|
| `+0x10` | `_requiredFilter` | `LabelFilter` |
| `+0x18` | `_techBuilding` | `TechBuilding` |
| `+0x1C` | `_techTier` | `TechTier` |

Proto `Prerequisite` : `techBuilding` 1, `techTier` 2, `labelFilter` 3.

### 4.4 `LabelFilter` / `GenericLabelFilter<T>`

`LabelFilter : GenericLabelFilter<EntityLabel>`. Utilisé par `Prerequisite`,
`TargetAbilityConstraint`, `AttackModifier`, `ModifierConfig`.

---

## 5. `AbilityDefinitionToProto`

| Méthode | VA |
|---|---|
| `ToProto(AbilityDefinition)` (virtuelle) | `0x1837AF4D0` (base) |

Chaque sous-classe surcharge `ToProto` et remplit le champ oneof correspondant
(ex. `ApplyStatusEffectAbilityDefinition.ToProto` `0x1837AF680`).

---

## 6. Voir aussi

- [`10_assets_et_chargement.md`](10_assets_et_chargement.md)
- [`annexes/protos.md`](annexes/protos.md)
- [`14_aptitudes_specifiques.md`](14_aptitudes_specifiques.md)