# 05 — Achat et micro-transactions

**Rôle** : comportement de `StartPurchase`, `PostPurchaseTaskAsync` et
`OnSteamMicroTxnAuthorizationResponse`.

| Méthode | VA |
|---|---|
| `StartPurchase` | `0x183E85710` |
| `PostPurchaseTaskAsync` | `0x183E86330` |
| `OnSteamMicroTxnAuthorizationResponse` | `0x183E82560` |

---

## 1. `StartPurchase` — `0x183E85710`

```text
StartPurchase(IntKey<Entitlement> entitlement, uint amount):
    if amount == 0:
        LogWarning("Tried to SteamInventory.StartPurchase with zero amount!")
        return NONE
    def = InventoryDef.FindDefinition(EntitlementConfigFor(entitlement).InventoryDefId)
    if !def.IsPurchasable():
        return MISSING_DEFINITION
    if !TryLockRequest():
        return PENDING_INVENTORY_ACTION_EXISTS
    SteamInventory.StartPurchaseAsync(def, amount)
        .ContinueWith(PostPurchaseTaskAsync)
    return OK
```

### Statuts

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

---

## 2. `PostPurchaseTaskAsync` — `0x183E86330`

```text
PostPurchaseTaskAsync(Task<InventoryPurchaseResult?> task):
    if task.Result == null:
        UnlockRequest(); return
    result = task.Result.Value
    if result.Authorized:
        AddEntitlementToPendingInventoryCache(...)     // optimiste
        UpdateInventoryFromSteam(
            expectDifferent: true,
            forcedDelay: InventoryUpdateDelayPostMicroTranaction)   // 5 s
    UnlockRequest()
```

### Conséquence

- l'item est marqué **possédé en attente** dès l'autorisation ;
- l'inventaire réel est relu après **5 s**.

---

## 3. `OnSteamMicroTxnAuthorizationResponse` — `0x183E82560`

```text
OnSteamMicroTxnAuthorizationResponse(AppId appId, ulong orderId, bool authorized):
    Debug.Log("Steam Micro transaction Purchase Response: OrderId:{0} Authorized: {1}")
    UpdateInventoryFromSteam(true, InventoryUpdateDelayPostMicroTranaction)
    QueuedSignalRouter.Publish(new SteamMicroTxnAuthorizationResponseSignal {
        AppId = appId, OrderId = orderId, Authorized = authorized
    })
```

### Signal

```csharp
public struct SteamMicroTxnAuthorizationResponseSignal
{
    public AppId AppId;
    public ulong OrderId;
    public bool Authorized;
}
```

C'est le point d'entrée de la boutique et du pass premium.

---

## 4. Flux

```text
UI (ShopPurchaseItemVM / UIShopBPPurchaseVM)
  -> SteamInventory.StartPurchase(entitlement, amount)
       -> StartPurchaseAsync(def, amount)
            -> overlay Steam (paiement)
       -> micro-txn callback
            -> UpdateInventoryFromSteam(force, 5 s)
            -> SteamMicroTxnAuthorizationResponseSignal
  -> OnSteamInventoryUpdated
       -> IsOwned(entitlement) = true
  -> UI mise à jour
```

---

## 5. `StartPurchase` vs `CraftItems`

| Primitive | Usage |
|---|---|
| `StartPurchase` | argent réel (overlay, micro-txn) |
| `CraftItems` | consommation de monnaie/objet |

Le pass et les niveaux utilisent `CraftItems` (voir
[`../../warpath/06_premium_et_achat_de_niveaux.md`](../../warpath/06_premium_et_achat_de_niveaux.md)).

---

## 6. Émulation

```python
def start_purchase(def_id, amount):
    grant(def_id, amount)                    # ajouter les items
    fire_micro_txn(app_id, order_id, True)   # callback
    return inventory_purchase_result(True)
```

---

## 7. Pièges

| Piège | Réalité |
|---|---|
| payer dans le client | overlay Steam |
| résultat immédiat | callback + relecture |
| `amount == 0` | refus |
| confondre les deux enums | `PurchaseItemStatus` / `CraftItemStatus` |
| ignorer `PENDING_INVENTORY_ACTION_EXISTS` | double achat |
| relire trop tôt | délai 5 s |

## 8. Vérifications

```powershell
cd 'E:\Battle Aces (Beta)\work\serveur\analysis'
python -u il2cpp_disasm.py 0x183E85710 0x183E86330 0x183E82560
```

Voir aussi : [../07_achat_et_microtransactions.md](../07_achat_et_microtransactions.md).