# 05 — Data (persistance et social, contrat backend)

## Rôle

Service **backend** de persistance et de données sociales. Le **client ne
l'ouvre pas** : il passe par le canal **Front**.

## Cartographie

| Élément | VA |
|---|---|
| `DataService.get_Descriptor` | `0x183891180` |
| `DataService.BindService` | `0x183891240` |
| `DataService.DataService` | `0x183891490` |
| `DataPb.DataServerConsumer` / `DataPb.DataClientConsumer` | messages |

> `DataService` n'expose que l'infrastructure gRPC **serveur**
> (`__Helper_SerializeMessage`, `Descriptor`, `BindService`) : aucun
> `NewServiceClient` côté client.

## Flux

```text
client --(Front)--> backend --(Data)--> stockage
client <--(Front)-- backend <--(Data)-- stockage
```

Les opérations visibles côté client sont des **messages Front** :
`save_deck`, `save_cosmetic_loadout`, `get_profile`, `get_quests`, `social_*`.

## Dépendances

- Backend (base de données, comptes).
- Messages `DataPb.*` (annexe
  [`../../reseau_et_steam/rgame_generated/annexes/DataPb.md`](../../reseau_et_steam/rgame_generated/annexes/DataPb.md)).

## Points d'entrée

| Objectif | Où |
|---|---|
| Servir une sauvegarde | FrontEmu (`process_front`) |
| Modifier le contrat | `DataPb` (protos) |
| Intercepter | `tap.py` |

## Contraintes

- **Ne pas** essayer de faire connecter le client à `DataService` : il ne le
  fait pas (preuve : absence de `NewServiceClient` sur `DataService`).
- Les données persistées sont dans `%APPDATA%\..\LocalLow\Uncapped Games\Battle Aces`
  (`[account]` TOML) + `PlayerPrefs` pour les réglages.

## Exemples techniques

```text
FrontServerConsumer { save_deck_request { deck: {...} } }
FrontClientConsumer { save_deck_response { error { code: 0 } } }
```

## Recette

```powershell
Select-String -Path 'E:\Battle Aces (Beta)\work\serveur\frontemu\front_emu.log' `
  -Pattern 'save_deck|save_cosmetic|profile_request'
```

## Limites

Le stockage réel (SQL/k8s) n'est pas livré ; la persistance est locale
(TOML/PlayerPrefs) ou simulée par FrontEmu.