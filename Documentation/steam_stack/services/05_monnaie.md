# 05 — Monnaie digitale (SC / HC)

## Rôle

Représenter les deux monnaies du jeu comme des **entitlements** :
`UncappedSoftCurrency = 3`, `UncappedHardCurrency = 2`.

## Cartographie

| Élément | Valeur / VA |
|---|---|
| `SteamDigitalCurrencyType` | `Invalid=0`, `UncappedHardCurrency=2`, `UncappedSoftCurrency=3` |
| `ToEntitlement` | `0x183E7AC60` — **identité** (`(IntKey<Entitlement>)currency`) |
| `EntitlementExchangeCost` | `ctor` `0x183E33CB960` (type, ent, montant) |
| `DigitalCurrencyVM.Count` | lie `GetTotalItemCount(monnaie)` |

## Flux

```text
itemdef monnaie  : def 3 type=Item tags=Common;currency name=Currency_3
                   item 3 100000
GetTotalItemCount(3) -> somme des quantités des items de def 3
DigitalCurrencyVM.Count -> texte SC
```

Un achat à 500 SC se déclare sur l'item vendu :

```text
exchange=3x500        # ou 2x100 pour 100 HC
```

## Dépendances

- `InventoryCache` (comptage).
- `EntitlementConfig` (coûts d'échange).
- UI : `DigitalCurrencyVM`, `UIPlayerFunds`.

## Points d'entrée

- Ajouter une monnaie : `def <id>` + `item <id> <montant>`.
- Donner un prix : `exchange=<id_monnaie>x<montant>`.

## Contraintes

- Le montant est un **item** : c'est la quantité qui fait le solde.
- `ToEntitlement` étant l'identité, l'id de monnaie **est** l'entitlement.
- Pas de décrément automatique : un achat réel demande une mutation côté proxy.

## Exemples techniques

```text
def 3 type=Item tags=Common;currency price_category=None name=Currency_3
item 3 100000
```

## Recette

```powershell
python -u _shop_entitlements_check.py   # verifie la couverture
```

## Limites

Le solde « serveur » (wallet) est distinct : il vient des télémetries/BI et du
profil, pas de l'inventaire Steam.