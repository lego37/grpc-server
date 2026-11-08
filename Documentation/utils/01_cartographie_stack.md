# 01 — Cartographie de la stack

## 1. Vue d'ensemble

```
Uncapped.Extensions (RGame.Util.dll + RGame.dll)   ← briques statiques sans état
   ArrayExtensions, ListExtensions, EnumerableExtensions
   BoundsExtensions, GeometryUtilityExtensions, HitTestData
   GameObjectExtensions
   MathfExtensions (+ CRC32)
   JsonArrayHelper (+ Wrapper<T>), DeepCloneHelper
   RefLinqExtensions (+ RefLinqOfTypeParam<T>), TimelineExtensions
   CommonPbExtensions, CosmeticAssetExtensions, JobExtension

Uncapped.Utils (RGame.dll)                          ← inversion de pile de listeners
   IListenerStack<T>  ←  AbstractListenerStack<T>  ←  RGameMainListenerStack
   RGameListenerSet (struct de 4 délégués)

Uncapped.Instrumentation (RGame.Instrumentation.dll) ← profilage
   ProfilerTimings ├ KnownStatGroups (enum)
                   ├ PerformanceData (classe)
                   ├ PerformanceDataKey / Setting / Report (structs)

Uncapped.FuzzyLogicAI.Debug (RGame.dll)             ← inspection de l'IA floue
   AIArmyDebug ├ FuzzyDebug<TIN,TOUT,TRule>
               ├ RuleNameCollection<T> → RuleNameCollectionHQInput/…Output/TacticalGroupInput/…Output
               ├ FuzzyRuleFilter<T,OutputType> → HQRuleFilter, TacticalGroupRuleFilter
               └ RuleSetDebug / RuleInfoDebug / OutputInfoDebug / VariableWithName

Folder + FolderInternal.Utils (Assembly-CSharp-firstpass.dll) ← outil éditeur
   FolderAttribute : PropertyAttribute ; FolderInfo ; StringExtensions ; ArrayExtensions
   FolderInternal.Utils (persistance folder_changes.txt)
```

## 2. Inventaire des types et de leurs champs

### 2.1 `Uncapped.Extensions`

| Type | Nature | Champs / constantes (offset) |
|---|---|---|
| `ArrayExtensions` | static `[Extension]` | — |
| `ListExtensions` | static `[Extension]` | — |
| `EnumerableExtensions` | static `[Extension]` | — |
| `BoundsExtensions` | static | `EmptyBounds` (0x0), `EmptyBoundingSphere` (0x18) |
| `GeometryUtilityExtensions` | static | + enum imbriqué `SpherePlaneIntersection` |
| `HitTestData` | **struct** | `_corners`, `_normalizedEdges`, `_planes` (propriétés `Corners/NormalizedEdges/Planes`) |
| `GameObjectExtensions` | static `[Extension]` | 5 machines à états d'itérateur, 2 classes `<>c__DisplayClass0_0/3_0` |
| `MathfExtensions` | static | + classe imbriquée `CRC32` (`static readonly uint[] Crc32Table`) |
| `JsonArrayHelper` | static | + classe imbriquée `Wrapper<T>` (`T[] Items` @0x10) |
| `DeepCloneHelper` | static `[Extension]` | — |
| `RefLinqExtensions` | static `[Extension]` | + `<>c__1<T,TPrevious,NewType>` (2 délégués statiques) |
| `RefLinqOfTypeParam<T>` | **struct** vide | marqueur de type pour `OfType` |
| `TimelineExtensions` | static | — |
| `CommonPbExtensions` | static `[Extension]` | — |
| `CosmeticAssetExtensions` | static | 5 classes `<>c*` / 2 machines à états |
| `JobExtension` | static `[Extension]` | — |

### 2.2 `Uncapped.Utils`

`RGameListenerSet` (struct, 4 délégués) :

| Champ | Offset | Type |
|---|---|---|
| `GamePresentationStartedEvent` | 0x0 | `Action` |
| `SimulationShutdownEvent` | 0x8 | `EventHandler<SimulationShutdownEventArgs>` |
| `UIPostGameFlowEnd` | 0x10 | `Action<UIPostGameFlowEndSignal>` |
| `DisconnectQuitGame` | 0x18 | `Action<DisconnectQuitGameSignal>` |

`AbstractListenerStack<T>` : `protected Stack<T> _listenerStack` @0x10 ;
membres `Push/Pop/Clear` (publics) et `CheckEqual/RegisterListeners/
UnregisterListeners` (abstraits).

