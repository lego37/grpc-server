# Intégration native — `steam_api64.dll`

**Rôle** : expliquer comment brancher l'émulateur Python (`serveur/steam_emu/`)
sur un client qui appelle la DLL Valve `steam_api64.dll`, sans prétendre
reproduire toute l'ABI Steamworks.

> **Pourquoi pas de DLL toute faite ici ?** Facepunch.Steamworks appelle la DLL
> Valve via des **vtables** (`ISteamUser`, `ISteamInventory`, ...) dont les
> layouts changent avec la version de `steam_api64`. Une fausse DLL incomplète
> ferait planter le client sans rien prouver. La logique (inventaire,
> progression, Warpath, cosmétiques) est implémentée et testée dans le package
> Python ; ce document décrit le **transport** à écrire pour la relier.

---

## 1. Deux stratégies

### 1.1 Proxy + backend IPC (recommandé pour tester)

```text
BattleAces.exe
  -> steam_api64.dll  (proxy)
       ├─ forwarde les exports non émulés vers steam_api64_o.dll (Valve)
       └─ pour les exports émulés :
            HTTP -> http://127.0.0.1:8765/emu/...
```

Avantages :

- pas besoin de reproduire les vtables Valve ;
- le backend est testable indépendamment (`python -m unittest`) ;
- on peut journaliser chaque appel.

Inconvénient : il faut un client HTTP (WinHTTP) dans le proxy.

### 1.2 Remplacement complet (`steam_api64.dll` maison)

Il faut alors fournir :

- `SteamAPI_Init`, `SteamAPI_InitSafe`, `SteamAPI_Shutdown`,
  `SteamAPI_RunCallbacks`, `SteamAPI_RestartAppIfNecessary` ;
- `SteamAPI_ISteamClient_*` (au minimum `GetISteamUser`,
  `GetISteamInventory`, `GetISteamRemoteStorage`, `GetISteamFriends`,
  `GetISteamUtils`, `GetISteamApps`) ;
- les interfaces elles-mêmes (`ISteamUser`, `ISteamInventory`, ...) avec leurs
  vtables.

C'est cette voie qui demande le plus de travail et qui casse à chaque mise à
jour de Steamworks.

---

## 2. Exports observés / utiles

| Export | Interface | Backend |
|---|---|---|
| `SteamAPI_Init` | — | `SteamEmulator.init` |
| `SteamAPI_InitSafe` | — | idem |
| `SteamAPI_Shutdown` | — | `SteamEmulator.shutdown` |
| `SteamAPI_RunCallbacks` | — | `SteamEmulator.run_callbacks` |
| `SteamAPI_RestartAppIfNecessary` | — | retourne `false` |
| `SteamAPI_ISteamUser_GetAuthSessionTicket` | `ISteamUser` | `SteamUser.get_auth_session_ticket` |
| `SteamAPI_ISteamUser_CancelAuthTicket` | `ISteamUser` | `SteamUser.cancel_auth_ticket` |
| `SteamAPI_ISteamUser_BeginAuthSession` | `ISteamUser` | `SteamUser.begin_auth_session` |
| `SteamAPI_ISteamUser_GetSteamID` | `ISteamUser` | `SteamClient.steam_id` |
| `SteamAPI_ISteamInventory_GetAllItems` | `ISteamInventory` | `InventoryEngine.to_proto` |
| `SteamAPI_ISteamInventory_GetItemDefinition` | `ISteamInventory` | `EntitlementConfig` |
| `SteamAPI_ISteamInventory_GenerateItems` | `ISteamInventory` | `run_generator` |
| `SteamAPI_ISteamInventory_ConsumeItem` | `ISteamInventory` | `craft_items` |
| `SteamAPI_ISteamInventory_StartPurchase` | `ISteamInventory` | `start_purchase` |
| `SteamAPI_ISteamRemoteStorage_FileWrite` | `ISteamRemoteStorage` | `file_write` |
| `SteamAPI_ISteamRemoteStorage_FileRead` | `ISteamRemoteStorage` | `file_read` |
| `SteamAPI_ISteamRemoteStorage_FileExists` | `ISteamRemoteStorage` | `file_exists` |
| `SteamAPI_ISteamRemoteStorage_GetQuota` | `ISteamRemoteStorage` | `quota_*` |
| `SteamAPI_ISteamFriends_SetRichPresence` | `ISteamFriends` | `set_rich_presence` |
| `SteamAPI_ISteamFriends_GetFriendCount` | `ISteamFriends` | `get_friends` |
| `SteamAPI_ISteamFriends_OpenOverlay` | `ISteamFriends` | `open_overlay` |
| `SteamAPI_ISteamUtils_GetSteamUILanguage` | `ISteamUtils` | `SteamUtils.language` |
| `SteamAPI_ISteamApps_GetAppOwner` | `ISteamApps` | `check_app_ownership` |
| `SteamAPI_ISteamApps_BIsSubscribedApp` | `ISteamApps` | `check_app_ownership` |

> Les noms exacts dépendent de la version de `steam_api64`. Vérifier avec
> `dumpbin /exports steam_api64.dll` (build `default`).

---

## 3. Contrat du proxy

```c
// Pseudo-code
BOOL SteamAPI_Init(void) {
    return backend_post("/emu/login", "{}") != NULL;
}

void SteamAPI_RunCallbacks(void) {
    backend_get("/emu/profile");   // ou une route dédiée /emu/pump
}

uint32 SteamAPI_ISteamUser_GetAuthSessionTicket(
    ISteamUser* self, void* ticket, int max, uint32* size, void* id) {
    // 1. backend_get("/emu/ticket") -> bytes
    // 2. copier dans `ticket` (taille <= max)
    // 3. *size = taille ; retourner un handle non nul
}
```

Règles :

- **toujours** forwarder les exports non émulés vers `steam_api64_o.dll`
  (chargement dynamique + `GetProcAddress`) ;
- ne pas bloquer le thread de rendu dans les appels HTTP (utiliser un cache) ;
- respecter l'alignement et les conventions `__stdcall`/`__cdecl` attendues ;
- ne jamais retourner de pointeur vers une chaîne temporaire.

---

## 4. Pièges ABI

| Piège | Conséquence |
|---|---|
| mauvaise vtable | crash au premier appel |
| `this` décalé | corruption mémoire |
| taille de struct `GetAuthSessionTicketResponse_t` erronée | callback illisible |
| `SteamAPI_RunCallbacks` non pompé | aucun événement |
| appeler la DLL avant `SteamAPI_Init` | crash |
| App ID incohérent | `SteamAPI_Init` échoue |

---

## 5. Vérifier la DLL livrée

```powershell
Get-Item 'E:\Battle Aces (Beta)\default\steam_api64.dll' | Select-Object Length
dumpbin /exports 'E:\Battle Aces (Beta)\default\steam_api64.dll' | Select-String 'SteamAPI_ISteam'
```

Attendu : 298 384 octets, exports `SteamAPI_ISteam*` présents.

---

## 6. Voir aussi

- [`../README_FR.md`](../README_FR.md) — backend Python.
- [`../../../Documentation/steam/02_initialisation_et_callbacks.md`](../../../Documentation/steam/02_initialisation_et_callbacks.md)
- [`../../../Documentation/steam/03_authentification_et_login.md`](../../../Documentation/steam/03_authentification_et_login.md)
- [`../../../Documentation/steam/12_points_entree_et_extensions.md`](../../../Documentation/steam/12_points_entree_et_extensions.md)