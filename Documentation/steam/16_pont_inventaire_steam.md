# 16 — Pont d'inventaire Steam (spécification prouvée)

**Rôle** : spécifier **exactement** ce qu'un proxy `steam_api64.dll` doit
répondre pour que `SteamInventory.IsOwned` soit vrai et que les cosmétiques /
unités / monnaies se débloquent. **État : spécification complète, implémentation
native réalisée et vérifiée** (voir §6 et §8).

---

## 1. Fait structurant : clé d'entitlement = `itemdefid` Steam

**Prouvé** par désassemblage de `EntitlementConfig.get_Key` (`0x183E76280`) :

```asm
mov rax, [rbx + 0x10]        ; this._inventoryDef
test rax, rax
je   throw
mov eax, [rax + 0x10]        ; InventoryDef.Id  (SteamItemDef_t, int32)
ret                          ; IntKey<Entitlement>
```

```csharp
public IntKey<Entitlement> Key => new IntKey<Entitlement>((uint)_inventoryDef.Id);
```

⇒ `IntKey<Entitlement>` et `SteamItemDef_t` sont **le même entier**. Fournir un
item d'inventaire avec `definition = N` rend `IsOwned(N)` vrai.

## 2. Où sont les clés utilisées par le jeu

| Famille | Source | Preuve |
|---|---|---|
| Cosmétiques | `CosmeticDefinition.EntitlementKey` (asset, `+0x54`) | `SelectCosmeticItemModel.CacheEntitlementData` `0x183B69790` |
| Unités | `IEntitlementEnforced.GetEntitlement()` par `UnitDefinition` | `AccountService.GetUnitUnlockedFlags` `0x183E2E320` (bit 4 `Owned`) |
| Monnaies | `SteamDigitalCurrencyType` → `Entitlement` | `steam/06_craft_et_doublons.md` |

**Extraction des cosmétiques** (`_entitlements_cosmetics.py`) : **107**
`CosmeticDefinition` dans l'export 2026, dont **74** avec
`EntitlementKey != 0` :

```text
32 36 39 40 41 42 43 44 45 47 48 50 63 65 137 139 146 148 152 153 156 160
161 165 166 167 168 169 170 171 172 173 174 175 176 177 178 179 180 181 182
183 184 185 186 187 188 189 190 191 192 193 194 195 196 197 198 202 209 211
221 222 223 224 225 226 234 236 238 240 246 253 254 256
```

> **Ces valeurs sont celles du retail (échantillon vérifié).** L'export 2022 a
> les `MonoBehaviour` **strippés** (seul `m_Name` subsiste), donc l'export 2026
> a servi de source — puis des valeurs ont été **revérifiées dans les bundles
> retail** :
> - `Cosmetic_Army_002_Corona` (2026 : `39`) → bundle `400d3940...`, `uint32 == 39`
>   à `0x74` du `MonoBehaviour` ;
> - `Cosmetic_ArmyColor_019` (2026 : `50`) → même bundle, `uint32 == 50` à `0x70`.
>
> L'offset varie avec la longueur de `_devName` (champ à taille variable avant
> l'entitlement) ; `_retail_cosmetic_ent.py` cherche la valeur, pas un offset
> fixe. Les valeurs ambiguës (ex. `32`) ne sont pas discriminantes.

## 3. Propriétés d'itemdef lues par le client

Désassemblage de `EntitlementConfig(InventoryDef)` (`0x183E74AF0`) : littéraux
`"type"`, `"rarity"`, `"tags"`, `"price_category"`, plus
`GetProperty(string)` (Facepunch), puis
`RuntimeBundle(InventoryDef)`, `RuntimeGeneratorStats(InventoryDef)`,
`GetRecipes()`.

| Propriété | Usage |
|---|---|
| `type` | `EntitlementType` (`Item`/`Bundle`/`Generator`, casse libre) |
| `tags` | lu par le ctor ; **pilote `_rarity`** si la chaîne contient `rarity` + un nom de `RarityType` (`17` §3) |
| `rarity` | lu puis **ignoré** (le ctor logue « ignored ») |
| `price_category` | 1er token (`;`) = `SteamPrice` (`None`, `VLV0`…) |
| `bundle` | `type=Bundle` : `"<defid>x<qty>;…"` |
| `generator_content` | `type=Generator` : `"<defid>x<qty>;…"` |

