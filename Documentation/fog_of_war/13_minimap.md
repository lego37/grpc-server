# 13 — Minimap

**Rôle** : décrire la minimap complète (manager, renderer, compute layer, UI).

---

## 1. `MinimapManager`

`MonoBehaviour`, `IInjectGameDependencies`, `IInitializeHandler`,
`IReleaseHandler`.

| Offset | Champ | Type |
|---:|---|---|
| `0x20` | `_minimapRenderer` | `MinimapRenderer` |
| `0x28` | `_cameraFrustumRenderer` | `CameraFrustumRenderer` |
| `0x30` | `_cameraController` | `CameraController` |
| `0x38` | `_unitManager` | `UnitManager` |
| `0x40` | `_simulation` | `Simulation` |
| `0x48` | `_unitSelector` | `UnitSelector` |
| `0x50` | `_mapManager` | `MapManager` |
| `0x58` | `_signalRouter` | `SignalRouter` |
| `0x60` | `_playerInputHandler` | `PlayerInputHandler` |
| `0x68` | `_updateDrawingHandle` | `CoroutineHandle` |
| `0x70` | `_frustumCorners` | `Vector2[]` |
| `0x78` | `_playerInputEnabled` | bool |
| `0x7C` | `_onHitBlinks` | int |
| `0x80` | `_onHitBlinkDuration` | float |

| Méthode | VA | Rôle |
|---|---|---|
| `Inject(dependencies)` | `0x183B4C860` | injection |
| `Initialize()` | `0x183B4CB80` | abonnements + setup |
| `Release()` | `0x183B4D070` | libération |
| `InitFrustrum()` | `0x183B4D940` | coins de frustum |
| `StartRendering()` | `0x183B4E9C0` | `Timing.RunCoroutine(ProcessUpdate)` |
| `ProcessUpdate()` / `MoveNext` | `0x183B4D8A0` / `0x183B4EFC0` | boucle |
| `UpdateCameraFrustum()` | `0x183B4DE80` | frustum |
| `GameToMinimapWidth/Height()` | `0x183B4E580` / `0x183B4E5A0` | mapping |
| `MinimapToGameWidth/Height()` | `0x183B4E5C0` / `0x183B4E5E0` | mapping inverse |
| `HandleEntityHit(HitByEventData)` | `0x183B4E600` | on-hit |
| `Simulation_FrameUpdated` | `0x183B4E730` | frame |
| `StartRendering` | `0x183B4E9C0` | coroutine |
| `CreatePing(AlertPingSignal)` | `0x183B4EBF0` | ping |
| `MinimapMoveCamera(Vector2)` | `0x183B4ECE0` | déplace la caméra |
| `ProcessMinimapRightClick(Vector3)` | `0x183B4EE00` | ordre |
| `TryActivateUnitAbility(Vector3)` | `0x183B4EE40` | capacité |
| `GetAvailableMinimapObject(prefab, pos)` | `0x183B4EE80` | pool |

### `Initialize` — `0x183B4CB80`

```text
abonnements : FrameUpdatedEvent (0x183E5F7B0), UnitsInitialized,
              UnitsReleased, SelectionChanged, AlertPingSignal,
              PerspectiveArmyColorsChangedSignal, Action<bool>
InputActionMap "Player" (FindActionMap 0x18463D440)
InitFrustrum()                          0x183B4D940
_minimapRenderer.SetupMap(map)          0x183B4F970
StartRendering()                        0x183B4E9C0
_minimapRenderer.RegisterNewUnits(...)  0x183B52080
```

### `ProcessUpdate.MoveNext` — `0x183B4EFC0`

```text
IsCurrentCursorOverTargetUI(...)   0x183BECAA0
UpdateMinimapBlink()               0x183B50E20
DispatchComputeRendering()         0x183B51BD0
UpdateUIIconColor()                0x183B51E90
UpdateCameraFrustum()              0x183B4DE80
```

---

## 2. `MinimapRenderer`

`MonoBehaviour`, `IInjectGameDependencies`, `ICreateHandler`,
`IPointerDownHandler`, `IDragHandler`, `IPointerUpHandler`.
`[RequireComponent(typeof(RawImage))]`, `[RequireComponent(typeof(RectTransform))]`.

