# 01 — Cartographie de la stack Steam

**Rôle** : lister tous les composants Steam du client, du natif jusqu'à l'UI,
avec leur rôle et leur point de contact.

---

## 1. Couches

```text
Natif        steam_api64.dll (Valve) + éventuel relais/shim
Managé       Facepunch.Steamworks.Win64
               SteamClient / SteamUser / SteamInventory / SteamFriends /
               SteamRemoteStorage / SteamApps / SteamUtils / SteamMatchmaking /
               SteamNetworkingSockets / Dispatch / InventoryDef / InventoryItem /
               Friend / AuthTicket / AppId / SteamId / FriendModel
Wrappers     UncappedSteamManager / SteamInventory / UncappedSteamFriends /
             UncappedSteamRemoteStorageSync / SteamRichPresence /
             SteamLocaleSelector / SteamUtil / SteamPrice / SteamGeneratorContext
Signaux      SteamInventoryUpdatedSignal / SteamDefinitionsUpdatedSignal /
             SteamMicroTxnAuthorizationResponseSignal /
             SteamServersConnectedSignal / SteamServersDisconnectedSignal /
             SteamGameRichPresenceJoinRequestedSignal
Services     AccountService / FrontServerIntegration / GameServerIntegration /
             ProgressionRuntime (Warpath) / Cosmetics
UI           SteamInventoryStateVM / SteamIdModel / FriendModel / EntitlementVM
Gameplay     EmoteSystem / SpraySystem / ArmyColorsManager (cosmétiques Steam)
```

---

## 2. Bibliothèque Facepunch — surface utilisée

| Type Facepunch | Utilisé pour |
|---|---|
| `SteamClient` | `Init(appId)`, `RunCallbacks`, `Name`, `SteamId`, `OnGameRichPresenceJoinRequested`, `OnServersConnected/Disconnected`, `IsValid` |
| `SteamUser` | `GetAuthSessionTicket`, `GetAuthSessionTicketAsync`, `OnGetAuthSessionTicketResponse`, `OnValidateAuthTicketResponse`, `OnMicroTxnAuthorizationResponse` |
| `SteamInventory` | `OnInventoryUpdated`, `OnDefinitionsUpdated`, `FindDefinition`, `GetAllItems`, `GenerateItemAsync`, `CraftItems`, `StartPurchaseAsync`, `GetItemDefinitionProperties` |
| `SteamFriends` | `GetFriends`, `GetFriend`, `OnFriendStateChange`, `OnFriendRichPresenceChange`, `SetRichPresence`, `OpenOverlay` |
| `SteamRemoteStorage` | `FileWrite`, `FileRead`, `FileExists`, `IsCloudEnabledForAccount` |
| `SteamApps` | `AppId`, `IsSubscribed`, `GetAppOwner` |
| `SteamUtils` | `SteamId`, `AppId`, `Language` |
| `SteamUserStats` | statistiques/achievements (si utilisés) |
| `Dispatch` | `OnException`, `OnDebug` |
| `InventoryDef` / `InventoryItem` | définition et instance d'item |
| `AuthTicket` | ticket d'auth (octets, `Cancel`) |
| `AppId` / `SteamId` | identifiants |

> La surface exacte est prouvée par les appels désassemblés (voir `02`–`10`).
> Facepunch est **managé** ; `steam_api64.dll` est la couche native.

---

## 3. Wrappers RGame

| # | Type | Fichier | Rôle | Preuve |
|---:|---|---|---|---|
| 1 | `UncappedSteamManager` | `UncappedSteamManager.cs` | `MonoBehaviour` racine Steam ; expose `SteamFriends`, réagit à `GameCreated`/`SimulationShutdown`/`SteamDefinitionsUpdated` | S1 |
| 2 | `ISteamManager` | `ISteamManager.cs` | interface (`SteamFriends`) | S1 |
| 3 | `SteamInventory` | `SteamInventory.cs` | **cœur** : cache inventaire, propriété, générateurs, craft, doublons, achat, micro-txn, callbacks | S1/S3 |
| 4 | `UncappedSteamFriends` | `UncappedSteamFriends.cs` | liste d'amis triée + overlay add friend | S1 |
| 5 | `UncappedSteamRemoteStorageSync` | `UncappedSteamRemoteStorageSync.cs` | fichiers Steam Cloud | S1 |
| 6 | `SteamRichPresence` | `SteamRichPresence.cs` | présence riche (menu, file, partie, cosmétiques, note) | S1 |
| 7 | `SteamLocaleSelector` | `SteamLocaleSelector.cs` | locale de départ (`IStartupLocaleSelector`) | S1 |
| 8 | `SteamUtil` | `SteamUtil.cs` | conversions SteamID, watermark | S1 |
| 9 | `SteamPrice` | `SteamPrice.cs` | enum de prix | S1 |
| 10 | `SteamGeneratorContext` | `SteamGeneratorContext.cs` | contexte d'ouverture de loot box | S1 |
| 11 | `ExchangeGeneratorContext` | `ExchangeGeneratorContext.cs` | contexte d'échange (doublons/tirages) | S1 |
| 12 | `SteamCraftingContainer` | `SteamCraftingContainer.cs` | conteneur de craft | S1 |
| 13 | `SteamCraftItemsResults` | `SteamCraftItemsResults.cs` | résultats de craft | S1 |
| 14 | `SteamDuplicateToCurrencyResults` | `SteamDuplicateToCurrencyResults.cs` | résultats doublons→monnaie | S1 |
| 15 | `SteamDigitalCurrencyTypeExtensions` | … | types de monnaie numérique | S1 |

