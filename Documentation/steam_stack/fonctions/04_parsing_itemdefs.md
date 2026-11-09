# 04 — Parsing des itemdefs (bundle, generator, exchange)

**Méthodes** : `RuntimeBundle` `0x183E78E40`, `UnpackBundle` `0x183E79B40`,
`UnpackGenerator` `0x183E7A2B0`, `InventoryDef.GetRecipes` `0x180A94A70`,
`InventoryRecipe.FromString` `0x180A97A00`,
`Ingredient.FromString` `0x180A98280`.

## 1. `bundle`

```text
s = GetProperty("bundle")            // "39x1;120x1"
pour chaque part de s.Split(';') :
    (defid, qty) = part.Split('x')
    items += { EntitlementKey = int(defid), Amount = int(qty) }
```

## 2. `generator_content`

```text
s = GetProperty("generator_content")
pour chaque part de s.Split(';') :
    (defid, val) = part.Split('x')
    item = ParseInt(defid)
    si item.IsGenerator() : UnpackGenerator(item, ...)   // recursif
    si item.IsBundle()    : UnpackBundle(item, ...)      // recursif
    sinon                 : stats[item] += Parse(val)
```

## 3. `exchange` (recettes / coûts)

```text
s = GetProperty("exchange")          // "3x500" ou "2x100,3x500;..."
pour chaque recette de s.Split(';') :
    pour chaque ingredient de recette.Split(',') :
        (defid, qty) = ingredient.Split('x')
        Ingredient { DefId = int(defid), Count = int(qty) }
```

Les ingrédients dont le defid est une **monnaie** (`2` HC, `3` SC) deviennent
les prix SC/HC (`EntitlementExchangeCost`).

## Pseudo-code (bundle)

```csharp
public RuntimeBundle(InventoryDef def)
{
    var s = def.GetProperty("bundle");
    BundleItems = s.Split(';')
        .Select(p => p.Split('x'))
        .Select(a => new RuntimeBundleItem
        {
            EntitlementKey = new IntKey<Entitlement>(uint.Parse(a[0])),
            Amount = int.Parse(a[1]),
        }).ToArray();
}
```

## Preuves

Littéraux désassemblés : `"bundle"` site `0x183E78E9D`, `"generator_content"`
site `0x183E7A392`, `"exchange"` site `0x180A94AE7`, séparateurs `;` (`0x3b`), `,` (`0x2c`),
`x` (`0x78`).

## Limites

Format retail exact inconnu (itemdefs Valve non livrés) ; la grammaire ci-dessus
est celle que le client **accepte et parse** (prouvée par le désassemblage).