| Offset | Champ | Type |
|---:|---|---|
| `0x20` | `_entitySpriteTable` | `EntitySpriteTable` |
| `0x28` | `_loadedEntityMinimapSprites` | `EntitySprite[]` |
| `0x38` | `_unitArmyToEntitySpriteIndexMap` | `Dictionary<uint,int>` |
| `0x40` | `_inUseFootprints` | `SparseDataSet<MinimapFootprint>` |
| `0x48` | `_onHitFootprints` | `List<uint>` |
| `0x50` | `_alertPerfabsConfig` | `AlertPrefabsConfig` |
| `0x58` | `_minimapManager` | `MinimapManager` |
| `0x60` | `_currentMap` | `Map` |
| `0x68` | `_simulation` | `Simulation` |
| `0x70` | `_gameObjectPool` | `IGameObjectPool` |
| `0x78` | `_miniMapPool` | `MinimapElementPool` |
| `0x80` | `_fogOfWarManager` | `FogOfWarManager` |
| `0x88` | `_armyColorsManager` | `ArmyColorsManager` |
| `0x90` | `_backgroundImage` | `RawImage` |
| `0x98` | `_mapImage` | `RawImage` |
| `0xA0` | `_fogOfWarImage` | `RawImage` |
| `0xA8` | `_hoverOverlay` | `RawImage` |
| `0xD0` | `_minimapShader` | `ComputeShader` |
| `0xD8` | `_selectedUnitPlane` | `RawImage` |
| `0xE0` | `_selectedUnitLayer` | `MinimapComputeLayer` |
| `0xE8` | `_unselectedUnitPlane` | `RawImage` |
| `0xF0` | `_unselectedUnitLayer` | `MinimapComputeLayer` |

| Méthode | VA |
|---|---|
| `SetupMap(Map)` | `0x183B4F970` |
| `ResetRenderer()` | `0x183B50500` |
| `ResetFootprints()` | `0x183B50560` |
| `RegisterNewUnits(units, selection)` | `0x183B52080` |
| `ReleaseUnits(units)` | `0x183B52240` |
| `ProcessUnits()` | `0x183B51B00` |
| `UpdateUnitFootprints()` | `0x183B52580` |
| `GenerateUnitFootprint(Unit)` | `0x183B52C00` |
| `UpdateMappedUIElement(...)` | `0x183B53110` |
| `SendElementsToBack(...)` / `SendElementsToFront(...)` | `0x183B533A0` / `0x183B535E0` |
| `DispatchComputeRendering()` | `0x183B51BD0` |
| `UpdateUIIconColor()` | `0x183B51E90` |
| `TriggerOnHitAnimation(id, blinks, dur)` | `0x183B507D0` |
| `DrawPing(alertType, worldPosition)` | `0x183B54170` |
| `OnPointerDown/OnDrag/OnPointerUp` | `0x183B54BF0` / `0x183B54AD0` / `0x183B54E20` |

### `RegisterNewUnits` — `0x183B52080`

```text
pour chaque unit de IReadOnlyUnitSet :
    footprint = GenerateUnitFootprint(unit)     0x183B52C00
    _inUseFootprints.Add(footprint.ID, out index) 0x183781CE0
```

### `UpdateUnitFootprints` — `0x183B52580`

```text
positions = IReadOnlySimFrameCollection / ComponentBuffers / SparseDataSet<Vector3>
pour chaque footprint :
    UpdateMappedUIElement(element, minimapPos, selected, zBuffer, updated)
                                                     0x183B53110
SendElementsToBack(zBuffer)                          0x183B533A0
SendElementsToFront(updated)                         0x183B535E0
```

---

## 3. `MinimapComputeLayer`

| Offset | Champ | Type |
|---:|---|---|
| `0x10` | `_minimapTexture` | `RenderTexture` |
| `0x18` | `_minimapShader` | `ComputeShader` |
| `0x20` | `_clearColor` | `Color` |
| `0x30` | `_unitFootprintBuffer` | `ComputeBuffer` |
| `0x38` | `_unitCount` | int |
| `0x40` | `_unitMinimapGpuFootprints` | `GpuFootprint[]` |
| `0x48` | `_outputImage` | `RawImage` |
| `0x50` | `_minimapInfo` | `MinimapInfo` |

Constantes : `MaxMinimapLayerUnitCount = 2000`, `ThreadGroupDimention = 8`.
Propriétés : `MinimapLayerResultTextureId`, `UnitCountId`,
`UnitFootprintBufferId`.

**Compute shader réel** (extrait des bundles) : `MinimapCompute`, kernel
`CSMain`, cbuffer `$Globals` (`_UnitCount` int@0),
`in:_UnitFootprintBuffer`, `out:_MinimapLayerResult`. Voir
[`annexes/shaders_et_kernels.md`](annexes/shaders_et_kernels.md).

