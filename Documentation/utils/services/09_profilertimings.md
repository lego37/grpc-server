# Profilage (`Uncapped.Instrumentation`)

**Identité** : `Uncapped.Instrumentation.ProfilerTimings` + types imbriqués
`KnownStatGroups`, `PerformanceData`, `PerformanceDataKey`,
`PerformanceDataSetting`, `PerformanceDataReport` — `RGame.Instrumentation.dll`
— **prouvé** (structure et principaux flux) ; mettre à jour le cache : voir §9.
**Sources** : `DiffableCs/RGame.Instrumentation/Uncapped/Instrumentation/ProfilerTimings.cs`
(186 lignes) ; désassemblage `_utils_dis5.u8.txt` (0x183AE7B10…0x183AE8EE0) et
`_utils_dis13.u8.txt`.

## 1. Rôle et frontière

Collecter et agréger des **métriques de performance** (par `ProfilerCategory` +
nom), produire des rapports (moyenne locale/globale, min/max, frames les plus
lentes) et un CSV d'export. **Ne possède pas** les compteurs du moteur
(`ProfilerRecorder` d'Unity) ; il les enveloppe.

## 2. Cartographie

Voir [`../01_cartographie_stack.md`](../01_cartographie_stack.md) §2.3 pour les
offsets complets. Points clés :

| Élément | Offset/const |
|---|---|
| `PerformanceData.DefaultDataCapacity` | const = 150 |
| `PerformanceData._data` (`RingBuffer<Single>`) | 0x38 |
| `PerformanceData._metricRecorder` (`ProfilerRecorder`) | 0x68 |
| `PerformanceData._isInDetailedTracking` | 0x71 |
| `PerformanceData._localFrameCount` | 0x74 |
| `PerformanceData._slowestFrames` (`PriorityQueue<Single,Single>`) | 0x80 |
| `ProfilerTimings._performanceData` (`Dictionary<PerformanceDataKey,PerformanceData>`) | 0x10 |
| `ProfilerTimings.ExpectedStatsAtOnce` | const = 20 |

## 3. Flux d'exécution

```
[static ctor] 0x183AEA570
    RuntimeRequiredGroups / MinMaxAllowedGpuTiming_ms /
    RequiredDynamicResolutionStats / RequiredKnownStatGroupKeys

Init() 0x183AE7B10
    _performanceData = new Dictionary<>(ExpectedStatsAtOnce = 20)
    _lastProfileModulesValue = ""
    foreach s in RequiredDynamicResolutionStats → TrackStat(s)
    foreach group in RequiredKnownStatGroupKeys → foreach s → TrackStat(s)

ProcessUpdate() 0x183AE8F80                      ← chaque frame (vtable +0x228)
    foreach (k,d) in _performanceData : d.UpdateMetric()
    foreach (k,d) : PushGraphData(d, d._globalMinMaxValue)

AddMarker(cat,name) 0x183AE81F0
    key = PerformanceDataKey.GetKey(cat, name) ; TrackStat(key)

TrackStat(key) 0x183AEA1C0 / TrackStat(setting) 0x183AEA2A0
UntrackStat(key) 0x183AEA4B0 → RemoveRef ; supprime si dernier

StartDetailedTracking(key) 0x183AE8E60
StopDetailedTrackingAndReport(key) 0x183AE8EE0 → PerformanceDataReport
GetRunningReport(key) 0x183AEA0E0 / GetLatestMarkerValue(key) 0x183AEA060
GetLatestMarkerValuesCsv 0x183AE9600 / GetMarkerStatNames 0x183AE93A0
ReadMarkersFromCsv 0x183AE8360 / SetMarkers 0x183AE8C50 / ClearMarkers 0x183AE7DE0
Shutdown 0x1806AF170 (vide)
```

`PerformanceData.UpdateMetric()` (0x183AEB880) alimente le `RingBuffer<float>`
(150), met à jour `_globalFrameCount`, `_globalAccumulatedValue`,
`_globalMinMaxValue`/`_nextMinMaxValue`, et (si détail) `_localFrameCount`,
`_localAccumulatedValue`, `_slowestFrames`. `PerformanceDataKey.GetHashCodeImpl`
(0x183AEAF00) hache `_category` + `_statName` (cache `_cached`/`_cachedHashCode`).

## 4. Dépendances

| fonction | module | attend | produit |
|---|---|---|---|
| `ProcessUpdate` | `RingBuffer<Single>`, `PriorityQueue<Single,Single>` | — | historiques mis à jour |
| `PerformanceData` | `Unity.Profiling.ProfilerRecorder` | métrique | valeur courante |
| `ReadMarkersFromCsv` | mscorlib (IO/split) | fichier CSV | `List<PerformanceDataKey>` |

## 5. Points d'entrée

- `Init()` est le seul initialiseur ; `ProcessUpdate()` est appelé par le
  moteur chaque frame (preuve vtable `klass+0x228`, cf. LOT-01,
  `serveur/analysis/ba_vtable.js`).
- `AddMarker(cat,name)` est le point d'enregistrement ad hoc.
- `ReadMarkersFromCsv` / `SetMarkers` permettent de rejouer une configuration.

## 6. Contraintes

- `ProfilerRecorder` doit être `Dispose` (fait via `RemoveRef`/retrait).
- `ReadMarkersFromCsv` dépend du format CSV produit par
  `GetLatestMarkerValuesCsv`.
- `Shutdown()` est **vide** : aucune libération globale à l'arrêt au-delà du
  GC.
- `KnownStatGroups.DynamicResolution = 0` est le seul groupe connu.

## 7. Exemples techniques

```csharp
var pt = new ProfilerTimings();
pt.Init();
pt.AddMarker(ProfilerCategory.Render, "GBuffer");
pt.StartDetailedTracking(PerformanceDataKey.GetKey(ProfilerCategory.Render, "GBuffer"));
// chaque frame : pt.ProcessUpdate();
var report = pt.StopDetailedTrackingAndReport(key); // LocalAverage/GlobalAverage/GlobalMinMax/SlowestFrames
string csv = pt.GetLatestMarkerValuesCsv();
```

## 8. Recettes

```powershell
python -u il2cpp_disasm.py 0x183AEA570 0x183AE7B10 0x183AE8F80 0x183AEA1C0 0x183AEA4B0 > _prof.txt 2>&1
python -u find_group.py "Instrumentation/ProfilerTimings"
# preuve runtime (vtable ProcessUpdate) : serveur/analysis/ba_vtable.js
```

## 9. Preuves et état

| affirmation | niveau | preuve |
|---|---|---|
| `ProcessUpdate` = `UpdateMetric` puis push graphe | prouvé | 0x183AE8F80 |
| `Init` : dictionnaire capacité 20 + `TrackStat` sur les groupes | prouvé | 0x183AE7B10 |
| `AddMarker` → `PerformanceDataKey.GetKey` → `TrackStat` | prouvé | 0x183AE81F0 |
| `StartDetailedTracking` met `_isInDetailedTracking`@0x71 et `_localFrameCount`@0x74 | prouvé | 0x183AE8E60 (LOT-01) |
| `RemoveRef` = `--_refCount <= 0` | prouvé | 0x183AEB5D0 |
| `ProcessUpdate` appelé par le moteur (vtable +0x228) | prouvé (runtime) | LOT-01 `ba_vtable.js` |

**État** : complet pour l'API et les flux ; le **détail arithmétique** de
`PerformanceData.UpdateMetric` (agrégation exacte min/max et politique
`useCurrentOverLast`) est adossé au désassemblage (0x183AEB880) et aux
constantes du type ; un point résiduel est consigné dans
[`../../LEDGER/04_points_ouverts.md`](../../LEDGER/04_points_ouverts.md).