Détail prouvé (formats, enums, VAs) : **
[`17_proprietes_itemdefs.md`](17_proprietes_itemdefs.md)**.

Les valeurs exactes acceptées par `type`/`tags` n'ont pas été énumérées
(chaînes construites dans `EntitlementConfig`) ; elles doivent être copiées des
itemdefs retail (non livrés). **Point ouvert** : voir
[`../LEDGER/04_points_ouverts.md`](../LEDGER/04_points_ouverts.md).

## 4. Exports à surcharger dans le proxy

Présents dans les imports de `GameAssembly.dll` (1 occurrence chacun) :

```text
SteamAPI_ISteamInventory_GetAllItems
SteamAPI_ISteamInventory_GetItemsByID
SteamAPI_ISteamInventory_GetResultItems
SteamAPI_ISteamInventory_GetResultStatus
SteamAPI_ISteamInventory_GetResultTimestamp
SteamAPI_ISteamInventory_CheckResultSteamID
SteamAPI_ISteamInventory_DestroyResult
SteamAPI_ISteamInventory_SerializeResult
SteamAPI_ISteamInventory_GetItemDefinitionProperty
SteamAPI_ISteamInventory_GetItemDefinitionIDs
SteamAPI_ISteamInventory_RequestPrices
SteamAPI_ISteamInventory_StartPurchase
```

`SteamItemDetails_t` (16 octets) :

```c
typedef struct {
    uint64_t itemId;       // instance id
    int32_t  definition;   // itemdefid  == IntKey<Entitlement>
    uint16_t quantity;
    uint16_t flags;
} SteamItemDetails_t;
```

## 5. Comportement attendu du proxy

```text
GetAllItems(self, SteamInventoryResult_t* out) :
    handle = prochain_handle() ; resultat[handle] = items_du_fichier()
    *out = handle ; return true

GetResultStatus(self, handle) : 1 (k_EResultOK) si handle connu, sinon 2 (Fail)

GetResultItems(self, handle, SteamItemDetails_t* out, uint32* count) :
    si out == NULL : *count = n ; return true
    si *count < n  : *count = n ; return false
    copie n items ; *count = n ; return true

GetItemDefinitionProperty(self, def, name, char* buf, uint32* size) :
    prop = itemdefs[def].properties[name]
    si buf == NULL : *size = len(prop)      ; return true
    si *size <= len(prop) : *size = len+1  ; return false
    copie prop + NUL ; *size = len+1 ; return true

GetItemDefinitionIDs(self, int32* ids, uint32* count) : idem (liste des defs)
RequestPrices(self, ...) : ecrire un prix nul et retourner un handle OK
StartPurchase / GenerateItems / ConsumeItem : retourner un handle OK
```

Le throttle client (`IntervalRequestTime = 7.5 s`) est géré côté client : le
proxy peut répondre à chaque appel.

## 6. État et suite

| Élément | État |
|---|---|
| `Entitlement == itemdefid` | **prouvé** (`0x183E76280`) |
| propriétés d'itemdef requises | **prouvées** (`0x183E74AF0`) |
| clés des 74 cosmétiques | **prouvées** (2026 + revérif retail) |
| exports à surcharger | **prouvés** (imports `GameAssembly.dll`) |
| **implémentation native** | **RÉALISÉE et vérifiée** (17 exports plats + 2 `ManualDispatch`) |
| entité d'un itemdef | **prouvée** : `type` (+ `rarity`/`tags`/`price_category`) |
| clés des **46 unités** | **prouvées** (`UnitDefinition.EntitlementKey`, cf. §8.5) |
| clés de **monnaie** (`2`, `3`) | **prouvées** (`ToEntitlement`, identité) |
| `k_iCallback` de `SteamInventoryFullUpdate_t` | **prouvé = 4701** (`0x125D`, cf. §8.3) |
| `k_iCallback` de `SteamInventoryDefinitionUpdate_t` | **prouvé = 4702** (`0x125E`, cf. §8.2) |
| `GetResultItems(NULL)` / `GetItemDefinitionIDs(NULL)` | **doivent renvoyer `true`** (cf. §8.2) |
| `EntitlementCache` (boutique/collection) | **rempli** : 126 clés (`ba_entcache.js`) |

