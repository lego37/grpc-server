# 02 — Inventaire et propriété

**Rôle** : comportement de la mise à jour d'inventaire, du throttle, de la
propriété et du rafraîchissement forcé.

| Méthode | VA |
|---|---|
| `OnSteamInventoryUpdated` | `0x183E80F10` |
| `UpdateInventoryFromSteam` | `0x183E85C60` |
| `UpdateInventoryFromSteamInternal` | `0x183E86190` |
| `IsOwned` | `0x183E86920` |
| `TryGetEntitlementConfig` | `0x183E865C0` |
| `ForceRefresh` | `0x183E89F80` |

---

## 1. `OnSteamInventoryUpdated` — `0x183E80F10`

```text
OnSteamInventoryUpdated(InventoryResult result):
    if !ValidateInventoryChanged():
        LogWarning("OnSteamInventoryUpdated Expected an update but inventory was identical to its previous state, locking...")
        (peut relancer UpdateInventoryFromSteam)
    UpdateInventoryCache()
    SplitStacksIfNecessary()
    ConvertDuplicatesToCurrency(GetAllSteamworksInventoryItems(), false)
    ExpectedInventoryUpdate = 0
    HasReceivedFirstInventoryUpdate = true
    QueuedSignalRouter.Publish(new SteamInventoryUpdatedSignal())
```

### Effets

- remplit `InventoryCache` (entitlement → items) ;
- scinde les piles ;
- convertit les doublons ;
- publie `SteamInventoryUpdatedSignal`.

### Piège

`inventory identical` n'est pas une erreur : c'est un avertissement quand
l'inventaire n'a pas changé.

---

## 2. `UpdateInventoryFromSteam` — `0x183E85C60`

```text
UpdateInventoryFromSteam(bool expectDifferent, double forcedDelay = 0):
    if !IsConnected or !SteamClient.IsValid: return
    if InventoryUpdateRequestQueued != 0
       or OutstandingRequest != 0
       or OustandingCallsInParallel != 0: return
    if forcedDelay <= 0
       and (Now - TimeLastRequestedInventoryUpdate).TotalSeconds < IntervalRequestTime: return
    UpdateInventoryFromSteamInternal()
```

### Constantes

| Constante | Valeur |
|---|---:|
| `IntervalRequestTime` | `7.5 s` |
| `MaxInventoryUpdateFailedCount` | `3` |
| `InventoryUpdateDelayPostMicroTranaction` | `5 s` |

### Paramètres

- `expectDifferent` : indique qu'on attend un changement (achat, craft) ;
- `forcedDelay` : délai avant la requête suivante (0 = throttle normal).

---

## 3. `UpdateInventoryFromSteamInternal` — `0x183E86190`

```text
UpdateInventoryFromSteamInternal():
    OutstandingRequest += 1
    TimeLastRequestedInventoryUpdate = Now
    SteamInventory.GetAllItemsAsync() -> OnSteamInventoryUpdated
```

---

## 4. `IsOwned` — `0x183E86920`

```text
IsOwned(IntKey<Entitlement> key):
    if PendingInventoryCache.Contains(key): return true
    if InventoryCache.TryGetValue(key, out items) and items.Count > 0: return true
    return false
```

### Piège

`PendingInventoryCache` représente un achat **en cours** : il compte comme
possédé pour éviter un double achat.

---

## 5. `TryGetEntitlementConfig` — `0x183E865C0`

```text
TryGetEntitlementConfig(IntKey<Entitlement> key, out EntitlementConfig config):
    return EntitlementCache.TryGetValue(key, out config)
```

`EntitlementConfig` porte `InventoryDefId`, `Rarity`, `EntitlementType`,
`EntitlementItemType`, `CosmeticKey`, `EntityKey`,
`EntitlementExchangeCosts`, etc.

---

## 6. `ForceRefresh` — `0x183E89F80`

```text
ForceRefresh(bool includeDefinitions, double forcedDelay = 0):
    if includeDefinitions: OnSteamDefinitionsUpdated()
    UpdateInventoryFromSteam(expectDifferent: true, forcedDelay)
```

Appelé à la (re)connexion Steam.

---

## 7. Cycle

```text
OnSteamServersConnected -> ForceRefresh -> UpdateInventoryFromSteam
  -> UpdateInventoryFromSteamInternal -> GetAllItemsAsync
  -> OnSteamInventoryUpdated
       -> UpdateInventoryCache
       -> ConvertDuplicatesToCurrency
       -> SteamInventoryUpdatedSignal
```

---

## 8. Pièges

| Piège | Réalité |
|---|---|
| update à chaque frame | throttle 7.5 s |
| `IsOwned` sans `PendingInventoryCache` | double achat |
| `GetTotalItemCount` par instance | sommer les quantités |
| ignorer `IsConnected` | inventaire vide |
| `ForceRefresh(false)` | définitions périmées |

## 9. Vérifications

```powershell
cd 'E:\Battle Aces (Beta)\work\serveur\analysis'
python -u il2cpp_disasm.py 0x183E80F10 0x183E85C60 0x183E86190
python -u il2cpp_disasm.py 0x183E86920 0x183E865C0 0x183E89F80
```

Voir aussi : [../04_inventaire_et_entitlements.md](../04_inventaire_et_entitlements.md).