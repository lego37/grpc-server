# 15 — Émulation des services backend (LOT-24)

**Identité** : `serveur/frontemu/backend_services.py` (Python 3.11, gRPC),
contrats `RGame.Generated` du build `37822`. Niveau : `prouvé` pour les
messages (protos générés) ; **`reconstruction`** pour la logique (le backend
retail n'est pas livré).

**Rôle** : fournir des **servicers gRPC** pour les services backend que le
client n'ouvre pas directement :
`AccountService`, `DataService`, `ExternalService`, `GameManagerService`,
`GameManagerInternalGameService`, `MatchmakingService`, `PartyService`,
`RewardService`.

**Frontière** : ce module **n'implémente pas** le serveur de jeu
(`GameService`, `Simulation`) ni `FrontService` (déjà dans `front_emu.py`).
Il ne remplace pas le backend retail : il fournit un **émulateur de
référence** partageant un `BackendState` en mémoire.

---

## 1. Cartographie

| Service | Enveloppe serveur → client | Fichier généré |
|---|---|---|
| `AccountService` | `AccountServerConsumer` → `AccountClientConsumer` | `account_server_pb_pb2*` |
| `DataService` | `DataServerConsumer` → `DataClientConsumer` | `data_server_pb_pb2*` |
| `ExternalService` | `ExternalServerConsumer` → `ExternalClientConsumer` | `external_server_pb_pb2*` |
| `GameManagerService` | `GameManagerServerConsumer` → `GameManagerClientConsumer` | `game_manager_server_pb_pb2*` |
| `GameManagerInternalGameService` | idem (internal) | `game_manager_server_pb_pb2*` |
| `MatchmakingService` | `MatchmakingServerConsumer` → `MatchmakingClientConsumer` | `matchmaking_server_pb_pb2*` |
| `PartyService` | `PartyServerConsumer` → `PartyClientConsumer` | `party_server_pb_pb2*` |
| `RewardService` | `RewardServerConsumer` → `RewardClientConsumer` | `reward_server_pb_pb2*` |

**État partagé** (`BackendState`) : `profile`, `decks`, `selected_deck`,
`rating` (`MatchmakingRating`, mmr 1500), `progression`, `feature_flags`,
`social`, `inventory` (`SteamItem`), `party`, `queue`, `games`.

**Amont / aval** : amont = `grpc`, `google.protobuf`, modules `gen/` ; aval =
`front_emu.py` (qui ajoute les servicers à son serveur) et les tests.

## 2. Flux d'exécution

Chaque RPC est un **flux bidirectionnel** `XxxConnection`. Le serveur :

```text
pour chaque enveloppe recue :
    (champ, payload) = premier champ message non vide (hors contexte)
    cible = <champ>_request -> <champ>_response (ou mapping special)
    reponse.<cible>.SetInParent()
    copie des champs de meme nom / meme type
    regles metier (profil, progression, inventaire, partie, ...)
    echo du message_context
    yield reponse
```

Cas speciaux : `join/leave_matchmaking_queue` → `matchmaking_update` ;
`force_matchmaking_batch` → `create_game_notification` ; `create_lobby_request`
→ `create_lobby_response` ; `end_of_game_request` → `end_of_game_response`
(progression + rating) ; `get_game_versions` → `get_game_versions_response`.

## 3. Dépendances

| Fonction | Dépend de | Produit |
|---|---|---|
| `BackendState.add_item` | `common_pb.SteamItem` | item d'inventaire (id, def, qty) |
| `AccountServicer` / `DataServicer` | `common_data_pb.ProfileData`, `PlayerProgression` | profil, decks, rating, flags |
| `ExternalServicer` | `SteamItem`, `RewardItemEntitlementList` | inventaire |
| `GameManagerServicer` | `GameConnectionInfo` | config de partie (adresse/port) |
| `MatchmakingServicer` | `MatchmakingQueueUpdate`, `CreateGameNotification` | file, partie créée |
| `PartyServicer` | `front_party_pb` | lobby, invitations |
| `RewardServicer` | `PlayerProgression`, `EndOfGameResponse` | récompenses/progression |

## 4. Points d'entrée

| Objectif | API |
|---|---|
| Démarrer un serveur backend dédié | `start_backend_server(port, state=None)` → `(server, bound)` |
| Ajouter à un serveur existant | `add_to_server(server, state)` |
| Lire/modifier l'état | `BackendState` (`profile`, `inventory`, `rating`, ...) |
| Charger un catalogue d'inventaire | `BackendState.load_inventory("steam_inventory.txt")` |
| Brancher le front | `front_emu.build_server` ajoute déjà les 8 servicers, amorce le profil et l'inventaire |
| Tester | [`smoke_backend_services.py`](../../../serveur/frontemu/smoke_backend_services.py) |

## 5. Contraintes

- **Le client ne se connecte pas** à ces services : il ouvre `front`, `game`,
  `discovery`. L'émulation sert au front, aux tests et aux extensions.
- **Backend retail absent** : la logique est une reconstruction ; seuls les
  messages sont prouvés.
- Les réponses vides doivent être marquées présentes (`SetInParent`) — sinon le
  client (`HasField`) ne les voit pas.
- `progression_data` de `EndOfGameResponse` est **répété** : utiliser `.add()`.
- Thread-safety : `BackendState.lock` protège l'inventaire/la file.
- gRPC : taille de message par défaut (4 Mo) ; le front monte à 64 Mo.

## 6. Exemples techniques

```python
import backend_services
state = backend_services.BackendState(address="127.0.0.1", port=7777)
state.profile.name = "Player"
server, port = backend_services.start_backend_server(0, state)
```

```python
# appel (test) : un flux, deux requetes
import data_server_pb_pb2 as data_pb, data_server_pb_pb2_grpc as data_grpc
stub = data_grpc.DataServiceStub(channel)
req = data_pb.DataServerConsumer()
req.profile_request.SetInParent()
out = list(stub.DataConnection(iter([req]), timeout=10))
assert out[0].HasField("profile_response")
```

## 7. Recette

```powershell
cd 'E:\Battle Aces (Beta)\work\serveur\frontemu'
python -u smoke_backend_services.py
# attendu : 9 lignes OK + "RESULTAT : 9/9 services verifies"
```

Le test démarre un serveur éphémère (`port=0`), sème un profil + un item, puis
appelle Account, Data, External, GameManager, Matchmaking, Party, Reward
(EndOfGame + Reconcile).

## 8. Preuves et état

| Affirmation | Preuve |
|---|---|
| Les 8 servicers répondent | `smoke_backend_services.py` → **9/9** |
| Intégration au front | `build_server` ajoute les servicers ; `bound 10159` |
| Amorçage réel | log FrontEmu : `backend: inventaire initialise (122 item(s))` |
| Appel réel sur 10148 | `DataService.Profile` → `LANPlayer` ; `ExternalService.GetInventory` → **122** items |
| Messages | descripteurs `*_server_pb_pb2` (build 37822) |
| État | **complet** (émulation de référence) |

**Limite** : le client retail n'ouvre que `front`/`game`/`discovery` ; il ne
contacte pas directement ces services. Le front monolithique répond au client,
et les servicers sont **joignables sur le même endpoint** avec un état amorcé
(profil, progression, inventaire), branchés et validés (LOT-27 :
[`16_multijoueur_validation.md`](16_multijoueur_validation.md)).