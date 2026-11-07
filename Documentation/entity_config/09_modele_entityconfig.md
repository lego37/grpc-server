# 09 — Modèle `EntityConfig`

**Rôle** : décrire les champs de `EntityConfig` (runtime), du message protobuf
`GamePb.EntityConfig` et des structures attachées.

---

## 1. `EntityConfig` (runtime, `Uncapped.EntityConfig`)

| Offset | Champ | Type | Sens |
|---:|---|---|---|
| `0x10` | `UnitType` | `IntKey<UnitType>` | clé de l'unité |
| `0x14` | `UnitRadius` | float | rayon |
| `0x18` | `SupplyCost` | float | coût en supply |
| `0x1C` | `VisionRange` | float | portée de vision |
| `0x20` | `LeaderPriority` | int | priorité de chef |
| `0x24` | `Selectable` | bool | sélectionnable |
| `0x25` | `Targetable` | bool | ciblable |
| `0x28` | `OverrideActivationTime` | float | temps d'activation |
| `0x2C` | `IsHQ` | bool | QG |
| `0x2D` | `IsBuiltExpansion` | bool | expansion construite |
| `0x2E` | `IsWorker` | bool | ouvrier |
| `0x30` | `UnitPlacementRules` | `UnitPlacementRules` | règles de placement |
| `0x38` | `ResourceCost` | `ResourceCost` | coût |
| `0x40` | `Prerequisite` | `Prerequisite` | prérequis |
| `0x48` | `Charges` | `Charges` | charges |
| `0x50` | `Attributes` | `GameAttribute[]` | attributs |
| `0x58` | `CastType` | `AbilityCastType` | type de cast |
| `0x5C` | `DeckSlotFlags` | `DeckSlotFlags` | slots de deck |
| `0x60` | `Labels` | `IntKey<EntityLabel>[]` | labels |
| `0x68` | `<LabelSet>` | `IReadOnlySparseSet` | labels en `SparseSet` |
| `0x70` | `FowPersistence` | `FoWPersistenceType` | persistance fog |
| `0x78` | `AttackConfig` | `AttackConfig` | config d'attaque |
| `0x80` | `Abilities` | `AbilityConfig[]` | abilities |
| `0x88` | `<CreateUnitAbilityVisual>` | `IntKey<AbilityPresentationElement>` | visuel de capacité |

Méthodes : `FromProto` (`0x183E6CB70`), `GetAttributeValue`
(`0x183E6DD90`), `TryGetAttributeValue` (`0x183E6DDF0`), `GetActiveAbility`
(`0x183E6DEE0`), `GetActiveAbilityGroups` (`0x183E6E150`),
`IsValidInBuildReleaseForSlot` (`0x183E6DE60`), `get_LabelSet` (`0x1807049A0`),
`get_CreateUnitAbilityVisual`.

---

## 2. Structures attachées

### `GameAttribute`

| Offset | Champ | Type |
|---:|---|---|
| `0x10` | `_type` | `GamePb.AttributeType` |
| `0x14` | `_value` | float |

### `ResourceCost`

`_healthPercent`@`0x10`, `_primaryResource`@`0x14`, `_secondaryResource`@`0x18` ;
constantes `PrimaryResourceMax = 10000`, `SecondaryResourceMax = 10000`.

### `Prerequisite`

`_requiredFilter`@`0x10` (`LabelFilter`), `_techBuilding`@`0x18`,
`_techTier`@`0x1C`.

### `Charges`

`_maxNumberOfCharges`@`0x10`, `_startingNumberOfCharges`@`0x14`,
`_chargeCooldownTime`@`0x18`, `_useLifetimeLimit`@`0x1C`,
`_lifetimeRecharges`@`0x20`.

### `UnitPlacementRules`

`_blockingRadius`@`0x10`, `_validPlacementRadius`@`0x14`,
`_placementNeedsVision`@`0x1C`, `_useGridLockedPlacementRules`@`0x1D`,
`_randomRotationRangeDeg`@`0x20`, couleurs de confirmation@`0x24`–`0x2C`,
`_previewPrefab`@`0x30`.

### `AttributeType` (référence)

`AttrSpeed=0`, `AttrDamage=1`, `AttrCycleLength=2`, `AttrRegen=3`,
`AttrHealth=4`, `AttrSplashDamageMultiplier=5`, `AttrRegenPercent=6`,
`AttrSplashDamageRadius=7`, `AttrCount=8`, `Attr2V2*`=100–104,
`AttrFtueHealth=200`.

---

## 3. `GamePb.EntityConfig` (protobuf généré)

**Champs (offsets du message managé) :**

