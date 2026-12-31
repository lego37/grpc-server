# 14 — Aptitudes spécifiques

**Rôle** : fiche par aptitude concrète (`AbilityDefinition` / `AbilityConfig` /
proto), avec ses champs et son oneof.

Toutes héritent des champs communs de `AbilityDefinition`
([`09_modele_de_donnees.md`](09_modele_de_donnees.md) §1). Seuls les champs
**propres** sont listés. Les messages protobuf vides (marqueurs de type)
n'ajoutent aucune donnée.

---

## 1. `AttackAbilityDefinition` / `AttackAbilityConfig` / `AttackAbility`

- Proto `AttackAbility` : **vide** (marqueur, champ 11).
- `AttackAbilityConfig.get_ExcludesSelf` (`0x…`) → la cible ne peut pas être
  soi-même (`ITargetAbility.ExcludesSelf`).
- Données d'attaque : `GamePb.AttackConfig` (associé à l'unité) —
  `allowWhileMoving` 1, `warmUpTime` 2, `firingArcHalfAngle` 3,
  `projectileData` 4, `selfDestruct` 5, `upgrades` 6, `secondaryWeaponData` 7,
  `targetAbilityConstraint` 8, `targetPriorityFiltersKey` 9,
  `splashDamageFilter` 10.
- `AttackAbilityUpgrade` : `prerequisite` 1, `attackModifierKey` 2.

## 2. `MoveAbilityDefinition` / `MoveAbilityConfig`

- Proto `MoveAbility` : **vide** (champ 10).
- `MoveAbilityConfig.get_ExcludesSelf` → oui.

## 3. `HoldPositionAbilityDefinition`

- Proto `HoldPositionAbility` : **vide** (champ 13).

## 4. `RallyPointAbilityDefinition`

- Proto `RallyPointAbility` : **vide** (champ 15).

## 5. `BuildExpansionAbilityDefinition` / `BuildExpansionAbilityConfig`

- Proto `BuildExpansionAbility` : **vide** (champ 19).
- `BuildExpansionAbilityConfig.CanCast(buffers, entityId, armyId)` (`0x183E6C770`)
  ajoute une condition (expansion) avant l'appel de base.

## 6. `BuildUnitFromDeckAbilityDefinition` / `BuildUnitFromDeckAbilityGroup` / `CreateUnitFromDeckAbility`

- `_deckSlot` `Slot` `+0x48` ; constante `SpawnLocationTag = "SpawnLocation"`.
- Proto `CreateUnitFromDeckAbility` : `deckSlot` 1.
- `BuildUnitFromDeckAbilityGroup` : `_entityConfig` `+0x70`,
  `_buildUnitFromDeckAbilityDefinition` `+0x78`, `SetEntityConfig`,
  `GetAbilityVisual`.
- `CreateUnitFromDeckAbilityConfig` : `<DeckSlot>` `+0x40`,
  `_simPlayers` `+0x48`, `_staticGameData` `+0x50`,
  `ResolveEntityConfigFromArmyDeck(armyId)` (`0x…`).

## 7. `SpawnWorkerAbilityDefinition`

- Proto `SpawnWorkerAbility` : **vide** (champ 17).
- Constante `SpawnLocationTag = "SpawnWorkerLocation"`.

## 8. `WorkerAbilityDefinition`

- Proto `WorkerAbility` : **vide** (champ 18).

## 9. `ApplyStatusEffectAbilityDefinition` / `ApplyStatusEffectsAbilityConfig`

Voir [`13_statuts_et_modifiers.md`](13_statuts_et_modifiers.md) §4.

## 10. `AttachUnitArmyAbilityDefinition`

- `_unit` `IntKey<UnitType>` `+0x48`, `_targetFilter` `LabelFilter` `+0x50`.
- Proto `AttachUnitArmyAbility` : `entityType` 1, `attachTargetFilter` 2.

## 11. `GrantImmunityArmyAbilityDefinition`

- `_immunityTargetFilter` `+0x48`.
- Proto `GrantImmunityArmyAbility` : `immunityTargetFilter` 1.

## 12. `GrantModifierArmyAbilityDefinition`

- `_modifier` `+0x48`, `_modifierTargetFilter` `+0x50`.
- Proto `GrantModifierArmyAbility` : `modifierTargetFilter` 1, `modifierKey` 2.

## 13. `SetupAbilityDefinition` / `SetupAbilityGroup`

- `_setupTime` `+0x48`, 4 tableaux de modificateurs `+0x50..+0x68`.
- Proto `SetupAbility` : `setupTime` 1, `addModifierInstantKeys` 2,
  `addModifierCompleteKeys` 3, `removeModifierInstantKeys` 4,
  `removeModifierCompleteKeys` 5.
- `SetupAbilityGroup` : `UnsetupAbilityGroup` `+0x70`,
  `GetActiveAbilityGroup`, `GetAllAbilityGroups`.

## 14. `PerformActionAbilityDefinition` / `PerformActionAbilityConfig`

- `_targetAbilityConstraint` `+0x48`, `PerformTime` `+0x50`, `PerformArc` `+0x54`,
  `PerformActions` `+0x58`, 4 tableaux de modificateurs `+0x60..+0x78`.
- Proto `PerformActionAbility` : `performTime` 1, `performArcHalfAngle` 2,
  `performActions` 3, `addModifierInstantKeys` 4, `addModifierCompleteKeys` 5,
  `removeModifierInstantKeys` 6, `removeModifierCompleteKeys` 7.
