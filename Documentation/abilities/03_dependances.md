# 03 — Dépendances

**Rôle** : qui dépend de quoi dans le domaine capacités.

---

## 1. Sens des dépendances

```text
GamePb (protobuf)                 données sérialisées (AbilityConfig, ...)
      ▲ ToProto / FromProto
Uncapped (définitions/configs)    AbilityDefinition, AbilityConfig, StatusEffect...
      ▲
Casters (IAbilityCaster)          consomment AbilityGroup + AbilityConfig runtime
      ▲
UnitSelector / AbilityButtonAction entrée joueur, UI
      ▲
Simulation (natif)                exécute les InputAction, renvoie les buffers
```

**Règles** :

- `AbilityDefinition` **dépend** de `AbilityGroup`, `ResourceCost`,
  `Prerequisite`, `Charges` (assets imbriqués).
- `AbilityConfig` **dépend** de `UnitLabelCache` (labels d'entité) et de
  `StaticGameData` (tables).
- Les casters **dépendent** de `AbilityGroup`, `CursorManager`, `Simulation`,
  `UnitManager`, `SignalRouter`, `MapSystem`, `SpraySystem`,
  `ConfirmationWidgetPool`, pools GameObject/Material.
- La simulation ne connaît **pas** les définitions : elle reçoit des
  `InputAction` sérialisés.

---

## 2. Dépendances par groupe de types

| Types | Dépendent de | Utilisés par |
|---|---|---|
| `AbilityDefinition` + 20 sous-classes | `AbilityGroup`, `ResourceCost`, `Prerequisite`, `Charges`, `TargetAbilityConstraintDefinition`, `LabelFilter`, `EntityConfig` (BuildUnitFromDeck) | loader, `ToProto` |
| `AbilityConfig` + 15 sous-classes | `UnitLabelCache`, `StaticGameData`, `SimMap`, `SimPlayersBuffer` | buttons (coût/état), casters |
| `AbilityGroup` | `AbilityPresentationElement`, `ButtonElement`, `CursorElement`, `PingType`, `AlertType`, `ConfirmationColor` | `UnitAbilityPanel`, `UnitSelector`, `AbilityCasterFactory` |
| `IAbilityCaster` + 9 casters | `AbilityGroup`, `UnitManager`, `Simulation`, `CursorManager`, `SignalRouter`, `MapSystem`, `ConfirmationWidgetPool`, `UnitSelector`, pools | `UnitSelector`, `CompositeAbilityCaster` |
| `TargetAbilityConstraintConfig` / `TargetPriorityFilterConfig` | `LabelFilter`, `ArmyFilterType` | `AbilityConfig`, `TargetUnitAbilityCaster`, IA |
| `StatusEffect` / `StatusEffectDefinition` | `Modifier` | `ApplyStatusEffectAbilityDefinition`, `HealthSystem` |
| `ExecuteTarget*Command` | `PolyType` (proto) | `Simulation` |
| `ResourceCost` / `Charges` / `Prerequisite` | `LabelFilter`, `TechBuilding`, `TechTier` | `AbilityConfig`, tooltip |
| UI (`AbilityButtonAction`, `AbilityTooltip`) | `SignalRouter`, `Simulation`, `GlobalConfigDefinition`, `IDeckProvider` | HUD |

---

## 3. Points de couplage forts

| Couplage | Détail | Fiche |
|---|---|---|
| `AbilityGroup.CastType` ↔ classe de caster | mapping codé dans `AbilityCasterFactory` | [`fonctions/02_caster_factory.md`](fonctions/02_caster_factory.md) |
| `AbilityConfig` ↔ proto `AbilityConfig` (oneof) | 1 type proto = 1 classe runtime | [`annexes/protos.md`](annexes/protos.md) |
| `IntKey<Ability>` / `IntKey<StatusEffect>` / `IntKey<Modifier>` | index de table `StaticGameData` | [`10_assets_et_chargement.md`](10_assets_et_chargement.md) |
| `TargetState.BeingTargeted` | flag partagé avec les entités ciblées | [`11_ciblage_et_filtres.md`](11_ciblage_et_filtres.md) |
| `SimAbilityCharge` (flatbuffer) | état de charges lu par `AbilityButtonAction` et `AbilityConfig` | [`12_couts_charges_et_cooldowns.md`](12_couts_charges_et_cooldowns.md) |

---

## 4. Ce que LOT-04 ne duplique pas

| Domaine | Où c'est documenté |
|---|---|
| Slots du deck, `ActiveAbilityGroupTable` | [`../deck_unite/`](../deck_unite/README.md) |
| `EntityConfig`, `ModifierDefinition`, `AttackModifierDefinition` | LOT-08 (hors périmètre de LOT-04) |
| Conditions (`FromAbilityCondition`, `CastAbilityCondition`) | LOT-11 (hors périmètre de LOT-04) |
| Signaux `CastAtTargetSignal`, `ShowAbilityTooltipSignal` | [`../signals/`](../signals/README.md) |
| Règles IA (`UnitAbilityRule`) | [`../IA_Navigation_Collisions/`](../IA_Navigation_Collisions/README.md) |
| Simulation native (exécution des commandes) | [`../HDRP/02_simulation_native.md`](../HDRP/02_simulation_native.md) |

---

## 5. Voir aussi

- [`02_flux_execution.md`](02_flux_execution.md)
- [`services/README.md`](services/README.md)