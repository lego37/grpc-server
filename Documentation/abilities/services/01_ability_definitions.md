# services/01 — Définitions d'aptitudes (`AbilityDefinition`)

**Namespace** : `Uncapped`. **État** : **complet**.
Base : `ScriptableObject` abstraite. Champs communs :
[`../09_modele_de_donnees.md`](../09_modele_de_donnees.md) §1.
`ToProto()` base : `0x1837AF4D0`.

| Type | Champs propres (offset) | Rôle |
|---|---|---|
| `AbilityDefinition` | `_resourceCost`@0x20, `_prerequisite`@0x28, `_charges`@0x30, `_group`@0x38, `_secondaryGroup`@0x40, `_delayable`@0x1D | base |
| `ApplyStatusEffectAbilityDefinition` | `_statusEffects`@0x48, `_eventData`@0x50 | applique des statuts (`ToProto` `0x1837AF680`) |
| `AttachUnitArmyAbilityDefinition` | `_unit`@0x48, `_targetFilter`@0x50 | rattache une unité à l'armée |
| `AttackAbilityDefinition` | — | attaque (`ToProto` `0x1837AFA20`) |
| `BuildExpansionAbilityDefinition` | — | construit une expansion (`0x1837B1EB0`) |
| `BuildUnitFromDeckAbilityDefinition` | `_deckSlot`@0x48 (`SpawnLocationTag`) | construit l'unité d'un slot (`0x1837B2430`) |
| `EnterTargetAbilityDefinition` | `_targetAbilityConstraint`@0x48, `_loadSize`@0x50 | entre dans une cible (transport) (`0x1837B2820`) |
| `GrantImmunityArmyAbilityDefinition` | `_immunityTargetFilter`@0x48 | immunité d'armée (`0x1837B2970`) |
| `GrantModifierArmyAbilityDefinition` | `_modifier`@0x48, `_modifierTargetFilter`@0x50 | modificateur d'armée (`0x1837B2AC0`) |
| `HoldPositionAbilityDefinition` | — | tenir la position (`0x1837B2C40`) |
| `LoadTargetAbilityDefinition` | `_whileContainingModifier`@0x48, `_targetAbilityConstraint`@0x50, `_loadCapacity`@0x58 | charge une cible (`0x1837B2CF0`) |
| `MoveAbilityDefinition` | — | déplacement (`0x1837B3000`) |
| `PerformActionAbilityDefinition` | `_targetAbilityConstraint`@0x48, `PerformTime`@0x50, `PerformArc`@0x54, `PerformActions`@0x58, modificateurs@0x60..0x78 | action scriptée (`0x1837B30C0`) |
| `RallyPointAbilityDefinition` | — | point de ralliement (`0x1837B37A0`) |
| `SelfDestructAbilityDefinition` | — | auto-destruction (`0x1837B3850`) |
| `SelfDestructDeniedAbilityDefinition` | — | auto-destruction refusée (`0x1837B3910`) |
| `SetupAbilityDefinition` | `_setupTime`@0x48, modificateurs@0x50..0x68 | mise en place (`0x1837B39D0`) |
| `SpawnWorkerAbilityDefinition` | (`SpawnWorkerLocation`) | produit un worker (`0x1837B3DE0`) |
| `UnloadAbilityDefinition` | `_unloadRange`@0x48, `_unloadDelay`@0x4C | décharge (`0x1837B3EA0`) |
| `UpgradeTechBuildingAbilityDefinition` | `_building`@0x48, `_tier`@0x4C, `_researchTime`@0x50 | améliore la tech (`0x1837B3F90`) |
| `WorkerAbilityDefinition` | — | capacité de worker (`0x1837B4140`) |

---

## Comportement commun

Toutes les sous-classes :

1. sont des `ScriptableObject` créés par `CreateAssetMenu` ;
2. portent 6 booléens d'affichage (`_showGroup`, `_showResourceCost`, ...) ;
3. implémentent `ToProto()` en remplissant le **oneof** `AbilityConfig` ;
4. référencent leur groupe (`_group`, `_secondaryGroup`).

**Réimplémentation** (nouvelle aptitude) :

```csharp
public sealed class MyAbilityDefinition : AbilityDefinition
{
    [SerializeField] private float _myParam;      // +0x48 typiquement
    public override AbilityConfig ToProto()
    {
        var cfg = base.ToProto();                 // champs communs
        cfg.MyAbility = new MyAbility { /* ... */ };
        return cfg;
    }
}
```

`base.ToProto()` remplit `resourceCost` (2), `prerequisite` (3), `charges` (4),
`delayable` (6), `key` (8) ; la sous-classe ajoute son champ oneof.

---

## Preuves

| Affirmation | Niveau | Preuve |
|---|---|---|
| champs/offsets | prouvé | `_abilities_api.txt`, `DiffableCs` |
| `ToProto` par type | prouvé | adresses `0x1837AF4D0`…`0x1837B4140` |
| oneof | prouvé | `_abilities_protos.txt` |

**État** : complet.

---

## Voir aussi

- [`../09_modele_de_donnees.md`](../09_modele_de_donnees.md)
- [`02_ability_configs.md`](02_ability_configs.md)
- [`../14_aptitudes_specifiques.md`](../14_aptitudes_specifiques.md)