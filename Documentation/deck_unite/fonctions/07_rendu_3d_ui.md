# 07 — Rendu 3D dans l'UI

**Rôle de la fiche** : décrire `UIUnit3DRenderer`, `Unit3DRenderer` et
`Render3DUnitConfig` : comment une instance `Unit` est positionnée, éclairée,
colorée et rendue **dans le canvas** du deck.

Preuves : `0x183D3B650`, `0x183D3B950`, `0x183D3BCB0`, `0x183D3BD60`,
`0x183D3C000`, `0x183D3CB00`, `0x183D3CBB0`, `0x183D3D010`, `0x183D3DBA0`,
`0x183D3E090`, `0x183D3CD50`.

---

## 1. Vue d'ensemble

```text
EditDeckVM.Render3DUnits
  → UIUnit3DRenderer.UpdateUnit(params)
      → LoadUnitAndCosmetics()
          → AssetMemoryExtension.LoadUnitAsset(...)
          → CheckDone(bucket, ShowUnit)
              → Unit3DRenderer.RenderUnit(params)
                  → UnitPoolManager.UIPresentationTake
                  → Unit.Initialize / TriggerAnimationsForState
                  → appliquer Render3DUnitConfig
              → UpdateRenderUnitArmyColor(params)
              → Timing.RunCoroutineLate(ShowUnitAtEndOfFrame)
```

---

## 2. `UIUnit3DRenderer`

```csharp
public class UIUnit3DRenderer : UIObject,
    IInjectMenuDependencies, ICreateHandler
{
    [SerializeField] private Transform _unitRoot;             // +0x38
    private Unit3DRenderer _unit3DRenderer;                   // +0x40
    private UnitPreviewParameters _previewParams;             // +0x48
    private CoroutineHandle _showAtEndOfFrameHandle;          // +0x68
    private IStaticGameDataProvider _staticGameDataProvider;  // +0x70
    private UnitPoolManager _unitPool;                        // +0x78
    private SignalRouter _signalRouter;                       // +0x80
    private Camera _uiCamera;                                 // +0x88
    private Render3DUnitConfig _renderConfig;                 // +0x90
    private FeatureToggles _featureToggles;                   // +0x98
    private const uint Bucket = 1;                            // Game (prouvé)
}
```

### 2.1 `Inject(IMenuDependenciesProvider)` — VA `0x183D3B650`

| Champ | Source |
|---|---|
| `_staticGameDataProvider` | `deps.StaticGameDataProvider` |
| `_unitPool` | `deps.UnitPool` |
| `_signalRouter` | `deps.SignalRouter` |
| `_uiCamera` | `deps.UICamera` |
| `_renderConfig` | `deps.ClientGlobalConfig.UIRender3DUnitConfig` |
| `_featureToggles` | `deps.FeatureToggles` |

**Le `_renderConfig` n'est jamais sérialisé sur le composant** : il vient de
`ClientGlobalConfigDefinition.UIRender3DUnitConfig` (offset `+0x190`).

### 2.2 `Create()` — VA `0x183D3B950`

```csharp
_unit3DRenderer = new Unit3DRenderer(
    _unitRoot, _renderConfig, _unitPool, _staticGameDataProvider);
```

### 2.3 `UpdateUnit(UnitPreviewParameters)` — VA `0x183D3BCB0`

**Prouvé** : `if (params.Equals(_previewParams, false)) return;` puis
`_previewParams = params; LoadUnitAndCosmetics();`.

```csharp
public void UpdateUnit(UnitPreviewParameters p)
{
    if (p.Equals(_previewParams)) return;
    _previewParams = p;
    LoadUnitAndCosmetics();
}
```

### 2.4 `LoadUnitAndCosmetics()` — VA `0x183D3BD60`

```text
AssetMemoryExtension.LoadUnitAsset(
    _previewParams.UnitType, staticData, bucket,
    _previewParams.UnitCosmeticEvents, _previewParams.ArmyColors,
    cache, onLoaded)

CheckDone(bucket, ShowUnit)
si erreur/absent : HideUnit()
```

