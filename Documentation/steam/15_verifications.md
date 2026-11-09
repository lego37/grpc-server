# 15 — Vérifications

**Rôle** : commandes reproductibles pour vérifier chaque affirmation de la
documentation Steam.

---

## 1. Bibliothèque et App ID

```powershell
Get-Item 'E:\Battle Aces (Beta)\default\steam_api64.dll' | Select-Object Length,LastWriteTime
Get-ChildItem 'E:\Battle Aces (Beta)\default' -Filter 'steam_appid.txt'
Select-String -Path 'E:\Battle Aces (Beta)\work\DiffableCs\RGame\Uncapped\RGameConsts.cs' -Pattern 'SteamApplicationId'
```

Attendu :

```text
steam_api64.dll : 298 384 octets
steam_appid.txt : absent (build default)
SteamApplicationId = 2820350
```

---

## 2. Abonnements d'`Init`

```powershell
cd 'E:\Battle Aces (Beta)\work\serveur\analysis'
python -u il2cpp_disasm.py 0x183E7E6F0 | Select-String 'add_|TypeInfo'
```

Attendu : `OnInventoryUpdated`, `OnGetAuthSessionTicketResponse`,
`OnValidateAuthTicketResponse`, `OnMicroTxnAuthorizationResponse`,
`OnGameRichPresenceJoinRequested`, `OnDefinitionsUpdated`, serveurs connectés/
déconnectés, `Dispatch.OnException`.

---

## 3. Boucle

```powershell
python -u il2cpp_disasm.py 0x183E7FCA0
```

Attendu : `RunCallbacks` (pompe).

---

## 4. Inventaire

```powershell
python -u il2cpp_disasm.py 0x183E80F10 0x183E85C60 0x183E86920
```

Attendu : `OnSteamInventoryUpdated`, `UpdateInventoryFromSteam`, `IsOwned`.

```powershell
Select-String -Path 'E:\Battle Aces (Beta)\work\DiffableCs\RGame\Uncapped\SteamInventory.cs' -Pattern 'IntervalRequestTime|MaxInventoryUpdateFailedCount|AutoConsumeIfGeneratorCountAboveThis'
```

Attendu : `7.5`, `3`, `10`.

---

## 5. Générateurs / craft / achat

```powershell
python -u il2cpp_disasm.py 0x183E8A060 0x183E84D10 0x183E85710 0x183E82560
```

Attendu : `RunSteamGenerator`, `CraftItems`, `StartPurchase`,
`OnSteamMicroTxnAuthorizationResponse`.

```powershell
Select-String -Path 'E:\Battle Aces (Beta)\work\DiffableCs\RGame\Uncapped\SteamInventory.cs' -Pattern 'MaxCraftItemsPerCall|GeneratorPerSteamCallMax|GeneratorPerRequestMax'
```

Attendu : `50`, `200`, `10000`.

---

## 6. Remote storage

```powershell
python -u il2cpp_disasm.py 0x183E92110 0x183E92B20 0x183E92560 0x183E92A20
```

Attendu : `InitializeAll`, `EvaluateIsCloudEnabled`, `ValidateQuotaUsages`,
`TryGetQuotaBytes`.

```powershell
Select-String -Path 'E:\Battle Aces (Beta)\work\DiffableCs\RGame\Uncapped\UncappedSteamRemoteStorageSync.cs' -Pattern 'ProductionMaxStorageFileCount|ProductionMaxStorageQuota|BytesErrorBuffer'
```

Attendu : `10`, `1000000`, `500`.

---

## 7. Amis / rich presence

```powershell
python -u il2cpp_disasm.py 0x183E733A0 0x183E8E3D0 0x183E8E5B0
python -u il2cpp_disasm.py 0x183E8E960 0x183E8EE40 0x183E82A30
```

Attendu : `Initialize`, `Init`, `OnSteamConnected`, `EnterMainMenu`,
`SetCurrentGame`, `OnGameRichPresenceJoinRequested`.

