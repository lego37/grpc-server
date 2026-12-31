# 03 — Contrats front pour atteindre le menu

Dernière mise à jour : 28/10/2026.

Cette fiche décrit le **minimum protocolaire** observé entre le client retail et
FrontEmu pour arriver à l'écran d'accueil. Elle ne couvre pas le matchmaking,
les salons ni le GameData : ces sujets sont dans
`serveur/frontemu/README_FR.md`.

## 1. Les trois services

FrontEmu expose trois services gRPC bidi sur le même port (`10148` par défaut) :

| Service | Méthode | Rôle | Utilisé au démarrage ? |
| --- | --- | --- | --- |
| `FrontService` | `FrontConnection` | login, profil, decks, matchmaking, salons | **oui** |
| `DiscoveryService` | `DiscoveryConnection` | liste des environnements | pas dans la session 270 |
| `GameService` | `GameConnection` | entrée en partie, GameData, entrées | non, pas avant le menu |

La session 270 du 28/10 ne montre que le canal `Front`. Le client peut ouvrir
d'autres canaux plus tard, mais le menu est atteint sans passer par
`GameConnection`.

## 2. Séquence minimale observée

| Ordre | Direction | Message | Rôle |
| ---: | --- | --- | --- |
| 1 | client → serveur | ouverture `FrontConnection` | transport bidi |
| 2 | client → serveur | `steam_login_request` | identité, ticket, decks, versions |
| 3 | serveur → client | `login_response` | profil complet, decks, progression |
| 4 | serveur → client | `version_response` | API et build acceptés |
| 5 | serveur → client | `debug_info_update` | nombre de clients connectés |
| 6 | client → serveur | `get_game_versions` | demande l'API de jeu |
| 7 | serveur → client | `get_game_versions_response` | `game_versions.major = 32` |
| 8 | client → serveur | `bi_client_telemetry_notification` | télémétrie, non bloquante |

Le client journalise alors `FinalizeLoginResponse Login successful!`, valide
l'API front, le build et l'API de jeu, puis publie `AtMainMenu`.

## 3. `steam_login_request` — ce que le client envoie

Champs observés dans l'extrait
[`preuves/2026-10-28/front_session_270_20261028.log`](preuves/2026-10-28/front_session_270_20261028.log) :

| Champ | Valeur |
| --- | --- |
| `player_handle.steam_id` | `76561198090297144` |
| `player_name` | `ilego37` |
| `steam_auth_ticket` | 234 octets (contenu non recopié) |
| `deck.units` | `75, 74, 76, 73, 77, 12, 80, 11` |
| `game_api_version.major` | `32` |
| `client_build.build` | `37822` |
| `lobby_game_data_hash` | `68133aa6d7856a097b158fb0832f8739` |
| `delete_account_before_login` | `False` |

Le ticket est un jeton Valve opaque de 234 octets, produit après
l'initialisation réelle de l'API Steam. **FrontEmu ne vérifie pas sa
signature** : il lit le `steam_id` et construit l'identité à partir de ce
champ.

C'est pour cela que `bypass_steam_auth = true` dans
`frontconfig-client.toml` n'a pas fait disparaître le ticket : le client
continue à en produire un. Le champ de configuration n'est pas une condition
d'arrêt de l'authentification dans ce build.

## 4. `login_response` — ce que le serveur renvoie

Le message est volumineux. Les champs utiles au démarrage :

| Champ | Valeur observée |
| --- | --- |
| `profile_data.id.profile_id` | `"76561198090297144"` (chaîne) |
| `profile_data.name` | `ilego37` |
| `profile_data.steam_id` | `76561198090297144` |
| `profile_data.decks` | decks du joueur, dont les unités `75, 74, 76, 73, 77, 12, 80, 11` |
| `account_data.feature_flags` | `0xf` |
| `profile_data.last_game_info` | omis volontairement |
| rang | `mmr=1500`, note externe `1500`, ligue `1` |
| rotation gratuite | 71 unités (original) / 64 (copie) |
| battle pass | 20 paliers, niveau 0 |

