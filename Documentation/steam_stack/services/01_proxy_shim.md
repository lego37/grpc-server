# 01 — Proxy `steam_api64.dll` (relay/shim)

## Rôle

Remplacer la `steam_api64.dll` de Valve par un proxy qui sert un **inventaire
local** et **dispatche les callbacks** attendus par le client, tout en
réexportant les 1 065 exports d'origine.

## Cartographie

| Élément | Emplacement |
|---|---|
| source | `E:\Battle Aces (Beta)\relay\shim\src\proxy.c` |
| overrides | `relay\shim\src\overrides.txt` |
| build | `relay\shim\build.ps1` → `build\steam_api64.dll` |
| install | `relay\shim\install.ps1` |
| original | `BattleAces_Data\Plugins\x86_64\steam_api64_o.dll` (signé Valve) |

Blocs internes :

| Bloc | Contenu |
|---|---|
| config | `load_config` (env > INI > défaut) ; `g_inventory_path` |
| inventaire | `inventory_load`, `inv_parse_line`, `inv_find_def/prop` |
| résultats | `inventory_new_handle`, `inventory_handle_valid` |
| overrides | 20 `SteamAPI_ISteamInventory_*` |
| mutation | `inventory_grant_def_locked` (grant + expansion des bundles), `inventory_consume_instance_locked` |
| achats | `StartPurchase`, `ExchangeItems` (monnaie du jeu), `GenerateItems`, promo/drop |
| callbacks | `SteamAPI_ManualDispatch_GetNextCallback/FreeLastCallback` |

## Flux

```text
DllMain(PROCESS_ATTACH)
  -> load_config() : friends, log, inventory_file
SteamAPI_Init -> true
GetAllItems -> handle + arme g_pending_full_update
GetResultStatus -> 1
GetResultItems -> items (count query -> true)
GetItemDefinitionIDs -> defs (count query -> true)
GetItemDefinitionProperty -> propriétés
GetNextCallback -> 4701 (4 o) puis 4702 (0 o)
```

## Dépendances

- `steam_api64_o.dll` pour les exports non surchargés (`ORIGINAL(...)`).
- `steam_inventory.txt` pour le catalogue.
- Aucune dépendance à Unity.

## Points d'entrée

- Ajouter un export : `overrides.txt` + implémentation dans `proxy.c`.
- Changer les callbacks : `SteamAPI_ManualDispatch_GetNextCallback`.
- Changer le catalogue : `steam_inventory.txt`.

## Contraintes

- 1 065 exports identiques (vérifié par `verify_proxy.py`).
- `SteamItemDetails_t` = 16 o ; `SteamCallbackMsg_t` = 24 o.
- Valeurs de propriétés ≤ 192 o ; ≤ 12 propriétés/def ; 1024 items/defs.
- Le fichier doit être UTF-8 sans BOM.

## Exemples techniques

```c
/* callbacks : 4701 puis 4702 */
if (g_synth_stage == 1 || g_synth_stage == 2) {
    int32_t id = (g_synth_stage == 1) ? 4701 : 4702;
    int32_t size = (g_synth_stage == 1) ? 4 : 0;
    *(int32_t*)(bytes + 4) = id;
    *(int32_t*)(bytes + 16) = size;
    g_synth_stage = (g_synth_stage == 1) ? 2 : 0;
    return true;
}
```

```c
/* requête de taille : TOUJOURS true */
if (definitions == NULL) { *count = required; return true; }
if (*count < required) { *count = required; return false; }
```

## Recette

`06_recettes.md` §2 (`_shim_inventory_patch.py`, `build.ps1`, `install.ps1`).

## Limites

- Inventaire muté **en mémoire** (achat/craft) : un redémarrage recharge
  `steam_inventory.txt` (les achats ne sont pas persistés).
- `SerializeResult` non implémenté ; handles limités à 256.
- `TransferItemQuantity` avec `destination = k_ItemInstanceIDInvalid`
  (découpage de pile) est **ignoré** : le proxy ne conserve qu'une instance par
  définition et `UpdateInventoryCache` indexe par entitlement (deux instances de
  monnaie s'écraseraient). Mesure : le client le demande une fois par monnaie au
  login (`qty=32767`), sans erreur ; les cosmétiques/unités sont uniques.
- Prix numériques Steam (`GetItemsWithPrices`, `GetItemPrice`) non servis : le
  client lit `price_category` (`SteamPrice`), pas le prix valence.