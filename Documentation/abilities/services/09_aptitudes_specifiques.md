# services/09 — Aptitudes spécifiques et workflows

**Namespace** : `Uncapped`. **État** : **complet**.

Ces types complètent les définitions (`../14_aptitudes_specifiques.md`) : nodes
de workflow (Visual Scripting), conditions de cast, suivi d'usage et aptitudes
spécifiques.

| Type | Champs (offset) | Rôle |
|---|---|---|
| `AbilityUsageContextData` | `AbilityUsageCount`@0x10 | compteur d'usage |
| `AbilityUsageCountCondition` | `ArmyId`@0x18, `Ability`@0x1C, `Count`@0x20 | condition « utilisé N fois » |
| `ActivateAbility` | `Ability`@0xA0, `Count`@0xA8, `Delay`@0xB0, `GameUnit`@0xB8 | node « activer une aptitude » |
| `ActivateAbilityCondition` | `AbilityButton`@0x18, `Ability`@0x20, `Highlight`@0x28, `_hotKeyName`@0x30, `_abilityName`@0x38, `_commandPanel`@0x40 | condition d'objectif |
| `AlwaysCastable` | — | marqueur « toujours castable » |
| `CastAbilityCondition` | `Ability`@0x18, `_commandPanel`@0x20 | condition « aptitude castée » |
| `CastAbilityNearLatestUnitCondition` | `Ability`@0x18, `ArmyId`@0x1C, `UnitTypes`@0x20, `Radius`@0x28, `HeightOffset`@0x2C, `PreviewColor`@0x30, `AttackPreview`@0x38, `UseObjectiveDescriptionAtUILocation`@0x40, `UIOnLocation`@0x48, `TextOnLocation`@0x50 | cast près de la dernière unité |
| `CastAbilityOnMapCondition` | `AbilityButton`@0x18, `Ability`@0x20, `MapTarget`@0x28, `Location`@0x30, `Radius`@0x38, `ShowVisual`@0x3C, `PreviewColor`@0x40, `HoverObject`@0x48, `HeightOffset`@0x50, `AttackPreview`@0x58, `UseObjectiveDescriptionAtUILocation`@0x60, `UIOnLocation`@0x68, `_commandPanel`@0x70 | cast sur la carte |
| `CastAbilityOnMapTranformSearch` | — (abstraite) | recherche de transform cible |
| `ContinuesAreaDamageAbility` | `TargetAbilityConstraint`@0x48, `DamagePerSecond`@0x50, `PulseTimeGap`@0x54, `AllowStacking`@0x58, labels@0x5C/0x60 | dégâts de zone continus |
| `DespawnAbility` | `TimeToDespawn`@0x48 | disparition |
| `FromAbilityCondition` | `Ability`@0x18 | condition « depuis une aptitude » |
| `FromAbilityContextData` | `Ability`@0x10 | contexte d'aptitude |

---

## Comportement

- **Nodes Visual Scripting** : `ActivateAbility`, `CastAbility*Condition`,
  `FromAbilityCondition`, `FromAbilityContextData`, `AbilityUsageCountCondition`
  sont des **unités / contextes** de l'`ObjectiveFramework` (graphes). Ils
  implémentent `Evaluate(EventContext)` / `FetchContextValue(...)` et sont
  consommés par LOT-05.
  `ActivateAbility` est un node `Await` (`WaitForFlow`) avec des `ValueInput`
  (`Ability`, `Count`, `Delay`, `GameUnit`).
- **`AbilityUsageContextData`** : `Release()` remet le compteur à zéro.
- **`ContinuesAreaDamageAbility`** : `ToProto()` → `ContinuesAreaDamageAbility`
  (`pulseTimeGap` 1, `damagePerSecond` 2, `allowStacking` 3, labels 4/5).
- **`DespawnAbility`** : `ToProto()` → `DespawnAbility.timeToDespawn` (1).
- **`AlwaysCastable`** : marqueur sans données.

---

## Réimplémentation (node)

```csharp
public sealed class ActivateAbility : Unit, IAwaitable
{
    public ValueInput Ability;    // +0xA0
    public ValueInput Count;      // +0xA8
    public ValueInput Delay;      // +0xB0
    public ValueInput GameUnit;   // +0xB8

    protected override IEnumerator Await(Flow flow)
    {
        var group = flow.GetValue<AbilityGroup>(Ability);
        foreach (uint unit in ResolveUnits(flow))
        {
            // activer l'aptitude pour l'unité (simulation)
            yield return null;
        }
    }
}
```

---

## Preuves

| Affirmation | Niveau | Preuve |
|---|---|---|
| champs/offsets | prouvé | `_abilities_api.txt` |
| nodes `Await`/`Evaluate` | prouvé | signatures `DiffableCs` |
| `ToProto` (`ContinuesAreaDamage`, `Despawn`) | prouvé | adresses du lot |

**État** : complet.

---

## Voir aussi

- [`../14_aptitudes_specifiques.md`](../14_aptitudes_specifiques.md)
- [`../annexes/protos.md`](../annexes/protos.md)
- [`../../LEDGER/09_roadmap_documentation.md`](../../LEDGER/09_roadmap_documentation.md) (LOT-05 objectifs)