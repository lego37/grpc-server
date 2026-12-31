# 06 — Données, tables et progression

**Rôle** : documenter les données statiques chargées par `RGame` (tables
Addressables, `StaticGameData`), leur conversion en protobuf et les systèmes de
progression, d'inventaire et de cosmétiques.

**Preuves principales** : `RGameRequiredTables.cs`, `StaticTables.cs`,
`StaticGameData.cs`, `GlobalConfigDefinition.cs`, `ClientGlobalConfigDefinition.cs`,
`AccountService.cs`, `SeasonRuntime.cs`, `RGame.Generated/GamePb/*`,
`RGame.Generated/DataPb/*`.

**Renvois** : les unités et les tables de gameplay sont décrites dans
[`../HDRP/04_unites_et_donnees.md`](../HDRP/04_unites_et_donnees.md) ; le
protobuf `GameData` et sa construction dans
[`../HDRP/02_simulation_native.md`](../HDRP/02_simulation_native.md).

---

## 1. Les 50 tables requises

> **Définitions (mesurées le 2026-11-19)** : `RGameRequiredTables` déclare
> **50 champs** `AssetReferenceT<T>` (offsets `0x18`→`0x1A0`, pas de 8), donc
> **50 types** distincts et **50 assets** présents. Les bundles contiennent
> **59** assets de table : les 50 requis + 9 non requis (`AICharacterTable`,
> `AIDeckPresetTable`, `DailyLoginRewardTrackTable`, `EventCollectionLabelTable`,
> `FactionTable`, `PopUpTitleTable`, `ProgressionTable`,
> `PurchaseErrorStringTable`, `ServerErrorStringTable`). « 50 » et « 59 » ne
> se contredisent pas : l'un est la liste requise, l'autre l'inventaire complet
> (`_retail_tables.json`).
>
> **Piège de nom** : 4 champs portent un nom différent de leur type —
> `EntityTable` → `EntityLabelTable`, `UnitDetailsTable` →
> `UnitDetailsFieldConfigTable`, `PriorityTargetTable` →
> `TargetPriorityFilterTable`, `RepeatableAbilityTimeTable` →
> `AbilityRepeatTimeTable`.

`RGameRequiredTables` est un `ScriptableObject` qui référence, par
`AssetReferenceT<T>`, les tables Addressables dont le client a besoin.

### 1.1 Liste complète

