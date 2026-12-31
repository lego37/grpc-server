# 08 — Scène d'aperçu (Hangar), `RenderContextId` et `UnitPreviewRT`

**Rôle de la fiche** : décrire le flux complet de l'aperçu plein écran : qui
demande, comment la scène Hangar est chargée, comment l'unité est rendue dans la
RenderTexture, et **ce que signifie `RenderContextId`**. Le format FOV est
détaillé dans `../09_scene_hangar_et_preview_rt.md` §2.2.1.

Preuves : `0x183B70530`, `0x183B707D0`, `0x183B70A00`, `0x183B70C70`,
`0x183B70E20`, `0x183B71060`, `0x183B71200`, `0x183B714F0`, `0x183B71760`,
`0x183B73090`, `0x183B73E30`, `0x183B74710`, `0x183B747E0`, `0x183B6F670`,
`0x183D37E10`, `0x183D38070`.

---

## 1. Chaîne

```text
UnitPreviewVM.PreviewUnit(unitType)
  └─ MenuSceneManager.ShowPreview(this, params)
       ├─ id = context.GetInstanceID()
       ├─ TryGetPreviewInstanceIndex(id, out index)
       ├─ si absent  : _previewInstances.Add(new UnitPreviewInstance(id, params))
       │               _activePreviewInstance = <entrée>
       ├─ si présent : _previewInstances[index] = <entrée>
       │               si index == Count-1 : _activePreviewInstance = <entrée>
       └─ LoadPreviewContent()
            ├─ si _unitPreviewScene == null : LoadPreviewScene()
            │     └─ Addressables.LoadSceneAsync(HangarScene.SceneAddress, Additive)
            │           └─ OnLoadPreviewSceneComplete
            │                 ├─ GetRootComponentFromScene<UnitPreviewScene>()
            │                 ├─ InjectAndCreate(...)
            │                 └─ LoadUnitAndCosmetics()
            └─ sinon : LoadUnitAndCosmetics()
                  ├─ AssetMemoryExtension.LoadUnitAsset(...)
                  └─ CheckDone(bucket, TryShowContent)
                        └─ UnitPreviewScene.RenderUnit(activeParams, forceUpdate:false)
```

---

## 2. `MenuSceneManager+UnitPreviewInstance`

```csharp
public readonly struct UnitPreviewInstance
{
    public int RenderContextId { get; }             // +0x00
    public UnitPreviewParameters PreviewParams { get; } // +0x08
}
```

**Constructeur** (`0x183B71760`) : recopie `renderContextId` et les 24 octets de
`UnitPreviewParameters`. Taille totale : `0x28` (40 octets).

### 2.1 Sémantique de `RenderContextId` — **prouvée**

