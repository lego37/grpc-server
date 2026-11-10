# Contrats opérationnels des 11 services

**Rôle** : répondre, service par service, aux questions qu'on se pose quand on
doit coder un serveur : qui ouvre le flux, quand, quel message envoyer, avec
quels champs, quelle réponse produire, dans quel ordre, et ce qui se passe en
cas d'erreur.

Cette documentation **complète** :

- [`../rgame_generated/05_services_serveur_et_bi.md`](../rgame_generated/05_services_serveur_et_bi.md),
  qui inventorie les enveloppes et les champs ;
- [`../rgame_generated/01_modele_des_echanges.md`](../rgame_generated/01_modele_des_echanges.md),
  qui décrit le modèle gRPC, `MessageContext` et les erreurs ;
- [`../04_contrats_front.md`](../04_contrats_front.md) et
  [`../05_contrats_game_et_discovery.md`](../05_contrats_game_et_discovery.md),
  qui décrivent le comportement observé du client retail.

Elle ne remplace pas les annexes exhaustives : pour la liste complète des
champs d'un message, voir
[`../rgame_generated/annexes/`](../rgame_generated/annexes/README.md).

---

## 1. Comment lire une fiche

Chaque fiche suit le même plan :

1. **Rôle et frontière** : ce que le service possède, ce qu'il ne possède pas.
2. **Qui ouvre le flux** : l'appelant, le moment, le propriétaire de l'autre
   bout.
3. **Enveloppe** : les tags utiles et les pièges de direction.
4. **Séquence de référence** : l'ordre minimal des messages.
5. **Contrat des messages** : pour chaque requête, les champs à remplir, la
   réponse à produire, les champs à recopier.
6. **Erreurs et cas limites** : ce qu'il faut refuser, ignorer ou acquitter.
7. **Minimum implémentable** : le plus petit serveur qui ne bloque pas le
   client ou l'appelant.
8. **Exemple de payload** : un message protobuf en texte, prêt à adapter.
9. **Preuves et limites** : ce qui est prouvé, observé, inféré ou reconstruit.

Les niveaux de preuve sont ceux du reste du dépôt :

| Niveau | Signification |
|---|---|
| **prouvé** | lu dans le C# généré : tag, type, `oneof`, enum, service |
| **observé** | constaté dans FrontEmu, un journal ou une capture |
| **inféré** | déduit des noms, des directions et de la topologie, sans capture |
| **reconstruction** | code du projet, pas le build retail |

Quand une fiche dit « le front appelle… », c'est une **limite de
topologie**, pas une capture réseau du backend retail. Les trames client →
front et client → jeu, elles, sont observées.

---

## 2. Les trois façons de déployer

### 2.1 Monolithe (FrontEmu actuel)

Un seul processus expose `FrontService`, `GameService` et éventuellement
`DiscoveryService`. Il traite localement le login, le profil, les decks, la
file, la partie et la fin de partie. Les neuf autres services ne sont pas
exposés.

C'est le mode le plus simple et celui qui fonctionne déjà. Il est **suffisant**
pour le client retail tant que le monoligne fabrique lui-même les réponses
attendues, notamment `CommonPb.EndOfGameResponse`.

### 2.2 Backend découpé

Le front expose `FrontService` et délègue :

- l'identité et la session à `AccountService` ;
- la persistance à `DataService` ;
- Steam, le juge, les sondages et les liens sociaux à `ExternalService` ;
- les invitations et lobbies à `PartyService` ;
- la file à `MatchmakingService` ;
- la création d'instance à `GameManagerService` ;
- la progression et les récompenses à `RewardService`.

Le serveur de jeu expose `GameService` et parle à
`GameManagerInternalGameService` et à `RewardService`.

C'est la topologie « propre », mais elle n'a **pas** été capturée en
fonctionnement. Les fiches indiquent les responsabilités et les messages ; elles
ne prétendent pas que le retail ouvre exactement ces flux dans cet ordre.

### 2.3 Hybride

Le front garde le login et les réponses critiques, mais délègue une partie,
par exemple `RewardService` pour la progression et `ExternalService` pour
Steam. C'est le mode recommandé pour ajouter `RewardService` sans réécrire le
front : le front continue à répondre au client, mais il appelle Reward pour
calculer la progression et convertit le résultat.

---

## 3. Catalogue

