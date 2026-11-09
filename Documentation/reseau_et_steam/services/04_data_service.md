# 04 — `DataService`

**Rôle** : magasin de persistance. Le front lui délègue les profils, les
decks, les notes, la progression, les flags, les cosmétiques et les liens
sociaux. Il expose presque les mêmes messages qu'`AccountService`, avec
quelques différences importantes : `CheckData`, `ProfileFromSteam`,
`LoginError` et le sens inversé de `SteamWipeAccount`.

**Appelé par le front**, pas par le client retail. La frontière exacte avec
`AccountService` n'est pas prouvée : Data est plutôt le stockage, Account
plutôt la session et l'autorité métier.

**Preuves** : `RGame.Generated/DataPb/*`,
`data_server_pb.recovered.proto`, `DataServerConsumer.cs`,
`DataClientConsumer.cs`, `05_services_serveur_et_bi.md` §3.

---

## 1. Rôle et frontière

`DataService` possède :

- la vérification de version du magasin (`CheckData`) ;
- le profil par handle Steam (`ProfileFromSteam`) ou par handle joueur ;
- les decks, notes et progression persistés ;
- les feature flags et les cosmétiques ;
- les liens sociaux (`GetAccountSocialLinkData`,
  `UpdateAccountSocialLinkData`, `UnlockSocialAccountLinkNotification`) ;
- les sondages complétés ;
- la suppression de compte Steam, dans un sens inversé.

Il ne possède pas :

- la session vive : `AccountService` ;
- la validation Steam : `ExternalService` ;
- le calcul de progression : `RewardService`.

---

## 2. Qui ouvre le flux

```text
front -- DataConnection --> data
```

Un flux par front ou par session, maintenu ouvert. Le client retail n'ouvre
jamais ce flux.

---

## 3. Enveloppes

### 3.1 `DataServerConsumer`

31 champs : `message_context` (1), `error` (2), `experiments` (3), puis 28 cas
de 10 à 38.

| # | Cas | Type | Réponse |
|---:|---|---|---|
| 10 | `check_data_request` | `CheckDataRequest` | 10 `check_data_response` |
| 11 | `profile_from_steam_request` | `ProfileFromSteamRequest` | 11 `profile_response` |
| 12 | `profile_request` | `ProfileRequest` | 11 `profile_response` |
| 13 | `get_last_session_request` | `GetLastSessionRequest` | 12 `…response` |
| 14 | `save_decks_request` | `SaveDecksRequest` | 13 `save_decks_response` |
| 16 | `save_deck_request` | `SaveDeckRequest` | 15 `save_deck_response` |
| 17 | `save_selected_deck_request` | `SaveSelectedDeckRequest` | **aucune** |
| 18 | `get_player_rating_request` | `GetPlayerRatingRequest` | 16 `…response` |
| 19 | `save_rating_request` | `SaveRatingRequest` | 17 `save_rating_response` |
| 20 | `get_progression_request` | `GetProgressionRequest` | 18 `…response` |
| 21 | `save_progression_request` | `SaveProgressionRequest` | 19 `…response` |
| 22 | `steam_id_block_request` | `SteamIdBlockRequest` | 20 `…response` |
| 23 | `start_session_request` | `StartSessionRequest` | 22 `start_session_response` |
| 24 | `end_session_notification` | `EndSessionNotification` | **aucune** |
| 25 | `get_account_feature_flags_request` | `…` | 23 `…response` |
| 26 | `save_account_feature_flags_request` | `…` | 24 `…response` |
| 27 | `get_end_of_game_rate_match_dependencies_request` | `…` | 25 `…response` |
| 28 | `update_last_game_conn_info_request` | `…` | 26 `…response` |
| 29 | `save_cosmetic_loadout_request` | `CommonPb.…` | 27 `…response` |
| 30 | `clear_last_game_conn_info_request` | `…` | 28 `…response` |
| 31 | `steam_wipe_account_response` | `ExternalPb.SteamWipeAccountResponse` | 29 `steam_wipe_account_request` |
| 32 | `lock_progression_request` | `CommonPb.…` | 30 `…response` |
| 33 | `unlock_progression_notification` | `CommonPb.…` | **aucune** |
| 34 | `get_end_of_game_progression_dependencies_request` | `…` | 31 `…response` |
| 35 | `unlock_social_account_link_notification` | `CommonPb.…` | **aucune** |
| 36 | `get_account_social_link_data_request` | `…` | 32 `…response` |
| 37 | `update_account_social_link_data_request` | `…` | 33 `…response` |
| 38 | `save_account_surveys_completed_request` | `CommonPb.…` | 34 `…response` |

