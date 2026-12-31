# Fonctionnement de FrontEmu

**Français** | [English](FONCTIONNEMENT_EN.md)

> Vue d'ensemble courte. Pour le détail message par message, voir
> [`README_FR.md`](README_FR.md) ; pour l'inventaire du protocole,
> `analysis/proto_inventory.md`. Ce document explique le fonctionnement, pas
> les secrets (identifiants, clés, tickets) : aucun n'est nécessaire pour le
> comprendre.

## 1. Rôle

FrontEmu remplace le backend du jeu : il fait croire au client qu'il parle aux
serveurs « front » et « partie » d'origine. Un seul processus Python, un seul
port (`10148` par défaut), trois services gRPC :

| Service | Flux | Rôle |
|---|---|---|
| `FrontService/FrontConnection` | bidi | login, profil, decks, matchmaking, salons, invitations |
| `DiscoveryService/DiscoveryConnection` | bidi | liste des environnements disponibles |
| `GameService/GameConnection` | bidi | entrée en partie, GameData, relais des entrées |

Les `.proto` ont été reconstruits depuis le binaire du client (`proto/`, code
généré dans `gen/`). Tout l'état vit **en mémoire** : pas de base de données,
pas de sauvegarde persistante ; un redémarrage repart des valeurs par défaut.

## 2. Vue d'ensemble

```text
Battle Aces
  │  FrontConnection : login, profil, matchmaking, salon
  ▼
FrontServicer ── process_front() ──> file de sortie de la connexion
  │                                  │
  │                                  └─ état global : CFG, FRONTS, LOBBIES, PARTY_OF
  │
  │  GameConnection : GameData + entrées de jeu
  ▼
GameServicer ── GameRoom : boucle lockstep 20 fps ──> tous les participants
```

`CFG` porte l'état de « compte » (nom, decks, progression, drapeaux de
déblocage, GameData préparé…). `GAME` est la partie en cours : **une seule à la
fois**, ce qui suffit au solo, au tutoriel et au LAN.

## 3. Démarrage

`main()` :

1. lit les options (`--port`, `--game-address`, `--replay`, `--feature-flags`,
   `--ai`, `--tls-cert`…) et remplit `CFG` ;
2. crée `GAME` (`GameRoom`) ;
3. construit le serveur gRPC (8 threads de travail par défaut), avec TLS
   optionnel ;
4. écoute et journalise chaque message.

## 4. Une connexion « front »

Chaque `FrontConnection` crée une `FrontSession` identifiée par son pair, avec
une **file de sortie** propre. Un thread lit les messages du client, un autre
envoie la file : c'est ce qui permet à un autre joueur de pousser un état de
salon vers cette connexion.

Le client envoie des `FrontServerConsumer` (un `oneof` par type de message).
`process_front()` teste le champ présent, construit la réponse
(`FrontClientConsumer`) et l'ajoute à la file. Un message inconnu est journalisé
avec `!!` et acquitté (`error = OK`) : le serveur ne plante pas.

Séquence typique au lancement :

| Ordre | Client → serveur | Effet |
|---|---|---|
| 1 | `steam_login_request` (ou login dev) | `login_response`, puis `version_response` et `debug_info_update` poussés par le serveur |
| 2 | `profile_request`, sauvegardes de decks | profil complet, acquittements |
| 3 | `get_game_versions` | version d'API de partie (32 pour ce build) |
| 4 | `join_matchmaking_queue` ou `create_lobby_request` | partie trouvée ou état du salon |
| 5 | ouverture de `GameConnection` | `joined_game` + GameData |

Le `version_response` est poussé **spontanément après le login** : dans ce
build, la vérification de version du client est du code mort, mais le tutoriel
attend malgré tout `IsVersionAcceptable`. Sans ce message, il resterait bloqué.

## 5. Compte et profil

`build_login_response()` fabrique une réponse complète à partir de `CFG` :
profil, decks, progression, saison, unités gratuites, droits, drapeaux de
serveur. Ensuite, les sauvegardes envoyées par le client (`save_decks`,
`save_selected_deck`…) mettent à jour `CFG` en mémoire.

Les **feature flags** décident de l'accès au didacticiel, aux modes 2v2 et aux
parties personnalisées. Ils sont modifiables au lancement
(`--feature-flags`, `--pg-wins`, `--pg-items`) et évoluent quand le client
termine un tutoriel. Le compte n'est pas écrit sur disque : au redémarrage, il
repart de la configuration du lanceur.

### Rang et insigne

Le client dessine l'**insigne de rang** depuis `MatchmakingRating.league`
(`common_pb.MatchmakingLeague` : `None 0`, `Iron 1`, `Bronze 2`, `Silver 3`,
`Gold 4`, `Platinum 5`, `Emerald 6`, `Diamond 7`, `Legend 8`), pas depuis
`mmr`. Servir une ligue fixe alors que la note évolue fait donc afficher un
badge qui ne correspond pas au rang — et fige ce comportement dans les
captures de référence.

