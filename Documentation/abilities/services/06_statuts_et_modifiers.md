# services/06 — Statuts et modificateurs

**Namespace** : `Uncapped`. **État** : **complet**.

| Type | Champs (offset) | Rôle |
|---|---|---|
| `StatusEffect` | `_definition`@0x18 | instance runtime |
| `StatusEffectDefinition` | `_lifetime`@0x18, `_interruptOnAttack`@0x1C, `_modifiers`@0x20 | asset |
| `StatusEffectTable` | — | catalogue `IntKey<StatusEffect>` |
| `Modifier` | `_definition`@0x18 | élément (`IntegerElement<Modifier, ModifierTable>`) |
| `AttackModifier` | `_definition`@0x18 | élément (`IntegerElement<AttackModifier, AttackModifierTable>`) |
| `AttackAbilityUpgrade` | `_prerequisite`@0x10, `_attackModifier`@0x18 | upgrade d'attaque |

---

## Comportement

- `StatusEffect.ToProto()` (`0x183DC18D0`) produit `StatusEffectConfig`
  (`key` 1, `lifetime` 2, `interruptOnAttack` 3, `modifierKeys` 4) ;
- `GetName()` (`0x183DC17C0`) délègue à la définition ;
- un statut applique ses `IntKey<Modifier>` à l'entité pendant `_lifetime`,
  annulé si `_interruptOnAttack` et l'entité attaque ;
- `Modifier`/`AttackModifier` sont des **éléments indexés** : leur `_definition`
  est un asset (`ModifierDefinition`/`AttackModifierDefinition`, LOT-08) ;
- `AttackAbilityUpgrade.FromProto`/`ToProto` (`0x…`) relient un prérequis à un
  `AttackModifier`.

---

## Réimplémentation

```csharp
public readonly struct StatusEffect
{
    public readonly StatusEffectDefinition Definition; // +0x18
    public StatusEffectConfig ToProto() => new StatusEffectConfig
    {
        Key = Key,
        Lifetime = (long)(Definition.Lifetime * 1000f),
        InterruptOnAttack = Definition.InterruptOnAttack,
        ModifierKeys = { Definition.Modifiers },
    };
}

public readonly struct StatusEffectDefinition
{
    public readonly float Lifetime;               // +0x18
    public readonly bool InterruptOnAttack;        // +0x1C
    public readonly IntKey<Modifier>[] Modifiers;  // +0x20
}
```

---

## Preuves

| Affirmation | Niveau | Preuve |
|---|---|---|
| `ToProto` statut | prouvé | `0x183DC18D0` |
| champs/offsets | prouvé | `_abilities_api.txt` |
| `modifierKeys` proto | prouvé | `_abilities_protos.txt` |

**État** : complet.

---

## Voir aussi

- [`../13_statuts_et_modifiers.md`](../13_statuts_et_modifiers.md)
- [`02_ability_configs.md`](02_ability_configs.md) (`ApplyStatusEffectsAbilityConfig`)
- [`../annexes/flatbuffers.md`](../annexes/flatbuffers.md)