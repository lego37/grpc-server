# 03 — `AccountService`

**Rôle** : autorité de session et de compte. Il ouvre une session, renvoie le
profil complet, sauvegarde les decks, les notes et la progression, gère les
verrous de progression et fournit au front les dépendances de fin de partie.

**Appelé par le front**, pas par le client retail. Il recouvre largement
`DataService` ; la frontière exacte entre les deux n'est pas prouvée. Un
serveur minimal peut n'implémenter que l'un des deux.

**Preuves** : `RGame.Generated/AccountPb/*`, `account_server_pb.recovered.proto`,
`AccountServerConsumer.cs`, `AccountClientConsumer.cs`,
`front_emu.py` (login et profil locaux), `05_services_serveur_et_bi.md` §2.

---

## 1. Rôle et frontière

`AccountService` possède :

- la session : `StartSession`, `EndSession`, `GetLastSession` ;
- le profil : `ProfileRequest` / `ProfileResponse` ;
- les decks : sauvegarde globale, par index, deck sélectionné ;
- les notes : lecture et sauvegarde ;
- la progression : lecture et sauvegarde, avec historique de parties ;
- les feature flags de compte ;
- les verrous de login et de progression ;
- les dépendances de fin de partie (notes et progression) ;
- les liens sociaux et les sondages ;
- l'allocation de blocs de SteamID.

Il ne possède pas :

- la validation du ticket Steam : `ExternalService` ;
- le calcul des récompenses : `RewardService` ;
- la persistance brute : `DataService` (selon le montage).

---

## 2. Qui ouvre le flux

```text
front -- AccountConnection --> account
```

Le front ouvre un flux par session ou par joueur, selon son architecture. Le
flux reste ouvert pendant la session. Les messages sont corrélés par
`message_context.id`.

Le client retail n'ouvre jamais ce flux : `AccountServiceClient` n'est
référencé nulle part dans `RGame`. Le service est backend.

---

## 3. Enveloppes

### 3.1 `AccountServerConsumer`

27 champs : `message_context` (1), `error` (2), `experiments` (3), puis 24 cas
de 10 à 34.

| # | Cas | Type | Réponse |
|---:|---|---|---|
| 10 | `start_session_request` | `StartSessionRequest` | 10 `start_session_response` |
| 11 | `profile_request` | `ProfileRequest` | 11 `profile_response` |
| 12 | `save_decks_request` | `SaveDecksRequest` | 12 `save_decks_response` |
| 14 | `save_deck_request` | `SaveDeckRequest` | 14 `save_deck_response` |
| 15 | `save_selected_deck_request` | `SaveSelectedDeckRequest` | **aucune** |
| 16 | `get_player_rating_request` | `GetPlayerRatingRequest` | 15 `get_player_rating_response` |
| 17 | `save_rating_request` | `SaveRatingRequest` | 16 `save_rating_response` |
| 18 | `get_progression_request` | `GetProgressionRequest` | 17 `get_progression_response` |
| 19 | `save_progression_request` | `SaveProgressionRequest` | 18 `save_progression_response` |
| 20 | `steam_id_block_request` | `SteamIdBlockRequest` | 19 `steam_id_block_response` |
| 21 | `get_last_session_request` | `GetLastSessionRequest` | 20 `get_last_session_response` |
| 22 | `end_session_notification` | `EndSessionNotification` | **aucune** |
| 23 | `get_account_feature_flags_request` | `GetAccountFeatureFlagsRequest` | 21 `…response` |
| 24 | `save_account_feature_flags_request` | `SaveAccountFeatureFlagsRequest` | 22 `…response` |
| 25 | `get_end_of_game_rate_match_dependencies_request` | `…` | 23 `…response` |
| 26 | `update_last_game_conn_info_request` | `…` | 24 `…response` |
| 27 | `save_cosmetic_loadout_request` | `CommonPb.SaveCosmeticLoadoutRequest` | 25 `…response` |
| 28 | `clear_last_game_conn_info_request` | `…` | 26 `…response` |
| 29 | `lock_progression_request` | `CommonPb.LockProgressionRequest` | 27 `…response` |
| 30 | `unlock_progression_notification` | `CommonPb.UnlockProgressionNotification` | **aucune** |
| 31 | `get_end_of_game_progression_dependencies_request` | `…` | 28 `…response` |
| 32 | `get_social_link_rewards_request` | `CommonPb.GetSocialLinkRewardsRequest` | 29 `…response` |
| 33 | `debug_command_request` | `DebugCommandRequest` | 30 `…response` |
| 34 | `save_account_surveys_completed_request` | `CommonPb.SaveAccountSurveysCompletedRequest` | 31 `…response` |