`RGameMainListenerStack : AbstractListenerStack<RGameListenerSet>` :
`Simulation _simulation` @0x18, `SignalRouter _signalRouter` @0x20.

### 2.3 `Uncapped.Instrumentation`

`ProfilerTimings` (statique + instance) :

| Membre | Offset | Note |
|---|---|---|
| `RuntimeRequiredGroups` | static 0x0 | `KnownStatGroups[]` |
| `MinMaxAllowedGpuTiming_ms` | static 0x8 | `Vector2` |
| `RequiredDynamicResolutionStats` | static 0x10 | `PerformanceDataSetting[]` |
| `RequiredKnownStatGroupKeys` | static 0x18 | `PerformanceDataSetting[][]` |
| `ExpectedStatsAtOnce` | const = 20 | capacité initiale du dictionnaire |
| `_performanceData` | 0x10 | `Dictionary<PerformanceDataKey,PerformanceData>` |
| `_lastProfileModulesValue` | 0x18 | `string` |

`PerformanceData` (classes imbriquée, `IEquatable`) : `_refCount` 0x10,
`_key` 0x18, `_currentValue` 0x30, `_data` 0x38 (`RingBuffer<Single>`, capacité
`DefaultDataCapacity = 150`), `_globalMinMaxValue` 0x40, `_nextMinMaxValue` 0x48,
`_minMaxFilter` 0x50 (`Nullable<Vector2>`), `_globalFrameCount` 0x5C,
`_globalAccumulatedValue` 0x60, `_prevAccumulatedValue` 0x64,
`_metricRecorder` 0x68 (`ProfilerRecorder`), `_useRecorderCurrentOverLastValue`
0x70, `_isInDetailedTracking` 0x71, `_localFrameCount` 0x74,
`_localAccumulatedValue` 0x78, `_slowestFrames` 0x80
(`PriorityQueue<Single,Single>`).

`PerformanceDataKey` (struct, `IEquatable`) : `_cached` 0x0,
`_cachedHashCode` 0x4, `_category` 0x8 (`ProfilerCategory`), `_statName` 0x10.

`PerformanceDataSetting` (struct) : `Key` 0x0, `UseCurrentValueOverLastValue`
0x18, `MinMaxFilter` 0x1C (`Nullable<Vector2>`).

`PerformanceDataReport` (struct) : `TotalFrameCount` 0x0, `TrackedFrameCount`
0x4, `LocalAverage` 0x8, `GlobalAverage` 0xC, `GlobalMinMax` 0x10,
`SlowestFrames` 0x18 (`Single[]`).

`KnownStatGroups` (enum) : `DynamicResolution = 0`.

### 2.4 `Uncapped.FuzzyLogicAI.Debug`

`AIArmyDebug : ScriptableObject` :

| Champ | Offset | Type |
|---|---|---|
| `OnlyShowNonZero` | 0x18 | `bool` |
| `HQInputFilter` | 0x20 | `RuleNameCollectionHQInput` |
| `HQOutputFilter` | 0x28 | `RuleNameCollectionHQOutput` |
| `HQRuleFilter` | 0x30 | `HQRuleFilter` |
| `TacticalGroupInputFilter` | 0x38 | `RuleNameCollectionTacticalGroupInput` |
| `TacticalGroupOutputFilter` | 0x40 | `RuleNameCollectionTacticalGroupOutput` |
| `TacticalGroupRuleFilter` | 0x48 | `TacticalGroupRuleFilter` |
| `HQFuzzy` | 0x50 | `List<FuzzyDebug<HQFuzzyInput,HQDecisionOutputs,HQRule>>` |
| `TacticalGroup` | 0x58 | `List<FuzzyDebug<TacticalGroupInput,TacticalGroupOutput,TacticalGroupRule>>` |
| `UnitGroupsFuzzy` | 0x60 | `List<FuzzyDebug<UnitGroupInput,UnitMutuallyExclusiveOutput,UnitRule>>` |
| `UnitAbilityFuzzy` | 0x68 | `List<FuzzyDebug<UnitGroupInput,UnitGroupAbilityOutput,UnitAbilityRule>>` |

`FuzzyDebug<TIN,TOUT,TRule>` : `_inputLookup` (`List<VariableWithName>`),
`_outputLookup` (`List<VariableWithName>`), `_rulesSetsLookup`
(`List<RuleSetDebug>`), `_inputFilter` (`RuleNameCollection<TIN>`),
`_outputFilter` (`RuleNameCollection<TOUT>`), `_ruleFilter`
(`FuzzyRuleFilter<TRule,TOUT>`).