---

## 4. Signaux Steam

| Signal | Déclenché quand | Récepteurs |
|---|---|---|
| `SteamInventoryUpdatedSignal` | inventaire rafraîchi | UI collection/boutique, Warpath |
| `SteamDefinitionsUpdatedSignal` | définitions d'items mises à jour | `UncappedSteamManager`, boutiques |
| `SteamMicroTxnAuthorizationResponseSignal` | retour d'un paiement | boutique, battlepass |
| `SteamServersConnectedSignal` / `SteamServersDisconnectedSignal` | connexion Steam | inventaire, présence |
| `SteamGameRichPresenceJoinRequestedSignal` | invitation de rejoindre | front/party |

```csharp
public struct SteamInventoryUpdatedSignal { }
public struct SteamDefinitionsUpdatedSignal { }
public struct SteamMicroTxnAuthorizationResponseSignal
{
    public AppId AppId;
    public ulong OrderId;
    public bool Authorized;
}
```

---

## 5. Données clés

| Élément | Type | Rôle |
|---|---|---|
| `Entitlement` | `IntegerElement` | droit (unité, cosmétique, battlepass, bundle) |
| `EntitlementConfig` | config | mapping entitlement ↔ `InventoryDefId` Steam, rareté, type |
| `InventoryDefId` | `ulong` | identifiant de définition Steam |
| `InventoryDef` | Facepunch | définition d'item Steam |
| `InventoryItem` | Facepunch | instance d'item Steam |
| `RewardItemEntitlement` | classe | entitlement dans une récompense |
| `SteamDigitalCurrencyType` | enum | monnaie (HCT, …) |

### 5.1 Types d'items Steam

Constantes de `SteamInventory` :

```csharp
public const string ItemTypeBundle = "bundle";
public const string ItemTypeItem = "item";
public const string ItemTypeGenerator = "generator";
```

---

## 6. Dépendances

```text
SteamClient ──> SteamInventory ──> EntitlementCache ──> AccountService / Cosmetics
     │                │
     │                ├──> RunSteamGenerator ──> loot box ──> SteamInventoryUpdatedSignal
     │                ├──> CraftItems / ConvertDuplicatesToCurrency
     │                └──> StartPurchase ──> micro-txn ──> UpdateInventoryFromSteam
     │
SteamUser ──> AuthTicket ──> FrontServerIntegration.steam_login_request
SteamFriends ──> UncappedSteamFriends ──> UI AMIS
SteamRemoteStorage ──> UncappedSteamRemoteStorageSync ──> TailoredUX
SteamClient ──> SteamRichPresence ──> amis/overlay
SteamUtils.GameLanguage ──> SteamLocaleSelector ──> Localization
```

---

## 7. Ce qui n'est **pas** dans la stack

| Interface Facepunch | Utilisée par le jeu ? | Preuve |
|---|---|---|
| `SteamUserStats` / achievements | **non** | aucun appel hors de l'assembly Facepunch |
| `SteamMatchmaking` / `SteamMatchmakingServers` | **non** | matchmaking maison via FrontEmu/gRPC |
| `SteamNetworkingSockets` / `SteamNetworkingMessages` | **non** | réseau de partie via `Simulation.dll` + relais |
| `SteamUGC` | **non** | aucun atelier/workshop |
| `SteamGameServer` / `SteamGameServerStats` | **non** | pas de serveur dédié Steam |
| `SteamHTTP` | **non** | les appels HTTP passent par `UnityWebRequest`/backend |

Commande de vérification :

```powershell
cd 'E:\Battle Aces (Beta)\work\DiffableCs'
Get-ChildItem RGame -Recurse -File -Include '*.cs' |
  Select-String -Pattern 'SteamUserStats\.|SteamMatchmaking\.|SteamNetworkingSockets\.|SteamUGC\.|SteamGameServer\.|SteamHTTP\.'
# attendu : aucun résultat
```

Autres absences :

- pas de validation de ticket côté client (le ticket est transmis) ;
- pas de serveur Steam dédié (relais seulement) ;
- `SmartSteamEmu`, CreamAPI et le shim sont des **artefacts de test**.

---

## 8. Voir aussi

- Initialisation : [02_initialisation_et_callbacks.md](02_initialisation_et_callbacks.md)
- Auth : [03_authentification_et_login.md](03_authentification_et_login.md)
- Inventaire : [04_inventaire_et_entitlements.md](04_inventaire_et_entitlements.md)
- Émulateur : [`../../serveur/steam_emu/README_FR.md`](../../serveur/steam_emu/README_FR.md)