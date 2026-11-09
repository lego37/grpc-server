# 04 — Inventaire et entitlements

**Rôle** : documenter le cache d'inventaire Steam, la propriété des droits et
le rafraîchissement throttlé.

Preuves : `0x183E80F10`, `0x183E810B20`, `0x183E7FFD0`, `0x183E85C60`,
`0x183E86190`, `0x183E82780`, `0x183E828F0`, `0x183E86920`, `0x183E865C0`,
`0x183E89D30`.

---

## 1. Structures

```csharp
public static class SteamInventory
{
    private static Dictionary<IntKey<Entitlement>, List<EntitlementItem>> InventoryCache; // +0x30
    private static HashSet<IntKey<Entitlement>> PendingInventoryCache;                   // +0x38
    private static Dictionary<IntKey<Entitlement>, EntitlementConfig> EntitlementCache;  // +0x40
    private static DateTime TimeLastRequestedInventoryUpdate;                            // +0x48
    private static long OutstandingRequest;            // +0x8
    private static long ExpectedInventoryUpdate;       // +0x10
    private static long OustandingCallsInParallel;     // +0x18
    private static long InventoryUpdateRequestQueued;  // +0x20
    private static int InventoryUpdateFailedCount;     // +0x28

    public const double IntervalRequestTime = 7.5;
    public const int MaxInventoryUpdateFailedCount = 3;
    public const int AutoConsumeIfGeneratorCountAboveThis = 10;
}
```

- `InventoryCache` : pour chaque `Entitlement`, la liste d'items possédés ;
- `PendingInventoryCache` : droits dont l'achat est en cours (optimiste) ;
- `EntitlementCache` : config d'un droit (`InventoryDefId`, rareté) ;
- `IsConnected` / `HasReceivedFirstInventoryUpdate` : drapeaux d'état.

---

## 2. `OnSteamInventoryUpdated` — VA `0x183E80F10`

**Algorithme prouvé** :

```text
si !ValidateInventoryChanged() :
    LogWarning("...inventory was identical to its previous state...")
    (peut relancer UpdateInventoryFromSteam)
UpdateInventoryCache()
SplitStacksIfNecessary()
ConvertDuplicatesToCurrency(GetAllSteamworksInventoryItems(), false)
ExpectedInventoryUpdate = 0
HasReceivedFirstInventoryUpdate = true
QueuedSignalRouter.Publish(new SteamInventoryUpdatedSignal())
```

```csharp
private static void OnSteamInventoryUpdated(InventoryResult result)
{
    if (!ValidateInventoryChanged())
        Debug.LogWarning("OnSteamInventoryUpdated Expected an update but inventory was identical to its previous state, locking...");

    UpdateInventoryCache();
    SplitStacksIfNecessary();
    ConvertDuplicatesToCurrency(GetAllSteamworksInventoryItems());

    ExpectedInventoryUpdate = 0;
    HasReceivedFirstInventoryUpdate = true;
    QueuedSignalRouter.Publish(new SteamInventoryUpdatedSignal());
}
```

---

## 3. `UpdateInventoryFromSteam` — VA `0x183E85C60`

**Rôle** : demander un rafraîchissement, avec throttle et garde-fous.

**Algorithme prouvé** :

```text
si !IsConnected ou SteamClient non valide : return
si GetInventoryUpdateRequestQueued() ou GetOutStandingRequestInFlight()
   ou GetAnyPendingCallsInParallel() : return
si (Now - TimeLastRequestedInventoryUpdate) < IntervalRequestTime
   et forcedDelayTimeSeconds == 0 : return
UpdateInventoryFromSteamInternal()
```

```csharp
public static void UpdateInventoryFromSteam(bool expectDifferent, double forcedDelay = 0)
{
    if (!IsConnected || !SteamClient.IsValid) return;
    if (InventoryUpdateRequestQueued != 0 || OutstandingRequest != 0 ||
        OustandingCallsInParallel != 0) return;

    if (forcedDelay <= 0 &&
        (DateTime.Now - TimeLastRequestedInventoryUpdate).TotalSeconds < IntervalRequestTime)
        return;

    UpdateInventoryFromSteamInternal();
}
```

`UpdateInventoryFromSteamInternal` (`0x183E86190`) appelle
`SteamInventory.GetAllItemsAsync()` et enregistre `OutstandingRequest`.

**Constantes** :

| Constante | Valeur | Effet |
|---|---:|---|
| `IntervalRequestTime` | `7.5 s` | intervalle minimum entre 2 updates |
| `MaxInventoryUpdateFailedCount` | `3` | au-delà, blocage/log |
| `InventoryUpdateDelayPostMicroTranaction` | `5 s` | délai après un paiement |

---

## 4. `ForceRefresh` — VA `0x183E89F80`

```csharp
public static void ForceRefresh(bool includeDefinitions, double forcedDelay = 0)
{
    if (includeDefinitions) OnSteamDefinitionsUpdated();
    UpdateInventoryFromSteam(expectDifferent: true, forcedDelay);
}
```

