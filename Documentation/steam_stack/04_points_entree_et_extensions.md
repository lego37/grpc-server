# 04 — Points d'entrée et extensions

**Rôle** : dire **où intervenir** pour chaque besoin, et comment étendre sans
casser le pont.

## 1. Table des points d'entrée

| Besoin | Où | Fichier |
|---|---|---|
| Changer l'inventaire servi | `steam_inventory.txt` | généré par `_steam_inventory_gen.py` |
| Ajouter un itemdef | section `def`/`item` | idem |
| Ajouter un bundle | `def … type=Bundle bundle=…` | idem |
| Ajouter un générateur | `def … type=Generator generator_content=…` | idem |
| Donner un prix SC/HC | `exchange=…` | idem |
| Changer les exports surchargés | `overrides.txt` + `proxy.c` | `relay/shim/src/` |
| Changer le comportement des callbacks | `SteamAPI_ManualDispatch_GetNextCallback` | `relay/shim/src/proxy.c` |
| Ajouter une propriété d'itemdef | `GetItemDefinitionProperty` (déjà générique) | `relay/shim/src/proxy.c` |
| Instrumenter le client | agents Frida | `serveur/analysis/ba_*.js` |
| Simuler un achat | `StartPurchase`/`ConsumeItem`/`GenerateItems` | `relay/shim/src/proxy.c` |
| Changer les définitions (rarete, etc.) | patch du client (Frida) | voir §5 |

## 2. Ajouter un itemdef (recette)

1. Éditer le générateur **ou** le `steam_inventory.txt` installé :
   ```text
   def 9001 type=Item tags=Common;test price_category=None name=MonItem
   item 9001 1
   ```
2. Copier **à côté** de `steam_api64.dll`.
3. Relancer le jeu.
4. Vérifier : `inventory loaded: N item(s), M itemdef(s)` et le dump
   `EntitlementCache` (`ba_entcache.js`).

Sans `item`, le def est résolvable mais **non possédé** (achetable).

## 3. Ajouter un bundle

```text
def 9002 type=Bundle tags=Common;bundle price_category=None name=MonBundle
bundle=39x1;120x1
item 9002 1
```

`RuntimeBundle(InventoryDef)` (`0x183E78E40`) lit `bundle` = `defid x qty`
séparés par `;`. Posséder le bundle remplit `FoundInBundleCache` des items
contenus.

## 4. Ajouter un générateur

```text
def 9003 type=Generator tags=Common;chest price_category=None name=MonCoffre
generator_content=39x1;120x1
item 9003 1
```

`RuntimeGeneratorStats` lit `generator_content` et récurse sur les bundles et
générateurs imbriqués.

## 5. Remplir la rareté (limite mesurée)

`EntitlementConfig._rarity` reste **0** dans ce build, même avec
`tags=Common` (mesure : `ba_entcfg_fields.js`). `CosmeticDefinition.
IsRarityInferredFromEntitlement` (`0x183E0EB50`) vaut `EntitlementKey.IsValid()`
donc l'`ExplicitRarity` de l'asset est court-circuité dès qu'un entitlement
existe.

Deux options pour une reconstruction fidèle :
1. ne pas fournir d'entitlement aux cosmétiques sans itemdef → `ExplicitRarity`
   s'applique ;
2. patcher `EntitlementConfig.get_Rarity` ou `_rarity` (`+0x38`) à l'exécution
   (Frida) — c'est une **reconstruction**, pas le retail.

Le correctif prêt à l'emploi est `serveur/analysis/ba_rarity_fix.js` : il écrit
`_rarity` et se réattache à `OnSteamDefinitionsUpdated` (les configs sont
recréées à chaque 4702). Détail et mesure :
[`services/11_rarete.md`](services/11_rarete.md).

## 6. Simuler un achat

`StartPurchase` (`SteamAPI_ISteamInventory_StartPurchase`) renvoie aujourd'hui un
handle OK **sans** ajouter l'item. Pour un achat fonctionnel :
1. ajouter l'item à `g_inventory_items` (mutation sous verrou) ;
2. armer `g_pending_full_update` (un 4701 + 4702 suivra) ;
3. le client relit `GetResultItems` et `IsOwned` devient vrai.

Voir [`services/07_microtransactions.md`](services/07_microtransactions.md).

## 7. Étendre côté jeu (sans toucher au binaire)

- **FrontEmu** : ajouter un service/message dans `serveur/frontemu/front_emu.py`.
- **Tap** : `tap_rules.json` permet `drop`/`merge` à chaud sur les messages.
- **Frida** : `serveur/analysis/ba_*.js` pour mesurer/forcer.

## 8. Ne pas intervenir

- Ne pas modifier les builds ni `prompt_en_cours.txt`.
- Ne pas éditer les fichiers générés de `relay/shim/build/` (régénérés).
- Ne pas supposer que `_catalog_guid_addr.tsv` est fiable (voir
  [`07_pieges_et_limites.md`](07_pieges_et_limites.md)).