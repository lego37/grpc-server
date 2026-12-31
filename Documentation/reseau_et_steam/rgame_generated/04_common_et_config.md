# 04 — Identité, profil, progression et configuration de service

**Rôle** : documenter la couche `CommonPb` partagée par tous les services :
identité, profil, decks, cosmétiques, progression, récompenses, ratings, puis
l'arbre complet des **55 messages de configuration sans descripteur** et leur
portée réelle sur le réseau.

**Preuves** : `RGame.Generated/CommonPb` (258 fichiers, 211 messages,
35 énumérations), `common_pb.recovered.proto`, `common_data_pb.recovered.proto`,
`common_reward_pb.recovered.proto`, `common_game_pb.recovered.proto`,
`RGame/Uncapped/ServiceDataConfigDefinition.cs`,
`RGame/Uncapped/ProtocolUtil.cs`, et l'inventaire
[`inventory.json`](../preuves/2026-10-31/rgame_generated/inventory.json).

**Annexe exhaustive** : [`annexes/CommonPb.md`](annexes/CommonPb.md).
Les 55 configs sont aussi listées dans
[`annexes/sans_descripteur.md`](annexes/sans_descripteur.md) et commentées
dans [`07_messages_sans_descripteur.md`](07_messages_sans_descripteur.md).

---

## 1. Périmètre

`CommonPb` n'est pas un service : c'est la bibliothèque de types partagés.
Ses 211 messages se répartissent en huit familles :

| Famille | Exemples | Portée |
|---|---|---|
| Identité et handles | `PlayerHandle`, `PlayerHandleWithName`, `PlayerGameHandle`, `ServiceHandle` | tous les flux |
| Profil et compte | `ProfileData`, `AccountData`, `CosmeticLoadout`, `ProfileLocks` | front, compte, données |
| Progression | `PlayerProgression`, `PlayerSeasonalProgression`, `QuestRuntimeState` | front, compte, récompenses |
| Récompenses | `Reward`, `GrantedNewReward`, `Entitlement` | front, récompenses, jeu |
| Partie | `GameConfig`, `GameData`, `GamePlayerInfo`, `GameConnectionInfo` | front, jeu |
| Social et matchmaking | `LobbyState`, `MatchmakingQueueUpdate`, `MatchmakingRating` | front, party, matchmaking |
| Configuration de service | 55 messages sans descripteur | **hors flux** (voir §6) |
| Divers | versions, erreurs, expériences A/B, BI | tous |

Le namespace contient aussi 35 énumérations. Comme partout dans ce build, les
libellés C# ont perdu le préfixe proto : **comparer par numéro**, pas par nom.

## 2. Identité et handles

### 2.1 `PlayerHandle`

```proto
message PlayerHandle {
  uint64 steam_id = 1;
  bool is_aliased = 2;
}
```

C'est l'identité minimale : un SteamID64. `is_aliased` indique que le compte
est un alias local (debug, juge, IA) et non un compte Steam réel.

### 2.2 `PlayerHandleWithName`

| # | Champ | Type | Notes |
|---:|---|---|---|
| 1 | `player_handle` | `PlayerHandle` | identité |
| 2 | `player_name` | `string` | pseudo affiché |
| 3 | `player_name_loc_key_id` | `int64` | clé de localisation, `0` si absent |
| 4 | `filtered_name` | `string` | pseudo après filtrage |

Le client envoie souvent les deux formes : `player_name` pour l'affichage,
`filtered_name` pour le nom validé par le serveur. Un serveur de test peut
recopier `player_name` dans `filtered_name`.

### 2.3 `PlayerGameHandle`

| # | Champ | Type | Notes |
|---:|---|---|---|
| 1 | `player_handle_with_name` | `PlayerHandleWithName` | identité complète |
| 2 | `ai_profile_id` | `uint32` | **non nul = joueur IA** |

C'est le handle utilisé dans le jeu (`ConnectRequest`, `JoinGame`,
`InputActionsByPlayer`, `GamePlayerInfo`). `ai_profile_id = 0` désigne un
humain. Un serveur doit refuser un `ai_profile_id` inconnu de sa configuration
IA, pas le traiter comme un humain.