| # | Champ | Type |
|---:|---|---|
| 1 | `LargeGroupAudioTable` | `LargeGroupAudioTable` |
| 2 | `UnitTable` | `UnitTable` |
| 3 | `ModifierTable` | `ModifierTable` |
| 4 | `EntityTable` | `EntityLabelTable` |
| 5 | `EntitySpriteTable` | `EntitySpriteTable` |
| 6 | `MaterialPropertyTweenTable` | `MaterialPropertyTweenTable` |
| 7 | `AnimatorParameterTable` | `AnimatorParameterTable` |
| 8 | `AttackModifierTable` | `AttackModifierTable` |
| 9 | `CursorTable` | `CursorTable` |
| 10 | `MaterialPropertyNameTable` | `MaterialPropertyNameTable` |
| 11 | `ButtonTable` | `ButtonTable` |
| 12 | `StatusEffectTable` | `StatusEffectTable` |
| 13 | `AbilityPresentationTable` | `AbilityPresentationTable` |
| 14 | `ActiveAbilityGroupTable` | `ActiveAbilityGroupTable` |
| 15 | `EventRequirementTable` | `EventRequirementTable` |
| 16 | `AbilityTable` | `AbilityTable` |
| 17 | `UnitPreviewTable` | `UnitPreviewTable` |
| 18 | `EventRequirementDataTable` | `EventRequirementDataTable` |
| 19 | `UnitDetailsTable` | `UnitDetailsFieldConfigTable` |
| 20 | `PriorityTargetTable` | `TargetPriorityFilterTable` |
| 21 | `PresentationLabelTable` | `PresentationLabelTable` |
| 22 | `EventCollectionTable` | `EventCollectionTable` |
| 23 | `CosmeticItemTable` | `CosmeticItemTable` |
| 24 | `CosmeticSlotLabelTable` | `CosmeticSlotLabelTable` |
| 25 | `CosmeticSlotTable` | `CosmeticSlotTable` |
| 26 | `TransformLabelTable` | `TransformLabelTable` |
| 27 | `UIPrefabTable` | `UIPrefabTable` |
| 28 | `UIButtonAudioTable` | `UIButtonAudioTable` |
| 29 | `UIContainerAudioTable` | `UIContainerAudioTable` |
| 30 | `UIDragAndDropAudioTable` | `UIDragAndDropAudioTable` |
| 31 | `UIAnimatorAudioTable` | `UIAnimatorAudioTable` |
| 32 | `PlaySoundNodeAudioTable` | `PlaySoundNodeAudioTable` |
| 33 | `ColorTable` | `ColorTable` |
| 34 | `AlertEventTable` | `AlertEventTable` |
| 35 | `AlertEventRequirementTable` | `AlertEventRequirementTable` |
| 36 | `PingTable` | `PingTable` |
| 37 | `SeasonTable` | `SeasonTable` |
| 38 | `QuestTable` | `QuestTable` |
| 39 | `KeyboardTranslationTable` | `KeyboardTranslationTable` |
| 40 | `RepeatableAbilityTimeTable` | `AbilityRepeatTimeTable` |
| 41 | `PlayerInputActionTable` | `PlayerInputActionTable` |
| 42 | `InputActionPanelMappingTable` | `InputActionPanelMappingTable` |
| 43 | `OptionSettingTable` | `OptionSettingTable` |
| 44 | `MenuUIStateTable` | `MenuUIStateTable` |
| 45 | `DirectionalSectorPriorityFilterTable` | `DirectionalSectorPriorityFilterTable` |
| 46 | `AIProfileTable` | `AIProfileTable` |
| 47 | `IngameMusicTrackTable` | `IngameMusicTrackTable` |
| 48 | `EntityConfigPredicateTable` | `EntityConfigPredicateTable` |
| 49 | `SoundEventLimiterTable` | `SoundEventLimiterTable` |
| 50 | `SurveyTable` | `SurveyTable` |

### 1.2 Familles

| Famille | Tables |
|---|---|
| **Unités / entités** | Unit, Entity, EntitySprite, UnitPreview, UnitDetails, EntityConfigPredicate |
| **Capacités / combat** | Ability, AbilityPresentation, ActiveAbilityGroup, AttackModifier, Modifier, StatusEffect, PriorityTarget, RepeatableAbilityTime |
| **Présentation** | PresentationLabel, Color, TransformLabel, MaterialPropertyTween, MaterialPropertyName, AnimatorParameter |
| **Audio** | LargeGroupAudio, UIButtonAudio, UIContainerAudio, UIDragAndDropAudio, UIAnimatorAudio, PlaySoundNodeAudio, IngameMusicTrack, SoundEventLimiter, AlertEvent, AlertEventRequirement |
| **UI** | UIPrefab, Button, MenuUIState, KeyboardTranslation, InputActionPanelMapping, OptionSetting, Cursor |
| **Méta / progression** | Season, Quest, Survey, AIProfile, Ping, EventRequirement, EventRequirementData, EventCollection |

---

## 2. Chargement des tables

### 2.1 `StaticTables`

`StaticTables` est le registre runtime des tables chargées.

| Champ | Rôle |
|---|---|
| `Tables` (`Dictionary<Type, IIntTable>`) | tables par type |
| `ElementTableRuntimeTypeCache` (`Dictionary<Type, Type>`) | cache élément → table |

| Méthode | Rôle |
|---|---|
| `LoadTableAsync(AssetReference)` | charge une table Addressables |
| `GetTable<TTable>()` | retourne une table |
| `GetTable(Type)` | retourne une table par type |
| `GetElement<TElement>(IntKey<TElement>)` | retourne un élément |
| `GetElementByID(uint)` | retourne un élément par id |
| `GetElementByID(uint, Type)` | variante explicite |
| `Contains` / `Exists` | tests |
| `GetElementTableType(Type)` | résout le type de table d'un élément |

### 2.2 Motif `IntegerElement` / `IntKey`

Les tables sont des collections d'éléments indexés par `IntKey<T>` :

```csharp
public class UnitType : IntegerElement<UnitType, UnitTable> { ... }
```

