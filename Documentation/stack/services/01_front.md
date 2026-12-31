# 01 — Front (session, login, profil, salon)

## Rôle

Service principal de session : authentification Steam, profil, version, salon,
matchmaking, boutique, télémétrie.

## Cartographie

| Élément | VA |
|---|---|
| `FrontServerIntegration.Init` | `0x183E36630` |
| `NewServiceClient(ChannelBase)` | `0x183E344B0` |
| `NewGrpcConnection(client)` | `0x183E34550` |
| `OnConnectionEstablished` | `0x183E381F0` |
| `CleanupServiceConnection` | `0x183E39960` |
| `UpdateLobbyRequest` | `0x183E46F70` / `0x183E47300` |
| `UpdateLobbyMember` | `0x183E47510` |
| `SendBIClientWalletTelemetry` | `0x183E32250` |

Côté émulateur : `serveur/frontemu/front_emu.py` → `FrontServicer`,
`process_front`, `CFG`, `LobbyState`.

Enveloppes : `FrontPb.FrontServerConsumer` / `FrontPb.FrontClientConsumer`.

## Flux

```text
[client] FrontConnection (flux duplex)
  -> steam_login_request { steam_ticket, player_handle }
[serveur] login_response { profile_data, account_data }
  -> version_response { front_version_response { api_version_ok, build_version_ok } }
  -> debug_info_update { connected_client_count }
  -> get_game_versions {}                     (client -> serveur)
  <- get_game_versions_response { major: 32 }
  -> bi_client_telemetry_notification
```

Journal réel (2026-11-09) :

```text
<<< steam_login_request {...}
>>> login_response { profile_data {...} }
>>> version_response { front_version_response { api_version_ok: true build_version_ok: true } }
>>> debug_info_update { connected_client_count: 1 }
<<< get_game_versions {}
>>> get_game_versions_response { game_versions { major: 32 } }
```

## Dépendances

- `AccountService` (profil, droits), `SteamInventory` (entitlements).
- `SignalRouter` (événements de session).
- `TelemetryDataProvider` (BI).
- `GameServerIntegration` (lecture de `CurrentConnectionInfo`).

## Points d'entrée

| Objectif | Où |
|---|---|
| Ajouter un message | `process_front` (`front_emu.py`) |
| Changer le profil | `login_response` (`profile_data`) |
| Simuler un salon | `LobbyState`, `lobby_broadcast` |
| Intercepter/modifier | `tap.py` + `tap_rules.json` |
| Changer l'adresse | `frontconfig-client.toml` |

## Contraintes

- `FinalizeLoginResponse` exige `HasReceivedFirstInventoryUpdate` → le pont
  Steam doit fonctionner (`steam_stack/`).
- `steam_login` doit renvoyer un `player_handle` validé par le client.
- Le flux est duplex : le serveur peut pousser à tout moment.
- `feature_flags` dans `AccountData` contrôle des déblocages (bit 0
  `ProvingGroundsComplete`).

## Exemples techniques

```python
# front_emu.py : réponse de login (extrait)
pd.account_data.feature_flags = cfg.feature_flags
pd.account_data.level = 1
```

```csharp
// client : création du canal (désassemblage)
var client = NewServiceClient(channel);          // 0x183E344B0
var call   = NewGrpcConnection(client);          // 0x183E34550
```

## Recette

```powershell
cd 'E:\Battle Aces (Beta)\work\serveur\frontemu'
python -u front_emu.py --port 10148 --bind 0.0.0.0 --game-address 127.0.0.1 --game-port 10148
Get-Content front_emu.log -Tail 30
```

## Limites

Le **vrai** backend front→backend n'est pas observable (non livré) ; les
messages servis sont ceux que le client envoie (capturés) et complétés pour le
login/la partie.