### 2.4 Autres handles

| Type | Champ | Usage |
|---|---|---|
| `GameHandle` | `game_name = 1` | nom de partie, repris du front au jeu |
| `ServiceHandle` | `handle = 1` | identifiant d'un service ou d'un front |
| `PlayerSessionHandle` | `session_id = 1` | session ouverte au login |
| `ProfileId` | `profile_id = 1` (string) | identifiant de profil |

`GameHandle` n'a **qu'un champ** : le nom. Toute la localisation passe par
`GameConnectionInfo.address` / `port`. Ne pas inventer un `game_id` numérique.

## 3. Profil et compte

### 3.1 `ProfileData` (16 champs, tags 1–5, 7–9, 11–18)

| # | Champ | Type | Notes |
|---:|---|---|---|
| 1 | `id` | `ProfileId` | identifiant |
| 2 | `name` | `string` | pseudo |
| 3 | `steam_id` | `uint64` | identité |
| 4 | `is_alias` | `bool` | alias |
| 5 | `decks` | repeated `Deck` | decks sauvegardés |
| 7 | `selected_deck` | `Deck` | deck actif |
| 8 | `last_session` | `ServiceHandle` | dernier front utilisé |
| 9 | `profile_locks` | `ProfileLocks` | verrous |
| 11 | `is_developer` | `bool` | compte développeur |
| 12 | `progression` | `PlayerProgression` | progression complète |
| 13 | `migration_version` | `uint32` | version de migration |
| 14 | `session_start` | `SessionTime` | début de session |
| 15 | `session_end` | `SessionTime` | fin de session |
| 16 | `account_data` | `AccountData` | flags, historique, ratings, sondages |
| 17 | `last_game_info` | `GameConnectionInfo` | dernière partie |
| 18 | `cosmetic_loadout` | `CosmeticLoadout` | cosmétiques équipés |

Les tags **6 et 10 n'existent pas**. `SessionTime` ne porte qu'un
`session_time_ms` (`int64`) ; c'est une durée, pas un timestamp Unix.

### 3.2 `AccountData`

| # | Champ | Type |
|---:|---|---|
| 1 | `feature_flags` | `uint64` |
| 2 | `game_history` | `RecentGameHistory` |
| 3 | `ratings` | `RatingsData` |
| 4 | `ai_difficulty_level` | `int32` |
| 5 | `surveys_completed` | `SurveysCompleted` |

`feature_flags` est un **bitmask** : le client teste des bits, pas des
valeurs. Un serveur qui renvoie `0` désactive toutes les fonctionnalités
optionnelles ; il doit au minimum recopier les flags du profil qu'il a reçu.

### 3.3 `ProfileLocks`

`login_lock_ms` (1) et `progression_lock_ms` (2), tous deux `int64`. Ils
protègent une session contre deux connexions simultanées et contre une
écriture de progression concurrente. FrontEmu les renseigne mais ne les
applique pas ; un serveur réel doit les respecter.

### 3.4 Decks et cosmétiques

`Deck` (3 champs) :

| # | Champ | Type | Notes |
|---:|---|---|---|
| 1 | `units` | repeated `uint32` | IDs d'unités |
| 2 | `active_ability_groups` | repeated `uint32` | groupes d'aptitudes |
| 3 | `entitlements` | repeated `Entitlement` | droits attachés |

`Entitlement` : `inventory_service_id` (1, `uint32`) et `cosmetic_asset_keys`
(3, repeated `uint32`). Le tag 2 n'existe pas.

`CosmeticLoadout` a 12 emplacements, tous de type `Cosmetic` :
`fatality` (1), `army_color` (2), `hq_skin` (3), `expansion_skin` (4),
`worker_skin` (5), `portrait` (6), `banner` (7), `emote1`–`emote4` (8–11),
`spray` (12). `Cosmetic` ne porte qu'un `id` (`int32`). Un emplacement absent
signifie « cosmétique par défaut ».

## 4. Progression et récompenses

### 4.1 `PlayerProgression` (6 champs)

