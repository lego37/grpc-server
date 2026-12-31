# Émulateur Steam + Warpath — implémentation de référence

**But** : fournir une implémentation **complète, exécutable et testée** de la
couche Steam et du battle pass (Warpath) de Battle Aces, dans un dossier
**autre que `frontemu`**. Elle sert à la fois de :

- **backend d'émulation** (inventaire, générateurs, craft, doublons, achat,
  Cloud, amis, rich presence, locale, watermark, ticket) ;
- **implémentation serveur de référence** (profil, progression, récompenses,
  premium, achat de niveaux, cosmétiques) ;
- **documentation vivante** : chaque règle du code renvoie à une fiche de
  `Documentation/steam/` ou `Documentation/warpath/`.

**Ce n'est pas** un remplacement de `steam_api64.dll` : c'est le **cerveau**
(pure Python, sans dépendance) que le shim natif peut appeler. Voir §7.

---

## 1. Démarrage rapide

```powershell
cd 'E:\Battle Aces (Beta)\work\serveur\steam_emu'
python -m unittest discover -s tests -v
python run_server.py --host 127.0.0.1 --port 8765
```

Puis, dans un autre terminal :

```powershell
curl http://127.0.0.1:8765/emu/profile
curl http://127.0.0.1:8765/emu/battlepass
curl http://127.0.0.1:8765/emu/inventory
curl "http://127.0.0.1:8765/ISteamUser/CheckAppOwnership/v1?steamid=76561198090297144&appid=2820350"
```

Résultat attendu : un JSON avec le profil, l'inventaire, le battle pass et
l'état Steam.

---

## 2. Arborescence

```text
serveur/steam_emu/
├─ README_FR.md
├─ run_server.py                 # lance le serveur HTTP
├─ steam_emu/
│  ├─ __init__.py                # exports
│  ├─ model.py                   # types, protos, progression, cosmétiques
│  ├─ inventory.py               # SteamInventory (cache, craft, générateurs…)
│  ├─ data.py                    # données de démonstration + helpers
│  ├─ steam_api.py               # client, user, remote storage, amis, watermark
│  └─ server.py                  # serveur HTTP (Web API + /emu)
└─ tests/
   └─ test_emulator.py           # 31 tests
```

---

## 3. Correspondance avec le retail

| Retail | Implémentation | Fiche |
|---|---|---|
| `SteamClient.Init(2820350)` | `SteamClient.init` | [`../../Documentation/steam/02_initialisation_et_callbacks.md`](../../Documentation/steam/02_initialisation_et_callbacks.md) |
| `SteamUser.GetAuthSessionTicketAsync` | `SteamUser.get_auth_session_ticket` | [`../../Documentation/steam/03_authentification_et_login.md`](../../Documentation/steam/03_authentification_et_login.md) |
| `SteamInventory.IsOwned` | `InventoryEngine.is_owned` | [`../../Documentation/steam/04_inventaire_et_entitlements.md`](../../Documentation/steam/04_inventaire_et_entitlements.md) |
| `SteamInventory.RunSteamGenerator` | `InventoryEngine.run_generator` | [`../../Documentation/steam/05_generators_et_lootbox.md`](../../Documentation/steam/05_generators_et_lootbox.md) |
| `SteamInventory.CraftItems` | `InventoryEngine.craft_items` | [`../../Documentation/steam/06_craft_et_doublons.md`](../../Documentation/steam/06_craft_et_doublons.md) |
| `SteamInventory.StartPurchase` | `InventoryEngine.start_purchase` | [`../../Documentation/steam/07_achat_et_microtransactions.md`](../../Documentation/steam/07_achat_et_microtransactions.md) |
| `UncappedSteamRemoteStorageSync` | `SteamRemoteStorage` | [`../../Documentation/steam/08_remote_storage.md`](../../Documentation/steam/08_remote_storage.md) |
| `UncappedSteamFriends` / `SteamRichPresence` | `SteamFriends` | [`../../Documentation/steam/09_amis_richpresence_et_join.md`](../../Documentation/steam/09_amis_richpresence_et_join.md) |
| `SteamLocaleSelector` / `SteamUtil` | `get_startup_locale`, `to_watermark` | [`../../Documentation/steam/10_locale_identite_watermark.md`](../../Documentation/steam/10_locale_identite_watermark.md) |
| `BattlePassRuntime` | `BattlePassRuntime` | [`../../Documentation/warpath/04_progression_et_niveaux.md`](../../Documentation/warpath/04_progression_et_niveaux.md) |
| `ProgressionRuntime.UpdateProgressionLevel` | `ProgressionRuntime.update_progression_level` | [`../../Documentation/warpath/04_progression_et_niveaux.md`](../../Documentation/warpath/04_progression_et_niveaux.md) |
| `BattlePassRuntime.IsSubscribed` | `BattlePassRuntime.is_subscribed` | [`../../Documentation/warpath/06_premium_et_achat_de_niveaux.md`](../../Documentation/warpath/06_premium_et_achat_de_niveaux.md) |
| `ProgressionRewardItemRuntime.UpdateState` | `ProgressionRewardItemRuntime.update_state` | [`../../Documentation/warpath/05_recompenses_et_claim.md`](../../Documentation/warpath/05_recompenses_et_claim.md) |
| `CosmeticLoadout` 12 slots | `CosmeticCollection` | [`../../Documentation/cosmetiques/04_persistance_et_compte.md`](../../Documentation/cosmetiques/04_persistance_et_compte.md) |

