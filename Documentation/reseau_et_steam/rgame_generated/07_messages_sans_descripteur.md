# 07 — Les 56 messages sans descripteur

**Rôle** : recenser et documenter les messages dont le `FileDescriptorProto`
n'a pas été récupéré : 55 messages `CommonPb` de configuration de service et
`BusinessIntelligencePb.DispatchBase`. Pour chacun, les **numéros, types et
labels sont prouvés** par le C# généré ; les **noms snake_case sont dérivés**
et marqués `†`.

**Preuves** : `RGame.Generated/CommonPb/*.cs` et
`BusinessIntelligencePb/DispatchBase.cs`, l'inventaire
[`inventory.json`](../preuves/2026-10-31/rgame_generated/inventory.json),
les annexes [`sans_descripteur.md`](annexes/sans_descripteur.md) et
[`CommonPb.md`](annexes/CommonPb.md).

**Sources manquantes** : `common_service_data_pb.proto` et
`bi_server_common_pb.proto`. Le build contient 39 classes `*Reflection` ;
37 ont livré un descripteur, ces deux fichiers sont les seuls absents.

---

## 1. Pourquoi ces messages existent quand même

Un message protobuf généré en C# contient toujours :

- une classe `sealed` avec les propriétés ;
- des constantes `XxxFieldNumber` ;
- un `MessageParser<T>` ;
- un `MergeFrom` / `WriteTo` ;
- un `*Reflection` qui enregistre le `FileDescriptor`.

Même sans le `.proto`, la classe et les constantes suffisent à prouver le
**contrat binaire** : numéro, type, label (`optional` / `repeated` / `map`),
appartenance à un `oneof`. C'est ce que fait l'extracteur
`serveur/analysis/rgame_generated_inventory.py`.

Ce qui manque :

- le **nom proto exact** (snake_case) ;
- le **package** et le nom du fichier ;
- les éventuelles options de fichier ou de champ ;
- les commentaires et les valeurs par défaut explicites.

## 2. Méthode de nommage dérivé

Les noms de la colonne « champ » sont les noms C#. Pour un `.proto`
reconstruit, appliquer :

```text
PascalCase → snake_case
ProgressionConfig        → progression_config
AiProfileId              → ai_profile_id
CheatModifiersByRating   → cheat_modifiers_by_rating
```

Cas particuliers :

- `AIConfig` → `ai_config` (pas `a_i_config`) ;
- `AICheatModifier` → `ai_cheat_modifier` ;
- `ABTesting...` → `ab_testing...` ;
- `ProfileId_` (dans `ProfileId`) → `profile_id` ;
- `Rpb` (dans `GamesWonBeforeShowingFirstSurveyRpb`) reste `rpb` ;
- `Ai` en début de champ → `ai_` (`AiProfile` → `ai_profile`).

Ces noms sont **dérivés**, pas certifiés. Un serveur qui régénère du code
depuis un `.proto` reconstruit doit accepter que les noms diffèrent du retail :
seuls les **numéros** comptent sur le fil.

## 3. Les 55 messages `CommonPb`

`†` implicite pour tout le tableau. `Nb` = nombre de champs. Les types
`RepeatedField<T>` sont notés `repeated T` ; `MapField<K,V>` est noté
`map<K,V>`.

