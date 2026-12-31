# 01 — Cartographie de la stack

**Rôle** : inventaire des **57 types** et de leurs dépendances.

---

## 1. Enums et structures de référence

### 1.1 `AIDifficultyCategory`

`Losing=0`, `Easy=1`, `Normal=2`, `Hard=3`.

### 1.2 `AIType`

`Code=0`, `SmokeTest=1`, `DONothing=2`, `Dll=3`.

### 1.3 `AIStatus`

`Connecting=0`, `Joining=1`, `WaitingForLocalPlayer=2`, `WaitingForHQ=3`,
`Playing=4`.

### 1.4 `AIDeck.DeckType` (imbriqué)

`Custom=0`, `CharacterPreset=1`, `DeckPreset=2`.

### 1.5 `OperatorMode` (`Uncapped.Flatbuffers`)

`Default=0`, `And=1`, `Or=2`, `Or_Post=3`, `And_Post=4`.

### 1.6 `FuzzySetId` (`Uncapped.Flatbuffers`, extrait)

`Custom=0` ; `EnemyDistance_Far/Medium/Close` (3–5) ;
`FundPrimary_Overflow/Lots/Medium/Low` (6–9) ;
`FundSecondary_*` (10–13) ; `Supply_WellUsed/MediumUsed/LowUsed` (14–16) ;
`EnemyArmySize_*` (17–19) ; `MyArmySize_*` (20–22) ;
`AirThreatDefenseless_*` (23–26) ; `AttackSpeed_*` (27–28) ;
`TurnSpeed_*` (29–31) ; `TimeSinceLastCombat_*` (32–34) ;
`EnemyDistance_OutOfReach` (35) ; ... (voir le fichier généré).

### 1.7 `AIS_EnabledConfig` (struct, flags)

`TimeLimit`@`0x0`, `PayLimit`@`0x1`, `TrackingReport`@`0x2`, `SocialAuthZ`@`0x3`.
`FromProto(AIS_EnabledConf)`, `Reset()`.

### 1.8 `AIRating` (struct)

`MMR`@`0x0` (double), `Variance`@`0x8` (double), `ToProto()`.

---

## 2. Pile technique

```text
UnityEngine (ScriptableObject, SerializeReference, LocalizedString)
      ▲
Google.FlatBuffers (FlatBufferBuilder, Offset<T>, VectorOffset,
      StartTable/EndTable/AddOffset/PutUint, ToSizedArray)
      ▲
RGame.Generated / Uncapped.Flatbuffers
      (HQFuzzyInput, HQDecisionOutputs, UnitGroupInput,
       UnitMutuallyExclusiveOutput, UnitGroupAbilityOutput,
       TacticalGroupInput, TacticalGroupOutput, FuzzySetId, OperatorMode,
       AIUnitDataFloat, AIUnitDataTag, Fuzzy, CrispWeightValue)
      ▲
Uncapped.AI (22 types : règles, collections, organisers)
Uncapped (profils, configs, decks, runtime AIManager/AIPlayerProcess)
      ▲
Services : StaticGameData, Simulation, UnitManager, MapManager,
      ServiceManager, ClientGlobalConfigDefinition, GlobalConfigDefinition,
      IGameDependenciesProvider, IMenuDependenciesProvider, SignalRouter
      ▲
Moteur natif : AIProgram (P/Invoke vers la DLL fuzzy)
```

---

## 3. Les 57 types