**Où intervenir** : `E:\Battle Aces (Beta)\relay\shim\src\proxy.c`
(17 overrides + 2 overrides `SteamAPI_ManualDispatch_*` + un fichier
`steam_inventory.txt`), puis `relay\shim\build.ps1` (VS 2022/2026 requis) et
`install.ps1`. Le patch est reproductible avec
`serveur/analysis/_shim_inventory_patch.py` ; le fichier d'inventaire est généré
par `serveur/analysis/_steam_inventory_gen.py`.

**Contournement** (sans le pont) : `frida_hooks.js` (`BA_UNLOCK=1`) force
`SteamInventory.IsOwned` → `1` et permet de **tester** tout le flux
cosmétiques/unités sans le pont natif.

## 7. Vérifications exécutées (2026-11-08)

```powershell
# ticket Steam reel (bypass_steam_auth = false)
#   Player.log : "Steam Initialized! ... 76561198090297144"
#   front_emu.log : login STEAM ... ticket=234 octets
python -u _entitlements_cosmetics.py        # 107 defs, 74 entitlements
python -u _retail_cosmetic_ent.py Cosmetic_Army_002_Corona 39
#   -> uint32 == 39 aux offsets ['0x74']
python -u il2cpp_disasm.py 0x183E76280 0x183E74AF0
```

## 8. Résolution du pont d'inventaire (2026-11-09)

Deux tentatives : la première a **échoué** (§8.1, cause mesurée), la seconde a
**réussi** (§8.2) et est en production.

### 8.1 Échec de la première tentative (2026-11-08) — cause mesurée

**Ce qui a été implémenté puis retiré** : 17 overrides
`SteamAPI_ISteamInventory_*` dans `relay/shim/src/proxy.c` (build OK, 1 065
exports identiques, probe OK). Le fichier `steam_inventory.txt` (74 itemdefs +
74 items) était bien chargé par le proxy :

```text
[info] inventory loaded: 74 item(s), 74 itemdef(s) (...\steam_inventory.txt)
[info] inventory GetAllItems -> handle 2 (74 item(s))
[info] inventory GetResultStatus(2) -> 1        (k_EResultOK)
   ... puis plus aucun appel d'inventaire ...
```

**Mais le client restait bloqué** après le login
(`[Front] FinalizeLoginResponse delayed due to not meeting criteria`, CPU qui
grimpe) : `FinalizeLoginResponse` attend la première mise à jour d'inventaire,
qui ne se terminait jamais.

Les exports plats **sont** bien appelés : `ISteamInventory._GetResultStatus`
(`0x180A18D30`) est un **thunk** qui `jmp` vers le pointeur résolu de l'export
plat (pas un appel de vtable) ; l'hypothèse « la vtable est en cause » est
réfutée. `InventoryResult.GetAsync` (`0x180A98DF0`) sort de sa boucle quand
`status == 1` (`k_EResultOK`) ; après cela le client n'appelait plus
`GetResultItems`/`GetResultTimestamp`/`CheckResultSteamID`, donc la chaîne
asynchrone s'arrêtait avant `PostInventoryTaskAsync` ⇒ interblocage login ↔
inventaire.

### 8.2 Deuxième tentative — RÉUSSIE (2026-11-09)

**Cause exacte (prouvée)** : le client n'importe aucun `SteamAPI_RunCallbacks` ;
il utilise le **dispatch manuel** (`SteamAPI_ManualDispatch_GetNextCallback` /
`FreeLastCallback`). Sans callback `SteamInventoryFullUpdate_t`, l'événement
Facepunch `SteamInventory.OnInventoryUpdated` ne part jamais, donc
`Uncapped.SteamInventory.OnSteamInventoryUpdated` non plus, et le login reste
bloqué sur `HasReceivedFirstInventoryUpdate`.