`RuleNameCollection<T> : ScriptableObject` : `[SerializeField] List<string>
_ruleName`, `HashSet<string> _cache`.
Dérivées `[CreateAssetMenu]` : `RuleNameCollectionHQInput`,
`…HQOutput`, `…TacticalGroupInput`, `…TacticalGroupOutput`.

`FuzzyRuleFilter<T,OutputType> : ScriptableObject` : `[SerializeField] List<T>
_rules`, `[SerializeField] List<OutputType> _outputFilters`,
`[SerializeField] List<FuzzySetId> _setIdFilters`, `HashSet<uint> _cache`.
Dérivées : `HQRuleFilter : FuzzyRuleFilter<HQRule,HQDecisionOutputs>`,
`TacticalGroupRuleFilter : FuzzyRuleFilter<TacticalGroupRule,TacticalGroupOutput>`.

`RuleSetDebug` : `RuleName` 0x10, `Rules` 0x18 (`List<RuleInfoDebug>`),
`OutputResults` 0x20 (`List<OutputInfoDebug>`), `FilterId` 0x28 (`uint`).
`RuleInfoDebug` : `InputName` 0x10, `FuzzySet` 0x18 (`FuzzySetId`),
`Result` 0x1C, `OpMode` 0x20 (`OperatorMode`).
`OutputInfoDebug` : `ApplyToName` 0x10, `Result` 0x18, `CrispWeight` 0x1C,
`Final` 0x20, `Arithmetic` 0x24 (`Arithmetic`).
`VariableWithName` (struct) : `RuleName` 0x0, `Value` 0x8.

Les mêmes noms existent en version **générée FlatBuffers**
(`Uncapped.Flatbuffers.*`, assembly `RGame.Generated.dll`) : ne pas confondre
les adresses (voir [`07_pieges_et_limites.md`](07_pieges_et_limites.md) §3).

### 2.5 `Folder` / `FolderInternal`

`FolderAttribute : PropertyAttribute` (`[AttributeUsage(Field, AllowMultiple=false,
Inherited=false)]`).
`FolderInfo` : `guid` 0x10, `path` 0x18 ; `ToString()`.
`Folder.StringExtensions` : `LoadFolder<T>`, `ToFolderInfo`, `WithoutFileName`,
`WithoutLastFolder`.
`Folder.ArrayExtensions` : `GetRandomElement<T>`, `GetRandomIndex<T>`.
`FolderInternal.Utils` : `const string dataFilename = "folder_changes.txt"`,
`static List<FolderInfo> _folders`, accès `dataFilepath` / `folders`,
`CreateFoldersFileIfNotExists`, `FolderWithGUIDExists`, `FolderWithPathExists`,
`GetFolders`, `GetFolderWithGUID`, `GetFolderWithPath`, `GetGUIDFromPath`,
`RegisterNewFolder`, `RemoveFolderWithPath`, `SaveFolders`, `UpdateFolderPath`.

## 3. Dépendances montantes et descendantes

| Service | Dépend de | Est utilisé par |
|---|---|---|
| Extensions (algèbre/listes) | mscorlib/System.Linq, Unity.Collections | toute la base de code |
| `GeometryUtilityExtensions`, `HitTestData` | `UnityEngine` (Camera, Plane, Bounds, Ray) | sélection/souris (`world_input`) |
| `GameObjectExtensions` | `UnityEngine` (`Transform`, `Scene`, `SCENE`) | UI, FX, outils |
| `TimelineExtensions` | `UnityEngine.Playables` | audio/animation |
| `DeepCloneHelper` | `System.Runtime.Serialization.Formatters.Binary` | sauvegardes |
| `Uncapped.Utils` | `Simulation`, `SignalRouter` | `RGameMain` |
| `ProfilerTimings` | `Unity.Profiling` (`ProfilerRecorder`, `ProfilerCategory`) | `ProcessUpdate` du jeu |
| `Uncapped.FuzzyLogicAI.Debug` | `Uncapped.Cosmetics`, `Uncapped.FuzzyLogicAI`, `ClientGlobalConfigDefinition` | écran de debug IA |
| `Folder` | `UnityEditor` (`AssetDatabase`, ressources `Resources/`) + Newtonsoft `JsonConvert` | éditeur Unity |
