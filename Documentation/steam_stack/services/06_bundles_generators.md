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
- Aucun bundle/générateur retail n'existe dans ce build.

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

Les contenus retail sont inconnus (itemdefs Valve non livrés). Les poids des
générateurs sont lus comme quantités dans ce format.