| Offset | Champ | Type |
|---:|---|---|
| `0x18` | `entityType_` | uint |
| `0x20` | `unitRadius_` | long |
| `0x28` | `supplyCost_` | long |
| `0x30` | `turnSpeed_` | long |
| `0x38` | `visionRange_` | long |
| `0x40` | `abilities_` | `RepeatedField<uint>` |
| `0x48` | `attributes_` | `RepeatedField<EntityAttribute>` |
| `0x50` | `labels_` | `RepeatedField<uint>` |
| `0x58` | `upgrades_` | `RepeatedField<UnitUpgrade>` |
| `0x60` | `hardpoints_` | `RepeatedField<Hardpoint>` |
| `0x68` | `outOfCombatUpgrades_` | `RepeatedField<OutOfCombatUpgrade>` |
| `0x70` | `fowPersistence_` | `FoWPersistenceType` |
| `0x78` | `placementRadius_` | long |
| `0x80` | `overrideActivationTime_` | long |
| `0x88` | `resourceCost_` | `ResourceCost` |
| `0x90` | `prerequisite_` | `Prerequisite` |
| `0x98` | `charges_` | `Charges` |
| `0xA0` | `validPlacementRadius_` | long |
| `0xA8` | `deckSlotFlags_` | uint |
| `0xB0` | `aimingTurnSpeed_` | long |
| `0xB8` | `aimingReturnDelay_` | long |
| `0xC0` | `leaderPriority_` | long |
| `0xC8` | `selectable_` | bool |
| `0xC9` | `targetable_` | bool |
| `0xD0` | `placementRandomRotation_` | long |
| `0xD8` | `attackConfig_` | `AttackConfig` |
| `0xE0` | `castType_` | `EntityCast` |
| `0xE4` | `placementNeedsVision_` | bool |
| `0xE5` | `useGridLockedPlacementRules_` | bool |

**Numéros de champ** (`FieldNumber` constants) :

| Champ | N° | Champ | N° |
|---|---:|---|---:|
| `EntityType` | 1 | `PlacementRadius` | 14 |
| `UnitRadius` | 2 | `OverrideActivationTime` | 15 |
| `SupplyCost` | 4 | `ResourceCost` | 16 |
| `TurnSpeed` | 5 | `Prerequisite` | 17 |
| `VisionRange` | 6 | `Charges` | 18 |
| `Abilities` | 7 | `ValidPlacementRadius` | 20 |
| `Attributes` | 8 | `DeckSlotFlags` | 21 |
| `Labels` | 9 | `AimingTurnSpeed` | 22 |
| `Upgrades` | 10 | `AimingReturnDelay` | 23 |
| `Hardpoints` | 11 | `LeaderPriority` | 24 |
| `OutOfCombatUpgrades` | 12 | `Selectable` | 25 |
| `FowPersistence` | 13 | `Targetable` | 26 |
| `PlacementRandomRotation` | 27 | `AttackConfig` | 28 |
| `CastType` | 29 | `PlacementNeedsVision` | 30 |
| `UseGridLockedPlacementRules` | 31 | | |

---

## 4. Réimplémentation (extrait runtime)

```csharp
public class EntityConfig
{
    public IntKey<UnitType> UnitType;              // 0x10
    public float UnitRadius;                        // 0x14
    public float SupplyCost;                        // 0x18
    public float VisionRange;                       // 0x1C
    public int LeaderPriority;                      // 0x20
    public bool Selectable;                         // 0x24
    public bool Targetable;                         // 0x25
    public UnitPlacementRules UnitPlacementRules;   // 0x30
    public ResourceCost ResourceCost;               // 0x38
    public Prerequisite Prerequisite;               // 0x40
    public Charges Charges;                         // 0x48
    public GameAttribute[] Attributes;              // 0x50
    public DeckSlotFlags DeckSlotFlags;             // 0x5C
    public IntKey<EntityLabel>[] Labels;            // 0x60
    public FoWPersistenceType FowPersistence;       // 0x70
    public AttackConfig AttackConfig;               // 0x78
    public AbilityConfig[] Abilities;               // 0x80

    public float GetAttributeValue(AttributeType type)
    {
        if (Attributes == null) return 0f;
        foreach (var a in Attributes)
            if (a._type == type) return a._value;
        return 0f;
    }

    public bool TryGetAttributeValue(AttributeType type, out float value)
    {
        value = 0f;
        if (Attributes == null) return false;
        foreach (var a in Attributes)
            if (a._type == type) { value = a._value; return true; }
        return false;
    }
}
```

---

## 5. Preuves

| Affirmation | Niveau | Preuve |
|---|---|---|
| champs/offsets runtime | prouvé | `_entityconfig_api.txt` |
| `GetAttributeValue` boucle `Attributes` | prouvé | `0x183E6DD90` |
| `TryGetAttributeValue` | prouvé | `0x183E6DDF0` |
| `IsValidInBuildReleaseForSlot` = `(flags & slot)==slot` | prouvé | `0x183E6DE60` |
| `FieldNumber` | prouvé | `GamePb/EntityConfig.cs` |
| `FromProto` | prouvé | `0x183E6CB70` |

**État** : complet.

---

## 6. Voir aussi

- [`10_valeurs_calculees_et_predicats.md`](10_valeurs_calculees_et_predicats.md)
- [`12_conversion_config.md`](12_conversion_config.md)
- [`services/01_entityconfig_coeur.md`](services/01_entityconfig_coeur.md)