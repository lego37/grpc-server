# 04 — Contrats front

**Rôle** : documenter le service `FrontService`, ses enveloppes, le login
Steam/debug, la version, le profil, les decks, le matchmaking et les salons.
C'est le contrat minimal pour amener le client au menu et le maintenir connecté.

**Preuves** : `serveur/frontemu/proto/front_pb.proto`,
`serveur/frontemu/front_emu.py`, `serveur/analysis/proto_inventory.md`,
`h2_dumps`, `demarrage/03_contrats_front_FR.md`, journaux retail.

**Renvois** : [`03_transport_grpc.md`](03_transport_grpc.md),
[`05_contrats_game_et_discovery.md`](05_contrats_game_et_discovery.md),
[`../RGame/04_reseau_front_et_game.md`](../RGame/04_reseau_front_et_game.md).

Dernière mise à jour : 31/10/2026.

---

## 1. Service et flux

```proto
service FrontService {
  rpc FrontConnection(stream front_pb.FrontServerConsumer)
      returns (stream front_pb.FrontClientConsumer);
}
```

Chemin HTTP/2 :

```text
/front_pb.FrontService/FrontConnection
```

Un seul flux bidi par client. Le client envoie des `FrontServerConsumer`, le
serveur répond des `FrontClientConsumer`.

Le premier message observé est toujours :

```text
FrontServerConsumer.steam_login_request
```

et non `check_client_version` ni un `LoginRequest` séparé. Voir
[`preuves/2026-10-31/frame_login_debug.txt`](preuves/2026-10-31/frame_login_debug.txt).

---

## 2. Enveloppes

### 2.1 `FrontServerConsumer` (client → serveur)

| Tag | Champ | Type |
|---:|---|---|
| 1 | `message_context` | `common_pb.MessageContext` |
| 10 | `check_client_version` | `ClientCheckVersionRequest` |
| 11 | `get_filtered_environments` | `GetFilteredEnvironmentsRequest` |
| 12 | `steam_login_request` | `SteamLoginRequest` |
| 13 | `update_deck` | `UpdateDeck` |
| 14 | `join_matchmaking_queue` | `game_pb.JoinMatchmakingQueue` |
| 15 | `leave_matchmaking_queue` | `common_pb.LeaveMatchmakingQueue` |
| 17 | `create_game_request` | `game_pb.CreateGameRequest` |
| 18 | `force_matchmaking_batch` | `common_pb.ForceMatchmakingBatch` |
| 19 | `update_in_game_status_notification` | `UpdateInGameStatusNotification` |
| 20 | `profile_request` | `ProfileRequest` |
| 21 | `save_decks_request` | `SaveDecksRequest` |
| 22 | `get_game_versions` | `GetGameVersions` |
| 23 | `invite_player_to_party_request` | `InvitePlayerToPartyRequest` |
| 24 | `cancel_invite_to_party_request` | `CancelInviteToPartyRequest` |
| 25 | `party_invite_reply_request` | `PartyInviteReplyRequest` |
| 26 | `join_matchmaking_queue_as_party` | `game_pb.JoinMatchmakingQueueAsParty` |
| 27 | `disband_party_notification` | `DisbandPartyNotification` |
| 28 | `save_deck_request` | `SaveDeckRequest` |
| 29 | `save_selected_deck_request` | `SaveSelectedDeckRequest` |
| 30 | `sent_rich_presence_join_request_notification` | `SentRichPresenceJoinRequestNotification` |
| 31 | `bi_client_telemetry_notification` | `business_intelligence_pb.BIClientTelemetryNotification` |
| 32 | `debug_command_notification` | `DebugCommandNotification` |
| 33 | `create_lobby_request` | `CreateLobbyRequest` |
| 34 | `update_lobby_state_request` | `UpdateLobbyStateRequest` |
| 35 | `tutorial_part_complete_notification` | `TutorialPartCompleteNotification` |
| 36 | `reconcile_progression_request` | `common_pb.ReconcileProgressionRequest` |
| 37 | `save_cosmetic_loadout_request` | `common_pb.SaveCosmeticLoadoutRequest` |
| 38 | `clear_last_game_conn_info_request` | `ClearLastGameConnectionInfoRequest` |
| 39 | `validate_judge_login_request` | `common_pb.ValidateJudgeLoginRequest` |
| 40 | `judge_pay_request` | `common_pb.JudgePayRequest` |
| 41 | `report_pay_notification` | `common_pb.ReportPayNotification` |
| 42 | `survey_1_criteria_met_notification` | `Survey1CriteriaMetNotification` |

