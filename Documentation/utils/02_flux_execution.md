# 02 — Flux d'exécution

## 1. Extensions : pas de cycle de vie

Toute la couche `Uncapped.Extensions` est **sans état et sans ordre
d'initialisation** (sauf deux constantes statiques de `BoundsExtensions` et la
table statique de `CRC32`, construites par le *static constructor* au premier
accès). Les fonctions sont pures vis-à-vis du jeu : elles ne lisent/écrivent
que leurs arguments (ou des objets Unity passés en paramètre).

Seules exceptions à « sans état » :

- `MathfExtensions.CRC32` : `static readonly uint[] Crc32Table` remplie par
  `CRC32()` (0x183B08270) au premier appel de `Crc32`.
- `GameObjectExtensions` : les itérateurs (`FindChildrenByName`,
  `FindChildrenByTag`, `FindInGameByName`, `FindInSceneByName`,
  `GetEnableableComponentsInChildren`) sont des machines à états ; l'état vit
  dans l'instance `d__N` créée à l'appel et libérée à la fin de l'énumération
  (`Dispose`).

## 2. `Uncapped.Utils` — inversion de pile des listeners

Séquence prouvée (désassemblage `RGameMainListenerStack` 0x183C113E0/0x183C11640/
0x183C11790/0x183C118F0 et `AbstractListenerStack<1>` 0x182C0C900/0x182C0CA70/
0x182C0CBC0/0x182C0CD30) :

```
ctor(sim, router)        : _listenerStack = new Stack<RGameListenerSet>()
                           _simulation = sim ; _signalRouter = router
Push(set):
    if (_listenerStack.Count == 0)        // pile vide
        Push(set) ; RegisterListeners()
    else if (!CheckEqual(Peek(), set))    // set différent du sommet
        UnregisterListeners() ; Push(set) ; RegisterListeners()
    // sinon : rien (idempotent)
Pop():
    if (_listenerStack.Count > 0) { UnregisterListeners() ; Pop() }
Clear():
    if (_listenerStack.Count > 0) { UnregisterListeners() ; _listenerStack.Clear() }

RegisterListeners():
    set = Peek()
    _simulation.GamePresentationStartedEvent += set.GamePresentationStartedEvent
    _simulation.SimulationShutdownEvent     += set.SimulationShutdownEvent
    _signalRouter.UIPostGameFlowEnd         += set.UIPostGameFlowEnd
    _signalRouter.DisconnectQuitGame        += set.DisconnectQuitGame
UnregisterListeners(): Delegate.Remove symétrique pour les 4 délégués
CheckEqual(a,b): compare les 4 délégués deux à deux
```

Conséquence : **un seul jeu de listeners est actif à la fois** (celui du sommet
de pile). `Push` d'un set identique au sommet est un no-op ; `Push` d'un set
différent **désabonne** l'ancien puis **abonne** le nouveau.

## 3. `ProfilerTimings` — cycle de vie d'un système

```
[static ctor]  (0x183AEA570 → champs statiques)
     construit RuntimeRequiredGroups, MinMaxAllowedGpuTiming_ms,
     RequiredDynamicResolutionStats, RequiredKnownStatGroupKeys
Init()               (0x183AE7B10)
     _performanceData = new Dictionary<PerformanceDataKey,PerformanceData>(20)
     _lastProfileModulesValue = string.Empty
     foreach setting in RequiredDynamicResolutionStats → TrackStat(setting)
     foreach group in RequiredKnownStatGroupKeys → foreach setting → TrackStat
ProcessUpdate()      (0x183AE8F80)   ← appelé chaque update par le moteur
     foreach (key,data) in _performanceData : data.UpdateMetric()
     foreach (key,data) : PushGraphData(data, data.GlobalMinMax)
AddMarker(cat,name)  (0x183AE81F0)
     key = PerformanceDataKey.GetKey(cat, name) → TrackStat(key)
TrackStat(key)       (0x183AEA1C0)   → enregistre/référence un PerformanceData
UntrackStat(key)     (0x183AEA4B0)   → RemoveRef ; retire si _refCount == 0
StartDetailedTracking(key)            (0x183AE8E60)
     data = _performanceData[key] ; data.StartDetailedTracking()
StopDetailedTrackingAndReport(key)    (0x183AE8EE0)
     data = _performanceData[key] ; return data.StopDetailedTrackingAndReport()
GetRunningReport(key) / GetLatestMarkerValue(key) / GetLatestMarkerValuesCsv()
GetMarkerStatNames() / ReadMarkersFromCsv(fileName) / SetMarkers(keys) / ClearMarkers()
Shutdown()                            (0x1806AF170 = méthode vide)
```

