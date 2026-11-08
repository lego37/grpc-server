# 03 — Dépendances

## 1. Dépendances amont (ce que les utilitaires consomment)

### 1.1 BCL / .NET

| Utilitaire | Dépendances prouvées |
|---|---|
| `ArrayExtensions.ArrayEquals` | `EqualityComparer<T>.Default` (VAs 0x1811F2A30 pour `Int32Enum`, 0x1812B1EB0 pour `Object`) |
| `EnumerableExtensions` | `IEnumerator<T>` / `IEnumerable<T>` ; lève `"Sequence doesn't contain exactly one element"` |
| `ListExtensions.SwapAndRemoveBack` | `IList<T>` (`get_Item`, `set_Item`, `RemoveAt`) |
| `DeepCloneHelper.DeepClone` | `BinaryFormatter` (0x186B57788), `MemoryStream` (0x186B4B760), `IDisposable` |
| `JsonArrayHelper` | `UnityEngine.JsonUtility.ToJson(Object,bool)` (0x185119630) ; `FromJson<T>` générique partagé (0x1814C4310/0x1814C41F0) |
| `MathfExtensions` | mscorlib pur (pas de dépendance Unity dans `HashCombine`/`Normalize`/`Crc32`) |
| `CommonPbExtensions` | `string.Concat`, `string.Format("{0}.{1}.{2}")` |
| `FolderInternal.Utils` | `File.Exists/WriteAllText/ReadAllLines`, `Encoding.UTF8`, `Newtonsoft.Json` (`JsonUtility`-style) |
| `Folder.StringExtensions.ToFolderInfo` | `JsonUtility.FromJson<FolderInfo>` (0x1814C41F0) |

### 1.2 Unity

| Utilitaire | API Unity |
|---|---|
| `BoundsExtensions` | `Bounds`, `BoundingSphere` |
| `GeometryUtilityExtensions` | `Plane`, `BoundingSphere`, `Vector3` |
| `HitTestData` | `Camera.ScreenToWorldPoint`, `Plane(Vector3,Vector3,Vector3)`, `Rect` |
| `GameObjectExtensions` | `Transform`, `GameObject`, `Component`, `Behaviour`, `Renderer`, `Collider`, `Rigidbody`, `MeshFilter`, `CharacterJoint`, `HingeJoint`, `CanvasRenderer`, `AudioSource`, `SceneManager.GetSceneAt`, `Scene.GetRootGameObjects`, `Resources` |
| `TimelineExtensions` | `UnityEngine.Playables.Playable`, `PlayableGraph`, `PlayableOutput.GetOutput` |
| `ProfilerTimings` | `Unity.Profiling.ProfilerRecorder`, `ProfilerCategory` |
| `Folder.StringExtensions.LoadFolder` | `Resources.LoadAll`, `AssetDatabase` |

### 1.3 Types du jeu

| Utilitaire | Types du jeu |
|---|---|
| `JobExtension` | `NativeHashMap<int,int>`, `ReadOnlySpan<uint>`, `IReadOnlyNativeSparseDataSet<T>` (`Uncapped.Collections`) |
| `Uncapped.Utils` | `Simulation`, `SignalRouter`, `SimulationShutdownEventArgs`, `UIPostGameFlowEndSignal`, `DisconnectQuitGameSignal` |
| `CommonPbExtensions` | `PlayerHandleWithName`, `VersionConfig` (`Uncapped.CommonPb`) |
| `CosmeticAssetExtensions` | `CosmeticItem`, `CosmeticSlotLabelFilter`, `CosmeticItemEventCollectionKey`, `EventCollection`, `SimPlayer`, `ISimulation`, `ClientGlobalConfigDefinition`, `IntKey<T>`, `RefLinqEnumerable<,>` |
| `FuzzyLogicAI.Debug` | `HQRule`, `TacticalGroupRule`, enums `HQFuzzyInput`/`HQDecisionOutputs`/`TacticalGroupInput`/`TacticalGroupOutput`/`UnitGroupInput`/`UnitMutuallyExclusiveOutput`/`UnitGroupAbilityOutput`/`UnitRule`/`UnitAbilityRule`, `FuzzySetId`, `OperatorMode`, `Arithmetic` (`RGame.Generated`) |
| `Folder` | `FolderInfo` (propre) |

## 2. Dépendances aval (qui utilise quoi)

- `Uncapped.Extensions` (algèbre, listes, géométrie, GameObject) est appelé par
  **presque tous les systèmes** : voir `_utils_callers.py`
  (`serveur/analysis/_utils_callers.py`) qui énumère les sites d'appel `E8`
  (RVA appelant → VA appelée → nom).
- `Uncapped.Utils.RGameMainListenerStack` est construit par **`RGameMain`**
  (`Simulation`, `SignalRouter`) ; c'est le point d'inversion d'écoute du jeu.
- `ProfilerTimings` est instancié par le **système de profilage** ; son
  `ProcessUpdate` est enregistré à l'offset de vtable `klass+0x228`
  (méthode de preuve vtable réutilisée de LOT-01, `serveur/analysis/ba_vtable.js`).
- `Uncapped.FuzzyLogicAI.Debug` est consommé par l'**UI de débogage IA**
  (les assets `AIArmyDebug_Army_*` sont référencés par `IntKey`/`AIFuzzyInfo`).
- `Folder` est consommé par les **drawers d'inspecteur Odin** (éditeur).

## 3. Graphe de dépendance (extrait)

```
JobExtension ──────────► Uncapped.Collections (IReadOnlyNativeSparseDataSet)
CosmeticAssetExtensions ► CosmeticItem / EventCollection / ClientGlobalConfig / RefLinq
FuzzyDebug ────────────► RuleNameCollection / FuzzyRuleFilter / RuleSetDebug
                              │
                              └─► enums RGame.Generated (HQFuzzyInput, …)
Uncapped.Utils ────────► Simulation / SignalRouter (RGame)
ProfilerTimings ───────► Unity.Profiling ; RingBuffer<Single> (Uncapped.Collections)
Folder ────────────────► UnityEditor + Newtonsoft.Json
```

Aucune dépendance **descendante** : ces utilitaires ne sont jamais requis par
`Uncapped.Collections` ni par le fixed-point (à l'exception de `RingBuffer` et
`PriorityQueue` **utilisés par** `ProfilerTimings`, sens inverse du graphe).