Il n'y a pas de tag 16. Le `oneof` est implicite : un seul champ est renseigné
par message.

### 2.2 `FrontClientConsumer` (serveur → client)

| Tag | Champ | Type |
|---:|---|---|
| 1 | `message_context` | `common_pb.MessageContext` |
| 2 | `error` | `common_pb.Error` |
| 10 | `version_response` | `ClientCheckVersionResponse` |
| 11 | `filtered_environments_response` | `GetFilteredEnvironmentsResponse` |
| 12 | `login_response` | `LoginResponse` |
| 13 | `debug_info_update` | `DebugInfoUpdateNotification` |
| 14 | `matchmaking_queue_update` | `common_pb.MatchmakingQueueUpdate` |
| 15 | `create_game_response` | `game_pb.CreateGameResponse` |
| 16 | `matchmaking_game_found_notification` | `MatchmakingGameFoundNotification` |
| 17 | `profile_response` | `ProfileResponse` |
| 18 | `save_decks_response` | `SaveDecksResponse` |
| 19 | `get_game_versions_response` | `GetGameVersionsResponse` |
| 20 | `save_profile_notification` | `SaveProfileNotification` |
| 21 | `invite_player_to_party_response` | `InvitePlayerToPartyResponse` |
| 22 | `cancel_invite_to_party_response` | `CancelInviteToPartyResponse` |
| 23 | `party_invite_update_notification` | `PartyInviteUpdateNotification` |
| 24 | `party_invite_request_notification` | `PartyInviteRequestNotification` |
| 25 | `party_invite_reply_response` | `PartyInviteReplyResponse` |
| 26 | `party_disbanded_notification` | `PartyDisbandedNotification` |
| 27 | `save_deck_response` | `SaveDeckResponse` |
| 28 | `custom_game_created_notification` | `CustomGameCreatedNotification` |
| 29 | `create_lobby_response` | `CreateLobbyResponse` |
| 30 | `update_lobby_state_response` | `UpdateLobbyStateResponse` |
| 31 | `lobby_state_notification` | `LobbyStateNotification` |
| 32 | `lobby_closed_notification` | `LobbyClosedNotification` |
| 33 | `service_event_notification` | `ServiceEventNotification` |
| 34 | `reconcile_progression_response` | `common_pb.ReconcileProgressionResponse` |
| 35 | `free_unit_rotation_changed_notification` | `FreeUnitRotationChangedNotification` |
| 36 | `save_cosmetic_loadout_request` | `common_pb.SaveCosmeticLoadoutResponse` |
| 37 | `clear_last_game_conn_info_response` | `ClearLastGameConnectionInfoResponse` |
| 38 | `validate_judge_login_response` | `common_pb.ValidateJudgeLoginResponse` |
| 39 | `judge_pay_response` | `common_pb.JudgePayResponse` |
| 40 | `judge_timing_notification` | `common_pb.JudgeTimingNotification` |
| 41 | `disconnect_notification` | `common_pb.DisconnectNotification` |

Le tag 36 est nommé `save_cosmetic_loadout_request` côté client alors que son
type est `SaveCosmeticLoadoutResponse`. C'est une incohérence de nommage du
proto reconstruit ; se fier au type et au tag.

---

## 3. `MessageContext`

```proto
message MessageContext {
  message MetadataEntry {
    string key = 1;
    string value = 2;
  }
  uint64 id = 1;
  repeated MetadataEntry metadata = 2;
}
```

Le client envoie un `id` pour les messages qui attendent une réponse. Le
serveur doit le recopier dans la réponse. FrontEmu copie aussi les métadonnées
du dernier message reçu (`context_of`) ; ce n'est pas obligatoire pour le
client, mais c'est utile pour la corrélation et le diagnostic.

Un serveur qui oublie `message_context` peut fonctionner pour certains messages
(le client tolère son absence), mais perd la corrélation et rend le débogage
difficile. Le comportement recommandé est de toujours l'envoyer.

---

## 4. Login

### 4.1 Séquence observée

```text
client → serveur : steam_login_request
serveur → client : login_response
serveur → client : version_response
serveur → client : debug_info_update
client → serveur : get_game_versions
serveur → client : get_game_versions_response
```