`feature_flags = 0xf` correspond à `0x0F` :

- bit 0 : Proving Grounds terminé ;
- bit 1 : didacticiel 1 terminé ;
- bit 2 : didacticiel 2 terminé ;
- bit 3 : onboarding terminé.

C'est ce qui évite au client de forcer le didacticiel au premier lancement.

`last_game_info` est omis pour éviter que le client propose de reprendre une
partie qui n'existe plus côté serveur. C'est un choix de FrontEmu, pas une
exigence du protocole.

## 5. `version_response` et versions

`version_response` contient :

```text
front_version_response {
  api_version_ok: true
  build_version_ok: true
  server_api_version { major: 1 }
}
```

Le client compare ensuite :

```text
Front API Version match successful. Server API = { "major": 1 } | Client API = 40
Build Version match successful. Server Build Allow List = [ ] | Client Build = 37822
Game server of major API 32 matched with client.
```

Trois numéros différents sont en jeu :

| Numéro | Sens |
| --- | --- |
| API front `1` | version du service `FrontService` |
| API client `40` | version interne de l'API client, affichée par le log |
| API jeu `32` | version du service de partie, annoncée par `get_game_versions_response` |

Le menu exige que l'API front et le build soient acceptés, et que l'API de jeu
`32` soit annoncée. Si `get_game_versions_response` est absente ou annonce une
autre valeur, la comparaison avec `client_config.game_api_version.major` (32)
échoue et le client ne peut pas finaliser l'accès au service de partie.

## 6. Présence Steam au menu

Une fois les versions validées, le client publie :

```text
SetRichPresence("environment", "1:local-namespace-none_37822Release")
SetRichPresence("front_handle", "front-1")
SetRichPresence("rating_and_league", "1500:1:1")
SetRichPresence("game_status", "AtMainMenu")
SetRichPresence("party_status", "Invitable")
```

`game_status=AtMainMenu` est la meilleure preuve textuelle de l'arrivée au
menu. Elle est horodatée à la milliseconde dans le journal du relais.

## 7. Contrat minimal à respecter

Pour qu'un serveur front maison permette d'atteindre le menu :

1. accepter une `FrontConnection` bidi ;
2. répondre à `steam_login_request` par un `login_response` **non vide**,
   avec un profil, un nom et des decks ;
3. répondre par `version_response` avec `api_version_ok=true` et
   `build_version_ok=true` ;
4. répondre à `get_game_versions` par `game_versions.major=32` ;
5. éventuellement envoyer `debug_info_update` (non bloquant, mais attendu) ;
6. laisser la connexion ouverte après le menu.

Un `login_response` vide ne fournit ni profil ni decks : le client n'a alors
rien à afficher et ne peut pas finaliser le login. Si les versions ne
correspondent pas, la connexion reste en échec. Ces deux cas sont traités dans
les correctifs du `README_FR.md` de FrontEmu.

## 8. Ce que le contrat ne dit pas

- Le ticket n'est **pas** une preuve d'authentification côté serveur : FrontEmu
  ne vérifie pas la signature Valve.
- Le client envoie déjà `player_name = "ilego37"` dans `steam_login_request` ;
  le serveur renvoie le même nom dans le profil. Les deux sont cohérents, mais
  c'est le profil du serveur qui alimente l'UI.
- Le hash `lobby_game_data_hash` est celui du client ; il ne sert pas à
  valider le GameData au menu.
- La télémétrie `bi_client_telemetry_notification` arrive après le menu et ne
  bloque rien.

## 9. Où vérifier

```powershell
# Extrait déjà masqué
Get-Content 'E:\Battle Aces (Beta)\work\demarrage\preuves\2026-10-28\front_session_270_20261028.log'

# Chronologie reconstituée
cd 'E:\Battle Aces (Beta)\work\serveur\analysis'
python front_timeline.py --startup --session 270

# Journal client
Select-String -Path 'E:\Battle Aces (Beta)\work\demarrage\preuves\2026-10-28\ba_retail_20261028.log' `
    -Pattern 'FinalizeLoginResponse|Front API Version|Build Version match|Game server of major'
```
