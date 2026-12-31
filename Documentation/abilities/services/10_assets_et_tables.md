# services/10 — Tables d'assets

**Namespace** : `Uncapped`. **État** : **complet**.

| Type | Rôle | Asset |
|---|---|---|
| `AbilityTable` | catalogue `IntKey<Ability>` → `AbilityDefinition` | `AbilityTable.asset` |
| `AbilityPresentationTable` | `IntKey<AbilityPresentationElement>` → icône/nom | `AbilityPresentationTable.asset` |
| `AbilityRepeatTimeTable` | `AbilityCastType` → `AbilityRepeatTimeElement` | `AbilityRepeatTimeTable.asset` |
| `ActiveAbilityGroupTable` | groupes d'aptitudes actives du deck | [`../deck_unite/`](../../deck_unite/README.md) |

---

## Comportement

- Ce sont des `ScriptableObject` **vides en code** : la logique de recherche est
  héritée de `IntegerTable<,>` (indexation par `IntKey`).
- Ils alimentent `StaticGameData`, utilisé par `AbilityConfig.FromProto`
  (`0x183E6B810`) pour résoudre les `IntKey` en objets.
- `AbilityRepeatTimeTable` sert à `AbilityButtonAction`
  (`_abilityRepeatTimeTable` `+0x1A8`) pour la cadence de cast maintenu
  (`AbilityRepeatTimeElement.InitialDelay`/`RepeatCadence`).

---

## Réimplémentation

```csharp
public sealed class AbilityTable : IntegerTable<Ability, AbilityDefinition> { }
public sealed class AbilityPresentationTable : IntegerTable<AbilityPresentationElement, AbilityPresentationElement> { }
public sealed class AbilityRepeatTimeTable : IntegerTable<AbilityCastType, AbilityRepeatTimeElement> { }
public sealed class ActiveAbilityGroupTable : IntegerTable<ActiveAbilityGroup, ActiveAbilityGroup> { }
```

---

## Preuves

| Affirmation | Niveau | Preuve |
|---|---|---|
| assets présents | prouvé | `_abilities_assets2.py` (`AbilityTable.asset`, ...) |
| usage par `AbilityButtonAction` | prouvé | champ `_abilityRepeatTimeTable` `+0x1A8` |
| résolution via `StaticGameData` | prouvé | `0x183E6B810` |

**État** : complet.

---

## Voir aussi

- [`../10_assets_et_chargement.md`](../10_assets_et_chargement.md)
- [`../deck_unite/01_cartographie_stack.md`](../../deck_unite/01_cartographie_stack.md)