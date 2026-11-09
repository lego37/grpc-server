# 06 — Recettes

**Rôle** : commandes exactes, dans l'ordre, pour reproduire ou étendre.

## 1. Générer l'inventaire

```powershell
cd 'E:\Battle Aces (Beta)\work\serveur\analysis'
python -u _steam_inventory_gen.py --out _steam_inventory.txt
(Select-String -Path _steam_inventory.txt -Pattern '^def ').Count   # 126
```

> `--out` écrit en UTF-8 **sans BOM**. Ne jamais utiliser `>` (UTF-16).

Contenu : 74 cosmétiques + 46 unités + 2 monnaies + 4 ids de boutique mock.

## 2. Patcher, compiler, installer le proxy

```powershell
cd 'E:\Battle Aces (Beta)\work\serveur\analysis'
python -u _shim_inventory_patch.py          # proxy.c + overrides.txt

cd 'E:\Battle Aces (Beta)\relay\shim'
powershell -File build.ps1                  # 1 065 exports + probe OK
powershell -File install.ps1 -StopGame
```

Puis copier l'inventaire **à côté de la DLL** :

```powershell
$plug = 'E:\Battle Aces (Beta)\Battle Aces (Beta) - free\Battle Aces_Data\Plugins\x86_64'
Copy-Item 'E:\Battle Aces (Beta)\work\serveur\analysis\_steam_inventory.txt' `
          (Join-Path $plug 'steam_inventory.txt') -Force
```

## 3. Lancer et vérifier

```powershell
cd 'E:\Battle Aces (Beta)\work\serveur\frontemu'
powershell -File lancer_battle_aces.ps1 -Force

Get-Content "$env:LOCALAPPDATA\BattleAcesRelay\steam_api64_relay.log" -Tail 20
Select-String -Path "$env:TEMP\ba_retail.log" -Pattern 'Login successful'
```

Attendu : `inventory loaded: … 126 itemdef(s)`, `GetItemDefinitionIDs -> 126`,
`Login successful!`.

## 4. Mesurer le déblocage

```powershell
cd 'E:\Battle Aces (Beta)\work'
node serveur\analysis\frida_run.mjs serveur\analysis\ba_unlock.js frontemu\frida_unlock.log
node serveur\analysis\frida_run.mjs serveur\analysis\ba_entcache.js frontemu\frida_entcache.log
```

Attendu : `GetUnitUnlockedFlags` `Owned` sur les unités servies ;
`EntitlementCache` = 126 clés.

## 5. Ajouter un item / bundle / générateur / prix

Éditer `steam_inventory.txt` (format complet :
[`steam/17`](../steam/17_proprietes_itemdefs.md)) :

```text
# item possédé
def 9001 type=Item tags=Common;test price_category=None name=Test
item 9001 1

# bundle (contenu)
def 9002 type=Bundle tags=Common;bundle price_category=None name=Pack
bundle=39x1;120x1
item 9002 1

# générateur (contenu)
def 9003 type=Generator tags=Common;chest price_category=None name=Chest
generator_content=39x1;120x1
item 9003 1

# prix : 500 SC (entitlement monnaie 3), ou 100 HC (2)
def 9004 type=Item tags=Common price_category=None name=Priced
exchange=3x500
item 9004 1
```

Recopier le fichier dans le dossier du plugin, relancer, vérifier
`EntitlementCache`.

## 6. Résoudre un GUID Addressables

```powershell
cd 'E:\Battle Aces (Beta)\work\serveur\analysis'
python -u _catalog_parse.py 1983287fdd762f344b802cfae44cbeed
# -> Assets/RGame/Content/Units/Combat Units/Hunter/Hunter_Prefab.prefab
```

## 7. Inspecter un bundle

```powershell
python -u _bundle_prefabs.py "<bundle>" Hunter
python -u _bundle_prefabs.py "<bundle>" Hologram
```

## 8. Réinstaller proprement après une erreur

```powershell
cd 'E:\Battle Aces (Beta)\relay\shim'
powershell -File uninstall.ps1
powershell -File install.ps1 -StopGame
```

Voir [`08_verifications.md`](08_verifications.md) pour les sorties attendues.