# 09 — `FogOfWarManager`

**Rôle** : décrire le composant central de visibilité.

---

## 1. Champs

| Offset | Champ | Type | Rôle |
|---:|---|---|---|
| `0x20` | `_presentationComponentBuffers` | `PresentationComponentBuffers` | buffers de présentation |
| `0x28` | `_simulation` | `Simulation` | simulation |
| `0x30` | `_unitManager` | `UnitManager` | unités |
| `0x38` | `_staticGameData` | `StaticGameData` | tables |
| `0x40` | `_mapManager` | `MapManager` | carte |
| `0x48` | `_mapInfo` | `MapInfo` | carte Fog of War |
| `0x68` | `_visibilityComputeShader` | `ComputeShader` | compute de visibilité |
| `0x70` | `_renderer` | `VisibilityRendererCompute` | rendu du masque |
| `0x78` | `_blurAmount` | int | lissage |
| `0x7C` | `_blurIterations` | int | itérations |
| `0x80` | `_blurType` | `BlurType` | type |
| `0x88` | `_blur` | `Blur` | blur |
| `0x90` | `_updateDrawingHandle` | `CoroutineHandle` | coroutine |
| `0x98` | `_overlayFog` | `FogOfWarOverlayPass` | overlay |
| `0xA0` | `_volumetricFog` | `VolumetricFogOfWar` | volumétrique |
| `0xA8` | `_useOverlayFog` | bool | mode overlay |
| `0xA9` | `_useVolumetricFog` | bool | mode volumétrique |
| `0xB0` | `VisibilityTexture` | `RenderTexture` | masque brut |
| `0xB8` | `VisibilityTextureBlurred` | `Texture` | masque lissé |
| `0xC0` | `MinimapFogOfWarTexture` | `RenderTexture` | texture minimap |
| `0xC8` | `_minimapFogOfWarRenderer` | `Material` | blit minimap |
| `0xD0` | `MinimapFogColor` | `Color32` | couleur minimap |
| `0xD8` | `VisualPassMaterial` | `Material` | pass visuel |
| `0xE0` | `_blurMaterial` | `Material` | blur |
| `0xE8`/`0xE9` | `_persistEnemyCount` / `_clearEnemyCountNextFrame` | bool | comptage ennemis |
| `0xF0` | `_trackedUnits` | `ComponentBuffer<FoWUnitData>` | unités suivies |

Constante : `ClearColor = 255`.

---

## 2. Méthodes

| Méthode | VA | Rôle |
|---|---|---|
| `Init(sim, unitManager, mapManager, signalRouter, buffers)` | `0x183D9E680` | initialise + abonnements |
| `SetupGraphicsResources(MapInfo)` | `0x183DA09A0` | ressources GPU |
| `TrackUnits(units, frame, localAllianceId)` | `0x183D9EF80` | suit les unités |
| `UnitManager_UnitsInitialized` | `0x183D9EF20` | nouveau lot |
| `UnitManager_UnitsReleased` | `0x183D9F7A0` | libération |
| `ResetTrackedUnits()` | `0x183D9FD40` | vide le tracking |
| `OnLocalArmyChanged(signal)` | `0x183D9FD90` | changement d'armée |
| `CaptureFriendlyUnitData(pos, range)` | `0x183D9F5B0` | unité amie |
| `CaptureEnemyUnitData(pos, velocity)` | `0x183D9F640` | unité ennemie |
| `RenderVisibilityMask()` | `0x183DA0BA0` | remplit le compute |
| `CompileVisibilityTextures()` | `0x183DA1170` | compute + blur |
| `CompileFogOfWarMinimapTexture()` | `0x183DA12A0` | blit minimap |
| `RefreshMode(signal)` | `0x183D9FE70` | change de mode |
| `ShouldUseOverlay(quality)` | `0x183D9FE60` | `quality == 0` |
| `ShouldUseVolumetric(quality)` | `0x18371D710` | `quality != 0` |
| `MapManager_OnLoadMap(signal)` | `0x183D9FFD0` | nouvelle carte |
| `GetRenderer(volume)` | `0x183DA1430` | récupère l'overlay |
| `OnDestroy()` | `0x183DA1550` | libération |
| `get_MapInfo` / `get_UseOverlayFog` / `get_UseVolumetricFog` | `0x183D9E420` / `0x18086CE60` / `0x1837760C0` | accès |
| `set_UseOverlayFog` / `set_UseVolumetricFog` | `0x183D9E440` / `0x183D9E540` | mode |

---

## 3. `Init` — `0x183D9E680`

```text
1. si _visibilityComputeShader == null :
       Debug.LogError("Visibility compute shader missing on FogOfWarManager")
2. _renderer = new VisibilityRendererCompute(_visibilityComputeShader)
3. _blur = new Blur(_blurMaterial)
4. abonne :
       GameCreatedEvent, GameCompletedEvent, SimulationShutdownEvent
       UnitsInitialized, UnitsReleased
       LocalArmyChangedSignal, MapLoadedSignal, RefreshFogOfWarModeSignal
5. lit VariableRegister -> set_UseOverlayFog / set_UseVolumetricFog
6. SetupGraphicsResources(_mapInfo)
```

