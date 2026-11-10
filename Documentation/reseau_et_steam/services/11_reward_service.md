# 11 — `RewardService`

**Rôle** : calculer et persister la progression, les quêtes, les récompenses
et les notes à la fin d'une partie, lors d'une réconciliation et lors d'un
événement périodique.

**C'est le service qui manquait au FrontEmu d'origine ; il est désormais
implémenté** (`serveur/frontemu/reward_service.py`, LOT-34) : voir
[`12_reward_service_mise_en_oeuvre.md`](12_reward_service_mise_en_oeuvre.md).
Le client retail ne se connecte pas à `RewardService` : il reçoit le résultat
final par `GameClientConsumer.end_of_game_response` (tag 17) ou par
`FrontClientConsumer.reconcile_progression_response` (tag 34). `RewardService`
est un flux **serveur à serveur**.

**Preuves** : `RGame.Generated/RewardPb/*` (6 messages, 1 enum, 1 service),
`CommonPb/EndOfGameRequest.cs`, `CommonPb/EndOfGameResponse.cs`,
`CommonPb/PlayerProgression.cs`, `common_reward_pb.recovered.proto`,
`reward_server_pb.recovered.proto`, `front_emu.py` (traitement local de
`end_of_game_request` et `reconcile_progression_request`).

---

## 1. Ce que le service possède

`RewardService` est l'autorité pour :

- la progression globale, de saison et de proving grounds ;
- les quêtes journalières et hebdomadaires ;
- la récompense de connexion quotidienne ;
- les récompenses de partie et de progression ;
- les notes (`MatchmakingRating`) après une partie ;
- les feature flags débloqués par progression.

Il ne possède pas :

- l'identité ni la session : c'est `AccountService` ;
- le stockage brut : c'est `DataService` (ou Account, selon le montage) ;
- l'inventaire Steam : c'est `ExternalService` / Steam ;
- la simulation : c'est `GameService`.

En pratique, un `RewardService` minimal peut stocker lui-même la progression
dans un fichier ou une base, et déléguer l'identité à `AccountService`.

---

## 2. Qui ouvre le flux, et quand

Il y a deux montages possibles. Le contrat de messages est le même.

### 2.1 Montage « front »

Le front ouvre `RewardConnection` et l'utilise pour :

- `ReconcileProgressionRequest` : quand le client envoie
  `FrontServerConsumer.reconcile_progression_request` (36) ;
- `ServiceEventRequest` : au login et périodiquement, pour rafraîchir les
  quêtes et la récompense quotidienne ;
- éventuellement `EndOfGameRequest` : si le front reçoit la fin de partie du
  serveur de jeu par un canal interne, puis renvoie le résultat au client.

### 2.2 Montage « serveur de jeu »

Le serveur de jeu ouvre `RewardConnection` et lui envoie
`EndOfGameRequest` dès qu'il reçoit `GameServerConsumer.end_of_game_request`
(17) du client. Il reçoit `RewardPb.EndOfGameResponse`, le convertit en
`CommonPb.EndOfGameResponse` et l'envoie au client au tag 17 de
`GameClientConsumer`.

C'est le montage le plus direct : le serveur de jeu a déjà le
`EndOfGameRequest`, les statistiques et le gagnant. Le front n'a pas besoin de
voir la fin de partie.

### 2.3 Montage monolithique

Le front et le jeu sont le même processus. Il n'y a pas de `RewardConnection` :
le code appelle directement une fonction `handle_end_of_game(...)` et fabrique
`CommonPb.EndOfGameResponse`. C'est ce que fait FrontEmu aujourd'hui.

**Recommandation** : commencer par le montage monolithique, puis extraire la
fonction derrière `RewardService` quand le calcul devient trop gros. Le
contrat de la fonction et celui du service sont les mêmes.

---

## 3. Enveloppes

### 3.1 `RewardServerConsumer`

| # | Champ | Type | Rôle |
|---:|---|---|---|
| 1 | `message_context` | `CommonPb.MessageContext` | corrélation, hors `oneof` |
| 2 | `experiments` | repeated `CommonPb.ABetterChoiceExperiment` | expériences A/B, hors `oneof` |
| 10 | `end_of_game_request` | `CommonPb.EndOfGameRequest` | fin de partie |
| 11 | `reconcile_progression_request` | `CommonPb.ReconcileProgressionRequest` | réconciliation |
| 12 | `service_event_request` | `RewardPb.ServiceEventRequest` | événement périodique |

