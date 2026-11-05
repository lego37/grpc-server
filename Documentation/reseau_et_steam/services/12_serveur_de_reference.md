# 12 — Serveur de référence (FrontEmu) : comportement et réimplémentation

**Niveau** : **observé** (serveur de test qui fait tourner le client retail) +
**prouvé** (protocole et champs).
**Sources** : `serveur/frontemu/front_emu.py` (référence exécutable),
[`01_front_service.md`](01_front_service.md) … [`11_reward_service.md`](11_reward_service.md).

**But** : documenter **comment écrire un serveur** qui reproduit le
fonctionnement observé (front + discovery + partie lockstep), handler par
handler, avec l'état, les champs et les pièges.

---

## 1. Cartographie

FrontEmu implémente **trois** services gRPC sur le même port :

| Service | Classe | Rôle |
|---|---|---|
| `FrontService` | `FrontServicer.FrontConnection` | session, login, profil, decks, matchmaking, lobby |
| `DiscoveryService` | `DiscoveryServicer.DiscoveryConnection` | environnements |
| `GameService` | `GameServicer.GameConnection` | partie lockstep |

Architecture réelle (vérifiée dans le binaire) :

```text
client --FrontConnection--> front (session durable)
client --GameConnection--> serveur de partie (1 connexion par participant)
  connect_request -> connect_response
  join_game       -> joined_game { game_data_encoded = gzip(GameData) }
  ready_to_play   -> game_started
  boucle serveur  -> input_actions_encoded (protobuf BRUT, 20 fps)
  end_of_game_request -> end_of_game_response
```

> **La simulation tourne chez le client.** Le serveur ne simule pas : il
> **relaie** les actions de tous les participants à tous (lockstep). C'est ce
> qui rend le multijoueur LAN possible sans backend Uncapped.

---

## 2. Boucle `FrontConnection`

```python
def FrontConnection(self, request_iterator, context):
    peer = next_conn_key(context.peer())
    sess = FrontSession(peer)
    FRONTS[peer] = sess
    # lecture dans un THREAD pour pouvoir pousser les messages des AUTRES clients
    threading.Thread(target=reader, daemon=True).start()
    while True:
        r = sess.out.get()          # file de sortie
        if r is None: break
        yield r
    front_disconnected(CFG, peer)
```

- `reader` : `for msg in request_iterator: for r in process_front(msg, CFG, peer): sess.out.put(r)`.
- La file `out` permet le **push** (version_response, notifications) même si
  aucun message entrant n'est en cours.
- À la fermeture : `sess.closed = True`, `sess.out.put(None)`.

`process_front` (dispatch) couvre les cas de
[`01_front_service.md`](01_front_service.md) §3.1. Chaque cas lit
`msg.<champ>`, construit le `FrontClientConsumer` avec `message_context` copié,
puis `sess.out.put(r)`.

### 2.1 Dispatch `process_front` — 30 branches (ordre observé)

| Reçu | Réponse(s) émise(s)/poussée(s) |
|---|---|
| `check_client_version` | `version_response` |
| `get_filtered_environments` | `filtered_environments_response` |
| `steam_login_request` | `login_response`, `version_response`, `debug_info_update` |
| `profile_request` | `profile_response` |
| `debug_command_notification` | `profile_response` |
| `save_decks_request` | `save_decks_response` |
| `save_deck_request` | `save_deck_response` |
| `save_selected_deck_request` | `save_deck_response` |
| `update_deck` | (traité, sans réponse dédiée) |
| `get_game_versions` | `get_game_versions_response` |
| `create_game_request` | `create_game_response` |
| `join_matchmaking_queue` | `matchmaking_queue_update`, `matchmaking_game_found_notification` |
| `leave_matchmaking_queue` | `matchmaking_queue_update` |
| `create_lobby_request` | `create_lobby_response` |
| `update_lobby_state_request` | `update_lobby_state_response`, `lobby_closed_notification` (push) |
| `clear_last_game_conn_info_request` | `clear_last_game_conn_info_response` |
| `validate_judge_login_request` | `validate_judge_login_response` |
| `judge_pay_request` | `judge_pay_response` |
| `reconcile_progression_request` | `reconcile_progression_response` |
| `save_cosmetic_loadout_request` | (traité) |
| `invite_player_to_party_request` | `invite_player_to_party_response`, `party_invite_request_notification` |
| `cancel_invite_to_party_request` | `cancel_invite_to_party_response`, `party_invite_update_notification` |
| `party_invite_reply_request` | `party_invite_reply_response`, `party_invite_update_notification` |
| `disband_party_notification` | (traité) |
| `update_in_game_status_notification` | `matchmaking_queue_update` |
| `sent_rich_presence_join_request_notification` | (traité) |
| `tutorial_part_complete_notification` | (traité) |
| `survey_1_criteria_met_notification` | (traité) |
| `report_pay_notification` | (traité) |
| `bi_client_telemetry_notification` | (traité) |