Preuves : `0x186AB1AD0` (chaîne), `0x186AB1AB8`
(`TypeInfo:VisibilityRendererCompute`), `0x186AB1F20` (`TypeInfo:Blur`),
`0x183E5FA90`/`0x183E5FF50`/`0x183E60230` (events game),
`0x183C04930`/`0x183C04EF0` (unités), `0x186AF3898`/`0x186AED620`/`0x186AB1F00`
(signaux), `0x183B0A670` (`VariableRegister`).

---

## 4. `TrackUnits` — `0x183D9EF80`

```text
positions = frame.Get<SparseDataSet<Vector3>>()      // 0x186AD2C20
states    = frame.Get<SparseDataSet<EntityState>>()  // 0x186B03328
alliances = frame.Get<SparseDataSet<uint>>()         // 0x186B36F18
pour chaque unit de units (IReadOnlyUnitSet) :
    retenir si alliance correspond (filtre / 0x1f)
    _trackedUnits[index] = new FoWUnitData { VisionRange = ... }
```

---

## 5. `RenderVisibilityMask` — `0x183DA0BA0`

```text
_renderer.ClearUnits()                     // 0x18345A6C0 (indirect)
pour chaque FoWUnitData :
    CaptureFriendlyUnitData(position, VisionRange)   // 0x183D9F5B0
    -> _renderer.QueueUnit(...)                       // 0x183DA3F50
```

---

## 6. `CompileVisibilityTextures` — `0x183DA1170`

```text
_renderer.FireGpuCompute()                // 0x183DA3D10
VisibilityTexture = _renderer.Draw()      // 0x183DA3CF0
VisibilityTextureBlurred = _blur.Apply(VisibilityTexture, _mapInfo.Resolution,
                                       _blurAmount, _blurIterations, _blurType)
                                          // 0x183D9E150
```

## 7. `CompileFogOfWarMinimapTexture` — `0x183DA12A0`

```text
Graphics.Blit(VisibilityTextureBlurred, MinimapFogOfWarTexture,
              _minimapFogOfWarRenderer)   // 0x18503A280
MinimapFogColor appliquée via le matériau
```

---

## 8. Mode — `RefreshMode` — `0x183D9FE70`

```text
UseOverlayFog    = ShouldUseOverlay(signal.Quality)      // 0x183D9E440
UseVolumetricFog = ShouldUseVolumetric(signal.Quality)   // 0x183D9E540
```

`ShouldUseOverlay(0)` = `true` ; `ShouldUseVolumetric(1|2)` = `true`.

---

## 9. Réimplémentation (extrait)

```csharp
public void Init(Simulation simulation, UnitManager unitManager,
                 MapManager mapManager, SignalRouter signalRouter,
                 PresentationComponentBuffers buffers)
{
    _simulation = simulation; _unitManager = unitManager;
    _mapManager = mapManager; _presentationComponentBuffers = buffers;

    if (_visibilityComputeShader == null)
    {
        Debug.LogError("Visibility compute shader missing on FogOfWarManager");
        return;
    }
    _renderer = new VisibilityRendererCompute(_visibilityComputeShader);
    _blur = new Blur(_blurMaterial);

    GameEvents.GameCreated += SimEvent_GameCreated;
    GameEvents.GameCompleted += SimEvent_GameCompleted;
    GameEvents.SimulationShutdown += SimEvent_SimulationShutdown;
    unitManager.UnitsInitialized += UnitManager_UnitsInitialized;
    unitManager.UnitsReleased += UnitManager_UnitsReleased;
    signalRouter.Subscribe<LocalArmyChangedSignal>(OnLocalArmyChanged);
    signalRouter.Subscribe<MapLoadedSignal>(MapManager_OnLoadMap);
    signalRouter.Subscribe<RefreshFogOfWarModeSignal>(RefreshMode);

    var vars = VariableRegister.Instance;
    UseOverlayFog = vars.OverlayFogEnabled;
    UseVolumetricFog = vars.VolumetricFogEnabled;
}
```

## 10. Preuves

| Affirmation | Niveau | Preuve |
|---|---|---|
| champs/offsets | prouvé | `_fog_api.txt` |
| `Init` (renderer, blur, abonnements) | prouvé | `0x183D9E680` |
| `TrackUnits` (positions/states/alliances) | prouvé | `0x183D9EF80` |
| `CompileVisibilityTextures` | prouvé | `0x183DA1170` |
| `CompileFogOfWarMinimapTexture` | prouvé | `0x183DA12A0` |
| `ShouldUseOverlay/Volumetric` | prouvé | `0x183D9FE60` / `0x18371D710` |

**État** : complet.

---

## 11. Voir aussi

- [`10_visibility_compute.md`](10_visibility_compute.md)
- [`services/01_fogofwar_manager.md`](services/01_fogofwar_manager.md)
- [`fonctions/01_fogofwar_init.md`](fonctions/01_fogofwar_init.md)