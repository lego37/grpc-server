# 07 — Achat et micro-transactions

**Rôle** : documenter l'achat d'un entitlement via Steam, le retour de paiement
et le rafraîchissement de l'inventaire.

Preuves : `0x183E85710` (`StartPurchase`), `0x183E86330`
(`PostPurchaseTaskAsync`), `0x183E82560`
(`OnSteamMicroTxnAuthorizationResponse`), `0x183E85C60`
(`UpdateInventoryFromSteam`).

---

## 1. `StartPurchase` — VA `0x183E85710`

**Signature** :

```csharp
public static PurchaseItemStatus StartPurchase(
    IntKey<Entitlement> entitlement, uint amount);
```

**Contrat prouvé** (littéraux réels) :

```text
si amount == 0 : LogWarning("Tried to SteamInventory.StartPurchase with zero amount!")
                -> NONE
def = InventoryDef.FindDefinition(InventoryDefId(entitlement))
si !def.IsPurchasable() : MISSING_DEFINITION
si !TryLockRequest() : PENDING_INVENTORY_ACTION_EXISTS
StartPurchaseAsync(def, amount) -> PostPurchaseTaskAsync
-> OK
```

```csharp
public static PurchaseItemStatus StartPurchase(IntKey<Entitlement> entitlement, uint amount)
{
    if (amount == 0)
    {
        Debug.LogWarning("Tried to SteamInventory.StartPurchase with zero amount!");
        return PurchaseItemStatus.NONE;
    }

    var def = InventoryDef.FindDefinition(EntitlementConfigFor(entitlement).InventoryDefId);
    if (!def.IsPurchasable()) return PurchaseItemStatus.MISSING_DEFINITION;
    if (!TryLockRequest()) return PurchaseItemStatus.PENDING_INVENTORY_ACTION_EXISTS;

    SteamInventory.StartPurchaseAsync(def, amount)
        .ContinueWith(PostPurchaseTaskAsync);
    return PurchaseItemStatus.OK;
}
```

### 1.1 `PurchaseItemStatus`

```csharp
enum PurchaseItemStatus
{
    OK = 0,
    UNIQUE_ITEM_ALREADY_PURCHASED = 1,
    PENDING_INVENTORY_ACTION_EXISTS = 2,
    MISSING_DEFINITION = 3,
    NONE = 4,
}
```

### 1.2 `CraftItemStatus`

```csharp
enum CraftItemStatus
{
    OK = 0,
    TOO_MANY_ITEMS = 1,
    MISSING_DEFINITION = 2,
    NO_RECIPE_FOUND = 3,
    REQUIRED_ITEMS_NOT_FOUND = 4,
    UNIQUE_ITEM_ALREADY_PURCHASED = 5,
    PENDING_INVENTORY_ACTION_EXISTS = 6,
    FAILED = 7,
    NONE = 8,
}
```

---

## 2. `PostPurchaseTaskAsync` — VA `0x183E86330`

**Rôle** : traiter le retour de `StartPurchaseAsync` (`InventoryPurchaseResult`).

```csharp
private static void PostPurchaseTaskAsync(Task<InventoryPurchaseResult?> task)
{
    if (task.Result is null) { UnlockRequest(); return; }

    var result = task.Result.Value;
    if (result.Authorized)
    {
        AddEntitlementToPendingInventoryCache(...);
        UpdateInventoryFromSteam(expectDifferent: true,
            forcedDelay: InventoryUpdateDelayPostMicroTranaction); // 5 s
    }

    UnlockRequest();
}
```

- `Authorized` vrai : l'item est ajouté au cache **en attente** ;
- l'inventaire réel est relu après `InventoryUpdateDelayPostMicroTranaction = 5 s`.

---

## 3. `OnSteamMicroTxnAuthorizationResponse` — VA `0x183E82560`

**Algorithme prouvé** :

```text
Debug.Log("Steam Micro transaction Purchase Response: OrderId:{0} Authorized: {1}")
UpdateInventoryFromSteam(true, InventoryUpdateDelayPostMicroTranaction)
Publish(SteamMicroTxnAuthorizationResponseSignal { AppId, OrderId, Authorized })
```

```csharp
private static void OnSteamMicroTxnAuthorizationResponse(AppId appId, ulong orderId, bool authorized)
{
    Debug.Log($"Steam Micro transaction Purchase Response: OrderId:{orderId} Authorized: {authorized}");

    UpdateInventoryFromSteam(true, InventoryUpdateDelayPostMicroTranaction);

    QueuedSignalRouter.Publish(new SteamMicroTxnAuthorizationResponseSignal
    {
        AppId = appId, OrderId = orderId, Authorized = authorized
    });
}
```