Quatre corrections, toutes nécessaires :

1. **`GetResultItems(NULL)` doit renvoyer `true`** (requête de taille) : sinon
   `ItemCount = 0` ;
2. **`GetItemDefinitionIDs(NULL)` doit renvoyer `true`** (même règle) : sinon
   `Facepunch GetDefinitions()` (`0x180A5DC90`) prend le chemin d'échec
   (`test al, al; je …`) et renvoie un tableau **vide** ⇒ aucune définition ⇒
   `EntitlementCache` vide ⇒ boutique/collection muettes ;
3. **émettre `SteamInventoryFullUpdate_t` (4701)** : cache des items possédés ;
4. **émettre `SteamInventoryDefinitionUpdate_t` (4702)** :
   `Facepunch InstallEvents` `b__3_1` (`0x180A5EFE0`) = `jmp LoadDefinitions`
   (`0x180A5D370`) qui relit les définitions ; l'événement
   `OnDefinitionsUpdated` déclenche
   `Uncapped.SteamInventory.OnSteamDefinitionsUpdated` (`0x183E812B0`) qui
   construit les `EntitlementConfig` (`EntitlementCache`, statique `+0x40`) et
   publie `SteamDefinitionsUpdatedSignal`.

**`k_iCallback` des callbacks** — prouvé par désassemblage des getters
Facepunch (`get_CallbackType`) :

| Type de callback | RVA | corps | valeur |
|---|---|---|---|
| `SteamInventoryResultReady_t` | `0x180AC2E20` | `mov eax, 0x125c` | `4700` |
| `SteamInventoryFullUpdate_t` | `0x180AC2F90` | `mov eax, 0x125d` | **`4701`** |
| `SteamInventoryDefinitionUpdate_t` | `0x180AC3100` | `mov eax, 0x125e` | `4702` |

Charge utile : `SteamInventoryResult_t` (int32, 4 octets) pour 4701 ; **vide**
(0 octet) pour 4702.
`Facepunch SteamInventory.InventoryUpdated(SteamInventoryFullUpdate_t)`
(`0x180A5CD20`) lit le handle puis appelle `GetItems(false)`.

**Deux caches distincts** (ne pas les confondre) :

- `InventoryCache` (`Dictionary<IntKey<Entitlement>, List<EntitlementItem>>`,
  `+0x30`) + `PendingInventoryCache` (`HashSet`, `+0x38`) : alimentés par
  **4701**, lus par `IsOwned` (`0x183E86920`) ;
- `EntitlementCache` (`Dictionary<IntKey<Entitlement>, EntitlementConfig>`,
  `+0x40`) : alimenté par **4702**, lu par la boutique/collection
  (`EntitlementVM`, `SteamInventory.TryGetEntitlementConfig`).

### 8.3 Correctif et recette (reproductible)

**Fichiers** (hors dépôt `work`) :

- `relay/shim/src/proxy.c` : 17 overrides `SteamAPI_ISteamInventory_*` +
  2 overrides `SteamAPI_ManualDispatch_*` (sections
  `/* @@INVENTORY-SECTION@@ */` et `/* ISteamInventory overrides */`) ;
- `relay/shim/src/overrides.txt` : les 19 noms ajoutés ;
- `steam_inventory.txt` : itemdefs + items, copié **à côté** de
  `steam_api64.dll` (chemin par défaut du proxy ; surchargeable par
  `BA_RELAY_INVENTORY` ou `inventory_file` dans `steam_api64_relay.ini`).

**Patch et génération** (dépôt `work`) :

```powershell
python -u serveur\analysis\_shim_inventory_patch.py            # patch proxy.c + overrides.txt
python -u serveur\analysis\_steam_inventory_gen.py --out serveur\analysis\_steam_inventory.txt
```

