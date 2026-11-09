# 06 — `ExternalService`

**Rôle** : passerelle vers tout ce qui est extérieur au jeu : Steam
(authentification, objets, inventaire, suppression), les expériences A/B, le
juge, les liens sociaux et les sondages.

**Appelé par le front**, pas par le client retail. C'est le service qui doit
parler à Steam ou à un émulateur Steam ; le front ne doit pas le faire
directement.

**Preuves** : `RGame.Generated/ExternalPb/*`,
`external_server_pb.recovered.proto`, `05_services_serveur_et_bi.md` §7,
`06_steam_et_relais.md`.

---

## 1. Rôle et frontière

`ExternalService` possède :

- la validation du ticket Steam et le pays du joueur ;
- le crédit d'objets Steam et l'inventaire ;
- la suppression de compte Steam ;
- les expériences A/B ;
- le juge (login, timing, paiement) ;
- les récompenses de liens sociaux ;
- les sondages ;
- les commandes de debug.

Il ne possède pas :

- la session : `AccountService` ;
- la progression : `RewardService` ;
- le stockage du profil : `DataService`.

---

## 2. Qui ouvre le flux

```text
front -- ExternalConnection --> external
```

Un flux maintenu ouvert. Le client retail n'ouvre jamais ce flux.

---

## 3. Enveloppes

### 3.1 `ExternalServerConsumer`

15 champs : `message_context` (1), puis 14 cas de 10 à 23. **Pas de champ
`error`** côté serveur.

| # | Cas | Type | Réponse |
|---:|---|---|---|
| 10 | `steam_authentication_request` | `SteamAuthenticationRequest` | 10 `steam_authentication_response` |
| 11 | `steam_add_items_request` | `SteamAddItemsRequest` | 11 `steam_add_items_response` |
| 12 | `steam_get_user_info_request` | `SteamGetUserInfoRequest` | 12 `steam_get_user_info_response` |
| 13 | `steam_get_inventory_request` | `SteamGetInventoryRequest` | 13 `steam_get_inventory_response` |
| 14 | `steam_wipe_account_request` | `SteamWipeAccountRequest` | 14 `steam_wipe_account_response` |
| 15 | `a_better_choice_get_user_experiments_request` | `ABetterChoiceGetUserExperimentsRequest` | 15 `…response` |
| 16 | `validate_judge_login_request` | `CommonPb.ValidateJudgeLoginRequest` | 16 `…response` |
| 17 | `judge_timing_request` | `JudgeTimingRequest` | 17 `judge_timing_response` |
| 18 | `judge_pay_request` | `CommonPb.JudgePayRequest` | 18 `judge_pay_response` |
| 19 | `report_pay_notification` | `CommonPb.ReportPayNotification` | **aucune** |
| 20 | `get_social_link_rewards_request` | `CommonPb.GetSocialLinkRewardsRequest` | 19 `…response` |
| 21 | `mark_social_link_drops_handled_request` | `MarkSocialLinkDropsHandledRequest` | 20 `…response` |
| 22 | `debug_command_request` | `DebugCommandRequest` | 21 `debug_command_response` |
| 23 | `mur_get_survey_status_request` | `MURGetSurveyStatusRequest` | 22 `…response` |

### 3.2 `ExternalClientConsumer`

15 champs : `message_context` (1), `error` (2), puis 13 cas de 10 à 22.

Le tag 19 sortant est `get_social_link_rewards_response`, alors que le tag 19
entrant est `report_pay_notification` : ce sont deux choses différentes.

---

## 4. Séquence de référence

### 4.1 Login Steam

```text
front                              external
  |-- 10 SteamAuthenticationRequest ->|
  |<-- 10 SteamAuthenticationResponse-|
  |   puis Account 10 StartSession
```

`SteamAuthenticationRequest` : `steam_login_request_data` (1),
`require_judge_login` (2).

`SteamLoginRequestData` (8 champs) :

| # | Champ | Type | Notes |
|---:|---|---|---|
| 1 | `player_handle` | `PlayerHandle` | SteamID |
| 2 | `steam_auth_ticket` | `bytes` | ticket binaire |
| 3 | `deck` | `Deck` | deck au login |
| 4 | `client_config` | `ClientConfig` | versions, locale |
| 5 | `player_name` | `string` | pseudo |
| 6 | `region` | `Region` | |
| 7 | `country` | `Country` | |
| 8 | `lobby_game_data_hash` | `string` | hash de map custom |

