# Steam et services — documentation opérationnelle

**But** : documenter **tous** les appels Steam du client retail Battle Aces
(`37822`), la couche Facepunch.Steamworks, l'inventaire, l'authentification, le
remote storage, les amis/rich presence, la locale, **et** comment émuler Steam
pour reproduire et étendre le comportement.

**Périmètre** : Unity `2022.3.40f1`, IL2CPP, Facepunch.Steamworks.Win64,
`steam_api64.dll` Valve, App ID `2820350`.

**Avertissement** : les montages antérieurs (`frontemu`, shim, SmartSteamEmu,
CreamAPI) sont des **outils de test incomplets**. Ils ne servent pas de preuve du
comportement retail. Cette documentation s'appuie sur :

- `work\DiffableCs\` (code décompilé, `Facepunch.Steamworks.Win64` inclus) ;
- le build livré non modifié `E:\Battle Aces (Beta)\default` ;
- le désassemblage natif (`GameAssembly.dll`, `names_index.tsv`) ;
- les protos `RGame.Generated` ;
- les journaux réels (`Player.log`, `front_emu.log`).

---

## 1. Index des fiches

| Fiche | Rôle | État |
|---|---|---|
| [00_sources_et_preuves.md](00_sources_et_preuves.md) | sources, outils, preuves | Complet |
| [01_cartographie_stack.md](01_cartographie_stack.md) | tous les composants/modules | Complet |
| [02_initialisation_et_callbacks.md](02_initialisation_et_callbacks.md) | `SteamClient.Init`, pump, événements | Complet |
| [03_authentification_et_login.md](03_authentification_et_login.md) | ticket, login front, validation | Complet |
| [04_inventaire_et_entitlements.md](04_inventaire_et_entitlements.md) | cache inventaire, propriété | Complet |
| [05_generators_et_lootbox.md](05_generators_et_lootbox.md) | générateurs (loot boxes) | Complet |
| [06_craft_et_doublons.md](06_craft_et_doublons.md) | craft, doublons → monnaie | Complet |
| [07_achat_et_microtransactions.md](07_achat_et_microtransactions.md) | `StartPurchase`, micro-txn | Complet |
| [08_remote_storage.md](08_remote_storage.md) | `UncappedSteamRemoteStorageSync` | Complet |
| [09_amis_richpresence_et_join.md](09_amis_richpresence_et_join.md) | amis, rich presence, invitations | Complet |
| [10_locale_identite_watermark.md](10_locale_identite_watermark.md) | locale, identité, watermark | Complet |
| [11_scenes_et_chargement.md](11_scenes_et_chargement.md) | ce qui charge et où | Complet |
| [12_points_entree_et_extensions.md](12_points_entree_et_extensions.md) | où intervenir | Complet |
| [13_recettes.md](13_recettes.md) | recettes complètes | Complet |
| [14_pieges_et_limites.md](14_pieges_et_limites.md) | pièges, échecs, limites | Complet |
| [15_verifications.md](15_verifications.md) | commandes de vérification | Complet |
| [16_pont_inventaire_steam.md](16_pont_inventaire_steam.md) | pont d'inventaire natif (spécification + implémentation) | Complet |
| [17_proprietes_itemdefs.md](17_proprietes_itemdefs.md) | propriétés d'itemdef : valeurs et formats prouvés | Complet |
| [fonctions/README.md](fonctions/README.md) | comportement par méthode (5 fiches) | Complet |

---

## 2. Résumé en une page

```text
Bibliothèque        Facepunch.Steamworks.Win64 (managé) + steam_api64.dll (natif)
App ID              2820350 (RGameConsts.SteamApplicationId)

Boot
  SteamClient.Init(2820350)
  SteamInventory.Init()
     ├─ SteamInventory.OnInventoryUpdated      -> OnSteamInventoryUpdated
     ├─ SteamUser.OnGetAuthSessionTicketResponse
     ├─ SteamUser.OnValidateAuthTicketResponse
     ├─ SteamUser.OnMicroTxnAuthorizationResponse -> OnSteamMicroTxnAuthorizationResponse
     ├─ SteamInventory.OnDefinitionsUpdated    -> OnSteamDefinitionsUpdated
     ├─ SteamClient.OnGameRichPresenceJoinRequested -> OnGameRichPresenceJoinRequested
     └─ Dispatch.OnException                   -> OnSteamException
  boucle : SteamInventory.RunCallbacks() -> SteamClient.RunCallbacks()