| # | Champ | Type |
|---:|---|---|
| 1 | `proving_grounds` | `ProgressionState` |
| 2 | `global_stat_source` | `StatSourceCollection` |
| 3 | `current_season` | `PlayerSeasonalProgression` |
| 4 | `last_played_season` | `PlayerSeasonalProgression` |
| 5 | `daily_quests` | repeated `DailyQuestProgression` |
| 6 | `daily_login_reward_track` | `DailyLoginRewardTrackState` |

`PlayerSeasonalProgression` : `season_id` (1), `battle_pass` (2),
`stat_source` (3), repeated `weekly_quests` (4).

`StatSourceCollection` est le bloc de compteurs :

| # | Champ | Type |
|---:|---|---|
| 1 | `source_type` | `ProgressionSourceType` (`Global = 0`, `Season = 1`, `Local = 2`) |
| 2 | `source_key` | `ProgressionKey` |
| 3 | `stats` | repeated `StatSource` |

`StatSource` : `stat` (`CriterionStat`) + `value` (`uint64`).
`CriterionStat` : `stat_type` (`CriterionStatType`). Les 20+ valeurs de
`CriterionStatType` couvrent les ressources, les kills, les pertes, les
bâtiments techniques, les parties classées et les parties PG. La table
complète est dans l'annexe.

### 4.2 États d'exécution

| Type | Champs | Rôle |
|---|---|---|
| `ProgressionRuntimeState` | `progression_config` (1), `progression_state` (2), `optional_stat_source` (3) | un palier de progression |
| `ProgressionItemState` | `id` (1), `state` (2), `granted_reward` (3), `steam_request_id` (4), `unix_time_seconds` (5) | un item et son état |
| `SeasonRuntimeState` | `battle_pass` (1), `season_id` (2), `season_stat_source` (3), `weekly_quests` (4) | saison en cours |
| `QuestRuntimeState` | `quest_config` (1), `quest_state` (2), `optional_stat_source` (3) | quête |
| `WeeklyQuestsRuntimeState` | `quests` (1) | quêtes hebdomadaires |
| `BattlePassRuntimeState` | `battle_pass_free` (1), `battle_pass_paid` (2), `battle_pass_entitlement_id` (3) | passe de combat |
| `DailyLoginRewardTrackRuntimeState` | `daily_login_reward_track_config` (1), `daily_login_reward_track_state` (2) | connexions quotidiennes |

`RewardState` : `None = 0`, `Pending = 1`, `Granted = 2`. Un item `Pending`
n'a pas encore été crédité sur Steam ; `steam_request_id` permet de rendre le
crédit idempotent.

### 4.3 Ratings et historique

`MatchmakingRating` (13 champs) :

| # | Champ | Type |
|---:|---|---|
| 1 | `mmr` | `double` |
| 2 | `variance` | `double` |
| 3 | `external_rating_prev` | `int32` |
| 4 | `external_rating` | `int32` |
| 5 | `min_mmr` | `double` |
| 6 | `game_mode` | `GameMode` |
| 7 | `current_streak` | `int32` |
| 8 | `games_played` | `int32` |
| 9 | `games_won` | `int32` |
| 10 | `player_handle` | `PlayerGameHandle` |
| 11 | `league_prev` | `MatchmakingLeague` |
| 12 | `league` | `MatchmakingLeague` |
| 13 | `updated_external_team_rating` | `int32` |

`MatchmakingLeague` : `None = 0`, `Iron = 1`, `Bronze = 2`, `Silver = 3`,
`Gold = 4`, `Platinum = 5`, `Emerald = 6`, `Diamond = 7`, `Legend = 8`.

`RatingsData` contient trois ratings : `rating1_v1` (1), `rating2_v2` (2),
`rating2_vai` (3). Le mode 2vAI a donc son propre rating.

`RecentGameHistory` : repeated `GamePlayedRecord` (1).
`GamePlayedRecord` : `unix_time_seconds` (1), `game_handle` (2), `reward` (3),
`reward_state` (4), `steam_request_id` (5).

### 4.4 Récompenses

`Reward` (4 champs utiles) :