`SteamAuthenticationResponse` : `steam_login_response_data` (1).
`SteamLoginResponseData` commence au **tag 2** :

| # | Champ | Type |
|---:|---|---|
| 2 | `http_response_code` | `uint32` |
| 3 | `judge_login_data` | `JudgeLoginData` |

Le tag 1 n'existe pas. Un décodeur qui suppose 1 lit le champ `http_response_code`
à la mauvaise place.

Le ticket Steam observé fait **234 octets** pour un vrai compte. En debug, le
client envoie `76561198000000000` sans ticket. Un serveur réel doit valider le
ticket auprès de Steam et refuser un ticket absent sur un compte non alias.

### 4.2 Objets et inventaire

```text
front                              external
  |-- 11 SteamAddItemsRequest ------>|
  |<-- 11 SteamAddItemsResponse -----|
  |-- 13 SteamGetInventoryRequest --->|
  |<-- 13 SteamGetInventoryResponse --|
  |-- 12 SteamGetUserInfoRequest ----->|
  |<-- 12 SteamGetUserInfoResponse ----|
```

`SteamAddItemsRequest` : `player_handle` (1),
`entitlements` (2, `RewardItemEntitlementList`), `steam_request_id` (3).
`steam_request_id` rend le crédit **idempotent** : deux appels avec le même ID
ne doivent pas créditer deux fois.

`SteamAddItemsResponse` est vide.

`SteamGetInventoryResponse` : repeated `items` (1). `SteamItem` :
`item_id` (1), `original_item_id` (2), `item_def_id` (3), `quantity` (4),
`acquired` (5), `state_changed_timestamp` (6), tous `uint64`.

`SteamGetUserInfoResponse` : `country` (1).

### 4.3 Suppression

```text
front                              external
  |-- 14 SteamWipeAccountRequest ---->|
  |<-- 14 SteamWipeAccountResponse ---|
```

`SteamWipeAccountRequest` : `player_handle` (1). Réponse vide.

Attention : dans `DataService`, ces deux types apparaissent dans le sens
inversé. Ici, dans `ExternalService`, le sens est normal.

### 4.4 Expériences A/B

`ABetterChoiceGetUserExperimentsRequest` : `player_handle` (1).
`ABetterChoiceGetUserExperimentsResponse` : repeated `experiments` (1), des
`ABetterChoiceExperiment` (`id`, `parameter_name`, `parameter_value`).

Le front peut aussi recevoir les expériences dans `LoginResponse` (champ 15)
et dans les enveloppes Account/Data/Matchmaking/Reward.

### 4.5 Juge

```text
front                              external
  |-- 16 ValidateJudgeLoginRequest -->|
  |<-- 16 …Response ----------------|
  |-- 17 JudgeTimingRequest --------->|
  |<-- 17 JudgeTimingResponse -------|
  |-- 18 JudgePayRequest ------------>|
  |<-- 18 JudgePayResponse ----------|
  |-- 19 ReportPayNotification ------>|
  |   (aucune réponse)
```

`ValidateJudgeLoginRequest` / `Response` sont dans `CommonPb`.
`JudgeLoginData` : repeated `instructions` (1), `ais_country` (2),
`is_adult` (3), `game_tracking_report` (4), `enabled_config` (5).
`ValidateJudgeLoginResponse` : `ais_country` (1), `is_adult` (2),
`enabled_config` (3), `game_tracking_report` (4).

`JudgeTimingRequest` : `player_handle` (1), `duration_seconds` (2),
`fact_type` (3, `AIS_FactType`).
`JudgeTimingResponse` : repeated `instructions` (1).

`JudgePayRequest` : `player_handle` (1), `pay_amount` (2).
`JudgePayResponse` : repeated `instructions` (1).
`ReportPayNotification` : `player_handle` (1), `pay_amount` (2),
`pay_order_id` (3). C'est cette notification qui porte l'ID de commande.

### 4.6 Social