Les tags 13 et 15–18 côté client sont décalés : `get_player_rating_response`
est au 15, `save_rating_response` au 16, etc. C'est normal : le tag 15 entrant
n'a pas de réponse au même numéro.

### 3.2 `AccountClientConsumer`

23 champs : `message_context` (1), `error` (2), puis 21 cas de 10 à 31.

Le tag 13 n'existe pas. `SaveSelectedDeckRequest` n'a pas de réponse dédiée :
ne pas attendre un tag 13. Le tag 15 est `GetPlayerRatingResponse`, pas un
acquittement de deck.

---

## 4. Séquence de référence

### 4.1 Ouverture de session

```text
front                              account
  |-- 10 StartSessionRequest ------>|
  |<-- 10 StartSessionResponse -----|
  |-- 11 ProfileRequest ----------->|
  |<-- 11 ProfileResponse ----------|
```

`StartSessionRequest` :

| # | Champ | Type | Obligatoire |
|---:|---|---|---|
| 1 | `player_handle` | `PlayerHandleWithName` | oui |
| 2 | `region` | `Region` | recommandé |
| 3 | `country` | `Country` | non |
| 4 | `build` | `VersionBuild` | recommandé |
| 5 | `service_handle` | `ServiceHandle` | recommandé |
| 6 | `dev_login_data` | `DevLoginData` | non |
| 7 | `bi_common_fields` | `BICommonFields` | non |

`StartSessionResponse` :

| # | Champ | Type | Rôle |
|---:|---|---|---|
| 1 | `login_successful` | `bool` | autorité de login |
| 2 | `profile_data` | `ProfileData` | profil complet |
| 3 | `account_created` | `bool` | compte créé à ce login |

C'est la réponse **autoritaire** : elle contient le profil, pas seulement un
booléen. `login_successful = false` doit être traité comme un refus, même si
`profile_data` est présent.

### 4.2 Profil et decks

```text
front                              account
  |-- 11 ProfileRequest ----------->|
  |<-- 11 ProfileResponse ----------|
  |-- 12 SaveDecksRequest ---------->|
  |<-- 12 SaveDecksResponse ---------|
  |-- 14 SaveDeckRequest ------------>|
  |<-- 14 SaveDeckResponse -----------|
  |-- 15 SaveSelectedDeckRequest ----->|
  |   (aucune réponse)
```

`ProfileRequest` est vide. `ProfileResponse` porte `profile_data` (1).

`SaveDecksRequest` : `selected_deck` (1), repeated `decks` (2),
`player_handle` (3), `bi_common_fields` (4). Réponse : `save_successful` (1).

`SaveDeckRequest` : `deck` (1), `deck_index` (2), `player_handle` (3),
`bi_common_fields` (4). Réponse : `save_successful` (1).

`SaveSelectedDeckRequest` : `deck` (1), `player_handle` (2),
`bi_common_fields` (3). Pas de réponse.

### 4.3 Notes

```text
front                              account
  |-- 16 GetPlayerRatingRequest ---->|
  |<-- 15 GetPlayerRatingResponse ---|
  |-- 17 SaveRatingRequest ---------->|
  |<-- 16 SaveRatingResponse ---------|
```

`GetPlayerRatingRequest` : `player_handle` (1), `game_mode` (2).
`GetPlayerRatingResponse` : `player_handle` (1), `rating` (2),
`feature_flags` (3), `ai_difficulty_level` (4).

`SaveRatingRequest` : `player_handle` (1), `rating` (2),
`ai_difficulty_level` (3). `SaveRatingResponse` est vide : le succès est
implicite.

### 4.4 Progression