> 30 branches dans le serveur de référence ; les 2 cas restants de l'enveloppe
> (tags 10–41) ne sont pas exercés par ce montage. Chaque réponse reprend le
> `message_context` du message reçu.

---

## 3. État de partie (`GameSession` / `GameRoom`)

### 3.1 `GameSession` (une connexion = un participant)

| Champ | Rôle |
|---|---|
| `out` | `queue.Queue<GameClientConsumer>` |
| `player_handle` | `PlayerGameHandle` du `connect_request` |
| `game_handle` | `GameHandle` du `join_game` |
| `pending` | `InputAction[]` reçues, publiées à la frame suivante |
| `ready`, `started`, `closed`, `is_ai` | drapeaux |
| `n_frames` | compteur de frames envoyées |
| `ai_seq` | dernier `sequence_id` d'assignation IA |
| `ctx` | dernier `message_context` (réutilisé pour les envois diffusés) |

`take_pending()` : retire et retourne les actions en attente.

### 3.2 `GameRoom`

| Champ | Rôle |
|---|---|
| `sessions` | participants |
| `frame` | numéro de frame courant |
| `history` | trames `InputActions` sérialisées déjà publiées (rattrapage) |
| `expected_humans` | humains attendus avant démarrage (0 = tous les prêts) |
| `ai_lost` | hôte IA déconnecté avant la frame 0 |
| `start_timer` | timer de démarrage différé / grâce IA |
| `started` | partie lancée |

---

## 4. `process_game` — dispatch des messages de partie

| Message reçu | Traitement serveur |
|---|---|
| `connect_request` | copie `player_handle` ; si `ai_player_conn_info`, marque `is_ai` ; répond `connect_response`. |
| `join_game` | copie `game_handle` ; `reset_if_empty()` si non-reconnexion ; construit `JoinedGame` (`server_state = 0` = WAITING_TO_START, `game_connection_info`, `game_data_encoded = gzip(GameData)`) ; `GAME.add(s)` ; `refresh_ai_assign()` ; `send_ai_assignments()`. |
| `ready_to_play` | si `GAME.started` : `attach_late_session(s)` (renvoie `game_started` + les trames de `history`) ; sinon `s.ready = true`, `GAME.maybe_start()`. |
| `player_input` | ajoute chaque `InputAction` à `s.pending` (correctif FTUE optionnel). |
| `debug_change_game_instance_speed` | journalise `frames_per_second`/`game_speed`. |
| `leave_game` | répond `left_game`. |
| `end_game` | journalise. |
| `end_of_game_request` | construit `EndOfGameResponse` (progression + ratings + `feature_flags` + `winning_alliance_id` + `game_mode`). |

### 4.1 `join_game` — extrait

```python
jg = GameClientConsumer()
jg.message_context.CopyFrom(ctx)
jg.game_handle.CopyFrom(s.game_handle)
jg.player_handle.CopyFrom(s.player_handle)
jg.server_state = 0                    # WAITING_TO_START
jg.spectator = bool(jgi.spectator)
jg.reconnected = bool(jgi.reconnecting)
jg.game_connection_info.CopyFrom(game_connection_info(CFG, name, steam_id))
jg.game_data_encoded = CFG.game_data_gz      # gzip(GameData)
```

### 4.2 `end_of_game_request` — extrait

```python
r = common_pb.EndOfGameResponse()
r.progression.CopyFrom(profile.progression)          # sinon progression vide
for src in (rating_1v1, rating_2v2, rating_2vAI):
    if src.ByteSize(): r.player_ratings.add().CopyFrom(src)
r.feature_flags = CFG.feature_flags
r.winning_alliance_id = eo.winning_alliance_id
r.game_mode = eo.game_mode or game_data.game_config.game_mode
emit("end_of_game_response", r)
```

> Le client n'envoie **pas** `game_mode` dans `end_of_game_request` : sans
> reprise depuis le `GameData`, l'écran de résultat affiche `MODE_NONE`.

---

## 5. Démarrage et boucle lockstep

### 5.1 `maybe_start`

```text
si started: return
si humain "waiting": attendre (le sim ne doit pas démarrer sans lui)
si IA "waiting":
    si ai_lost: démarrer tout de suite (rattrapage à la reconnexion)
    sinon: attendre ai_grace_ms (timer), puis démarrer
sinon: schedule_start(start_delay_ms) -> broadcast_started()
```

### 5.2 `broadcast_started`

```text
pour chaque session prête et non démarrée:
    envoie game_started { game_handle, server_state = 1 (SIMULATING) }
    s.started = true
start()
```

### 5.3 `_run` — 20 fps