| # | Service | RPC | Appelé par | Quand | Fiche |
|---:|---|---|---|---|---|
| 1 | `FrontService` | `FrontConnection` | client retail | à l'ouverture du menu, reste ouvert | [`01_front_service.md`](01_front_service.md) |
| 2 | `GameService` | `GameConnection` | client retail, hôte IA | à l'entrée en partie, une connexion par partie | [`02_game_service.md`](02_game_service.md) |
| 3 | `AccountService` | `AccountConnection` | front | login, profil, decks, notes, progression, verrous | [`03_account_service.md`](03_account_service.md) |
| 4 | `DataService` | `DataConnection` | front, éventuellement Account | persistance, profils Steam, social | [`04_data_service.md`](04_data_service.md) |
| 5 | `DiscoveryService` | `DiscoveryConnection` | client ou front | découverte des environnements | [`05_discovery_service.md`](05_discovery_service.md) |
| 6 | `ExternalService` | `ExternalConnection` | front | Steam, A/B, juge, social, sondages | [`06_external_service.md`](06_external_service.md) |
| 7 | `GameManagerService` | `GameManagerConnection` | front, matchmaking | création et version de partie | [`07_game_manager_service.md`](07_game_manager_service.md) |
| 8 | `GameManagerInternalGameService` | `GameManagerInternalGameConnection` | serveur de jeu | enregistrement, configuration, arrêt | [`08_game_manager_internal_game_service.md`](08_game_manager_internal_game_service.md) |
| 9 | `MatchmakingService` | `MatchmakingConnection` | front | entrée/sortie de file, formation du match | [`09_matchmaking_service.md`](09_matchmaking_service.md) |
| 10 | `PartyService` | `PartyConnection` | front | invitations, groupe, lobby, inventaire | [`10_party_service.md`](10_party_service.md) |
| 11 | `RewardService` | `RewardConnection` | front et/ou serveur de jeu | fin de partie, réconciliation, événement périodique | [`11_reward_service.md`](11_reward_service.md) |
| 11b | RewardService (implémentation) | — | FrontEmu | XP quêtes, notes, idempotence, persistance | [`12_reward_service_mise_en_oeuvre.md`](12_reward_service_mise_en_oeuvre.md) |
| — | **Serveur de référence** | FrontEmu (`FrontConnection` + `GameConnection` + discovery) | — | implémentation de test complète | [`12_serveur_de_reference.md`](12_serveur_de_reference.md) |

Le client retail n'ouvre **que** `FrontConnection` et `GameConnection`. Les
autres services sont des flux backend. Si votre serveur est un monolithe, vous
n'avez pas besoin de les exposer ; si vous les exposez, le client ne les
appellera pas directement.

---

## 4. Séquences de bout en bout

### 4.1 Login

```text
client                         front                    account/data/external/reward
  |                              |                              |
  |-- FrontConnection ---------->|                              |
  |-- steam_login_request ------>|                              |
  |                              |-- External 10 SteamAuth ---->|
  |                              |<-- SteamLoginResponseData ---|
  |                              |-- Account 10 StartSession -->|
  |                              |<-- StartSessionResponse -----|
  |                              |-- Reward 12 ServiceEvent --->|
  |                              |<-- ServiceEventResponse -----|
  |<-- login_response -----------|                              |
  |<-- version_response ---------|  (push, cf. 04_contrats_front)|
  |<-- debug_info_update --------|                              |
  |-- profile_request ---------->|-- Account 11 Profile ------->|
  |<-- profile_response ---------|<-- ProfileResponse ----------|
```

Le client n'envoie **pas** `check_client_version` dans ce build : le front doit
pousser `version_response` de sa propre initiative pour que
`IsVersionAcceptable()` passe. C'est observé et documenté dans
[`../04_contrats_front.md`](../04_contrats_front.md).

### 4.2 Entrée en file et création de partie

```text
client                         front                 matchmaking        game manager
  |-- join_matchmaking_queue -->|                        |                   |
  |                              |-- 10 JoinQueue ------>|                   |
  |<-- matchmaking_queue_update -|<-- 10 QueueUpdate ----|                   |
  |                              |-- 15 CreateGameReq -->|                   |
  |                              |                        |-- 10 CreateGame ->|
  |                              |                        |<-- 11 Response ---|
  |<-- matchmaking_game_found ---|<-- 12 CreateGameNotif-|                   |
  |                              |                        |                   |
  |-- GameConnection vers l'adresse/port de created_game --------------------->|
```

Variante mono-processus observée dans FrontEmu : le front envoie directement
`matchmaking_queue_update` puis `matchmaking_game_found_notification`, sans
appeler Matchmaking ni GameManager.

### 4.3 Partie

