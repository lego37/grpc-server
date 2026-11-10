# 12 — Boutique (`MockShopData`) et achat

## Rôle

Décrire **comment la boutique du build `37822` est peuplée**, pourquoi elle
apparaissait vide, comment la rendre utilisable sans modifier le client, et le
flux exact « cliquer acheter → droit accordé ».

Preuves : `MockShopData.asset` (export `2022_3_40f1`), `MockShopData.cs`,
`ShopMainScreenVM.Initialize` (`0x183D450A0`), `EntitlementVM.RefreshViewModel`
(`0x183B6DA70`), `RewardItemVM.RefreshViewModel` (`0x183D415C0`),
`RewardItemVM.HandleItemType` (`0x183D41C40`),
`RewardItemVM.HandleBundleType` (`0x183D41EF0`),
`ShopPurchaseItemVM.FinalizePurchaseWithSteam` (`0x183D488F0`),
`SteamInventory.CraftItems` (`0x183E84D10`), `CraftItemAsync` (`0x180A5E550`),
`<CraftItemAsync>d__34.MoveNext` (`0x180A5FEA0`).

---

## 1. Fait structurant : la boutique est **côté client**

Il n'existe **aucun RPC de boutique** : la recherche dans tous les protos
(`shop`, `store`, `offer`, `catalog`, `merchant`) ne renvoie que de la
télémétrie (`BIClientShopErrorType`). La boutique est le ScriptableObject
`MockShopData` injecté par `IMenuDependenciesProvider`.

`ShopMainScreenVM.Initialize` (prouvé par désassemblage) :

```text
pour i dans _mockShopData.Featured :
    _listedFeatured[i].ItemVM.IntKey = Featured[i]._id
    _listedFeatured[i].OnClick    = <ShopPreviewElementClickedSignal>
idem _listedDailyDeals (mock +0x20) et _listedBundles (mock +0x28)
```

- les listes sont **bornées par la plus courte** (`i >= list.Count` → retour) ;
- un élément de `_listed*` **null** lève `NullReferenceException` (`0x1805E46F0`).

### 1.1 Contenu réel de l'asset (build `37822`)

```yaml
<Featured>k__BackingField:   [14, 25]
<DailyDeals>k__BackingField: [39, 87, 12, 25, 13]
<Bundles>k__BackingField:    [25, 25, 25]
```

`14`, `25`, `12`, `13` ne correspondent à **aucun** asset (ni
`CosmeticDefinition`, ni `UnitDefinition`) : ce sont des entrées de
démonstration. `39` (`ArmyColor_Barbershop`) et `87` (`Artillery`) sont réels.

### 1.2 Pourquoi l'écran était vide (mesure)

`EntitlementVM.RefreshViewModel` (`0x183B6DA70`) :

```text
si TryGetEntitlementConfig(key, out cfg) == false :
    set_Rarity(model.DefaultRarity)
    set_Name(null) ; set_ItemType(0) ; set_Price(0)
    set_HasItem(true) ; set_QuantityOwned(0)
    set_HardCurrencyPrice(0) ; set_SoftCurrencyPrice(0)
    -> carte vide, PAS de crash
sinon :
    name  = cfg.InventoryDef.GetProperty("name")
    rarity= cfg.Rarity (+0x38) ; type = cfg.ItemType (+0x1c)
    prix  = cfg.SoftCurrencyPrice (+0x30) / HardCurrencyPrice (+0x34)
```

Puis, pour l'aperçu, `RewardItemVM.RefreshViewModel` :

```text
if TryGetEntitlementConfig == false : PreviewItemUICleanUp() ; retour
if cfg.EntitlementType (+0x3c) == 1 (Bundle) : HandleBundleType(cfg)
else : HandleItemType(cfg)   // switch sur cfg.ItemType (+0x1c)
```

`HandleItemType` n'a que trois branches : `1 = Cosmetic`, `2 = Unit`,
`3 = Currency` ; un id absent des assets tombe en `Other (4)` → **aucun prefab
d'aperçu assigné**. C'était le cas de `12/13/14/25` (`type=item`).

---

## 2. Remplissage sans modifier le build

On ne touche **pas** au client : on complète les **itemdefs** servis par le
proxy. `12/13/14/25` deviennent des `type=Bundle` de **monnaie réelle** :

```text
def 12 type=bundle tags=rarity:rare      price_category=1;VLV100 \
    exchange=3x2000  bundle=2x50   name=Ace_Points_-_Starter
def 13 type=bundle tags=rarity:epic      price_category=1;VLV250 \
    exchange=3x6000  bundle=2x150  name=Ace_Points_-_Standard
def 14 type=bundle tags=rarity:legendary price_category=1;VLV500 \
    exchange=3x15000 bundle=2x400  name=Ace_Points_-_Premium
def 25 type=bundle tags=rarity:common    price_category=1;VLV50  \
    exchange=2x50    bundle=3x5000 name=War_Credits_Cache
```

Pourquoi c'est **suffisant et prouvé** :

