# services/03 — Table de prédicats

**Namespace** : `Uncapped`. **État** : **complet**. **Types** : 2.

| Type | Base | Champs (offset) | Rôle |
|---|---|---|---|
| `EntityConfigPredicateElement` | `IntegerElement<EntityConfigPredicateElement, EntityConfigPredicateTable>` | `Name`@`0x18` (string), `Predicate`@`0x20` (`[SerializeReference] IEntityConfigPredicate`) | une entrée de table |
| `EntityConfigPredicateTable` | `IntTable<EntityConfigPredicateElement, EntityConfigPredicateTable>` | — | catalogue (`[CreateAssetMenu]`) |

---

## Comportement

- `EntityConfigPredicateTable` est un asset `[CreateAssetMenu(fileName =
  "EntityConfigPredicateTable", menuName = "Scriptable Objects/Tables/Entity
  Config Predicate Table")]`.
- `EntityConfigPredicateElement.GetName()` (`0x183E1CA80`) renvoie `Name`.
- L'`_id` héritée (`IntegerElement`, `+0x14`) est la clé ; la table fournit la
  résolution par `IntKey<EntityConfigPredicateElement>`.

## Réimplémentation

```csharp
[CreateAssetMenu(fileName = "EntityConfigPredicateTable",
    menuName = "Scriptable Objects/Tables/Entity Config Predicate Table", order = 1)]
public sealed class EntityConfigPredicateTable
    : IntTable<EntityConfigPredicateElement, EntityConfigPredicateTable> { }

public sealed class EntityConfigPredicateElement
    : IntegerElement<EntityConfigPredicateElement, EntityConfigPredicateTable>
{
    public string Name;                                   // 0x18
    [SerializeReference] public IEntityConfigPredicate Predicate; // 0x20
    public override string GetName() => Name;             // 0x183E1CA80
}
```

## Preuves

| Affirmation | Niveau | Preuve |
|---|---|---|
| champs/offsets | prouvé | `_entityconfig_api.txt` |
| `GetName()` renvoie `Name` | prouvé | `0x183E1CA80` |
| `[CreateAssetMenu]` | prouvé | source |

**État** : complet.

---

## Voir aussi

- [`04_tables_et_cles.md`](04_tables_et_cles.md)
- [`../11_tables_et_integer_element.md`](../11_tables_et_integer_element.md)