```text
client                         serveur de jeu
  |-- connect_request --------->|
  |<-- connect_response --------|
  |-- join_game --------------->|
  |<-- joined_game (GameData gzip)|
  |<-- ai_assignment_notification (si IA)
  |-- ready_to_play ----------->|
  |<-- game_started ------------|
  |-- player_input ------------>|
  |<-- input_actions_encoded ---|
  |<-- game_ended --------------|
  |-- end_of_game_request ----->|
  |<-- end_of_game_response ----|
```

`joined_game.game_data_encoded` est un `GamePb.GameData` **gzippé**.
`input_actions_encoded.input_actions` est du protobuf brut, pas du gzip.

### 4.4 Fin de partie avec RewardService

```text
serveur de jeu / front          reward service
  |-- 10 EndOfGameRequest ----->|
  |<-- 10 EndOfGameResponse ----|
  |                             |
  | conversion PlayerProgressionData -> CommonPb.EndOfGameResponse
  |-- GameClientConsumer 17 ----> client
```

Le client ne reçoit jamais `RewardPb.EndOfGameResponse` : il reçoit
`CommonPb.EndOfGameResponse` au tag 17 de `GameClientConsumer`. La conversion
est détaillée dans [`11_reward_service.md`](11_reward_service.md).

### 4.5 Réconciliation de progression

```text
client                         front                    reward
  |-- 36 ReconcileProgression ->|                        |
  |                              |-- 11 ReconcileReq ---->|
  |                              |<-- 11 ReconcileResp ---|
  |<-- 34 ReconcileResponse ----|  (même type CommonPb)
```

`CommonPb.ReconcileProgressionRequest` et `Response` sont **les mêmes types**
des deux côtés. La conversion est donc un simple recopiage.

### 4.6 Événement périodique

```text
front                          reward
  |-- 12 ServiceEventRequest -->|
  |<-- 12 ServiceEventResponse -|
  |                             |
  |-- FrontClientConsumer 33 ServiceEventNotification --> client
  |   (ou intégration dans LoginResponse)
```

`FrontPb.ServiceEventNotification` a exactement les six mêmes champs que
`RewardPb.ServiceEventResponse`. La copie est directe.

---

## 5. Routage client → backend

Quand le front reçoit un message de `FrontServerConsumer`, voici le service
backend qui peut le traiter. Les tags de gauche sont ceux du front ; les tags
de droite sont ceux du service indiqué.

| Tag front | Message client | Backend | Tag backend | Réponse à renvoyer au client |
|---:|---|---|---:|---|
| 10 | `CheckClientVersion` | local | — | `version_response` (10) |
| 11 | `GetFilteredEnvironments` | local / Discovery | 4 | `filtered_environments_response` (11) |
| 12 | `SteamLoginRequest` | External puis Account | 10 puis 10 | `login_response` (12) |
| 13 | `UpdateDeck` | local / Account | 14 | aucune réponse dédiée |
| 14 | `JoinMatchmakingQueue` | Matchmaking | 10 | `matchmaking_queue_update` (14) |
| 15 | `LeaveMatchmakingQueue` | Matchmaking | 11 | `matchmaking_queue_update` (14) |
| 17 | `CreateGameRequest` | GameManager | 10 | `create_game_response` (15) |
| 18 | `ForceMatchmakingBatch` | Matchmaking | 12 | aucun |
| 19 | `UpdateInGameStatusNotification` | local / Party | — | aucun |
| 20 | `ProfileRequest` | Account / Data | 11 / 12 | `profile_response` (17) |
| 21 | `SaveDecksRequest` | Account / Data | 12 / 14 | `save_decks_response` (18) |
| 22 | `GetGameVersions` | GameManager | 11 | `get_game_versions_response` (19) |
| 23 | `InvitePlayerToPartyRequest` | Party | 10 | `invite_player_to_party_response` (21) |
| 24 | `CancelInviteToPartyRequest` | Party | 11 | `cancel_invite_to_party_response` (22) |
| 25 | `PartyInviteReplyRequest` | Party | 12 | `party_invite_reply_response` (25) |
| 26 | `JoinMatchmakingQueueAsParty` | Party puis Matchmaking | 13 | `matchmaking_queue_update` (14) |
| 27 | `DisbandPartyNotification` | Party | 14 | `party_disbanded_notification` (26) |
| 28 | `SaveDeckRequest` | Account / Data | 14 / 16 | `save_deck_response` (27) |
| 29 | `SaveSelectedDeckRequest` | Account / Data | 15 / 17 | aucune réponse dédiée |
| 30 | `SentRichPresenceJoinRequestNotification` | Party | 10 | invitation |
| 31 | `BiClientTelemetryNotification` | collecteur BI | — | aucun |
| 32 | `DebugCommandNotification` | local / debug | — | éventuellement `profile_response` |
| 33 | `CreateLobbyRequest` | Party | 19 | `create_lobby_response` (29) |
| 34 | `UpdateLobbyStateRequest` | Party | 20 | `update_lobby_state_response` (30) |
| 35 | `TutorialPartCompleteNotification` | local / Account | — | aucun |
| 36 | `ReconcileProgressionRequest` | Reward | 11 | `reconcile_progression_response` (34) |
| 37 | `SaveCosmeticLoadoutRequest` | Account / Data | 27 / 29 | `save_cosmetic_loadout_request` (36) |
| 38 | `ClearLastGameConnInfoRequest` | Account / Data | 28 / 30 | `clear_last_game_conn_info_response` (37) |
| 39 | `ValidateJudgeLoginRequest` | External | 16 | `validate_judge_login_response` (38) |
| 40 | `JudgePayRequest` | External | 18 | `judge_pay_response` (39) |
| 41 | `ReportPayNotification` | External | 19 | aucun |
| 42 | `Survey1CriteriaMetNotification` | External | 23 | aucun |

