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

`serveur/analysis/_steam_inventory_gen.py` émet, **par défaut**, un tag **sans**
token `rarity` :

```text
def <id> type=item tags=<tag> price_category=None name=<nom>
item <id> <quantite>
```

⇒ `_rarity = 0` (None) : c'est le **défaut retail quand l'itemdef ne porte pas
de rareté**, et cela **préserve l'ordre du menu** (voir ci-dessous).

Pour un item dont la rareté est connue, ajouter son id à `RARITY_OVERRIDE` :
le générateur émet alors `tags=rarity_<Nom>;<tag>`. `--rarity-all` force
`Common` partout (démonstration).

**Ordre du menu (important)** : `SelectCosmeticItemComparer` (`0x183B6A550`)
trie par `Owned`, puis **`Rarity` (décroissant)**, puis id. Forcer `Common` sur
**tous** les items les fait passer de `None` à `Common` et **réordonne** le menu
(les items à entitlement quittent leur groupe). C'est pourquoi le défaut est
`None` ; n'activer la rareté que sur les items dont la valeur est prouvée.

## Mesure

| Catalogue | `tags` | `_rarity` | Ordre |
|---|---|---|---|
| défaut (sans token) | `army_color` | `0` (None) — 126/126 | préservé |
| `--rarity-all` | `rarity_Common;army_color` | `1` (Common) — 126/126 | réordonné par rareté |

Mesure : `ba_entcfg_fields.js` (2026-11-09) : `rarity:0` sur 126/126 avec le
catalogue par défaut ; `rarity:1` sur 126/126 avec `--rarity-all`.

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
# defaut : ordre du menu preserve (_rarity = 0)
python -u _steam_inventory_gen.py --out _steam_inventory.txt
# variante : rareté Common partout (reordonne le menu)
python -u _steam_inventory_gen.py --rarity-all --out _steam_inventory_rarity.txt
Copy-Item _steam_inventory.txt `
  'E:\Battle Aces (Beta)\Battle Aces (Beta) - free\Battle Aces_Data\Plugins\x86_64\steam_inventory.txt' -Force
# relancer le jeu, puis :
cd 'E:\Battle Aces (Beta)\work'
node serveur\analysis\frida_run.mjs serveur\analysis\ba_entcfg_fields.js `
     serveur\frontemu\frida_entcfg_rarity.log
# attendu (defaut) : 126 lignes "rarity":0
# attendu (--rarity-all) : 126 lignes "rarity":1
```

## Limites

- Les **valeurs retail** par item (itemdefs Valve) ne sont pas livrées : aucune
  valeur par défaut n'est inventée. Un item n'affiche une rareté que si son id
  est dans `RARITY_OVERRIDE` (limite externe).
- La rareté est un **critère de tri** : l'activer sur tous les items réordonne
  le menu (comportement du jeu, pas un bug du proxy).
- `EntitlementDefinition` (asset retail) n'existe pas dans le build ; la
  rareté vient bien de l'itemdef, pas de cet asset.

Voir aussi [`../../steam/17_proprietes_itemdefs.md`](../../steam/17_proprietes_itemdefs.md) §3.