# 09 — API exhaustive (48 types)

Convention : `Type.Membre` — `signature` — **VA** (adresse de l'instanciation
compilée la plus représentative) — preuve.

## 9.1 `Uncapped.Extensions` (19)

### ArrayExtensions (`RGame.Util`)
| Membre | VA | Notes |
|---|---|---|
| `ArrayEquals<T>(T[],T[])` | 0x18136CFE0 (`Int32Enum`), 0x18136D0A0 (`Object`), 0x18136D160 (shared) | `EqualityComparer<T>.Default` |
| `RemoveFromDuplicate<T>(T[],T,out bool)` | 0x18136D2F0 | compacte le tableau |

### BoundsExtensions
| Membre | VA |
|---|---|
| `static Bounds EmptyBounds` | init statique |
| `static BoundingSphere EmptyBoundingSphere` | init statique |
| `ToBoundingSphere(Bounds)` | 0x183B02CF0 |

### DeepCloneHelper
| Membre | VA |
|---|---|
| `DeepClone<T>(T)` | 0x1813D3460 |

### EnumerableExtensions
| Membre | VA |
|---|---|
| `AllOrNothing<T>(IEnumerable<T>,Func<T,bool>)` | 0x181423380 |
| `AnyOrNothing<T>(…)` | 0x1814233F0 (et 0x181423380 shared) |
| `ExactlyOne<T>(IEnumerable<T>)` | 0x1814234C0 (`uint`), 0x181423840 (shared) |
| `ExactlyOne<T>(IEnumerator<T>)` | 0x181423710 (`uint`), 0x1814239F0 (shared) |
| `ExactlyOneOrDefault<T>(IEnumerable<T>)` | 0x181423BF0 (`uint`), 0x181423E60 (shared) |
| `ExactlyOneOrDefault<T>(IEnumerator<T>)` | 0x181423DB0 (`uint`), 0x181424020 (shared) |
| `HasExactlyOne<T>(IEnumerable<T>)` | 0x1814241B0 (`Object`), 0x181424360 (`uint`), 0x181424510 (shared) |
| `HasExactlyOne<T>(IEnumerator<T>)` | 0x1814242F0 (`Object`), 0x1814244A0 (`uint`), 0x1814245F0 (shared) |

### GameObjectExtensions
| Membre | VA |
|---|---|
| `AsGameObject(object)` | 0x183B042A0 |
| `CanBeEnabled(Component)` | 0x183B03420 |
| `DestroyChildrenRecursive(GameObject)` | 0x183B03180 |
| `DestroyChildrenRecursive(Transform)` | 0x183B031F0 |
| `EnsureComponent<T>(GameObject)` | 0x181463B90 |
| `FindChildrenByName(GameObject,String[])` | 0x183B02DF0 (MoveNext 0x183B04650 ; `b__0` 0x183B04370) |
| `FindChildrenByTag(Transform,String[])` | 0x183B03070 (MoveNext 0x183B05210 ; `b__0` 0x183B043E0) |
| `FindInGameByName(string)` | 0x183B02FC0 (MoveNext 0x183B05D10) |
| `FindInSceneByName(Scene,string)` | 0x183B02F00 (MoveNext 0x183B06380) |
| `GetEnableableComponentsInChildren(GameObject,bool)` | 0x183B041E0 (MoveNext 0x183B069C0) |
| `IsEnabled(Component)` | 0x183B039D0 |
| `IsOnSameLayerAs(Component,GameObject)` | 0x183B03BD0 |
| `IsOnSameLayerAs(GameObject,Component)` | 0x183B03CE0 |
| `IsOnSameLayerAs(GameObject,GameObject)` | 0x183B03DF0 |
| `IsOnSameLayerAs(Component,Component)` | 0x183B03EB0 |
| `SetEnabled(Component,bool)` | 0x183B03750 |
| `SetLayerRecursively(GameObject,int)` | 0x183B04010 |

### GeometryUtilityExtensions
| Membre | VA |
|---|---|
| `ClassifySpherePlaneIntersection(Plane,BoundingSphere)` | 0x183B07DD0 |
| `ClassifySpherePlaneIntersection(Plane,Vector3,float)` | 0x183B07E60 |
| `TestPlanesSphere(HitTestData,BoundingSphere)` | 0x183B07EE0 |
| `TestPlanesSphere(HitTestData,Vector3,float)` | 0x183B07F10 |
| enum `SpherePlaneIntersection` | — |

