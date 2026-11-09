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
| `FrontServerIntegration.SendBIClientWalletTelemetry` | `0x183E32250` |

## Flux

```text
bouton "acheter"
  -> EntitlementUnlockSourceVM.StartPurchase(currency)
     -> SteamInventory.StartPurchase(entitlement, amount)
        -> SteamAPI_ISteamInventory_StartPurchase (proxy -> handle OK)
        -> PostPurchaseTaskAsync
           -> GetResultItems / GetResultStatus
           -> inventory refresh (4701 + 4702)
  -> BI : SendBIClientWalletTelemetry
```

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
- `ConsumeItem` retire la quantité de l'instance ; `GenerateItems` /
  `AddPromoItem` / `TriggerItemDrop` accordent.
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
        inventory_add_item(defs[i], (uint16_t)qtys[i]);   /* mutation */
    *handle = inventory_new_handle();
    InterlockedExchange(&g_pending_full_update, *handle);   /* 4701+4702 */
    return true;
}
```

## Recette

```powershell
# 1. proxy deja reconstruit/installe (relay\shim\build.ps1 + install.ps1)
# 2. inventaire a jour
python -u serveur\analysis\_steam_inventory_gen.py --out _steam_inventory.txt
Copy-Item _steam_inventory.txt `
  'E:\Battle Aces (Beta)\Battle Aces (Beta) - free\Battle Aces_Data\Plugins\x86_64\steam_inventory.txt' -Force
# 3. test hors-ligne (achat + consommation)
python -u serveur\analysis\smoke_steam_inventory.py
#    attendu : "OK : LOT-25 ... + LOT-26 ..."
# 4. test en jeu : achat de la def 12 puis lecture du cache
cd 'E:\Battle Aces (Beta)\work'
node serveur\analysis\frida_run.mjs serveur\analysis\ba_purchase_test.js `
     serveur\frontemu\frida_purchase.log
#    attendu : EVT {"ev":"BUY","def":12,"present":true,"updates":1,...}
```

## Limites

- Pas de **persistance** : l'inventaire muté vit en mémoire ; un redémarrage
  recharge `steam_inventory.txt`. (Le lot LOT-25 porte sur la mutation et les
  callbacks 4701+4702, pas sur un store durable.)
- Le wallet vient du backend, pas de Steam.