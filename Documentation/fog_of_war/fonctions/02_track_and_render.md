# fonctions/02 — Tracking et rendu du masque

**Rôle** : prouver `TrackUnits` → `RenderVisibilityMask` → textures.
**État** : **complet**.

---

## 1. `TrackUnits` — `0x183D9EF80`

```text
positions = frame.Get<IReadOnlySparseDataSet_Common<Vector3>>()   // 0x186AD2C20
states    = frame.Get<IReadOnlySparseDataSet_Common<EntityState>>() // 0x186B03328
alliances = frame.Get<IReadOnlySparseDataSet_Common<uint>>()       // 0x186B36F18
units     = IReadOnlyUnitSet                                      // 0x186AD2D60
pour chaque unit :
    si alliance retenue (filtre 0x1f) :
        _trackedUnits[index].VisionRange = ...
```

## 2. `RenderVisibilityMask` — `0x183DA0BA0`

```text
_renderer.ClearUnits()  (indirect, 0x18345A6C0)
pour chaque FoWUnitData :
    CaptureFriendlyUnitData(position, VisionRange)  // 0x183D9F5B0
    _renderer.QueueUnit(position, radius)           // 0x183DA3F50
```

## 3. `CompileVisibilityTextures` — `0x183DA1170`

```text
_renderer.FireGpuCompute()                  // 0x183DA3D10
VisibilityTexture = _renderer.Draw()        // 0x183DA3CF0
VisibilityTextureBlurred = _blur.Apply(...) // 0x183D9E150
```

## 4. `CompileFogOfWarMinimapTexture` — `0x183DA12A0`

```text
Graphics.Blit(VisibilityTextureBlurred, MinimapFogOfWarTexture,
              _minimapFogOfWarRenderer)      // 0x18503A280
```

## 5. Réimplémentation

```csharp
private void RenderVisibilityMask()
{
    _renderer.ClearUnits();
    foreach (var unit in _trackedUnits)
    {
        CaptureFriendlyUnitData(unit.Position, unit.VisionRange);
        _renderer.QueueUnit(unit.Position, unit.VisionRange);
    }
}

private void CompileVisibilityTextures()
{
    VisibilityTexture = _renderer.Draw();
    VisibilityTextureBlurred = _blur.Apply(VisibilityTexture, _mapInfo.Resolution,
        _blurAmount, _blurIterations, _blurType);
}

private void CompileFogOfWarMinimapTexture()
{
    Graphics.Blit(VisibilityTextureBlurred, MinimapFogOfWarTexture,
                  _minimapFogOfWarRenderer);
}
```

## 6. Preuves

| Affirmation | Niveau | Preuve |
|---|---|---|
| positions/states/alliances | prouvé | `0x183D9EF80` |
| capture + queue | prouvé | `0x183DA0BA0` |
| compute + blur | prouvé | `0x183DA1170` |
| blit minimap | prouvé | `0x183DA12A0` |

**État** : complet.

---

## 7. Voir aussi

- [`../09_fogofwar_manager.md`](../09_fogofwar_manager.md)
- [`../10_visibility_compute.md`](../10_visibility_compute.md)