FrontEmu envoie `version_response` et `debug_info_update` juste après
`login_response`, sans que le client les ait demandés. C'est nécessaire parce
que `CheckClientVersion()` est du code mort dans ce build : le client
n'enverra jamais `check_client_version`.

La séquence exacte après le login peut varier (profil, decks, télémétrie), mais
le client attend au minimum `login_response` et `version_response`.

### 4.2 `SteamLoginRequest`

```proto
message SteamLoginRequest {
  SteamLoginRequestData steam_login_request_data = 1;
  DevLoginData dev_login_data = 2;
}
```

### 4.3 `SteamLoginRequestData`

| Tag | Champ | Type | Notes |
|---:|---|---|---|
| 1 | `player_handle` | `common_pb.PlayerHandle` | `steam_id` déclaré par le client |
| 2 | `steam_auth_ticket` | `bytes` | **optionnel** ; absent en debug |
| 3 | `deck` | `common_pb.Deck` | deck sélectionné |
| 4 | `client_config` | `common_pb.ClientConfig` | versions, build, device, locale |
| 5 | `player_name` | `string` | pseudo |
| 6 | `region` | `common_pb.Region` | `REGION_US=0`, `EU=1`, `ASIA=2` |
| 7 | `country` | `common_pb.Country` | `country_code` (`"US"`, `"FR"`) |
| 8 | `lobby_game_data_hash` | `string` | hash de la config locale |

`DevLoginData` ne contient qu'un booléen :

```proto
message DevLoginData {
  bool delete_account_before_login = 1;
}
```

### 4.4 Chemin Steam réel vs debug

`FrontServerIntegration.Login` (`0x183E3CEA0`) teste
`Steamworks.SteamClient.initialized` :

```text
si SteamClient.initialized == false
   → Debug.LogWarning("Steam not initialized! ... using debug pathway.")
   → ProtocolUtil.BuildDebugLogin(...)
sinon
   → SteamLoginAsync(...)
```

`SteamLoginAsync` (`0x183E3CB70`) :

1. appelle `SteamUser.GetAuthSessionTicketAsync(10)` ;
2. construit un `SteamLoginRequestData` ;
3. remplit `steam_auth_ticket` avec les octets du ticket ;
4. envoie `steam_login_request` par `EnqueueLoginMessage`.

`BuildDebugLogin` (`0x183DCC100`) :

- construit un `SteamLoginRequestData` avec le nom, le pays `US`, le deck, la
  config client ;
- met `dev_login_data` (vide) ;
- **ne met aucun ticket** ;
- l'identité vient d'un objet passé (vtable `+0x158`), d'où l'identité de repli
  `76561198000000000` dans les captures.

Les captures `h2_dumps` sont des logins debug : ne pas les utiliser comme
preuve du login Steam réel.

### 4.5 `ClientConfig`

| Tag | Champ | Type |
|---:|---|---|
| 1 | `front_api_version` | `VersionConfig` |
| 2 | `game_api_version` | `VersionConfig` |
| 3 | `client_build` | `VersionBuild` |
| 4 | `dll_profile` | `DllProfile` |
| 5 | `device_profile` | `DeviceProfile` |
| 6 | `locale` | `string` |
| 7 | `unified_build_version` | `VersionConfig` |

Valeurs observées dans la capture debug :

```text
front_api_version.major = 40
game_api_version.major = 32
client_build.build = "37822"
dll_profile.client_dll_profile = "Release"
device_profile.device_id = "a82734a93a3ffddc05f8b3e6789fc8d4b97bd745"
device_profile.device_model = "Desktop-System Product Name (ASUS)"
locale = "fr-FR"
unified_build_version.major = 1
```

Le serveur ne doit pas supposer que `device_id` est stable : c'est un hash
calculé par le client. Il peut le journaliser, pas l'utiliser comme secret.

---

## 5. `LoginResponse`

### 5.1 Champs