---

## 4. Modèle

### 4.1 Inventaire

```python
inv = InventoryEngine(configs)
inv.add(entitlement_id, quantity)
inv.is_owned(entitlement_id)
inv.get_total_item_count(entitlement_id)
inv.craft_items(target, ingredient, instances)     # max 50
inv.convert_duplicates()
inv.run_generator(generator_id, count)             # max 200/appel
inv.start_purchase(entitlement_id, amount)
```

`EntitlementConfig` porte :

```python
EntitlementConfig(
    key=...,
    entitlement_type=EntitlementType.Item,      # Item / Bundle / Generator
    item_type=EntitlementItemType.Cosmetic,     # Cosmetic / Unit / Currency
    cosmetic_key=..., entity_key=...,
    rarity=...,
    recipes={ingredient_id: cost_per_instance},
    generator_items=[(entitlement_id, weight)],
    bundle_items=[(entitlement_id, quantity)],
    exchange_costs=[EntitlementExchangeCost(...)],
)
```

### 4.2 Progression

```python
bp = profile.season.battlepass
bp.current_level
bp.current_progress_to_next_level
bp.total_progress_to_next_level
bp.maximum_level
bp.is_subscribed()
bp.subscription_price()
bp.total_level_purchase_price(count)
bp.has_enough_currency(count)       # utilise EntitlementExchangeCost.EntitlementKey
bp.purchase_levels(count)           # reconstruction du maillon absent du retail
```

> **Écart retail assumé** : dans le build 37822, `UpgradeBattlePassLevel` ne
> fait que valider des index ; aucun `CraftItems` n'est appelé et aucun niveau
> n'est accordé. `purchase_levels` est donc une **reconstruction** du maillon
> manquant, documentée dans
> [`../../Documentation/warpath/06_premium_et_achat_de_niveaux.md`](../../Documentation/warpath/06_premium_et_achat_de_niveaux.md) §3.5–3.6.

### 4.3 Récompenses

```python
from steam_emu.data import grant_level, grant_premium

grant_level(profile, "free", 3)     # -> ProgressionItemState (Granted)
grant_level(profile, "paid", 3)     # None si non premium
grant_premium(profile)
grant_level(profile, "paid", 3)     # accordé
```

### 4.4 Cosmétiques

```python
profile.cosmetics.equip("Banner", 1)
profile.cosmetics.to_loadout_proto()
# {'Fatality': None, 'ArmyColor': None, ..., 'Banner': 1, ...}
```

---

## 5. API HTTP

### 5.1 Web API Steam

