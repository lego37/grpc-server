# 08 — Aperçu 3D dans l'UI du deck

**Rôle** : expliquer comment une unité 3D est affichée **directement dans le canvas du deck** (pas dans la scène Hangar). C'est le mécanisme des 8 `3DUnit` de `EditDeckScreen`.

**Ce que cette fiche n'est pas** : l'aperçu plein écran via le Hangar (voir [09](09_scene_hangar_et_preview_rt.md)) ni le chargement de l'asset (voir [10](10_chargement_unites_3d.md)).

---

## 1. Principe

Le deck n'utilise pas de `RenderTexture` pour ses 8 slots. Il place de vrais objets 3D **dans la hiérarchie UI** :

```text
UIMenuCanvas (World Space, z = 100, scale 0.073)
└─ EditDeckScreen
   └─ Slot n (RectTransform)
      └─ 3DUnit (RectTransform, layer 5, z = -100)
         └─ _unitRoot (Transform)
            └─ Unit (prefab 3D instancié par UnitPoolManager)
```

- `z = -100` compense le `z = 100` du canvas : l'unité se retrouve au plan `z = 0`, devant la `UI Camera`.
- Le layer `5` est rendu par la `UI Camera` de `RGameManagers` (`m_CullingMask.m_Bits = 32`).
- Le canvas étant en `ScreenSpaceCamera`/`WorldSpace`, l'unité est composée avec le reste de l'UI.

> **Ne pas** mettre les `3DUnit` sur le layer `UI` (5 par défaut dans Unity) : ici `5` est un layer **3D** dédié, rendu par la caméra UI. Vérifier les layers du projet avant de recopier.

---

## 2. Les 8 `3DUnit`

Valeurs relevées dans `EditDeckScreen.prefab` :

| # | `localPosition` | Layer | Parent |
|---:|---|---:|---|
| 1 | `(35, 0, -100)` | 5 | slot |
| 2 | `(35, 32, -100)` | 5 | slot |
| 3 | `(15, 0, -100)` | 5 | slot |
| 4 | `(15, 0, -100)` | 5 | slot |
| 5 | `(-5, 0, -100)` | 5 | slot |
| 6 | `(-5, 0, -100)` | 5 | slot |
| 7 | `(-25, 0, -100)` | 5 | slot |
| 8 | `(-25, 0, -100)` | 5 | slot |

Chaque `3DUnit` porte un `UIUnit3DRenderer` (script fileID `791151114`) avec un seul champ sérialisé : `_unitRoot`.

---

## 3. `UIUnit3DRenderer`

```csharp
public class UIUnit3DRenderer : UIObject,
    IInjectMenuDependencies, ICreateHandler
{
    [SerializeField] private Transform _unitRoot;        // +0x38
    private Unit3DRenderer _unit3DRenderer;              // +0x40
    private UnitPreviewParameters _previewParams;        // +0x48
    private CoroutineHandle _showAtEndOfFrameHandle;     // +0x68
    private IStaticGameDataProvider _staticGameDataProvider; // +0x70
    private UnitPoolManager _unitPool;                   // +0x78
    private SignalRouter _signalRouter;                  // +0x80
    private Camera _uiCamera;                            // +0x88
    private Render3DUnitConfig _renderConfig;            // +0x90
    private FeatureToggles _featureToggles;              // +0x98
}
```

### 3.1 Injection (`IInjectMenuDependencies.Inject`, `0x183D3B650`)

| Offset | Champ | Source |
|---:|---|---|
| `0x70` | `_staticGameDataProvider` | `deps.StaticGameDataProvider` |
| `0x78` | `_unitPool` | `deps.UnitPool` (`UnitPoolManager`) |
| `0x80` | `_signalRouter` | `deps.SignalRouter` |
| `0x88` | `_uiCamera` | `deps.UICamera` |
| `0x90` | `_renderConfig` | `deps.ClientGlobalConfig.UIRender3DUnitConfig` |
| `0x98` | `_featureToggles` | `deps.FeatureToggles` |

**Le `_renderConfig` n'est pas sérialisé sur le composant** : il vient toujours de `ClientGlobalConfigDefinition.UIRender3DUnitConfig` (offset `+0x190`). C'est un piège classique.

### 3.2 Création (`ICreateHandler.Create`, `0x183D3B950`)

```csharp
_unit3DRenderer = new Unit3DRenderer(_unitRoot, _renderConfig,
                                     _unitPool, _staticGameDataProvider);
```

### 3.3 Méthodes

| Méthode | Rôle |
|---|---|
| `UpdateUnit(UnitPreviewParameters)` | si les paramètres changent → `LoadUnitAndCosmetics()` |
| `LoadUnitAndCosmetics()` | charge l'asset puis `ShowUnit()` / `HideUnit()` |
| `ShowUnit()` | `Unit3DRenderer.RenderUnit`, rotation, couleur, `ShowUnitAtEndOfFrame` |
| `ShowUnitAtEndOfFrame()` | attend la fin de frame |
| `HideUnit()` | cache l'unité |
| `On3dUIChanged(...)` | réagit au toggle 3D |
| `OnResetSystemsAndManagersSignal(...)` | recharge |