| # | Champ | Type |
|---:|---|---|
| 1 | `reward_type` | `RewardType` (`Entitlement = 0`, `FeatureUnlock = 1`, `Stat = 2`) |
| 5 | `entitlement` | `RewardItemEntitlementList` |
| 6 | `feature_unlock` | `RewardItemFeatureUnlockList` |
| 7 | `stats` | `RewardItemStatList` |

Les tags 2–4 n'existent pas. Chaque liste contient un repeated `list` du type
d'item correspondant.

`GrantedNewReward` est un `oneof` qui commence à **10**, pas à 1 :

| # | Cas | Type |
|---:|---|---|
| 10 | `progression_reward` | `EndOfGameProgressionReward` |
| 11 | `game_played_reward` | `EndOfGameGamePlayedReward` |
| 12 | `quest_reward` | `EndOfGameQuestReward` |
| 13 | `daily_login_reward` | `DailyLoginReward` |
| 14 | `social_link_reward` | `SocialLinkReward` |

C'est le type utilisé par `EndOfGameResponse.new_rewards` et
`ServiceEventResponse.new_rewards`. Un serveur qui construit une récompense
doit remplir le bon cas ; un `GrantedNewReward` vide est ignoré par le client.

## 5. Le bloc « partie » de `CommonPb`

`CommonPb` porte la plupart des types du jeu, mais pas `GameConfig` ni
`GameData`, qui sont dans `GamePb`. Les types utiles au front et au jeu :

| Type | Champs | Rôle |
|---|---|---|
| `GameConnectionInfo` | 6 | adresse, port, `game_handle`, cible spectateur, date, flag |
| `GamePlayerInfo` | 25 (tags 1–10, 16, 18–31) | résultat complet d'un joueur |
| `EndOfGameRequest` | 18 | requête de fin de partie |
| `EndOfGameResponse` | 6 | progression et récompenses |
| `GameConfigParameters` | 3 | versions API, build, profil DLL |
| `PracticeVsAIInitiation` | enum | origine du mode entraînement |

`GamePlayerInfo` est détaillé dans [`03_game.md`](03_game.md) §9.1. Les tags
11–15 et 17 n'existent pas.

## 6. Configuration de service : les 55 messages sans descripteur

### 6.1 Pourquoi ils n'ont pas de `.proto`

Les 55 messages `CommonPb` sans descripteur proviennent de deux fichiers dont
les `FileDescriptorProto` n'ont pas été récupérés :

- `common_service_data_pb.proto` (configuration de service) ;
- `bi_server_common_pb.proto` (socle BI, ici `DispatchBase`).

Le C# généré prouve **tags, types et labels**. Les noms snake_case sont
**dérivés** du nom C# et marqués `†` dans les annexes. Ne pas les présenter
comme des noms proto certifiés.

### 6.2 Racine `ServiceDataConfig`

`ServiceDataConfig` a 8 branches, toutes optionnelles :

| # | Champ | Type | Rôle |
|---:|---|---|---|
| 1 | `progression_config` | `ProgressionManagementConfig` | progression, quêtes, saisons |
| 2 | `free_unit_rotation_config` | `FreeUnitRotationManagementConfig` | rotation d'unités gratuites |
| 3 | `matchmaking_region_config` | `MatchmakingRegionManagementConfig` | pays → région |
| 4 | `ai_config` | `AIManagementConfig` | profils, decks et triche IA |
| 5 | `service_general_settings_config` | `ServiceGeneralSettingsConfig` | décalage temporel |
| 6 | `social_link_config` | `SocialLinkConfig` | récompenses de lien social |
| 7 | `survey_config` | `SurveyManagementConfig` | sondages |
| 8 | `restricted_region_config` | `RestrictedRegionManagementConfig` | noms et régions restreints |

Le tag 9+ n'existe pas. `UnreleasedGameDataConfig` est une seconde racine,
avec un seul champ `units` (1, repeated `uint32`).

### 6.3 Arbre complet

`†` = message sans descripteur. Les nombres entre parenthèses sont le nombre
de champs.

