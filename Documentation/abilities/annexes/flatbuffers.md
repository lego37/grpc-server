# annexes/flatbuffers — buffers de simulation

**Rôle** : décrire les 5 types flatbuffer de capacité/statut produits et lus par
la simulation.

**État** : **complet**.

Fichiers : `DiffableCs/RGame.Generated/Uncapped/Flatbuffers/`.

---

## 1. `SimAbilityCharge` (struct flatbuffer inline)

| Offset | Champ | Type | Sens |
|---:|---|---|---|
| `+0` | `AbilityId` | uint | clé d'aptitude |
| `+4` | `CurrentCharges` | float | charges courantes (peut être fractionnaire) |
| `+8` | `MaxCharges` | int | maximum de charges |
| `+12` | `AvailableRecharges` | int | recharges restantes (limite de durée de vie) |
| `+16` | `Cooldown` | float | cooldown courant |

Constructeur : `CreateSimAbilityCharge(builder, AbilityId, CurrentCharges,
MaxCharges, AvailableRecharges, Cooldown)`.

Lecture : `SimAbilityChargeExtensions.CanCast` (`0x183E5AE80`) et
`GetCooldownRemainingPercentage` (`0x183E5ADB0`).

---

## 2. `EntityAbilityChargesBuffer` (table)

| Champ | Type | Sens |
|---|---|---|
| `Charges` | vecteur de `SimAbilityCharge` | charges par aptitude |
| `ChargesLength` | int | nombre d'entrées |
| `Lookup` | `ArrayRange` (nullable) | index |

`Charges(int j)` retourne `SimAbilityCharge?`.

---

## 3. `EntityStatusEffectsBuffer`

Buffer par entité des statuts actifs (`StatusEffect`), alimenté par l'application
des `ApplyStatusEffectAbility` et lu par `HealthSystem`/`HealthTimeline`.

---

## 4. `UnitGroupAbilityOutput`

Sortie d'une commande d'aptitude de groupe (ex. cast d'une formation) envoyée à
la simulation.

---

## 5. `AbilityUseTrack`

Suivi d'usage d'aptitude (compteur) — relié à `AbilityUsageContextData`
(`AbilityUsageCount`, `+0x10`).

---

## 6. Flux

```text
InputAction (proto) -> Simulation (natif)
Simulation -> EntityAbilityChargesBuffer / EntityStatusEffectsBuffer (flatbuffer)
Buffers -> AbilityButtonAction.SimFrameUpdated / HealthSystem / AbilityConfig.CanCast
```

Ces buffers font partie des `SimFrameComponentBuffers`
([`../../collections/services/10_simframe_buffers.md`](../../collections/services/10_simframe_buffers.md)).

---

## 7. Voir aussi

- [`../12_couts_charges_et_cooldowns.md`](../12_couts_charges_et_cooldowns.md)
- [`../13_statuts_et_modifiers.md`](../13_statuts_et_modifiers.md)
- [`../../collections/services/10_simframe_buffers.md`](../../collections/services/10_simframe_buffers.md)