`PerformanceData` (machine interne) :

```
ctor(key, useCurrentOverLastValue, minMaxFilter)
     _data = new RingBuffer<float>(150)  (DefaultDataCapacity)
     _slowestFrames = new PriorityQueue<float,float>()
     _metricRecorder = new ProfilerRecorder(...)
AddRef()  : _refCount++                          (0x1824D40C0)
RemoveRef(): return (--_refCount <= 0)           (0x183AEB5D0)
StartDetailedTracking():                      (0x183AEB5E0)
     _isInDetailedTracking = true (@0x71) ; _localFrameCount = 0 (@0x74)
StopDetailedTrackingAndReport():              (0x183AEB5F0)
     construit un PerformanceDataReport et remet _isInDetailedTracking
UpdateMetric():                               (0x183AEB880)
     lit la métrique (recorder ou LastValue), alimente _data (RingBuffer),
     met à jour _globalFrameCount / _globalAccumulatedValue et min/max
GetData()   : return _data            (vue IReadOnlyCollection<float>)
Equals(other): compare _key
```

## 4. `Uncapped.FuzzyLogicAI.Debug` — flux d'inspection

```
[éditeur ou debug HUD]
   AIArmyDebug.Clear()                       (0x183D9D7F0)
       HQFuzzy.Clear() ; TacticalGroup.Clear()
       UnitGroupsFuzzy.Clear() ; UnitAbilityFuzzy.Clear()

   FuzzyDebug<TIN,TOUT,TRule>.ctor(inputFilter, outputFilter, ruleFilter)
   FuzzyDebug.AddInput(name, value)   → _inputLookup += VariableWithName
   FuzzyDebug.AddOutput(name, value)  → _outputLookup += VariableWithName
   FuzzyDebug.AddRule(ruleSetDebug)   → _rulesSetsLookup += ruleSet
   FuzzyDebug.GetInput(index)         → _inputLookup[index]

   FuzzyDebug.Inputs    ← _inputLookup filtré par _inputFilter.Contains(name)
   FuzzyDebug.Output    ← _outputLookup filtré par _outputFilter.Contains(name)
   FuzzyDebug.RulesSets ← _rulesSetsLookup filtré par _ruleFilter.Contains(ruleSet)

   RuleNameCollection<T>.Contains(name)      (0x182508830)
       _cache.Contains(name) ? true
       : _ruleName.Contains(name) ? (_cache.Add(name) ; true) : false
   RuleNameCollection<T>.OnValueChange()     (0x182508900) → _cache.Clear()

   FuzzyRuleFilter<T,OUT>.Contains(ruleSet)  (0x1817B61F0)
       _cache.Contains(ruleSet.FilterId) ? true
       : _rules.Any(x => x.GetInstanceID() == (int)ruleSet.FilterId)
         && (_outputFilters.Count == 0 || _outputFilters.Any(x => ruleSet.OutputResults.Any(o => o.ApplyToName == x.ToString())))
         && (_setIdFilters.Count == 0 || _setIdFilters.Any(x => ruleSet.Rules.Any(r => r.FuzzySet == x)))
         ? (_cache.Add(ruleSet.FilterId) ; true) : false
   FuzzyRuleFilter<T,OUT>.OnValueChange()    (0x1817B6170) → _cache.Clear()
```

## 5. `Folder` — flux éditeur (voir aussi [`10`](10_dossier_folder_editor.md))

```
FolderAttribute (sur un champ SerializedType) → drawer Odin
   → GetGUIDFromPath(path) / RegisterNewFolder(path,guid)
   → SaveFolders() écrit folder_changes.txt (une ligne "guid path" par entrée)
   → GetFolders() relit le fichier au premier accès (cache statique _folders)
```

Séquence de démarrage : `folders` (getter statique) → si `_folders == null`
alors `_folders = GetFolders()` ; `GetFolders()` appelle d'abord
`CreateFoldersFileIfNotExists()` (crée un fichier vide si absent) puis
`File.ReadAllLines(dataFilepath, Encoding.UTF8)` et reconstruit la liste.