Pas de champ `error` côté serveur : le service ne signale pas d'erreur
« entrante ». Il peut ignorer `experiments`.

### 3.2 `RewardClientConsumer`

| # | Champ | Type | Rôle |
|---:|---|---|---|
| 1 | `message_context` | `CommonPb.MessageContext` | à recopier |
| 2 | `error` | `CommonPb.Error` (enum) | erreur globale |
| 10 | `end_of_game_response` | `RewardPb.EndOfGameResponse` | résultat de partie |
| 11 | `reconcile_progression_response` | `CommonPb.ReconcileProgressionResponse` | réconciliation |
| 12 | `service_event_response` | `RewardPb.ServiceEventResponse` | événement périodique |

### 3.3 Pièges

- `RewardPb.EndOfGameResponse` n'est **pas** `CommonPb.EndOfGameResponse`.
  Le premier contient une liste de `PlayerProgressionData` ; le second est la
  vue d'un seul joueur.
- `RewardClientConsumer.error` est une **enum**, pas un message.
- `player_specific_error` est aussi une enum `CommonPb.Error`, à l'intérieur de
  `PlayerProgressionData`.
- `experiments` est au tag 2, à la place de `error` : ne pas le décoder comme
  une erreur.

---

## 4. Séquence de référence

### 4.1 Fin de partie

```text
client                  serveur de jeu              reward service
  |-- end_of_game_request -->|                            |
  |   (GameServerConsumer 17)|                            |
  |                          |-- RewardServerConsumer 10 ->|
  |                          |   EndOfGameRequest          |
  |                          |<-- RewardClientConsumer 10 --|
  |                          |   EndOfGameResponse         |
  |                          |                            |
  |                          | conversion                 |
  |<-- end_of_game_response -|                            |
  |   (GameClientConsumer 17)|                            |
```

Le `message_context.id` du message client n'a pas besoin d'être conservé
jusqu'à Reward : chaque flux a son propre contexte. En revanche, le serveur de
jeu doit conserver la correspondance entre la requête client et la réponse
Reward pour renvoyer la réponse au bon joueur.

### 4.2 Réconciliation

```text
client                  front                       reward
  |-- 36 Reconcile ------>|                           |
  |                       |-- 11 ReconcileReq ------>|
  |                       |<-- 11 ReconcileResp -----|
  |<-- 34 ReconcileResp --|   (même type CommonPb)    |
```

### 4.3 Événement périodique

```text
front                       reward
  |-- 12 ServiceEventReq ---->|
  |<-- 12 ServiceEventResp ---|
  |-- 33 ServiceEventNotification --> client
```

Le front peut aussi intégrer les champs de `ServiceEventResponse` dans
`LoginResponse` (champs 14, 19, etc.) au moment du login, puis pousser
`ServiceEventNotification` plus tard.

---

## 5. Contrat 10 : `EndOfGameRequest` → `EndOfGameResponse`

### 5.1 Champs d'entrée

`CommonPb.EndOfGameRequest` a 18 champs, tags 1 à 18.

| # | Champ | Type | Obligatoire ? | Usage |
|---:|---|---|---|---|
| 1 | `winning_alliance_id` | `uint32` | oui | alliance gagnante ; 0 si match nul |
| 2 | `final_checksum` | `uint64` | non | checksum lockstep, pour détecter une désynchronisation |
| 3 | `frame_game_ended` | `uint32` | non | dernière frame simulée |
| 4 | `game_handle` | `GameHandle` | oui | identifiant de la partie |
| 5 | `build_version` | `VersionBuild` | recommandé | version du client/serveur |
| 6 | `players` | repeated `GamePlayerInfo` | oui | participants, au moins un humain |
| 7 | `update_rating` | `bool` | oui | si faux, ne pas toucher aux notes |
| 8 | `game_length` | `uint32` | recommandé | durée en secondes |
| 9 | `region` | `Region` | recommandé | région de la partie |
| 10 | `game_mode` | `GameMode` | oui | mode de la partie |
| 11 | `game_start_time_s` | `int64` | recommandé | début, secondes Unix |
| 12 | `game_end_time_s` | `int64` | recommandé | fin, secondes Unix |
| 13 | `game_stats` | `GameStatTracker` | recommandé | statistiques par armée |
| 14 | `game_analytics_stats` | `GameAnalyticsStatTracker` | non | statistiques analytiques |
| 15 | `client_stats` | `ClientStatTracker` | non | RTT, FPS, actions UI |
| 16 | `ms_per_frame` | `uint32` | non | cadence |
| 17 | `is_sudden_death` | `bool` | non | mort subite |
| 18 | `was_zombie_game` | `bool` | non | partie « zombie » |

