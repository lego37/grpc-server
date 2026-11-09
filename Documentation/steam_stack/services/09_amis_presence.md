# 09 — Amis, rich presence et join

## Rôle

Exposer la liste d'amis, l'identité du joueur, la présence riche (statut in-game)
et le join (rejoindre une partie via Steam).

## Cartographie

| Élément | Rôle |
|---|---|
| `UncappedSteamFriends` | façade amis |
| `SteamRichPresence` | clés de présence |
| `RichPresenceCachedState` | cache |
| `OnGameRichPresenceJoinRequested` | join |
| `SteamAPI_ISteamFriends_*` | exports Valve, **relayés** par le proxy |
| `SteamFriends` (proxy) | fichier `friends.txt` (liste locale) |

Le proxy fournit une liste d'amis locale (`relay\state\friends.txt`) et laisse
le reste à Valve.

## Flux

```text
boot -> SteamFriends.Init -> liste d'amis (fichier + Valve)
     -> SetRichPresence("game_status", "AtMainMenu")
partie -> SetRichPresence("game_status", "InGame")
join    -> OnGameRichPresenceJoinRequested(connectString)
```

## Dépendances

- `steam_api64_o.dll` (amis, présence).
- `friends.txt` pour la liste locale.

## Points d'entrée

- `relay\state\friends.txt` : liste d'amis simulée.
- Proxy : `SteamAPI_ISteamFriends_*` peut être surchargé si besoin.

## Contraintes

- La présence dépend du vrai Steam (AppID 480) ; les clés `environment` etc.
  sont posées par le client.
- Un `SetRichPresence` échoue si Steam n'est pas connecté.

## Exemples techniques

Journal réel : `SetRichPresence("game_status", "AtMainMenu")`,
`("environment", "1:local-namespace-none_37822Release")`,
`("rating_and_league", "1500:2:1")`.

## Recette

```powershell
Get-Content "$env:LOCALAPPDATA\BattleAcesRelay\steam_api64_relay.log" |
  Select-String 'SetRichPresence' | Select-Object -Last 5
```

## Limites

Pas de partie à deux comptes Steam testée ; le join dépend du backend.