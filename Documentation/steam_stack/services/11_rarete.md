# 11 — Rareté des objets

## Rôle

Afficher la rareté (bordure/couleur) d'un cosmétique ou d'une unité.

## Cartographie

| Élément | Offset / VA |
|---|---|
| `EntitlementConfig._rarity` | `+0x38` |
| `EntitlementConfig.get_Rarity` | `0x18094B440` (`mov eax,[rcx+0x38]`) |
| `EntitlementConfig(InventoryDef)` (ctor) | `0x183E74AF0` |
| `CosmeticDefinition.ExplicitRarity` | `+0x28` |
| `CosmeticDefinition.IsRarityInferredFromEntitlement` | `0x183E0EB50` |
| `CosmeticDefinition.EntitlementKey` | `+0x54` |
| `EntitlementVM.Rarity` | lit `EntitlementConfig.Rarity` |
| `SelectCosmeticItemComparer.Compare` | `0x183B6A550` (tri du menu) |

## Flux

```text
itemdef Steam (GetItemDefinitionProperty "tags")
    -> EntitlementConfig(InventoryDef)._rarity (+0x38)
    -> CosmeticDefinition.IsRarityInferredFromEntitlement ? Rarity : ExplicitRarity
    -> EntitlementVM.Rarity -> bordure / couleur
```

## Mécanisme prouvé

`EntitlementConfig(InventoryDef)` (`0x183E74AF0`) :

1. `tags = GetProperty("tags")` (`0x183E74E60`) ;
2. si `tags` est nul → aucune rareté ;
3. il cherche la sous-chaîne `"rarity"` dans `tags`
   (`IndexOfOrdinal`, `0x183E74F1E`, ignoreCase) :
   - **absente** → il saute le décodage (`0x183E75215`), `_rarity` reste `0` ;
   - **présente** → il itère `RarityType` et cherche chaque nom
     (`None`, `Common`, `Rare`, `Epic`, `Legendary`) dans `tags`
     (`IndexOfOrdinal`, `0x183E75143`, ignoreCase), puis écrit
     `[r13+0x38] = valeur` (`0x183E75153`) ;
4. la propriété `rarity` est lue puis **ignorée** (chaînes `"rarity"` +
   `" ignored."`).

## Source des valeurs : itemdefs réels (cache Steam)

Les itemdefs sont **côté serveur Valve**, servis par
`ISteamInventory::GetItemDefinitionIDs/GetItemDefinitionProperty`. Le client
Steam les met en cache localement :

```text
<Steam>\userdata\<accountid>\inventorymsgcache\*.cachedmsg
```

pour l'App **2820350** (`RGameConsts.SteamApplicationId`). **Plusieurs
installations Steam** peuvent coexister (C:/D:) : le cache le plus récent
(2026) est le plus complet ; l'outil **fusionne tous les caches** (le plus
récent gagne par itemdef). Format réel observé :

```json
{ "appid":2820350, "itemdefid":"47", "type":"item",
  "tags":"rarity:epic", "name":"ArmyColor_016", "price_category":"1;VLV300", ... }
```

Extraction **reproductible** :
`serveur/analysis/_steam_itemdefs_from_cache.py` (auto-détecte les installs
C:/D:) → `serveur/analysis/_steam_itemdefs_real.json` (**168 itemdefs, 88 avec
tags**).

`_steam_inventory_gen.py` sert le `tags` réel (ex. `rarity:epic`) et le `name`
réel ; les ids absents du cache gardent `_rarity = 0` (inconnu).

## Ordre du menu

`SelectCosmeticItemComparer` (`0x183B6A550`) trie par `Owned`, puis **`Rarity`
(décroissant)**, puis id. Comme on sert les raretés **réelles**, le menu est
groupé **comme en retail** (Legendary → Epic → Rare → Common → None).

## Mesure (build `37822`, 2026-11-09)

`ba_entcfg_fields.js` → 138 `EntitlementConfig` :

| `_rarity` | Nom | Nombre |
|---|---|---:|
| 4 | Legendary | 8 |
| 3 | Epic | 15 |
| 2 | Rare | 8 |
| 1 | Common | 6 |
| 0 | None | 101 |

Échantillon : `key=47 → 3 (Epic)`, `48 → 2 (Rare)`, `50 → 1 (Common)`,
`45 → 4 (Legendary)`.

## Recette

```powershell
cd 'E:\Battle Aces (Beta)\work\serveur\analysis'
python -u _steam_itemdefs_from_cache.py          # _steam_itemdefs_real.json
python -u _steam_inventory_gen.py --out _steam_inventory.txt
Copy-Item _steam_inventory.txt `
  'E:\Battle Aces (Beta)\Battle Aces (Beta) - free\Battle Aces_Data\Plugins\x86_64\steam_inventory.txt' -Force
# relancer le jeu, puis :
cd 'E:\Battle Aces (Beta)\work'
node serveur\analysis\frida_run.mjs serveur\analysis\ba_entcfg_fields.js `
     serveur\frontemu\frida_entcfg_real.log
# attendu : distribution 8/15/8/6 (legendary/epic/rare/common) + 101 None
```

## Contraintes

- Les cachedmsg datent de la **beta 2024** ; les items ajoutés ensuite (ids
  `137`, `165+`, `169+`, `2xx`) n'y sont pas → `None` (inconnu).
- La recherche est **ignoreCase** et par **sous-chaîne** : éviter les noms
  ambigus (`Rare` ne doit pas apparaître dans un autre tag).
- Le ctor est rejoué à chaque 4702 : la rareté est relue depuis `tags`.

## Limites

- Aucune : les raretés connues proviennent de la **source serveur retail**
  (cache Steam). Les ids non couverts restent `None`, comme un itemdef sans
  `tags` (comportement retail).

Voir aussi [`../../steam/17_proprietes_itemdefs.md`](../../steam/17_proprietes_itemdefs.md) §3.