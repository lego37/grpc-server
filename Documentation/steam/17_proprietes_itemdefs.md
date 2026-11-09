# 17 — Propriétés d'itemdef (`InventoryDef`) : valeurs et formats

**Rôle** : dire **exactement** quelles propriétés d'un itemdef Steam le client
lit, avec quelles valeurs, pour pouvoir servir un catalogue complet
(cosmétiques, unités, monnaie, bundles, générateurs). Remplace la description
partielle de [`16_pont_inventaire_steam.md`](16_pont_inventaire_steam.md) §3.

Preuves : désassemblage de `EntitlementConfig(InventoryDef)` (`0x183E74AF0`),
`RuntimeBundle(InventoryDef)` (`0x183E78E40`),
`RuntimeGeneratorStats(InventoryDef)` (`0x183E79610`) et de ses deux
dérouleurs `UnpackBundle` (`0x183E79B40`) / `UnpackGenerator` (`0x183E7A2B0`).

---

## 1. Où les propriétés sont lues

| Propriété | Lecteur | VA | Effet |
|---|---|---|---|
| `name` | `InventoryDef.Name` (Facepunch) | — | nom affiché (`EntitlementConfig.Name`) |
| `type` | `EntitlementConfig(InventoryDef)` | `0x183E75232` | `EntitlementType` (Item/Bundle/Generator) |
| `tags` | `EntitlementConfig(InventoryDef)` | `0x183E74E59` | **rareté** (voir §3) |
| `rarity` | `EntitlementConfig(InventoryDef)` | `0x183E74E71` | **lu puis ignoré** (log `" ignored."`) |
| `price_category` | `EntitlementConfig(InventoryDef)` | `0x183E754C2` | `SteamPrice` (1er token) |
| `bundle` | `RuntimeBundle(InventoryDef)` | `0x183E78E9D` | contenu d'un bundle |
| `generator_content` | `RuntimeGeneratorStats(InventoryDef)` | `0x183E7A392` | contenu d'un générateur |
| (recipes) | `InventoryDef.GetRecipes()` | `0x180A94A70` | `EntitlementExchangeCost[]` |

## 2. `type` — `EntitlementType`

`EntitlementConfig` appelle `Enum.Parse(type, valeur, ignoreCase: true)`
(call `0x1813F8D50`, `dl = 1`) puis bascule :

| Valeur (nom, casse libre) | `EntitlementType` | Effet dans le ctor |
|---|---:|---|
| `Item` | 0 | `_entitlementItemType = Other` (4) |
| `Bundle` | 1 | `new RuntimeBundle(def)` → `+0x48` |
| `Generator` | 2 | `new RuntimeGeneratorStats(def)` → `+0x50` |

> La chaîne peut aussi être un **numérique** (`Enum.Parse` accepte `"1"`),
> mais utiliser le nom est plus lisible.

## 3. `tags` — porte la rareté (PAS `rarity`)

`EntitlementConfig(InventoryDef)` lit d'abord `tags`, puis **énumère
`RarityType`** et, pour chaque valeur, fait
`tags.IndexOfOrdinal(<nom de l'enum>, 0, len, ignoreCase: true)`
(call `0x183E74F1E` / `0x183E75143`) ; la première trouvée devient `_rarity`
(`+0x38`). La propriété `rarity` est lue **avant** et n'est utilisée que pour
un message `"<valeur> ignored."`.

`RarityType` (== `Uncapped/RarityType.cs`) :

| Valeur | Nom à écrire dans `tags` |
|---:|---|
| 0 | `None` |
| 1 | `Common` |
| 2 | `Rare` |
| 3 | `Epic` |
| 4 | `Legendary` |

`tags` est une chaîne **libre** : le test est un `IndexOf` de sous-chaîne, donc
`tags=Common;army_color` ou `tags=Epic;banner` fonctionnent. Les autres tokens
sont informatifs (ils ne sont pas relus par ce ctor).

> Côté cosmétique, `CosmeticDefinition.IsRarityInferredFromEntitlement`
> (`0x183E0EB50`) = `EntitlementKey.IsValid()` : dès qu'un entitlement existe,
> **la rareté vient de l'itemdef** (`tags`) et non de `ExplicitRarity`
> (`+0x28`). Les 107 cosmétiques de l'export ont tous `ExplicitRarity = 1`.

## 4. `price_category` — `SteamPrice`

Le ctor lit `price_category`, le **découpe par `;`**
(`Split(';', StringSplitOptions)` — `mov edx, 0x3b`), puis parse le **premier
token** en `Enum.Parse(SteamPrice, ..., ignoreCase: true)` (`0x183E7554B`).
Ensuite `InventoryDef.GetRecipes()` est converti en
`List<EntitlementExchangeCost>` (`+0x28`).

