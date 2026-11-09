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

- Le proxy actuel renvoie un handle **sans** ajouter l'item : l'achat ne donne
  rien (limite).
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

1. Ajouter `inventory_add_item` (append sous verrou exclusif).
2. Recompiler, installer, relancer.
3. Acheter un item de la boutique mock et vérifier `IsOwned` (Frida
   `ba_unlock.js`).

## Limites

Pas de `ConsumeItem` réel, pas de persistance (l'inventaire est rechargé depuis
le fichier au démarrage). Le wallet vient du backend, pas de Steam.