| Méthode | Route | Réponse |
|---|---|---|
| GET | `/ISteamUserAuth/AuthenticateUserTicket/v1?appid=&ticket=&steamid=` | `{success, steam_id, app_id, ticket_size}` |
| GET | `/ISteamUser/GetPlayerSummaries/v2?steamids=` | `{response:{players:[...]}}` |
| GET | `/ISteamUser/CheckAppOwnership/v1?steamid=&appid=` | `{ownsapp, permanent, ...}` |

### 5.2 Émulation

| Méthode | Route | Corps |
|---|---|---|
| GET | `/emu/profile` | — |
| GET | `/emu/inventory` | — |
| GET | `/emu/battlepass` | — |
| GET | `/emu/cosmetics` | — |
| GET | `/emu/steam` | — |
| GET | `/emu/locale` | — |
| POST | `/emu/login` | `{steam_auth_ticket, steam_id, name}` |
| POST | `/emu/inventory/grant` | `{entitlement_id, quantity}` |
| POST | `/emu/inventory/duplicates` | `{auto_protection}` |
| POST | `/emu/generator` | `{generator_id, count}` |
| POST | `/emu/craft` | `{target, ingredient, instances}` |
| POST | `/emu/purchase` | `{entitlement, amount}` |
| POST | `/emu/battlepass/xp` | `{amount}` |
| POST | `/emu/battlepass/grant-level` | `{track, level}` |
| POST | `/emu/battlepass/grant-premium` | — |
| POST | `/emu/battlepass/purchase-levels` | `{count}` |
| POST | `/emu/cosmetics/equip` | `{slot, item_id}` |
| POST | `/emu/steam/remote` | `{name, data_base64}` |
| GET | `/emu/steam/remote/<name>` | — |
| POST | `/emu/steam/richpresence` | `{key, value}` |
| POST | `/emu/steam/join` | `{friend_steam_id, connect}` |

### 5.3 Exemples

```powershell
# login
curl -X POST http://127.0.0.1:8765/emu/login `
  -H "Content-Type: application/json" `
  -d '{\"steam_auth_ticket\":\"\",\"steam_id\":76561198090297144,\"name\":\"Player\"}'

# XP + niveau
curl -X POST http://127.0.0.1:8765/emu/battlepass/xp `
  -H "Content-Type: application/json" -d '{\"amount\":300}'

# accorder un palier gratuit
curl -X POST http://127.0.0.1:8765/emu/battlepass/grant-level `
  -H "Content-Type: application/json" -d '{\"track\":\"free\",\"level\":2}'

# premium
curl -X POST http://127.0.0.1:8765/emu/battlepass/grant-premium
```

---

## 6. Scénario de vérification

```python
from steam_emu.data import build_profile, add_xp, grant_premium, grant_level
from steam_emu.model import STATE_...

p = build_profile(progress=0)
add_xp(p, 300)
bp = p.season.battlepass
assert (bp.current_level, bp.current_progress_to_next_level,
        bp.total_progress_to_next_level) == (3, 50, 200)

state = grant_level(p, "free", 3)
assert state.state.name == "Granted"
assert p.inventory.is_owned(state.granted_reward.entitlements[0])

assert grant_level(p, "paid", 3) is None       # pas premium
grant_premium(p)
assert grant_level(p, "paid", 3) is not None
```

Ce scénario est couvert par `tests/test_emulator.py`
(`test_level_math`, `test_grant_free_level`,
`test_paid_level_requires_premium`).

---

## 7. Brancher un vrai client (shim natif)

Le client retail appelle `steam_api64.dll` (Valve) via Facepunch. Pour que le
**vrai** chemin Steam s'active (`SteamClient.initialized`), il faut une DLL qui
expose les mêmes exports et délègue au backend :

| Export | Rôle | Backend |
|---|---|---|
| `SteamAPI_Init` / `SteamAPI_InitSafe` | initialiser | `SteamEmulator.init` |
| `SteamAPI_RunCallbacks` | pompe | `SteamEmulator.run_callbacks` |
| `SteamAPI_Shutdown` | arrêter | `SteamEmulator.shutdown` |
| `SteamAPI_ISteamUser_GetAuthSessionTicket` | ticket | `SteamUser.get_auth_session_ticket` |
| `SteamAPI_ISteamInventory_GetAllItems` | inventaire | `InventoryEngine` |
| `SteamAPI_ISteamInventory_GenerateItems` | loot box | `run_generator` |
| `SteamAPI_ISteamInventory_ConsumeItem` | craft | `craft_items` |
| `SteamAPI_ISteamRemoteStorage_*` | Cloud | `SteamRemoteStorage` |
| `SteamAPI_ISteamFriends_SetRichPresence` | présence | `SteamFriends` |

Deux façons de relier la DLL au backend :

1. **in-process** : embarquer Python (CPython) et appeler le package ;
2. **IPC** : la DLL parle HTTP au serveur `run_server.py`
   (`http://127.0.0.1:8765/emu/...`).

