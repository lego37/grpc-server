# Carte — `MapManager`, `Map`, `MapMeta`

**Niveau** : **prouvé** (désassemblage annoté).
**Sources** : `GameAssembly.dll`, `names_index.tsv`, `DiffableCs`.
**Renvoi** : structure des assets dans
[`../../HDRP/03_scenes_et_cartes.md`](../../HDRP/03_scenes_et_cartes.md).

---

## 1. Rôle et frontière

`MapManager` charge la **scène de carte** en additif (Addressables) et la
prépare. `Map` (composant de la scène) initialise les données de carte
(alliances, taille, données de grille). `MapMeta` (ScriptableObject) décrit la
carte (scène, marqueurs, état initial).

`MapManager` ne possède **pas** la simulation : il fournit la scène à l'écran et
les données de carte à `StaticGameData`.

---

## 2. Cartographie

| Type | Rôle |
|---|---|
| `MapManager` (`MonoBehaviour`) | charge/libère la scène de carte |
| `Map` | données runtime (largeur, profondeur, alliances, funds, tech buildings) |
| `MapMeta` | asset : `Scene`, `MapMarkerList`, `InitialState`, `MapId` |
| `MapBaseFund` | HQ / expansions (positions) |
| `MapArmyColors` | couleurs par armée |
| `MapExpansionActivation` | activation d'expansions |
| `SceneInstance` | instance Addressables chargée |

Champs de `MapManager` : `+0x48` = `IGameDependenciesProvider` ; `CurrentMap`
(propriété) ; `OnLoadMapStarted`.

---

## 3. Flux d'exécution

```text
MapManager.Init(IGameDependenciesProvider)     0x3DBB230
  _gameDeps = deps (+0x48)
  Simulation.SimulationShutdownEvent += ...

Simulation.CreateGame -> MapManager.Load(AssetReference map, Action done)   0x3DBB3E0
  RunCoroutine(<LoadCoroutine>d__18)            0x3DBB660
     └─ MapManager+<LoadCoroutine>d__18.MoveNext   0x3DBCF80
          LoadSceneAsset(map, bucket, Additive, ...)     # Addressables
          SetActiveScene(scene)
          log "Start/Done Activate game scene"
          log "Done LightProbes.Tetrahedralize, took {0}"
          -> InitMap(scene) (coroutine <InitMap>d__19)
          log "Done Init map"
          log "Done artifical wait time"
          UnloadSceneAsset(oldMap, bucket)               # libère l'ancienne
     └─ MapManager+<InitMap>d__19.MoveNext         0x3DBBFE0
          Map.Init(MapMeta)                        0x3DB9540
          SetActiveScene(scene)
          (si scène non chargée) ArgumentException("The scene is not loaded.")
          (si scène invalide)    ArgumentException("The scene is invalid.")

Map.Init(MapMeta)                              0x3DB9540
  GetAllianceData()                            0x3DBED40
  MapWidth / MapHeight
  LoadMapData()                                0x3DBF660
```

---

## 4. Comportement des méthodes

### 4.1 `MapManager.Init(IGameDependenciesProvider)` — `0x3DBB230`

```text
Init(deps):
  this._gameDeps = deps                 # champ +0x48
  Simulation.SimulationShutdownEvent += HandleSimulationShutdown   # 0x3E60230
```

### 4.2 `MapManager.Load(AssetReference, Action)` — `0x3DBB3E0`

```text
Load(mapRef, onLoaded):
  handle = RunCoroutine(<LoadCoroutine>d__18); return handle
```

### 4.3 `MapManager+<LoadCoroutine>d__18.MoveNext` — `0x3DBCF80`

