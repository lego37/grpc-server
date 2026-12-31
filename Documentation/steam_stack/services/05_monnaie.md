# 05 — Monnaie digitale (SC / HC)

## Rôle

Représenter les deux monnaies du jeu comme des **entitlements** :
`UncappedSoftCurrency = 3`, `UncappedHardCurrency = 2`.

## Cartographie

| Élément | Valeur / VA |
|---|---|
| `SteamDigitalCurrencyType` | `Invalid=0`, `UncappedHardCurrency=2`, `UncappedSoftCurrency=3` |
| `ToEntitlement` | `0x183E7AC60` — **identité** (`(IntKey<Entitlement>)currency`) |
| `EntitlementExchangeCost` | `ctor` `0x183E33CB960` (type, ent, montant) |
| `DigitalCurrencyVM.Count` | lie `GetTotalItemCount(monnaie)` |

## Flux

```text
itemdef monnaie  : def 3 type=Item tags=Common;currency name=Currency_3
                   item 3 100000
GetTotalItemCount(3) -> somme des quantités des items de def 3
DigitalCurrencyVM.Count -> texte SC
```

Un achat à 500 SC se déclare sur l'item vendu :

```text
exchange=3x500        # ou 2x100 pour 100 HC
```

## Dépendances

- `InventoryCache` (comptage).
- `EntitlementConfig` (coûts d'échange).
- UI : `DigitalCurrencyVM`, `UIPlayerFunds`.

## Points d'entrée

- Ajouter une monnaie : `def <id>` + `item <id> <montant>`.
- Donner un prix : `exchange=<id_monnaie>x<montant>`.

## Contraintes

- Le montant est un **item** : c'est la quantité qui fait le solde.
- `ToEntitlement` étant l'identité, l'id de monnaie **est** l'entitlement.
- Un achat en monnaie du jeu **décrémente réellement** via le proxy :
  `CraftItems` → `CraftItemAsync` → `ExchangeItems` (détruit la monnaie,
  accorde l'item). Voir §6 et
  [`12_boutique.md`](12_boutique.md) §3.3.

---

## 6. Achat d'une unité pour le deck (même monnaie, même chemin)

### 6.1 Déclencheur (côté deck)

`UnitDeckSlotVM.OnUnitDeckSlotClicked` (`0x183CEF570`) : si l'unité du slot
n'est **pas débloquée**, le client ouvre le dialogue d'achat :

```csharp
if (HasUnit && !_accountService.IsUnitUnlocked(Model.UnitType))
{
    _menuFlowController.TravelToScreen(new UILinkWithModel {
        PrefabKey = 88,                              // PurchaseUnitVM
        Model = new PurchaseUnitModel(Model.UnitType)
    });
    return;
}
```

Voir [`../../deck_unite/fonctions/09_ui_deck.md`](../../deck_unite/fonctions/09_ui_deck.md) §3.4.

### 6.2 `PurchaseUnitVM.RefreshViewModel` — `0x183D40C80` (prouvé)

```text
model       = get_Model()                     // PurchaseUnitModel
unitKey     = model.EntityKey (+0x10)
_unitPreviewVM.Model = new UnitPreviewModel(unitKey)
unitDef     = StaticTables.GetElement<UnitDefinition>(unitKey)
entitlement = unitDef[+0x140]                 // UnitDefinition.EntitlementKey
si _scPurchaseVM(+0x60).Model != null :
    _scPurchaseVM.Model = new ItemPurchaseModel(entitlement, 3, 1)   // SC
si _hcPurchaseVM(+0x68).Model != null :
    _hcPurchaseVM.Model = new ItemPurchaseModel(entitlement, 2, 1)   // HC
```

`ItemPurchaseModel` : `Item` `IntKey<Entitlement>` (+0x10), `CurrencyType`
`SteamDigitalCurrencyType` (+0x14), `Amount` (+0x18).

### 6.3 Achat effectif

`PurchaseUnitVM.FinalizePurchase` (fine enveloppe, `0x183D40C20`) laisse le
`ShopPurchaseItemVM` faire l'achat :

```text
ShopPurchaseItemVM.FinalizePurchaseWithSteam()       0x183D488F0
  -> SteamInventory.CraftItems(entitlement, currency, 1)  0x183E84D10
       recette = EntitlementConfig (+0x28) filtree par currency
       FindItemsForRecipe -> CraftItemAsync -> ExchangeItems (proxy)
  -> IsOwned(unitDef[+0x140]) devient vrai
```

Les **prix** affichés viennent de `EntitlementConfig` : `+0x30` = SC,
`+0x34` = HC (issus de `exchange=2x…;3x…`). Preuve : `EntitlementVM.RefreshViewModel`
(`0x183B6DA70`) lit `[cfg+0x34]` / `[cfg+0x30]`.

### 6.4 Déblocage / possession

`IsUnitUnlocked` (`0x183E2E300`) = `GetUnitUnlockedFlags(...) > 0`
(`test eax,eax ; setg al`). `GetUnitUnlockedFlags` (`0x183E2E320`), bits
**mesurés** au désassemblage :

| Flag | Origine |
|---:|---|
| `4` (bit 2) | `SteamInventory.IsOwned(UnitDefinition+0x140)` (`or esi,4`, `0x183E2E4E4`) |
| `8` (bit 3) | `IsUnitInFreeRotation(unitType)` (`or esi,8`, `0x183E2E513`) — **appartenance** à `free_unit_rotation.unit_list` |
| `16` (bit 4) | flag global d'`AccountData` (`[..+0x18] & 0x10`, `0x183E2E536`) |

Conséquence d'émulation : servir **toutes** les unités dans la rotation les
rend `unlocked` (flag 8) et le dialogue d'achat ne s'ouvre jamais. FrontEmu
exclut donc les unités vendues de `free_unit_rotation` :

```python
# front_emu.py
PURCHASABLE_UNIT_TYPES = (1, 2, 6, 41, 49)   # Gunbot, Wasp, MissileBot,
                                             # Shocker, Artillery (UnitType)
# free_unit_ids() retire ces UnitType de la rotation `all`.
```

Ainsi, pour une unité vendue : `flags = 0` (non possédée, hors rotation, flag
global `feature_flags & 0x10 = 0`) → `IsUnitUnlocked` faux → le clic de slot
ouvre `PurchaseUnitVM`. L'achat bascule le flag `4` (Owned).

### 6.5 Reconstruction des prix (explicite)

Les itemdefs retail des unités ne portent **ni `exchange` ni `price_category`**
(le cache Steam ne les fournit pas). `_steam_inventory_gen.py` déclare donc :

```python
PURCHASABLE_UNITS = {
    78:  ("1;VLV25",  "2x25;3x500"),     # Gunbot
    84:  ("1;VLV100", "2x120;3x2500"),   # Shocker
    87:  ("1;VLV75",  "2x75;3x1500"),    # Artillery (déjà dans MockShopData)
    114: ("1;VLV50",  "2x50;3x1000"),    # MissileBot
    118: ("1;VLV50",  "2x40;3x750"),     # Wasp
}
```

Une unité listée est servie **sans ligne `item`** (donc non possédée) avec
`exchange` + `price_category` ; les autres restent `item <ent> 1`.

### 6.6 Mesures (2026-11-10)

| Contrôle | Résultat |
|---|---|
| `EntitlementConfig` en jeu | `78/84/87/114/118 → itemType=2` (Unit), `type=0` (Item) |
| prix SC/HC lus | `87 → sc=1500 hc=75`, `78 → 500/25`, `114 → 1000/50`, `84 → 2500/120`, `118 → 750/40` |
| achat en jeu (`ExchangeItems`) | `target=87, present=true, sc 65535→64035, updates=2` |
| `GetUnitUnlockedFlags` (`ba_unlock.js`) | unités `1, 2, 6, 41, 49` → `flags=0` (donc `IsUnitUnlocked=false`) ; rotation servie : `62` unités (avant 67) |
| `_shop_entitlements_check.py` | `87` (DailyDeals) passe **non possédée** ; 10/10 résolvable |

```powershell
cd 'E:\Battle Aces (Beta)\work\serveur'
node analysis/frida_run.mjs analysis/ba_entcfg_fields.js   # itemType/prix
set BA_TARGET=87 & set BA_CURRENCY=3 & set BA_DESTROY_QTY=1500
node analysis/frida_run.mjs analysis/ba_exchange_test.js frontemu/ba_unit_purchase.log
#   attendu : {"ev":"EXCH","ok":1,"target":87,"present":true,...}
```

> Le build expérimental Unity 6 (`unity/MainProjectBuild2`) est une
> **reconstruction** : sa gestion de la monnaie est incomplète. Cette fiche
> décrit le comportement **retail** (build `37822`), qui sert de référence.

## Exemples techniques

```text
def 3 type=Item tags=Common;currency price_category=None name=Currency_3
item 3 100000
```

## Recette

```powershell
python -u _shop_entitlements_check.py   # verifie la couverture
```

## Limites

Le solde « serveur » (wallet) est distinct : il vient des télémetries/BI et du
profil, pas de l'inventaire Steam.