```text
front                              account
  |-- 18 GetProgressionRequest ----->|
  |<-- 17 GetProgressionResponse ----|
  |-- 19 SaveProgressionRequest ----->|
  |<-- 18 SaveProgressionResponse ----|
```

`GetProgressionRequest` : `player_handle` (1).
`GetProgressionResponse` : `player_handle` (1), `progression` (2).

`SaveProgressionRequest` : `player_handle` (1), `progression` (2),
`recent_game_history` (3). Réponse vide.

Une sauvegarde de progression peut donc écrire l'historique des parties en
même temps. C'est le chemin utilisé après une fin de partie.

### 4.5 Verrous de progression

```text
front                              account
  |-- 29 LockProgressionRequest ----->|
  |<-- 27 LockProgressionResponse ----|
  |   ... fin de partie, sauvegarde ...
  |-- 30 UnlockProgressionNotification|
```

`LockProgressionRequest` et `UnlockProgressionNotification` sont dans
`CommonPb`, pas dans `AccountPb`. Le verrou protège la progression pendant le
règlement. `ProfileLocks` expose `login_lock_ms` et `progression_lock_ms`.

Un serveur doit :

- refuser ou mettre en attente une sauvegarde pendant le verrou ;
- libérer le verrou à `UnlockProgressionNotification`, à `EndSession`, ou
  après expiration ;
- ne pas laisser un verrou orphelin après un crash.

### 4.6 Dépendances de fin de partie

```text
front                              account
  |-- 25 GetEndOfGameRateMatchDependenciesRequest -->|
  |<-- 23 …Response --------------------------------|
  |-- 31 GetEndOfGameProgressionDependenciesRequest ->|
  |<-- 28 …Response ---------------------------------|
```

Ces deux requêtes servent à remplir `GamePlayerInfo.rating`,
`GamePlayerInfo.progression`, `feature_flags` et `recent_game_history` avant
d'envoyer `EndOfGameRequest` à Reward. C'est une **limite (externe)** : les noms
et les champs retournés correspondent exactement aux champs d'entrée de
`EndOfGameRequest`, mais le routage réel n'est pas observable sans le backend
([`../../LEDGER/04_points_ouverts.md`](../../LEDGER/04_points_ouverts.md) §2).

`GetEndOfGameRateMatchDependenciesResponse` : `player_handle` (1), `rating`
(2), `feature_flags` (3), `ai_difficulty_level` (4).
`GetEndOfGameProgressionDependenciesResponse` : `player_handle` (1),
`progression` (2), `recent_game_history` (3), `feature_flags` (4).

### 4.7 Session, dernière connexion et jeu

- `GetLastSessionRequest` : `player_handle` (1) → `GetLastSessionResponse` :
  `service_handle` (1). Le front sait où le joueur était connecté.
- `EndSessionNotification` : `player_handle` (1). Aucune réponse. Le backend
  doit supprimer la session et libérer les verrous.
- `UpdateLastGameConnectionInfoRequest` : `player_handle` (1),
  `game_connection_info` (2) → réponse vide.
- `ClearLastGameConnectionInfoRequest` : `player_handle` (1),
  `game_handle` (2) → `ClearLastGameConnectionInfoResponse` : `cleared` (1).

### 4.8 Feature flags, cosmétiques, social, sondages

- `GetAccountFeatureFlagsRequest` : `player_handle` (1) →
  `GetAccountFeatureFlagsResponse` : `player_handle` (1), `feature_flags` (2).
- `SaveAccountFeatureFlagsRequest` : `player_handle` (1), `feature_flags` (2)
  → réponse vide.
- `SaveCosmeticLoadoutRequest` / `Response` : types `CommonPb`, à router vers
  `DataService` si Account ne stocke pas les cosmétiques.
- `GetSocialLinkRewardsRequest` / `Response` : types `CommonPb`, mêmes
  messages que `ExternalService` (`GetSocialLinkRewards`, tags 20/19).
- `SaveAccountSurveysCompletedRequest` / `Response` : types `CommonPb`.

### 4.9 SteamID et debug

