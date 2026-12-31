# 04 — Entitlements (`EntitlementConfig`)

## Rôle

Décrire un droit achetable/possédable : type, rareté, prix, contenu, et servir
de clé entre le jeu (`IntKey<Entitlement>`) et Steam (`SteamItemDef_t`).

## Cartographie

| Offset | Champ |
|---:|---|
| `0x10` | `_inventoryDef` |
| `0x1C` | `_entitlementItemType` |
| `0x20` | `_cosmeticKey` |
| `0x24` | `_entityKey` |
| `0x28` | `_entitlementExchangeCosts` |
| `0x30/0x34` | coût SC / HC |
| `0x38` | `_rarity` (mesuré 0) |
| `0x3C` | `_entitlementType` |
| `0x40` | `_steamPrice` |
| `0x48` | `_runtimeBundle` |
| `0x50` | `_runtimeGeneratorStats` |

| Méthode | VA |
|---|---|
| `ctor(InventoryDef)` | `0x183E74AF0` |
| `get_Key` | `0x183E76280` |
| `get_Name` | `0x183E76230` |
| `IsOwned` | `0x183E75D30` |
| `PostLoadEntitlementAssignAsCosmetic` | `0x183E75B30` |
| `PostLoadEntitlementAssignAsUnit` | `0x183E75B90` |
| `PostLoadEntitlementFoundInBundle/Generator` | `0x183E75BF0` / `0x183E75C90` |

## Flux

```text
OnSteamDefinitionsUpdated
  pour chaque def : config = new EntitlementConfig(def)
    _inventoryDef = def
    lire tags, type, price_category, exchange
    type=Bundle    -> new RuntimeBundle(def)
    type=Generator -> new RuntimeGeneratorStats(def)
  EntitlementCache.Add(def.Id, config)
  puis, pour chaque CosmeticDefinition / UnitType :
    PostLoadEntitlementAssignAsCosmetic/Unit(Key)
```

## Dépendances

- Facepunch `InventoryDef` (propriétés).
- `RuntimeBundle`/`RuntimeGeneratorStats` (contenu).
- `StaticTables` (rattachement cosmétique/unité).

## Points d'entrée

- `EntitlementCache` (`+0x40`) : rempli par 4702.
- `get_Key` : identité `IntKey<Entitlement> == itemdefid`.
- `IsOwned` : `SteamInventory.IsOwned(get_Key())`.

## Contraintes

- `get_Key` exige `_inventoryDef != null` (sinon throw).
- `EntitlementItemType` **n'est pas** lu dans l'itemdef : il est posé par
  `PostLoadEntitlementAssignAs*` (1/2) ou `Other` (4) pour `Item`.
- `_rarity` reste 0 dans ce build (mesure).

## Exemples techniques

```csharp
public IntKey<Entitlement> Key =>
    new IntKey<Entitlement>((uint)_inventoryDef.Id);   // 0x183E76280

public bool IsOwned() =>
    SteamInventory.IsOwned(Key);                        // 0x183E75D30
```

## Recette

```powershell
node serveur\analysis\frida_run.mjs serveur\analysis\ba_entcfg_fields.js frontemu\frida_entcfg.log
```

## Limites

La rareté et les `EntitlementDefinition` retail ne sont pas fournies par le
build (cf. `07_pieges_et_limites.md` §5).