| Message | Nb | Champs (tag, nom C#, type) |
|---|---:|---|
| `ABTestingBotConfig` | 2 | 1 `PostPgConfig` ABTestingPostPGBotConfig; 2 `InPgConfig` ABTestingInPGBotConfig |
| `ABTestingBotDifficultyAdjustment` | 5 | 1 `WinThreshold` int; 2 `NumConsecutiveWins` uint; 3 `WinAdjustmentValue` int; 4 `NumConsecutiveLosses` uint; 5 `LossAdjustmentValue` int |
| `ABTestingBotDifficultyConfigGroup` | 1 | 1 `DifficultyAdjustmentsByGameMode` repeated ABTestingPGBotDifficultyAdjustmentByGameMode |
| `ABTestingGroupProvingGrounds` | 1 | 1 `ProgressionId` uint |
| `ABTestingGroupQuestIds` | 1 | 1 `QuestIds` repeated uint32 |
| `ABTestingInPGBotConfig` | 1 | 1 `DifficultyConfigGroups` repeated ABTestingBotDifficultyConfigGroup |
| `ABTestingLosingBotProbabilityValues` | 1 | 1 `Values` repeated ABTestingProbabilityValue |
| `ABTestingPGBotDifficultyAdjustmentByGameMode` | 2 | 1 `GameMode` GameMode; 2 `DifficultyAdjustments` repeated ABTestingBotDifficultyAdjustment |
| `ABTestingPostPGBotConfig` | 1 | 1 `LosingBotProbs` repeated ABTestingLosingBotProbabilityValues |
| `ABTestingProbabilityValue` | 3 | 1 `Value` double; 2 `MinRating` int; 3 `MaxRating` int |
| `AICharacter` | 2 | 1 `Id` uint; 2 `CharacterDef` AICharacterDefinition |
| `AICharacterDefinition` | 3 | 1 `NameLocKeyId` long; 2 `Deck` Deck; 3 `Cosmetic` AICosmetic |
| `AICheatModifier` | 3 | 1 `ResourceMultiplier` long; 2 `ArmyDamageMultiplier` long; 3 `ArmyHealthMultiplier` long |
| `AICheatModifierByDifficultyLevel` | 2 | 1 `DifficultyLevel` int; **3** `CheatModifier` AICheatModifier |
| `AICheatModifierByRating` | 2 | 1 `Rating` AIRating; 2 `CheatModifier` AICheatModifier |
| `AIConfig` | 6 | 1 `LosingAi` bool; 2 `AiProfileId` uint; 3 `AiProfileRating` AIRating; 4 `Decks` repeated AIDeck; 5 `CheatModifiersByRating` repeated AICheatModifierByRating; 6 `CheatModifiersByDifficultyLevel` map<int32,AICheatModifier> |
| `AIConfigsByGameMode` | 4 | 1 `GameMode` GameMode; 2 `OpponentAiProfilesByWeight` repeated AIProfileByWeight; 3 `TeammateAiProfilesByWeight` repeated AIProfileByWeight; 4 `PgProfilesByWins` map<uint32,AIConfig> |
| `AICosmetic` | 2 | 1 `BannerId` uint; 2 `PortraitId` uint |
| `AICosmeticCollection` | 12 | 1 `BannerIds` repeated uint32; 2 `PortraitIds` repeated uint32; 3 `CoreSkinIds` repeated uint32; 4 `ArmyColorIds` repeated uint32; 5 `ExpansionSkinIds` repeated uint32; 6 `WorkerSkinIds` repeated uint32; 7 `FatalitySkinIds` repeated uint32; 8 `SprayIds` repeated uint32; 9 `EmoteIntroIds` repeated uint32; 10 `EmoteLoseIds` repeated uint32; 11 `EmoteWinIds` repeated uint32; 12 `EmoteWellPlayedIds` repeated uint32 |
| `AIDeck` | 2 | 1 `Deck` Deck; 2 `CharacterPresetId` uint |
| `AIManagementConfig` | 5 | 1 `ConfigsByGameMode` repeated AIConfigsByGameMode; 2 `NameConfig` AIPlayerNameConfig; 3 `CharacterPresets` repeated AICharacter; 4 `RandomizeCosmeticOptions` AICosmeticCollection; **6** `AbTestBotConfig` ABTestingBotConfig |
| `AIPlayerNameConfig` | 2 | 1 `AiNames` repeated PlayerName; 2 `CategoryWeights` repeated PlayerNameCategoryWeightsByRegion |
| `AIProfileByWeight` | 2 | 1 `AiProfile` AIConfig; 2 `Weight` uint |
| `AIRating` | 2 | 1 `Mmr` double; 2 `Variance` double |
| `BattlePassConfig` | 3 | 1 `BattlePassFreeProgressionId` uint; 2 `BattlePassPaidProgressionId` uint; 3 `BattlePassEntitlementId` uint |
| `DailyQuestsConfig` | 2 | 1 `AbGroups` repeated ABTestingGroupQuestIds; 2 `UnixTimeStartSeconds` long |
| `DailyQuestsManagementConfig` | 1 | 1 `DailyQuests` repeated DailyQuestsConfig |
| `FreeUnitRotationConfig` | 2 | 1 `UnitList` repeated uint32; 2 `UnixTimeStartSeconds` long |
| `FreeUnitRotationManagementConfig` | 1 | 1 `FreeRotationList` repeated FreeUnitRotationConfig |
| `MatchmakingQueueRewardConditions` | 3 | 1 `QueueType` GameMode; 2 `XpEarnedPerMinute` double; 3 `XpEarnedMax` double |
| `MatchmakingRegionManagementConfig` | 1 | 1 `RegionMappings` repeated MatchmakingRegionMapping |
| `MatchmakingRegionMapping` | 2 | 1 `Country` Country; 2 `MatchmakingRegion` Region |
| `OnboardingGraduationConditions` | 3 | 1 `TotalRankedGamesPlayed` ulong; 2 `ExternalRatingThreshold` int; 3 `TotalGamesPlayed` ulong |
| `OnboardingGraduationConditionsConfig` | 1 | 1 `OnboardingGraduationConditions` OnboardingGraduationConditions |
| `PlayerName` | 2 | 1 `Category` PlayerNameCategory; 2 `Name` string |
| `PlayerNameCategoryWeight` | 2 | 1 `Category` PlayerNameCategory; 2 `Weight` uint |
| `PlayerNameCategoryWeightsByCountryCode` | 2 | 1 `Country` Country; 2 `Weights` repeated PlayerNameCategoryWeight |
| `PlayerNameCategoryWeightsByRegion` | 2 | 1 `Region` Region; 2 `Weights` repeated PlayerNameCategoryWeight |
| `ProgressionManagementConfig` | 9 | 1 `ProvingGrounds` ProvingGroundsManagementConfig; 2 `SoftCurrencyBundleSizes` repeated SoftCurrencyGrantBundleSize; 3 `OnboardingGraduationConditionsConfig` OnboardingGraduationConditionsConfig; 4 `SeasonManagement` SeasonManagementConfig; 5 `QueueRewardConditions` repeated MatchmakingQueueRewardConditions; 6 `DailyQuestsManagement` DailyQuestsManagementConfig; 7 `QuestConfigs` repeated QuestConfig; 8 `DailyLoginRewardsTrack` DailyLoginRewardTrackConfig; 9 `ProgressionConfigs` repeated ProgressionConfig |
| `ProvingGroundsManagementConfig` | 1 | 1 `AbGroups` repeated ABTestingGroupProvingGrounds |
| `RestrictedPlayerNameConfig` | 5 | 1 `Names` repeated PlayerName; 2 `CategoryWeights` repeated PlayerNameCategoryWeightsByCountryCode; 3 `RestrictedRegions` repeated Region; 4 `RestrictedCountryCodes` repeated Country; 5 `DefaultWeights` repeated PlayerNameCategoryWeight |
| `RestrictedRegionManagementConfig` | 2 | 1 `NameConfig` RestrictedPlayerNameConfig; 2 `RegionMapping` repeated MatchmakingRegionMapping |
| `SeasonConfig` | 2 | 1 `SeasonId` uint; 2 `BattlePass` BattlePassConfig |
| `SeasonManagementConfig` | 2 | 1 `CurrentSeason` SeasonConfig; 2 `WeeklyQuestsManagement` WeeklyQuestsManagementConfig |
| `ServiceDataConfig` | 8 | 1 `ProgressionConfig` ProgressionManagementConfig; 2 `FreeUnitRotationConfig` FreeUnitRotationManagementConfig; 3 `MatchmakingRegionConfig` MatchmakingRegionManagementConfig; 4 `AiConfig` AIManagementConfig; 5 `ServiceGeneralSettingsConfig` ServiceGeneralSettingsConfig; 6 `SocialLinkConfig` SocialLinkConfig; 7 `SurveyConfig` SurveyManagementConfig; 8 `RestrictedRegionConfig` RestrictedRegionManagementConfig |
| `ServiceGeneralSettingsConfig` | 1 | 1 `ServiceEventTimeOffsetSeconds` long |
| `SocialLinkConfig` | 1 | 1 `RewardConfig` SocialLinkRewardConfig |
| `SocialLinkRewardConfig` | 1 | 1 `RewardItems` repeated SocialLinkRewardItemConfig |
| `SocialLinkRewardItemConfig` | 2 | 1 `Id` uint; 2 `Reward` Reward |
| `SoftCurrencyGrantBundleSize` | 2 | 1 `EntitlementId` uint; 2 `BundledAmount` uint |
| `SurveyEnvironmentConfig` | 8 | 1 `Survey1A` SurveyConfig; 2 `Survey1B` SurveyConfig; 3 `Survey2` SurveyConfig; 4 `Survey3` SurveyConfig; 5 `DaysBetweenSurveys` long; 6 `GamesWonBeforeShowingFirstSurvey` ulong; 7 `GamesWonBeforeShowingFirstSurveyRpb` ulong; 8 `DaysBeforeSurvey1BShown` long |
| `SurveyManagementConfig` | 2 | 1 `Development` SurveyEnvironmentConfig; 2 `Production` SurveyEnvironmentConfig |
| `UnreleasedGameDataConfig` | 1 | 1 `Units` repeated uint32 |
| `WeeklyQuestsConfig` | 3 | 1 `AbGroups` repeated ABTestingGroupQuestIds; 2 `UnixTimeStartSeconds` long; 3 `WeeklyId` uint |
| `WeeklyQuestsManagementConfig` | 1 | 1 `WeeklyQuests` repeated WeeklyQuestsConfig |

### 3.1 Champs à trous

| Message | Tags présents | Tag absent |
|---|---|---|
| `AICheatModifierByDifficultyLevel` | 1, 3 | **2** |
| `AIManagementConfig` | 1–4, 6 | **5** |
| `AIConfig` | 1–6 | aucun |
| `ServiceDataConfig` | 1–8 | aucun |
| `ProgressionManagementConfig` | 1–9 | aucun |

Les trous sont **normatifs** : un champ retiré ne doit pas être réutilisé.

### 3.2 Types scalaires utilisés

| Type C# | Type proto | Remarque |
|---|---|---|
| `uint` | `uint32` | IDs, quantités |
| `ulong` | `uint64` | compteurs, SteamID |
| `int` | `int32` | seuils, index |
| `long` | `int64` | timestamps, multiplicateurs |
| `double` | `double` | MMR, variance, XP |
| `bool` | `bool` | flags |
| `string` | `string` | noms, IDs texte |
| `RepeatedField<uint>` | `repeated uint32` | listes |
| `MapField<int, T>` | `map<int32, T>` | tables par difficulté |
| `MapField<uint, T>` | `map<uint32, T>` | tables par wins |

Aucun `bytes`, aucun `float`, aucun `sint32` dans ces 55 messages. Les
multiplicateurs IA sont des `int64`, pas des `float` : ne pas les convertir en
pourcentage.

## 4. `DispatchBase`

`BusinessIntelligencePb.DispatchBase` est le 56e message sans descripteur :

| # | Champ | Type | Rôle |
|---:|---|---|---|
| 1 | `LogName` | `string` | nom du log |
| 2 | `Dataset` | `string` | jeu de données cible |

Il n'est référencé par aucun champ C#. C'est une **limite** : base commune
présumée des tables BI (nom de log et dataset), l'héritage n'étant pas visible
dans le C# généré. Le traiter comme un message autonome à deux champs.

Le fichier manquant est `bi_server_common_pb.proto`. Les tables BI
(`BIPlayerInfo`, `EndOfGameEventTable`, etc.) ont, elles, un descripteur
(`bi_server_*_pb.proto`) : seul `DispatchBase` est concerné.

## 5. Atteignabilité

Depuis les deux racines `ServiceDataConfig` et `UnreleasedGameDataConfig` :

| Catégorie | Nombre | Détail |
|---|---:|---|
| Messages sans descripteur | 56 | 55 `CommonPb` + `DispatchBase` |
| Atteignables depuis une racine | 54 | 53 `CommonPb` + `UnreleasedGameDataConfig` |
| Orphelin | 1 | `AICheatModifierByDifficultyLevel` |
| Hors arbre | 1 | `DispatchBase` |

`UnreleasedGameDataConfig` est une racine à part : son unique champ `units`
n'est référencé par aucun autre message. `ServiceDataConfig` ne référence pas
`UnreleasedGameDataConfig`.

### 5.1 L'orphelin `AICheatModifierByDifficultyLevel`

| # | Champ | Type |
|---:|---|---|
| 1 | `difficulty_level` | `int32` |
| 3 | `cheat_modifier` | `AICheatModifier` |

Il n'est référencé par aucun champ du C# généré. `AIConfig` utilise à la place
une **map** `cheat_modifiers_by_difficulty_level` (tag 6). L'orphelin est donc
un vestige d'un schéma antérieur : ne pas l'utiliser pour construire la
configuration IA.

## 6. Portée réseau

### 6.1 Aucun des 55 n'est un champ d'enveloppe

Le test est simple : parcourir les champs des 596 messages, retenir les types
qui appartiennent aux 55 configs, puis ne garder que les références
atteignables depuis une enveloppe. Aucun des 55 n'est un champ **direct**
d'enveloppe ; deux types sont atteignables par un message imbriqué :

| Type référencé | Par | Sens |
|---|---|---|
| `FreeUnitRotationConfig` | `FrontPb.LoginResponse.free_unit_rotation` (8) et `FrontPb.FreeUnitRotationChangedNotification.free_unit_rotation` (1) | serveur → client |
| `AICheatModifier` | `CommonPb.AIPlayerInfo.ai_cheat_modifier` (6) | serveur → client, via le jeu |
| `ServiceDataConfig` | **aucun** | — |
| les 52 autres | **aucun** | — |

Les autres références internes (`AIConfig` → `AICheatModifier` et
`AICheatModifierByRating`, `FreeUnitRotationManagementConfig` →
`FreeUnitRotationConfig`, `AICheatModifierByRating` et
`AICheatModifierByDifficultyLevel` → `AICheatModifier`) restent dans l'arbre
de configuration, qui n'est pas transporté. Elles ne créent pas de chemin
supplémentaire depuis une enveloppe.

`AIPlayerInfo` est imbriqué dans `GamePlayerInfo.ai_player_info` (9), donc dans
`EndOfGameRequest` et les résultats de partie. Sur le fil, c'est le seul endroit
identifié où un `AICheatModifier` doit être sérialisé.

### 6.2 Conséquence pour un serveur

1. **Ne pas attendre la config de service du client** : elle n'est pas sur le
   fil.
2. **La stocker côté serveur** : fichier, base ou export des ScriptableObjects.
3. **N'envoyer que `FreeUnitRotationConfig`** au login et lors d'un
   changement.
4. **Construire `AICheatModifier`** depuis la config IA interne pour
   `AIPlayerInfo`.
5. **Ne pas exposer `ServiceDataConfig`** dans une API publique : c'est un
   format interne.

### 6.3 Le cas `UnreleasedGameDataConfig`

`ProtocolUtil.BuildUnreleasedGameDataConfig()` existe mais n'est appelé nulle
part dans le code `RGame` décompilé. Le message sert à filtrer
les unités non sorties dans l'éditeur ou dans un outil interne (limite : rôle
backend). Il n'a pas de rôle réseau prouvé.