```text
ServiceDataConfig (8)
├─ ProgressionManagementConfig (9) †
│  ├─ ProvingGrounds: ProvingGroundsManagementConfig (1) †
│  │  └─ AbGroups: ABTestingGroupProvingGrounds (1) †
│  ├─ SoftCurrencyBundleSizes: SoftCurrencyGrantBundleSize (2) †
│  ├─ OnboardingGraduationConditionsConfig (1) †
│  │  └─ OnboardingGraduationConditions (3) †
│  ├─ SeasonManagement: SeasonManagementConfig (2) †
│  │  ├─ CurrentSeason: SeasonConfig (2) †
│  │  │  └─ BattlePass: BattlePassConfig (3) †
│  │  └─ WeeklyQuestsManagement: WeeklyQuestsManagementConfig (1) †
│  │     └─ WeeklyQuests: WeeklyQuestsConfig (3) †
│  │        └─ AbGroups: ABTestingGroupQuestIds (1) †
│  ├─ QueueRewardConditions: MatchmakingQueueRewardConditions (3) †
│  ├─ DailyQuestsManagement: DailyQuestsManagementConfig (1) †
│  │  └─ DailyQuests: DailyQuestsConfig (2) †
│  ├─ QuestConfigs: QuestConfig (4)          [descripteur]
│  │  ├─ Reward: Reward (4)                  [descripteur]
│  │  └─ Criteria: ProgressionCriteria (2)   [descripteur]
│  ├─ DailyLoginRewardsTrack: DailyLoginRewardTrackConfig (2) [descripteur]
│  │  └─ Items: DailyLoginRewardItemConfig (2) [descripteur]
│  └─ ProgressionConfigs: ProgressionConfig (2) [descripteur]
│     └─ Items: ProgressionItemConfig (3)    [descripteur]
├─ FreeUnitRotationManagementConfig (1) †
│  └─ FreeRotationList: FreeUnitRotationConfig (2) †
├─ MatchmakingRegionManagementConfig (1) †
│  └─ RegionMappings: MatchmakingRegionMapping (2) †
├─ AIManagementConfig (5) †
│  ├─ ConfigsByGameMode: AIConfigsByGameMode (4) †
│  │  ├─ OpponentAiProfilesByWeight: AIProfileByWeight (2) †
│  │  │  └─ AiProfile: AIConfig (6) †
│  │  │     ├─ AiProfileRating: AIRating (2) †
│  │  │     ├─ Decks: AIDeck (2) †
│  │  │     ├─ CheatModifiersByRating: AICheatModifierByRating (2) †
│  │  │     └─ CheatModifiersByDifficultyLevel: map<int32, AICheatModifier> †
│  │  ├─ TeammateAiProfilesByWeight: AIProfileByWeight (2) †
│  │  └─ PgProfilesByWins: map<uint32, AIConfig> †
│  ├─ NameConfig: AIPlayerNameConfig (2) †
│  │  ├─ AiNames: PlayerName (2) †
│  │  └─ CategoryWeights: PlayerNameCategoryWeightsByRegion (2) †
│  ├─ CharacterPresets: AICharacter (2) †
│  │  └─ CharacterDef: AICharacterDefinition (3) †
│  │     └─ Cosmetic: AICosmetic (2) †
│  ├─ RandomizeCosmeticOptions: AICosmeticCollection (12) †
│  └─ AbTestBotConfig: ABTestingBotConfig (2) †
│     ├─ PostPgConfig: ABTestingPostPGBotConfig (1) †
│     │  └─ LosingBotProbs: ABTestingLosingBotProbabilityValues (1) †
│     │     └─ Values: ABTestingProbabilityValue (3) †
│     └─ InPgConfig: ABTestingInPGBotConfig (1) †
│        └─ DifficultyConfigGroups: ABTestingBotDifficultyConfigGroup (1) †
│           └─ DifficultyAdjustmentsByGameMode: ABTestingPGBotDifficultyAdjustmentByGameMode (2) †
│              └─ DifficultyAdjustments: ABTestingBotDifficultyAdjustment (5) †
├─ ServiceGeneralSettingsConfig (1) †
├─ SocialLinkConfig (1) †
│  └─ RewardConfig: SocialLinkRewardConfig (1) †
│     └─ RewardItems: SocialLinkRewardItemConfig (2) †
├─ SurveyManagementConfig (2) †
│  └─ Development/Production: SurveyEnvironmentConfig (8) †
│     └─ Survey1A..Survey3: SurveyConfig (4) [descripteur]
│        └─ SurveyCriteria (1) [descripteur]
└─ RestrictedRegionManagementConfig (2) †
   └─ NameConfig: RestrictedPlayerNameConfig (5) †
      └─ CategoryWeights: PlayerNameCategoryWeightsByCountryCode (2) †
```

