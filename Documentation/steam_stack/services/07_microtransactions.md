# 07 — Microtransactions et achat

## Rôle

Flux d'achat d'un droit : validation, appel `StartPurchase`, attente du
résultat, relecture de l'inventaire, télémetrie BI.

## Cartographie

| Élément | VA / source |
|---|---|
| `EntitlementUnlockSourceVM.StartPurchase(SteamDigitalCurrencyType)` | `0x183B6C880` (déclencheur UI) |
| `Uncapped.SteamInventory.StartPurchase(IntKey<Entitlement>, uint)` | `0x183E8????` (voir `steam/07`) |
| `PurchaseItemStatus` | `OK, UNIQUE_ITEM_ALREADY_PURCHASED, PENDING_INVENTORY_ACTION_EXISTS, MISSING_DEFINITION, NONE` |
| `PostPurchaseTaskAsync` | `steam/07` |
| `SteamAPI_ISteamInventory_StartPurchase` | proxy (`overrides.txt`) |
| `SteamInventory.CraftItems(IntKey<Entitlement>, IntKey<Entitlement>, uint)` | `0x183E84D10` (achat en monnaie du jeu) |
| `SteamInventory.CraftItemAsync` | `0x180A5E550` → `<CraftItemAsync>d__34.MoveNext` `0x180A5FEA0` |
| `SteamAPI_ISteamInventory_ExchangeItems` | proxy (`overrides.txt`, LOT-30) |
| `FrontServerIntegration.SendBIClientWalletTelemetry` | `0x183E32250` |

## Flux

### 1.1 Argent réel (`StartPurchase`)

```text
bouton "acheter"
  -> EntitlementUnlockSourceVM.StartPurchase(currency)
     -> SteamInventory.StartPurchase(entitlement, amount)        0x183E85710
        -> SteamAPI_ISteamInventory_StartPurchase (proxy -> handle OK)
        -> PostPurchaseTaskAsync
           -> GetResultItems / GetResultStatus
           -> inventory refresh (4701 + 4702)
  -> BI : SendBIClientWalletTelemetry
```

### 1.2 Monnaie du jeu (`CraftItems` → `ExchangeItems`)

```text
ShopPurchaseItemVM.FinalizePurchaseWithSteam()                   0x183D488F0
  -> SteamInventory.CraftItems(item, currencyKey, amount)        0x183E84D10
       def.GetRecipes() (propriete "exchange") ; FindItemsForRecipe
       CraftItemAsync                                            0x180A5E550
         -> ISteamInventory.ExchangeItems (P/Invoke, MoveNext 0x180A5FEA0)
              generate = [item]
              destroy  = [instances de monnaie]
```

Le proxy implémente `ExchangeItems` : il **détruit** les instances puis
**accorde** l'item généré et, si c'est un bundle, tous ses contenus
(voir [`12_boutique.md`](12_boutique.md) §3.3).

## Dépendances

- `EntitlementConfig` (prix, `TryGetEntitlementExchangeCost`).
- Proxy (`StartPurchase`, `GetResultItems`).
- Backend (wallet) pour la persistance réelle.

## Points d'entrée

- **Proxy** : `StartPurchase` / `GetResultItems` / `ConsumeItem` /
  `GenerateItems` — c'est là qu'un achat peut être **accordé**.
- **UI** : `ShopPurchaseItemVM`, `ItemPurchaseModel`.

## Contraintes

- Le proxy **accorde** l'achat : `StartPurchase` ajoute l'item à
  `g_inventory_items` (ou fusionne la quantité), réarme le callback 4701+4702,
  et le client rafraîchit son cache (`OnSteamInventoryUpdated`).
- `ExchangeItems` (monnaie du jeu) détruit les instances demandées, accorde
  l'item généré **et le contenu de ses bundles**, puis réarme 4701+4702.
- `ConsumeItem` retire la quantité de l'instance ; `GenerateItems` /
  `AddPromoItem` / `TriggerItemDrop` accordent (avec expansion des bundles).
- `PurchaseItemStatus.UNIQUE_ITEM_ALREADY_PURCHASED` : un item déjà possédé ne
  peut pas être racheté.
- Le throttle de refresh (`7.5 s`) s'applique après l'achat.

## Exemples techniques

```c
/* accorder un achat : ajouter l'item puis réarmer le callback */
bool SteamAPI_ISteamInventory_StartPurchase(void* self,
        const int32_t* defs, const uint32_t* qtys, uint32_t n,
        int32_t* handle)
{
    for (uint32_t i = 0; i < n; i++)
        inventory_grant_def_locked(defs[i], qtys[i], 0);  /* + contenu bundle */
    *handle = inventory_arm_refresh();
    return true;
}
```

```c
/* achat en monnaie du jeu : detruire puis accorder */
bool SteamAPI_ISteamInventory_ExchangeItems(void* self, int32_t* handle,
        const int32_t* pGenerate, const uint32_t* pGenerateQty,
        uint32_t nGenerate, const uint64_t* pDestroy,
        const uint32_t* pDestroyQty, uint32_t nDestroy)
{
    /* 1. consommer les instances (monnaie) ;
       2. accorder les defs generees (avec expansion `bundle`) ;
       3. *handle = inventory_arm_refresh(); */
}
```

## Recette

```powershell
# 1. proxy deja reconstruit/installe (relay\shim\build.ps1 + install.ps1)
# 2. inventaire a jour
python -u serveur\analysis\_steam_inventory_gen.py --out _steam_inventory.txt
Copy-Item _steam_inventory.txt `
  'E:\Battle Aces (Beta)\Battle Aces (Beta) - free\Battle Aces_Data\Plugins\x86_64\steam_inventory.txt' -Force
# 3. tests hors-ligne
python -u serveur\analysis\smoke_steam_inventory.py     # LOT-25 + LOT-26
relay\shim\build\inventory_probe.exe                    # ExchangeItems + bundle
# 4. en jeu : StartPurchase puis ExchangeItems
cd 'E:\Battle Aces (Beta)\work\serveur'
node analysis/frida_run.mjs analysis/ba_purchase_test.js frontemu/frida_purchase.log
node analysis/frida_run.mjs analysis/ba_exchange_test.js frontemu/ba_exchange_test.log
#    attendu : {"ev":"BUY","present":true,...} et {"ev":"EXCH","ok":1,"present25":true,...}
```

## Limites

- Pas de **persistance** : l'inventaire muté vit en mémoire ; un redémarrage
  recharge `steam_inventory.txt`. (Le lot LOT-25 porte sur la mutation et les
  callbacks 4701+4702, pas sur un store durable.)
- Le wallet vient du backend, pas de Steam.