| Type | Genre | Famille | Champs (offset) |
|---|---|---|---|
| `AICosmeticCollection` | class | Apparence / noms | Banner:IntKey<CosmeticItem>[]@0x18 ; Portrait:IntKey<CosmeticItem>[]@0x20 ; CoreSkin:IntKey<CosmeticItem>[]@0x28 ; ArmyColor:IntKey<CosmeticItem>[]@0x30 ; ExpansionSkin:IntKey<CosmeticItem>[]@0x38 ; WorkerSkin:IntKey<CosmeticItem>[]@0x40 ; FatalitySkin:IntKey<CosmeticItem>[]@0x48 ; Spray:IntKey<CosmeticItem>[]@0x50 ; EmoteIntro:IntKey<CosmeticItem>[]@0x58 ; EmoteSurrenderOrLose:IntKey<CosmeticItem>[]@0x60 ; EmoteWin:IntKey<CosmeticItem>[]@0x68 ; EmoteWellPlayed:IntKey<CosmeticItem>[]@0x70 |
| `AIPlayerNameManagementConfigDefinition` | class | Apparence / noms | _nameCategoryWeightsByRegion:PlayerNameCategoryWeightsByRegion[]@0x18 ; _englishNames:String[]@0x20 ; _chineseNames:String[]@0x28 ; _koreanNames:String[]@0x30 ; _germanNames:String[]@0x38 ; _japaneseNames:String[]@0x40 ; _russianNames:String[]@0x48 ; _spanishNames:String[]@0x50 ; _frenchNames:String[]@0x58 ; _thaiNames:String[]@0x60 |
| `AIConfigDefinition` | class | Configuration | _losingAI:bool@0x18 ; ProfileRating:AIRating@0x20 ; _cheatModifiersByRating:AICheatModifierByRating[]@0x30 ; _cheatModifiersByDifficultyLevel:AICheatModifierByDifficultyLevel[]@0x38 ; _decks:AIDeck[]@0x40 |
| `AIManagementConfigDefinition` | class | Configuration | _profilesByGameMode:AIProfilesByGameMode[]@0x18 ; _nameConfig:AIPlayerNameManagementConfigDefinition@0x20 ; _characterPresets:AICharacterTable@0x28 ; _randomizeCosmeticOptions:AICosmeticCollection@0x30 ; _abTestingBotConfig:ABTestingBotConfigDefinition@0x38 |
| `AIDeck` | class | Deck | Type:DeckType@0x10 ; _deck:Deck@0x18 ; _characterPreset:IntKey<AICharacter>@0x20 ; _deckPreset:IntKey<AIDeckPreset>@0x24 ; _deckPreview:Deck@0x28 |
| `AIDeckPreset` | class | Deck | Definition:AIDeckPresetDefinition@0x18 |
| `AIDeckPresetDefinition` | class | Deck | _deck:Deck@0x10 |
| `AIDeckPresetTable` | class | Deck | — |
| `AIDifficultyCategory` | enum | Enum | — |
| `AIStatus` | enum | Enum | — |
| `AIType` | enum | Enum | — |
| `IRuleId` | interface | Interface | — |
| `IRuleOrganizer` | interface | Interface | — |
| `IRuleSet` | interface | Interface | — |
| `RuleEntry` | class | Modèle de règle | Input:T@0x0 ; SetId:FuzzySetId@0x0 ; A:float@0x0 ; B:float@0x0 ; C:float@0x0 ; D:float@0x0 ; Operator:OperatorMode@0x0 |
| `RulesList` | class | Modèle de règle | RuleInputs:RuleEntry<T>[]@0x0 |
| `TacticalGroupCrispOutput` | class | Modèle de règle | — |
| `AICharacter` | class | Personnage | AICharacterDefinition:AICharacterDefinition@0x18 |
| `AICharacterDefinition` | class | Personnage | CharacterName:LocalizedString@0x18 ; Deck:Deck@0x20 ; Cosmetics:Cosmetics@0x28 |
| `AICharacterTable` | class | Personnage | — |
| `AIProfile` | class | Profil | IsAITypeKey:IntKey<AIProfile>@0x0 ; Enable:bool@0x18 ; GameMode:GameMode@0x1C ; Name:string@0x20 ; AIConfigDefinition:AIConfigDefinition@0x28 ; AIFuzzyTuning:AIFuzzyTuning@0x30 |
| `AIProfileByWeight` | class | Profil | _aiProfilesByGameMode:AIProfilesByGameMode@0x10 ; AiProfile:IntKey<AIProfile>@0x18 ; _weight:uint@0x1C |
| `AIProfileTable` | class | Profil | — |
| `AIProfilesByGameMode` | class | Profil | _gameMode:GameMode@0x10 ; _opponentAIProfilesByWeight:AIProfileByWeight[]@0x18 ; _teammateAIProfilesByWeight:AIProfileByWeight[]@0x20 ; _provingGroundsProfiles:AIProvingGroundsProfile[]@0x28 |
| `AIProvingGroundsProfile` | class | Profil | Wins:uint@0x10 ; AiProfile:IntKey<AIProfile>@0x14 |
| `AIFuzzyInfoBuffer` | class | Runtime et lien natif | _armyFuzzyTuning:AIFuzzyTuning@0x28 ; _aiFuzzyInfoFlatBuffer:AIFuzzyInfo@0x30 ; _pointsCache:List<AIDebugPosition>@0x40 ; _aiDebugCommands:List<AIDebugCommand>@0x48 |
| `AIFuzzyTuning` | class | Runtime et lien natif | Rules:IRuleOrganizer[]@0x18 ; FuzzySetTuning:FuzzySetTuning@0x20 ; FuzzySetTuningOverride:FuzzySetTuning@0x28 ; CrispValueTuning:CrispValues@0x30 ; CrispValueTuningOverride:CrispValues@0x38 ; AllowedUnits:IntKey<UnitType>[]@0x40 ; _cachedLookup:Dictionary<UInt32, IRuleId>@0x48 |
| `AIManager` | class | Runtime et lien natif | _aiManagerDebugText:string@0x18 ; _aiplayer:GameObject@0x20 ; _defaultAI:IntKey<AIProfile>@0x28 ; _armyAISelection:IntKey<AIProfile>[]@0x30 ; _debugArmyAISelection:IntKey<AIProfile>[]@0x38 ; _needAIDebugInfo:bool@0x40 ; AIIsSetupForTestEvent:Action@0x48 ; _aiPlayers:List<AIPlayerProcess>@0x50 ; _aiPlayersTemp:List<AIPlayerProcess>@0x58 ; _hasDllAI:bool@0x60 ; _spyOnArmy:List<UInt32>@0x68 ; _noRejoin:bool@0x70 ; _simFrameTempBuffers:SimFrameComponentBuffers@0x78 ; _serverManager:ServiceManager@0x80 ; _clientGlobalConfig:ClientGlobalConfigDefinition@0x88 ; _globalConfig:GlobalConfigDefinition@0x90 ; _mapManager:MapManager@0x98 ; _staticGameDataProvider:IStaticGameDataProvider@0xA0 ; _gameDeps:IGameDependenciesProvider@0xA8 ; _playerSimulation:Simulation@0xB0 ; _armyAIFuzzyTuningPerArmy:AIFuzzyTuning[]@0xB8 ; _aiWorld:ulong@0xC0 ; _lastUpdatedFrame:int@0xC8 |
| `AIPlayer` | class | Runtime et lien natif | — |
| `AIPlayerProcess` | class | Runtime et lien natif | _game:IGameInstance@0x10 ; _joiningStatus:AIStatus@0x18 ; _localPlayer:SimPlayer@0x20 ; _aiManager:AIManager@0x28 ; _aiJoiningHandle:CoroutineHandle@0x30 ; _joinTimeoutHandle:CoroutineHandle@0x34 ; _aiUpdateHandle:CoroutineHandle@0x38 ; _aiScript:ScriptGraphAsset@0x40 ; _clientConfig:ClientGlobalConfigDefinition@0x48 ; _aiType:AIType@0x50 ; _aiplayer:AIPlayer@0x58 ; _isPaused:bool@0x60 ; _buildOrderIndex:uint@0x64 ; _resourcesString:string@0x68 ; _currentResources:ArmyResources@0x70 ; _entityMemory:EntityMemory@0x80 ; _inputActionReaderMemPtr:IntPtr@0x88 ; _inputActionReadBuffer:Byte[]@0x90 ; _simFrameTempBuffers:SimFrameComponentBuffers@0x98 ; _requestedAsArmyId:uint@0xA0 |
| `AIProgram` | class | Runtime et lien natif | PluginOptions:String[]@0x0 ; PluginIdx:int@0x8 ; AIInit:AIInitDelegate@0x10 ; AIDestroy:AIDestroyDelegate@0x18 ; AIStep:AIStepDelegate@0x20 ; AIUpdateSimFrame:AIUpdateSimFrameDelegate@0x28 ; AISpyOnSimFrame:AISpyOnSimFrameDelegate@0x30 ; AIUpdateLabel:AIUpdateLabelDelegate@0x38 ; GetAIInputAction:GetAIInputActionDelegate@0x40 ; AIUpdateRule:AIUpdateRuleDelegate@0x48 ; AISetLogCallBack:AISetLogCallBackDelegate@0x50 ; AISetLogFlags:AISetLogFlagsDelegate@0x58 ; AIAddAIArmyId:AIAddAIArmyIdDelegate@0x60 ; AIRemoveAIArmyId:AIRemoveAIArmyIdDelegate@0x68 ; AICreateWorld:AICreateWorldDelegate@0x70 ; AIDestroyWorld:AIDestroyWorldDelegate@0x78 |
| `AIProfileObject` | class | Règles et organisers | Rules:IRuleOrganizer[]@0x18 |
| `AIProfileOrganizer` | class | Règles et organisers | Profile:AIProfileObject@0x10 |
| `HQRule` | class | Règles et organisers | Comment:string@0x18 ; RuleInputs:RuleEntry<HQFuzzyInput>[]@0x20 ; SharedRuleInputs:HQRuleEntries[]@0x28 ; Enable:bool@0x30 ; CrispOutputs:HQCrispOutput[]@0x38 |
| `HQRuleEntries` | class | Règles et organisers | — |
| `HQRuleGroup` | class | Règles et organisers | Rules:HQRules@0x10 |
| `HQRuleInlineGroup` | class | Règles et organisers | Rules:HQRule[]@0x10 |
| `HQRuleSingle` | class | Règles et organisers | Rule:HQRule@0x10 |
| `HQRules` | class | Règles et organisers | Rules:HQRule[]@0x18 |
| `TacticalGroupRule` | class | Règles et organisers | Comment:string@0x18 ; RuleInputs:RuleEntry<TacticalGroupInput>[]@0x20 ; SharedRuleInputs:TacticalGroupRuleEntries[]@0x28 ; Enable:bool@0x30 ; CrispOutputs:TacticalGroupCrispOutput[]@0x38 |
| `TacticalGroupRuleEntries` | class | Règles et organisers | — |
| `TacticalGroupRules` | class | Règles et organisers | Rules:TacticalGroupRule[]@0x18 |
| `TacticalRuleGroup` | class | Règles et organisers | Rules:TacticalGroupRules@0x10 |
| `UnitAbilityRule` | class | Règles et organisers | Comment:string@0x18 ; RuleInputs:RuleEntry<UnitGroupInput>[]@0x20 ; Enable:bool@0x28 ; CrispOutputs:UnitAbilityCrispOutput[]@0x30 |
| `UnitAbilityRuleGroup` | class | Règles et organisers | Rules:UnitAbilityRules@0x10 |
| `UnitAbilityRules` | class | Règles et organisers | Rules:UnitAbilityRule[]@0x18 |
| `UnitRule` | class | Règles et organisers | Comment:string@0x18 ; RuleInputs:RuleEntry<UnitGroupInput>[]@0x20 ; Enable:bool@0x28 ; CrispOutputs:UnitCrispOutput[]@0x30 |
| `UnitRuleGroup` | class | Règles et organisers | Rules:UnitRules@0x10 |
| `UnitRuleSingle` | class | Règles et organisers | Rule:UnitRule@0x10 |
| `UnitRules` | class | Règles et organisers | Rules:UnitRule[]@0x18 |
| `AICheatModifier` | class | Triche | ResourceMultiplier:float@0x10 ; UnitDamageMultiplier:float@0x14 ; UnitHealthMultiplier:float@0x18 |
| `AICheatModifierByDifficultyLevel` | class | Triche | DifficultyLevel:int@0x10 ; CheatModifier:AICheatModifier@0x18 |
| `AICheatModifierByRating` | class | Triche | Rating:AIRating@0x10 ; CheatModifier:AICheatModifier@0x20 |
| `AIRating` | struct | Types et états | MMR:double@0x0 ; Variance:double@0x8 |
| `AIS_EnabledConfig` | struct | Types et états | TimeLimit:bool@0x0 ; PayLimit:bool@0x1 ; TrackingReport:bool@0x2 ; SocialAuthZ:bool@0x3 |
| `AIUnitDataFloat` | class | Types et états | DataType:AIUnitDataFloatType@0x10 ; Value:float@0x14 |
| `AIUnitDataTag` | class | Types et états | DataType:AIUnitDataTagType@0x10 |