- `PerformActionConfig` (oneof) : `performSummon` 1, `performTeleport` 2,
  `performTeleportToNearest` 3.

## 15. `LoadTargetAbilityDefinition` / `LoadTargetAbilityConfig`

- `_whileContainingModifier` `IntKey<Modifier>[]` `+0x48`,
  `_targetAbilityConstraint` `+0x50`, `_loadCapacity` int `+0x58`.
- Proto `LoadTargetAbility` : `loadCapacity` 1, `whileContainingModifierKeys` 2.

## 16. `EnterTargetAbilityDefinition` / `EnterTargetAbilityConfig`

- `_targetAbilityConstraint` `+0x48`, `_loadSize` int `+0x50`.
- Proto `EnterTargetAbility` : `loadSize` 1.

## 17. `UnloadAbilityDefinition`

- `_unloadRange` `+0x48`, `_unloadDelay` `+0x4C`.
- Proto `UnloadAbility` : `unloadRange` 1, `unloadDelay` 2.

## 18. `SelfDestructAbilityDefinition` / `SelfDestructDeniedAbilityDefinition`

- Protos **vides** (champs 24 et 30).

## 19. `DespawnAbility`

- `TimeToDespawn` `+0x48`.
- Proto `DespawnAbility` : `timeToDespawn` 1.

## 20. `ContinuesAreaDamageAbility`

- `TargetAbilityConstraint` `+0x48`, `DamagePerSecond` `+0x50`,
  `PulseTimeGap` `+0x54`, `AllowStacking` `+0x58`,
  `_areaPresentationLabel` `+0x5C`, `_damagePresentationLabel` `+0x60`.
- Proto `ContinuesAreaDamageAbility` : `pulseTimeGap` 1, `damagePerSecond` 2,
  `allowStacking` 3, `areaPresentationLabel` 4, `damagePresentationLabel` 5.

## 21. `UpgradeTechBuildingAbilityDefinition` / `UpgradeTechBuildingAbilityConfig` / `UpgradeTechAbilityGroup`

- `_building` `+0x48`, `_tier` `+0x4C`, `_researchTime` `+0x50`.
- Proto `UpgradeAbility` (oneof) : `upgradeTechBuilding` 1 ;
  `UpgradeTechBuilding` : `techBuilding` 1, `researchTimeMs` 2, `techTier` 3.
- `UpgradeTechAbilityGroup` : `TechTiers` `AbilityGroup[]` `+0x70`,
  `GetActiveAbilityGroup`.

## 22. `PlaceUnitAbility` / `IUnitPlacementAbility`

- Proto `PlaceUnitAbility` : `entityType` 1.
- Voir [`11_ciblage_et_filtres.md`](11_ciblage_et_filtres.md) §8.

## 23. `CancelDelayedCommandAbility`

- Proto **vide** (champ 29).

## 24. Capacités spéciales de caster

| Caster | Aptitude |
|---|---|
| `PingGroundCaster` / `PingInstantCaster` | ping (`_pingType`) |
| `SprayGroundCaster` | spray cosmétique (`SpraySystemSettings`) |

---

## 25. Matrice proto → runtime

| Proto (oneof) | Définition | Config runtime |
|---|---|---|
| `MoveAbility` | `MoveAbilityDefinition` | `MoveAbilityConfig` |
| `AttackAbility` | `AttackAbilityDefinition` | `AttackAbilityConfig` |
| `ApplyStatusEffectsAbility` | `ApplyStatusEffectAbilityDefinition` | `ApplyStatusEffectsAbilityConfig` |
| `BuildExpansionAbility` | `BuildExpansionAbilityDefinition` | `BuildExpansionAbilityConfig` |
| `CreateUnitFromDeckAbility` | `BuildUnitFromDeckAbilityDefinition` | `CreateUnitFromDeckAbilityConfig` |
| `LoadtargetAbility` | `LoadTargetAbilityDefinition` | `LoadTargetAbilityConfig` |
| `EntertargetAbility` | `EnterTargetAbilityDefinition` | `EnterTargetAbilityConfig` |
| `PerformActionAbility` | `PerformActionAbilityDefinition` | `PerformActionAbilityConfig` |
| `SelfDestructAbility` | `SelfDestructAbilityDefinition` | `SelfDestructAbilityConfig` |
| `SelfDestructDeniedAbility` | `SelfDestructDeniedAbilityDefinition` | `SelfDestructDeniedAbilityConfig` |
| `UpgradeAbility` | `UpgradeTechBuildingAbilityDefinition` | `UpgradeTechBuildingAbilityConfig` |

Les autres champs oneof (`HoldPositionAbility`, `RallyPointAbility`,
`PatrolAbility`, `SpawnWorkerAbility`, `WorkerAbility`, `SetupAbility`,
`UnloadAbility`, `DespawnAbility`, `CancelDelayedCommandAbility`,
`AttachUnitArmyAbility`, `GrantImmunityArmyAbility`, `GrantModifierArmyAbility`,
`ContinuesAreaDamageAbility`) n'ont pas de classe `*AbilityConfig` propre dans
le lot : leur comportement est porté par la définition et la commande.

---

## 26. Voir aussi

- [`09_modele_de_donnees.md`](09_modele_de_donnees.md)
- [`annexes/protos.md`](annexes/protos.md)
- [`services/09_aptitudes_specifiques.md`](services/09_aptitudes_specifiques.md)