| Tag | Champ | Type | Usage |
|---:|---|---|---|
| 2 | `profile_data` | `ProfileData` | profil complet |
| 3 | `front_handle` | `ServiceHandle` | handle du front, réutilisé dans `connect_request.front_handle` |
| 4 | `unix_server_time_milliseconds` | `int64` | temps serveur |
| 5 | `environment_name` | `string` | nom d'environnement |
| 6 | `progression_proving_grounds` | `ProgressionRuntimeState` | progression |
| 7 | `stat_source_collections` | repeated `StatSourceCollection` | statistiques |
| 8 | `free_unit_rotation` | `FreeUnitRotationConfig` | unités gratuites |
| 9 | `account_created` | `bool` | nouveau compte |
| 10 | `matchmaking_region` | `Region` | région |
| 11 | `server_flags` | `ServerFlags` | modes disponibles |
| 12 | `front_session_handle` | `PlayerSessionHandle` | session, réutilisée dans `connect_request.front_session_handle` |
| 13 | `current_season` | `SeasonRuntimeState` | saison |
| 14 | `daily_quests` | repeated `QuestRuntimeState` | quêtes |
| 15 | `a_better_choice_experiments` | repeated `ABetterChoiceExperiment` | expériences |
| 16 | `cosmetic_loadout` | `CosmeticLoadout` | cosmétiques équipés |
| 17 | `judge_login_data` | `JudgeLoginData` | mode juge |
| 18 | `lobby_game_data` | `game_pb.GameConfig` | **override optionnel** |
| 19 | `daily_login_rewards_track` | `DailyLoginRewardTrackRuntimeState` | récompenses |
| 20 | `player_handle` | `PlayerHandleWithName` | identité finale |
| 21 | `name_restricted_region` | `bool` | région restreinte |

### 5.2 Règle des sous-messages non nuls

Le code C# du client déréférence **sans test** les sous-messages des champs de
premier niveau qu'il reçoit. FrontEmu applique un `deep_fill(lr, 6)` pour rendre
présents tous les sous-messages atteignables, puis efface explicitement ceux
qui doivent rester absents.

Conséquences pour un serveur :

- un `LoginResponse` avec seulement `profile_data` peut suffire pour certains
  chemins, mais peut crasher dès qu'un écran lit un sous-message absent ;
- la stratégie la plus robuste est de remplir tous les sous-messages de premier
  niveau, puis de retirer ceux qui ont un sens « absent » ;
- ne jamais envoyer un sous-message présent mais vide si le client attend un
  sous-sous-message non nul.

### 5.3 Champs à effacer explicitement

| Champ | Pourquoi |
|---|---|
| `lobby_game_data` (18) | s'il est présent mais vide, le client désérialise un `GameConfig` dont `global` est nul → `NullReferenceException` dans `GlobalConfig.FromProto` |
| `profile_data.last_game_info` (17) | présent mais vide = « une partie est en cours » ; le client propose de la reprendre et échoue |
| `profile_data.last_session` (8) | même problème de session fantôme |
| slots de `cosmetic_loadout` non utilisés | un slot présent avec `id = 0` n'existe pas dans `CosmeticItemTable` → crash au chargement du profil |

### 5.4 `ProfileData`

| Tag | Champ | Type |
|---:|---|---|
| 1 | `id` | `ProfileId` |
| 2 | `name` | `string` |
| 3 | `steam_id` | `uint64` |
| 4 | `is_alias` | `bool` |
| 5 | `decks` | repeated `Deck` |
| 7 | `selected_deck` | `Deck` |
| 8 | `last_session` | `ServiceHandle` |
| 9 | `profile_locks` | `ProfileLocks` |
| 11 | `is_developer` | `bool` |
| 12 | `progression` | `PlayerProgression` |
| 13 | `migration_version` | `uint32` |
| 14 | `session_start` | `SessionTime` |
| 15 | `session_end` | `SessionTime` |
| 16 | `account_data` | `AccountData` |
| 17 | `last_game_info` | `GameConnectionInfo` |
| 18 | `cosmetic_loadout` | `CosmeticLoadout` |

`ProfileId.profile_id` doit faire **au moins 16 caractères**. `WatermarkVM`
fait `ID.Substring(ID.Length - 16, 16)` sans vérifier la longueur ; une chaîne
plus courte provoque une `ArgumentOutOfRangeException` dans l'UI de partie.
FrontEmu utilise l'ID Steam sur 17 chiffres.

`ProfileLocks.login_lock_ms` et `progression_lock_ms` doivent être à `0` pour
un serveur de test, sinon le client peut attendre un verrou.

### 5.5 `AccountData.feature_flags`

