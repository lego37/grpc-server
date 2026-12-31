# Services de la stack Steam

**Rôle** : une fiche par **module fonctionnel**, avec les 7 aspects demandés
(cartographie, flux, dépendances, points d'entrée, contraintes, exemples
techniques, recette).

| # | Fiche | Module |
|---:|---|---|
| 01 | [`01_proxy_shim.md`](01_proxy_shim.md) | proxy `steam_api64.dll` (exports + callbacks) |
| 02 | [`02_facepunch.md`](02_facepunch.md) | Facepunch.Steamworks (wrapper, `InventoryDef`, callbacks) |
| 03 | [`03_steam_inventory_cache.md`](03_steam_inventory_cache.md) | `Uncapped.SteamInventory` (caches, refresh) |
| 04 | [`04_entitlements.md`](04_entitlements.md) | `EntitlementConfig`, catalogue, `IsOwned` |
| 05 | [`05_monnaie.md`](05_monnaie.md) | monnaie digitale (SC/HC) |
| 06 | [`06_bundles_generators.md`](06_bundles_generators.md) | `RuntimeBundle`, `RuntimeGeneratorStats` |
| 07 | [`07_microtransactions.md`](07_microtransactions.md) | `StartPurchase`, micro-txn |
| 08 | [`08_remote_storage.md`](08_remote_storage.md) | Steam Cloud |
| 09 | [`09_amis_presence.md`](09_amis_presence.md) | amis, rich presence, join |
| 10 | [`10_locale_identite.md`](10_locale_identite.md) | locale, identité, watermark |
| 11 | [`11_rarete.md`](11_rarete.md) | rareté : défaut mesuré + correctif (`ba_rarity_fix.js`) |
| 12 | [`12_boutique.md`](12_boutique.md) | boutique `MockShopData`, remplissage, achat (`ExchangeItems`) |
| 13 | [`13_proving_grounds_et_daily_login.md`](13_proving_grounds_et_daily_login.md) | pistes PG (6) et Daily Login (7) réelles ; bug `18446744073709551615/0` |

Chaque fiche suit le même plan : rôle → cartographie → flux → dépendances →
points d'entrée → contraintes → exemples → recette → limites.

Voir aussi [`../../steam/`](../../steam/README.md) pour les fiches historiques
détaillées (mêmes preuves) et
[`../../steam/17_proprietes_itemdefs.md`](../../steam/17_proprietes_itemdefs.md)
pour le format des itemdefs.