`GamePlayerInfo` est le message central. Tous les champs ne sont pas
obligatoires, mais les suivants sont nécessaires au calcul :

| # | Champ | Type | Usage |
|---:|---|---|---|
| 1 | `player_game_handle` | `PlayerGameHandle` | identité du joueur ou de l'IA |
| 2 | `deck` | `Deck` | deck joué |
| 3 | `alliance_id` | `uint32` | camp ; comparez-le à `winning_alliance_id` |
| 5 | `rating` | `MatchmakingRating` | note avant la partie |
| 6 | `progression` | `PlayerProgression` | progression avant la partie |
| 7 | `feature_flags` | `uint64` | flags avant la partie |
| 8 | `recent_game_history` | `RecentGameHistory` | historique avant la partie |
| 9 | `ai_player_info` | `AIPlayerInfo` | si le joueur est une IA |
| 18 | `front_handle` | `ServiceHandle` | front d'origine, pour le routage |
| 19 | `battle_pass_paid_track_owned` | `bool` | passe payant possédé |
| 20 | `should_check_for_new_quests` | `bool` | forcer la vérification des quêtes |
| 21–23 | `previous_seasonal_xp`, `earned_from_match_xp`, `current_seasonal_xp` | `uint64` | XP de saison |
| 24 | `practice_vs_ai_init` | `PracticeVsAIInitiation` | provenance du mode VS IA |
| 26 | `granted_rewards` | repeated `GrantedNewReward` | récompenses déjà accordées |
| 27 | `progression_lock_acquired` | `bool` | verrou de progression déjà pris |
| 28 | `ab_test_experiments` | repeated `ABetterChoiceExperiment` | expériences |
| 30 | `ai_difficulty_level` | `int32` | difficulté IA |
| 31 | `bi_common_fields` | `BICommonFields` | télémétrie |

Si `rating`, `progression` ou `feature_flags` sont absents, le service doit les
charger depuis `AccountService` / `DataService` avant de calculer. S'ils sont
présents, ils servent de snapshot d'entrée : ne pas les modifier en place,
produire une nouvelle valeur dans la réponse.

### 5.2 Champs de sortie

`RewardPb.EndOfGameResponse` :

| # | Champ | Type | Obligatoire ? |
|---:|---|---|---|
| 1 | `progression_data` | repeated `PlayerProgressionData` | oui, un par joueur humain |
| 2 | `player_ratings` | repeated `CommonPb.MatchmakingRating` | oui si `update_rating` |
| 3 | `game_mode` | `CommonPb.GameMode` | oui |
| 4 | `winning_alliance_id` | `uint32` | oui |

`PlayerProgressionData` :

| # | Champ | Type | Rôle |
|---:|---|---|---|
| 1 | `player_handle` | `PlayerGameHandle` | identité, y compris IA |
| 2 | `player_progression` | `PlayerProgression` | progression après la partie |
| 3 | `new_rewards` | repeated `GrantedNewReward` | récompenses accordées |
| 4 | `feature_flags` | `uint64` | flags après la partie |
| 5 | `player_specific_error` | `CommonPb.Error` (enum) | erreur propre à ce joueur |

`MatchmakingRating` contient notamment `mmr` (1), `variance` (2),
`external_rating_prev` (3), `external_rating` (4), `min_mmr` (5),
`game_mode` (6), `current_streak` (7), `games_played` (8), `games_won` (9),
`player_handle` (10, `PlayerGameHandle`), `league_prev` (11), `league` (12),
`updated_external_team_rating` (13).

### 5.3 Algorithme de calcul