### HitTestData (struct)
| Membre | VA |
|---|---|
| `get_Corners` / `get_NormalizedEdges` / `get_Planes` | 0x180717FA0 / 0x18070F380 / 0x1806EA1F0 |
| `From2DRect(Camera,Rect)` | 0x183B06EC0 |
| `PopulateFrom2DRect(Camera,Rect)` | 0x183B06F50 |

### JsonArrayHelper (+ Wrapper<T>)
| Membre | VA |
|---|---|
| `FromJson<T>(string)` | 0x1814BB640 |
| `ToJson<T>(T[])` | 0x1814BB6B0 |
| `ToJson<T>(T[],bool)` | 0x1814BB780 |

### ListExtensions
| Membre | VA |
|---|---|
| `SwapAndRemoveBack<T>(IList<T>,int)` | 0x1815017D0 (`Object`), 0x181501900 (shared) |

### MathfExtensions (+ CRC32)
| Membre | VA |
|---|---|
| `HashCombine(ref uint,uint)` | 0x183B08170 |
| `Normalize(float,float,float,float,float)` | 0x183B08150 |
| `CRC32.Crc32(uint,byte[])` | 0x183B081A0 |
| `CRC32()` (cctor) | 0x183B08270 |

### RefLinqExtensions (+ RefLinqOfTypeParam<T>)
| Membre | VA |
|---|---|
| `FirstOrDefault<T,TEnum>(RefLinqEnumerable<T,TEnum>,Func<T,bool>)` | 0x181587DB0 (et 0x181588010 shared) |
| `OfType<T,TPrevious,NewType>(RefLinqEnumerable<T,TPrevious>,RefLinqOfTypeParam<NewType>)` | 0x181588160, 0x181588530, 0x1815889E0, 0x181588E80 (shared) |

### TimelineExtensions
| Membre | VA |
|---|---|
| `GetBehaviours<T>(PlayableGraph,List<T>)` | 0x181233D90 |
| `GetBehaviours<T>(Playable,List<T>)` | 0x181234320 |

### CommonPbExtensions (`RGame.dll`)
| Membre | VA |
|---|---|
| `GetDisplayName(PlayerHandleWithName,bool)` | 0x183DA6360 |
| `ToSemVerString(VersionConfig)` | 0x183DA6410 |

### CosmeticAssetExtensions
| Membre | VA |
|---|---|
| `FindAssets<T>(CosmeticSlotLabelFilter,SimPlayer)` | 0x1813C8780 / 0x1813C88B0 / 0x1813C89E0 |
| `FindAssets<T>(IEnumerable<CosmeticItem>)` | 0x1813C8210 / 0x1813C8380 / 0x1813C85E0 |
| `FindAssets<T>(CosmeticItem)` | 0x1813C82C0 / 0x1813C8430 / 0x1813C86D0 |
| `FindAssets<T>(SimPlayer)` | 0x1813C84A0 / 0x1813C8740 |
| `FindCosmeticItems(CosmeticSlotLabelFilter,SimPlayer)` | 0x183DA41D0 |
| `FindCosmeticItems(CosmeticSlotLabelFilter,IntKey<CosmeticItem>[])` | 0x183DA4250 (MoveNext 0x183DA5FE0) |
| `FindSkinCosmeticEvents(IntKey<UnitType>,IntKey<CosmeticItem>[])` | 0x183DA4360 |
| `FindDefaultFatalityAsset(ClientGlobalConfigDefinition)` | 0x183DA47E0 |
| `FindFatalityAssets(CosmeticSlotLabelFilter,SimPlayer,SimPlayer,ISimulation)` | 0x183DA4C80 |

### JobExtension
| Membre | VA |
|---|---|
| `PopulateIndexLookup<T>(NativeHashMap<int,int>,ReadOnlySpan<uint>,IReadOnlyNativeSparseDataSet<T>)` | 0x1814BB1D0 |

## 9.2 `Uncapped.Utils` (4)

