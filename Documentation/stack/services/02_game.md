# 02 — Game (partie, commandes)

## Rôle

Ouvrir la session de partie, recevoir la configuration de jeu, échanger les
commandes et les états de simulation.

## Cartographie

| Élément | VA |
|---|---|
| `GameServerIntegration.Init` | `0x183E4CDB0` |
| `NewServiceClient(ChannelBase)` | `0x183E4CBF0` |
| `NewGrpcConnection(client)` | `0x183E4CC90` |
| `OnConnectionEstablished` | `0x183E4DD00` |
| `CleanupServiceConnection` | `0x183E4DC50` |
| `ConnectionRequirementsMet` | `0x1806E1550` |
| `LoadServiceConfigFromFile` | `0x183E4D7E0` |

Côté émulateur : `serveur/frontemu/front_emu.py` → `GameServicer`,
`GameSession`, `process_game`, `lobby_broadcast`.

Enveloppes : `GamePb.GameServerConsumer` / `GamePb.GameClientConsumer`.

## Flux

```text
[client] GameConnection (flux duplex)
  -> create_game_request / connect_request { game_connection_info, deck, ... }
[serveur] create_game_response
  <- joined_game { game_data_encoded = gzip(GameData) }
  -> ready_to_play
[serveur] game_started (après le délai configuré)
  -> input_actions_encoded { input_actions = <protobuf brut> }
  <- frame_update { ... }
```

### Encodages (piège)

| Champ | Encodage |
|---|---|
| `joined_game.game_data_encoded` | **gzip** |
| `input_actions_encoded.input_actions` | **protobuf brut** (pas gzip) |

## Dépendances

- `FrontServerIntegration` (identité, `CurrentConnectionInfo`).
- `Simulation` (le client crée la simulation à partir de `GameData`).
- `RGameInstance.InitSystems` (31 systèmes) après `Simulation`.

## Points d'entrée

| Objectif | Où |
|---|---|
| Ajouter un message de partie | `process_game` |
| Changer la config de jeu | `joined_game.game_data_encoded` |
| Simuler un bot | `ai_player_conn_info`, `OnAddAI` |
| Accélérer | `debug_game_speed` (lu à chaque trame) |
| Intercepter | `tap.py` (`dir`/`type`/`match`) |

## Contraintes

- `connect_request` doit précéder `joined_game`.
- Le client attend `ready_to_play` puis `game_started`.
- `input_actions_encoded` **ne doit pas** être gzippé.
- Un `GameConnectionInfo` incomplet provoque une `NullReferenceException`
  (`ProtocolUtil.CreateInvalidGameConnectionInfo()` donne la forme complète).

## Exemples techniques

```python
# front_emu.py : données de jeu gzippées
wrap.joined_game.game_data_encoded = gzip.compress(raw_gamedata)
# front_emu.py : inputs bruts
wrap.input_actions_encoded.input_actions = raw_input_actions
```

## Recette

```powershell
cd 'E:\Battle Aces (Beta)\work\serveur\frontemu'
powershell -File lancer_battle_aces.ps1 -Force
Get-Content front_emu.log -Tail 40
```

Attendu : `GameConnection ouverte`, `joined_game`, `game_started`.

## Limites

Le serveur de partie **retail** n'existe pas ; l'émulateur reconstruit les
messages à partir des captures et du schéma protobuf.