Total : **54 messages sans descripteur atteignables** depuis
`ServiceDataConfig` et `UnreleasedGameDataConfig`, plus **1 orphelin**
(`AICheatModifierByDifficultyLevel`).

### 6.4 Les branches en détail

**Progression** — `ProgressionManagementConfig` (9 champs) :

| # | Champ | Type |
|---:|---|---|
| 1 | `proving_grounds` | `ProvingGroundsManagementConfig` |
| 2 | `soft_currency_bundle_sizes` | repeated `SoftCurrencyGrantBundleSize` |
| 3 | `onboarding_graduation_conditions_config` | `OnboardingGraduationConditionsConfig` |
| 4 | `season_management` | `SeasonManagementConfig` |
| 5 | `queue_reward_conditions` | repeated `MatchmakingQueueRewardConditions` |
| 6 | `daily_quests_management` | `DailyQuestsManagementConfig` |
| 7 | `quest_configs` | repeated `QuestConfig` |
| 8 | `daily_login_rewards_track` | `DailyLoginRewardTrackConfig` |
| 9 | `progression_configs` | repeated `ProgressionConfig` |

`SoftCurrencyGrantBundleSize` : `entitlement_id` (1, `uint32`) et
`bundled_amount` (2, `uint32`). C'est la taille des paquets de monnaie douce,
pas un prix.

`OnboardingGraduationConditions` : `total_ranked_games_played` (1, `uint64`),
`external_rating_threshold` (2, `int32`), `total_games_played` (3, `uint64`).

`SeasonConfig` : `season_id` (1), `battle_pass` (2).
`BattlePassConfig` : `battle_pass_free_progression_id` (1),
`battle_pass_paid_progression_id` (2), `battle_pass_entitlement_id` (3).

`MatchmakingQueueRewardConditions` : `queue_type` (1, `GameMode`),
`xp_earned_per_minute` (2, `double`), `xp_earned_max` (3, `double`). Le nom
`queue_type` est dérivé ; le type est bien `GameMode`.

**Rotation** — `FreeUnitRotationManagementConfig` : repeated
`free_rotation_list` (1). `FreeUnitRotationConfig` : `unit_list` (1,
repeated `uint32`) et `unix_time_start_seconds` (2, `int64`).

**Régions** — `MatchmakingRegionMapping` : `country` (1, `Country`) et
`matchmaking_region` (2, `Region`). `Country` est un message à un champ
`country_code` (string), pas une énumération.

**IA** — `AIManagementConfig` a 5 champs utiles : `configs_by_game_mode` (1),
`name_config` (2), `character_presets` (3), `randomize_cosmetic_options` (4),
`ab_test_bot_config` (6). Le tag 5 n'existe pas.

`AIConfig` (6 champs) :

| # | Champ | Type | Notes |
|---:|---|---|---|
| 1 | `losing_ai` | `bool` | IA qui doit perdre |
| 2 | `ai_profile_id` | `uint32` | identifiant |
| 3 | `ai_profile_rating` | `AIRating` | MMR et variance |
| 4 | `decks` | repeated `AIDeck` | decks possibles |
| 5 | `cheat_modifiers_by_rating` | repeated `AICheatModifierByRating` | triche par rating |
| 6 | `cheat_modifiers_by_difficulty_level` | map<int32, `AICheatModifier`> | triche par difficulté |

`AICheatModifier` : `resource_multiplier` (1), `army_damage_multiplier` (2),
`army_health_multiplier` (3), tous `int64`. Ce sont des multiplicateurs
entiers, pas des pourcentages.

`AICheatModifierByDifficultyLevel` (orphelin) a un trou :

