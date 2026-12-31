# How FrontEmu works

[Français](FONCTIONNEMENT_FR.md) | **English**

> A short overview. For message-by-message details, see
> [`README_FR.md`](README_FR.md); for the protocol inventory, see
> `analysis/proto_inventory.md`. This document explains how the server works,
> not its secrets (credentials, keys, tickets): none are needed to understand
> it.

## 1. Purpose

FrontEmu replaces the game backend: it makes the client believe it is talking
to the original "front" and "game" servers. It is a single Python process
listening on one port (`10148` by default) and exposes three gRPC services:

| Service | Stream | Role |
|---|---|---|
| `FrontService/FrontConnection` | bidi | login, profile, decks, matchmaking, lobbies, invitations |
| `DiscoveryService/DiscoveryConnection` | bidi | list of available environments |
| `GameService/GameConnection` | bidi | joining a game, GameData, input relay |

The `.proto` files were reconstructed from the client binary (`proto/`,
generated code in `gen/`). All state lives **in memory**: no database, no
persistent save; a restart starts again from default values.

## 2. Overview

```text
Battle Aces
  │  FrontConnection: login, profile, matchmaking, lobby
  ▼
FrontServicer ── process_front() ──> connection output queue
  │                                  │
  │                                  └─ global state: CFG, FRONTS, LOBBIES, PARTY_OF
  │
  │  GameConnection: GameData + game inputs
  ▼
GameServicer ── GameRoom: 20 fps lockstep loop ──> all participants
```

`CFG` holds the "account" state (name, decks, progression, unlock flags,
prepared GameData, etc.). `GAME` is the current game: **only one at a time**,
which is enough for solo play, the tutorial and LAN.

## 3. Startup

`main()`:

1. reads the options (`--port`, `--game-address`, `--replay`, `--feature-flags`,
   `--ai`, `--tls-cert`, etc.) and fills `CFG`;
2. creates `GAME` (`GameRoom`);
3. builds the gRPC server (8 worker threads by default), with optional TLS;
4. listens and logs every message.

## 4. A "front" connection

Each `FrontConnection` creates a `FrontSession` identified by its peer, with its
own **output queue**. One thread reads messages from the client, another sends
the queue: this is what lets another player push a lobby update to that
connection.

The client sends `FrontServerConsumer` messages (a `oneof` per message type).
`process_front()` checks which field is present, builds the response
(`FrontClientConsumer`) and adds it to the queue. An unknown message is logged
with `!!` and acknowledged (`error = OK`): the server does not crash.

Typical startup sequence:

| Order | Client → server | Effect |
|---|---|---|
| 1 | `steam_login_request` (or dev login) | `login_response`, then `version_response` and `debug_info_update` pushed by the server |
| 2 | `profile_request`, deck saves | full profile, acknowledgements |
| 3 | `get_game_versions` | game API version (32 for this build) |
| 4 | `join_matchmaking_queue` or `create_lobby_request` | game found or lobby state |
| 5 | `GameConnection` opened | `joined_game` + GameData |

`version_response` is pushed **spontaneously after login**: in this build the
client's version check is dead code, but the tutorial still waits for
`IsVersionAcceptable`. Without this message it would remain stuck.

## 5. Account and profile

`build_login_response()` builds a complete response from `CFG`: profile, decks,
progression, season, free units, entitlements, server flags. Saves sent by the
client afterwards (`save_decks`, `save_selected_deck`, etc.) update `CFG` in
memory.

**Feature flags** control access to the tutorial, 2v2 modes and custom games.
They can be changed at startup (`--feature-flags`, `--pg-wins`, `--pg-items`)
and evolve when the client completes a tutorial. The account is not written to
disk: after a restart it starts again from the launcher configuration.

## 6. Matchmaking, lobbies and parties

- **Matchmaking**: the server does not look for real opponents. It immediately
  replies "game found" and fills the armies with the mode's AI (1v1: 1 AI;
  2v2: 3 AI; 1vAI: 1 AI; 2vAI: 2 AI).
- **Custom game**: `create_lobby_request` creates an in-memory lobby. A second
  client requesting the same mode **automatically joins** the lobby (no Steam
  invitation needed). Actions (ready, mode change, team/slot change, kick,
  start) update the state and are then broadcast to the members.
- **Parties**: invitations and party leader are tracked in `PARTY_OF`; when the
  leader disconnects, the party is disbanded and the other members are
  notified.
- When the host starts, the server prepares a GameData for **all** members and
  sends the same `create_game_response` to each of them.

## 7. Where the GameData comes from

The client does not send the game configuration: it only provides the mode and
its armies. FrontEmu builds the GameData from a **local replay** (`.rep`),
because a replay contains a complete GameData (entities, map, initial actions).

- the template is chosen according to the number of armies needed (1v1 = 2,
  2v2 = 4) and then cached;
- if the replay comes from a different build than the client, its content is
  merged with the client's local configuration (`client_game_config_*.pb`) so
  it does not reference unknown units;
- armies are then filled with the real players and their decks;
- the result is gzip-compressed in `JoinedGame.game_data_encoded`;
- a JSON + `.pb` copy is written to `gamedata_dumps/`.

## 8. The game: lockstep relay

`GameService` keeps one `GameSession` per connection (human player or AI host).
The flow is:

1. `connect_request` → `connect_response`;
2. `join_game` → `joined_game` with the GameData;
3. `ready_to_play`: the server waits for all expected humans and the AI host
   (with a 20 s grace period), then sends `game_started`;
4. **20 fps** loop: on each frame, the server collects pending `player_input`
   from every session, merges them into a single `InputActions` and broadcasts
   it to everyone;
5. `end_of_game_request`: summary saved to `resultats/`.

The server **does not simulate the game**: each client runs its own local
simulation in lockstep and the server only relays inputs. It keeps a history of
frames to catch up a session that arrives late. The AI is not simulated on the
server either: the server designates a client host
(`ai_assignment_notification`), and that client opens a second `GameConnection`
to send the AI inputs.

## 9. Threads, state and logs

- gRPC pool (8 threads) + one reader thread per connection + one thread per
  game + a few timers;
- shared structures: `FRONTS`, `LOBBIES`, `PARTY_OF`, `GAME`; critical accesses
  go through `FRONTS_LOCK`, `PARTIES_LOCK` and the `GameRoom` lock;
- `front_emu.log` traces everything: `<<<` received, `>>>` sent, `>>>GAME` for
  frames, `!!` for anomalies;
- additional outputs: `gamedata_dumps/` (served GameData) and `resultats/`
  (game summaries).

## 10. Deliberate limits

- one game at a time;
- no database: every restart resets the state;
- simulated matchmaking, with no real remote players;
- no authentication and no TLS by default: this is a development/LAN server,
  not to be exposed directly to the Internet;
- this document contains no secrets: credentials, tickets, keys and emulator
  configuration stay in local files.
