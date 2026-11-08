# 16 — Pont d'inventaire Steam (spécification prouvée)

**Rôle** : spécifier **exactement** ce qu'un proxy `steam_api64.dll` doit
répondre pour que `SteamInventory.IsOwned` soit vrai et que les cosmétiques /
unités / monnaies se débloquent. **État : spécification complète et
vérifiée ; implémentation native non réalisée** (voir §6).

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
> - `Cosmetic_Army_002_Corona` (2026 : `39`) → bundle `400d3940…`, `uint32 == 39`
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
| `type` | `EntitlementItemType` / `EntitlementType` (`item`, `bundle`, `generator`, …) |
| `rarity` | `RarityType` (0..3) |
| `tags` | marqueurs (dont le type d'échange) |
| `price_category` | `SteamPrice` (prix Steam) |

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
| **implémentation native** | **NON RÉALISÉE** |
| **valeurs exactes de `type`/`tags`** | **non extraites** (itemdefs retail absents) |

**Où intervenir** : `E:\Battle Aces (Beta)\relay\shim\src\proxy.c`
(ajouter les 12 overrides + un fichier `steam_inventory.txt`), puis
`relay\shim\build.ps1` (VS 2022/2026 requis) et `install.ps1`.

**Contournement disponible immédiatement** : `frida_hooks.js` (`BA_UNLOCK=1`)
force `SteamInventory.IsOwned` → `1` et permet de **tester** tout le flux
cosmétiques sans le pont natif.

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

## 8. Échec mesuré du pont « flat exports » (2026-11-08)

**Ce qui a été implémenté puis retiré** : 17 overrides
`SteamAPI_ISteamInventory_*` dans `relay/shim/src/proxy.c` (build OK,
1 065 exports identiques, probe OK). Le fichier `steam_inventory.txt`
(74 itemdefs + 74 items) est bien chargé par le proxy :

```text
[info] inventory loaded: 74 item(s), 74 itemdef(s) (...\steam_inventory.txt)
[debug] inventory GetAllItems -> handle 2 (74 item(s))
```

**Mais le client reste bloqué** après le login
(`[Front] FinalizeLoginResponse delayed due to not meeting criteria`, CPU qui
grimpe) : `FinalizeLoginResponse` attend la première mise à jour
d'inventaire, et celle-ci ne se termine jamais.

### 8.1 Mesure : les exports plats **sont** bien appelés

Deuxième essai, instrumenté (`log_level = debug`, compteurs) :

```text
[info] inventory loaded: 74 item(s), 74 itemdef(s)
[info] inventory GetAllItems -> handle 2 (74 item(s))
[info] inventory GetResultStatus(2) -> 1        (k_EResultOK)
   ... puis plus aucun appel d'inventaire ...
```

`ISteamInventory._GetResultStatus` (`0x180A18D30`) est un **thunk** qui `jmp`
vers le pointeur résolu de l'export plat `SteamAPI_ISteamInventory_GetResultStatus`
(pas un appel de vtable). Notre override **est** donc appelé et renvoie `OK`.

> Correction de l'hypothèse précédente : la vtable n'est **pas** en cause.

### 8.2 Cause réelle (mesurée) : la chaîne asynchrone s'arrête

`InventoryResult.GetAsync` (`0x180A98DF0`) sort de sa boucle quand
`status == 1` (`k_EResultOK`) ou `0x1B` ; c'est le cas. Après cela, le client
**n'appelle plus** `GetResultItems`, `GetResultTimestamp`, `CheckResultSteamID`
ni `GetItemDefinitionProperty`. Donc le `Task<InventoryResult?>` n'est jamais
consommé par `PostInventoryTaskAsync` :

- `UpdateInventoryFromSteamInternal` a posé `OutstandingRequest != 0` ;
- `FinalizeLoginResponse` attend la fin de cette requête ;
- la continuation async ne s'exécute pas (thread principal occupé à
  boucler) ;

⇒ **interblocage** : login en attente ↔ mise à jour d'inventaire en attente.

Sans l'override, Valve renvoie `false` à `GetAllItems` : aucune requête n'est
posée, le critère n'existe pas et le login aboutit (c'était l'état
d'origine).

### 8.3 Correctif à instruire (pas à deviner)

Avant de coder quoi que ce soit, instrumenter le client pour identifier le
critère bloquant :

1. hooks Frida sur `SteamInventory.OnSteamInventoryUpdated` (`0x183E80F10`),
   `UpdateInventoryFromSteamInternal` (`0x183E86190`) et
   `SteamInventory.GetOutStandingRequestInFlight` (`0x183E7F870`) ;
2. hooks sur `FinalizeLoginResponse` pour lire la condition testée ;
3. si la boucle vient du `Task.Delay(10)` non rejoué, la parade est de rendre
   `GetAllItems` **synchrone** : renvoyer `false` (comme Valve) et alimenter
   `InventoryCache` par un autre chemin n'existe pas ; il faudra alors un hook
   Frida qui appelle directement `OnSteamInventoryUpdated` avec un
   `InventoryResult` construit — c'est le même travail que `BA_UNLOCK=1`.

**État** : le pont d'inventaire par exports plats est **mesuré comme
inopérant** sur ce build ; il est retiré et le proxy d'origine est réinstallé.

### 8.3 État après retrait

Le proxy précédent (amis seulement, hash `BC255288…`) a été réinstallé ;
le client atteint de nouveau `[Front] FinalizeLoginResponse Login successful!`.
Les sources patchées sont conservées dans
`relay/shim/src/proxy.c.bak_20261108_232844` (patché) à côté de
`proxy.c` restauré ; le patch est reproductible avec
`serveur/analysis/_shim_inventory_patch.py`.