| # | Champ | Type |
|---:|---|---|
| 1 | `difficulty_level` | `int32` |
| 3 | `cheat_modifier` | `AICheatModifier` |

Le tag **2 n'existe pas**. Ce message n'est référencé par aucun champ du C#
généré : ne pas l'utiliser comme source de vérité. La map
`AIConfig.cheat_modifiers_by_difficulty_level` le remplace.

`AICosmeticCollection` a 12 listes d'IDs (bannières, portraits, skins de core,
couleurs d'armée, skins d'expansion, de worker, fatalités, sprays, emotes
intro/défaite/victoire/well-played). C'est un réservoir de cosmétiques
aléatoires pour les IA.

**Social** — `SocialLinkConfig` : `reward_config` (1,
`SocialLinkRewardConfig`). `SocialLinkRewardConfig` : repeated `reward_items`
(1). `SocialLinkRewardItemConfig` : `id` (1, `uint32`) et `reward` (2,
`Reward`).

**Sondages** — `SurveyManagementConfig` a deux environnements, `development`
(1) et `production` (2), chacun `SurveyEnvironmentConfig` (8 champs) :
`survey1_a` (1), `survey1_b` (2), `survey2` (3), `survey3` (4),
`days_between_surveys` (5), `games_won_before_showing_first_survey` (6),
`games_won_before_showing_first_survey_rpb` (7),
`days_before_survey1_b_shown` (8). Les quatre `SurveyConfig` sont des
messages à descripteur : `survey_id` (1), `survey_url` (2), `survey_number`
(3), `survey_criteria` (4).

**Régions restreintes** — `RestrictedPlayerNameConfig` : repeated `names` (1),
repeated `category_weights` (2), repeated `restricted_regions` (3),
repeated `restricted_country_codes` (4), repeated `default_weights` (5).

### 6.5 Champs à trous

Les trous suivants sont prouvés et **normatifs** :

| Message | Tags présents | Tag absent |
|---|---|---|
| `AICheatModifierByDifficultyLevel` | 1, 3 | 2 |
| `AIManagementConfig` | 1–4, 6 | 5 |
| `ProfileData` | 1–5, 7–9, 11–18 | 6, 10 |
| `Reward` | 1, 5–7 | 2–4 |
| `Entitlement` | 1, 3 | 2 |
| `GrantedNewReward` | 10–14 | 1–9 |

Ne jamais « combler » un trou : un ancien champ retiré ne doit pas être
réutilisé.

## 7. Portée réseau réelle de la configuration

### 7.1 `ServiceDataConfig` ne circule pas

Aucune enveloppe récupérée ne contient de champ `ServiceDataConfig`. Le C#
généré ne le référence que par lui-même et par les méthodes `ToProto(...)` des
définitions ScriptableObject (`RGame/Uncapped/*Definition.cs`). Le client
**construit** cette configuration localement à partir des assets Unity :

```text
ServiceDataConfigDefinition (ScriptableObject)
  → ToProto() → CommonPb.ServiceDataConfig
  → utilisé par les définitions pour résoudre les IDs croisés
```

`ProtocolUtil.BuildUnreleasedGameDataConfig()` existe mais n'est appelé nulle
part dans le code `RGame` décompilé. Il ne faut pas en déduire un envoi sur le
fil.

**Conséquence** : un serveur ne peut pas recevoir la config de service du
client. Il doit la posséder (fichier, base, assets exportés) ou la
reconstruire. FrontEmu ne l'utilise pas : il renvoie des réponses minimales.

### 7.2 Les deux seuls types de config réellement sur le fil

| Type | Référencé par | Sens |
|---|---|---|
| `FreeUnitRotationConfig` | `FrontPb.LoginResponse.free_unit_rotation` (8) et `FrontPb.FreeUnitRotationChangedNotification.free_unit_rotation` (1) | serveur → client |
| `AICheatModifier` | `CommonPb.AIPlayerInfo.ai_cheat_modifier` (6) | serveur → client, via le jeu |

