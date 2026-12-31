# 13 — Recettes complètes

**Rôle** : recettes prêtes à l'emploi pour reproduire chaque fonctionnalité
Steam, côté client, serveur et émulateur.

---

## 1. Initialisation + boucle

```csharp
// 1. démarrer Steam
SteamClient.Init(RGameConsts.SteamApplicationId);   // 2820350
if (!SteamClient.IsValid) throw new Exception("Steam indisponible");

// 2. abonnements
SteamInventory.Init();

// 3. boucle (main thread)
void Update() => SteamInventory.RunCallbacks();
```

Vérifier :

```text
SteamClient.IsValid == true
SteamInventory.IsConnected == true
```

---

## 2. Login Steam

```csharp
async Task Login()
{
    var ticket = await SteamUser.GetAuthSessionTicketAsync(10.0);
    if (ticket == null)
    {
        Debug.LogError("SteamLoginAsync: Failed to Get Authentication ticket from Steam!");
        return;
    }

    var req = new SteamLoginRequestData
    {
        steam_auth_ticket = ticket.Data,
        player_handle = new PlayerHandle
        {
            steam_id = SteamClient.SteamId,
            name = SteamClient.Name
        },
        language = SteamUtils.Language,
        ip_country = SteamUtils.IpCountry
    };
    front.Send(req);
}
```

Serveur :

```python
def handle_steam_login(req):
    assert req.steam_auth_ticket, "ticket manquant"
    # valider via AuthenticateUserTicket (ou accepter en test)
    return LoginResponse(profile=load_profile(req.player_handle.steam_id))
```

---

## 3. Inventaire

### 3.1 Rafraîchir

```csharp
SteamInventory.ForceRefresh(includeDefinitions: true);
```

### 3.2 Lire

```csharp
bool owned = SteamInventory.IsOwned(entitlementKey);
int count  = SteamInventory.GetTotalItemCount(entitlementKey);
```

### 3.3 Throttle

`UpdateInventoryFromSteam` refuse si :

- `!IsConnected` ;
- une requête est déjà en vol ;
- moins de `7.5 s` se sont écoulées (sauf `forcedDelay`).

---

## 4. Générateur (loot box)

```csharp
var ctx = new SteamGeneratorContext
{
    GeneratorDefId = generatorDefId,
    RequestedNumberToGenerate = 1
};
SteamInventory.RunSteamGenerator(ctx);
```

Émulateur :

```python
def generate_item(gen_def_id, count):
    items = load_generator(gen_def_id)   # [(entitlement_id, weight)]
    total = sum(w for _, w in items)
    out = {}
    for _ in range(count):
        r = random() * total
        acc = 0
        for eid, w in items:
            acc += w
            if r < acc:
                out[eid] = out.get(eid, 0) + 1
                break
    return out
```

---

## 5. Craft

```csharp
var status = SteamInventory.CraftItems(
    entitlementToCraft,
    recipeMustRequireThisKey,
    instances);   // <= 50
```

Statuts :

```text
OK, TOO_MANY_ITEMS, MISSING_DEFINITION, NO_RECIPE_FOUND,
REQUIRED_ITEMS_NOT_FOUND, UNIQUE_ITEM_ALREADY_PURCHASED,
PENDING_INVENTORY_ACTION_EXISTS, FAILED, NONE
```

---

## 6. Achat

### 6.1 Argent réel

```csharp
SteamInventory.StartPurchase(entitlement, amount);   // overlay Steam
```

### 6.2 Monnaie du jeu

```csharp
ShopPurchaseItemVM.FinalizePurchaseWithSteam();
// -> SteamInventory.CraftItems(item, currency, amount)
```

### 6.3 Callback

```csharp
private static void OnSteamMicroTxnAuthorizationResponse(
    AppId appId, ulong orderId, bool authorized)
{
    Debug.Log($"Steam Micro transaction Purchase Response: OrderId:{orderId} Authorized: {authorized}");
    UpdateInventoryFromSteam(true, InventoryUpdateDelayPostMicroTranaction);
    QueuedSignalRouter.Publish(new SteamMicroTxnAuthorizationResponseSignal
    {
        AppId = appId, OrderId = orderId, Authorized = authorized
    });
}
```

---

## 7. Remote storage

```csharp
UncappedSteamRemoteStorageSync.InitializeAll();

if (UncappedSteamRemoteStorageSync.InitializationError
    != SteamRemoteStorageError.Ok)
    return;

var file = UncappedSteamRemoteStorageSync.TailoredUXTrackingFile;
file.Read(onlyAcceptIfNewer: true);
file.MarkAsChanged();
file.Write(onlyWriteIfDirty: true);
```

Contraintes : 10 fichiers, 1 000 000 octets, marge 500 octets.

---

## 8. Amis et rich presence

```csharp
UncappedSteamFriends friends = steamManager.SteamFriends;
friends.Initialize();

SteamRichPresence.Init(playerHandle, frontHandle, environment,
                       bannerKey, portraitKey, highestRating);
SteamRichPresence.EnterMainMenu();

// en partie
SteamRichPresence.SetCurrentGame(gameInfo);
SteamRichPresence.Playing1v1();

// fin
SteamRichPresence.ClearCurrentGame();
SteamRichPresence.EnterMainMenu();
```

---

## 9. Locale

```csharp
// SteamLocaleSelector.GetStartupLocale
var lang = SteamUtils.GameLanguage;
if (Localization.TryGetLocaleForSteamLanguageCode(lang, out var id))
    return provider.GetLocale(id);
return null;   // repli système puis anglais
```

---

## 10. Watermark

```csharp
uint id32 = SteamUtil.To32BitSteamId(SteamClient.SteamId);
Color[] wm = SteamUtil.ToWatermark(id32);

// relecture
if (SteamUtil.TryReadWatermark(wm, out uint read))
    Debug.Assert(read == id32);
```

---

## 11. Émulateur minimal

```python
class SteamEmulator:
    def __init__(self):
        self.app_id = 2820350
        self.steam_id = 76561198090297144
        self.inventory = Inventory()
        self.remote = RemoteStorage()
        self.friends = Friends()
        self.rich_presence = {}

    def steam_api_init(self):
        return True

    def get_auth_session_ticket(self):
        return bytes(234)   # ticket factice non vide

    def run_callbacks(self):
        for cb in self.pending:
            cb()
        self.pending.clear()

    def set_rich_presence(self, key, value):
        self.rich_presence[key] = value
        return True
```

Voir [`../../serveur/steam_emu/README_FR.md`](../../serveur/steam_emu/README_FR.md)
pour l'implémentation complète.

---

## 12. Vérifications

```powershell
cd 'E:\Battle Aces (Beta)\work\serveur\analysis'
python -u il2cpp_disasm.py 0x183E7E6F0 0x183E7FCA0 0x183E85710 0x183E84D10
python -u il2cpp_disasm.py 0x183E92110 0x183E8E3D0 0x183B64300
```

Voir aussi : [14_pieges_et_limites.md](14_pieges_et_limites.md),
[15_verifications.md](15_verifications.md).