```csharp
private void LoadUnitAndCosmetics()
{
    var p = _previewParams;
    AssetMemoryExtension.LoadUnitAsset(
        p.UnitType, _staticGameDataProvider.StaticGameData, Bucket,
        p.UnitCosmeticEvents, p.ArmyColors, _cache,
        _ => ShowUnit());

    AssetMemoryManager.CheckDone(Bucket, ShowUnit);
}
```

### 2.5 `ShowUnit()` — VA `0x183D3C000`

**Algorithme prouvé** :

```text
_unit3DRenderer.RenderUnit(_previewParams)
definition = staticData.GetElement<UnitType>(unit).UnitDefinition
appliquer position / rotation / échelle :
    unit.localPosition    = definition.Render3DUIPosition
    unit.localEulerAngles = definition.Render3DUIEulerAnglesOffset
                           + renderConfig.Rotation3DUIEnabled (ou Disabled)
    unit.localScale       = Vector3.one * definition.Render3DUIScale
_unit3DRenderer.UpdateRenderUnitArmyColor(_previewParams)
if !Timing.IsRunning(_showAtEndOfFrameHandle) :
    _showAtEndOfFrameHandle = Timing.RunCoroutineLate(ShowUnitAtEndOfFrame())
```

```csharp
private void ShowUnit()
{
    _unit3DRenderer.RenderUnit(_previewParams);

    var def = _staticGameDataProvider.StaticGameData
        .GetElement<UnitType>(_previewParams.UnitType).UnitDefinition;

    var unit = _unit3DRenderer.Unit.transform;
    unit.localPosition = def.Render3DUIPosition;
    unit.localEulerAngles = def.Render3DUIEulerAnglesOffset
        + (_featureToggles.Is3DUIEnabled
            ? _renderConfig.Rotation3DUIEnabled
            : _renderConfig.Rotation3DUIDisabled);
    unit.localScale = Vector3.one * def.Render3DUIScale;

    _unit3DRenderer.UpdateRenderUnitArmyColor(_previewParams);

    if (!Timing.IsRunning(_showAtEndOfFrameHandle))
        _showAtEndOfFrameHandle = Timing.RunCoroutineLate(ShowUnitAtEndOfFrame());
}
```

### 2.6 `ShowUnitAtEndOfFrame()` — VA `0x183D3CB00`

**Rôle** : attendre la fin de frame avant d'activer la géométrie, pour que la
caméra UI la voie au bon moment.

```csharp
private IEnumerator<float> ShowUnitAtEndOfFrame()
{
    yield return Timing.WaitForOneFrame;
    _unitRoot.gameObject.SetActive(true);
}
```

### 2.7 `HideUnit()` — VA `0x183D3CBB0`

```text
Timing.KillCoroutines(_showAtEndOfFrameHandle)
_unit3DRenderer.CleanupUnit()
```

```csharp
private void HideUnit()
{
    Timing.KillCoroutines(_showAtEndOfFrameHandle);
    _unit3DRenderer.CleanupUnit();
}
```

---

## 3. `Unit3DRenderer`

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
}
```

### 3.1 `RenderUnit(UnitPreviewParameters)` — VA `0x183D3D010`

**Algorithme prouvé** :

```text
CleanupUnit()                                       // 0x183D3E090
Unit = _unitPool.UIPresentationTake(unitType, cosmeticEvents)
entity = _staticGameDataProvider.GetEntityConfig(unitType)
Unit.Initialize(entity)
Unit.TriggerAnimationsForState(EntityState.Idle)
si _renderConfig.PresentationLabel != 0 :
    TriggerTimelineSingleLabelEventWithContextData(cachedLabel, UnitPreviewContextData)
pour chaque Renderer :
    renderer.renderingLayerMask = _renderConfig.RenderingLayerMask
appliquer HologramMaterialSwaps (par TransformLabel)
masquer les GameObject dont le TransformLabel ∈ HideLabels
positionner sous _unitRoot
```

```csharp
public void RenderUnit(UnitPreviewParameters p)
{
    CleanupUnit();

    Unit = _unitPool.UIPresentationTake(p.UnitType, p.UnitCosmeticEvents);
    Unit.Initialize(_staticGameDataProvider.GetEntityConfig(p.UnitType));
    Unit.TriggerAnimationsForState(EntityState.Idle);

    if (_renderConfig.PresentationLabel.Id != 0)
        TriggerTimelineSingleLabelEventWithContextData(
            _renderConfig.PresentationLabel, UnitPreviewContextData.Get(p.ShouldPlayUnitVO));

    ApplyRenderConfig(Unit);
    Unit.transform.SetParent(_unitRoot, worldPositionStays: false);
}

