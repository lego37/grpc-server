# 03 — `SteamInventory.IsOwned`

**Signature** : `static bool IsOwned(IntKey<Entitlement> key)`
**VA** : `0x183E86920`

## Algorithme prouvé

```text
si !IntKey.IsValid(key)          -> return true    // 0x1818FD140
si !SteamClient.IsValid          -> return true    // 0x180A7A870
si InventoryCache.ContainsKey(key)          -> return true   // +0x30
sinon return PendingInventoryCache.Contains(key)            // +0x38
```

## Pseudo-code

```csharp
public static bool IsOwned(IntKey<Entitlement> key)
{
    if (!key.IsValid) return true;            // entitlement 0 => "possede"
    if (!SteamClient.IsValid) return true;
    if (InventoryCache.ContainsKey(key)) return true;
    return PendingInventoryCache.Contains(key);
}
```

## Conséquences

- Un entitlement **`0`** renvoie `true` : ne pas confondre avec une vraie
  possession (`GetUnitUnlockedFlags` pose alors `invalid|OWNED`).
- `InventoryCache` est rempli par le callback **4701** (`UpdateInventoryCache`),
  pas par `EntitlementCache`.
- L'achat optimiste passe par `PendingInventoryCache`
  (`AddEntitlementToPendingInventoryCache`).

## Preuves

Désassemblage `0x183E86920` (deux `Dictionary.FindEntry` + `Contains`) ;
mesure `ba_unlock.js` : `GetUnitUnlockedFlags` 90/90 `Owned`,
`IsOwned(0) = true`.

## Limites

`IsOwned` ne dit **pas** si le droit est visible dans la boutique : c'est
`IsEntitlementVisible` / `EntitlementCache` qui décide.