`SteamPrice` (`Uncapped/SteamPrice.cs`) : `None = 0`, puis `VLV0 = 1`,
`VLV25 = 2`, … `VLV10000 = 44` (pas de 25, puis 50/100/…/1000 par 100, et
1100…5000 par 100, 6000…10000 par 1000). Utiliser `None` désactive le prix
Steam.

## 5. `bundle` — contenu d'un bundle

`RuntimeBundle(InventoryDef)` (`0x183E78E40`) :

```text
s = GetProperty("bundle")
pour chaque part de s.split(';') :
    n = part.split('x')            // "defid" et "quantite"
    BundleItems += { EntitlementKey = int(n[0]), Amount = int(n[1]) }
```

Format exact : `bundle=<defid>x<qty>;<defid>x<qty>;…`
(exemple : `bundle=39x1;120x1`).

## 6. `generator_content` — contenu d'un générateur

`RuntimeGeneratorStats(InventoryDef)` (`0x183E79610`) appelle
`UnpackGenerator` (`0x183E7A2B0`) qui :

```text
s = GetProperty("generator_content")
pour chaque part de s.split(';') :
    n = part.split('x')
    item = ParseInt(n[0])          // defid
    valeur = ParseInt/ParseDouble(n[1])   // quantite ou poids
    si item.IsGenerator() : UnpackGenerator(item, …)   // recursif
    si item.IsBundle()    : UnpackBundle(item, …)     // recursif
```

Format exact : `generator_content=<defid>x<qty>;<defid>x<qty>;…`
(même grammaire que `bundle`, avec récursion bundles/générateurs).

## 7. Enums utiles (rappel)

```csharp
public enum EntitlementType     { Item = 0, Bundle = 1, Generator = 2 }
public enum EntitlementItemType { Invalid = 0, Cosmetic = 1, Unit = 2,
                                  Currency = 3, Other = 4 }
public enum RarityType          { None = 0, Common = 1, Rare = 2, Epic = 3,
                                  Legendary = 4 }
```

`EntitlementItemType` n'est **pas** lu dans l'itemdef : il est posé par
`PostLoadEntitlementAssignAsCosmetic` (`0x183E75B30`, → 1) ou
`PostLoadEntitlementAssignAsUnit` (`0x183E75B90`, → 2), ou `Other` (4) pour un
`type=Item` non rattaché.

## 8. Recette : écrire un itemdef complet

```text
def <itemdefid> type=<Item|Bundle|Generator> \
    tags=<RarityType>[;<tag libre>...] \
    price_category=<SteamPrice> \
    name=<nom>
# puis, selon le type :
#   type=bundle     -> bundle=<defid>x<qty>;...
#   type=generator  -> generator_content=<defid>x<qty>;...
item <itemdefid> <quantite>        # possede ; absent = achetable
```

Générateur de l'inventaire du jeu :
`serveur/analysis/_steam_inventory_gen.py --out <fichier>` (écrit en UTF-8
sans BOM ; une redirection PowerShell `>` produirait de l'UTF-16 → **0 item**).

## 9. Pièges

| Piège | Réalité |
|---|---|
| croire que `rarity` est lu | il est **ignoré** ; la rareté est dans `tags` |
| mettre `price_category=none` | OK (`Enum.Parse` ignore la casse) → `SteamPrice.None` |
| séparer `bundle` par des espaces | le séparateur est `;`, puis `x` |
| croire que `type` doit être un numérique | les noms `Item`/`Bundle`/`Generator` marchent (casse libre) |
| oublier `generator_content` sur un `type=Generator` | `GetGeneratedItemsCollection()` reste vide |
| conclure qu'un itemdef sans `type` est invalide | `Enum.Parse` lève ; fournir `type=Item` par défaut |

## 10. Vérifications

```powershell
cd 'E:\Battle Aces (Beta)\work\serveur\analysis'
python -u il2cpp_disasm.py 0x183E74AF0 0x183E78E40 0x183E79610
python -u il2cpp_disasm.py 0x183E7A2B0 0x183E79B40 0x183E0EB50
python -u _steam_inventory_gen.py --out _steam_inventory.txt
(Select-String -Path _steam_inventory.txt -Pattern '^def ').Count   # 126
```

Voir aussi : [04_inventaire_et_entitlements.md](04_inventaire_et_entitlements.md),
[16_pont_inventaire_steam.md](16_pont_inventaire_steam.md).
