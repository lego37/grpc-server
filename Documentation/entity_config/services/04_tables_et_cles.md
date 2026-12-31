# services/04 — Tables et clés

**Namespace** : `Uncapped`. **État** : **complet**. **Types** : 9.

| Type | Genre | Base | Champs (offset) | Rôle |
|---|---|---|---|---|
| ``IntegerElement`2`` | class (abstraite) | `IIntegerElement, IComparable` | `_edit`@`0x10`, `_id`@`0x14` | élément indexé |
| ``IntTable`2`` | class (abstraite) | `ScriptableObject, IIntTable` | `_fastLookUp`@`0x18`, `_elements`@`0x20` | catalogue |
| ``IntKey`1`` | struct | `IIntKey, IComparable, IEquatable` | `_id`@`0x0` | clé sérialisée |
| `IIntegerElement` | interface | — | — | `ID`, `GetName` |
| `IIntKey` | interface | — | — | `ID`, `Name`, `ToProto` |
| `IIntTable` | interface | — | — | `Elements`, `ElementType`, `TableType`, ... |
| `IntKeyConsts` | class (static) | — | — | `InvalidKeyId=0`, `CustomKeyId=0xFFFFFFFF` |
| `IntKeyTypeSelectorAttribute` | class | `Attribute` | — | sélecteur de type |
| `IntKeyValueDropdownSourceAttribute` | class | `Attribute` | `DropdownValuesGetter`@`0x10` | source du dropdown |

---

## Récapitulatif des VA

| Membre | VA |
|---|---|
| `IntegerElement.get_ID` | `0x180856A20` |
| `IntegerElement.OnDuplicateKeyFound` | `0x180856A30` |
| `IntegerElement.SetIsMarkedForEdit` | `0x18080CCA0` |
| `IntegerElement.get_IsMarkedForEdit` | `0x18090FD60` |
| `IntKey.IsValid` | `0x1818FD140` |
| `IntKey.get_Name` | `0x1818FCB40` |
| `IntKey.ToProto` | `0x1818FC940` |
| `IntTable.Contains` | `0x1818FE070` |
| `IntTable.GetElementByID` | `0x1818FE120` |
| `IntTable.RebuildFastLookup` | `0x1818FDFA0` |
| `IntTable.GetMaxId` | `0x1818FDBC0` |
| `IntTable.TryFindFirstIdMatching` | `0x1818FDDA0` |

## Réimplémentation

Voir [`../11_tables_et_integer_element.md`](../11_tables_et_integer_element.md) §8.

## Preuves

| Affirmation | Niveau | Preuve |
|---|---|---|
| `_id`@`0x14`, `_edit`@`0x10` | prouvé | `0x180856A20` / `0x18090FD60` |
| `CustomKeyId=0xFFFFFFFF` | prouvé | `IntKeyConsts.cs`, `0x1818FCB40` |
| `IntTable` dict + array | prouvé | `0x1818FDFA0` |

**État** : complet.

---

## Voir aussi

- [`../11_tables_et_integer_element.md`](../11_tables_et_integer_element.md)
- [`../collections/`](../../collections/README.md) (LOT-02)