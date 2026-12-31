# fonctions/ — fiches de fonctions

**Rôle** : documentation **par fonction** des mécanismes transverses du domaine
capacités.

| Fiche | Sujet | Méthodes / VA | État |
|---|---|---|---|
| [01_ability_lifecycle.md](01_ability_lifecycle.md) | definition → proto → config | `ToProto` `0x1837AF4D0`, `CreateAbilityByType` `0x183E6B150`, `FromProto` `0x183E6B810` | **complet** |
| [02_caster_factory.md](02_caster_factory.md) | choix du caster | `GetAbilityCaster` `0x18379DE40`, `InstantiateCasterForAbility` `0x18379DF10` | **complet** |
| [03_composite_caster.md](03_composite_caster.md) | ordre LIFO | `AddToStack` `0x18379FB10`, `ProcessPointerInput` `0x18379F050` | **complet** |
| [04_metcost_et_can_cast.md](04_metcost_et_can_cast.md) | coûts, charges, tech | `MetCost` `0x183E6BB90`, `CanCast` `0x183E6BEE0`, `CanCast(charge)` `0x183E5AE80` | **complet** |
| [05_ciblage_et_placement.md](05_ciblage_et_placement.md) | cible et placement | `TargetPassesRuntimeConstraint` `0x1837ACFC0`, `PlaceUnitAbilityCaster.ProcessMapInput` `0x1837A6580` | **complet** |
| [06_conversion_proto.md](06_conversion_proto.md) | proto ↔ runtime | `TargetAbilityConstraintConfig.FromProto` `0x1837B5C70`, `StatusEffect.ToProto` `0x183DC18D0` | **complet** |

---

## Ordre de lecture

1. `01` (données) ; 2. `02` et `03` (cast) ; 3. `04` (coût) ; 4. `05` (cible) ;
5. `06` (conversions).

---

## Voir aussi

- [`../services/README.md`](../services/README.md)
- [`../README.md`](../README.md)