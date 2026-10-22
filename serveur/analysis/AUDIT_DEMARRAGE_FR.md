# Audit de la pile de demarrage (client 37822 / FrontEmu 10148)

But : verifier que le client recoit tout ce qu'il attend au moment ou il
l'attend, et qu'aucun message du dialogue de connexion n'est oublie.

Sources :
- `front_emu.log`, demarrage a froid du 21/10 18:30:49 (session 159) et
  reconnexion du 21/10 22:57:13 (session 169, apres redemarrage serveur) ;
- `Player.log` du client (`%USERPROFILE%\AppData\LocalLow\Uncapped Games\
  Battle Aces\Player.log`, lancement du 21/10 18:30) ;
- `serveur/frontemu/proto/front_pb.proto` (`FrontServerConsumer`) et
  `front_emu.py` (`process_front`).

## 1. Chronologie reelle (demarrage a froid)

| Δ | Sens | Message | Remarque |
| --- | --- | --- | --- |
| 0 s | TCP | `FrontConnection` ouverte | une seule connexion (front + partie) |
| +5 s | C→S | `steam_login_request` | deck complet, `game_api_version=32`, build 37822, ticket Steam vide |
| +5 s | S→C | `login_response` | profil complet (deck, rang, rotation, PG, battle pass) |
| +5 s | S→C | `version_response` | pousse par le serveur (voir §3.1) |
| +5 s | S→C | `debug_info_update` | compte des clients connectes |
| +5 s | C→S | `get_game_versions` | |
| +5 s | S→C | `get_game_versions_response` | `major: 32` |
| +6 s | C→S | `save_selected_deck_request` | acquitte par `save_deck_response` |
| +6 s | C→S | `save_cosmetic_loadout_request` | pas de reponse attendue |
| +6 s | C→S | `bi_client_telemetry_notification` | pas de reponse attendue |
| +32 s | C→S | `create_lobby_request` | action du joueur, pas du demarrage |

La reconnexion du 22:57 suit exactement la meme sequence (connexion 22:57:13,
login 22:57:18). Aucun message client n'arrive avant `steam_login_request`.

## 2. Couverture du dialogue (`FrontServerConsumer`)

Tous les messages de la surface client sont traites, sauf un message de debug :

| Message | Traitement |
| --- | --- |
| `check_client_version` | traite, mais **jamais envoye** par ce build (code mort, cf. §3.1) |
| `get_filtered_environments` | traite, jamais envoye : l'adresse du front vient de `frontconfig-client.toml` / `-frontoverride` |
| `steam_login_request` | traite (identite unique, profil complet) |
| `update_deck` | recu, ignore volontairement (pas de reponse attendue) |
| `join_matchmaking_queue`, `leave_matchmaking_queue` | traites |
| `create_game_request` | traite (`create_game_response`) |
| `force_matchmaking_batch` | **non traite** ; jamais observe dans les journaux (outil de debug) |
| `update_in_game_status_notification` | traite (etat en partie) |
| `profile_request` | traite (profil complet renvoye) |
| `save_decks_request`, `save_deck_request`, `save_selected_deck_request` | traites |
| `get_game_versions` | traite |
| invitations / annulation / reponse de groupe, `disband_party_notification` | traites |
| `join_matchmaking_queue_as_party` | traite |
| `sent_rich_presence_join_request_notification` | journalise |
| `bi_client_telemetry_notification` | journalise (pas de reponse) |
| `debug_command_notification` | traite (commandes de debug) |
| `create_lobby_request`, `update_lobby_state_request` | traites |
| `tutorial_part_complete_notification` | traite |
| `reconcile_progression_request` | traite |
| `save_cosmetic_loadout_request` | traite |
| `clear_last_game_conn_info_request` | traite |
| `validate_judge_login_request`, `judge_pay_request`, `report_pay_notification`, `survey_1_criteria_met_notification` | traites (modes juge/enquete, non utilises en QA) |

## 3. Points verifies / corriges

### 3.1 `version_response` doit etre pousse

`CheckClientVersion()` est du code mort dans ce build : le client n'envoie
jamais `check_client_version`. Or la sequence tutoriel attend
`IsVersionAcceptable()`, alimente uniquement par `ProcessClientCheckVersion`.
Le serveur pousse donc `version_response` juste apres `login_response` : c'est
correct et indispensable (`[Front] FinalizeLoginResponse Login successful!`
puis `Front API Version match successful` dans `Player.log`).

### 3.2 Compte de clients dans `debug_info_update` (corrige le 22/10)

Le serveur annoncait `connected_client_count: 1` en dur, meme avec quatre
clients (salon 2v2 4/4, log du 23:04). Le champ est desormais calcule sur
`len(FRONTS)` sous `FRONTS_LOCK` et journalise :

```
[06:02:00]     debug_info_update : 2 client(s) connecte(s)
[06:02:00] >>> message_context { } debug_info_update { connected_client_count: 2 }
```

Verifie par `smoke_lan.py` (deux clients -> 2) et `test_patches.py`.

### 3.3 Ticket Steam absent

`login STEAM : ... ticket=0 octets` est normal ici :
`frontconfig-client.toml` contient `bypass_steam_auth = true`, et
SmartSteamEmu tourne avec l'App ID 480 (`steam_appid.txt` = `480`,
`config.xml` -> `AppId 480`). `Player.log` repetait
`SteamLoginAsync: Failed to Get Authentication ticket from Steam!` au login et
au chargement de carte ; cela n'empeche ni le login ni la partie. A revoir le
jour ou l'on teste le vrai matchmaking Steam / le nouvel App ID.

### 3.4 Requetes sans reponse dans `--unanswered`

`steam_login_request` (2) et `update_lobby_state_request` (3) apparaissent
sans reponse uniquement quand un client coupe son flux brutalement (arret de
script de test ou redemarrage serveur). Aucune requete du demarrage normal
n'est sans reponse.

### 3.5 Bruit client sans impact serveur

- `Party is null - ignoring lobby update response` : attendu en partie
  personnalisee (pas de groupe) ;
- `The referenced script (Unknown) on this Behaviour is missing!` : asset du
  client, deja present hors emulateur ;
- `Attempted to use the tailored ux tracking file reprocessing BEFORE account
  service setup was complete` : ordre interne du client, sans consequence.

## 4. Reste a faire sur cette pile

- refaire la meme chronologie sur un lancement **froid complet** (client
  relance, pas seulement reconnexion) apres les prochains changements ;
- verifier le meme dialogue avec `bypass_steam_auth = false` et l'App ID 480
  (ticket reel) ;
- couvrir les menus (voir `SUIVI_QA_FR.md`).