`GetSocialLinkRewardsRequest` : `player_handle` (1), repeated
`account_social_links` (2, `AccountSocialLinkData`).
`GetSocialLinkRewardsResponse` : `active_social_links` (1, `uint64`),
repeated `updated_social_links` (2, `AccountSocialLinkData`), repeated
`social_link_drop_lists` (3, `SocialLinkDropList`).

`MarkSocialLinkDropsHandledRequest` : `player_handle` (1), repeated
`handled_drops` (2). `HandledDrops` : `social_link_type` (1,
`SocialLinkTypeFlag`), repeated `handled_drop_ids` (2, string).
Réponse vide.

### 4.7 Sondages

`MURGetSurveyStatusRequest` : `player_handle` (1), `survey_id` (2).
`MURGetSurveyStatusResponse` : `survey_complete` (1),
`unix_time_seconds` (2).

### 4.8 Debug

`DebugCommandRequest` / `Response` : types `ExternalPb`. En production,
refuser ou journaliser. Le front ne doit pas exposer ces commandes au client
sans contrôle.

---

## 5. Erreurs

`ExternalClientConsumer.error` est une enum `CommonPb.Error`.

| Situation | Réponse |
|---|---|
| ticket Steam invalide | `error = GeneralFailure` |
| Steam indisponible | `error = Backoff` |
| objet déjà crédité | réponse vide (idempotence), pas d'erreur |
| inventaire indisponible | `error = Backoff` |
| juge refuse | `error = GeneralFailure` ou instructions |
| maintenance Steam | `error = UnderMaintenance` |
| debug en production | `error = GeneralFailure` |

Ne pas mettre un code HTTP Steam dans `error` : `error` est une enum du jeu.
Le code HTTP va dans `steam_login_response_data.http_response_code`.

---

## 6. Minimum implémentable

1. `SteamAuthenticationRequest` → `SteamAuthenticationResponse` avec
   `http_response_code = 200` (ou 0 pour un mode local) et, si
   `require_judge_login`, un `JudgeLoginData` vide.
2. `SteamAddItemsRequest` → réponse vide, avec idempotence par
   `steam_request_id`.
3. `SteamGetInventoryRequest` → liste vide ou inventaire simulé.
4. `SteamGetUserInfoRequest` → pays par défaut.
5. `SteamWipeAccountRequest` → réponse vide.
6. `ABetterChoiceGetUserExperimentsRequest` → liste vide.
7. `ValidateJudgeLoginRequest` → réponse vide.
8. `JudgeTimingRequest` / `JudgePayRequest` → réponses vides.
9. `ReportPayNotification` → aucune réponse.
10. `GetSocialLinkRewardsRequest` → listes vides.
11. `MURGetSurveyStatusRequest` → `survey_complete = false`.

Un serveur local peut accepter tous les tickets et renvoyer des listes vides :
le client ne bloque pas. La validation réelle est une exigence de sécurité,
pas une exigence de fonctionnement.

---

## 7. Exemple d'authentification

```text
message_context { id: 300 }
steam_authentication_request {
  steam_login_request_data {
    player_handle { steam_id: 76561198000000001 }
    steam_auth_ticket: "\x14\x00..."
    player_name: "Alice"
    region: REGION_EU
    country: COUNTRY_FR
    client_config {
      front_api_version { major: 1 }
      game_api_version { major: 32 }
      client_build { build: "37822" }
      locale: "fr"
    }
  }
  require_judge_login: false
}
```

```text
message_context { id: 300 }
steam_authentication_response {
  steam_login_response_data {
    http_response_code: 200
  }
}
```

---

## 8. Preuves et limites

**Prouvé** : les 14 + 13 cas, les tags, `SteamLoginResponseData` qui commence
à 2, l'idempotence par `steam_request_id`, les types `CommonPb` réutilisés.

**Observé** : le ticket réel de 234 octets, le login debug sans ticket.

**Limite (externe)** : le routage front → External au login et pour l'inventaire
n'est pas observable (backend non livré ; `../../LEDGER/04_points_ouverts.md` §2).

**Limite** : aucun flux External réel n'a été capturé. La validation Steam
réelle dépend de l'environnement (vrai Steam, shim, SmartSteamEmu) et n'est
pas couverte par le contrat protobuf.
