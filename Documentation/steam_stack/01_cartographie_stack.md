# 01 — Cartographie de la stack

**Rôle** : nommer chaque couche, chaque type et chaque champ, avec son offset et
sa VA, pour savoir **où lire** et **où écrire**.

```text
┌──────────────────────────────────────────────────────────────────────┐
│ Unity / UI            EntitlementVM, ShopPurchaseItemVM,             │
│                       DigitalCurrencyVM, BundlePreviewVM, ...         │
├──────────────────────────────────────────────────────────────────────┤
│ Jeu (C# AOT)          Uncapped.SteamInventory (static)               │
│                       EntitlementConfig / RuntimeBundle /            │
│                       RuntimeGeneratorStats / SteamGeneratorContext  │
├──────────────────────────────────────────────────────────────────────┤
│ Facepunch.Steamworks  SteamInventory, InventoryDef, InventoryRecipe, │
│                       Callback, Dispatch, SteamClient                │
├──────────────────────────────────────────────────────────────────────┤
│ Proxy maison          steam_api64.dll (relay/shim) : 17 exports      │
│                       ISteamInventory* + 2 SteamAPI_ManualDispatch_* │
├──────────────────────────────────────────────────────────────────────┤
│ Valve                 steam_api64_o.dll (DLL signée d'origine)       │
└──────────────────────────────────────────────────────────────────────┘
```

## 1. `Uncapped.SteamInventory` (statique)

Champs statiques (offset dans le bloc statique, base = `[klass + 0xb8]`) :

| Offset | Champ | Type |
|---:|---|---|
| `0x00` | `IsConnected` | `bool` |
| `0x01` | `HasReceivedFirstInventoryUpdate` | `bool` |
| `0x08` | `OutstandingRequest` | `long` |
| `0x10` | `ExpectedInventoryUpdate` | `long` |
| `0x18` | `OustandingCallsInParallel` | `long` |
| `0x20` | `InventoryUpdateRequestQueued` | `long` |
| `0x28` | `InventoryUpdateFailedCount` | `int` |
| `0x30` | `InventoryCache` | `Dictionary<IntKey<Entitlement>, List<EntitlementItem>>` |
| `0x38` | `PendingInventoryCache` | `HashSet<IntKey<Entitlement>>` |
| `0x40` | `EntitlementCache` | `Dictionary<IntKey<Entitlement>, EntitlementConfig>` |
| `0x48` | `TimeLastRequestedInventoryUpdate` | `DateTime` |
| `0x60` | `QueuedSignalRouter` | `SignalRouter` |
| `0x68` | `MessageQueue` | `ConcurrentQueue<object>` |

Constantes : `IntervalRequestTime = 7.5`, `MaxInventoryUpdateFailedCount = 3`,
`ItemTypeItem = "item"`, `ItemTypeBundle = "bundle"`,
`ItemTypeGenerator = "generator"`.

Méthodes clés :

| Méthode | VA |
|---|---|
| `Init` | `0x183E7E6F0` |
| `OnSteamInventoryUpdated(InventoryResult)` | `0x183E80F10` |
| `UpdateInventoryFromSteamInternal` | `0x183E86190` |
| `UpdateInventoryCache` | `0x183E7FFD0` |
| `OnSteamDefinitionsUpdated` | `0x183E812B0` |
| `IsOwned(IntKey<Entitlement>)` | `0x183E86920` |
| `TryGetEntitlementConfig` | `0x183E865C0` |
| `GetTotalItemCount` | contrat (lire `InventoryCache`) |
| `ForceRefresh(bool,double)` | `0x183E89F80` |
| `OnSteamServersConnected` | `0x183E82780` |

## 2. `EntitlementConfig` (un par itemdef)

| Offset | Champ |
|---:|---|
| `0x10` | `_inventoryDef` (`InventoryDef`) |
| `0x18` | `IsCBTOnly` |
| `0x1C` | `_entitlementItemType` (`EntitlementItemType`) |
| `0x20` | `_cosmeticKey` (`IntKey<CosmeticItem>`) |
| `0x24` | `_entityKey` (`IntKey<UnitType>`) |
| `0x28` | `_entitlementExchangeCosts` |
| `0x30` | `_softCurrencyCost` |
| `0x34` | `_hardCurrencyCost` |
| `0x38` | `_rarity` (`RarityType`, mesuré = 0) |
| `0x3C` | `_entitlementType` (`EntitlementType`) |
| `0x40` | `_steamPrice` (`SteamPrice`) |
| `0x48` | `_runtimeBundle` |
| `0x50` | `_runtimeGeneratorStats` |

Clé d'entitlement : `get_Key` (`0x183E76280`) = `_inventoryDef.Id`
(`[def+0x10]`), c.-à-d. `IntKey<Entitlement> == SteamItemDef_t`.

## 3. `InventoryDef` (Facepunch)

| Offset | Champ |
|---:|---|
| `0x10` | `Id` (`InventoryDefId` = int32) |
| `0x18` | `_properties` (`Dictionary<string,string>`) |

`GetProperty(string)` : `0x180A94EE0` (retourne `System.String` UTF-16).
`GetRecipes()` : `0x180A94A70` (propriété `exchange`).

## 4. Structures Steam (ABI)

```c
typedef struct {            // 16 octets
    uint64_t itemId;        // instance
    int32_t  definition;    // == IntKey<Entitlement>
    uint16_t quantity;
    uint16_t flags;
} SteamItemDetails_t;

typedef struct {            // 24 octets, dispatch manuel
    int32_t  m_hSteamUser;  // +0
    int32_t  m_iCallback;   // +4
    void*    m_pubParam;    // +8
    int32_t  m_cubCallback; // +0x10
    /* +0x14 padding */
} SteamCallbackMsg_t;
```

## 5. Callbacks (`k_iCallback` prouvés)

| Type | `get_CallbackType` | valeur | charge utile |
|---|---|---|---|
| `SteamInventoryResultReady_t` | `0x180AC2E20` | 4700 | 8 o (handle + EResult) |
| `SteamInventoryFullUpdate_t` | `0x180AC2F90` | **4701** | 4 o (`SteamInventoryResult_t`) |
| `SteamInventoryDefinitionUpdate_t` | `0x180AC3100` | **4702** | 0 o |

## 6. Énumérations

```csharp
EntitlementType     { Item=0, Bundle=1, Generator=2 }
EntitlementItemType { Invalid=0, Cosmetic=1, Unit=2, Currency=3, Other=4 }
RarityType          { None=0, Common=1, Rare=2, Epic=3, Legendary=4 }
SteamDigitalCurrencyType { Invalid=0, UncappedHardCurrency=2, UncappedSoftCurrency=3 }
SteamPrice          { None=0, VLV0=1, ... VLV10000=44 }
```

`SteamDigitalCurrencyTypeExtensions.ToEntitlement` (`0x183E7AC60`) est
l'**identité** : la monnaie `N` est l'entitlement `N`.

Voir [`services/`](services/README.md) pour le détail par module.