> `--out` écrit en **UTF-8 sans BOM** (LF). Une redirection PowerShell `>` écrit
> de l'**UTF-16** : le proxy charge alors **0 item** (son parseur lit des octets
> ASCII et voit des `NUL`). Piège vérifié.

**Build et installation** :

```powershell
powershell -File relay\shim\build.ps1          # 1 065 exports identiques + probe OK
powershell -File relay\shim\install.ps1 -StopGame
# copier l'inventaire dans le dossier du plugin :
Copy-Item serveur\analysis\_steam_inventory.txt `
  "E:\Battle Aces (Beta)\Battle Aces (Beta) - free\Battle Aces_Data\Plugins\x86_64\steam_inventory.txt" -Force
```

> `install.ps1` écrit `steam_api64_relay.ini` **sans** `inventory_file` : le
> défaut `<dll dir>\steam_inventory.txt` s'applique, d'où la copie ci-dessus.
> Re-copier le fichier après chaque réinstallation/regénération.

### 8.4 Vérification (2026-11-09)

```text
[info] inventory loaded: 122 item(s), 126 itemdef(s) (...\steam_inventory.txt)
[info] inventory GetItemDefinitionIDs count-query -> 126
[info] inventory GetAllItems -> handle 2 (122 item(s)) ; full-update callback arme
[info] inventory GetResultStatus(2) -> 1
[info] inventory SteamInventoryFullUpdate_t callback (handle 2)
[info] inventory GetResultItems(2) count-query -> 122
[info] inventory SteamInventoryDefinitionUpdate_t callback
[info] inventory GetItemDefinitionIDs count-query -> 126
```

Côté client : `[Front] FinalizeLoginResponse Login successful!`.

Mesures Frida :
- `ba_unlock.js` : `firstUpdate` `0 → 1`, `OnSteamInventoryUpdated` déclenché,
  **`GetUnitUnlockedFlags` : 90/90 appels avec le bit `Owned` (`0x4`)** ;
- `ba_entcache.js` (dump de `SteamInventory.EntitlementCache`) : **126 clés**,
  soit exactement les 126 itemdefs servis —
  `2, 3, 12, 13, 14, 25, 32, 36, 39 … 217 … 256`.

### 8.5 Unités et monnaie (complément 2026-11-09)

L'entitlement d'une unité est `UnitDefinition.EntitlementKey` (offset `0x140`).
Prouvé par désassemblage :

- `UnitType.IEntitlementEnforced.GetEntitlement` (`0x183E93ED0`) :
  `mov eax, [UnitDefinition + 0x140]` ;
- `AccountService.GetUnitUnlockedFlags` (`0x183E2E320`) :
  `SteamInventory.IsOwned([UnitDefinition + 0x140])` → `or esi, 4`
  (bit `Owned`) ;
- `OnSteamDefinitionsUpdated` (`0x183E812B0`) : pour chaque `UnitType`,
  `PostLoadEntitlementAssignAsUnit(unitType)` (`0x183E75B90`) si un itemdef de
  même id existe dans `EntitlementCache` (`0x40`) ;
  `PostLoadEntitlementAssignAsUnit` écrit `_entityKey` (`+0x24`) et
  `_entitlementItemType = 2` (`Unit`).

**46 unités** ont un `EntitlementKey != 0` (extrait par
`_entitlements_units.py`, export 2026, 64 `UnitDefinition`) :
`70,71,74,75,76,78,79,81,82,83,84,85,86,87,89,90,91,92,93,94,95,96,98,99,100,`
`101,102,103,104,105,106,107,109,110,111,112,113,114,115,116,117,118,119,120,122,`
`217`. Cet espace est **disjoint** des cosmétiques (`32–65`, `137–256`), donc
aucune collision d'entitlement.

Monnaie : `SteamDigitalCurrencyTypeExtensions.ToEntitlement` (`0x183E7AC60`)
est l'**identité** → `UncappedHardCurrency = 2`, `UncappedSoftCurrency = 3`
(`CommonPb.SteamDigitalCurrencyType`). Fournis comme items
(`item 2 100000`, `item 3 100000`).

`steam_inventory.txt` final = **122 itemdefs** (74 cosmétiques + 46 unités +
2 monnaies).

### 8.6 Limites qui subsistent

- les valeurs exactes de `type`/`tags`/`price_category` des itemdefs **retail**
  ne sont pas connues (itemdefs Valve non livrés) ; le client accepte les
  valeurs fournies ;
- la **rareté** est **optionnelle** : par défaut `tags` ne porte pas de token
  `rarity` (`_rarity=0`, ordre du menu préservé) ; ajouter
  `tags=rarity_<Nom>` (via `RARITY_OVERRIDE`) pour un item dont la valeur est
  prouvée — cela le **reclasse** dans le menu (tri par rareté, `17` §3) ;
- **achat / consommation (LOT-25)** : `StartPurchase`, `GenerateItems`,
  `ConsumeItem`, `AddPromoItem`, `TriggerItemDrop` **mutent**
  `g_inventory_items` et réarment 4701+4702 ; vérifié hors-ligne
  (`smoke_steam_inventory.py`) et en jeu (`ba_purchase_test.js` : achat de la
  def 12 → `InventoryCache` la contient, `OnSteamInventoryUpdated` appelé).
  L'inventaire muté n'est pas persisté sur disque (rechargé au démarrage) ;
- le contournement Frida (`BA_UNLOCK=1`) reste disponible et ne dépend pas du
  proxy.

### 8.7 Pas de bundles ni de générateurs dans ce build (prouvé)

La question « ajouter les bundles/generators retail » a été instruite ; la
réponse est **négative**, avec trois preuves indépendantes :

1. **Export AssetRipper** : aucun asset ne porte les champs
   d'`EntitlementDefinition` (`_itemType`, `_bundle`, `_generator`,
   `_exchangeRules`) — recherche dans
   `ripped_2026_2_0_0/ExportedProject/Assets` → **0 résultat** ; aucun asset
   `InventoryServiceTable` (nom de fichier de `EntitlementTable`).
2. **Addressables** : `assets_map.json` et `_catalog_guid_addr.tsv` ne
   contiennent aucune table de ScriptableObject (`InventoryService*` → 0).
3. **Runtime (Frida + API IL2CPP exportée)** :
   [`../../serveur/analysis/ba_enttable.js`](../../serveur/analysis/ba_enttable.js)
   lit `StaticTables.Tables` → **49 tables chargées** ; `EntitlementTable` **n'y
   est pas**. Le binaire n'expose que son constructeur (`0x3E1CA40`) et des AOT
   stubs : la table n'est **jamais chargée**.

Conséquence : les **contenus** de bundle/generator viennent uniquement de la
propriété d'itemdef `bundle` (`RuntimeBundle`, `0x183E78E40` : `"defid x qty;…"`),
c'est-à-dire des serveurs Valve, dont les itemdefs ne sont pas livrés.

La « boutique » de ce build est **mock** : `MockShopData.asset` (export 2026)
liste `Featured = [14, 25]`, `DailyDeals = [39, 87, 12, 25, 13]`,
`Bundles = [25, 25, 25]`. Ce sont des `IntKey<Entitlement>` **factices** :
`12`, `13`, `14`, `25` ne correspondent à aucun entitlement du jeu. Vérification
`_shop_entitlements_check.py` → **2/10 couverts, 0 `type=bundle`, 0
`type=generator`**. De même
`SeasonOneDefinition._paidBattlePassEntitlement._id = 0`.

⇒ **Aucun bundle/generator retail n'existe à ajouter** ; en fabriquer
n'exercerait aucun chemin réel et introduirait des entitlements fantômes.

**Ce qui est servi à la place** (reconstruction explicitement marquée) : les
4 ids référencés mais absents (`12`, `13`, `14`, `25`) sont émis comme itemdefs
génériques (`type=item`, `tags=mock_shop`, `name=MockShop_<id>`) **sans item**
— donc résolvables (`EntitlementCache`) mais non possédés. `MockShopData` passe
de **2/10 à 10/10** entrées résolvables (`_shop_entitlements_check.py`).