```text
1. Copier message_context.
2. Valider :
   - game_handle non vide ;
   - players non vide ;
   - au moins un joueur humain (player_game_handle.player_handle_with_name) ;
   - game_mode non nul, ou déductible du GameData.
3. Pour chaque joueur :
   a. Charger la progression et la note (snapshot de la requête, sinon Account/Data).
   b. Déterminer gagnant/perdant :
        joueur.alliance_id == request.winning_alliance_id
      (si winning_alliance_id == 0 : match nul, aucune victoire).
   c. Mettre à jour les statistiques globales :
        games_played += 1 ; games_won += 1 si gagnant ;
        XP, ressources, kills, expansions, etc. depuis game_stats.
   d. Mettre à jour la saison :
        season_id, battle_pass_free/paid, stat_source, weekly_quests.
   e. Mettre à jour les quêtes journalières et hebdomadaires :
        appliquer les critères, passer les items à REWARD_STATE_GRANTED.
   f. Accorder la récompense de connexion quotidienne si due.
   g. Accorder les récompenses de progression et de partie
      (progression_reward, game_played_reward, quest_reward,
       daily_login_reward, social_link_reward).
   h. Si update_rating : calculer le nouveau MMR (voir 5.4).
   i. Persister la progression, l'historique et la note.
4. Construire un PlayerProgressionData par joueur humain.
5. Construire player_ratings avec les notes de tous les joueurs concernés.
6. Recopier game_mode et winning_alliance_id.
7. Envoyer RewardClientConsumer avec end_of_game_response (10).
```

### 5.4 Notes

Le contrat ne contient **aucune formule de MMR**. Un serveur minimal peut :

- laisser la note inchangée ;
- appliquer un Elo simple ;
- reprendre la note fournie dans `GamePlayerInfo.rating` et ne changer que
  `games_played`, `games_won`, `current_streak`, `league`.

Le client ne vérifie pas la formule : il applique ce que le serveur renvoie.
En revanche, `player_ratings` doit contenir une entrée par joueur noté, avec
`player_handle` rempli, sinon l'écran de résultat ne peut pas associer la note
au joueur.

### 5.5 Récompenses

`GrantedNewReward` est un `oneof` qui commence à **10** :

| # | Cas | Type |
|---:|---|---|
| 10 | `progression_reward` | `EndOfGameProgressionReward` |
| 11 | `game_played_reward` | `EndOfGameGamePlayedReward` |
| 12 | `quest_reward` | `EndOfGameQuestReward` |
| 13 | `daily_login_reward` | `DailyLoginReward` |
| 14 | `social_link_reward` | `SocialLinkReward` |

Chaque cas porte un état (`ProgressionItemState`, `QuestItemState`,
`DailyLoginRewardItemState`, `SocialLinkRewardItemState`) avec `state`
(`REWARD_STATE_*`), `granted_reward`, `steam_request_id` et
`unix_time_seconds`.

Un serveur minimal peut renvoyer une liste vide : le client ne plantera pas
si `progression` est cohérente. Mais l'écran de récompenses sera vide.

### 5.6 Conversion vers le client

`CommonPb.EndOfGameResponse` (celui que le client reçoit) :

| # | Champ | Source |
|---:|---|---|
| 1 | `progression` | `progression_data[i].player_progression` |
| 2 | `new_rewards` | `progression_data[i].new_rewards` |
| 3 | `feature_flags` | `progression_data[i].feature_flags` |
| 4 | `player_ratings` | `EndOfGameResponse.player_ratings` |
| 5 | `game_mode` | `EndOfGameResponse.game_mode` |
| 6 | `winning_alliance_id` | `EndOfGameResponse.winning_alliance_id` |

Pour chaque client `i`, envoyer un `CommonPb.EndOfGameResponse` différent :

```text
progression      = response.progression_data[i].player_progression
new_rewards      = response.progression_data[i].new_rewards
feature_flags    = response.progression_data[i].feature_flags
player_ratings   = response.player_ratings       # toutes les notes
game_mode        = response.game_mode
winning_alliance_id = response.winning_alliance_id
```

Si `progression_data[i].player_specific_error != Ok`, deux politiques sont
acceptables :

- **stricte** : renvoyer `GameClientConsumer.error = player_specific_error`
  et aucune progression ;
- **tolérante** : renvoyer la progression disponible et ignorer l'erreur.