Les numéros de tag front sont ceux de `FrontServerConsumer` ; les numéros
backend sont ceux de l'enveloppe du service indiqué. Un même numéro peut
désigner des messages différents selon le service : toujours vérifier
l'enveloppe.

---

## 6. Règles communes à tous les services

1. **Un flux par service, pas un RPC par action.** Le client ouvre
   `XxxConnection` et écrit des messages ; le serveur répond dans le même
   flux.
2. **Recopier `message_context.id`** dans chaque réponse. C'est le seul
   corrélateur fiable. Recopier aussi `metadata` si on veut faciliter le
   diagnostic.
3. **`message_context` est hors `oneof`.** Un message qui ne porte que lui est
   valide et ne doit déclencher aucun traitement.
4. **`error` est une enum**, pas un message. `0` = `Ok`. Les valeurs utiles :
   `Timeout` (1), `GeneralFailure` (2), `Backoff` (3), `UnderMaintenance` (4),
   `ServiceDraining` (5), `DataLocked` (6), `ConnectionIdle` (7),
   `DuplicateLogin` (8).
5. **Une requête, une réponse.** Si le message attend une réponse, envoyer
   exactement un message du bon tag avec le même `id`. Ne pas répondre deux
   fois, ne pas répondre avec un autre tag « au cas où ».
6. **Les notifications n'attendent pas de réponse.** `EndSessionNotification`,
   `DisbandPartyNotification`, `ReportPayNotification`,
   `UpdateInGameStatusNotification`, `TutorialPartCompleteNotification`,
   `BiClientTelemetryNotification` et les `*Notification` de partie sont des
   notifications : les acquitter implicitement, pas les traiter comme des
   requêtes.
7. **Ne pas confondre `LoginError` et `Error`.** `DataPb.LoginError` est un
   champ de `DataPb.StartSessionResponse` ; `CommonPb.Error` est l'enum de
   l'enveloppe. Les deux peuvent coexister.
8. **Les trous de tags sont normatifs.** Un tag absent ne doit pas être
   réutilisé pour un autre sens.
9. **Les champs de debug ne vont pas en production.** `time_travel_*`,
   `force_*`, `DebugCommand*`, `ForceMatchmakingBatch` doivent être ignorés ou
   refusés.
10. **Idempotence.** Les sauvegardes doivent être idempotentes. Pour Steam,
    `steam_request_id` est la clé d'idempotence : deux appels avec le même ID
    ne doivent pas créditer deux fois.

---

## 7. Squelette générique

Le même squelette marche pour les onze services. Exemple Python avec les
modules générés de `serveur/frontemu_correction_test/gen/` :

```python
import grpc
import reward_server_pb_pb2 as reward_pb
import reward_server_pb_pb2_grpc as reward_grpc


class RewardServicer(reward_grpc.RewardServiceServicer):
    def RewardConnection(self, request_iterator, context):
        for req in request_iterator:
            if req.HasField("message_context"):
                ctx = req.message_context
            else:
                ctx = reward_pb.common_pb_pb2.MessageContext()

            out = reward_pb.RewardClientConsumer()
            out.message_context.CopyFrom(ctx)

            if req.HasField("end_of_game_request"):
                out.end_of_game_response.CopyFrom(
                    self.handle_end_of_game(req.end_of_game_request)
                )
            elif req.HasField("reconcile_progression_request"):
                out.reconcile_progression_response.CopyFrom(
                    self.handle_reconcile(req.reconcile_progression_request)
                )
            elif req.HasField("service_event_request"):
                out.service_event_response.CopyFrom(
                    self.handle_service_event(req.service_event_request)
                )
            else:
                # message_context seul, experiments, ou cas inconnu
                continue

            yield out
```

