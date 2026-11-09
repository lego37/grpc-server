# 03 — `Uncapped.SteamInventory` (caches et rafraîchissement)

## Rôle

État statique du jeu : items possédés, définitions résolues, drapeaux de
connexion, throttling des requêtes.

## Cartographie

| Offset | Champ |
|---:|---|
| `0x00` | `IsConnected` (bool) |
| `0x01` | `HasReceivedFirstInventoryUpdate` (bool) |
| `0x08` | `OutstandingRequest` (long) |
| `0x10` | `ExpectedInventoryUpdate` (long) |
| `0x18` | `OustandingCallsInParallel` |
| `0x20` | `InventoryUpdateRequestQueued` |
| `0x28` | `InventoryUpdateFailedCount` |
| `0x30` | `InventoryCache` `Dictionary<IntKey<Entitlement>, List<EntitlementItem>>` |
| `0x38` | `PendingInventoryCache` `HashSet<IntKey<Entitlement>>` |
| `0x40` | `EntitlementCache` `Dictionary<IntKey<Entitlement>, EntitlementConfig>` |
| `0x48` | `TimeLastRequestedInventoryUpdate` |

| Méthode | VA |
|---|---|
| `Init` | `0x183E7E6F0` |
| `OnSteamInventoryUpdated` | `0x183E80F10` |
| `OnSteamDefinitionsUpdated` | `0x183E812B0` |
| `UpdateInventoryCache` | `0x183E7FFD0` |
| `UpdateInventoryFromSteam` | `0x183E85C60` |
| `UpdateInventoryFromSteamInternal` | `0x183E86190` |
| `IsOwned` | `0x183E86920` |
| `TryGetEntitlementConfig` | `0x183E865C0` |
| `ForceRefresh` | `0x183E89F80` |
| `OnSteamServersConnected` | `0x183E82780` |
| `SplitStacksIfNecessary` | `0x183E89D30` |

## Flux

```text
OnSteamInventoryUpdated :
  ValidateInventoryChanged -> UpdateInventoryCache -> SplitStacksIfNecessary
  -> ConvertDuplicatesToCurrency -> ExpectedInventoryUpdate = 0
  -> HasReceivedFirstInventoryUpdate = true -> publish SteamInventoryUpdatedSignal

OnSteamDefinitionsUpdated :
  pour chaque InventoryDef : new EntitlementConfig(def) -> EntitlementCache
  boucles cosmetiques / unites / bundles / generateurs
  -> publish SteamDefinitionsUpdatedSignal
```

## Dépendances

- Facepunch (items + defs) ; proxy (exports).
- `StaticTables` pour les `CosmeticDefinition`/`UnitDefinition`.
- `SignalRouter` pour `SteamInventoryUpdatedSignal`/`SteamDefinitionsUpdatedSignal`.

## Points d'entrée

- `IsOwned` (`0x183E86920`) : à lire pour savoir si un droit est possédé.
- `TryGetEntitlementConfig` : à lire pour le contenu d'un droit.
- `ForceRefresh(true)` : recharge items + defs.

## Contraintes

- Throttle `7.5 s` entre deux requêtes (`IntervalRequestTime`).
- `IsOwned` renvoie **`true`** pour un entitlement `0` (garde `IsValid`).
- `InventoryCache` et `EntitlementCache` sont **indépendants**.

## Exemples techniques

```csharp
public static bool IsOwned(IntKey<Entitlement> key)
{
    if (!key.IsValid) return true;          // 0x1818FD140
    if (!SteamClient.IsValid) return true;  // 0x180A7A870
    if (InventoryCache.ContainsKey(key)) return true;
    return PendingInventoryCache.Contains(key);
}
```

## Recette

```powershell
node serveur\analysis\frida_run.mjs serveur\analysis\ba_entcache.js frontemu\frida_entcache.log
```

## Threads (mesuré)

`ba_thread.js` montre que `RGameSingleton.Awake`, `RGameSingleton.Init`, `RGameInstance.InitSystems`, `OnSteamInventoryUpdated` et `OnSteamDefinitionsUpdated` s'exécutent sur le **même tid (10116)** : les callbacks Steam tournent sur le **thread principal Unity**, pas sur un thread Steam séparé.

## Limites

L'`EntitlementTable` n'est pas chargée (cf. `01_cartographie_stack.md` §4).