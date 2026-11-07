# services/02 — Configs runtime (`AbilityConfig`)

**Namespace** : `Uncapped`. **État** : **complet**.
Champs de base : [`../09_modele_de_donnees.md`](../09_modele_de_donnees.md) §2.

| Type | Champs propres (offset) | Rôle |
|---|---|---|
| `AbilityConfig` | `_resourceCost`@0x10, `_prerequisite`@0x18, `_charges`@0x20, `<TargetAbilityConstraint>`@0x28, `Delayable`@0x30, `Key`@0x34, `_unitLabelCache`@0x38 | base |
| `ApplyStatusEffectsAbilityConfig` | `StatusEffects`@0x40 | statuts à appliquer |
| `AttackAbilityConfig` | — | `ExcludesSelf` |
| `BuildExpansionAbilityConfig` | — | `CanCast` spécifique (`0x183E6C770`) |
| `CreateUnitFromDeckAbilityConfig` | `<DeckSlot>`@0x40, `_simPlayers`@0x48, `_staticGameData`@0x50 | unité du deck |
| `EnterTargetAbilityConfig` | — | `ExcludesSelf` |
| `LoadTargetAbilityConfig` | — | `ExcludesSelf` |
| `MoveAbilityConfig` | — | `ExcludesSelf` |
| `PerformActionAbilityConfig` | `_performSummonUnit`@0x40, `_staticGameData`@0x48 | action |
| `SelfDestructAbilityConfig` | — | auto-destruction |
| `SelfDestructDeniedAbilityConfig` | — | idem |
| `UpgradeTechBuildingAbilityConfig` | `TechBuilding`@0x40, `TechTier`@0x44, `ResearchTime`@0x48, `_simPlayers`@0x50, `_staticGameData`@0x58 | upgrade tech |
| `AbilityDefinitionToProto` | — | `ToProto(AbilityDefinition)` (`0x1837AF4D0`) |

---

## Méthodes clés (`AbilityConfig`)

| Méthode | VA |
|---|---|
| ctor `(UnitLabelCache)` | `0x183E6B600` |
| `CreateAbilityByType(AbilityOneofCase, Simulation)` | `0x183E6B150` |
| `FromProto(AbilityConfig, StaticGameData)` | `0x183E6B810` |
| `GetResourceCost` / `GetPrerequisite` / `GetCharges` / `GetSupplyCost` | `0x180717FA0` / `0x18070F380` / `0x1806EA1F0` / `0x18090FD70` |
| `MetCost(resources, armyId)` / `(…, out)` | `0x183E6BA80` / `0x183E6BB90` |
| `CanCast(buffers, entityId)` / `(…, armyId)` | `0x183E6BCC0` / `0x183E6BEE0` |
| `get/set_TargetAbilityConstraint` | `0x1806F9FE0` / `0x1806F9FF0` |

---

## Comportements prouvés

### `CreateAbilityByType`

Instancie la classe runtime à partir du `AbilityOneofCase` du proto
(`0x183E6B150`). C'est le pendant de `Define` des sous-classes : ajouter une
aptitude = ajouter un `case` ici **et** une sous-classe.

### `FromProto`

`0x183E6B810` : remplit coûts, prérequis, charges et contrainte de ciblage ;
`ApplyStatusEffectsAbilityConfig.FromProto` (`0x1837AF880`) remplit la liste de
statuts ; `CreateUnitFromDeckAbilityConfig.FromProto` résout l'EntityConfig.

### `CanCast`

`0x183E6BEE0` : charges (`SimAbilityCharge`) puis tech (`TryGetArmyTechInfo`
`0x183C6F480`). Voir [`../12_couts_charges_et_cooldowns.md`](../12_couts_charges_et_cooldowns.md).

### `MetCost`

Retourne `primary && secondary` ; la supply est stockée mais non incluse
(`0x183E6BB90`).

---

## Différence définition ↔ config

| Aspect | `AbilityDefinition` (asset) | `AbilityConfig` (runtime) |
|---|---|---|
| cycle | authoring / chargement | partie |
| données | champs `[SerializeField]` | champs remplis par `FromProto` |
| références | assets (`AbilityGroup`, `LabelFilter`) | `IntKey`/objets résolus via `StaticGameData` |
| coût | `ResourceCost` asset | `ResourceCost` runtime (`GetResourceCost(armyId)`) |

---

## Preuves

| Affirmation | Niveau | Preuve |
|---|---|---|
| champs/offsets | prouvé | `_abilities_api.txt` |
| `CreateAbilityByType` / `FromProto` | prouvé | `0x183E6B150` / `0x183E6B810` |
| `MetCost` | prouvé | `0x183E6BB90` |

**État** : complet.

---

## Voir aussi

- [`01_ability_definitions.md`](01_ability_definitions.md)
- [`../12_couts_charges_et_cooldowns.md`](../12_couts_charges_et_cooldowns.md)
- [`../annexes/protos.md`](../annexes/protos.md)