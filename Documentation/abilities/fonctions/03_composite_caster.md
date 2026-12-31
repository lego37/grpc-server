# fonctions/03 — `CompositeAbilityCaster` (ordre LIFO)

**Rôle** : prouver l'ordre de résolution du cast « unité ou sol ».

**État** : **complet**.

---

## 1. Champs

| Offset | Champ | Type |
|---:|---|---|
| `+0x10` | `_abilityCasterStack` | `Stack<IAbilityCaster>` |
| `+0x18` | `_cachedCasterInputResults` | `List<CasterInputResult>` |
| `+0x20` | `_queueCast` | bool |
| `+0x21` | `_isRepeatCast` | bool |
| `+0x24` | `_mapPerspective` | `Perspective` |

## 2. `AddToStack(caster)` — `0x18379FB10`

```text
_abilityCasterStack.Push(caster)     // List/Stack.Add ; methode repliee 0x18261A000
```

## 3. `ProcessPointerInput` / `ProcessMapInput` — `0x18379F050` / `0x18379F7A0`

```text
_cachedCasterInputResults.Clear()                  // Clear(Array, 0, Count) 0x1835C1AC0
foreach caster in _abilityCasterStack:             // Stack enumerator : haut -> bas
    result = caster.ProcessPointerInput(...)
    if result.Command != null:  return result      // premier qui produit une commande
    if result.IsHoveringOverUnit: hovering = true
return default
```

Preuve : `inc [rcx+0x1C]` / `[rcx+0x18]=0` (List.Clear), itération
`0x182E82CF0` (Stack/List enumerator), `test rax,rax` sur `Command`,
`cmp byte [rsp+0xD8], al` sur `IsHoveringOverUnit`.

## 4. Ordre pour `TargetUnitOrGround`

Dans `InstantiateCasterForAbility` (`0x18379DF10`), le composite est construit
puis on empile **d'abord** le sol (`TargetGroundAbilityCaster`, `0x18379E1C7`)
et **ensuite** l'unité (`TargetUnitAbilityCaster`, `0x18379E263`).

`Stack` énumère du **dernier empilé** au **premier** → l'**unité est testée
avant le sol**. Si aucune unité ne matche, le sol est utilisé.

## 5. Réimplémentation

```csharp
public CasterInputResult ProcessPointerInput(UnitSelectionSet selection,
                                             Vector2 position, bool previewOnly)
{
    _cachedCasterInputResults.Clear();
    foreach (IAbilityCaster caster in _abilityCasterStack)   // LIFO
    {
        CasterInputResult r = caster.ProcessPointerInput(selection, position, previewOnly);
        _cachedCasterInputResults.Add(r);
        if (r.Command != null) return r;
    }
    return default;
}
```

## 6. Preuves

| Affirmation | Niveau | Preuve |
|---|---|---|
| `AddToStack` = `Push` | prouvé | `0x18379FB10` |
| parcours LIFO | prouvé | `0x18379F050` |
| ordre d'empilement (sol puis unité) | prouvé | `0x18379DF10` |

**État** : complet.

---

## 7. Voir aussi

- [`02_caster_factory.md`](02_caster_factory.md)
- [`../services/04_ability_casters.md`](../services/04_ability_casters.md)