La politique stricte évite de corriger la progression d'un joueur avec des
données partielles. FrontEmu ne connaît pas ce cas : il fabrique toujours une
réponse complète.

### 5.7 Exemple de requête

```text
message_context { id: 42 }
end_of_game_request {
  winning_alliance_id: 1
  frame_game_ended: 18000
  game_handle { game_name: "ranked-1v1-0001" }
  build_version { build: "37822" }
  players {
    player_game_handle {
      player_handle_with_name {
        player_handle { steam_id: 76561198000000001 }
        player_name: "Alice"
      }
    }
    deck { units: 101 units: 102 units: 103 }
    alliance_id: 1
    army_id: 1
    rating {
      mmr: 1000
      variance: 100
      game_mode: MODE_1V1
      games_played: 10
      games_won: 5
    }
    feature_flags: 0
  }
  players {
    player_game_handle {
      player_handle_with_name {
        player_handle { steam_id: 76561198000000002 }
        player_name: "Bob"
      }
    }
    deck { units: 201 units: 202 units: 203 }
    alliance_id: 2
    army_id: 2
    rating {
      mmr: 1000
      variance: 100
      game_mode: MODE_1V1
      games_played: 10
      games_won: 5
    }
  }
  update_rating: true
  game_length: 900
  region: REGION_EU
  game_mode: MODE_1V1
  game_start_time_s: 1730000000
  game_end_time_s: 1730000900
}
```

### 5.8 Exemple de réponse

```text
message_context { id: 42 }
end_of_game_response {
  progression_data {
    player_handle {
      player_handle_with_name {
        player_handle { steam_id: 76561198000000001 }
        player_name: "Alice"
      }
    }
    player_progression {
      global_stat_source {
        source_type: PROGRESSION_SOURCE_TYPE_GLOBAL
        stats {
          stat { stat_type: CRITERION_STAT_TOTAL_RANKED_GAMES_PLAYED }
          value: 11
        }
        stats {
          stat { stat_type: CRITERION_STAT_TOTAL_RANKED_GAMES_WON }
          value: 6
        }
      }
    }
    new_rewards {
      game_played_reward {
        game_played_reward {
          unix_time_seconds: 1730000900
          game_handle { game_name: "ranked-1v1-0001" }
          reward_state: REWARD_STATE_GRANTED
        }
      }
    }
    feature_flags: 0
  }
  progression_data {
    player_handle {
      player_handle_with_name {
        player_handle { steam_id: 76561198000000002 }
        player_name: "Bob"
      }
    }
    player_progression {
      global_stat_source {
        source_type: PROGRESSION_SOURCE_TYPE_GLOBAL
        stats {
          stat { stat_type: CRITERION_STAT_TOTAL_RANKED_GAMES_PLAYED }
          value: 11
        }
      }
    }
    feature_flags: 0
  }
  player_ratings {
    mmr: 1016
    variance: 100
    game_mode: MODE_1V1
    current_streak: 1
    games_played: 11
    games_won: 6
    player_handle {
      player_handle_with_name {
        player_handle { steam_id: 76561198000000001 }
        player_name: "Alice"
      }
    }
    league: MATCHMAKING_LEAGUE_IRON
  }
  player_ratings {
    mmr: 984
    variance: 100
    game_mode: MODE_1V1
    current_streak: 0
    games_played: 11
    games_won: 5
    player_handle {
      player_handle_with_name {
        player_handle { steam_id: 76561198000000002 }
        player_name: "Bob"
      }
    }
    league: MATCHMAKING_LEAGUE_IRON
  }
  game_mode: MODE_1V1
  winning_alliance_id: 1
}
```

---

## 6. Contrat 11 : `ReconcileProgressionRequest` → `ReconcileProgressionResponse`

### 6.1 Requête

`CommonPb.ReconcileProgressionRequest` :

| # | Champ | Type | Obligatoire |
|---:|---|---|---|
| 1 | `player_handle` | `CommonPb.PlayerHandle` | oui |
| 2 | `front_handle` | `CommonPb.ServiceHandle` | recommandé |
| 3 | `region` | `CommonPb.Region` | recommandé |
| 4 | `bi_common_fields` | `CommonPb.BICommonFields` | non |

### 6.2 Réponse