Un guide d'intégration native (surface d'exports, deux stratégies, pièges ABI)
est fourni dans [`native/README_FR.md`](native/README_FR.md). Il ne contient
volontairement pas de faux `steam_api64.dll` : la logique testée est le package
Python, la DLL n'est que le transport.

---

## 8. Extension

### 8.1 Ajouter un entitlement

```python
from steam_emu.model import EntitlementConfig, EntitlementType, EntitlementItemType

configs[1234] = EntitlementConfig(
    key=1234,
    name="Nouveau cosmétique",
    entitlement_type=EntitlementType.Item,
    item_type=EntitlementItemType.Cosmetic,
    cosmetic_key=42,
    rarity=2,
)
profile.cosmetics.add_definition(CosmeticDefinition(42, 1234, "Banner", "Banner_42"))
```

### 8.2 Ajouter un palier

```python
from steam_emu.model import ProgressionItemConfig, Reward

bp.paid.reward_items.append(...)  # ou reconstruire via from_configs
```

### 8.3 Ajouter une recette

```python
configs[PREMIUM_BUNDLE].recipes[HARD] = 150
```

### 8.4 Ajouter un générateur

```python
configs[5000] = EntitlementConfig(
    key=5000,
    entitlement_type=EntitlementType.Generator,
    generator_items=[(BANNER_1, 1), (PORTRAIT_1, 1)],
)
```

### 8.5 Ajouter un endpoint

Dans `server.py`, `_route_get` / `_route_post` : ajouter une branche et appeler
le moteur. Aucun framework requis.

---

## 9. Limites assumées

| Limite | Raison |
|---|---|
| pas de DLL compilée | la logique est testée ; le shim natif est un squelette documenté |
| ticket factice | l'émulateur ne signe pas de vrai ticket Valve |
| ids et seuils de démo | ils illustrent la forme, pas la saison retail |
| un seul joueur par serveur | suffisant pour la référence ; multi-profils possible en extension |
| pas de gRPC | l'API HTTP couvre les mêmes données ; les protos retail sont dans `Documentation/` |

Ces limites sont volontaires et n'empêchent pas de reproduire le comportement
documenté.

---

## 10. Tests

```powershell
cd 'E:\Battle Aces (Beta)\work\serveur\steam_emu'
python -m unittest discover -s tests -v
```

Attendu : **31 tests OK**. Couverture :

| Groupe | Tests |
|---|---|
| progression | niveau, seuils, max, previous, interleave |
| récompenses | grant free/paid, premium, claim all |
| inventaire | craft, max 50, recette, doublons, générateur, achat |
| premium | prix, achat de niveaux, solde |
| Steam | ticket, App ID, quota Cloud, watermark, locale |
| serveur | endpoints GET/POST, ownership |

---

## 11. Voir aussi

- [`../../Documentation/steam/README.md`](../../Documentation/steam/README.md)
- [`../../Documentation/warpath/README.md`](../../Documentation/warpath/README.md)
- [`../../Documentation/cosmetiques/README.md`](../../Documentation/cosmetiques/README.md)
- [`../../../relay/docs/ARCHITECTURE_FR.md`](../../../relay/docs/ARCHITECTURE_FR.md) - relais (montage de test)
- [`../../Documentation/reseau_et_steam/06_steam_et_relais.md`](../../Documentation/reseau_et_steam/06_steam_et_relais.md)
