# fonctions/04 — Minimap

**Rôle** : prouver l'initialisation, la boucle et le rendu de la minimap.
**État** : **complet**.

---

## 1. `MinimapManager.Initialize` — `0x183B4CB80`

```text
abonnements :
  FrameUpdatedEvent (0x183E5F7B0), UnitsInitialized (0x183C04930),
  UnitsReleased (0x183C04EF0), SelectionChanged (0x183BEC6E0),
  AlertPingSignal, PerspectiveArmyColorsChangedSignal, Action<bool>
InputActionMap "Player" (FindActionMap 0x18463D440)
InitFrustrum()                         0x183B4D940
_minimapRenderer.SetupMap(map)         0x183B4F970
StartRendering()                       0x183B4E9C0
_minimapRenderer.RegisterNewUnits(...) 0x183B52080
```

## 2. `StartRendering` — `0x183B4E9C0`

```text
Timing.IsRunning(_updateDrawingHandle)     0x18330CAA0
_updateDrawingHandle = Timing.RunCoroutine(ProcessUpdate)  0x1832F97F0
```

## 3. `ProcessUpdate.MoveNext` — `0x183B4EFC0`

```text
IsCurrentCursorOverTargetUI(...)   0x183BECAA0
UpdateMinimapBlink()               0x183B50E20
DispatchComputeRendering()         0x183B51BD0
UpdateUIIconColor()                0x183B51E90
UpdateCameraFrustum()              0x183B4DE80
```

## 4. `RegisterNewUnits` — `0x183B52080`

```text
pour chaque unit de IReadOnlyUnitSet :
    footprint = GenerateUnitFootprint(unit)        0x183B52C00
    _inUseFootprints.Add(footprint.ID, out index)  0x183781CE0
```

## 5. `UpdateUnitFootprints` — `0x183B52580`

```text
positions = IReadOnlySimFrameCollection / ComponentBuffers / SparseDataSet<Vector3>
pour chaque footprint :
    UpdateMappedUIElement(element, pos, selected, zBuffer, updated)  0x183B53110
SendElementsToBack(zBuffer)     0x183B533A0
SendElementsToFront(updated)    0x183B535E0
```

## 6. `MinimapComputeLayer` — `0x183B4BF20` / `0x183B4C3A0` / `0x183B4C480`

```text
SetupMap(info) -> copie MinimapInfo (+0x50) puis SetupGraphicsResources()
PushDrawItem(size, pos, color) -> remplit _unitMinimapGpuFootprints
Draw() -> FireGpuCompute() -> _outputImage.texture
```

## 7. Réimplémentation

```csharp
public void Initialize()
{
    // abonnements ...
    _playerInputHandler.FindActionMap("Player");
    InitFrustrum();
    _minimapRenderer.SetupMap(_mapManager.CurrentMap);
    StartRendering();
    _minimapRenderer.RegisterNewUnits(_unitManager.Units, _unitSelector.Selection);
}

private IEnumerator<float> ProcessUpdate()
{
    while (true)
    {
        UpdateMinimapBlink();
        DispatchComputeRendering();
        UpdateUIIconColor();
        UpdateCameraFrustum();
        yield return Timing.WaitForOneFrame;
    }
}
```

## 8. Preuves

| Affirmation | Niveau | Preuve |
|---|---|---|
| `Initialize` (abonnements + setup) | prouvé | `0x183B4CB80` |
| boucle | prouvé | `0x183B4EFC0` |
| footprints | prouvé | `0x183B52080` / `0x183B52580` |
| compute | prouvé | `0x183B4BF20` / `0x183B4C480` |

**État** : complet.

---

## 9. Voir aussi

- [`../13_minimap.md`](../13_minimap.md)
- [`../services/05_minimap.md`](../services/05_minimap.md)