# 08 — Matchmaking (file d'attente, rang)

## Rôle

Mettre le joueur en file, calculer/afficher son rang et sa ligue, puis créer la
partie.

## Cartographie

| Élément | Rôle |
|---|---|
| `MatchmakingService` (backend) | contrat serveur (`0x183827CC0` etc.) |
| `front_matchmaking_pb_pb2` | messages **front** utilisés par le client |
| `common_pb.MatchmakingRating` | note (`rating`, `league`, `wins`, `losses`) |
| `MatchmakingStatusPanelVM`, `MatchmakingButtonVM` | UI |
| `front_emu.py` (`CFG.rating`, `CFG.league`) | émulateur |

## Flux

```text
client -> front : start_matchmaking { mode }
front  -> client : matchmaking_status_update { state, estimated_time }
front  -> client : lobby_state (party complete)
client -> game   : connect_request (partie allouée)
```

Le rang vient du `profile_data` (`common_pb.MatchmakingRating`) ; la rich
presence le reprend : `rating_and_league = "1500:2:1"`.

## Dépendances

- `AccountService.GetHighestMatchmakingRating` (`0x183E29750`),
  `TryGetMatchmakingRatingForGameMode` (`0x183E296B0`).
- `FrontServerIntegration.UpdateMatchmakingStatus` (`0x183E35CD0`).
- `LobbyState` (FrontEmu).

## Points d'entrée

| Objectif | Où |
|---|---|
| Changer le rang | `front_emu.py` `CFG.rating` / `league` |
| Changer la ligue | enum `common_pb.MatchmakingLeague` (Iron 1 → …) |
| Intercepter | `tap.py` |

## Contraintes

- `MatchmakingLeague` : `None 0, Iron 1, Bronze 2, Silver 3, Gold 4, …` ;
  le client dessine l'insigne depuis `league`.
- Un `profile_data` sans rating remet l'écran de rang à zéro.
- La file ne doit pas rester bloquée : FrontEmu répond immédiatement.

## Exemples techniques

```python
# front_emu.py (profil)
pd.matchmaking_rating.rating = cfg.rating
pd.matchmaking_rating.league = cfg.league
```

## Recette

```powershell
Get-Content 'E:\Battle Aces (Beta)\work\serveur\frontemu\front_emu.log' |
  Select-String 'matchmaking|lobby'
```

## Limites

Le vrai algorithme de matchmaking est backend (non livré) ; l'émulateur crée la
partie localement.