`IntKey<T>` est un identifiant compact (entier) qui sert de clé dans les
tables et dans le protobuf. `IntegerElement<TElement, TTable>` porte l'id et
le lien vers sa table.

### 2.3 Ordre et points d'appel

**Prouvé** dans `GameAssembly.dll` :

- `RGameInit.Start` (`RGameInit+<Start>d__20.MoveNext`, RVA `0x3DFE460`)
  journalise `Start Load Asset Tables`, appelle
  `AsyncAssetTables.LoadTableInBackground` (`0x1381620`), puis
  `RGameRequiredTables.LoadAllPreMenuTable` (`0x3E19CD0`) et
  `RGameRequiredTables.LoadAll` (`0x3E1A340`), puis attend l'ensemble avec
  `Task.WhenAll` avant de poursuivre sur l'initialisation de la localisation.
- `LoadAllPreMenuTable` charge **12 tables** avant le menu :
  `PlayerInputActionTable`, `InputActionPanelMappingTable`,
  `OptionSettingTable`, `CursorTable`, `UIButtonAudioTable`,
  `UIContainerAudioTable`, `UIDragAndDropAudioTable`,
  `UIAnimatorAudioTable`, `PlaySoundNodeAudioTable`, `UIPrefabTable`,
  `MenuUIStateTable`, `IngameMusicTrackTable`.
- `LoadAll` parcourt les **50** `AssetReferenceT<>` de
  `RGameRequiredTables`.
- `LoadInBackground` (`0x3E19C60`) délègue à
  `AsyncAssetTables.LoadTableInBackground`.

> **Correction (31/10/2026)** : la fiche indiquait que l'ordre était
> « piloté par `RGameRequiredTables` et `RGameInit.Start` ». Les
> deux appels sont maintenant prouvés dans `RGameInit.Start` ; il n'y a plus
> lieu de parler d'ordre non prouvé. La liste exacte des 12 tables pré-menu et
> les deux entrées `LoadAllPreMenuTable` / `LoadAll` sont documentées ci-dessus.

---

## 3. `StaticGameData`

`StaticGameData` est la vue runtime des données d'une partie, construite à
partir du protobuf `GameConfig`.

### 3.1 Champs

| Champ | Rôle |
|---|---|
| `_globalConfig` (`GlobalConfig`) | configuration globale de la partie |
| `_entityConfigs` | configurations d'entités par `UnitType` |
| `_attackModifierConfigs` | modificateurs d'attaque |
| `_abilityConfigs` | capacités |
| `_targetPriorityFilters` | filtres de priorité de cible |
| `_armyAlliances` | alliance de chaque armée |
| `_allianceArmies` | armées par alliance |
| `_armyModifiers` | modificateurs d'armée |
| `_simulation` | simulation associée |
| `GameConfigHash` | hash de la config |

### 3.2 Méthodes

`FromProto(GameConfig)`, `GetEntityConfig`, `GetAbilityConfig`,
`GetAttackModifierConfig`, `GetTargetPriorityFilterConfig`,
`GetArmyAllianceId`, `GetArmyCountForAllianceId`,
`ResolveAbilityConfigFromGroup`, `ResolveTargetAbilityConstraintFromGroup`.

### 3.3 Chaîne de construction

```text
RGameRequiredTables (ScriptableObjects)
  -> StaticTables.LoadTableAsync
  -> GlobalConfigDefinition + ClientGlobalConfigDefinition + MapMeta + GameMode
  -> ProtocolUtil.BuildStaticGameConfig / BuildStaticGameData
  -> GameConfig (protobuf)
  -> StaticGameData.FromProto(GameConfig)
  -> Simulation.SimCreateWorld(GameData)
```

**Prouvé** : les types et la méthode `FromProto`. L'ordre est **prouvé** :
`BuildStaticGameConfig` est appelé par `RGameSingleton.Init` (`0x3DE6FF7`) /
`GetLocalGameConfig` / `BuildStaticGameData` (qui appelle d'abord
`BuildBaseStaticGameConfig`) ; `BuildDynamicGameData` est appelé plus tard, à la
création de partie (`FrontServerIntegration.<CreateGame>b__1`) — voir
[`../HDRP/02_simulation_native.md`](../HDRP/02_simulation_native.md).

---

## 4. Configurations globales

### 4.1 `GlobalConfigDefinition`

