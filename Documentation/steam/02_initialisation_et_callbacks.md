# 02 — Initialisation et callbacks

**Rôle** : documenter l'ordre d'initialisation Steam, les abonnements de
`SteamInventory.Init`, la boucle de callbacks et les événements serveur.

Preuves : `0x183E7E6F0`, `0x183E7FCA0`, `0x183E7F470`, `0x183E82780`,
`0x183E828F0`, `0x183E812B0`, `0x183E91C10`, `0x183E91B70`, `0x183E91DD0`,
`0x183E733A0`.

---

## 1. `SteamClient.Init`

```csharp
SteamClient.Init(RGameConsts.SteamApplicationId);   // 2820350
```

- app ID `2820350` (`RGameConsts.SteamApplicationId`) ;
- échoue si le compte ne possède pas Battle Aces
  (`SteamApi_Init failed with Generic - ConnectToGlobalUser failed`) ;
- `SteamClient.initialized` (champ `+0xb8` de l'objet statique) est **le seul
  interrupteur** du login réel vs debug (voir
  [`../reseau_et_steam/06_steam_et_relais.md`](../reseau_et_steam/06_steam_et_relais.md) §2.3).

`Player.log` :

```text
Steam Initialized!
  > [Steam Client Name]   = ilego37
  > [Steam Client Id]     = 76561198090297144
  > [Steam IP Country]    = FR
  > [Steam Game Language] = english
```

---

## 2. `SteamInventory.Init` — VA `0x183E7E6F0`

**Abonnements prouvés** :

```text
Reset()
Dispatch.OnException                    += OnSteamException
SteamInventory.OnInventoryUpdated       += OnSteamInventoryUpdated   // Action<InventoryResult>
SteamUser.OnGetAuthSessionTicketResponse += <lambda>
SteamUser.OnValidateAuthTicketResponse  += <lambda>
SteamUser.OnMicroTxnAuthorizationResponse += OnSteamMicroTxnAuthorizationResponse
SteamClient.OnGameRichPresenceJoinRequested += OnGameRichPresenceJoinRequested
SteamInventory.OnDefinitionsUpdated     += OnSteamDefinitionsUpdated
SteamServersConnected                   += OnSteamServersConnected
SteamServersDisconnected                += OnSteamServersDisconnected
```

```csharp
public static void Init()
{
    Reset();

    Dispatch.OnException += OnSteamException;

    SteamInventory.OnInventoryUpdated += OnSteamInventoryUpdated;
    SteamUser.OnGetAuthSessionTicketResponse += OnGetAuthSessionTicketResponse;
    SteamUser.OnValidateAuthTicketResponse += OnValidateAuthTicketResponse;
    SteamUser.OnMicroTxnAuthorizationResponse += OnSteamMicroTxnAuthorizationResponse;

    SteamClient.OnGameRichPresenceJoinRequested += OnGameRichPresenceJoinRequested;
    SteamInventory.OnDefinitionsUpdated += OnSteamDefinitionsUpdated;

    SteamServersConnected += OnSteamServersConnected;
    SteamServersDisconnected += OnSteamServersDisconnected;
}
```

**Piège** : les noms d'événements diffèrent légèrement de l'API Facepunch
(`OnPersonaStateChange` pour les amis, `OnFriendRichPresenceUpdate`) ; utiliser
le TypeInfo désassemblé comme référence.

---

## 3. `RunCallbacks` — VA `0x183E7FCA0`

**Rôle** : pomper les callbacks Steam une fois par frame.

```text
parcourir les handlers abonnés (IHandlerCollection)
pour chacun : invoquer le callback en attente
```

```csharp
public static void RunCallbacks()
{
    SteamClient.RunCallbacks();   // + handlers Facepunch
}
```

**Où l'appeler** : depuis un `MonoBehaviour.Update` (boucle principale). Sans
pompe, aucun événement Steam n'arrive (inventaire, micro-txn, invitations).

**Piège** : appeler la pompe depuis un thread non principal casse l'API.

---

## 4. `Reset` / `Quit` — VA `0x183E7F470` / `0x183E7EDD0`

`Reset` :

```text
vide les caches (InventoryCache, PendingInventoryCache, EntitlementCache)
remet les compteurs (OutstandingRequest, ExpectedInventoryUpdate, ...) à zéro
QueuedSignalRouter = new SignalRouter()
```

`Quit` : désabonne et se détache de Steam (`SteamClient.Shutdown` côté Facepunch).

```csharp
public static void Reset()
{
    InventoryCache.Clear();
    PendingInventoryCache.Clear();
    EntitlementCache.Clear();
    OutstandingRequest = 0;
    ExpectedInventoryUpdate = 0;
    OustandingCallsInParallel = 0;
    QueuedSignalRouter = new SignalRouter();
}
```

---

## 5. `OnSteamServersConnected` / `OnSteamServersDisconnected`

**VA** `0x183E82780` / `0x183E828F0`.

```csharp
private static void OnSteamServersConnected()
{
    IsConnected = true;
    ForceRefresh(includeDefinitions: true);
}

private static void OnSteamServersDisconnected()
{
    IsConnected = false;
}
```

- `IsConnected` gate les mises à jour d'inventaire ;
- à la (re)connexion, un `ForceRefresh` relance l'inventaire et les définitions.

---

## 6. `OnSteamDefinitionsUpdated` — VA `0x183E812B0`

**Rôle** : invalider le cache de définitions et publier
`SteamDefinitionsUpdatedSignal`.

```csharp
private static void OnSteamDefinitionsUpdated()
{
    // rafraîchir les EntitlementConfig
    QueuedSignalRouter.Publish(new SteamDefinitionsUpdatedSignal());
}
```

`UncappedSteamManager.OnSteamDefinitionsUpdated` (`0x183E91FD0`) réagit en
mettant à jour le flag CBT (`UpdateSteamInventoryCBTOnlyFlag`).

---

## 7. `UncappedSteamManager`

```csharp
public class UncappedSteamManager : MonoBehaviour, ISteamManager,
    IInjectGameDependencies, ICreateHandler, IInitializeHandler, IReleaseHandler
{
    private Simulation _simulation;                       // +0x20
    private UncappedSteamFriends _steamFriends;           // +0x28
    private ClientGlobalConfigDefinition _clientGlobalConfig; // +0x30
}
```

| Méthode | VA | Effet |
|---|---:|---|
| `Create` | `0x183E91B70` | `_steamFriends = new UncappedSteamFriends()` |
| `Initialize` | `0x183E91C10` | `UpdateSteamInventoryCBTOnlyFlag()`, abonne `GameCreatedEvent`/`SimulationShutdownEvent`/`SteamDefinitionsUpdatedSignal`, `_steamFriends.Initialize()` |
| `Release` | `0x183E91DD0` | désabonne, `_steamFriends.Release()` |
| `OnGameCreated` | `0x183E91F90` | présence en partie |
| `OnSimulationShutdown` | `0x183E91FB0` | retour menu |

```csharp
public void Initialize()
{
    UpdateSteamInventoryCBTOnlyFlag();
    _simulation.GameCreatedEvent += OnGameCreated;
    _simulation.SimulationShutdownEvent += OnSimulationShutdown;
    _signalRouter.Subscribe<SteamDefinitionsUpdatedSignal>(OnSteamDefinitionsUpdated);
    _steamFriends.Initialize();
}
```

---

## 8. `UncappedSteamFriends.Initialize` — VA `0x183E733A0`

```text
SteamFriends.OnPersonaStateChange      += OnFriendUpdated
SteamFriends.OnFriendRichPresenceUpdate += OnFriendRichPresenceUpdated
AddNewFriend(SteamClient.SteamId)         // soi-même
pour chaque Friend des amis avec drapeaux : AddNewFriend(friend)
```

```csharp
public void Initialize()
{
    SteamFriends.OnPersonaStateChange += OnFriendUpdated;
    SteamFriends.OnFriendRichPresenceUpdate += OnFriendRichPresenceUpdated;

    AddNewFriend(SteamClient.SteamId);
    foreach (var f in SteamFriends.GetFriends(flags)) AddNewFriend(f);
}
```

---

## 9. Ordre résumé

```text
[1] SteamClient.Init(2820350)
[2] SteamInventory.Init()        (abonnements)
[3] UncappedSteamManager.Initialize() + UncappedSteamFriends.Initialize()
[4] boucle : SteamInventory.RunCallbacks()
[5] OnSteamServersConnected -> ForceRefresh
[6] OnSteamInventoryUpdated -> cache + signaux
```

---

## 10. Pièges

| Piège | Réalité |
|---|---|
| `SteamInventory.Init` avant `SteamClient.Init` | callbacks sans client |
| oublier `RunCallbacks` | aucun événement |
| appeler `RunCallbacks` hors main thread | crash/undefined |
| `IsConnected` non vérifié | inventaire vide |
| pas de `ForceRefresh` après reconnexion | inventaire périmé |
| confondre `OnInventoryUpdated` et `OnDefinitionsUpdated` | deux caches |

## 11. Vérifications

```powershell
cd 'E:\Battle Aces (Beta)\work\serveur\analysis'
python -u il2cpp_disasm.py 0x183E7E6F0 | Select-String 'add_'
python -u il2cpp_disasm.py 0x183E7FCA0
python -u il2cpp_disasm.py 0x183E91C10 0x183E733A0
```

Voir aussi : [04_inventaire_et_entitlements.md](04_inventaire_et_entitlements.md).