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

## Flux

```text
itemdef Steam (GetItemDefinitionProperty "tags")
    -> EntitlementConfig(InventoryDef)._rarity (+0x38)
    -> CosmeticDefinition.IsRarityInferredFromEntitlement ? Rarity : ExplicitRarity
    -> EntitlementVM.Rarity -> bordure / couleur
```

## Mécanisme prouvé (2026-11-09)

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

⇒ **Le format qui active la rareté est `tags=rarity_<Nom>;...`** (toute chaîne
contenant à la fois `rarity` et un nom de `RarityType`).

## Implémentation (dans le proxy, sans Frida)

`serveur/analysis/_steam_inventory_gen.py` émet pour chaque itemdef :

```text
def <id> type=item tags=rarity_<RarityType>;<tag> price_category=None name=<nom>
item <id> <quantite>
```

La valeur par défaut vient de `CosmeticDefinition.ExplicitRarity` (asset export
2026 : **1 = Common** pour les 107 définitions). `RARITY_OVERRIDE` permet de
distinguer des items sans changer le mécanisme.

`relay/shim/src/proxy.c` se contente de servir `tags` : aucune écriture mémoire
nécessaire. L'ancien shim Frida `ba_rarity_fix.js` n'est **plus requis** ; il
reste comme mesure d'appoint.

## Mesure

| Catalogue | `tags` | `_rarity` |
|---|---|---|
| ancien | `Common;army_color` (sans `rarity`) | `0` (None) — 126/126 |
| corrigé | `rarity_Common;army_color` | **`1` (Common)** — 126/126 |

Mesure : `ba_entcfg_fields.js` (2026-11-09) → 126 `CFG` avec
`"rarity":1`, **sans Frida de correction** (le proxy suffit).

## Contraintes

- Le ctor est **rejoué** à chaque `OnSteamDefinitionsUpdated` (4702) : la
  rareté est relue depuis `tags` à chaque reconstruction.
- `_rarity` est un `int32` simple (écriture sûre si l'on patche).
- La recherche est **ignoreCase** et par **sous-chaîne** : éviter les noms
  ambigus (`Rare` ne doit pas apparaître dans un autre tag).

## Exemples techniques

```text
# catalogue (steam_inventory.txt)
def 47 type=item tags=rarity_Common;army_color price_category=None name=ArmyColor_016
item 47 1
```

```js
// lecture cote client (ba_entcfg_fields.js)
rarity: cfg.add(0x38).readS32()   // 1 = Common, 0 = None
```

## Recette

```powershell
cd 'E:\Battle Aces (Beta)\work\serveur\analysis'
python -u _steam_inventory_gen.py --out _steam_inventory.txt
Copy-Item _steam_inventory.txt `
  'E:\Battle Aces (Beta)\Battle Aces (Beta) - free\Battle Aces_Data\Plugins\x86_64\steam_inventory.txt' -Force
# relancer le jeu, puis :
cd 'E:\Battle Aces (Beta)\work'
node serveur\analysis\frida_run.mjs serveur\analysis\ba_entcfg_fields.js `
     serveur\frontemu\frida_entcfg_rarity.log
# attendu : 126 lignes "rarity":1
```

## Limites

- Les **valeurs retail** par item (itemdefs Valve) ne sont pas livrées : la
  valeur par défaut est l'`ExplicitRarity` de l'asset (Common). C'est une
  **limite externe**, pas un défaut du mécanisme.
- `EntitlementDefinition` (asset retail) n'existe pas dans le build ; la
  rareté vient bien de l'itemdef, pas de cet asset.

Voir aussi [`../../steam/17_proprietes_itemdefs.md`](../../steam/17_proprietes_itemdefs.md) §3.