`CommonPb.ReconcileProgressionResponse` :

| # | Champ | Type | Rôle |
|---:|---|---|---|
| 1 | `player_progression` | `PlayerProgression` | état complet après rafraîchissement |
| 2 | `new_rewards` | repeated `GrantedNewReward` | récompenses accordées pendant la réconciliation |
| 3 | `feature_flags` | `uint64` | flags après réconciliation |

C'est **exactement** le type que le front renvoie au client au tag 34 :
aucune conversion n'est nécessaire.

### 6.3 Algorithme

```text
1. Charger la progression du joueur.
2. Rafraîchir les événements temporels :
   - récompense de connexion quotidienne si due ;
   - rotation des quêtes journalières si la date a changé ;
   - rotation des quêtes hebdomadaires si la semaine a changé ;
   - saison courante si nécessaire.
3. Accorder les récompenses en attente.
4. Persister.
5. Renvoyer player_progression, new_rewards, feature_flags.
```

**Ne jamais renvoyer `player_progression` vide.** Le client déréférence la
progression dans `ProcessReconcileProgressionResponse` ; FrontEmu a un
correctif explicite pour ce cas. Une réponse vide provoque une
`NullReferenceException` côté client.

### 6.4 Exemple

```text
message_context { id: 43 }
reconcile_progression_request {
  player_handle { steam_id: 76561198000000001 }
  front_handle { handle: "front-1" }
  region: REGION_EU
  bi_common_fields {
    n_steam_id: 76561198000000001
    i_region: REGION_EU
    s_client_build_id: "37822"
    s_session_id: "session-1"
  }
}
```

```text
message_context { id: 43 }
reconcile_progression_response {
  player_progression {
    global_stat_source {
      source_type: PROGRESSION_SOURCE_TYPE_GLOBAL
      stats {
        stat { stat_type: CRITERION_STAT_TOTAL_XP_EARNED }
        value: 1234
      }
    }
  }
  feature_flags: 0
}
```

---

## 7. Contrat 12 : `ServiceEventRequest` → `ServiceEventResponse`

### 7.1 Requête

| # | Champ | Type | Usage |
|---:|---|---|---|
| 1 | `player_handle` | `CommonPb.PlayerHandle` | joueur concerné |
| 2 | `front_handle` | `CommonPb.ServiceHandle` | front appelant |
| 3 | `region` | `CommonPb.Region` | région |
| 4 | `time_travel_server_time_unix_seconds` | `int64` | **debug** : simuler une date |
| 5 | `force_daily_grant_quests_count` | `int32` | **debug** : forcer N quêtes |
| 6 | `time_request_was_initiated_unix_microseconds` | `int64` | mesure de latence |
| 7 | `force_daily_login_reward_grant` | `bool` | **debug** : forcer la récompense quotidienne |
| 8 | `bi_common_fields` | `CommonPb.BICommonFields` | télémétrie |

En production : ignorer 4, 5 et 7. En test : ils sont très utiles pour vérifier
les rotations sans attendre 24 h.

### 7.2 Réponse

| # | Champ | Type | Rôle |
|---:|---|---|---|
| 1 | `daily_quests` | repeated `CommonPb.QuestRuntimeState` | quêtes journalières actives |
| 2 | `weekly_quests` | repeated `CommonPb.WeeklyQuestsRuntimeState` | quêtes hebdomadaires |
| 3 | `player_progression` | `CommonPb.PlayerProgression` | progression complète |
| 4 | `new_rewards` | repeated `CommonPb.GrantedNewReward` | récompenses accordées |
| 5 | `feature_flags` | `uint64` | flags |
| 6 | `service_event_information` | `CommonPb.ServiceEventInformation` | prochaines échéances |

`QuestRuntimeState` : `quest_config` (1), `quest_state` (2),
`optional_stat_source` (3).
`WeeklyQuestsRuntimeState` : repeated `quests` (1).
`ServiceEventInformation` : `next_daily_login_reward_unix_time_seconds` (1),
`next_daily_quests_unix_time_seconds` (2),
`next_seasonal_quests_unix_time_seconds` (3), `survey_config` (4).

### 7.3 Algorithme

