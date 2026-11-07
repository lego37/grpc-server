# services/12 — Enums et références

**Namespace** : `Uncapped`. **État** : **complet**.

| Type | Nature | Valeurs / champs |
|---|---|---|
| `AbilityButton` | enum | `None=-1`, `Q..V` = 0..11 |
| `AbilityButtonActivationStatus` | enum (imbriqué `UnitSelector`) | `NotActive=0`, `Pending=1`, `Activated=2` |
| `AbilityCastType` | enum | `Instant=2` … `PingInstant=10` |
| `AbilityGroupType` | enum | `None=0`, `Move=1`, `Attack=2`, `DEPRECATED_Patrol=3`, `RallyPoint=4`, `Ping=5` |
| `AbilityGroupUIVisibilityState` | enum | `EmptyIfUnassigned=0`, `EmptyWhileInactive=1`, `Hidden=2`, `Visible=3` |
| `TargetState` | enum `[Flags]` | `None=0`, `BeingTargeted=1` |
| `AbilityPresentationElement` | class (`Icon`@0x18, `Name`) | présentation |
| `AbilityRepeatTimeElement` | class (`CastType`@0x18, `InitialDelay`@0x1C, `RepeatCadence`@0x20) | cadence |

---

## `AbilityButton` ↔ slots

`UnitAbilityPanel` mappe :

| Slot | Bouton | Champ |
|---|---|---|
| 0..3 | `Q/W/E/R` (`_triggerAbility1..4Button`) | `+0x30`..`+0x3C` |
| 4 | `A` (attack) | `_attackButton` `+0x40` |
| 5 | `S` (hold position) | `_holdPositionButton` `+0x44` |

`AbilityButtonActivationStatus[]` est porté par `UnitSelector`
(`_abilityButtonActivationStatuses` `+0xE8`).

---

## `AbilityPresentationElement`

- `Icon : Sprite` (`+0x18`) ;
- `Name` (propriété, `GetName()`) ;
- référencé par `AbilityGroup._abilityVisualAsset` (`IntKey<AbilityPresentationElement>` `+0x30`).

## `AbilityRepeatTimeElement`

- `CastType` (`+0x18`), `InitialDelay` (`+0x1C`), `RepeatCadence` (`+0x20`) ;
- utilisé par `AbilityButtonAction` pour répéter un cast maintenu.

---

## Preuves

| Affirmation | Niveau | Preuve |
|---|---|---|
| valeurs d'enum | prouvé | `DiffableCs` (`AbilityButton.cs`, ...) |
| mapping slots | prouvé | `UnitAbilityPanel` (`NumSlots = 6`) |

**État** : complet.

---

## Voir aussi

- [`../01_cartographie_stack.md`](../01_cartographie_stack.md) §1
- [`11_ui_et_tooltips.md`](11_ui_et_tooltips.md)