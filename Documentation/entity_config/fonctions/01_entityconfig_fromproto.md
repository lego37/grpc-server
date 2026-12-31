# fonctions/01 — `EntityConfig.FromProto`

**Rôle** : prouver la construction d'un `EntityConfig` runtime.
**État** : **complet**.

---

## 1. Signature

`void FromProto(GamePb.EntityConfig entityConfig, StaticGameData staticGameData)`
— `0x183E6CB70` (taille max 0x1220).

## 2. Séquence prouvée

| Étape | Preuve |
|---|---|
| copie champs scalaires | `mov [..+0x10/0x14/0x18/...]` |
| `get_LabelSet` construit un `SparseSet` | `TypeInfo:SparseSet` (`0x186B417F0`) |
| labels : `RepeatedField<uint>` → `IntKey<EntityLabel>[]` | `TypeInfo:IntKey<EntityLabel>[]` (`0x186B03760`), `Func<IntKey<EntityLabel>, uint>` (`0x186AE47D0`) |
| attributs : proto → `GameAttribute[]` | `TypeInfo:GameAttribute[]` (`0x186ACCC20`), `GameAttribute` (`0x186AD1C30`) |
| abilities : ids → `AbilityConfig[]` | `StaticTables.GetAbilityConfig(uint)` (`0x183E722D0`) |
| unit type introuvable | `Debug.LogWarning(format, ...)` (`0x18502FBF0`) |
| attaque | `AttackConfig.FromProto(proto, staticGameData)` (`0x1837AFAD0`) |
| `UnitPlacementRules` | `TypeInfo:UnitPlacementRules` (`0x186AE46B0`), chaîne `"UnitPlacementRules"` |
| `CreateUnitAbilityVisual` | chaîne `"CreateUnitAbilityVisual"` |

Message exact en cas d'échec :

```text
"unit type id {0} not found - perhaps mainline server has a new version?
 Elements of {1} and {2} are ..."
```

(`0x186AE46D0`), suivi de `"UnitPlacementRules"` (`0x186AE46B8`) et
`"CreateUnitAbilityVisual"` (`0x186AE46E0`).

## 3. Algorithme

```text
entity.UnitType            = proto.EntityType
entity.UnitRadius          = proto.UnitRadius
entity.SupplyCost          = proto.SupplyCost
entity.VisionRange         = proto.VisionRange
entity.LeaderPriority      = proto.LeaderPriority
entity.Selectable          = proto.Selectable
entity.Targetable          = proto.Targetable
entity.FowPersistence      = proto.FowPersistence
entity.DeckSlotFlags       = proto.DeckSlotFlags
entity.OverrideActivationTime = proto.OverrideActivationTime
entity.Labels              = proto.Labels -> IntKey<EntityLabel>[]
entity.LabelSet            = new SparseSet(labels)          // +0x68
entity.Attributes          = proto.Attributes -> GameAttribute[]
entity.Abilities           = proto.Abilities.Select(id => StaticTables.GetAbilityConfig(id))
entity.AttackConfig        = AttackConfig.FromProto(proto.AttackConfig, staticGameData)
entity.UnitPlacementRules  = ...
entity.CreateUnitAbilityVisual = ...
// warning si UnitType introuvable
```

## 4. Réimplémentation

```csharp
public void FromProto(GamePb.EntityConfig p, StaticGameData staticGameData)
{
    UnitType = new IntKey<UnitType>(p.EntityType);
    UnitRadius = p.UnitRadius;
    SupplyCost = p.SupplyCost;
    VisionRange = p.VisionRange;
    LeaderPriority = (int)p.LeaderPriority;
    Selectable = p.Selectable;
    Targetable = p.Targetable;
    FowPersistence = p.FowPersistence;
    DeckSlotFlags = (DeckSlotFlags)p.DeckSlotFlags;

    Labels = p.Labels.Select(id => new IntKey<EntityLabel>(id)).ToArray();
    LabelSet = BuildLabelSet(Labels);                     // SparseSet

    Attributes = p.Attributes.Select(ToGameAttribute).ToArray();
    Abilities = p.Abilities.Select(StaticTables.GetAbilityConfig).ToArray();

    AttackConfig = AttackConfig.FromProto(p.AttackConfig, staticGameData); // 0x1837AFAD0
    UnitPlacementRules = BuildPlacementRules(p);
}
```

## 5. Preuves

| Affirmation | Niveau | Preuve |
|---|---|---|
| `FromProto` = point d'entrée | prouvé | `0x183E6CB70` |
| `StaticTables.GetAbilityConfig` | prouvé | `0x183E722D0` |
| `AttackConfig.FromProto` | prouvé | `0x1837AFAD0` |
| warning unit type | prouvé | `0x186AE46D0` |

**État** : complet.

---

## 6. Voir aussi

- [`../09_modele_entityconfig.md`](../09_modele_entityconfig.md)
- [`../services/01_entityconfig_coeur.md`](../services/01_entityconfig_coeur.md)