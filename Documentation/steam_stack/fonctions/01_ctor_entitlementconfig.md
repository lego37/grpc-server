# 01 — `EntitlementConfig(InventoryDef)`

**Signature** : `EntitlementConfig(InventoryDef inventoryDef)`
**VA** : `0x183E74AF0`

## Algorithme

```text
this._inventoryDef = inventoryDef            // +0x10
s = inventoryDef.GetProperty("tags")         // 0x180A94E59
si s != null :
    pour chaque valeur de RarityType :
        nom = valeur.ToString()
        si s.IndexOf(nom, ignoreCase) >= 0 :
            (écrit un champ local ; _rarity reste 0 en pratique)
type = inventoryDef.GetProperty("type")      // 0x183E75232
this._entitlementType = Enum.Parse(type, ignoreCase: true)   // 0x1813F8D50
switch (_entitlementType) :
    Item(0)      : _entitlementItemType = Other(4)
    Bundle(1)    : _runtimeBundle        = new RuntimeBundle(def)          // 0x183E78E40
    Generator(2) : _runtimeGeneratorStats= new RuntimeGeneratorStats(def)  // 0x183E79610
price = inventoryDef.GetProperty("price_category")   // 0x183E754C2
_steamPrice = Enum.Parse(StaticTables.SteamPrice, price.Split(';')[0], ignoreCase)
recipes = inventoryDef.GetRecipes()                  // 0x180A94A70 (propriété "exchange")
_entitlementExchangeCosts = recipes -> EntitlementExchangeCost[]
```

## Pseudo-code réimplementable

```csharp
public EntitlementConfig(InventoryDef def)
{
    _inventoryDef = def;
    var tags = def.GetProperty("tags");
    // (le build ne renseigne pas _rarity : mesure ba_entcfg_fields.js)
    _entitlementType = (EntitlementType)Enum.Parse(
        typeof(EntitlementType), def.GetProperty("type"), ignoreCase: true);
    switch (_entitlementType)
    {
        case EntitlementType.Item:      _entitlementItemType = EntitlementItemType.Other; break;
        case EntitlementType.Bundle:    _runtimeBundle = new RuntimeBundle(def); break;
        case EntitlementType.Generator: _runtimeGeneratorStats = new RuntimeGeneratorStats(def); break;
    }
    var price = def.GetProperty("price_category");
    if (price != null)
        _steamPrice = (SteamPrice)Enum.Parse(typeof(SteamPrice),
                                            price.Split(';')[0], true);
    _entitlementExchangeCosts = def.GetRecipes()
        .Select(r => new EntitlementExchangeCost(r)).ToList();
}
```

## Limites

- `type` absent → `Enum.Parse` lève : toujours fournir `type`.
- `_rarity` n'est pas pilotable par itemdef dans ce build (mesure).
- `_entitlementItemType` est écrasé plus tard par
  `PostLoadEntitlementAssignAsCosmetic/Unit`.

## Preuves

Désassemblage `0x183E74AF0` ; mesure `ba_entcfg_fields.js` (126 configs,
`itemType` 1/2/4, `type` 0, `rarity` 0).