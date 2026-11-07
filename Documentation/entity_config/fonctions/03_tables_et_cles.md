# fonctions/03 — Tables et clés

**Rôle** : prouver le mécanisme `IntegerElement`/`IntKey`/`IntTable`.
**État** : **complet**.

---

## 1. `IntegerElement.get_ID` — `0x180856A20`

```asm
mov eax, [rcx+0x14]     ; _id
ret
```

## 2. `IntegerElement.OnDuplicateKeyFound(uint)` — `0x180856A30`

```asm
mov [rcx+0x14], edx     ; _id = newKey
ret
```

## 3. `IntegerElement.SetIsMarkedForEdit(bool)` — `0x18080CCA0`

```asm
mov [rcx+0x10], dl      ; _edit = value
ret
```

## 4. `IntegerElement.get_IsMarkedForEdit` — `0x18090FD60`

```asm
movzx eax, byte [rcx+0x10]
ret
```

## 5. `IntKey.Name` — `0x1818FCB40`

Chaînes résolues :

| Cas | Chaîne | Adresse |
|---|---|---|
| custom | `"Custom Key"` | `0x186B2F798` |
| valide | `"ID = {0} (IntKey<{1}>)"` | `0x186B2F7B8` |
| invalide | `"[Invalid Key {0}]"` | `0x186B2F7A8` |
| id 0 | `"INVALID_SELECTION"` | `0x186B2F6F8` |
| préfixe | `"IntSwitch"` | `0x186B2F7D8` |

## 6. `IntKey.IsValid` — `0x1818FD140` et `IntKey.ToProto` — `0x1818FC940`

`IsValid` et `ToProto` opèrent sur `_id` (`uint`) ; `ToProto` renvoie l'id.

## 7. `IntTable.RebuildFastLookup` — `0x1818FDFA0`

```text
nouveau Dictionary<uint, TElement>           // [rsi+0x18]
pour chaque element de _elements ([rsi+0x20]) :
    clé = element._id ([rdx+0x14])
    _fastLookUp[clé] = element
```

## 8. `IntTable.GetElementByID` — `0x1818FE120`

Résolution via `_fastLookUp` (`[rcx+0x18]`) avec repli sur `_elements`
(`[rcx+0x18]`/`[+0x20]`) ; utilise `StaticTables` pour la résolution de type.

## 9. Réimplémentation

Voir [`../11_tables_et_integer_element.md`](../11_tables_et_integer_element.md) §8.

## 10. Preuves

| Affirmation | Niveau | Preuve |
|---|---|---|
| `_id`@`0x14`, `_edit`@`0x10` | prouvé | `0x180856A20`, `0x18090FD60` |
| `OnDuplicateKeyFound` écrit `_id` | prouvé | `0x180856A30` |
| `SetIsMarkedForEdit` écrit `_edit` | prouvé | `0x18080CCA0` |
| `Custom Key` / `Invalid Key` | prouvé | `0x1818FCB40` |
| `RebuildFastLookup` clé = `_id` | prouvé | `0x1818FDFA0` |

**État** : complet.

---

## 11. Voir aussi

- [`../services/04_tables_et_cles.md`](../services/04_tables_et_cles.md)
- [`../11_tables_et_integer_element.md`](../11_tables_et_integer_element.md)