private void ApplyRenderConfig(Unit unit)
{
    foreach (var r in unit.GetComponentsInChildren<Renderer>())
        r.renderingLayerMask = _renderConfig.RenderingLayerMask;

    foreach (var swap in _renderConfig.HologramMaterialSwaps)
    {
        var t = unit.FindByTransformLabel(swap.TransformLabel);
        if (t != null) t.GetComponent<Renderer>().sharedMaterial = swap.CustomMaterial;
    }

    foreach (var label in _renderConfig.HideLabels)
    {
        var t = unit.FindByTransformLabel(label);
        if (t != null) { t.gameObject.SetActive(false); _hiddenGameObjects.Add(t.gameObject); }
    }
}
```

### 3.2 `UpdateRenderUnitArmyColor(UnitPreviewParameters)` — VA `0x183D3DBA0`

**Algorithme prouvé** :

```text
MarkEventRequireRefresh()
pour chaque MaterialPropertyEffectComponent comp :
    ChangeRendererMaterial(comp.ActiveRendererMaterialState, comp.Material)  // 0x183BAF680
    CopyCustomShaderProperties(src, dst, excludeSet)                          // 0x183BAF000
SetCosmeticArmyColors(p.ArmyColors)                                           // 0x183BAFCA0
```

```csharp
public void UpdateRenderUnitArmyColor(UnitPreviewParameters p)
{
    Unit.MarkEventRequireRefresh();

    foreach (var comp in Unit.MaterialPropertyEffectComponent)
    {
        ChangeRendererMaterial(comp.ActiveRendererMaterialState, comp.Material);
        CopyCustomShaderProperties(comp.Source, comp.Destination,
            _renderConfig.ExcludeCopyMaterialPropertySet);
    }

    Unit.SetCosmeticArmyColors(p.ArmyColors);
}
```

### 3.3 `CleanupUnit()` — VA `0x183D3E090`

**Algorithme prouvé** :

```text
pour chaque MaterialPropertyEffectComponent :
    ResetShaderParams()                                    // 0x183BB08E0
    ChangeRendererMaterial(ActiveRendererMaterialState, original)
UnitPoolManager.Release(Unit)                              // 0x183BE9770
restaurer les couches précédentes (_previousLayers)
réactiver les GameObject masqués (_hiddenGameObjects)
vider les listes
```

```csharp
public void CleanupUnit()
{
    if (Unit == null) return;

    foreach (var comp in Unit.MaterialPropertyEffectComponent)
    {
        comp.ResetShaderParams();
        ChangeRendererMaterial(comp.ActiveRendererMaterialState, comp.OriginalMaterial);
    }

    _unitPool.Release(Unit);
    Unit = null;

    foreach (var prev in _previousLayers) prev.Restore();
    foreach (var go in _hiddenGameObjects) if (go != null) go.SetActive(true);
    _previousLayers.Clear();
    _hiddenGameObjects.Clear();
}
```

**Piège** : `CleanupUnit` **libère** l'unité dans le pool ; ne pas réutiliser
`Unit` après.

---

## 4. `Render3DUnitConfig`

```csharp
[CreateAssetMenu(fileName = "Render3DUnitConfig",
    menuName = "Scriptable Objects/3DUI/Render3DUnitConfig")]