```powershell
Select-String -Path 'E:\Battle Aces (Beta)\work\DiffableCs\RGame\Uncapped\SteamRichPresence.cs' -Pattern 'AtMainMenu|Playing1v1|InQueue2v2|PlayingTutorial'
```

Attendu : les statuts.

---

## 8. Locale / identité / watermark

```powershell
python -u il2cpp_disasm.py 0x183B64300 0x183E91100 0x183E91320 0x183E914D0
```

Attendu : `GetStartupLocale`, `ToWatermarkColor`, `ToWatermark`,
`TryReadWatermark`.

```powershell
Select-String -Path 'E:\Battle Aces (Beta)\work\DiffableCs\RGame\Uncapped\SteamUtil.cs' -Pattern 'WatermarkColorTable|To32BitSteamId|To64BitSteamId'
```

Attendu : la palette et les conversions.

---

## 9. Localisation

```powershell
cd 'E:\Battle Aces (Beta)\work\serveur\analysis'
python -u -c "import json;d=json.load(open('_loc_all.json',encoding='utf-8-sig'));print(d['Battlepass']);print(d['PurchaseBPText'])"
```

Attendu : `Warpath` / `Purchase Warpath`.

---

## 10. Liens documentaires

```powershell
cd 'E:\Battle Aces (Beta)\work\serveur\analysis'
python -u _check_ui_links.py --root ../../Documentation/steam ../../Documentation/warpath
```

Attendu : aucun lien cassé.

---

## 11. Tableau récapitulatif

| Vérification | Attendu |
|---|---|
| App ID | `2820350` |
| DLL Valve | 298 384 o |
| `IntervalRequestTime` | 7.5 s |
| `MaxInventoryUpdateFailedCount` | 3 |
| `MaxCraftItemsPerCall` | 50 |
| `GeneratorPerSteamCallMax` | 200 |
| `GeneratorPerRequestMax` | 10000 |
| fichiers Cloud | 10 |
| quota Cloud | 1 000 000 o |
| marge | 500 o |
| statut menu | `AtMainMenu` |
| watermark | 16 couleurs |

---

## 12. Voir aussi

- [00_sources_et_preuves.md](00_sources_et_preuves.md)
- [14_pieges_et_limites.md](14_pieges_et_limites.md)
- [`../warpath/11_verifications.md`](../warpath/11_verifications.md)

---

## 13. Pont d'inventaire natif (2026-11-09)

```powershell
# 1) generer l'inventaire (UTF-8 sans BOM) et verifier
cd 'E:\Battle Aces (Beta)\work\serveur\analysis'
python -u _steam_inventory_gen.py --out _steam_inventory.txt
(Select-String -Path _steam_inventory.txt -Pattern '^def ').Count   # 126
python -u _shop_entitlements_check.py                               # 10/10

# 2) prouver les k_iCallback des callbacks
python -u il2cpp_disasm.py 0x180AC2F90   # FullUpdate -> 0x125d (4701)
python -u il2cpp_disasm.py 0x180AC3100   # DefinitionUpdate -> 0x125e (4702)

# 3) mesurer le deblocage en jeu (Frida)
cd 'E:\Battle Aces (Beta)\work'
node serveur\analysis\frida_run.mjs serveur\analysis\ba_unlock.js frontemu\frida_unlock.log
# attendu : SUM unitOwned == unitCalls, firstUpdate=1
node serveur\analysis\frida_run.mjs serveur\analysis\ba_entcache.js frontemu\frida_entcache.log
# attendu : SUM count=126, ids=[2,3,12,13,14,25,...,256]
```

Attendu (journal du proxy, `%LOCALAPPDATA%\BattleAcesRelay\steam_api64_relay.log`) :

```text
inventory loaded: 122 item(s), 126 itemdef(s)
inventory GetItemDefinitionIDs count-query -> 126
inventory SteamInventoryFullUpdate_t callback (handle 2)
inventory GetResultItems(2) count-query -> 122
inventory SteamInventoryDefinitionUpdate_t callback
```

Côté client : `[Front] FinalizeLoginResponse Login successful!`.