`AccountData` (tag 16 de `ProfileData`) contient `feature_flags` (tag 1). Le
client teste le bit 0 (`ProvingGroundsComplete`) pour décider s'il doit rejouer
le FTUE. Les bits 1 et 2 correspondent aux didacticiels 1 et 2. La valeur `15`
active tout ; `0` force le FTUE.

### 5.6 Deck et cosmétiques

`Deck` :

```proto
message Deck {
  repeated uint32 units = 1;
  repeated uint32 active_ability_groups = 2;
  repeated Entitlement entitlements = 3;
}
message Entitlement {
  uint32 inventory_service_id = 1;
  repeated uint32 cosmetic_asset_keys = 3;
}
```

Le deck envoyé par le client dans `steam_login_request_data.deck` doit être
recopié dans `ProfileData.selected_deck`, sinon l'éditeur de deck repart d'un
deck minimal. Les decks enregistrés vont dans `ProfileData.decks`.

Les cosmétiques sont dans `LoginResponse.cosmetic_loadout` et
`ProfileData.cosmetic_loadout`. Ne pas laisser un slot à `id = 0`.

---

## 6. Version et environnements

### 6.1 `version_response`

```proto
message ClientCheckVersionResponse {
  common_pb.VersionResponse front_version_response = 1;
}
message VersionResponse {
  bool api_version_ok = 1;
  bool build_version_ok = 3;
  VersionConfig server_api_version = 5;
  repeated VersionBuild server_allowed_build_versions = 6;
}
```

Valeurs minimales :

```text
api_version_ok = true
build_version_ok = true
server_api_version.major = 1
```

Le client journalise `Front API Version match successful` en se fondant sur
`api_version_ok`, pas sur une égalité numérique entre `40` et `1`.

### 6.2 `get_game_versions`

Requête vide (`GetGameVersions { }`). Réponse :

```proto
message GetGameVersionsResponse {
  repeated common_pb.VersionConfig game_versions = 1;
}
```

Le client attend une version de jeu majeure `32`. FrontEmu renvoie une liste
contenant cette version. Sans elle, le client peut refuser de créer une partie.

### 6.3 Environnements

`GetFilteredEnvironmentsResponse` :

```proto
repeated EnvironmentConfig accessible_environments = 1;
repeated EnvironmentConfig inaccessible_environments = 2;
```

`EnvironmentConfig` :

| Tag | Champ |
|---:|---|
| 1 | `name` |
| 2 | `front_config` (`ServerConfig`) |
| 3 | `parties` (repeated `ServerConfig`) |
| 4 | `character` |
| 5 | `vip` |

Le client n'envoie pas `get_filtered_environments` dans les sessions observées.
Un serveur peut répondre si le message arrive, mais le login ne doit pas en
dépendre.

---

## 7. Profil, decks et progression

| Message client | Tag | Réponse | Tag |
|---|---:|---|---:|
| `profile_request` | 20 | `profile_response` | 17 |
| `save_decks_request` | 21 | `save_decks_response` | 18 |
| `save_deck_request` | 28 | `save_deck_response` | 27 |
| `save_selected_deck_request` | 29 | `save_deck_response` | 27 |
| `update_deck` | 13 | aucune | — |
| `reconcile_progression_request` | 36 | `reconcile_progression_response` | 34 |
| `save_cosmetic_loadout_request` | 37 | aucune | — |
| `clear_last_game_conn_info_request` | 38 | `clear_last_game_conn_info_response` | 37 |

> `save_cosmetic_loadout_request` n'a **pas** de réponse (le cas 36 de
> `ProcessMessage` tombe sur le handler par défaut). Le client l'envoie **un
> slot à la fois** ; c'est au serveur de conserver le loadout et de le renvoyer
> au login (`LoginResponse.cosmetic_loadout`). FrontEmu le persiste dans
> `serveur/frontemu/cosmetic_loadout.json` (LOT-31, voir
> [`../cosmetiques/04_persistance_et_compte.md`](../cosmetiques/04_persistance_et_compte.md) §7.4).

`SaveDecksRequest` contient `selected_deck` (1) et `decks` (2).
`SaveDeckRequest` contient `deck` (1) et `deck_index` (2).
`SaveSelectedDeckRequest` contient `deck` (1).
Les réponses `SaveDeck*Response` contiennent `save_ok` (1).

`ReconcileProgressionRequest` contient `player_handle` (1), `front_handle` (2),
`region` (3), `bi_common_fields` (4). La réponse contient
`player_progression` (1), `new_rewards` (2), `feature_flags` (3).