**C'est le point d'entrée des achats réels** (bundles de monnaie, offres
payantes) : le prix est payé hors-jeu (overlay Steam), le client reçoit ce
callback puis relit l'inventaire.

> Le **Warpath** (pass premium, niveaux) et les objets payés en monnaie du jeu
> ne passent **pas** par ce callback : ils utilisent
> `ShopPurchaseItemVM.FinalizePurchaseWithSteam` → `SteamInventory.CraftItems`.
> Voir [`../warpath/06_premium_et_achat_de_niveaux.md`](../warpath/06_premium_et_achat_de_niveaux.md) §3.4.

---

## 4. Flux complet d'achat

### 4.1 Argent réel (`StartPurchase`)

```text
UI (ShopPurchaseItemVM)
  -> SteamInventory.StartPurchase(entitlement, amount)
       -> SteamInventory.StartPurchaseAsync(def, amount)
            -> overlay Steam (paiement)
       -> micro-txn callback (OnSteamMicroTxnAuthorizationResponse)
            -> UpdateInventoryFromSteam(force, 5 s)
            -> SteamMicroTxnAuthorizationResponseSignal
  -> OnSteamInventoryUpdated
       -> IsOwned(entitlement) devient vrai
  -> UI met à jour
```

### 4.2 Monnaie du jeu (`CraftItems`)

```text
UI (ShopPurchaseItemVM / UIShopBPPurchaseVM / UIBattlepassPurchaseLevelsVM)
  -> ShopPurchaseItemVM.FinalizePurchaseWithSteam()          // 0x183D488F0
       -> SteamInventory.CraftItems(item, currency, amount)   // 0x183E84D10
            -> consomme la monnaie
            -> accorde l'item
  -> SteamInventoryUpdatedSignal
  -> IsOwned(entitlement) devient vrai
  -> UI met à jour
```

`SteamDigitalCurrencyType` identifie la monnaie (HCT, …) ; les achats de niveaux
de Battlepass utilisent `EntitlementExchangeCost` et `PricePerLevel` (voir
[`../warpath/06_premium_et_achat_de_niveaux.md`](../warpath/06_premium_et_achat_de_niveaux.md)).

---

## 5. Émulation

### 5.1 Émulateur Steam (client)

Fournir `StartPurchaseAsync` qui :

1. renvoie un `InventoryPurchaseResult { Authorized = true }` (test) ;
2. déclenche un `MicroTxnAuthorizationResponse` ;

```python
def start_purchase(def_id, amount):
    grant(def_id, amount)                  # ajouter les items
    fire_micro_txn(appid, order_id, True)  # callback
    return inventory_purchase_result(True)
```

### 5.2 Front (serveur)

Le front ne gère pas le paiement : il reçoit le résultat via le profil mis à
jour (l'entitlement apparaît dans `ProfileData`). Un serveur de test peut
directement accorder l'entitlement.

### 5.3 Boutique de test sans Steam

```csharp
public PurchaseItemStatus TestPurchase(IntKey<Entitlement> e, uint amount)
{
    SteamInventory.AddEntitlementToPendingInventoryCache(e);
    SteamInventory.ForceRefresh(true);
    return PurchaseItemStatus.OK;
}
```

---

## 6. Pièges

| Piège | Réalité |
|---|---|
| payer dans le client | overlay Steam |
| résultat immédiat | callback micro-txn puis relecture |
| `amount == 0` accepté | refusé |
| confondre `PurchaseItemStatus` et `CraftItemStatus` | deux enums |
| ignorer `PENDING_INVENTORY_ACTION_EXISTS` | double achat |
| relire l'inventaire trop tôt | délai `5 s` |

## 7. Vérifications

```powershell
cd 'E:\Battle Aces (Beta)\work\serveur\analysis'
python -u il2cpp_disasm.py 0x183E85710 0x183E86330 0x183E82560
Select-String -Path names_index.tsv -Pattern 'StartPurchase|PostPurchaseTaskAsync|OnSteamMicroTxn'
```

Voir aussi : [04_inventaire_et_entitlements.md](04_inventaire_et_entitlements.md),
[`../warpath/06_premium_et_achat_de_niveaux.md`](../warpath/06_premium_et_achat_de_niveaux.md).