| Membre | VA |
|---|---|
| `IListenerStack<T>.Push/Pop/Clear` | interface (pas de corps) |
| `AbstractListenerStack<RGameListenerSet>.ctor` | 0x182C0C900 |
| `…Push(RGameListenerSet)` | 0x182C0CBC0 |
| `…Pop()` | 0x182C0CA70 |
| `…Clear()` | 0x182C0CD30 |
| `RGameListenerSet` (struct, 4 délégués @0x0/0x8/0x10/0x18) | — |
| `RGameMainListenerStack.ctor(Simulation,SignalRouter)` | 0x183C113E0 |
| `…CheckEqual` | 0x183C11640 |
| `…RegisterListeners` | 0x183C11790 |
| `…UnregisterListeners` | 0x183C118F0 |

## 9.3 `Uncapped.Instrumentation` (6)

| Membre | VA |
|---|---|
| `KnownStatGroups` (enum) | — |
| `ProfilerTimings.ctor` | 0x183AEA570 |
| `…Init` | 0x183AE7B10 |
| `…AddMarker(ProfilerCategory,string)` | 0x183AE81F0 |
| `…ClearMarkers` | 0x183AE7DE0 |
| `…ReadMarkersFromCsv(string)` | 0x183AE8360 |
| `…SetMarkers(List<PerformanceDataKey>)` | 0x183AE8C50 |
| `…StartDetailedTracking(PerformanceDataKey)` | 0x183AE8E60 |
| `…StopDetailedTrackingAndReport(PerformanceDataKey)` | 0x183AE8EE0 |
| `…Shutdown` | 0x1806AF170 (vide) |
| `…ProcessUpdate` | 0x183AE8F80 |
| `…GetMarkerStatNames` | 0x183AE93A0 |
| `…GetLatestMarkerValuesCsv` | 0x183AE9600 |
| `…EnumerateProfilerStats` | 0x183AE98E0 |
| `…GetLatestMarkerValue(PerformanceDataKey)` | 0x183AEA060 |
| `…GetRunningReport(PerformanceDataKey)` | 0x183AEA0E0 |
| `…TrackStat(PerformanceDataKey)` | 0x183AEA1C0 |
| `…TrackStat(PerformanceDataSetting)` | 0x183AEA2A0 |
| `…UntrackStat(PerformanceDataKey)` | 0x183AEA4B0 |
| `PerformanceDataKey.GetKey(ProfilerCategory,string)` | 0x183AEAB70 |
| `PerformanceDataKey.Cache` | 0x183AEACD0 |
| `PerformanceDataKey.Equals(PerformanceDataKey)` | 0x183AEAC80 |
| `PerformanceDataKey.GetHashCode` / `GetHashCodeImpl` | 0x183AEADD0 / 0x183AEAF00 |
| `PerformanceDataKey.ToString` | 0x183AEAE00 |
| `PerformanceDataSetting.ctor(key,bool,Nullable<Vector2>)` | 0x183AEB030 |
| `PerformanceData.ctor(key,bool,Nullable<Vector2>)` | 0x183AEB0B0 |
| `PerformanceData.ctor(setting)` | 0x183AEB410 |
| `PerformanceData.AddRef` | 0x1824D40C0 |
| `PerformanceData.RemoveRef` | 0x183AEB5D0 |
| `PerformanceData.StartDetailedTracking` | 0x183AEB5E0 |
| `PerformanceData.StopDetailedTrackingAndReport` | 0x183AEB5F0 |
| `PerformanceData.GetRunningReport` | 0x183AEB840 |
| `PerformanceData.UpdateMetric` | 0x183AEB880 |
| `PerformanceData.GetData` | 0x1807295D0 *(shared getter)* |
| `PerformanceData.get_LatestValue` | 0x180906290 *(shared getter)* |
| `PerformanceData.get_IsInDetailedTracking` | 0x18087C850 *(shared getter)* |
| `PerformanceData.Equals` / `GetHashCode` | 0x183AEB460 / 0x183AEB5A0 |
| `PerformanceDataReport` (struct) | — |

## 9.4 `Uncapped.FuzzyLogicAI.Debug` (14)