`served_league()` déduit la ligue de la note via `LEAGUE_RATING_MIN` :

| Note minimale | Ligue |
|---:|---|
| 0 | Iron |
| 1500 | Bronze |
| 1700 | Silver |
| 1900 | Gold |
| 2100 | Platinum |
| 2300 | Emerald |
| 2500 | Diamond |
| 2700 | Legend |

Ces bornes sont une **reconstruction** : le ladder retail est calculé côté
serveur de jeu et n'est pas dans les assets extraits. Elles sont regroupées en
haut de `front_emu.py` (constante `LEAGUE_RATING_MIN`) pour être ajustées
facilement. `--league N` force une valeur (utile pour capturer un écran de
rang précis) ; `--league -1` (défaut) = déduite de `--rating`. Les commandes de
debug `set_external_rating` / `set_matchmaking_rating` / `clear_matchmaking_rating`
recalculent la ligue automatiquement (elles ne modifient que la note).

## 6. Matchmaking, salons et groupes

- **Matchmaking** : le serveur ne cherche pas de vrais adversaires. Il répond
  immédiatement « partie trouvée » et complète les armées avec l'IA du mode
  (1v1 : 1 IA ; 2v2 : 3 IA ; 1vAI : 1 IA ; 2vAI : 2 IA).
- **Partie personnalisée** : `create_lobby_request` crée un salon en mémoire.
  Un second client qui demande le même mode **rejoint automatiquement** le
  salon (pas besoin d'invitation Steam). Les actions (prêt, changement de
  mode, changement d'équipe/slot, exclusion, lancement) modifient l'état puis
  sont rediffusées aux membres.
- **Groupes** : invitations et chef de groupe sont suivis dans `PARTY_OF` ; la
  déconnexion du chef dissout le groupe et notifie les autres.
- Quand l'hôte lance, le serveur prépare un GameData pour **tous** les membres
  et envoie le même `create_game_response` à chacun.

## 7. D'où vient le GameData

Le client n'envoie pas la configuration de jeu : il ne fournit que le mode et
ses armées. FrontEmu construit le GameData à partir d'un **replay local**
(`.rep`), car un replay contient un GameData complet (entités, carte, actions
initiales).

- le témoin est choisi selon le nombre d'armées nécessaires (1v1 = 2, 2v2 = 4)
  puis mis en cache ;
- si le replay vient d'un autre build que le client, le contenu est fusionné
  avec la configuration locale du client (`client_game_config_*.pb`) pour ne
  pas référencer des unités inconnues ;
- les armées sont ensuite remplies avec les joueurs et leurs decks réels ;
- le tout est compressé en gzip dans `JoinedGame.game_data_encoded` ;
- une copie JSON + `.pb` est écrite dans `gamedata_dumps/`.

## 8. La partie : relais lockstep

`GameService` gère une `GameSession` par connexion (joueur humain ou hôte IA).
Le déroulement est :

1. `connect_request` → `connect_response` ;
2. `join_game` → `joined_game` avec le GameData ;
3. `ready_to_play` : le serveur attend tous les humains prévus et l'hôte IA
   (avec une grâce de 20 s), puis envoie `game_started` ;
4. boucle à **20 fps** : à chaque frame, le serveur récupère les
   `player_input` en attente de chaque session, les fusionne en un seul
   `InputActions` et le diffuse à tous ;
5. `end_of_game_request` : bilan enregistré dans `resultats/`.

Le serveur **ne simule pas la partie** : chaque client exécute sa simulation
locale en lockstep et le serveur ne fait que relayer les entrées. Il conserve
l'historique des trames pour rattraper une session qui arrive en retard.
L'IA n'est pas simulée côté serveur non plus : le serveur désigne un client
hôte (`ai_assignment_notification`), et ce client ouvre une seconde
`GameConnection` pour envoyer les entrées de l'IA.

## 9. Threads, état et journaux

- pool gRPC (8 threads) + un thread de lecture par connexion + un thread par
  partie + quelques timers ;
- structures partagées : `FRONTS`, `LOBBIES`, `PARTY_OF`, `GAME` ; les accès
  critiques passent par `FRONTS_LOCK`, `PARTIES_LOCK` et le verrou de
  `GameRoom` ;
- `front_emu.log` trace tout : `<<<` reçu, `>>>` envoyé, `>>>GAME` pour les
  trames, `!!` pour les anomalies ;
- sorties annexes : `gamedata_dumps/` (GameData servi) et `resultats/`
  (bilans de partie).

## 10. Limites volontaires

- une seule partie à la fois ;
- pas de base de données : tout redémarrage remet l'état à zéro ;
- matchmaking simulé, sans vrais joueurs distants ;
- pas d'authentification ni de TLS par défaut : c'est un serveur de
  développement/LAN, à ne pas exposer directement sur Internet ;
- ce document ne contient aucun secret : identifiants, tickets, clés et
  configuration de l'émulateur restent dans les fichiers locaux.