`AIPlayerInfo` voyage dans `GamePlayerInfo.ai_player_info` (9), donc dans
`EndOfGameRequest` et dans les résultats de partie. Sur le fil, c'est le seul
endroit identifié où un serveur doit sérialiser un `AICheatModifier`.

### 7.3 Ce que cela implique pour un serveur

1. **Ne pas attendre `ServiceDataConfig`** dans un message client.
2. **Stocker la config côté serveur** : elle n'est pas fournie par le client.
3. **N'envoyer que `FreeUnitRotationConfig`** au login et lors d'un
   changement ; le reste est de la configuration interne.
4. **Ne pas déduire la difficulté IA** de la config de service : elle arrive
   par `AIPlayerInfo`, `MatchmakingPartyMember.ai_difficulty_level` et
   `AccountData.ai_difficulty_level`.
5. **Traiter `UnreleasedGameDataConfig` comme un filtre local** d'unités non
   sorties, pas comme un message réseau.

## 8. Énumérations `CommonPb` utiles

| Énumération | Valeurs | Notes |
|---|---|---|
| `GameMode` | 0 `ModeNone`, 1 `Mode1V1`, 2 `Mode2V2`, 3 `ModeFtue`, 4 `Mode1Vai`, 5 `Mode2Vai`, 100 `ModeTempFtueTutorial2` | le préfixe `Mode` est conservé |
| `Region` | 0 `Us`, 1 `Eu`, 2 `Asia` | pas de `None` |
| `PartyType` | 0 `None`, 1 `Group`, 2 `Challenge1V1`, 3 `CustomLobby`, 4 `Debug2Vai` | |
| `MatchmakingLeague` | 0 `None` … 8 `Legend` | |
| `LobbyStatus` | 0 `None`, 1 `Open`, 2 `Full`, 3 `Closed`, 4 `GameReadyToStart`, 5 `GameStarting` | |
| `RewardType` | 0 `Entitlement`, 1 `FeatureUnlock`, 2 `Stat` | |
| `ProgressionSourceType` | 0 `Global`, 1 `Season`, 2 `Local` | |
| `RewardState` | 0 `None`, 1 `Pending`, 2 `Granted` | |
| `ProgressionOperator` | 0 `And`, 1 `Or` | |
| `CriterionOperator` | 0 `EqualToOrGreaterThan` | une seule valeur |

La liste exhaustive des 35 énumérations est dans
[`annexes/CommonPb.md`](annexes/CommonPb.md) et
[`annexes/index_enums.md`](annexes/index_enums.md).

## 9. Règles d'implémentation

1. **Comparer les enums par numéro** : les libellés C# n'ont pas le préfixe
   proto.
2. **Ne pas confondre `PlayerHandle` et `PlayerHandleWithName`** : le second
   porte le pseudo et le nom filtré.
3. **`ai_profile_id != 0` = IA** ; le traiter comme tel dans le jeu.
4. **Recopier `feature_flags`** : un `0` désactive des fonctionnalités.
5. **Respecter `profile_locks`** : une session à la fois par profil.
6. **`GrantedNewReward` commence à 10** : ne pas écrire un cas 1.
7. **Ne pas transporter `ServiceDataConfig`** : il n'a pas de champ
   d'enveloppe.
8. **Ne pas réutiliser les tags manquants**.
9. **Les noms des 55 configs sont dérivés** : les marquer `†` dans toute
   documentation ou tout code généré.

## 10. Limites

- Les unités et plages des champs de config ne sont pas dans le code généré :
  les noms C# sont explicites, mais `resource_multiplier` reste un `int64`
  sans échelle documentée.
- `ServiceDataConfig` n'a jamais été observé sur le fil ; son rôle exact
  (export éditeur, base interne, autre service) est une **limite externe**
  (jamais observé sur le fil ; backend non livré).
- Les deux `.proto` manquants ne sont pas récupérés : les noms snake_case des
  55 configs sont dérivés.
- `AICheatModifierByDifficultyLevel` est orphelin ; son usage historique
  n'est pas prouvé.
- Les valeurs de `feature_flags` ne sont pas énumérées dans le C# généré :
  les bits sont une **limite (méthode)** — déduits des tests du client, sans
  table d'énumération.