Deux points importants :

- ne **pas** répondre aux messages qui n'ont pas de cas de charge utile ;
- ne **pas** fermer le flux après une réponse : il doit rester ouvert pour
  les requêtes suivantes.

---

## 8. Erreurs et reprise

| Situation | Réponse recommandée |
|---|---|
| requête valide, résultat vide | réponse vide du bon tag, `error` absent (donc `Ok`) |
| joueur inconnu | `error = GeneralFailure` ou `player_specific_error` si le message en a un |
| données verrouillées | `error = DataLocked` |
| doublon de login | `error = DuplicateLogin` |
| service en maintenance | `error = UnderMaintenance` |
| service qui s'arrête | `error = ServiceDraining` |
| requête trop ancienne / timeout | `error = Timeout` |
| opération à réessayer | `error = Backoff` |
| message de debug en production | ignorer, ou `error = GeneralFailure` |

Ne jamais envoyer **à la fois** `error != Ok` et une charge utile complète :
le client peut appliquer la charge utile malgré l'erreur. Choisir l'un ou
l'autre.

Pour un flux backend, une erreur ponctuelle ne doit pas fermer le flux. Le
flux ne se ferme que si le pair disparaît, si le service s'arrête, ou si le
protocole l'exige.

---

## 9. Limites

- L'ordre exact des appels backend du retail : aucune capture des flux
  `Account`, `Data`, `Party`, `Matchmaking`, `Reward`, `External`,
  `GameManager`.
- Le propriétaire exact de `RewardConnection` en fin de partie : le serveur de
  jeu ou le front. Les deux ont le `EndOfGameRequest` à portée de main ; la
  fiche Reward décrit les deux montages.
- La frontière exacte entre `AccountService` (autorité de session) et
  `DataService` (persistance). Les deux exposent presque les mêmes messages.
- L'usage réel des champs de debug et des expériences A/B.

Ces limites n'empêchent pas d'implémenter : les contrats de messages sont
prouvés, et les séquences client → front / client → jeu sont observées. Pour
les flux backend, les fiches décrivent un montage cohérent, pas une capture.
Registre : [`../../LEDGER/04_points_ouverts.md`](../../LEDGER/04_points_ouverts.md).

---

## 10. Dépendances, points d'entrée et contraintes

### 10.1 Dépendances entre services

```text
client
  ├─ FrontService ─┬─ ExternalService          (Steam, juge, social, sondages)
  │                ├─ AccountService           (session, profil, decks)
  │                ├─ DataService              (persistance, social)
  │                ├─ RewardService            (progression, fin de partie)
  │                ├─ PartyService             (invitations, lobby)
  │                └─ MatchmakingService ── GameManagerService ── instance de jeu
  └─ GameService ───┬─ GameManagerInternalGameService (enregistrement/config/arrêt)
                    └─ RewardService            (fin de partie)
```

- Le client n'ouvre **que** `FrontConnection` et `GameConnection`.
- `MatchmakingService` a besoin de `GameManagerService` pour créer l'instance.
- Le serveur de jeu parle à `GameManagerInternalGameService` et peut appeler
  `RewardService`.

### 10.2 Points d'entrée

| Objectif | Fichier / point |
|---|---|
| Implémenter un service | `serveur/frontemu_correction_test/gen/*_pb2_grpc.py` (servicer) |
| Ajouter un RPC/flux | `.proto` + régénération + enregistrement du servicer |
| Corréler une réponse | recopier `message_context.id` (et `metadata`) |
| Router un message front | table §5 (tag front → backend → tag backend) |
| Ajouter un service backend | suivre le squelette §7 et les règles §6 |

### 10.3 Contraintes

- gRPC **duplex** : un flux par service, réponses dans le même flux.
- `message_context` est hors `oneof` ; `error` est une enum (`Ok = 0`).
- Pas de TLS sur ce transport (HTTP/2 clair) ; ne pas l'exposer sur Internet.
- `GameData` de `joined_game` = **gzip** ; `input_actions_encoded` = protobuf brut.
- Idempotence Steam : `steam_request_id`.
- Ne pas répondre deux fois, ne pas fermer le flux après une réponse.
- Les tags sont normatifs : ne pas réutiliser un trou.

### 10.4 Exemples

Le squelette Python complet est en §7 ; les payloads texte sont dans chaque
fiche ; les contrats exacts (tags, types, `oneof`) sont dans
[`../rgame_generated/annexes/`](../rgame_generated/annexes/README.md).
