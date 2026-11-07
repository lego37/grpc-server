# 13 — Statuts et modificateurs

**Rôle** : `StatusEffect`, `StatusEffectDefinition`, `Modifier` et leur
application par les aptitudes.

---

## 1. `StatusEffect` (runtime)

| Offset | Champ | Type |
|---:|---|---|
| `+0x18` | `_definition` | `StatusEffectDefinition` |

| Méthode | VA |
|---|---|
| `get_Definition` | `0x18070F380` |
| `GetName` | `0x183DC17C0` |
| `ToProto` | `0x183DC18D0` |
| ctor | `0x183DC1AE0` |

## 2. `StatusEffectDefinition` (asset)

| Offset | Champ | Type | Sens |
|---:|---|---|---|
| `+0x18` | `_lifetime` | float | durée (s) |
| `+0x1C` | `_interruptOnAttack` | bool | annulé à l'attaque |
| `+0x20` | `_modifiers` | `IntKey<Modifier>[]` | modificateurs appliqués |

Proto `StatusEffectConfig` : `key` 1, `lifetime` 2, `interruptOnAttack` 3,
`modifierKeys` 4. Preuve : `StatusEffect.ToProto` `0x183DC18D0` +
`_abilities_protos.txt`.

## 3. `Modifier` (élément indexé)

`Modifier : IntegerElement<Modifier, ModifierTable>` :

| Offset | Champ | Type |
|---:|---|---|
| `+0x18` | `_definition` | `ModifierDefinition` |

`AttackModifier : IntegerElement<AttackModifier, AttackModifierTable>` de même
forme (`_definition` `+0x18`). Les **définitions** (`ModifierDefinition`,
`AttackModifierDefinition`) sont des assets hors périmètre (LOT-08).

**Couplage** : une aptitude `ApplyStatusEffect` référence des
`IntKey<StatusEffect>` ; un `StatusEffectDefinition` référence des
`IntKey<Modifier>` ; l'application d'un statut applique ses modificateurs.

## 4. Application par une aptitude

`ApplyStatusEffectAbilityDefinition` :

| Offset | Champ | Type |
|---:|---|---|
| `+0x48` | `_statusEffects` | `IntKey<StatusEffect>[]` |
| `+0x50` | `_eventData` | `IUnitEventData` |

`ToProto()` (`0x1837AF680`) construit `ApplyStatusEffectsAbility`
(`statusEffectKeys` 1). Côté runtime,
`ApplyStatusEffectsAbilityConfig.StatusEffects` (`List<IntKey<StatusEffect>>`
`+0x40`) est rempli par `FromProto` (`0x1837AF880`).

## 5. Autres porteurs de modificateurs

| Type | Tableaux de modificateurs |
|---|---|
| `SetupAbilityDefinition` | `_addModifiersInstant` `+0x50`, `_addModifiersComplete` `+0x58`, `_removeModifiersInstant` `+0x60`, `_removeModifiersComplete` `+0x68` |
| `PerformActionAbilityDefinition` | `AddModifiersOnPerformStart` `+0x60`, `RemoveModifiersOnPerformStart` `+0x68`, `RemoveModifiersOnPerformEnd` `+0x70`, `AddModifiersOnPerformEnd` `+0x78` |
| `GrantModifierArmyAbilityDefinition` | `_modifier` `IntKey<Modifier>` `+0x48`, `_modifierTargetFilter` `LabelFilter` `+0x50` |
| `GrantImmunityArmyAbilityDefinition` | `_immunityTargetFilter` `LabelFilter` `+0x48` |
| `LoadTargetAbilityDefinition` | `_whileContainingModifier` `IntKey<Modifier>[]` `+0x48` |
| `AttackAbilityUpgrade` | `_attackModifier` `IntKey<AttackModifier>` `+0x18` |

Proto `ModifierConfig` : `key` 1, `modifiers` 2, `applyLabels` 3,
`removeLabels` 4, `presentationLabel` 5.

## 6. Buffers de simulation

| Flatbuffer | Rôle | Fichier |
|---|---|---|
| `EntityStatusEffectsBuffer` | statuts actifs par entité | `RGame.Generated/Uncapped/Flatbuffers/EntityStatusEffectsBuffer.cs` |
| `EntityAbilityChargesBuffer` | charges d'aptitude par entité | idem (`Charges` + `Lookup`) |
| `UnitGroupAbilityOutput` | sortie de commande d'aptitude de groupe | idem |
| `AbilityUseTrack` | suivi d'usage | idem |

Détails : [`annexes/flatbuffers.md`](annexes/flatbuffers.md).

## 7. Réimplémentation (code propre)

```csharp
public readonly struct StatusEffect
{
    public readonly StatusEffectDefinition Definition;   // +0x18
    public StatusEffectConfig ToProto() => new StatusEffectConfig
    {
        Key = /* IntKey<StatusEffect> */ key,
        Lifetime = (long)(Definition.Lifetime * 1000f),
        InterruptOnAttack = Definition.InterruptOnAttack,
        ModifierKeys = { Definition.Modifiers },
    };
}

public readonly struct StatusEffectDefinition
{
    public readonly float Lifetime;              // +0x18
    public readonly bool InterruptOnAttack;      // +0x1C
    public readonly IntKey<Modifier>[] Modifiers;// +0x20
}
```

## 8. Contraintes

- un statut dure `Lifetime` secondes ; `_interruptOnAttack` le coupe ;
- l'application d'un statut ajoute ses `Modifier` à l'entité ;
- les statuts sont **indexés** (`IntKey<StatusEffect>`), pas portés par valeur ;
- les définitions de `Modifier` sont des assets (LOT-08) ; ici seule la
  **référence** est documentée.

## 9. Voir aussi

- [`services/06_statuts_et_modifiers.md`](services/06_statuts_et_modifiers.md)
- [`09_modele_de_donnees.md`](09_modele_de_donnees.md)
- [`annexes/flatbuffers.md`](annexes/flatbuffers.md)