## 7. Reconstruire un `.proto` utilisable

Pour les 55 messages, un `.proto` reconstruit peut être généré ainsi :

```proto
syntax = "proto3";
package common_pb;

message ServiceDataConfig {
  ProgressionManagementConfig progression_config = 1;
  FreeUnitRotationManagementConfig free_unit_rotation_config = 2;
  MatchmakingRegionManagementConfig matchmaking_region_config = 3;
  AIManagementConfig ai_config = 4;
  ServiceGeneralSettingsConfig service_general_settings_config = 5;
  SocialLinkConfig social_link_config = 6;
  SurveyManagementConfig survey_config = 7;
  RestrictedRegionManagementConfig restricted_region_config = 8;
}
```

Règles :

- `optional` dans le C# = champ singulier proto3 (pas de `optional` explicite
  nécessaire) ;
- `repeated` = `repeated` ;
- `map` = `map<clé, valeur>` ;
- conserver les numéros, y compris les trous ;
- ne pas ajouter de `reserved` sans preuve : un trou peut être un champ retiré
  ou jamais utilisé ;
- les noms de champs peuvent être dérivés ; les noms de **messages** doivent
  rester identiques pour que le code serveur et la documentation se
  correspondent.

Un serveur qui n'utilise pas protobuf peut aussi décoder à la main : chaque
message est une suite de paires `(tag, wire type)`, et les 55 messages ne
contiennent que les wire types 0 (varint), 1 (64 bits), 2 (longueur), 5
(32 bits). Aucun groupe obsolète.