---

## 8. Matchmaking, lobby, party

### 8.1 Matchmaking

`JoinMatchmakingQueue` (tag 14) :

| Tag | Champ |
|---:|---|
| 2 | `party_members` (repeated `MatchmakingPartyMember`) |
| 3 | `time_joined_queue` |
| 4 | `region` |
| 5 | `game_mode` |
| 6 | `game_config_parameters` |

`LeaveMatchmakingQueue` (tag 15) contient `player_handle` (1).

Réponses :

- `matchmaking_queue_update` (tag 14) : `in_queue`, `members_in_party`,
  `required_version`, `required_dll_profile`, `game_mode`, `game_found`,
  `time_entered_queue_unix_milliseconds`, `region` ;
- `matchmaking_game_found_notification` (tag 16) : information de partie
  trouvée, à traiter comme une invitation à ouvrir `GameConnection`.

### 8.2 Création de partie

`CreateGameRequest` (tag 17) :

| Tag | Champ |
|---:|---|
| 2 | `game_data` (`game_pb.GameData`) |
| 3 | `region` |
| 4 | `matchmaking_game` |
| 5 | `game_mode` |
| 6 | `game_config_parameters` |
| 7 | `is_custom_game` |
| 8 | `players_queued_together` |
| 10 | `dynamic_game_data` |
| 11 | `matchmaking_context` |

`CreateGameResponse` (tag 15) contient `created_game` (1,
`GameConnectionInfo`) et `game_mode` (2). C'est ce `GameConnectionInfo` qui
donne au client l'adresse/port du service de jeu.

### 8.3 Lobby

| Message client | Tag | Réponse | Tag |
|---|---:|---|---:|
| `create_lobby_request` | 33 | `create_lobby_response` | 29 |
| `update_lobby_state_request` | 34 | `update_lobby_state_response` | 30 |