`RenderContextId` **est** l'`InstanceID` Unity de l'objet passé en `context` à
`ShowPreview` (le plus souvent le `UnitPreviewVM`, c'est-à-dire le composant qui
possède le `RawImage` d'aperçu).

- `ShowPreview` calcule `id = context.GetInstanceID()` (`0x18508FA50`) ;
- `TryGetPreviewInstanceIndex(id, out index)` parcourt `_previewInstances`
  (liste à `+0xA0`) et compare `instance.RenderContextId == id` ;
- si trouvé → met à jour **cette** entrée (pas de doublon) ;
- sinon → ajoute une entrée.

`RenderContextId` sert donc de **clé d'identité du demandeur** : deux écrans qui
demandent un aperçu en même temps ont deux entrées ; le dernier ajouté est
l'aperçu **actif**. Ce n'est ni un index de scène, ni un id de render pipeline.

```csharp
private int PreviewIndex(Object context)
{
    int id = context.GetInstanceID();
    for (int i = 0; i < _previewInstances.Count; i++)
        if (_previewInstances[i].RenderContextId == id) return i;
    return -1;
}
```

**Code propre** :

```csharp
public void ShowPreview(Object context, UnitPreviewParameters p)
{
    int id = context.GetInstanceID();
    int index = PreviewIndex(context);

    if (index < 0)
    {
        _previewInstances.Add(new UnitPreviewInstance(id, p));
        _activePreviewInstance = _previewInstances[^1];
    }
    else
    {
        _previewInstances[index] = new UnitPreviewInstance(id, p);
        if (index == _previewInstances.Count - 1)
            _activePreviewInstance = _previewInstances[index];
    }

    LoadPreviewContent();
}
```

---

## 3. `ShowPreview` / `HidePreview` / `HideAllPreviews`

### 3.1 `ShowPreview(Object, UnitPreviewParameters)` — VA `0x183B70530`

Voir §2.1. Le rendu n'est relancé que si l'entrée mise à jour est la **dernière**
(active), ou si une nouvelle entrée est ajoutée.

### 3.2 `HidePreview(Object)` — VA `0x183B707D0`

**Algorithme prouvé** :

```text
id = context.GetInstanceID()
si TryGetPreviewInstanceIndex(id, out index) :
    étaitActive = (index == _previewInstances.Count - 1)
    _previewInstances.RemoveAt(index)
    si étaitActive :
        si _previewInstances.Count > 0 :
            _activePreviewInstance = _previewInstances[^1]
            LoadPreviewContent()
        sinon :
            HideAllPreviews()
```

```csharp
public void HidePreview(Object context)
{
    int index = PreviewIndex(context);
    if (index < 0) return;

    bool wasActive = index == _previewInstances.Count - 1;
    _previewInstances.RemoveAt(index);

    if (!wasActive) return;

    if (_previewInstances.Count > 0)
    {
        _activePreviewInstance = _previewInstances[^1];
        LoadPreviewContent();
    }
    else HideAllPreviews();
}
```

### 3.3 `HideAllPreviews()` — VA `0x183B6F670`

**Prouvé** : le corps est partagé avec `HandleReset(ResetMode)` (même RVA,
même IL). Il vide `_previewInstances` et masque la scène d'aperçu.

```csharp
public void HideAllPreviews()
{
    _previewInstances.Clear();
    _unitPreviewScene?.HidePreview();
}
```

---

## 4. Chargement de la scène

### 4.1 `LoadPreviewContent()` — VA `0x183B70C70`

```csharp
private void LoadPreviewContent()
{
    if (_unitPreviewScene == null) LoadPreviewScene();
    else LoadUnitAndCosmetics();
}
```

### 4.2 `LoadPreviewScene()` — VA `0x183B71060`

```text
Addressables.LoadSceneAsync(
    _unitPreviewSceneAsset.SceneAddress,
    LoadSceneMode.Additive,
    activateOnLoad: true,
    priority: ...)
→ OnLoadPreviewSceneComplete(handle)
```

```csharp
private void LoadPreviewScene()
{
    Addressables.LoadSceneAsync(_unitPreviewSceneAsset.SceneAddress,
        LoadSceneMode.Additive, true)
        .Completed += OnLoadPreviewSceneComplete;
}
```

### 4.3 `OnLoadPreviewSceneComplete(...)` — VA `0x183B71200`

```text
scene = handle.Result.Scene
_unitPreviewScene = GetRootComponentFromScene<UnitPreviewScene>(scene)
_unitPreviewScene.InjectAndCreate(scene, menuDeps, gameDeps)
LoadUnitAndCosmetics()
```

```csharp
private void OnLoadPreviewSceneComplete(
    AsyncOperationHandle<SceneInstance> handle)
{
    if (handle.Status != AsyncOperationStatus.Succeeded)
    { Debug.LogError("Hangar load failed"); return; }

    var scene = handle.Result.Scene;
    _unitPreviewScene = FindRoot<UnitPreviewScene>(scene);
    _unitPreviewScene.InjectAndCreate(scene, _menuDeps, _gameDeps);
    LoadUnitAndCosmetics();
}
```

### 4.4 `LoadUnitAndCosmetics()` — VA `0x183B70E20`

```text
p = _activePreviewInstance.PreviewParams
AssetMemoryExtension.LoadUnitAsset(
    p.UnitType, staticData, bucket, p.UnitCosmeticEvents,
    p.ArmyColors, cache, onLoaded)
CheckDone(bucket, TryShowContent)
```

```csharp
private void LoadUnitAndCosmetics()
{
    const uint Bucket = 1; // Game (prouvé)
    var p = _activePreviewInstance.PreviewParams;
    AssetMemoryExtension.LoadUnitAsset(
        p.UnitType, _staticData, Bucket, p.UnitCosmeticEvents,
        p.ArmyColors, _cache, _ => { });
    AssetMemoryManager.CheckDone(Bucket, TryShowContent);
}
```

### 4.5 `TryShowContent()` — VA `0x183B714F0`

```text
p = _activePreviewInstance.PreviewParams
_unitPreviewScene.RenderUnit(p, forceUpdate: false)
```

```csharp
private void TryShowContent()
{
    if (_unitPreviewScene == null) return;
    _unitPreviewScene.RenderUnit(_activePreviewInstance.PreviewParams, false);
}
```

---

## 5. `UnitPreviewScene`

```csharp
public class UnitPreviewScene : LifecycleManagedScene,
    IInjectMenuDependencies, ICreateHandler, IInitializeHandler, IReleaseHandler
{
    [SerializeField] private Transform _unitRoot;               // +0x40
    [SerializeField] private Transform _cameraRotator;          // +0x48
    [SerializeField] private float _idleAutoRotateWaitTime;     // +0x50
    [SerializeField] private float _autoRotateDegreesPerSecond; // +0x54
    [SerializeField] private Render3DUnitConfig _unitRenderConfig; // +0x58
    [SerializeField] private Camera _camera;                    // +0x60
    [SerializeField] private AudioListenerController _listenerController; // +0x68
    [SerializeField] private IntKey<TransformLabel> _lookAtLabel; // +0x70
    [SerializeField] private float _3dUIFOVOffset;              // +0x74
    private Unit3DRenderer _unit3DRenderer;                     // +0x78
    private UnitPreviewParameters _unitPreviewParameters;       // +0x80
}
```

### 5.1 `RenderUnit(params, forceUpdate)` — VA `0x183B73090`

**Algorithme prouvé** :

```text
si !forceUpdate et params.Equals(_unitPreviewParameters, false) : return
_unitPreviewParameters = params
_unit3DRenderer.RenderUnit(params)
animations = unit.GetComponents<IEventOwnerAnimationComponent>()
SampleAnimation(unit, animations, temps)         // pose d'aperçu
CalculateViewParams(unit, _lookAtLabel, out fov, out lookAt)
positionner / tourner l'unité
_camera.fieldOfView = _3dUIFOVOffset + fov
                    + unitDef.InGamePreviewFOVOffset
                    + cosmeticDef.InGamePreviewFOVOffset
_camera.transform.LookAt(lookAt)
_unit3DRenderer.UpdateRenderUnitArmyColor(params)
```

```csharp
public void RenderUnit(UnitPreviewParameters p, bool forceUpdate = false)
{
    if (!forceUpdate && p.Equals(_unitPreviewParameters)) return;
    _unitPreviewParameters = p;

    _unit3DRenderer.RenderUnit(p);
    SamplePreviewPose(_unit3DRenderer.Unit);

    CalculateViewParams(_unit3DRenderer.Unit.gameObject, _lookAtLabel,
                        out float fov, out Vector3 lookAt);

    var def = _staticGameDataProvider.StaticGameData
        .GetElement<UnitType>(p.UnitType).UnitDefinition;

    _camera.fieldOfView = _3dUIFOVOffset + fov
        + def.InGamePreviewFOVOffset
        + CosmeticFovOffset(p.CosmeticSkin);
    _camera.transform.LookAt(lookAt);

    _unit3DRenderer.UpdateRenderUnitArmyColor(p);
}
```

### 5.2 `CalculateViewParams` — VA `0x183B73E30`

Voir la formule complète dans `../09_scene_hangar_et_preview_rt.md` §2.2.1 :

```text
radius   = |bounds.extents| (union des renderers)
distance = |camera.position - lookAt|
fov      = 2 * asin(radius / distance) * 57.29578   // 180/π
lookAt   = label.position  ou  bounds.center + viewGameObject.position
```

**Preuve** : constante `57.29578` lue dans `.rdata` (`0x1864E4B9C`), appel
`asin` (`0x1806A2E18`), `addss xmm0, xmm0`.

### 5.3 `RotateUnit(float)` — VA `0x183B74710`

```text
_cameraRotator.Rotate(Vector3.up, degrees)
```

```csharp
public void RotateUnit(float degrees)
    => _cameraRotator.Rotate(Vector3.up, degrees, Space.World);
```

### 5.4 `AutoRotate()` — VA `0x183B747E0`

Coroutine : après `_idleAutoRotateWaitTime` sans interaction, tourne
`_cameraRotator` de `_autoRotateDegreesPerSecond` par seconde.

```csharp
private IEnumerator AutoRotate()
{
    while (true)
    {
        yield return new WaitForSeconds(_idleAutoRotateWaitTime);
        while (Time.time - _idleStartTime > _idleAutoRotateWaitTime)
        {
            RotateUnit(_autoRotateDegreesPerSecond * Time.deltaTime);
            yield return null;
        }
    }
}
```

---

## 6. `UnitPreviewVM` (le demandeur)

```csharp
public class UnitPreviewVM : ViewModel<UnitPreviewModel>, IInjectMenuDependencies
{
    private IMenuSceneManager _menuSceneManager;            // +0x68
    private ClientGlobalConfigDefinition _clientGlobalConfig; // +0x70
    private IStaticGameDataProvider _staticGameDataProvider;  // +0x78
    private Cosmetics _cosmetics;                           // +0x80
    [SerializeField] private UnitVM _unitViewModel;         // +0x88
    [SerializeField] private AbilityVM _abilityVM;          // +0x90
    [SerializeField] private UIFunds _cost;                 // +0x98
    [SerializeField] private UIUnitDetailsToggleField[] _toggles; // +0xA0
    [SerializeField] private bool _useEquippedArmyColor;    // +0xA8
}
```

### 6.1 `PreviewUnit(IntKey<UnitType>)` — VA `0x183D37E10`

```text
unitDef = staticData.GetElement<UnitType>(unit).UnitDefinition
armyColors = _useEquippedArmyColor
    ? _cosmetics.GetEquippedArmyColors()
    : unitDef.FactoryArmyColors
params = new UnitPreviewParameters {
    UnitType = unit, ArmyColors = armyColors, CosmeticSkin = 0,
    UnitCosmeticEvents = null, ShouldPlayUnitVO = ...
}
_menuSceneManager.ShowPreview(this, params)   // <-- RenderContextId = this.GetInstanceID()
UpdateUnitInfo()
```

```csharp
public void PreviewUnit(IntKey<UnitType> unit)
{
    var def = _staticGameDataProvider.StaticGameData
        .GetElement<UnitType>(unit).UnitDefinition;

    var p = new UnitPreviewParameters
    {
        UnitType = unit,
        ArmyColors = _useEquippedArmyColor
            ? _cosmetics.GetEquippedArmyColors()
            : def.FactoryArmyColors,
        CosmeticSkin = default,
        UnitCosmeticEvents = null,
        ShouldPlayUnitVO = true
    };

    _menuSceneManager.ShowPreview(this, p);
    UpdateUnitInfo();
}
```

### 6.2 `UpdateUnitInfo()` — VA `0x183D38070`

Met à jour les champs 2D (nom, coût, ability, sprite de slot) :
`UpdateFunds(EntityConfig, ...)`, `Cosmetics.TryGetEquippedCosmetic`,
`UnitSlotClientConfig.GetSlotVisuals`, `AbilityModel`, `UpdateToggle`.

```csharp
private void UpdateUnitInfo()
{
    var entity = _staticGameDataProvider.GetEntityConfig(_currentUnit);
    _cost.UpdateFunds(entity, _staticGameDataProvider.StaticGameData, false);

    // sprite/nom du slot
    var visuals = _clientGlobalConfig.UnitSlotClientConfig
        .GetSlotVisuals(_currentUnit.DeckSlotFlags);
    SlotSprite = visuals.Sprite;
    SlotName = visuals.Name;

    // ability
    _abilityVM.Model = new AbilityModel(entity.GetActiveAbility().Key);
    foreach (var t in _toggles) t.UpdateToggle(entity);
}
```

---

## 7. `UnitPreviewRT` : assignation **sérialisée**, pas runtime

**Prouvé** :

1. la caméra de scène `Render Camera` a
   `m_TargetTexture: {fileID: 8400000, guid: 86f2a700d9e401f4eb97e43f5e04deb8}`
   (`RGameMenuScene.unity`) ;
2. chaque `RawImage` d'aperçu (`Unit3DPreview`, `Unit3DPreview_Locked`,
   `UnitPreviewImage`, `Cosmetic3DPreview`, …) référence **le même asset** dans
   son `m_Texture` (scan des prefabs : `BattlepassMainScreen`,
   `CollectionUnitInfoScreen`, `CosmeticItemPreview`, `FTUERewardsScreen`,
   `FTUE_UnitChoiceDialog`, `Menu_TwitchRewardDialog`,
   `PostGame_BattlepassRewardsScreen`, `PostGame_FTUEUnitRevealScreen`,
   `SelectCosmeticScreen`, …) ;
