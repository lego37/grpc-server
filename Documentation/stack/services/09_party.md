# 09 — Party (groupe)

## Rôle

Gérer un groupe de joueurs : hôte, membres, permissions, invitations,
synchronisation de l'état du salon.

## Cartographie

| Élément | Rôle |
|---|---|
| `PartyService` (backend) | contrat serveur (`0x18381F620` etc.) |
| `front_party_pb_pb2` | messages **front** |
| `FrontEmu.LobbyState` | état du salon (hôte, membres, statut) |
| `lobby_member`, `lobby_broadcast`, `lobby_receiver` | helpers FrontEmu |
| `LobbyRole` | rôle (hôte / membre) |

## Flux

```text
client -> front : party_create / party_invite / party_join / party_leave
front  -> client : lobby_state { host, members[], status }
front  -> client : lobby_notification { member_joined / member_left }
client -> front : update_lobby_state { actions[] }
```

## Dépendances

- `FrontServerIntegration.UpdateLobbyRequest` (`0x183E46F70`),
  `UpdateLobbyMember` (`0x183E47510`),
  `UpdateActiveLobbyStatus` (`0x183E36330`) /
  `UpdateLobbyGameData` (`0x183E36410`).
- `CustomGameLobbyManager` (RGameSingleton).

## Points d'entrée

| Objectif | Où |
|---|---|
| Changer la capacité | `LobbyState`, `lobby_broadcast` |
| Ajouter un rôle | `LobbyRole` |
| Intercepter | `tap.py` |

## Contraintes

- Un seul hôte ; `lobby_broadcast` rediffuse à tous **sauf** l'émetteur.
- Le salon survit aux déconnexions tant qu'il reste un peer.
- Le `player_handle` doit correspondre à celui du login.

## Exemples techniques

```python
# front_emu.py
def lobby_broadcast(cfg, lb, exclude=None):
    for p in lb.peers:
        if p != exclude:
            push_front(p, "lobby_notification", ...)
```

## Recette

```powershell
Get-Content 'E:\Battle Aces (Beta)\work\serveur\frontemu\front_emu.log' |
  Select-String 'salon|lobby'
```

## Limites

Pas de test à deux comptes Steam réels ; le salon est local à FrontEmu.