`SteamIdBlockRequest` : `app_id` (1, string), `block_size` (2, uint64).
`SteamIdBlockResponse` : `block_start` (1), `block_end` (2). C'est un
allocateur de blocs pour les comptes sans Steam réel. Ne pas confondre avec
`SteamIdBlock` du profil.

`DebugCommandRequest` est un `oneof` qui commence à **10** :
`reset_fulfilled_twitch_drops` (10). En production : refuser ou journaliser.

---

## 5. Erreurs

`AccountClientConsumer.error` est une enum `CommonPb.Error`.

| Situation | Réponse |
|---|---|
| joueur inconnu | `start_session_response.login_successful = false` |
| compte en cours de création | `login_successful = false`, `account_created = false` |
| données verrouillées | `error = DataLocked` |
| session déjà ouverte | `error = DuplicateLogin` |
| sauvegarde impossible | `save_successful = false` |
| progression absente | `error = GeneralFailure` |
| maintenance | `error = UnderMaintenance` |

Ne pas confondre `login_successful = false` (refus métier) avec
`error = GeneralFailure` (échec technique). Le front doit gérer les deux.

---

## 6. Minimum implémentable

1. `StartSessionRequest` → `StartSessionResponse` avec
   `login_successful = true` et un `profile_data` complet.
2. `ProfileRequest` → `ProfileResponse`.
3. `SaveDecksRequest` / `SaveDeckRequest` → `save_successful = true`.
4. `GetPlayerRatingRequest` → une note, même par défaut.
5. `SaveRatingRequest` → réponse vide.
6. `GetProgressionRequest` → une progression non vide.
7. `SaveProgressionRequest` → réponse vide, persistance.
8. `LockProgressionRequest` / `UnlockProgressionNotification` → verrou en
   mémoire avec expiration.
9. `GetEndOfGameRateMatchDependencies` et
   `GetEndOfGameProgressionDependencies` → renvoyer l'état courant.
10. `EndSessionNotification` → libérer la session.

Un serveur qui implémente ces dix points couvre le front retail. Le reste
(SteamID block, social, sondages, debug) peut être ajouté plus tard.

---

## 7. Exemple de session

```text
message_context { id: 100 }
start_session_request {
  player_handle {
    player_handle { steam_id: 76561198000000001 }
    player_name: "Alice"
  }
  region: REGION_EU
  country: COUNTRY_FR
  build { build: "37822" }
  service_handle { handle: "front-1" }
  bi_common_fields {
    n_steam_id: 76561198000000001
    i_region: REGION_EU
    s_client_build_id: "37822"
    s_session_id: "session-1"
  }
}
```

```text
message_context { id: 100 }
start_session_response {
  login_successful: true
  profile_data {
    name: "Alice"
    steam_id: 76561198000000001
    decks { units: 101 units: 102 units: 103 }
    selected_deck { units: 101 units: 102 units: 103 }
    progression {
      global_stat_source {
        source_type: PROGRESSION_SOURCE_TYPE_GLOBAL
        stats {
          stat { stat_type: CRITERION_STAT_TOTAL_RANKED_GAMES_PLAYED }
          value: 0
        }
      }
    }
    account_data {
      feature_flags: 0
      ratings {
        rating_1v1 { mmr: 1000 variance: 100 game_mode: MODE_1V1 }
      }
    }
  }
  account_created: true
}
```

---

## 8. Preuves et limites

**Prouvé** : les 24 + 21 cas, les tags, les types, les réponses vides de
`SaveRating`, `SaveProgression`, `UpdateLastGameConnectionInfo`.

**Observé** : le front retail construit localement `StartSessionResponse` et
`ProfileResponse` ; il ne contacte pas Account. Le client applique la
progression et les notes reçues.

**Limite (externe)** : le routage front → Account et l'usage des dépendances de
fin de partie pour remplir `EndOfGameRequest` ne sont pas observables (backend
non livré ; [`../../LEDGER/04_points_ouverts.md`](../../LEDGER/04_points_ouverts.md) §2).

**Limite** : la frontière Account/Data n'est pas prouvée. Les deux services
exposent des messages presque identiques ; un serveur peut implémenter
Account et laisser Data de côté, ou l'inverse, tant que le front a une source
de vérité unique.