---

## 4. `Unit3DRenderer`

```csharp
public class Unit3DRenderer
{
    private Transform _unitRoot;                 // +0x10
    private Render3DUnitConfig _renderConfig;    // +0x18
    private UnitPoolManager _unitPool;           // +0x20
    private IStaticGameDataProvider _staticGameDataProvider; // +0x28
    private List<PreviousLayer> _previousLayers; // +0x30
    private List<GameObject> _hiddenGameObjects; // +0x38
    public Unit Unit { get; private set; }       // +0x40

    public Unit3DRenderer(Transform unitRoot, Render3DUnitConfig renderConfig,
                          UnitPoolManager unitPool,
                          IStaticGameDataProvider staticGameDataProvider);

    public void RenderUnit(UnitPreviewParameters previewParams);
    public void UpdateRenderUnitArmyColor(UnitPreviewParameters previewParams);
    public void CleanupUnit();
}
```

`RenderUnit` (`0x183D3D010`) :

```text
CleanupUnit()
Unit = UnitPoolManager.UIPresentationTake(UnitType, UnitCosmeticEvents)
EntityConfig = StaticGameData.GetEntityConfig(UnitType)
Unit.Initialize(EntityConfig)
Unit.TriggerAnimationsForState(...)
si Render3DUnitConfig.PresentationLabel != 0 :
    TriggerTimelineSingleLabelEventWithContextData(CachedLabel, contextData)
appliquer le layer / rendering layer mask / hologram swaps / hide labels
positionner l'unité sous _unitRoot
```

`CleanupUnit` (`0x183D3E090`) : `ResetShaderParams`, restaure les matériaux, `UnitPoolManager.Release(unit)`.

`UpdateRenderUnitArmyColor` (`0x183D3DBA0`) :

```text
foreach MaterialPropertyEffectComponent :
    ChangeRendererMaterial(state, material)
    CopyCustomShaderProperties(src, dst, ExcludeCopyMaterialPropertySet)
SetCosmeticArmyColors(ArmyColors)
```

---

## 5. `Render3DUnitConfig`

```csharp
[CreateAssetMenu(fileName = "Render3DUnitConfig",
                 menuName = "Scriptable Objects/3DUI/Render3DUnitConfig")]
public class Render3DUnitConfig : ScriptableObject
{
    public int Layer;                       // +0x18
    public uint RenderingLayerMask;         // +0x1C
    public IntKey<PresentationLabel> PresentationLabel; // +0x20
    public IntKey<TransformLabel>[] HideLabels;         // +0x28
    public Vector3 Rotation3DUIEnabled;     // +0x30
    public Vector3 Rotation3DUIDisabled;    // +0x3C
    public CustomMaterialSwap[] HologramMaterialSwaps;  // +0x48
    public string[] _excludeCopyMaterialProperties;     // +0x50
}

public class CustomMaterialSwap
{
    public Material CustomMaterial;
    public IntKey<TransformLabel> TransformLabel;
}
```

### 5.1 `UIRender3DUnitConfig.asset` (deck)

| Champ | Valeur |
|---|---|
| `Layer` | `5` |
| `RenderingLayerMask` | `16` |
| `PresentationLabel` | `15` |
| `HideLabels` | `[35]` |
| `Rotation3DUIEnabled` | `(25.7, 1, 1.6)` |
| `Rotation3DUIDisabled` | `(36.8, 30.6, 14.4)` |
| `HologramMaterialSwaps` | 3 swaps : `Unit_Hologram_Mat.mat` (`39af84c3`) x2, `Unit_Glass_Hologram_Mat.mat` (`84234e9d`) x1 (bundle `22afcd27...`) |
| `_excludeCopyMaterialProperties` | `_RenderQueueType`, `_SurfaceType`, `_ZTest…`, `_ZWrite`, `_BaseColor`, `_EmissiveFrenel`, `_AlphaCutoffEnable` |

### 5.2 `PreviewRender3DUnitConfig.asset` (Hangar)

| Champ | Valeur |
|---|---|
| `Layer` | `10` |
| `RenderingLayerMask` | `16` |
| `PresentationLabel` | `15` |
| `HideLabels` | `[]` |
| `Rotation3DUIEnabled` / `Disabled` | `(0,0,0)` |
| `HologramMaterialSwaps` | `[]` |

---

## 6. `UnitPreviewParameters`

```csharp
public struct UnitPreviewParameters : IEquatable<UnitPreviewParameters>
{
    public IntKey<UnitType> UnitType;                 // +0x0
    public IntKey<CosmeticItem> ArmyColors;           // +0x4
    public IntKey<CosmeticItem> CosmeticSkin;         // +0x8
    public IntKey<EventCollection>[] UnitCosmeticEvents; // +0x10
    public bool ShouldPlayUnitVO;                     // +0x18
}
```

Dans le deck (`EditDeckVM.Render3DUnits`) :