```text
1. Charger la progression.
2. Rafraîchir les quêtes journalières/hebdomadaires selon l'heure courante
   (ou time_travel si fourni).
3. Accorder la récompense de connexion quotidienne si due
   (ou si force_daily_login_reward_grant).
4. Construire les états de quêtes à partir de la config et de l'état persisté.
5. Remplir les prochaines échéances :
   - prochain minuit UTC pour les quêtes journalières ;
   - prochain lundi 00:00 UTC pour les hebdomadaires ;
   - prochaine récompense quotidienne.
6. Renvoyer la progression complète, même si rien n'a changé.
```

### 7.4 Exemple

```text
message_context { id: 44 }
service_event_request {
  player_handle { steam_id: 76561198000000001 }
  front_handle { handle: "front-1" }
  region: REGION_EU
  time_request_was_initiated_unix_microseconds: 1730000000000000
}
```

```text
message_context { id: 44 }
service_event_response {
  daily_quests {
    quest_config {
      id: 1
      reward {
        reward_type: REWARD_TYPE_ENTITLEMENT
        entitlement { list { id: 1001 } }
      }
      criteria {
        operator: PROGRESSION_OPERATOR_AND
        criteria {
          stat { stat_type: CRITERION_STAT_TOTAL_RANKED_GAMES_PLAYED }
          operator: CRITERION_OPERATOR_EQUAL_TO_OR_GREATER_THAN
          value: 1
        }
      }
      queue_type: MODE_1V1
    }
    quest_state {
      instance_id: 10001
      key { quest_id: 1 quest_type: DAILY }
      items {
        state: REWARD_STATE_PENDING
      }
      source_type: PROGRESSION_SOURCE_TYPE_GLOBAL
    }
  }
  player_progression {
    global_stat_source {
      source_type: PROGRESSION_SOURCE_TYPE_GLOBAL
      stats {
        stat { stat_type: CRITERION_STAT_TOTAL_RANKED_GAMES_PLAYED }
        value: 11
      }
    }
    daily_quests {
      quest {
        state {
          instance_id: 10001
          key { quest_id: 1 quest_type: DAILY }
          items { state: REWARD_STATE_PENDING }
        }
      }
    }
  }
  feature_flags: 0
  service_event_information {
    next_daily_login_reward_unix_time_seconds: 1730086400
    next_daily_quests_unix_time_seconds: 1730086400
    next_seasonal_quests_unix_time_seconds: 1730592000
  }
}
```

---

## 8. Erreurs et cas limites

| Cas | Réponse |
|---|---|
| `game_handle` vide | `error = GeneralFailure`, pas de charge utile |
| `players` vide | `error = GeneralFailure` |
| joueur sans `player_game_handle` | ignorer ce joueur, ou `player_specific_error = GeneralFailure` |
| `winning_alliance_id` inconnu | match nul ; aucune victoire |
| `update_rating = false` | ne pas produire de nouvelles notes, ou recopier les notes d'entrée |
| progression absente et Account/Data indisponible | `player_specific_error = GeneralFailure` pour ce joueur |
| deux `EndOfGameRequest` pour le même `game_handle` | idempotence : renvoyer le résultat déjà calculé, ne pas doubler les récompenses |
| `ReconcileProgressionRequest` pour un joueur inconnu | `error = GeneralFailure` |
| `ServiceEventRequest` avec `time_travel` en production | ignorer le champ, utiliser l'heure courante |
| flux fermé par le pair | arrêter proprement, ne pas réessayer en boucle |

**Idempotence de fin de partie** : c'est le point le plus important. Le client
peut renvoyer `end_of_game_request` après une reconnexion. Stockez une clé
`(game_handle, player_handle)` et l'état déjà accordé. Deux appels ne doivent
pas donner deux fois l'XP ou deux fois la récompense.

---

## 9. Minimum implémentable

Un `RewardService` minimal mais utilisable :

1. **Stockage** : un fichier JSON par joueur, avec `progression`, `ratings`,
   `granted_games`.
2. **`EndOfGameRequest`** :
   - lire `game_mode`, `winning_alliance_id`, `players` ;
   - pour chaque joueur humain, incrémenter `games_played`, `games_won`,
     éventuellement `mmr` ;
   - renvoyer `progression_data` avec la progression (même vide) et
     `player_ratings` ;
   - renvoyer `game_mode` et `winning_alliance_id`.