```text
MoveNext():
  WaitUntilTrue(Func<bool>)                                 # attente préalable
  log "Start Activate game scene"
  LoadSceneAsset(mapRef, bucket, LoadSceneMode.Additive, false, onSceneLoaded)
  ... attente IsDone / IsValid
  SetActiveScene(scene)
  log "Done Activate game scene"
  lightProbes = Tetrahedralize() ; log "Done LightProbes.Tetrahedralize, took {0}"
  InitMap(scene)                                            # coroutine
  log "Done Init map"
  WaitUntilTrue(Func<bool>) ; log "Done artifical wait time"
  UnloadSceneAsset(previousMap, bucket)                     # libération
```

### 4.4 `MapManager+<InitMap>d__19.MoveNext` — `0x3DBBFE0`

```text
MoveNext():
  Clear(...) x2
  Map.Init(metaData)                    # 0x3DB9540
  SetActiveScene(scene)
  if !loaded: throw ArgumentException("The scene is not loaded.")
  if !valid:  throw ArgumentException("The scene is invalid.")
```

### 4.5 `Map.Init(MapMeta)` — `0x3DB9540`

```text
Init(meta):
  alliances = GetAllianceData()
  width  = get_MapWidth()
  height = get_MapHeight()
  LoadMapData()
```

### 4.6 `MapManager.Simulation_SimulationShutdown(object, SimulationShutdownEventArgs)` — `0x3DBB8C0`

```text
OnSimulationShutdown():
  transition.SetParentInternal(...)      # détache la carte
  root.SetActive(false)                  # masque la carte
```

---

## 5. Dépendances

| Méthode | Dépend de |
|---|---|
| `MapManager.Init` | `IGameDependenciesProvider`, `Simulation` |
| `MapManager.Load` | `Addressables` (`AssetReference`), coroutine runner |
| `Map.Init` | `MapMeta`, `StaticGameData` (alliances) |

---

## 6. Points d'entrée

- **Changer de carte** : fournir un autre `AssetReference` à `MapManager.Load`.
- **Ajouter une donnée de carte** : étendre `MapMeta` + `Map.Init`.
- **Empêcher le déchargement** : maîtriser `UnloadSceneAsset` dans
  `LoadCoroutine`.

---

## 7. Contraintes

1. **Load additif** : la carte s'ajoute à la scène courante ; elle est
   déchargée au shutdown (`Simulation_SimulationShutdown`).
2. **Coroutines Addressables** : `Load` rend un `CoroutineHandle`, pas une
   `Task`.
3. **`Map.Init` exige une scène valide** : sinon `ArgumentException`.

---

## 8. Exemples techniques

```csharp
public class MapManager : MonoBehaviour {
    private IGameDependenciesProvider _gameDeps;   // +0x48
    public Map CurrentMap { get; }
    public void Init(IGameDependenciesProvider deps);
    public CoroutineHandle Load(AssetReference map, Action onLoaded);
    public bool IsTrackingLoadedMap { get; }
    public bool IsLoading { get; }
}
```

**Réimplémentation** :

```csharp
IEnumerator<float> LoadCoroutine(AssetReference map) {
    var op = Addressables.LoadSceneAsync(map, LoadSceneMode.Additive);
    yield return WaitUntilTrue(() => op.IsDone);
    SceneManager.SetActiveScene(op.Result.Scene);
    yield return InitMap(op.Result);           // Map.Init(metaData)
    if (oldMap.IsValid()) Addressables.UnloadSceneAsync(oldMap);
}
```

---

## 9. Preuves

| Affirmation | Preuve |
|---|---|
| `Init` = deps + abonnement | `il2cpp_disasm.py 0x3dbb230` |
| `Load` = coroutine | `0x3dbb3e0` |
| logs "Done Init map", "Start/Done Activate game scene" | chaînes dans `0x3dbcf80` |
| `Map.Init` | `0x3db9540` |

```powershell
cd 'E:\Battle Aces (Beta)\work\serveur\analysis'
python il2cpp_disasm.py 0x3dbb230 0x3dbb3e0 0x3dbcf80 0x3dbbfe0 0x3db9540
```