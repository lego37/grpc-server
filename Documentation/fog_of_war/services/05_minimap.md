# services/05 — Minimap

**Namespace** : `Uncapped`. **État** : **complet**. **Types** : 10.

| Type | Base | Champs (offset) | Rôle |
|---|---|---|---|
| `MinimapManager` | `MonoBehaviour`, `IInjectGameDependencies`, `IInitializeHandler`, `IReleaseHandler` | `_minimapRenderer`@`0x20`, `_cameraFrustumRenderer`@`0x28`, `_cameraController`@`0x30`, `_unitManager`@`0x38`, `_simulation`@`0x40`, `_unitSelector`@`0x48`, `_mapManager`@`0x50`, `_signalRouter`@`0x58`, `_playerInputHandler`@`0x60` | orchestrateur |
| `MinimapRenderer` | `MonoBehaviour`, `IInjectGameDependencies`, `ICreateHandler`, `IPointerDownHandler`, `IDragHandler`, `IPointerUpHandler` | `_entitySpriteTable`@`0x20`, `_inUseFootprints`@`0x40`, `_miniMapPool`@`0x78`, `_fogOfWarManager`@`0x80`, `_minimapShader`@`0xD0`, `_selectedUnitLayer`@`0xE0`, `_unselectedUnitLayer`@`0xF0` | rendu |
| `MinimapComputeLayer` | class | `_minimapTexture`@`0x10`, `_minimapShader`@`0x18`, `_unitFootprintBuffer`@`0x30`, `_unitCount`@`0x38`, `_unitMinimapGpuFootprints`@`0x40`, `_outputImage`@`0x48`, `_minimapInfo`@`0x50` | compute GPU |
| `GpuFootprint` | struct | `SquarePayload`@`0x0`, `Color`@`0x10` | payload compute |
| `MinimapFootprint` | class, `IDisposable` | `LocationOnMinimap`@`0x10` … `UIElement`@`0x50` | footprint CPU |
| `MinimapInfo` | struct | `RenderingResolution`@`0x0`, `GameToMinimapWidth`@`0x8`, `GameToMinimapHeight`@`0xC` | mapping |
| `MinimapElementComponent` | `MonoBehaviour` | `Transform`@`0x20`, `Image`@`0x28`, `SpriteIndex`@`0x30`, `ZPriority`@`0x34`, `UseOnHitAnimation`@`0x38`, `UseEnemyOnDeathColor`@`0x39` | icône UI |
| `MinimapElementPool` | `Pool<MinimapElementComponent>` | — | pool d'icônes |
| `MinimapInputHandler` | `MonoBehaviour` | — | input (LOT-13) |
| `ArmyMinimapColors` | class | `Color`@`0x10`, `InactiveColor`@`0x20` | couleurs d'armée |

---

## Flux

```text
MinimapManager.Initialize 0x183B4CB80
  -> SetupMap(Map) 0x183B4F970, StartRendering 0x183B4E9C0
  -> RegisterNewUnits 0x183B52080 -> GenerateUnitFootprint 0x183B52C00
ProcessUpdate.MoveNext 0x183B4EFC0
  -> UpdateMinimapBlink 0x183B50E20
  -> DispatchComputeRendering 0x183B51BD0
  -> UpdateUIIconColor 0x183B51E90
  -> UpdateCameraFrustum 0x183B4DE80
MinimapComputeLayer.SetupMap 0x183B4BF20 / PushDrawItem 0x183B4C3A0 / Draw 0x183B4C480
```

## Réimplémentation

Voir [`../13_minimap.md`](../13_minimap.md) §7.

## Preuves

| Affirmation | Niveau | Preuve |
|---|---|---|
| champs/offsets | prouvé | `_fog_api.txt` |
| `Initialize` | prouvé | `0x183B4CB80` |
| boucle | prouvé | `0x183B4EFC0` |
| compute | prouvé | `0x183B4BF20` / `0x183B4C480` |

**État** : complet.

---

## Voir aussi

- [`../13_minimap.md`](../13_minimap.md)
- [`../fonctions/04_minimap.md`](../fonctions/04_minimap.md)