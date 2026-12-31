# 02 — Facepunch.Steamworks

## Rôle

Couche C# au-dessus de `ISteamInventory` : convertit les exports plats en
objets (`InventoryDef`, `InventoryItem`, `InventoryRecipe`) et distribue les
callbacks aux abonnés.

## Cartographie

| Type | Rôle | VAs |
|---|---|---|
| `SteamInventory` | point d'entrée statique | `InitializeInterface` `0x180A5C7E0`, `InstallEvents` `0x180A5C8B0`, `LoadDefinitions` `0x180A5D370` |
| `InventoryDef` | définition | `GetProperty` `0x180A94EE0`, `GetRecipes` `0x180A94A70` |
| `InventoryItem` | instance possédée | — |
| `InventoryRecipe` | recette | `FromString` `0x180A97A00` |
| `Ingredient` | ingrédient | `FromString` `0x180A98280` |
| `Callback` / `Dispatch` | pompe | — |

Callback getters : `SteamInventoryResultReady_t` `0x180AC2E20` (4700),
`SteamInventoryFullUpdate_t` `0x180AC2F90` (4701),
`SteamInventoryDefinitionUpdate_t` `0x180AC3100` (4702).

## Flux

```text
InstallEvents(true)
  -> OnInventoryUpdated += b__3_0
  -> OnDefinitionsUpdated += b__3_1
b__3_0(SteamInventoryFullUpdate_t) -> InventoryUpdated(0x180A5CD20) -> GetItems
b__3_1(DefinitionUpdate)           -> LoadDefinitions(0x180A5D370)
LoadDefinitions
  -> GetDefinitions(0x180A5DC90)
  -> Set Definitions + fire OnDefinitionsUpdated
```

## Dépendances

- Exports plats fournis par le proxy.
- `System.Linq`, `System.Collections.Generic` (BCL).

## Points d'entrée

- `InventoryDef.GetProperty` : lit `_properties` rempli par `LoadDefinitions`.
- `GetRecipes` : lit la propriété `exchange`.
- `LoadDefinitions` : seul point où `Definitions` est remplacé.

## Contraintes

- `GetDefinitions()` exige `GetItemDefinitionIDs(NULL) -> true`.
- `GetItems()` exige `GetResultItems(NULL) -> true`.
- `LoadDefinitions` sort sans événement si `Definitions` est vide.
- `InventoryDef.Id` à `+0x10` ; propriétés `Dictionary` à `+0x18`.

## Exemples techniques

```csharp
// lecture d'une propriété (Facepunch)
public string GetProperty(string name) =>
    _properties.TryGetValue(name, out var v) ? v : null;

// recettes : "defid x qty, defid x qty; ..."
public InventoryRecipe[] GetRecipes() =>
    GetProperty("exchange")?.Split(';')
        .Select(s => InventoryRecipe.FromString(s, this)).ToArray();
```

## Recette

Vérifier `LoadDefinitions` :

```powershell
python -u il2cpp_disasm.py 0x180A5D370 0x180A5DC90
python -u il2cpp_disasm.py 0x180AC2F90 0x180AC3100
```

## Limites

Bibliothèque tierce : seuls ses **points d'intégration** sont documentés ; les
algorithmes internes (parsing Steam) ne sont pas réécrits.