Authentification
  SteamUser.GetAuthSessionTicketAsync(10s) -> AuthTicket
  FrontServerIntegration.SteamLoginAsync -> steam_login_request(ticket, steam_id)

Inventaire
  SteamInventory.UpdateInventoryFromSteam (throttle 7.5 s)
     -> UpdateInventoryCache -> ConvertDuplicatesToCurrency
     -> SteamInventoryUpdatedSignal
  IsOwned(entitlement) / TryGetEntitlementConfig

Acquisition
  Generator  : RunSteamGenerator -> InventoryDef.GenerateItemAsync -> loot box
  Craft      : CraftItems (max 50) / ConvertDuplicatesToCurrency
  Achat      : StartPurchase -> SteamInventory.StartPurchaseAsync -> micro-txn
  Remote     : UncappedSteamRemoteStorageSync (TailoredUX)

Présence
  SteamRichPresence (menu / en partie / invitable)
  UncappedSteamFriends (amis + relais)
```

---

## 3. Ce qui est prouvé

- Facepunch.Steamworks.Win64 + `steam_api64.dll` Valve dans le build `default` ;
- App ID `2820350` ;
- `SteamInventory.Init` s'abonne à un ensemble précis de callbacks (voir `02`) ;
- le login Steam passe par `GetAuthSessionTicketAsync(10)` puis
  `steam_login_request` ;
- l'inventaire est mis en cache par `Entitlement` et rafraîchi par
  `UpdateInventoryFromSteam` (throttle `7.5 s`, échec max `3`) ;
- les générateurs, le craft (`MaxCraftItemsPerCall = 50`), la conversion des
  doublons et l'achat (`StartPurchase`) sont implémentés dans `SteamInventory` ;
- `UncappedSteamRemoteStorageSync` gère un fichier Steam (`TailoredUXTracking`) ;
- `SteamRichPresence` et `UncappedSteamFriends` alimentent l'UI.

---

## 4. Conventions

- VA = `0x180000000 + RVA`.
- **Prouvé** : lu dans un asset/dump/désassemblage.
- **Contrat** : signature + effets observables ; détail interne reconstruit.
- **Émulation** : proposition pour reproduire côté serveur/Steam.

---

## 5. Fiches liées

| Sujet | Fiche |
|---|---|
| Steam/relais (init, ticket, shim, amis) | [`../reseau_et_steam/06_steam_et_relais.md`](../reseau_et_steam/06_steam_et_relais.md) |
| Contrats front/account | [`../reseau_et_steam/04_contrats_front.md`](../reseau_et_steam/04_contrats_front.md) |
| Sécurité et confiance | [`../reseau_et_steam/07_securite_et_modele_de_confiance.md`](../reseau_et_steam/07_securite_et_modele_de_confiance.md) |
| Warpath (battlepass) | [`../warpath/README.md`](../warpath/README.md) |
| Entitlements/cosmétiques | [`../cosmetiques/04_persistance_et_compte.md`](../cosmetiques/04_persistance_et_compte.md) |
| Implémentation de référence | [`../../serveur/steam_emu/README_FR.md`](../../serveur/steam_emu/README_FR.md) |

---

## 6. Ordre de lecture conseillé

| Objectif | Chemin |
|---|---|
| Refaire l'init + callbacks | 01 → 02 |
| Refaire le login Steam | 03 |
| Refaire l'inventaire/propriété | 04 |
| Refaire loot box / craft / achat | 05 → 06 → 07 |
| Refaire remote storage | 08 |
| Refaire amis/presence/locale | 09 → 10 |
| Émuler Steam | 13 → [`../../serveur/steam_emu/README_FR.md`](../../serveur/steam_emu/README_FR.md) |
| Diagnostiquer un échec Steam | 14 → 15 |