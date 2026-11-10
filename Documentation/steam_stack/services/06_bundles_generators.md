# 06 — Bundles et générateurs

## Rôle

Un **bundle** regroupe des items ; un **générateur** (coffre/loot box) tire des
items selon des poids. Les deux sont des itemdefs dont le contenu est décrit
par une propriété.

## Cartographie

| Type | Méthode | VA |
|---|---|---|
| `RuntimeBundle` | `ctor(InventoryDef)` | `0x183E78E40` |
| `RuntimeBundleItem` | `EntitlementKey` + `Amount` | — |
| `RuntimeGeneratorStats` | `ctor(InventoryDef)` | `0x183E79610` |
| `RuntimeGeneratorStats` | `UnpackBundle` | `0x183E79B40` |
| `RuntimeGeneratorStats` | `UnpackGenerator` | `0x183E7A2B0` |
| `RuntimeGeneratorStats` | `GetGeneratedItemsCollection` | `0x183E7AAE0` |
| `GeneratorDefinition` | `GetDropChance` | — |

## Flux

```text
type=Bundle    -> RuntimeBundle(def)
                    lit "bundle" = "defid x qty; defid x qty"
                -> FoundInBundleCache des items contenus
type=Generator -> RuntimeGeneratorStats(def)
                    lit "generator_content" = "defid x qty; ..."
                    récurse sur bundles/générateurs imbriqués
                -> GetGeneratedItemsCollection()
```

## Dépendances

- `InventoryDef.GetProperty`.
- `InventoryDef.IsGenerator()/IsBundle()` pour la récursion.
- `EntitlementCache` pour résoudre les items contenus.

## Points d'entrée

- Déclarer un bundle : `type=Bundle` + `bundle=…`.
- Déclarer un générateur : `type=Generator` + `generator_content=…`.

## Contraintes

- Séparateur de recettes : `;` ; séparateur def/qty : `x`.
- Un item contenu doit avoir une `EntitlementConfig` (sinon log
  `"... itemId definition not available id: N"`).
- Les bundles **réels** viennent du cache Steam (`type=bundle` + `bundle=`) :
  `8–11` (Rarity Exchange), `126–130`, `157–159` (Récompenses en War Credits),
  `218` (CBT3 Unit Unlocks). Ils sont servis par `_steam_inventory_gen.py`
  (`REAL_BUNDLES`).
- **Le proxy déplie les bundles au grant** (`inventory_grant_def_locked`) :
  `UpdateInventoryCache` (`0x183E7FFD0`) ne le fait pas, donc accorder le seul
  bundle laisserait ses contenus non possédés.

## Exemples techniques

```text
def 9002 type=Bundle tags=Common;bundle price_category=None name=Pack
bundle=39x1;120x1
item 9002 1
```

## Recette

```powershell
python -u il2cpp_disasm.py 0x183E78E40 0x183E79610 0x183E7A2B0
```

## Limites

Aucun **générateur** retail n'est livré (`generator_content` absent de tous les
itemdefs du cache) : les loot boxes de ce build ne peuvent pas être servies
sans contenu inventé. Les bundles, eux, sont réels (voir §Contraintes).

## Vérifications

```powershell
# expansion d'un bundle au grant (hors-ligne)
relay\shim\build\inventory_probe.exe      # INVENTORY PROBE OK
# en jeu : ExchangeItems sur le bundle 25 (contenu 3x5000)
cd 'E:\Battle Aces (Beta)\work\serveur'
node analysis/frida_run.mjs analysis/ba_exchange_test.js
```

Voir [`12_boutique.md`](12_boutique.md) §3.3.