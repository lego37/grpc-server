# 01 — `Init`, `Reset`, `RunCallbacks` et événements

**Rôle** : comportement des méthodes de cycle de vie de `SteamInventory`.

| Méthode | VA |
|---|---|
| `SteamInventory.Init` | `0x183E7E6F0` |
| `SteamInventory.Reset` | `0x183E7F470` |
| `SteamInventory.RunCallbacks` | `0x183E7FCA0` |
| `SteamInventory.OnSteamServersConnected` | `0x183E82780` |
| `SteamInventory.OnSteamServersDisconnected` | `0x183E828F0` |
| `SteamInventory.OnSteamDefinitionsUpdated` | `0x183E812B0` |

---

## 1. `Init` — `0x183E7E6F0`

```text
Init():
    Reset()
    Dispatch.OnException += OnSteamException
    SteamInventory.OnInventoryUpdated += OnSteamInventoryUpdated
    SteamUser.OnGetAuthSessionTicketResponse += <lambda>
    SteamUser.OnValidateAuthTicketResponse += <lambda>
    SteamUser.OnMicroTxnAuthorizationResponse += OnSteamMicroTxnAuthorizationResponse
    SteamClient.OnGameRichPresenceJoinRequested += OnGameRichPresenceJoinRequested
    SteamInventory.OnDefinitionsUpdated += OnSteamDefinitionsUpdated
    SteamServersConnected += OnSteamServersConnected
    SteamServersDisconnected += OnSteamServersDisconnected
```

### Prédicats

- `SteamClient.Init(appId)` doit avoir réussi **avant** ;
- appeler `Init` deux fois sans `Reset` duplique les abonnements.

### Appelants

Le bootstrap du client (natif/très tôt), voir
[../11_scenes_et_chargement.md](../11_scenes_et_chargement.md).

---

## 2. `Reset` — `0x183E7F470`

```text
Reset():
    InventoryCache.Clear()
    PendingInventoryCache.Clear()
    EntitlementCache.Clear()
    OutstandingRequest = 0
    ExpectedInventoryUpdate = 0
    OustandingCallsInParallel = 0
    InventoryUpdateRequestQueued = 0
    InventoryUpdateFailedCount = 0
    QueuedSignalRouter = new SignalRouter()
```

`Reset` **ne désabonne pas** : il vide les caches et remet les compteurs à zéro.
`Quit`/`SteamClient.Shutdown` font le désabonnement.

---

## 3. `RunCallbacks` — `0x183E7FCA0`

```text
RunCallbacks():
    (verrou d'initialisation unique)
    parcourir les handlers abonnés
    pour chacun: invoquer le callback en attente
```

- doit être appelé **une fois par frame**, sur le **main thread** ;
- sans pompe, aucun callback (inventaire, micro-txn, invitations) ;
- ne pas appeler depuis un thread de fond.

---

## 4. `OnSteamServersConnected` — `0x183E82780`

```text
OnSteamServersConnected():
    IsConnected = true
    ForceRefresh(includeDefinitions: true)
```

`ForceRefresh` relance l'inventaire et les définitions.

---

## 5. `OnSteamServersDisconnected` — `0x183E828F0`

```text
OnSteamServersDisconnected():
    IsConnected = false
```

Les mises à jour d'inventaire sont bloquées tant que `IsConnected` est faux.

---

## 6. `OnSteamDefinitionsUpdated` — `0x183E812B0`

```text
OnSteamDefinitionsUpdated():
    (invalide le cache de définitions)
    QueuedSignalRouter.Publish(new SteamDefinitionsUpdatedSignal())
```

`UncappedSteamManager.OnSteamDefinitionsUpdated` (`0x183E91FD0`) réagit en
mettant à jour le flag CBT.

---

## 7. Pièges

| Piège | Réalité |
|---|---|
| `Init` avant `SteamClient.Init` | pas de callbacks |
| `Reset` = désabonnement | non, il vide seulement |
| `RunCallbacks` par événement | doit être par frame |
| `IsConnected` ignoré | inventaire vide |
| pas de `ForceRefresh` après reconnexion | inventaire périmé |

## 8. Vérifications

```powershell
cd 'E:\Battle Aces (Beta)\work\serveur\analysis'
python -u il2cpp_disasm.py 0x183E7E6F0 0x183E7F470 0x183E7FCA0
python -u il2cpp_disasm.py 0x183E82780 0x183E828F0 0x183E812B0
```

Voir aussi : [../02_initialisation_et_callbacks.md](../02_initialisation_et_callbacks.md).