---

## 4. Groupes de service

| Groupe | Types | Fiche |
|---|---:|---|
| Règles et organisers | 19 | [services/01_regles_et_rule_sets.md](services/01_regles_et_rule_sets.md) |
| Collections et organisers | 13 | [services/02_collections_et_organizers.md](services/02_collections_et_organizers.md) |
| Interfaces et modèle de règle | 6 | [services/03_interfaces_et_modele.md](services/03_interfaces_et_modele.md) |
| Profils et configuration | 20 | [services/04_profils_et_config.md](services/04_profils_et_config.md) |
| Enums, états et données | 6 | [services/05_enums_et_etats.md](services/05_enums_et_etats.md) |
| Runtime et lien natif | 6 | [services/06_runtime_et_lien_natif.md](services/06_runtime_et_lien_natif.md) |
| **Total** | **57** | |

> Les 19 « règles et organisers » incluent les 4 `*Rule`, les 2 `*RuleEntries`,
> les 4 `*Rules` et les 9 organisers. Le détail exact est dans la table §3.

---

## 5. Points de repère (champs)

| Type | Champs clés | Offsets |
|---|---|---|
| `AIProfile` | `Enable` / `GameMode` / `Name` / `AIConfigDefinition` / `AIFuzzyTuning` | `0x18` / `0x1C` / `0x20` / `0x28` / `0x30` |
| `AIConfigDefinition` | `_losingAI` / `ProfileRating` / `_cheatModifiersByRating` / `_cheatModifiersByDifficultyLevel` / `_decks` | `0x18` / `0x20` / `0x30` / `0x38` / `0x40` |
| `AIFuzzyTuning` | `Rules` / `FuzzySetTuning` / `FuzzySetTuningOverride` / `CrispValueTuning` / `CrispValueTuningOverride` / `AllowedUnits` / `_cachedLookup` | `0x18` / `0x20` / `0x28` / `0x30` / `0x38` / `0x40` / `0x48` |
| `HQRule` | `Comment` / `RuleInputs` / `SharedRuleInputs` / `Enable` / `CrispOutputs` | `0x18` / `0x20` / `0x28` / `0x30` / `0x38` |
| `UnitRule` | `Comment` / `RuleInputs` / `Enable` / `CrispOutputs` | `0x18` / `0x20` / `0x28` / `0x30` |
| `UnitAbilityRule` | idem `UnitRule` | `0x18` / `0x20` / `0x28` / `0x30` |
| `TacticalGroupRule` | `Comment` / `RuleInputs` / `SharedRuleInputs` / `Enable` / `CrispOutputs` | `0x18` / `0x20` / `0x28` / `0x30` / `0x38` |
| `AIProfileObject` | `Rules` (`IRuleOrganizer[]`) | `0x18` |
| `AIManager` | `_aiPlayers` / `_armyAISelection` / `_armyAIFuzzyTuningPerArmy` / `_aiWorld` / `_staticGameDataProvider` | `0x50` / `0x30` / `0xB8` / `0xC0` / `0xA0` |
| `AIPlayerProcess` | `_game` / `_aiManager` / `_aiType` / `_status` (via `_joiningStatus`) / `_buildOrderIndex` | `0x10` / `0x28` / `0x50` / `0x18` / `0x64` |
| `AIProgram` | `PluginOptions` / `PluginIdx` / `AIInit` / `AIStep` / `AIUpdateRule` / `GetAIInputAction` / `AICreateWorld` | static |

---

## 6. Voir aussi

- [`09_modele_de_donnees.md`](09_modele_de_donnees.md)
- [`10_regles_et_organizers.md`](10_regles_et_organizers.md)
- [`services/README.md`](services/README.md)