```python
fps = 20 ; dt = 1/fps
while not stop:
    frame = self.frame ; self.frame += 1
    sessions = [s for s in sessions if not s.closed and s.ready and s.started]
    ia = InputActions()
    ia.game_frame = frame
    ia.debug_frames_per_second = fps
    ia.debug_game_time_step_ms = 50
    ia.debug_game_speed = 1.0                 # OBLIGATOIRE (sinon TimeScale 0)
    for s in sessions:
        for a in s.take_pending():
            ia.player_input_actions.add().CopyFrom(...)
    raw = ia.SerializeToString()
    self.history.append(raw)
    for s in sessions:
        wrapper.input_actions_encoded.input_actions = raw   # protobuf BRUT
        s.out.put(wrapper)
```

**Pièges prouvés** :
- `input_actions_encoded.input_actions` = **protobuf brut**, pas gzip (sinon
  `Protocol message contained a tag with an invalid wire type`).
- `debug_game_speed = 1.0` à **chaque** frame, sinon l'horloge de présentation
  passe à 0 et les animations se figent.
- Ne pas envoyer de trame à une session qui n'a pas encore reçu `game_started`.

### 5.4 `attach_late_session` / `history`

Une session qui arrive après le démarrage reçoit `game_started` **puis** les
trames de `history` (0..N), sinon elle rate les `create_entity` du début.

---

## 6. IA — le serveur désigne un hôte, il ne simule pas

```text
ai_armies(GameData) = armées avec ai_profile_id
send_ai_assignments(session humaine):
  pour chaque armée IA:
      ai_player_game_handle, army_id, sequence_id
      -> ai_assignment_notification
```

Le client humain, à réception, appelle `OnAddAI` et ouvre une **2e
`GameConnection`** avec `connect_request.ai_player_conn_info` pour envoyer les
entrées de l'IA. Sans cela, l'armée IA n'a aucun joueur connecté et le
didacticiel reste bloqué.

`sequence_id` est incrémenté ; `--ai` / `--no-ai` forcent l'assignation.

---

## 7. Points d'entrée pour écrire le serveur

1. **Front** : implémenter `FrontConnection` (flux duplex) et les 32 cas de
   `FrontServerConsumer`.
2. **Game** : implémenter `GameConnection` (état `GameSession` + `GameRoom`).
3. **Données** : servir un `GameData` valide (gzip) — le plus simple est de
   partir d'un `.rep` ou d'un `GameData` de référence.
4. **Lockstep** : boucle 20 fps, `InputActions` brutes, `debug_game_speed=1`.
5. **IA** : `ai_assignment_notification` vers un client hôte.

---

## 8. Contraintes

1. **Un seul `GameRoom`** suffit pour le FTUE/LAN ; pour du matchmaking, un
   `GameRoom` par partie.
2. **Lockstep** : toutes les entrées sont diffusées à tous, y compris l'IA.
3. **Pas de TLS** (HTTP/2 clair) ; `grpc.max_{receive,send}_message_length` à
   64 Mo pour les gros `GameData`.
4. **Le serveur ne simule pas** : aucune autorité sur l'état, seulement le
   relais et la progression de fin de partie.

---

## 9. Exemples techniques (réimplémentation minimale)

### 9.1 Python (gRPC)

```python
class GameServicer(game_grpc.GameServiceServicer):
    def GameConnection(self, request_iterator, context):
        s = GameSession(context.peer())
        threading.Thread(target=lambda: [process_game(m, s) for m in request_iterator],
                         daemon=True).start()
        while True:
            m = s.out.get()
            if m is None: break
            yield m
```

### 9.2 C# (Grpc.Core)

```csharp
public override async Task GameConnection(
    IAsyncStreamReader<GameServerConsumer> requestStream,
    IServerStreamWriter<GameClientConsumer> responseStream,
    ServerCallContext context)
{
    var session = new GameSession(context.Peer);
    var reader = Task.Run(async () => {
        await foreach (var msg in requestStream.ReadAllAsync())
            ProcessGame(msg, session);
    });
    await foreach (var outMsg in session.Out.ReadAllAsync())
        await responseStream.WriteAsync(outMsg);
    await reader;
}
```

---

## 10. Preuves

| Affirmation | Preuve |
|---|---|
| Trois services sur un port | `build_server` (`front_emu.py`) |
| `game_data_encoded = gzip` | commentaire + `join_game` |
| frames brutes 20 fps | `_run` (`ia.SerializeToString`, `debug_game_speed = 1.0`) |
| IA désignée par notification | `send_ai_assignments` |
| `EndOfGameResponse` | `process_game` branche `end_of_game_request` |

```powershell
Select-String -Path 'serveur\frontemu\front_emu.py' -Pattern 'def (FrontConnection|GameConnection|process_front|process_game|maybe_start|_run)'
```