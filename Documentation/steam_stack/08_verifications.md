# 08 — Vérifications

**Rôle** : commandes exécutables et sorties attendues. Toute régression doit
être détectée ici.

## 1. Inventaire généré

```powershell
cd 'E:\Battle Aces (Beta)\work\serveur\analysis'
python -u _steam_inventory_gen.py --out _steam_inventory.txt
(Select-String -Path _steam_inventory.txt -Pattern '^def ').Count
```

Attendu : `126`. Et la première ligne de `def` contient `type=Item` et
`tags=…` (pas de `rarity=`).

## 2. Couverture de la boutique mock

```powershell
python -u _shop_entitlements_check.py
```

Attendu : `10/10 entrees resolvables` ; `type=bundle : 0` ; `type=generator : 0`.

## 3. Build du proxy

```powershell
cd 'E:\Battle Aces (Beta)\relay\shim'
powershell -File build.ps1
```

Attendu :
```text
1065 exports: 1018 forwarded, 46 overridden, 1 data
exports: 1065 (identical to the original)
PROBE OK
```

## 4. Journal du proxy (après lancement)

```powershell
Get-Content "$env:LOCALAPPDATA\BattleAcesRelay\steam_api64_relay.log" -Tail 30
```

Attendu :
```text
inventory loaded: 122 item(s), 126 itemdef(s)
inventory GetItemDefinitionIDs count-query -> 126
inventory GetAllItems -> handle N (122 item(s)) ; full-update callback arme
inventory GetResultStatus(N) -> 1
inventory SteamInventoryFullUpdate_t callback (handle N)
inventory GetResultItems(N) count-query -> 122
inventory SteamInventoryDefinitionUpdate_t callback
inventory tags(def=47) = [Common;army_color]
```

## 5. Login

```powershell
Select-String -Path "$env:TEMP\ba_retail.log" -Pattern 'Login successful|FinalizeLoginResponse'
```

Attendu : `[Front] FinalizeLoginResponse Login successful!`.

## 6. Unités débloquées

```powershell
cd 'E:\Battle Aces (Beta)\work'
node serveur\analysis\frida_run.mjs serveur\analysis\ba_unlock.js frontemu\frida_unlock.log
```

Attendu : `SUM ... unitOwned == unitCalls`, `firstUpdate: 1`.

## 7. Définitions résolues

```powershell
node serveur\analysis\frida_run.mjs serveur\analysis\ba_entcache.js frontemu\frida_entcache.log
```

Attendu : `SUM count=126`, ids = `2,3,12,13,14,25,32,…,256`.

## 8. Champs d'`EntitlementConfig`

```powershell
node serveur\analysis\frida_run.mjs serveur\analysis\ba_entcfg_fields.js frontemu\frida_entcfg.log
```

Attendu : 126 `CFG` ; `itemType` 1 (cosmétique) / 2 (unité) / 4 (autre) ;
`type = 0` (Item) ; `rarity = 0` (limite mesurée, cf. `steam/17` §3).

## 9. Résolution d'un GUID

```powershell
python -u _catalog_parse.py 1983287fdd762f344b802cfae44cbeed
```

Attendu : `Assets/RGame/Content/Units/Combat Units/Hunter/Hunter_Prefab.prefab`.

## 10. Liens et fences de la documentation

```powershell
cd 'E:\Battle Aces (Beta)\work\serveur\analysis'
python -u _check_ui_links.py --root 'E:\Battle Aces (Beta)\work\Documentation'
```

Attendu : `broken 0`. Fences : `odd_fences 0`.

## 11. Tableau récapitulatif

| Mesure | Attendu |
|---|---|
| itemdefs servis | 126 |
| items possédés | 122 |
| `EntitlementCache` | 126 clés |
| unités `Owned` | 90/90 appels |
| `steam_api64.dll` exports | 1 065 identiques |
| `GetItemDefinitionIDs` | 126 |
| login | `Login successful!` |

Voir [`06_recettes.md`](06_recettes.md) pour reproduire.