public class Render3DUnitConfig : ScriptableObject
{
    public int Layer;                                    // +0x18
    public uint RenderingLayerMask;                      // +0x1C
    public IntKey<PresentationLabel> PresentationLabel;  // +0x20
    public IntKey<TransformLabel>[] HideLabels;          // +0x28
    public Vector3 Rotation3DUIEnabled;                  // +0x30
    public Vector3 Rotation3DUIDisabled;                 // +0x3C
    public CustomMaterialSwap[] HologramMaterialSwaps;   // +0x48
    public string[] _excludeCopyMaterialProperties;      // +0x50
}
```

### 4.1 `UIRender3DUnitConfig` (deck)

| Champ | Valeur |
|---|---|
| `Layer` | `5` |
| `RenderingLayerMask` | `16` |
| `PresentationLabel` | `15` |
| `HideLabels` | `[35]` |
| `Rotation3DUIEnabled` | `(25.7, 1, 1.6)` |
| `Rotation3DUIDisabled` | `(36.8, 30.6, 14.4)` |
| `HologramMaterialSwaps` | 3 swaps |
| `_excludeCopyMaterialProperties` | `_RenderQueueType`, `_SurfaceType`, `_ZTest…`, `_ZWrite`, `_BaseColor`, `_EmissiveFrenel`, `_AlphaCutoffEnable` |

### 4.2 `PreviewRender3DUnitConfig` (Hangar)

| Champ | Valeur |
|---|---|
| `Layer` | `10` |
| `RenderingLayerMask` | `16` |
| `PresentationLabel` | `15` |
| `HideLabels` | `[]` |
| `Rotation3DUIEnabled/Disabled` | `(0,0,0)` |
| `HologramMaterialSwaps` | `[]` |

> Le layer de la config **doit** être dans le `m_CullingMask` de la caméra :
> deck = layer 5 / mask `32` ; Hangar = layer 10 / mask `1024`.

---

## 5. Caméra et canvas

| Élément | Valeur |
|---|---|
| `UI Camera` (`RGameManagers`) | `m_CullingMask.m_Bits = 32` (layer 5), near `0.3`, far `1000`, FOV `46.5` |
| `3DUnit` | `RectTransform` layer 5, `localPosition.z = -100` |
| canvas | world-space, `z = 100`, `scale 0.073` |
| `_uiCamera` | injectée par `IMenuDependenciesProvider` |

```csharp
// Activer la caméra UI pour le layer 5
uiCamera.cullingMask |= 1 << 5;
uiCamera.clearFlags = CameraClearFlags.Depth;
uiCamera.depth = 10;
```

**Piège** : un `3DUnit` à `z = 0` est **derrière** le canvas (z = 100) ; il faut
`z = -100` pour compenser.

---

## 6. Réimplémentation autonome

```csharp
public sealed class UiUnit3DView : MonoBehaviour
{
    [SerializeField] private Transform _unitRoot;
    [SerializeField] private Render3DUnitConfig _config;

    private Unit3DRenderer _renderer;
    private UnitPreviewParameters _current;

    public void Init(UnitPoolManager pool, IStaticGameDataProvider data)
        => _renderer = new Unit3DRenderer(_unitRoot, _config, pool, data);

    public void Set(UnitPreviewParameters p)
    {
        if (p.Equals(_current)) return;
        _current = p;
        _renderer.RenderUnit(p);
    }

    public void Clear() => _renderer.CleanupUnit();
}
```

---

## 7. Pièges

| Piège | Réalité |
|---|---|
| `3DUnit` sur le layer UI standard | invisible (caméra UI = layer 5) |
| `z = 0` | derrière le canvas |
| sérialiser `_renderConfig` | vient de `ClientGlobalConfig` |
| utiliser `PreviewRender3DUnitConfig` dans le deck | layer 10 ≠ 5 |
| `RenderUnit` sans `LoadUnitAsset` | prefab absent |
| `RenderUnit` deux fois | `CleanupUnit` + release |
| oublier `ShowUnitAtEndOfFrame` | géométrie non enregistrée |
| oublier `CleanupUnit` | fuite de pool/matériaux |

## 8. Vérifications

```powershell
cd 'E:\Battle Aces (Beta)\work\serveur\analysis'
python -u il2cpp_disasm.py 0x183D3B650 0x183D3B950 0x183D3BCB0 0x183D3BD60
python -u il2cpp_disasm.py 0x183D3C000 0x183D3D010 0x183D3DBA0 0x183D3E090
```

Voir aussi : [06](06_pools_et_unite.md), [08](08_scene_preview.md),
`../08_apercu_3d_dans_ui.md`.