3. **`ReconcileProgressionRequest`** : renvoyer la progression stockée et les
   flags ; ne jamais renvoyer une progression vide.
4. **`ServiceEventRequest`** : renvoyer la progression, des listes de quêtes
   vides, et les prochaines échéances.
5. **Pas de quêtes** : les listes vides sont acceptées. Le client ne plantera
   pas si `player_progression` est présent.
6. **Pas de MMR** : recopier la note d'entrée avec `games_played` et
   `games_won` mis à jour.

Ce minimum suffit à faire disparaître le Fabricated `EndOfGameResponse` de
FrontEmu et à rendre la progression persistante entre deux parties.

---

## 10. Recette de test

### 10.1 Test unitaire du calcul

```python
req = common_pb.EndOfGameRequest()
req.game_handle.game_name = "test-1"
req.game_mode = common_pb.MODE_1V1
req.winning_alliance_id = 1
p = req.players.add()
p.player_game_handle.player_handle_with_name.player_handle.steam_id = 1
p.alliance_id = 1
p.rating.mmr = 1000
p.rating.game_mode = common_pb.MODE_1V1

resp = handle_end_of_game(req)
assert resp.game_mode == common_pb.MODE_1V1
assert resp.winning_alliance_id == 1
assert len(resp.progression_data) == 1
assert resp.progression_data[0].player_progression.ByteSize() > 0
```

### 10.2 Test d'idempotence

Appeler deux fois `handle_end_of_game` avec le même `game_handle` et vérifier
que `games_played` n'a augmenté que d'une unité.

### 10.3 Test de conversion

```python
client_resp = common_pb.EndOfGameResponse()
client_resp.progression.CopyFrom(resp.progression_data[0].player_progression)
client_resp.new_rewards.extend(resp.progression_data[0].new_rewards)
client_resp.feature_flags = resp.progression_data[0].feature_flags
client_resp.player_ratings.extend(resp.player_ratings)
client_resp.game_mode = resp.game_mode
client_resp.winning_alliance_id = resp.winning_alliance_id
```

Vérifier que `client_resp.ByteSize() > 0` et que `progression` est présent.

### 10.4 Test dans FrontEmu

Brancher `handle_end_of_game` sur le chemin actuel de `GameServicer` :

```python
elif msg.HasField("end_of_game_request"):
    r = handle_end_of_game(msg.end_of_game_request)  # au lieu de deep_fill
    emit("end_of_game_response", r)
```

Puis lancer une partie et vérifier que le client reçoit une progression
non vide et que les notes ne repartent pas à zéro.

---

## 11. Preuves et limites

**Prouvé** :

- les 3 cas de `RewardServerConsumer` et de `RewardClientConsumer` ;
- les champs de `EndOfGameRequest`, `EndOfGameResponse`,
  `PlayerProgressionData`, `ServiceEventRequest`, `ServiceEventResponse` ;
- `RewardPb.EndOfGameResponse` est distinct de `CommonPb.EndOfGameResponse` ;
- `ReconcileProgressionResponse` est le même type des deux côtés ;
- `FrontPb.ServiceEventNotification` a les mêmes six champs que
  `ServiceEventResponse`.

**Observé** :

- FrontEmu traite `end_of_game_request` localement et fabrique
  `CommonPb.EndOfGameResponse` ;
- FrontEmu traite `reconcile_progression_request` localement et remplit
  `player_progression` ;
- le client applique la progression et les notes reçues au retour au menu.

**Limite (externe)** :

- le propriétaire de `RewardConnection` (front ou serveur de jeu) ;
- l'ordre exact des appels backend du retail ;
- la formule de MMR et le calendrier des quêtes.

Ces trois points dépendent du backend retail non livré
([`../../LEDGER/04_points_ouverts.md`](../../LEDGER/04_points_ouverts.md) §2).

**Non prouvé** :

- aucune capture d'un vrai `RewardService` en fonctionnement ;
- aucun exemple de `RewardPb.EndOfGameResponse` produit par le retail ;
- la sémantique exacte de `player_specific_error` côté client.

Le contrat de messages, lui, est complet : un serveur qui respecte les tags et
les types ci-dessus peut répondre au front ou au serveur de jeu sans que
celui-ci ait besoin d'un cas spécial.
