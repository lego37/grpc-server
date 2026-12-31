# 02 — Flux d'exécution

**Rôle** : décrire **dans l'ordre** ce qui s'exécute, du chargement de la DLL au
contenu de la boutique, avec la preuve de chaque étape.

## 1. Séquence de boot

```text
1. Unity charge steam_api64.dll  (le proxy)
2. proxy DllMain -> load_config() -> lit steam_api64_relay.ini
3. SteamAPI_Init (export) -> renvoie true
4. Uncapped.SteamInventory.Init (0x183E7E6F0)
      -> SteamInventory.InstallEvents(true) (Facepunch, 0x180A5C8B0)
      -> add_OnInventoryUpdated (0x180A5CE30)
5. SteamAPI_ManualDispatch_GetNextCallback  (boucle de pompe du client)
6. GetAllItems -> handle ; proxy arme g_pending_full_update
7. GetNextCallback -> proxy emet 4701 SteamInventoryFullUpdate_t
8. Facepunch InventoryUpdated(0x180A5CD20) -> GetItems(false)
      -> SteamAPI_ISteamInventory_GetResultItems(handle, ...)
9. Uncapped.OnSteamInventoryUpdated (0x183E80F10)
      -> ValidateInventoryChanged
      -> UpdateInventoryCache (0x183E7FFD0)   // InventoryCache (+0x30)
      -> SplitStacksIfNecessary (0x183E89D30)
      -> HasReceivedFirstInventoryUpdate = true
      -> publish SteamInventoryUpdatedSignal
10. GetNextCallback -> proxy emet 4702 SteamInventoryDefinitionUpdate_t
11. Facepunch InstallEvents b__3_1 (0x180A5EFE0) -> LoadDefinitions (0x180A5D370)
      -> GetDefinitions (0x180A5DC90) -> GetItemDefinitionIDs + GetItemDefinitionProperty
      -> evenement OnDefinitionsUpdated
12. Uncapped.OnSteamDefinitionsUpdated (0x183E812B0)
      -> pour chaque def : new EntitlementConfig(def)  // ctor 0x183E74AF0
      -> EntitlementCache.Add(def.Id, config)          // +0x40
      -> boucles cosmetiques / unites / bundles / generateurs
      -> publish SteamDefinitionsUpdatedSignal
13. Login : FinalizeLoginResponse attend HasReceivedFirstInventoryUpdate -> OK
```

## 2. Preuves d'exécution (journal proxy, 2026-11-09)

```text
inventory loaded: 122 item(s), 126 itemdef(s)
inventory GetItemDefinitionIDs count-query -> 126
inventory GetAllItems -> handle 2 (122 item(s)) ; full-update callback arme
inventory GetResultStatus(2) -> 1
inventory SteamInventoryFullUpdate_t callback (handle 2)
inventory GetResultItems(2) count-query -> 122
inventory SteamInventoryDefinitionUpdate_t callback
inventory tags(def=47) = [Common;army_color]
```

Côté client : `[Front] FinalizeLoginResponse Login successful!`.

Frida (`ba_entcache.js`) : `EntitlementCache` = **126 clés**
(`2,3,12,13,14,25,32,…,256`).

## 3. Rafraîchissement périodique

`UpdateInventoryFromSteam` (`0x183E85C60`) :

```text
si !IsConnected || !SteamClient.IsValid -> return
si InventoryUpdateRequestQueued || OutstandingRequest || OustandingCallsInParallel -> return
si (Now - TimeLastRequestedInventoryUpdate) < 7.5 s et forcedDelay == 0 -> return
UpdateInventoryFromSteamInternal()
```

Chaque `GetAllItems` réarme 4701 puis 4702 (le proxy émet les deux).

## 4. Deux caches, deux usages

| Cache | Rempli par | Lu par |
|---|---|---|
| `InventoryCache` (+0x30) / `PendingInventoryCache` (+0x38) | 4701 → `UpdateInventoryCache` | `IsOwned`, `GetTotalItemCount` |
| `EntitlementCache` (+0x40) | 4702 → `OnSteamDefinitionsUpdated` | `EntitlementVM`, `TryGetEntitlementConfig`, boutique/collection |

> Confondre les deux est l'erreur qui laisse la boutique vide alors que les
> unités sont débloquées (ou l'inverse).

## 5. Déclenchement des définitions

`ForceRefresh(true)` (`0x183E89F80`) appelle `LoadItemDefinitions()`
(`0x180A5D610`). C'est un **appel API Steam** ; sur un vrai compte sans
itemdefs il peut ne rien renvoyer. Le proxy garantit le résultat en émettant
**4702** de façon synchrone (voir [`services/02_facepunch.md`](services/02_facepunch.md)).

## 6. Consommation UI

```text
ShopMainScreenVM.Initialize (0x183D450A0)
   pour i in _listedFeatured (scene) :
      key = _mockShopData.Featured[i]        // +0x18
      new EntitlementModel(key, 1)
      ItemVM.RefreshViewModel()
         -> SteamInventory.TryGetEntitlementConfig(key)  // EntitlementCache
         -> Name / Rarity / ItemType / SteamPrice / IsOwned
```

`ShopPurchaseItemVM` (`39`) affiche `DisplayPrice`, `InsufficientType`,
`IsItemOwned` à partir du même `EntitlementConfig`.

Voir [`services/04_entitlements.md`](services/04_entitlements.md).