| Méthode | VA |
|---|---|
| `SetupMap(MinimapInfo)` | `0x183B4BF20` |
| `SetupGraphicsResources()` | `0x183B4BF60` |
| `PushDrawItem(iconSize, pos, color)` | `0x183B4C3A0` |
| `Draw()` | `0x183B4C480` |
| `FireGpuCompute()` | `0x183B4C490` |
| `Clear()` | `0x183B4C670` |
| `OnDestroy()` | `0x183B4C270` |

`SetupMap` copie `MinimapInfo` dans `+0x50` puis `SetupGraphicsResources()`.
`PushDrawItem` remplit `_unitMinimapGpuFootprints` (`+0x40`) tant que
`_unitCount < 2000`.

### `GpuFootprint`

`SquarePayload` (`Vector4`, `0x0`) + `Color` (`Vector4`, `0x10`) : envoyé au
compute shader.

---

## 4. `MinimapFootprint`

| Offset | Champ | Type |
|---:|---|---|
| `0x10` | `LocationOnMinimap` | `Vector2` |
| `0x18` | `IconSize` | float |
| `0x1C` | `OriginalColor` | Color |
| `0x2C` | `SelectedColor` | Color |
| `0x3C` | `IsSelected` | bool |
| `0x3D` | `IsHit` | bool |
| `0x3E` | `IsBlinking` | bool |
| `0x40` | `CurrentBlink` | int |
| `0x44` | `MaxBlink` | int |
| `0x48` | `BlinkDuration` | float |
| `0x4C` | `NextBlinkTime` | float |
| `0x50` | `UIElement` | `MinimapElementComponent` |

`IDisposable.Dispose()` rend l'élément UI au pool.

---

## 5. `MinimapElementComponent` / `MinimapElementPool`

`MinimapElementComponent` (`MonoBehaviour`) :

| Offset | Champ |
|---:|---|
| `0x20` | `Transform` (`RectTransform`) |
| `0x28` | `Image` |
| `0x30` | `SpriteIndex` (int) |
| `0x34` | `ZPriority` (uint) |
| `0x38` | `UseOnHitAnimation` (bool) |
| `0x39` | `UseEnemyOnDeathColor` (bool) |

`MinimapElementPool : Pool<MinimapElementComponent>` redéfinit
`CreatePooledItem`, `OnTakeFromPool`, `OnReleasedToPool`,
`OnDestroyPoolObject`.

---

## 6. `MinimapInfo`, `ArmyMinimapColors`, `MinimapInputHandler`

- `MinimapInfo` : `RenderingResolution`@`0x0`, `GameToMinimapWidth`@`0x8`,
  `GameToMinimapHeight`@`0xC`.
- `ArmyMinimapColors` : `Color`@`0x10`, `InactiveColor`@`0x20`.
- `MinimapInputHandler` : `MonoBehaviour` sans champ (LOT-13 pour l'input).

---

## 7. Réimplémentation (footprint)

```csharp
public sealed class MinimapFootprint : IDisposable
{
    public Vector2 LocationOnMinimap;   // 0x10
    public float IconSize;              // 0x18
    public Color OriginalColor;         // 0x1C
    public Color SelectedColor;         // 0x2C
    public bool IsSelected;             // 0x3C
    public bool IsHit;                  // 0x3D
    public bool IsBlinking;             // 0x3E
    public int CurrentBlink;            // 0x40
    public int MaxBlink;                // 0x44
    public float BlinkDuration;         // 0x48
    public float NextBlinkTime;         // 0x4C
    public MinimapElementComponent UIElement; // 0x50

    public void Dispose() => UIElement = null; // rendu au pool par le renderer
}
```

## 8. Preuves

| Affirmation | Niveau | Preuve |
|---|---|---|
| champs/offsets | prouvé | `_fog_api.txt` |
| `Initialize` (abonnements + setup) | prouvé | `0x183B4CB80` |
| boucle `ProcessUpdate` | prouvé | `0x183B4EFC0` |
| `RegisterNewUnits`/`UpdateUnitFootprints` | prouvé | `0x183B52080` / `0x183B52580` |
| compute layer | prouvé | `0x183B4BF20` / `0x183B4C3A0` / `0x183B4C480` |

**État** : complet.

---

## 9. Voir aussi

- [`services/05_minimap.md`](services/05_minimap.md)
- [`fonctions/04_minimap.md`](fonctions/04_minimap.md)
- [`14_modele_de_donnees.md`](14_modele_de_donnees.md)