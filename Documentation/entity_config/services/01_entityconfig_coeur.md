# services/01 — Cœur `EntityConfig`

**Namespace** : `Uncapped` (runtime) / `GamePb` (proto). **État** : **complet**.
**Types** : 2.

| Type | Namespace | Rôle |
|---|---|---|
| `EntityConfig` | `Uncapped` | objet runtime d'une unité (construit par `FromProto`) |
| `EntityConfig` | `GamePb` | message protobuf généré (DTO de transport) |

---

## `Uncapped.EntityConfig`

Champs : voir [`../09_modele_entityconfig.md`](../09_modele_entityconfig.md) §1.

Méthodes :

| Méthode | VA |
|---|---|
| `FromProto(GamePb.EntityConfig, StaticGameData)` | `0x183E6CB70` |
| `GetAttributeValue(AttributeType)` | `0x183E6DD90` |
| `TryGetAttributeValue(AttributeType, out float)` | `0x183E6DDF0` |
| `IsValidInBuildReleaseForSlot(DeckSlotFlags)` | `0x183E6DE60` |
| `GetActiveAbility()` | `0x183E6DEE0` |
| `GetActiveAbilityGroups()` | `0x183E6E150` |
| `get_LabelSet` | `0x1807049A0` |

## `GamePb.EntityConfig`

Message protobuf : 31 champs (`FieldNumber` 1–31), `RepeatedField<uint>`
pour `abilities_`/`labels_`, `RepeatedField<EntityAttribute>` pour
`attributes_`, sous-messages `ResourceCost`/`Prerequisite`/`Charges`/
`AttackConfig`.

## Comportement prouvé

- `FromProto` copie les champs, construit `LabelSet` (`SparseSet`), résout les
  abilities via `StaticTables.GetAbilityConfig` (`0x183E722D0`), appelle
  `AttackConfig.FromProto` (`0x1837AFAD0`), et **logge un warning** si un
  `UnitType` est introuvable.
- `GetAttributeValue` retourne `0` si l'attribut est absent.
- `IsValidInBuildReleaseForSlot` teste `(DeckSlotFlags & slot) == slot`.

## Réimplémentation

Voir [`../09_modele_entityconfig.md`](../09_modele_entityconfig.md) §4.

## Preuves

| Affirmation | Niveau | Preuve |
|---|---|---|
| champs runtime/proto | prouvé | `_entityconfig_api.txt` |
| `FromProto` + abilities + attack | prouvé | `0x183E6CB70` |
| `GetAttributeValue` | prouvé | `0x183E6DD90` |

**État** : complet.

---

## Voir aussi

- [`../09_modele_entityconfig.md`](../09_modele_entityconfig.md)
- [`02_valeurs_et_predicats.md`](02_valeurs_et_predicats.md)