## 8. Pièges

| Piège | Symptôme | Correctif |
|---|---|---|
| inventer un tag 2 dans `AICheatModifierByDifficultyLevel` | parse décalé | sauter de 1 à 3 |
| utiliser l'orphelin pour la config IA | IA sans modificateur | utiliser `AIConfig.cheat_modifiers_by_difficulty_level` |
| supposer `ServiceDataConfig` transporté | aucun message reçu | le stocker côté serveur |
| convertir `int64` en pourcentage | multiplicateurs faux | garder la valeur brute |
| renommer un message dans un `.proto` reconstruit | code serveur incohérent | garder le nom C# du message |
| ajouter `optional` proto3 partout | incompatible avec un vieux runtime | singulier simple |
| oublier `UnreleasedGameDataConfig` | unités non filtrées | l'appliquer localement |

## 9. Limites

- Les noms snake_case sont **dérivés** ; ils ne sont pas certifiés par un
  descripteur.
- L'ordre des champs dans le `.proto` d'origine n'est pas connu ; seul l'ordre
  des numéros compte.
- Les options de fichier (`version`, `unified_build_version`) ne sont pas
  visibles dans ces messages.
- `DispatchBase` n'a aucun référent : son rôle de base BI est une **limite
  externe** (backend non livré).
- `AICheatModifierByDifficultyLevel` est orphelin ; son usage historique n'est
  pas prouvé.
- `UnreleasedGameDataConfig` n'est appelé nulle part dans le code `RGame`
  décompilé (absence d'appelant prouvée) ; tout usage réel relève du backend non
  livré.