| Besoin | Mécanisme |
|---|---|
| la carte s'affiche | `EntitlementConfig` existe → nom + rareté (`tags`) + prix SC/HC (`exchange`) |
| l'aperçu s'affiche | `EntitlementType == 1` → `HandleBundleType` → `BundlePreviewModel(bundleKey)` (contenu = monnaie, `CurrencyPreviewModel`) |
| achat avec monnaie du jeu | `exchange` → `EntitlementConfig` (+0x30 SC) → `CraftItems` |
| achat en argent réel | `price_category` → `StartPurchase` |
| l'entrée n'est pas « possédée » | pas de ligne `item 12…25` → `HasItem=false` |

Générateur : `serveur/analysis/_steam_inventory_gen.py` (`MOCK_SHOP`).
Contrôle : `_shop_entitlements_check.py` → **10/10 entrées résolvables**,
`type=bundle` pour `12/13/14/25`.

> **Reconstruction explicite** : le *contenu* (`50 HC`, `2000 SC`…) n'a aucune
> valeur retail (les ids n'existent pas). Le *mécanisme*, lui, est prouvé.

---

## 3. Flux d'achat

### 3.1 Monnaie du jeu (`CraftItems` → `ExchangeItems`)

```text
ShopPurchaseItemVM.FinalizePurchaseWithSteam()            0x183D488F0
  -> SteamInventory.CraftItems(item, currencyKey, amount) 0x183E84D10
       def = InventoryDef.FindDefinition(item)
       si amount == 0 -> NONE
       si amount > 50 -> TOO_MANY_ITEMS
       recipes = def.GetRecipes()                          (propriete "exchange")
       si aucune recette n'exige currencyKey -> NO_RECIPE_FOUND
       FindItemsForRecipe(recipe, amount, out containers)  0x183E86EC0
       CraftItemAsync(containers, def)                     0x180A5E550
         -> P/Invoke ISteamInventory.ExchangeItems          0x180A5FEA0
```

Le client envoie donc à Steam : **générer l'item**, **détruire la monnaie**.
`CraftItemStatus` : `OK=0, TOO_MANY_ITEMS=1, MISSING_DEFINITION=2,
NO_RECIPE_FOUND=3, REQUIRED_ITEMS_NOT_FOUND=4, UNIQUE_ITEM_ALREADY_PURCHASED=5,
PENDING_INVENTORY_ACTION_EXISTS=6, FAILED=7, NONE=8`.

> Le **même** chemin sert l'achat d'une **unité pour le deck** :
> `PurchaseUnitVM` remplit `ShopPurchaseItemVM` SC/HC avec
> `ItemPurchaseModel(unitEntitlement, 3|2, 1)`. Détail et mesures :
> [`05_monnaie.md`](05_monnaie.md) §6.

### 3.2 Argent réel (`StartPurchase`)

Voir [`07_microtransactions.md`](07_microtransactions.md) : overlay Steam,
`PostPurchaseTaskAsync`, relecture après 5 s.

### 3.3 Mutation dans le proxy (LOT-30)

`SteamAPI_ISteamInventory_ExchangeItems` (`relay/shim/src/proxy.c`) :

```text
1. détruire les instances de pDestroy (monnaie/objets)
2. accorder chaque pGenerate :
     - l'item lui-même,
     - ET, si sa propriété `bundle` existe, chaque `defid x qty` récursivement
3. *handle = nouveau handle + armement 4701 (full update) puis 4702 (defs)
```

L'expansion des bundles est **indispensable** : `SteamInventory.UpdateInventoryCache`
(`0x183E7FFD0`) recopie les `InventoryItem` **sans déplier** les bundles. Après
l'achat, `UpdateInventoryFromSteam(expectDifferent:true)` relit le proxy : sans
contenus accordés, les cosmétiques du bundle resteraient non possédés.
(Seul `ExchangeResult.Complete`, `0x183E76B70`, déplie le lot *en attente*.)

Deux autres exports plats sont surchargés depuis (mesurés via le journal) :

| Export | Appel | Traitement |
|---|---|---|
| `LoadItemDefinitions` | à chaque 4702 (`Facepunch SteamInventory.LoadDefinitions` `0x180A5D370`) | `true` sans appeler le vrai Steam (défs servies par `GetItemDefinitionIDs`) |
| `TransferItemQuantity` | au login, `qty=32767`, `dst=k_ItemInstanceIDInvalid` (découpage de pile de monnaie) | **ignoré** (une instance par définition ; 2 instances écraseraient la quantité dans le cache) |

---

## 4. Dépendances

- `EntitlementConfig` : `name`, `tags` (rareté), `exchange` (prix SC/HC),
  `type` (`Item/Bundle/Generator`), `bundle`.
- Proxy : `ExchangeItems`, `StartPurchase`, `GetResultItems`, callbacks.
- `SteamInventory.InventoryCache` : `IsOwned` / `GetTotalItemCount`.
- UI : `ShopMainScreenVM`, `ShopItemPreviewScreenVM`, `ShopPurchaseItemVM`.

## 5. Points d'entrée

| Objectif | Où |
|---|---|
| changer le contenu de la boutique | `MockShopData.asset` (client) — non modifiable sans rebuild |
| rendre une entrée affichable | itemdef `type=Bundle` + `bundle=` (proxy) |
| fixer un prix SC/HC | `exchange=<defid monnaie>x<qty>` |
| fixer un prix Steam | `price_category=<SteamPrice>` |
| accorder un achat | `SteamAPI_ISteamInventory_ExchangeItems` / `StartPurchase` |
| instrumenter | `tap.py`, journal du proxy |

## 6. Contraintes

- `price_category` : le ctor ne lit que le **premier token** (`;`), parsé en
  `Enum.Parse(SteamPrice, ignoreCase)`.
- `exchange` : `defid x qty` séparés par `,` dans une recette, recettes par `;`.
  La monnaie est `2 = HC (Ace Points)`, `3 = SC (War Credits)`.
- `bundle` : `defid x qty` séparés par `;`.
- Une entrée non possédée n'a **pas** de ligne `item` ; un item possédé ne peut
  pas être racheté (`UNIQUE_ITEM_ALREADY_PURCHASED`).
- Le proxy ne valide pas la recette : il applique ce que le client demande
  (`FindItemsForRecipe` a déjà filtré côté client).

## 7. Exemples techniques

```python
# serveur/analysis/_steam_inventory_gen.py
MOCK_SHOP = {
    12: ("Ace Points - Starter", "2x50", "3x2000", "1;VLV100", "rarity:rare"),
    13: ("Ace Points - Standard", "2x150", "3x6000", "1;VLV250", "rarity:epic"),
    14: ("Ace Points - Premium", "2x400", "3x15000", "1;VLV500",
         "rarity:legendary"),
    25: ("War Credits Cache", "3x5000", "2x50", "1;VLV50", "rarity:common"),
}
```

```c
/* proxy.c : expansion d'un bundle au grant */
static void inventory_grant_def_locked(int32_t definition, uint32_t qty, int depth)
{
    const inventory_def_t* def = inv_ensure_def(definition);
    inventory_add_item_locked(definition, (uint16_t)qty);
    const char* contents = inv_find_prop(def, "bundle");   /* "2x100;3x5000" */
    /* ... parse et recursion sur (defid, qty * qty) ... */
}
```

## 8. Recette

```powershell
cd 'E:\Battle Aces (Beta)\work\serveur\analysis'
python -u _steam_inventory_gen.py --out _steam_inventory.txt
python -u _shop_entitlements_check.py          # 10/10, type=bundle
# copier _steam_inventory.txt -> Plugins\x86_64\steam_inventory.txt (UTF-8 sans BOM)
# rebuild + install du proxy (relay\shim\build.ps1 puis install.ps1)
python -u ..\frontemu\smoke_cosmetic_loadout.py
# hors-ligne : mutation + expansion
build\inventory_probe.exe                       # INVENTORY PROBE OK
# en jeu : ExchangeItems reel
cd 'E:\Battle Aces (Beta)\work\serveur'
node analysis/frida_run.mjs analysis/ba_exchange_test.js
#   attendu : {"ev":"EXCH","ok":1,"present25":true,...}
```

## 9. Vérifications exécutées (2026-11-10)

| Contrôle | Résultat |
|---|---|
| `_shop_entitlements_check.py` | 10/10 résolvables ; 2 possédées (39, 87) |
| `EntitlementConfig` en jeu (`ba_entcfg_fields.js`) | `12 → type=1 rarity=2`, `13 → type=1 rarity=3`, `14 → type=1 rarity=4`, `25 → type=1 rarity=1` |
| `inventory_probe.exe` (hors-ligne) | `INVENTORY PROBE OK` : SC 10000→13000, HC 100→200, bundle 25=1 ; puis `StartPurchase(14)` : HC 200→600, bundle 14=1 |
| `ba_exchange_test.js` (en jeu) | `ok=1`, `present25=true`, `sc_after=5001`, `updates=1` |
| `ba_exchange_test.js` (unité 87) | `target=87`, `present=true`, `sc 65535→64035`, `updates=2` |
| journal proxy | `inventory ExchangeItems : 1 def(s) generee(s), 1/1 instance(s) detruite(s)` |
| journal proxy (`LoadItemDefinitions`) | `138 def(s) servies localement` (appelé 2× au login) |
| journal proxy (`TransferItemQuantity`) | `decoupage ignore ...` (2×, sans erreur) |

## 10. Limites

- Le **contenu** de `MockShopData` est figé dans le client : on ne peut ni
  ajouter ni retirer une entrée sans reconstruire l'asset.
- Les ids `12/13/14/25` ne correspondent à aucun asset : leurs noms/prix sont
  une **reconstruction**, pas des valeurs retail.
- L'inventaire muté vit **en mémoire** dans le proxy : un redémarrage recharge
  `steam_inventory.txt` (les achats ne sont pas persistés sur disque).
- Aucune icône retail : les vignettes de monnaie utilisent les visuels du
  client ; les cosmétiques restent sans `icon_url` (voir `steam/17`).

Voir aussi : [`06_bundles_generators.md`](06_bundles_generators.md),
[`07_microtransactions.md`](07_microtransactions.md),
[`../../steam/16_pont_inventaire_steam.md`](../../steam/16_pont_inventaire_steam.md).