`ScriptableObject` de **43 champs sérialisés** (chacun doté d'un accesseur
généré, soit 86 membres déclarés). Il porte les règles de gameplay :

- deck (`DeckConfiguration`),
- types d'unités clés (`_workerUnitType`, `_hqUnitType`,
  `_expansionBuiltUnitType`, `_expansionDormantUnitType`),
- timings (`_delayedCommandTime`, `_pregameCountdownLength`, `_gameLength`,
  `_surrenderCooldownTime`, `_balanceOfPowerLength`, `_maxQueuedCommands`),
- règles de mort subite (`_suddenDeathRules`),
- cadences (`_pingCadenceRules`, `_sprayCadenceRules`, `_emoteCadenceRules`),
- combat (`_maxEntityFollowDistance`, `_minEntityAgroRange`,
  `_stickyTargetForgetRange`, `_callForHelpDistance`, `_fleeDistance`),
- économie (`_supplyCapacity`, `_hqResourceBaseMultiplier`,
  `_primaryFundPerWorkerPerMinute`, `_startingAmountPrimaryResource`),
- filtres (`GameFilters`),
- recherche (`_allowDualResearch`).

### 4.2 `ClientGlobalConfigDefinition`

`ScriptableObject` de **55 champs** (dont 2 champs privés sérialisés exposés par
des accesseurs) qui porte la présentation côté client :

- couleurs d'armée (`AllArmyColors`),
- barres de progression (`ProgressBarConfig`),
- abilities de déplacement, rally, attaque, transport, spray,
- bâtiments (`Foundry`, `AdvFoundry`, `StarForge`, `AdvStarForge`),
- decks et cosmétiques prémade (`PremadeDecks`, `PremadeCosmetics`),
- slots cosmétiques (fatality, couleur, HQ, expansion, ouvrier, portrait,
  bannière, emotes, spray),
- réglages spectateur (`SpectatorPlaybackSettings`,
  `SpectatorCameraSettings`),
- réglages de jeu (`GameSystemSettings`),
- tooltips de chargement (`LoadingTooltips`),
- rendu 3D UI (`UIRender3DUnitConfig`),
- entitlements CBT (`CBTOnlyEntitlements`),
- decks recommandés (`RecommendedDecks`).

**Prouvé** : les champs et leurs offsets. **Limite (méthode)** : le traçage
champ par champ de ce qui est lu par la simulation (natif) et ce qui ne sert
qu'à la présentation n'est pas systématique.

> **Correction (31/10/2026)** : les valeurs « 88 membres » et « 59 membres »
> étaient fausses. `GlobalConfigDefinition` contient 43 champs sérialisés et
> 43 accesseurs générés ; `ClientGlobalConfigDefinition` contient 55 champs,
> dont 2 exposés par des accesseurs.

---

## 5. Progression et compte

### 5.1 `AccountService`

`AccountService` est le point d'accès au profil et à la progression.

| Élément | Rôle |
|---|---|
| `ProfileCache` (`ProfileData`) | profil local |
| `_matchmakingRating1v1/2v2/2vAI` | ratings par mode |
| `ServerFlags` | flags serveur |
| `_provingGrounds` | état proving grounds |
| `_newPlayerDailyRewardsRuntime` | récompenses quotidiennes |
| `_seasonRuntime` | saison |
| `_socialLinkRewardRuntime` | récompenses de lien social |
| `_statSourceCollections` | statistiques de progression |
| `QuestManager` | quêtes |
| `Experiments` | expériences A/B |
| `ServiceEventInformation` | événements de service |

Méthodes clés : `Init`, `GetUnitUnlockedFlags`, `IsUnitUnlocked`,
`IsUnitInFreeRotation`, `HasFeatureFlag`, `IsFeatureUnlocked`,
`GetHighestMatchmakingRating`, `TryGetMatchmakingRatingForGameMode`,
`GetGlobalStatValue`, `SaveDecks`, `SaveSelectedDeck`, `SaveDeckAtIndex`.

### 5.2 `SeasonRuntime`

| Élément | Rôle |
|---|---|
| `SeasonId` | identifiant de saison |
| `SeasonEndDate` | fin de saison |
| `BattlePass` | battle pass |
| `SeasonItemsIntKey` | objets de saison |
| `LegendarySeasonItemsIntKey` | objets légendaires |
| `MockSeasonChestData` | données de coffre de test |
| `GetCachedCategorizedChestProbabilityItems` | probabilités de coffre |