Les notifications `lobby_state_notification` (31) et
`lobby_closed_notification` (32) informent les membres. Les actions de lobby
sont décrites par `LobbyStateUpdateAction` (creation, changement de mode,
depart, promotion d'hote, kick, ready, start). Le detail des champs est dans
`front_pb.proto` et `front_party_pb.proto`.

### 8.4 Party

| Message client | Tag | Réponse | Tag |
|---|---:|---|---:|
| `invite_player_to_party_request` | 23 | `invite_player_to_party_response` | 21 |
| `cancel_invite_to_party_request` | 24 | `cancel_invite_to_party_response` | 22 |
| `party_invite_reply_request` | 25 | `party_invite_reply_response` | 25 |
| `disband_party_notification` | 27 | aucune | — |

Les notifications `party_invite_update_notification` (23),
`party_invite_request_notification` (24) et
`party_disbanded_notification` (26) complètent le flux.

### 8.5 Télémétrie et debug

- `bi_client_telemetry_notification` (31) : aucune réponse nécessaire ;
- `debug_command_notification` (32) : FrontEmu répond `profile_response` ;
- `tutorial_part_complete_notification` (35) : aucune réponse ;
- `survey_1_criteria_met_notification` (42) : aucune réponse ;
- `validate_judge_login_request` (39) / `judge_pay_request` (40) /
  `report_pay_notification` (41) : mode juge, hors périmètre d'un serveur
  standard.

---

## 9. Recette minimale pour atteindre le menu

### 9.1 Ordre

```text
1. recevoir steam_login_request
2. envoyer login_response (profil + front_handle + front_session_handle)
3. envoyer version_response (api_version_ok, build_version_ok)
4. envoyer debug_info_update (optionnel)
5. répondre à get_game_versions avec game_api_version.major = 32
6. répondre à profile_request / save_decks_request si demandés
```

### 9.2 Pseudo-code serveur

```python
def on_front_message(msg, ctx):
    if msg.HasField("steam_login_request"):
        req = msg.steam_login_request
        data = req.steam_login_request_data
        # 1. valider le ticket si présent (voir 07)
        # 2. construire le profil
        lr = build_login_response(data)
        send(front_pb.FrontClientConsumer(
            message_context=ctx,
            login_response=lr,
        ))
        # 3. pousser la version sans attendre check_client_version
        send(front_pb.FrontClientConsumer(
            message_context=ctx,
            version_response=front_pb.ClientCheckVersionResponse(
                front_version_response=common_pb.VersionResponse(
                    api_version_ok=True,
                    build_version_ok=True,
                    server_api_version=common_pb.VersionConfig(major=1),
                )
            ),
        ))
        send(front_pb.FrontClientConsumer(
            message_context=ctx,
            debug_info_update=front_pb.DebugInfoUpdateNotification(
                connected_client_count=1,
            ),
        ))
    elif msg.HasField("get_game_versions"):
        send(front_pb.FrontClientConsumer(
            message_context=ctx,
            get_game_versions_response=front_pb.GetGameVersionsResponse(
                game_versions=[common_pb.VersionConfig(major=32)],
            ),
        ))
```

### 9.3 Critères d'acceptation

| Critère | Observation attendue |
|---|---|
| menu atteint | `[Front] FinalizeLoginResponse Login successful!` |
| version acceptée | `Front API Version match successful` |
| build accepté | `Build Version match successful` |
| version jeu | `[Front] Game server of major API 32 matched with client.` |
| profil chargé | `[Account] Loading ProfileCache with new payload.` |
| pas de crash cosmétique | pas d'erreur `CosmeticItemTable` |
| pas de reprise fantôme | pas de dialogue « reprendre la partie » |

### 9.4 Ordre observé (journaux réels)

Séquence **client → front** relevée sur des sessions réelles
(`serveur/frontemu/front_emu.log`, `demarrage/preuves/2026-10-28` et
`2026-10-29`) :

```text
1.  steam_login_request
2.  save_selected_deck_request
3.  save_cosmetic_loadout_request
4.  bi_client_telemetry_notification
5.  get_game_versions
6.  bi_client_telemetry_notification
    -- (optionnel selon le mode) --
    check_client_version
    get_environments_request
    create_game_request
    update_in_game_status_notification
    create_lobby_request
    update_lobby_state_request
    join_matchmaking_queue / leave_matchmaking_queue
    clear_last_game_conn_info_request
    sent_rich_presence_join_request_notification
    save_deck_request
```

Réponses observées côté serveur (FrontEmu) : `login_response`,
`version_response`, `debug_info_update`, `get_game_versions_response`,
`lobby_state_notification`, `create_game_response`,
`lobby_closed_notification`.

**Niveau de preuve** : la séquence **client → front** est authentique (messages
du client enregistrés par le serveur). L'ordre **front → backend** (calls
internes aux 11 services) n'est pas observable : le backend retail n'est pas
livré. Il est documenté comme **reconstruction** dans
[`services/12_serveur_de_reference.md`](services/12_serveur_de_reference.md) et
[`services/`](services/README.md) ; les contrats sont complets.

---

## 10. Pièges et limites

| Piège | Symptôme | Correctif |
|---|---|---|
| Attendre `check_client_version` | le client ne l'envoie jamais, le tutoriel reste bloqué | pousser `version_response` après le login |
| Envoyer `login_response` vide | crash au chargement du profil | remplir `profile_data`, `id`, `selected_deck`, `account_data` |
| Laisser `lobby_game_data` vide | `NullReferenceException` dans `GlobalConfig.FromProto` | omettre le champ |
| Laisser `last_game_info` vide | proposition de reprise fantôme | omettre le champ |
| `profile_id` court | `ArgumentOutOfRangeException` dans `WatermarkVM` | au moins 16 caractères |
| Slot cosmétique à 0 | crash `CosmeticItemTable` | omettre les slots non utilisés |
| Pas de `front_handle` | `connect_request` sans handle de front | fournir un handle non vide |
| Pas de `front_session_handle` | session de partie non corrélée | fournir un `session_id` non vide |
| `version_response` avec `api_version_ok=false` | version refusée | mettre `true` si le build est supporté |
| Deck non recopié | deck minimal en partie | copier `steam_login_request_data.deck` |

**Limites** :

- Le contrat complet du lobby et du matchmaking n'est pas validé par un test à
  deux comptes Steam réels.
- Les champs exacts que le client déréférence sans test n'ont pas été énumérés
  un par un ; la règle « tous les sous-messages de premier niveau présents »
  est une stratégie empirique validée par FrontEmu.
- Le rôle exact de `environment_name`, `server_flags` et `current_season` dans
  l'UI n'est pas prouvé.
- La validation du ticket est absente de FrontEmu ; voir
  [`07_securite_et_modele_de_confiance.md`](07_securite_et_modele_de_confiance.md).
