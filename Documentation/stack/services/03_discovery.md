# 03 — Discovery (environnements)

## Rôle

Lister les environnements de jeu accessibles (adresses front/partie) pour que le
client choisisse celui à utiliser.

## Cartographie

| Élément | Rôle |
|---|---|
| `DiscoveryPb.DiscoveryService/DiscoveryConnection` | RPC duplex |
| `DiscoveryPb.DiscoveryServerConsumer` | requête client (`get_environments_request`) |
| `DiscoveryPb.DiscoveryClientConsumer` | réponse serveur (`get_environments_response`) |
| `common_pb.EnvironmentConfig` | description d'un environnement |
| `serveur/frontemu/front_emu.py` → `DiscoveryServicer` | émulateur |

## Flux

```text
[client] DiscoveryConnection
  -> get_environments_request {}
[serveur] get_environments_response { environments: [EnvironmentConfig, ...] }
  -> get_filtered_environments { ... }
[serveur] filtered_environments_response { accessible_environments: [...] }
```

Source des environnements : `gameconfig-client.toml` `[[environments]]`
(`name`, `isValid`, `default`, `parties`, `games`, `frontConfig`).

## Dépendances

- Configuration `gameconfig-client.toml`.
- `common_pb.EnvironmentConfig` (nom, adresses, version d'API).

## Points d'entrée

| Objectif | Où |
|---|---|
| Ajouter un environnement | `gameconfig-client.toml` |
| Changer les adresses servies | `DiscoveryServicer` (`front_emu.py`) |
| Intercepter | `tap.py` |

## Contraintes

- Un seul environnement `default = true` (sinon ambiguïté de sélection).
- Le nom d'environnement apparaît dans la rich presence
  (`environment = "1:local-namespace-none_37822Release"`).
- Les adresses servies doivent être joignables depuis la machine du client.

## Exemples techniques

```python
# front_emu.py
if msg.HasField("get_environments_request"):
    e = mk("common_pb.EnvironmentConfig")
    e.environment_name = cfg.env_name
    r.get_environments_response.environments.append(e)
```

## Recette

```powershell
Get-Content 'E:\Battle Aces (Beta)\work\serveur\frontemu\front_emu.log' |
  Select-String 'environments'
```

## Limites

Aucune : le service est entièrement piloté par la configuration locale.