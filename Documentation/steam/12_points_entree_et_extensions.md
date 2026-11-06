# 12 — Points d'entrée et extensions

**Rôle** : dire **où intervenir** pour modifier ou étendre le comportement Steam
(émulation, ajout de fonctionnalités, débogage), sans casser le retail.

---

## 1. Points d'entrée par objectif

| Objectif | Point d'entrée | Fichier / VA |
|---|---|---|
| changer l'App ID | `RGameConsts.SteamApplicationId` | `RGameConsts.cs` |
| activer/désactiver le chemin réel | `SteamClient.initialized` (`+0xb8`) | `FrontServerIntegration.Login` |
| fournir un ticket | `SteamUser.GetAuthSessionTicketAsync` | `0x183E3CB70` |
| valider un ticket | `AuthenticateUserTicket` (Web API) | serveur |
| injecter un inventaire | `ISteamInventory::GetAllItems` | DLL émulateur |
| simuler une mise à jour | `OnSteamInventoryUpdated` | `0x183E80F10` |
| forcer un refresh | `SteamInventory.ForceRefresh` | `0x183E89F80` |
| ajouter un générateur | `RunSteamGenerator` | `0x183E8A060` |
| ajouter une recette | `CraftItems` | `0x183E84D10` |
| simuler un achat | `OnSteamMicroTxnAuthorizationResponse` | `0x183E82560` |
| ajouter un fichier Cloud | `UncappedSteamRemoteStorageSync.AllRemoteFiles` | `0x183E92110` |
| changer la rich presence | `SteamRichPresence` | `0x183E8E3D0` |
| ajouter un ami | `UncappedSteamFriends.AddNewFriend` | `0x183E73E50` |
| locale | `SteamLocaleSelector` | `0x183B64300` |
| watermark | `SteamUtil.ToWatermark` | `0x183E91320` |

---

## 2. Extension côté client (sans toucher au retail)

### 2.1 Hook managé

Un plugin BepInEx/MelonLoader peut :

```csharp
[HarmonyPatch(typeof(SteamInventory), nameof(SteamInventory.Init))]
static class Patch_Init
{
    static void Postfix()
    {
        // s'abonner à des signaux supplémentaires
    }
}

[HarmonyPatch(typeof(SteamInventory), nameof(SteamInventory.StartPurchase))]
static class Patch_Purchase
{
    static bool Prefix(IntKey<Entitlement> e, uint amount, ref PurchaseItemStatus __result)
    {
        // achat de test : accorder directement
        SteamInventory.AddEntitlementToPendingInventoryCache(e);
        SteamInventory.ForceRefresh(true);
        __result = PurchaseItemStatus.OK;
        return false;
    }
}
```

### 2.2 Hook natif

`steam_api64.dll` peut être remplacée par un proxy qui forwarde vers la DLL
Valve (`steam_api64_o.dll`) et intercepte :

| Export | Utilité |
|---|---|
| `SteamAPI_Init` | forcer un App ID / une identité |
| `SteamAPI_RunCallbacks` | injecter des callbacks |
| `SteamUser()->GetAuthSessionTicket` | fournir un ticket |
| `SteamInventory()->GetAllItems` | inventaire de test |
| `SteamRemoteStorage()->FileWrite` | Cloud de test |
| `SteamFriends()->SetRichPresence` | présence de test |

Voir [`../reseau_et_steam/06_steam_et_relais.md`](../reseau_et_steam/06_steam_et_relais.md)
et [`../../serveur/steam_emu/README_FR.md`](../../serveur/steam_emu/README_FR.md).

### 2.3 Émulateur complet

Un émulateur doit fournir les interfaces `ISteamUser`, `ISteamInventory`,
`ISteamRemoteStorage`, `ISteamFriends`, `ISteamUtils`, `ISteamApps`,
`ISteamClient`, et la boucle `SteamAPI_RunCallbacks`.
Voir [`../../serveur/steam_emu/README_FR.md`](../../serveur/steam_emu/README_FR.md).

---

## 3. Extension côté serveur

| Besoin | Où |
|---|---|
| accepter un ticket | handler `steam_login_request` |
| fournir un profil | `LoginResponse.ProfileData` |
| accorder un entitlement | inventaire du profil |
| piloter la progression | `ReconcileProgressionResponse` / `EndOfGameResponse` |
| débloquer le premium | entitlement dans l'inventaire |
| changer les prix | `EntitlementExchangeCost` / `EntitlementConfig` |
| ajouter une saison | `SeasonConfig` / `BattlePassConfig` |

Voir [`../warpath/09_recettes.md`](../warpath/09_recettes.md).

---

## 4. Points de coupure (à ne pas casser)

| Point | Risque |
|---|---|
| `SteamClient.Init` avant `SteamInventory.Init` | aucun callback |
| `RunCallbacks` hors main thread | crash |
| `IsConnected` non vérifié | inventaire vide |
| `ForceRefresh` sans `includeDefinitions` | définitions périmées |
| `StartPurchase` sans `TryLockRequest` | double achat |
| `CraftItems` > 50 | refus |
| `Write` sans `MarkAsChanged` | rien écrit |
| quota Cloud dépassé | `InsufficientStorage` |

---

## 5. Ordre recommandé pour une extension

```text
1. Émulateur natif (DLL) : Init + ticket + inventaire minimal
2. Serveur : login + profil + progression
3. Ajouter générateurs / craft / achat
4. Ajouter remote storage
5. Ajouter amis / rich presence
6. Ajouter locale / watermark
7. Ajouter Warpath / cosmétiques
```

---

## 6. Voir aussi

- [02_initialisation_et_callbacks.md](02_initialisation_et_callbacks.md)
- [13_recettes.md](13_recettes.md)
- [14_pieges_et_limites.md](14_pieges_et_limites.md)
- [`../warpath/07_ui_et_scenes.md`](../warpath/07_ui_et_scenes.md) — écrans Warpath
- [`../warpath/09_recettes.md`](../warpath/09_recettes.md) — recettes Warpath
- [`../../serveur/steam_emu/README_FR.md`](../../serveur/steam_emu/README_FR.md)