3. `MenuSceneManager` n'a **aucune** méthode `set_texture`/`set_targetTexture`
   dans `names_index.tsv`.

**Conclusion** : il n'y a **pas** d'assignation runtime. Unity charge la
RenderTexture comme dépendance de la scène et des prefabs ; la caméra écrit
dedans, les `RawImage` la lisent. C'est cohérent avec le fait qu'une seule RT
est partagée par plusieurs `RawImage` (un seul aperçu actif à la fois).

```csharp
// Rien à faire au runtime : l'asset est déjà référencé.
// Pour une reconstruction, on peut aussi l'assigner explicitement :
rawImage.texture = unitPreviewRT;
camera.targetTexture = unitPreviewRT;
```

**Piège** : `UnitPreviewRT` est **absente de l'export AssetRipper** ; elle est
dans `8779b549651992b1586b32e7d7927266.bundle` (UnityPy), GUID catalogue
`39e9649be8fcbcf47976ba46191872d4`, `path_id -8407193398643347221`,
1024×1024, format `52`, AA 4, sans mips, linéaire.

---

## 8. Réimplémentation autonome

```csharp
public sealed class PreviewService
{
    private readonly Dictionary<int, (UnitPreviewParameters p, Camera cam)> _byOwner = new();
    private UnitPreviewScene _scene;

    public async Task ShowAsync(Object owner, UnitPreviewParameters p)
    {
        if (_scene == null) _scene = await LoadHangarAsync();
        _byOwner[owner.GetInstanceID()] = (p, _scene.TextureRenderCamera);
        _scene.RenderUnit(p, forceUpdate: false);
    }

    public void Hide(Object owner)
    {
        _byOwner.Remove(owner.GetInstanceID());
        if (_byOwner.Count == 0) _scene?.HidePreview();
    }

    private async Task<UnitPreviewScene> LoadHangarAsync()
    {
        var handle = Addressables.LoadSceneAsync("RGameMenuScene",
            LoadSceneMode.Additive, true);
        await handle.Task;
        var scene = FindRoot<UnitPreviewScene>(handle.Result.Scene);
        scene.InjectAndCreate(handle.Result.Scene, null, null);
        return scene;
    }
}
```

---

## 9. Pièges

| Piège | Réalité |
|---|---|
| charger la scène à chaque aperçu | `_unitPreviewScene` est réutilisé |
| oublier `InjectAndCreate` | scène non initialisée |
| oublier `CheckDone` | rendu trop tôt |
| confondre GUID export/catalogue de la RT | `86f2a700…` vs `39e9649b…` |
| croire à une assignation runtime de la RT | elle est sérialisée |
| `RenderContextId` = index de scène | c'est `context.GetInstanceID()` |
| plusieurs aperçus simultanés | un seul actif (le dernier) |

## 10. Vérifications

```powershell
cd 'E:\Battle Aces (Beta)\work\serveur\analysis'
python -u il2cpp_disasm.py 0x183B70530 0x183B707D0 0x183B70A00 0x183B70C70
python -u il2cpp_disasm.py 0x183B70E20 0x183B71060 0x183B71200 0x183B714F0
python -u il2cpp_disasm.py 0x183B73090 0x183B73E30 0x183B74710
```

Voir aussi : [07](07_rendu_3d_ui.md), `../09_scene_hangar_et_preview_rt.md`,
`../../ui_menus/services/03_addressables_et_memoire.md`.