### 3.2 `DataClientConsumer`

25 champs : `message_context` (1), `error` (2), puis 23 cas de 10 à 34.

Les tags 14 et 21 sont absents côté client, 15 côté serveur : ils
correspondent à `SaveSelectedDeckResponse` (non défini) et à des champs
retirés.

### 3.3 La direction inversée de `SteamWipeAccount`

C'est le piège principal :

- `DataServerConsumer.steam_wipe_account_response` (31) est un
  `SteamWipeAccountResponse` envoyé **au** service de données ;
- `DataClientConsumer.steam_wipe_account_request` (29) est un
  `SteamWipeAccountRequest` envoyé **par** le service de données.

Autrement dit, le front envoie une **réponse** et reçoit une **requête**. Ce
n'est pas une erreur de nommage : c'est un flux de commande. Le front demande
la suppression, Data renvoie la requête à exécuter (ou l'acquitte), puis le
front appelle `ExternalService.SteamWipeAccount` si nécessaire.

Un serveur minimal peut ignorer ce couple, ou le traiter comme une simple
notification de suppression.

---

## 4. Séquence de référence

### 4.1 Vérification et session

```text
front                              data
  |-- 10 CheckDataRequest --------->|
  |<-- 10 CheckDataResponse --------|
  |-- 23 StartSessionRequest ------>|
  |<-- 22 StartSessionResponse -----|
```

`CheckDataRequest` : `data_config` (1), un `DataConfig` avec `name` (1),
`address` (2), `port` (3), `data_api_version` (4).
`CheckDataResponse` : `data_version_response` (1), un `VersionResponse`.

`VersionResponse` : `api_version_ok` (1), `build_version_ok` (3),
`server_api_version` (5), repeated `server_allowed_build_versions` (6). Les
tags 2 et 4 n'existent pas.

### 4.2 Profil

```text
front                              data
  |-- 11 ProfileFromSteamRequest --->|
  |<-- 11 ProfileResponse -----------|
  |-- 12 ProfileRequest ------------->|
  |<-- 11 ProfileResponse -----------|
```

`ProfileFromSteamRequest` et `ProfileRequest` ne portent que `player_handle`.
La réponse est toujours `ProfileResponse` (`profile_data`), au tag 11.

### 4.3 Decks, notes, progression

Mêmes messages qu'Account, avec des tags décalés :

- `SaveDecksRequest` 14 → `SaveDecksResponse` 13 ;
- `SaveDeckRequest` 16 → `SaveDeckResponse` 15 ;
- `SaveSelectedDeckRequest` 17 → aucune réponse ;
- `GetPlayerRatingRequest` 18 → `GetPlayerRatingResponse` 16 ;
- `SaveRatingRequest` 19 → `SaveRatingResponse` 17 ;
- `GetProgressionRequest` 20 → `GetProgressionResponse` 18 ;
- `SaveProgressionRequest` 21 → `SaveProgressionResponse` 19.

Les types sont ceux de `DataPb`, pas ceux d'`AccountPb`. Ils ont les mêmes
champs, mais ce sont des classes différentes : ne pas copier un message
Account dans un champ Data sans le reconstruire.

### 4.4 `LoginError`

`DataPb.StartSessionResponse` n'a **pas** de `login_successful`. Il a :

| # | Champ | Type |
|---:|---|---|
| 1 | `profile_data` | `ProfileData` |
| 2 | `login_error` | `DataPb.LoginError` |
| 3 | `account_created` | `bool` |

`LoginError` :

| Nombre | Valeur | Sens |
|---:|---|---|
| 0 | `ErrorOk` | succès |
| 1 | `ErrorGeneral` | échec générique |
| 2 | `ErrorBackoff` | réessayer plus tard |
| 3 | `ErrorNotFound` | compte introuvable |
| 4 | `ErrorCreationFailure` | création impossible |

**Ne pas confondre** avec `CommonPb.Error` de l'enveloppe. Les deux peuvent
coexister : l'enveloppe dit que le message a été traité, `login_error` dit que
le login a échoué.

### 4.5 Social

```text
front                              data
  |-- 36 GetAccountSocialLinkDataRequest -->|
  |<-- 32 GetAccountSocialLinkDataResponse -|
  |-- 37 UpdateAccountSocialLinkDataRequest ->|
  |<-- 33 UpdateAccountSocialLinkDataResponse |
  |-- 35 UnlockSocialAccountLinkNotification ->|
  |   (aucune réponse)
```

`GetAccountSocialLinkDataResponse` : `player_social_links` (1), un
`PlayerSocialLinks` avec repeated `account_social_links` (1).
`AccountSocialLinkData` : `social_link_type` (1), `linked_account_id` (2),
`access_token` (3), `refresh_token` (4).

Les jetons sont en clair dans le message. Ne pas les journaliser ; les
chiffrer au repos.

### 4.6 Dépendances de fin de partie

Mêmes messages qu'Account, tags 27/25 et 34/31. Ils servent à remplir
`EndOfGameRequest` avant l'appel à Reward.

---

## 5. Erreurs

`DataClientConsumer.error` est une enum `CommonPb.Error`.

| Situation | Réponse |
|---|---|
| version d'API incompatible | `check_data_response.data_version_response.api_version_ok = false` |
| build non autorisé | `build_version_ok = false` |
| compte introuvable | `start_session_response.login_error = ErrorNotFound` |
| création impossible | `login_error = ErrorCreationFailure` |
| magasin occupé | `login_error = ErrorBackoff` |
| données verrouillées | `error = DataLocked` |
| sauvegarde impossible | `save_successful = false` |

---

## 6. Minimum implémentable

1. `CheckDataRequest` → `CheckDataResponse` avec `api_version_ok` et
   `build_version_ok` à `true`.
2. `StartSessionRequest` → `StartSessionResponse` avec `login_error = ErrorOk`
   et un profil complet.
3. `ProfileRequest` / `ProfileFromSteamRequest` → `ProfileResponse`.
4. Sauvegardes de decks, notes, progression → succès.
5. `GetEndOfGameRateMatchDependencies` et
   `GetEndOfGameProgressionDependencies` → état courant.
6. `EndSessionNotification` → libérer la session.
7. Social et SteamWipe → optionnels.

Le minimum est presque identique à Account. Si vous implémentez les deux,
factorisez le stockage et ne dupliquez pas les règles métier.

---

## 7. Exemple de session

```text
message_context { id: 200 }
start_session_request {
  player_handle {
    player_handle { steam_id: 76561198000000001 }
    player_name: "Alice"
  }
  region: REGION_EU
  build { build: "37822" }
  service_handle { handle: "front-1" }
}
```

```text
message_context { id: 200 }
start_session_response {
  profile_data {
    name: "Alice"
    steam_id: 76561198000000001
    decks { units: 101 units: 102 units: 103 }
    progression { ... }
  }
  login_error: ERROR_OK
  account_created: false
}
```

---

## 8. Preuves et limites

**Prouvé** : les 28 + 23 cas, les tags, `LoginError`, la direction inversée de
`SteamWipeAccount`, les types `DataPb` distincts des types `AccountPb`.

**Observé** : aucun flux Data réel ; FrontEmu ne l'implémente pas.

**Limite (externe)** : le rôle de magasin et le routage front → Data ne sont pas
observables (backend non livré ; `../../LEDGER/04_points_ouverts.md` §2).

**Limite** : la frontière Account/Data n'est pas prouvée. Le plus sûr est de
choisir un seul magasin de vérité et de faire de l'autre une façade.