Appelé à la (re)connexion Steam (`OnSteamServersConnected`).

---

## 5. Propriété et config

### 5.1 `IsOwned` — VA `0x183E86920`

```text
si cle invalide (0) : vrai                  // garde, PAS une possession
si !SteamClient.IsValid : vrai
si InventoryCache contient la cle : vrai    // Dictionary.FindEntry (+0x30)
sinon PendingInventoryCache.Contains(cle)   // HashSet (+0x38)
```

```csharp
public static bool IsOwned(IntKey<Entitlement> key)
{
    if (!key.IsValid) return true;            // 0x1818FD140 (IntKey.IsValid)
    if (!SteamClient.IsValid) return true;    // 0x180A7A870
    if (InventoryCache.ContainsKey(key)) return true;
    return PendingInventoryCache.Contains(key);
}
```

> Conséquence mesurée : un entitlement `0` est « possédé ». Dans
> `GetUnitUnlockedFlags`, cela donne les bits `invalid` (`0x2`) **et**
> `Owned` (`0x4`) simultanément pour les unités sans `EntitlementKey`.

### 5.2 `TryGetEntitlementConfig` — VA `0x183E865C0`

```csharp
public static bool TryGetEntitlementConfig(IntKey<Entitlement> key,
                                           out EntitlementConfig config)
    => EntitlementCache.TryGetValue(key, out config);
```

`EntitlementConfig` porte le `InventoryDefId` Steam, la rareté, le type.

### 5.3 Autres

| Méthode | VA | Rôle |
|---|---:|---|
| `IsEntitlementVisible(key)` | `0x183E86?` | entitlement affichable (CBT) |
| `GetTotalItemCount(key)` | contrat | nombre d'items possédés |
| `GetItemCountForInstance(key, itemId)` | contrat | comptage par instance |
| `AddEntitlementToPendingInventoryCache(key)` | contrat | achat optimiste |
| `IsPendingInventoryRequest()` | contrat | requête en cours |
| `UpdateCBTFlagOnEntitlementConfig(keys)` | `0x183E81EC0` | flag CBT |

```csharp
public static int GetTotalItemCount(IntKey<Entitlement> key)
    => InventoryCache.TryGetValue(key, out var items)
        ? items.Sum(i => i.Quantity) : 0;
```

---

## 6. Rafraîchissement côté émulateur

Pour qu'un émulateur suffise :

1. fournir `ISteamInventory::GetAllItems` avec les items possédés ;
2. `GetResultItems(NULL)` **et** `GetItemDefinitionIDs(NULL)` doivent renvoyer
   **`true`** (requêtes de taille) : Facepunch traite `false` comme un échec
   (`GetDefinitions()` renvoie alors un tableau vide) ;
3. fournir les définitions (`GetItemDefinitionIDs` + `GetItemDefinitionProperty`)
   avec les propriétés (type `item`/`bundle`/`generator`, rareté) ;
4. **émettre deux callbacks** sur `SteamAPI_ManualDispatch_GetNextCallback` — le
   client n'appelle **jamais** `SteamAPI_RunCallbacks` :
   - `SteamInventoryFullUpdate_t` (`k_iCallback = 4701`, `0x125D`, payload =
     `SteamInventoryResult_t`) → `InventoryCache` (items possédés) ;
   - `SteamInventoryDefinitionUpdate_t` (`k_iCallback = 4702`, `0x125E`,
     payload vide) → `LoadDefinitions` → `EntitlementCache`
     (boutique/collection). Sans 4702, `EntitlementCache` reste **vide** ;
5. respecter le throttle : le client ne redemande pas avant `7.5 s`.

```python
def get_all_items(steam_id):
    return [inventory_item(def_id, qty) for def_id, qty in owned_items(steam_id)]
```

Détail et recette complète : [16_pont_inventaire_steam.md](16_pont_inventaire_steam.md)
§8.

---

## 7. Pièges

| Piège | Réalité |
|---|---|
| inventaire local | il vient de Steam |
| `IsOwned` = `InventoryCache` seul | `PendingInventoryCache` compte |
| update à chaque frame | throttle `7.5 s` |
| ignorer `IsConnected` | inventaire vide en début de session |
| `inventory identical` = bug | normal si rien n'a changé |
| oublier `ConvertDuplicatesToCurrency` | doublons non convertis |
| `GetTotalItemCount` par `InventoryItem` | compter les quantités |

## 8. Vérifications

```powershell
cd 'E:\Battle Aces (Beta)\work\serveur\analysis'
python -u il2cpp_disasm.py 0x183E80F10 0x183E85C60 0x183E86920
python -u il2cpp_disasm.py 0x183E89F80 0x183E82780 0x183E828F0
```

Voir aussi : [05_generators_et_lootbox.md](05_generators_et_lootbox.md),
[`../cosmetiques/04_persistance_et_compte.md`](../cosmetiques/04_persistance_et_compte.md).