| Champ | Valeur |
|---|---|
| `UnitType` | `SelectedDeck.Units[i]` |
| `ArmyColors` | couleur équipée (`Cosmetics.TryGetEquippedCosmetic`) |
| `CosmeticSkin` | `0` |
| `UnitCosmeticEvents` | `null` |
| `ShouldPlayUnitVO` | `false` |

C'est **différent** de l'aperçu Hangar, qui peut recevoir skin/events/VO.

---

## 7. Caméra et bascule 2D/3D

`EditDeckVM` active la caméra UI pour les unités 3D :

```text
InitializeCameraFor3DUnitsIn2DUI()
  ├─ _hdUICamera (HDCameraUI) → activer le rendu UI
  ├─ _cameraController (+0xB0) → composant caméra (+0x20) → activer
  └─ _menuSceneManager → activer la 3D UI (true)

UpdateCameraFor3DUnitsIn2DUI()
  ├─ lit FeatureToggles.Is3DUIEnabled
  ├─ active/désactive HDCameraUI et CameraController
  └─ si désactivé → ReleaseCameraFor3DUnitsIn2DUI()
```

`On3dUIChanged(ValueChangedArgs<bool>)` → `UpdateCameraFor3DUnitsIn2DUI()`.

La `UI Camera` de `RGameManagers` :

| Propriété | Valeur |
|---|---|
| `m_CullingMask.m_Bits` | `32` (layer 5) |
| `near clip` | `0.3` |
| `far clip` | `1000` |
| `field of view` | `46.5` |
| `m_TargetTexture` | `{fileID: 0}` |

C'est cette caméra qui voit les `3DUnit` (layer 5) et les compose avec l'UI.

---

## 8. Recette : reproduire un slot 3D

### 8.1 Hiérarchie

```text
Canvas (World Space, planeDistance 100)
└─ Slot (RectTransform)
   └─ 3DUnit (RectTransform, layer 5, localPosition z = -100)
      └─ UnitRoot (Transform)
```

### 8.2 Composant

```csharp
public sealed class UiUnit3DRenderer : MonoBehaviour
{
    [SerializeField] Transform _unitRoot;

    Unit3DRenderer _renderer;
    UnitPreviewParameters _params;

    public void Init(Render3DUnitConfig config, UnitPoolManager pool,
                     IStaticGameDataProvider data)
    {
        _renderer = new Unit3DRenderer(_unitRoot, config, pool, data);
    }

    public void SetUnit(UnitPreviewParameters p)
    {
        if (p.Equals(_params)) return;
        _params = p;
        _renderer.RenderUnit(p);
    }

    void LateUpdate()
    {
        // laisser la géométrie enregistrée avant le rendu de la caméra UI
    }
}
```

### 8.3 Caméra

```csharp
// La caméra UI doit voir le layer 5 :
uiCamera.cullingMask |= 1 << 5;
uiCamera.clearFlags = CameraClearFlags.Depth;   // ne pas écraser le monde
uiCamera.depth = 10;                            // après la caméra monde
```

### 8.4 `Render3DUnitConfig`

Créer un asset avec `Layer = 5`, `RenderingLayerMask = 16`, `PresentationLabel = 15`,
`HideLabels = [35]`, rotations `(25.7, 1, 1.6)` / `(36.8, 30.6, 14.4)`.

### 8.5 Placement

```csharp
var def = unitType.UnitDefinition;
unit.transform.localPosition = def.Render3DUIPosition;
unit.transform.localEulerAngles = def.Render3DUIEulerAnglesOffset;
unit.transform.localScale = Vector3.one * def.Render3DUIScale;
```

Exemple Gunbot : position `(-0.14, -0.61, 0)`, échelle `82`.

---

## 9. Pièges

| Piège | Réalité |
|---|---|
| mettre `3DUnit` sur le layer UI par défaut | il faut le layer 5 rendu par la caméra UI |
| oublier `z = -100` | l'unité est derrière le canvas (z = 100) |
| sérialiser `_renderConfig` | il vient de `ClientGlobalConfig.UIRender3DUnitConfig` |
| utiliser `PreviewRender3DUnitConfig` dans le deck | layer 10 ≠ layer 5 |
| rendre avant `AssetMemoryExtension.LoadUnitAsset` | prefab non chargé |
| appeler `RenderUnit` deux fois | `CleanupUnit` + release pool |
| oublier `ShowUnitAtEndOfFrame` | géométrie non enregistrée |
| mettre les unités sur la caméra principale | elles sont rendues par la caméra UI |
| oublier `UpdateCameraFor3DUnitsIn2DUI` | caméra UI désactivée |

---

## 10. Voir aussi

- Chargement de l'asset : [10_chargement_unites_3d.md](10_chargement_unites_3d.md)
- Hangar : [09_scene_hangar_et_preview_rt.md](09_scene_hangar_et_preview_rt.md)
- Écran de deck : [06_ui_edit_deck.md](06_ui_edit_deck.md)
- Canvas et caméra : [`../ui_menus/services/12_canvas_et_rendu.md`](../ui_menus/services/12_canvas_et_rendu.md)