`FromProto(SeasonRuntimeState, ...)` et
`UpdateState(PlayerSeasonalProgression, ...)` synchronisent l'état serveur.

### 5.3 Battle pass, quêtes, récompenses

| Type | Rôle |
|---|---|
| `BattlePassRuntime` | progression du battle pass |
| `BattlepassMainScreenVM`, `BattlepassPostGameVM`, `BattlepassProgressVM` | UI |
| `QuestManager` / `QuestTable` | quêtes |
| `NewPlayerDailyRewardsRuntime` | récompenses quotidiennes |
| `ProvingGroundsRuntime` | mode proving grounds |
| `SocialLinkRewardRuntime` | récompenses sociales |
| `ProgressionTable` / `ProgressionRewardItemDefinition` | tables de progression |
| `StatSourceCollections` | sources de statistiques |

### 5.4 Ce qui est local et ce qui est serveur

**Prouvé** :

- le profil (`ProfileData`) est mis en cache localement ;
- les decks sont sauvegardés localement (`LocalDeckStorage`) **et** envoyés au
  front (`SaveDecks`, `SaveSelectedDeck`) ;
- la progression de saison et les quêtes viennent du serveur
  (`SeasonRuntimeState`, `PlayerSeasonalProgression`) ;
- les entitlements et cosmétiques sont possédés via Steam
  (`SteamInventory`, `Entitlement`).

**Limite (externe)** : la stratégie de résolution de conflit entre cache local et
serveur n'est pas observable (backend non livré) ; le champ
`_databaseDeleteProfileBeforeLogin` indique un reset explicite avant login.

---

## 6. Inventaire, cosmétiques et decks

### 6.1 Entitlements

| Type | Rôle |
|---|---|
| `Entitlement` | objet possédé (unité, cosmétique, devise…) |
| `EntitlementConfig` | définition |
| `SteamInventory` | inventaire Steam |
| `Cosmetics` | cosmétiques équipés |
| `CosmeticSlot` | slot d'équipement |
| `CosmeticItem` | objet cosmétique |
| `CosmeticLoadout` | ensemble équipé |

### 6.2 Decks

| Type | Rôle |
|---|---|
| `Deck` | deck (unités + abilities) |
| `DeckConfiguration` | règles de deck |
| `LocalDeckStorage` | stockage local |
| `DeckSelector` | sélection courante |
| `AIDeck`, `AIDeckPreset` | decks IA |
| `PremadeDecks` | decks prémade |

### 6.3 Persistance

| Mécanisme | Type | Portée |
|---|---|---|
| Fichier local | `LocalDeckStorage` | decks |
| Steam Remote Storage | `UncappedSteamRemoteStorageSync` | sauvegardes synchronisées |
| Serveur front | `SaveDecks`, `SaveSelectedDeck`, `SaveCosmetic*` | profil |
| `VariableRegister` | variables `SaveToGame` / `SaveFileOnChange` | options |

`UncappedSteamRemoteStorageSync` expose `Initialize`, `Read`, `Write`,
`ReadJsonText`, `MarkAsChanged`, `Changed`, `WrittenToSteam`. Il existe en
variante `FileStorage` et `SteamRemoteFile`.

---

## 7. Limites

- Les 50 tables sont prouvées par les champs `AssetReferenceT<>`, mais leur
  contenu réel (assets) n'est pas décrit ici.
- Le format des éléments de table (`IntegerElement`) est prouvé ; les schémas
  complets de chaque table ne le sont pas.
- La conversion `GlobalConfigDefinition` → `GameConfig` est dans
  `ProtocolUtil` (`0x3DC9840`) ; le corps est disponible, mais l'énumération
  champ par champ de l'ordre d'écriture n'est pas reproduite ici —
  **limite (méthode)**.
- La synchronisation Steam et la résolution de conflit local/serveur ne sont
  pas prouvées par l'exécution.
- Les tables de progression et de quêtes sont côté serveur ; `RGame` ne
  fournit que les types et l'UI.

Voir [`12_echecs_limites_et_questions.md`](12_echecs_limites_et_questions.md).