| Membre | VA |
|---|---|
| `AIArmyDebug.ctor` | 0x183D9D910 |
| `AIArmyDebug.Clear` | 0x183D9D7F0 |
| `FuzzyDebug.ctor` | 0x1817B4310 |
| `FuzzyDebug.AddInput` / `AddOutput` / `AddRule` | 0x1817B4070 / 0x1817B4170 / 0x1817B4270 |
| `FuzzyDebug.GetInput(int)` | 0x1817B3FE0 |
| `FuzzyDebug.get_Inputs` / `get_Output` / `get_RulesSets` | 0x1817B3C50 / 0x1817B3D80 / 0x1817B3EB0 |
| `FuzzyDebug.<get_Inputs>b__1_0` / `<get_Output>b__3_0` | 0x1817B45F0 / 0x1817B46F0 |
| `FuzzyDebug.<get_RulesSets>b__5_0` | 0x1817B47F0 |
| `RuleNameCollection<T>.Contains(string)` | 0x182508830 |
| `RuleNameCollection<T>.GetNames` | 0x182508980 |
| `RuleNameCollection<T>.OnValueChange` | 0x182508900 |
| `RuleNameCollectionHQInput/HQOutput/TacticalGroupInput/TacticalGroupOutput.ctor` | 0x183D9DD50 / 0x183D9DD90 / 0x183D9DDD0 / 0x183D9DE10 |
| `FuzzyRuleFilter<T,OutputType>.Contains(RuleSetDebug)` | 0x1817B61F0 (`<Object,Int32Enum>`), 0x1817B7510 (shared) |
| `FuzzyRuleFilter<T,OutputType>.GetFuzzySetIdEnumValues` | 0x1817B55D0 / 0x1817B6780 |
| `FuzzyRuleFilter<T,OutputType>.GetOutputTypeEnumValues` | 0x1817B5B90 / 0x1817B6D40 |
| `FuzzyRuleFilter<T,OutputType>.OnValueChange` | 0x1817B6170 / 0x1817B7490 |
| `FuzzyRuleFilter` b__0/b__1/b__2 | 0x181683E70 / 0x181683F70 / 0x181684060 |
| `FuzzyRuleFilter` b__3/b__4 | 0x181686110 / 0x181686580 |
| `HQRuleFilter.ctor` | 0x183D9DD10 |
| `TacticalGroupRuleFilter.ctor` | 0x183D9DE50 |
| `RuleSetDebug.ctor` | 0x183D9DBB0 |
| `RuleInfoDebug.ctor` / `OutputInfoDebug.ctor` | 0x1806AF170 (vide) |
| `VariableWithName` (struct) | — |

## 9.5 `Folder` / `FolderInternal` (5)

| Membre | VA |
|---|---|
| `FolderAttribute.ctor` | 0x1806AF170 (vide) |
| `FolderInfo.ctor` | 0x1806AF170 |
| `FolderInfo.ToString()` | 0x180733860 (`guid + " " + path`) |
| `Folder.StringExtensions.WithoutFileName` / `WithoutLastFolder` | 0x1807337B0 (même corps) |
| `Folder.StringExtensions.ToFolderInfo(string)` | 0x180733820 (`JsonUtility.FromJson<FolderInfo>`) |
| `Folder.StringExtensions.LoadFolder<T>(string)` | 0x181222060 |
| `Folder.ArrayExtensions.GetRandomElement<T>(T[])` | 0x18136CEA0 |
| `Folder.ArrayExtensions.GetRandomIndex<T>(T[])` | 0x18136CF70 |
| `FolderInternal.Utils.get_dataFilepath` | 0x180732670 |
| `…get_folders` / `GetFolders` | 0x180732750 / 0x180733130 |
| `…CreateFoldersFileIfNotExists` | 0x1807330C0 |
| `…SaveFolders` | 0x180733550 |
| `…GetFolderWithGUID` / `GetFolderWithPath` | 0x180732F90 / 0x180732E60 |
| `…GetGUIDFromPath(string,bool)` | 0x180732D80 |
| `…RegisterNewFolder(string,string)` | 0x180732920 |
| `…RemoveFolderWithPath(string)` | 0x180732AE0 |
| `…UpdateFolderPath(string,string)` | 0x180732810 |
| `…FolderWithGUIDExists` / `FolderWithPathExists` | 0x180732D60 / 0x180732D40 |
