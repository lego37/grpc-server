# 09 — Scène Hangar et `UnitPreviewRT`

**Rôle** : documenter l'aperçu **plein écran** d'une unité, rendu dans une scène dédiée (le Hangar) puis affiché dans l'UI via une `RenderTexture`. C'est la partie « charger une scène et un objet 3D » de la demande.

---

## 1. Chaîne d'assets

```text
MenuSceneManager._unitPreviewSceneAsset
  └─ HangarScene.asset (GameSceneSO)
       DisplayName : Hangar
       Description : "Scene used to capture a render texture of a 3d unit to be displayed in UI"
       _sceneType  : 1 (Menu)
       SceneAddress.m_AssetGUID : d5b7d7b2f15831d42885da01b95beced
            │  (catalogue)
            ▼
       adresse "RGameMenuScene"
            │
            ▼
       Assets/RGame/Scenes/Maps/RGameMenuScene/RGameMenuScene.unity
         └─ "Hangar Scene" (layer 8)
              └─ UnitPreviewScene (script -190766049)
                   ├─ _unitRoot
                   ├─ _cameraRotator
                   ├─ _camera (Render Camera)
                   └─ _unitRenderConfig (PreviewRender3DUnitConfig)
```

### 1.1 `GameSceneSO`

```csharp
public class GameSceneSO : DescriptionBaseSO
{
    internal enum GameSceneType { Map = 0, Menu = 1, Initialisation = 2, PersistentManagers = 3 }

    private GameSceneType _sceneType;          // +0x28
    public AssetReference SceneAddress;        // +0x30
    public AssetReference MetaData;            // +0x38
    public AssetReferenceT<TimelineAsset> InGameUITimeline; // +0x40
}
```

`HangarScene.asset` est un `GameSceneSO` ; son `SceneAddress` est une **AssetReference** vers la scène.

### 1.2 `RGameMenuScene`

La scène contient au moins :

| Objet | Rôle |
|---|---|
| `Hangar Scene` (layer 8) | racine de l'aperçu, porte `UnitPreviewScene` |
| `Unit Root` (`_unitRoot`) | parent de l'unité |
| `Camera Rotator` | rotation de la caméra / auto-rotate |
| `Render Camera` | caméra qui rend dans `UnitPreviewRT` |
| lumières, probes | décor |

---

## 2. `UnitPreviewScene`

```csharp
public class UnitPreviewScene : LifecycleManagedScene,
    IInjectMenuDependencies, ICreateHandler, IInitializeHandler, IReleaseHandler
{
    [SerializeField] private Transform _unitRoot;              // +0x40
    [SerializeField] private Transform _cameraRotator;         // +0x48
    [SerializeField] private float _idleAutoRotateWaitTime;    // +0x50
    [SerializeField] private float _autoRotateDegreesPerSecond;// +0x54
    [SerializeField] private Render3DUnitConfig _unitRenderConfig; // +0x58
    [SerializeField] private Camera _camera;                   // +0x60
    [SerializeField] private AudioListenerController _listenerController; // +0x68
    [SerializeField] private IntKey<TransformLabel> _lookAtLabel; // +0x70
    [SerializeField] private float _3dUIFOVOffset;             // +0x74

    private Unit3DRenderer _unit3DRenderer;                    // +0x78
    private UnitPreviewParameters _unitPreviewParameters;      // +0x80

    public bool IsValid { get; }
    public uint RenderingMask { get; }
    public Camera TextureRenderCamera { get; }
    public Transform UnitRoot { get; }

    public void RenderUnit(UnitPreviewParameters previewParams, bool forceUpdate = false);
    public void RotateUnit(float rotateDegrees);
    public void CalculateViewParams(GameObject viewGameObject,
                                    IntKey<TransformLabel> lookAtLabel,
                                    out float fov, out Vector3 lookAt);
}
```

### 2.1 Valeurs du Hangar

| Champ | Valeur |
|---|---|
| `_unitRoot` | `Hangar Scene` transform, `localPosition (0, -40, 0)` |
| `_cameraRotator` | `Camera Rotator`, rotation `(-0, -0.9659, 0, -0.2588)` |
| `_idleAutoRotateWaitTime` | `10` s |
| `_autoRotateDegreesPerSecond` | `30` |
| `_unitRenderConfig` | `PreviewRender3DUnitConfig` (GUID `f4cf1a8b…`) |
| `_camera` | `Render Camera` |
| `_lookAtLabel` | `_id: 13` |
| `_3dUIFOVOffset` | `0.3` |

### 2.2 `RenderUnit`

```text
RenderUnit(params, forceUpdate)
  si !forceUpdate && params.Equals(_unitPreviewParameters) : return
  _unitPreviewParameters = params
  _unit3DRenderer.RenderUnit(params)
  récupérer les AnimationClip de l'unité (IEventOwnerAnimationComponent / Animancer)
  SampleAnimation(unit.gameObject, temps)       // pose d'aperçu
  CalculateViewParams(unit.gameObject, _lookAtLabel, out fov, out lookAt)
  appliquer la rotation / position / échelle (UnitDefinition + Render3DUnitConfig)
  camera.fieldOfView = _3dUIFOVOffset + fov + InGamePreviewFOVOffset(unite) + InGamePreviewFOVOffset(cosmétique)
  camera.transform.LookAt(lookAt)
  _unit3DRenderer.UpdateRenderUnitArmyColor(params)
```

### 2.2.1 `CalculateViewParams` (formule prouvée)

Désassemblage `0x183B73E30` :

```text
CalculateViewParams(viewGameObject, lookAtLabel, out fov, out lookAt) :

  // 1. bounding box sur tous les renderers, et masque de rendu
  bounds = Bounds()                       // accumulateur
  pour chaque MeshRenderer / SkinnedMeshRenderer dans viewGameObject :
      renderer.renderingLayerMask = _unitRenderConfig.RenderingLayerMask   // +0x1C
      bounds.Encapsulate(boundsLocaux(renderer))

  // 2. point visé
  label = viewGameObject.GetComponent<TransformLabelComponent>() dont l'id == lookAtLabel
  si label != null et label.transform != null :
      lookAt = label.transform.position
  sinon :
      lookAt = bounds.center + viewGameObject.transform.position

  // 3. champ de vision
  radius   = magnitude(bounds.extents)                 // demi-diagonale de l'AABB
  distance = magnitude(camera.position - lookAt)
  angle    = asin(radius / distance)                   // radians ; clampé par asin
  fov      = 2 * angle * 57.29578                      // 180/π → degrés
```

Constantes et faits prouvés :

| Élément | Valeur / preuve |
|---|---|
| constante radians→degrés | `0x1864E4B9C = 57.29578` (lu dans `.rdata` de `GameAssembly.dll`) |
| demi-angle | `asin(radius / distance)` (appel `0x1806A2E18`) |
| `radius` | magnitude des **extents** de l'AABB accumulée |
| `distance` | `\|camera.position − lookAt\|` |
| multiplicateur final | `×2` (`addss xmm0, xmm0`) puis stockage dans `*fov` |
| masque de rendu | `renderer.renderingLayerMask = _unitRenderConfig.RenderingLayerMask` (`÷` `set_renderingLayerMask`, `0x185040120`) |

**Composition des offsets** dans `RenderUnit` (`0x183B73090`) :

```text
camera.fieldOfView = _3dUIFOVOffset
                   + fov
                   + unitDefinition.InGamePreviewFOVOffset          // UnitDefinition, offset +0x80
                   + cosmeticDefinition.InGamePreviewFOVOffset      // CosmeticDefinition, offset +0x50
```

- `_3dUIFOVOffset` : champ de `UnitPreviewScene` (+0x74), valeur du Hangar `0,3` ;
- `unitDefinition` : `StaticTables.GetElement<UnitType>(params.UnitType).UnitDefinition` ;
- `cosmeticDefinition` : `StaticTables.GetElement<CosmeticItem>(params.CosmeticSkin)._definition` (offset +0x18), ignoré si `CosmeticSkin == 0`.

> **Ce n'est pas `PreviewFOVOffset` qui sert au Hangar** (celui-ci, `UnitDefinition` +0x5C, sert à la génération d'icônes). Le Hangar utilise `InGamePreviewFOVOffset` (+0x80) de l'unité et du cosmétique.

### 2.3 Auto-rotation

```text
si aucune interaction pendant _idleAutoRotateWaitTime :
    AutoRotate() tourne _cameraRotator à _autoRotateDegreesPerSecond
```

`RotateUnit(deg)` tourne l'unité (utilisé par `MenuSceneManager.RotatePreview`).

---

## 3. `Render Camera`

Valeurs relevées dans `RGameMenuScene.unity` :

| Propriété | Valeur |
|---|---|
| `m_ClearFlags` | `1` (Skybox) |
| `m_BackGroundColor` | `(0.192, 0.302, 0.475, 0)` |
| `near clip plane` | `30` |
| `far clip plane` | `80` |
| `field of view` | `57,285126` |
| `m_CullingMask.m_Bits` | `1024` → **layer 10** |
| `m_TargetTexture` | `{fileID: 8400000, guid: 86f2a700…}` → `UnitPreviewRT` |
| `m_HDR` | `0` |
| `m_AllowMSAA` | `0` |
| `m_AllowDynamicResolution` | `0` |

Le culling mask `1024` correspond à `PreviewRender3DUnitConfig.Layer = 10`. **Le layer de la config et le mask de la caméra doivent concorder.**

---

## 4. `UnitPreviewRT`

| Propriété | Valeur |
|---|---|
| Nom | `UnitPreviewRT` |
| Adresse catalogue | `Assets/RGame/Scenes/Maps/RGameMenuScene/UnitPreviewRT.renderTexture` |
| GUID catalogue | `39e9649be8fcbcf47976ba46191872d4` |
| GUID export (référencé par la caméra) | `86f2a700d9e401f4eb97e43f5e04deb8` |
| Bundle | `8779b549651992b1586b32e7d7927266.bundle` |
| `path_id` | `-8407193398643347221` |
| Taille | `1024 × 1024` |
| Format | `52` (HDR) |
| Anti-aliasing | `4` |
| Mips | non |
| sRGB | non (linéaire) |
| Dynamic scale | oui |

Affichage : les prefabs contiennent des `RawImage` nommés `Unit3DPreview`, `Unit3DPreview_Locked`, `Unit3DPreview_Glitch`, `Unit3DPreview_Bright`, `Cosmetic3DPreview`, `UnitPreviewImage`, `UnitPreviewImage_Locked` qui référencent cette RT (par son GUID d'export). On les trouve dans :

`BattlepassMainScreen`, `CollectionUnitInfoScreen`, `CosmeticItemPreview`, `FTUERewardsScreen`, `FTUE_UnitChoiceDialog`, `Menu_TwitchRewardDialog`, `PostGame_BattlepassRewardsScreen`, etc.

> **Assignation de la RT : sérialisée, pas runtime.** La caméra `Render Camera` a
> `m_TargetTexture` vers cet asset, et chaque `RawImage` d'aperçu a `m_Texture`
> vers le **même** asset (scan des prefabs). `MenuSceneManager` n'a **aucune**
> méthode `set_texture`/`set_targetTexture` dans `names_index.tsv`. Il n'y a donc
> rien à câbler en code : Unity charge la RT comme dépendance de la scène et des
> prefabs. Une seule RT est partagée par plusieurs `RawImage`, ce qui est
> cohérent avec l'usage « un seul panneau d'aperçu ouvert à la fois ».

---

## 5. `MenuSceneManager`

```csharp
public class MenuSceneManager : MonoBehaviour, IMenuSceneManager,
    IInjectGameDependencies, IInjectMenuDependencies,
    IInitializeHandler, IReleaseHandler
{
    [SerializeField] private GameSceneSO _unitPreviewSceneAsset; // +0x20
    [SerializeField] private GameSceneSO _cockpitSceneAsset;     // +0x28
    [SerializeField] private GameObject _menuSceneLighting;      // +0x30

    private AsyncOperationHandle<SceneInstance> _loadPreviewSceneHandle; // +0x50
    private UnitPreviewScene _unitPreviewScene;                  // +0x70
    private UnitPreviewInstance _activePreviewInstance;          // +0x78
    private List<UnitPreviewInstance> _previewInstances;         // +0xA0
    // deps : gameDeps, menuDeps, staticGameData, clientConfig,
    //        frontServer, featureToggles, simulation, mapManager
}
```

### 5.1 `ShowPreview`

```text
ShowPreview(context, params)
  id = context.GetInstanceID()
  si TryGetPreviewInstanceIndex(id, out index) :
      mettre à jour l'entrée
      si c'est la dernière : _activePreviewInstance = entrée ; LoadPreviewContent()
  sinon :
      _previewInstances.Add(new UnitPreviewInstance(id, params))
      _activePreviewInstance = entrée
      LoadPreviewContent()
```

### 5.2 `HidePreview` / `HideAllPreviews`

```text
HidePreview(context)
  si TryGetPreviewInstanceIndex(context.GetInstanceID(), out index) :
      retirer l'entrée
      si c'était l'active : choisir la dernière restante et LoadPreviewContent()
      sinon : rien
HideAllPreviews()
  _previewInstances.Clear()
```

### 5.2.1 `RenderContextId` — sémantique prouvée

`UnitPreviewInstance` est une `struct` de 40 octets : `RenderContextId` à
`+0x00`, `PreviewParams` à `+0x08`. **`RenderContextId` est l'`InstanceID` Unity
de l'objet passé en `context` à `ShowPreview`** (le plus souvent le
`UnitPreviewVM`, propriétaire du `RawImage`).

- `ShowPreview` calcule `id = context.GetInstanceID()` (`0x18508FA50`) ;
- `TryGetPreviewInstanceIndex(id, out index)` (`0x183B70A00`) compare
  `instance.RenderContextId == id` pour chaque entrée de `_previewInstances`
  (`+0xA0`, stride 40) ;
- si trouvé, l'entrée est **mise à jour** (pas de doublon) ;
- sinon, une entrée est **ajoutée** ; seule la **dernière** entrée est active ;
- `HidePreview` retire l'entrée et, si c'était l'active, promeut la dernière
  restante.

Ce n'est ni un index de scène, ni un id de render pipeline : c'est la **clé
d'identité du demandeur**. Détail du code : [`fonctions/08_scene_preview.md`](fonctions/08_scene_preview.md).

### 5.3 `LoadPreviewContent`

```text
LoadPreviewContent()
  si _unitPreviewScene == null :
      LoadPreviewScene()
  sinon :
      LoadUnitAndCosmetics()
```

### 5.4 `LoadPreviewScene`

```text
LoadPreviewScene()
  Addressables.LoadSceneAsync(
      _unitPreviewSceneAsset.SceneAddress,
      LoadSceneMode.Additive,
      activateOnLoad: true,
      priority)
  → OnLoadPreviewSceneComplete(handle)
```

### 5.5 `OnLoadPreviewSceneComplete`

```text
OnLoadPreviewSceneComplete(handle)
  scene = handle.Result.Scene
  _unitPreviewScene = GetRootComponentFromScene<UnitPreviewScene>(scene)
  _unitPreviewScene.InjectAndCreate(scene, menuDeps, gameDeps)
  LoadUnitAndCosmetics()
```

### 5.6 `LoadUnitAndCosmetics`

```text
LoadUnitAndCosmetics()
  params = _activePreviewInstance.PreviewParams
  AssetMemoryExtension.LoadUnitAsset(
      params.UnitType,
      staticGameData,
      bucket,
      params.UnitCosmeticEvents,
      params.ArmyColors,
      cache,
      onUnitFinishLoading)
  CheckDone(bucket, onDone)
  onDone → TryShowContent()
```

### 5.7 `TryShowContent`

```text
TryShowContent()
  params = _activePreviewInstance.PreviewParams
  _unitPreviewScene.RenderUnit(params, forceUpdate: false)
```

### 5.8 Autres

| Méthode | Rôle |
|---|---|
| `RotatePreview(deg)` | `_unitPreviewScene.RotateUnit(deg)` |
| `GetWorldUIRoot(canvas)` | cockpit `FindRootForCanvasType`, sinon repli |
| `IsCockpitLoaded` | `_cockpitScene != null` |
| `TryShowCockpitScene` / `ShowCockpitScene` / `HideCockpitScene` | cockpit (absent du build) |
| `EnableMenuSceneLighting(bool)` | lumières du menu |
| `HandleReset` / `Release` | nettoyage |

### 5.9 Cockpit — résolu (scène absente, repli livré)

**Constat** : `MenuSceneManager._cockpitSceneAsset` (`+0x28`) pointe
`CockpitScene.asset`, dont `SceneAddress.m_AssetGUID = b0e7222a4cba37e4db5597f48c5ec133`.
Ce GUID n'est **pas** dans le catalogue Addressables : le seul `.unity` du
catalogue est

```text
Assets/RGame/Scenes/Maps/RGameMenuScene/RGameMenuScene.unity
```

(`_catalog_guid_addr.tsv`). Le chargement de la scène cockpit échoue donc,
`_cockpitScene` reste `null`, `IsCockpitLoaded` (`0x3B6F910`) renvoie faux, et
`GetWorldUIRoot` (`0x3B6F9E0`) retombe sur `UIMenuCanvas`. **C'est le chemin
livré** : le menu fonctionne sans cockpit.

**Contrat du cockpit** (pour une reconstruction) :

```csharp
public class CockpitScene : LifecycleManagedScene,
    IController<UICameraTargetControlContext>, IInjectMenuDependencies,
    ICreateHandler, IInitializeHandler, IReleaseHandler
{
    [SerializeField] private Camera _camera;                          // +0x40
    [SerializeField] private Animator _cameraAnimator;               // +0x48
    [SerializeField] private AudioListenerController _audioListenerController; // +0x50
    [SerializeField] private CockpitUIConfiguration[] _uiConfigurations;       // +0x58

    public IUIRoot FindRootForCanvasType(CanvasType canvasType);
    public void SetCameraLeftPosition();
    public void SetCameraMainPosition();
    public void SetCameraMovePosition(int movePosition);
    public void SetCameraRightPosition();
}

public class CockpitUIConfiguration : IUIRoot
{
    private CanvasType <CanvasType>k__BackingField; // +0x10
    private Transform <Root>k__BackingField;        // +0x18
}
```

`CanvasType` (`Uncapped.UI`) : `Popup=0`, `Menu=1`, `Dialog=2`,
`Notification=3`, `WorldCenter=4`, `WorldLeft=5`, `WorldRight=6`.

**Recette de reconstruction** :

1. créer une scène `Cockpit.unity` avec une caméra, un `Animator` (états
   `Main`, `Left`, `Right`, `Move n`) et un `AudioListenerController` ;
2. ajouter un GameObject `CockpitScene` avec un `CockpitUIConfiguration` par
   racine `World*` : `WorldCenter` (4), `WorldLeft` (5), `WorldRight` (6) ;
3. renseigner `CockpitScene.SceneAddress.m_AssetGUID` avec le GUID de la scène ;
4. `MenuSceneManager.TryShowCockpitScene` la charge alors, et
   `GetWorldUIRoot(canvasType)` résout via `FindRootForCanvasType` au lieu du
   repli `UIMenuCanvas`.

> Ne pas **dépendre** du cockpit pour le deck : le build retail ne le livre pas.
> La présente recette sert à l'ajouter si on le souhaite.

---

## 6. `UnitPreviewVM`

C'est le ViewModel qui **demande** l'aperçu.

```csharp
public class UnitPreviewVM : ViewModel<UnitPreviewModel>, IInjectMenuDependencies
{
    private IUIObjectPool _uiObjectPool;              // +0x58
    private SignalRouter _signalRouter;               // +0x60
    private IMenuSceneManager _menuSceneManager;      // +0x68
    private ClientGlobalConfigDefinition _clientGlobalConfig; // +0x70
    private IStaticGameDataProvider _staticGameDataProvider;  // +0x78
    private Cosmetics _cosmetics;                     // +0x80

    [SerializeField] private UnitVM _unitViewModel;   // +0x88
    [SerializeField] private AbilityVM _abilityVM;    // +0x90
    [SerializeField] private UIFunds _cost;           // +0x98
    [SerializeField] private UIUnitDetailsToggleField[] _toggles; // +0xA0
    [SerializeField] private bool _useEquippedArmyColor; // +0xA8

    private EntityConfig _currentUnit;                // +0xB0
    private Sprite _slotSprite;                       // +0xB8
    private LocalizedString _slotName;                // +0xC0

    public void PreviewUnit(IntKey<UnitType> unit);
    public void UpdateUnitInfo();
}
```

### 6.1 `PreviewUnit`

```text
PreviewUnit(unitType)
  unitDef = StaticGameData.GetElement<UnitType>(unitType).UnitDefinition
  armyColors = _useEquippedArmyColor
      ? Cosmetics.GetEquippedArmyColors()
      : unitDef.FactoryArmyColors
  params = new UnitPreviewParameters {
      UnitType = unitType,
      ArmyColors = armyColors,
      CosmeticSkin = 0,
      UnitCosmeticEvents = null,
      ShouldPlayUnitVO = true? (selon contexte)
  }
  _menuSceneManager.ShowPreview(this, params)
  UpdateUnitInfo()
```

`UpdateUnitInfo` met à jour le nom, le sprite (`UnitPreviewTable`), le coût et l'ability.

### 6.2 `UnitPreviewTable`

```csharp
[CreateAssetMenu(fileName = "UnitPreviewTable", ...)]
public class UnitPreviewTable : IntTable<UnitPreviewElement, UnitPreviewTable> { }

public class UnitPreviewElement : IntegerElement<UnitPreviewElement, UnitPreviewTable>
{
    public Sprite Sprite;
    public string Name;
}
```

C'est le **sprite 2D de secours** (icône) quand l'aperçu 3D n'est pas disponible.

---

## 7. `UnitPreviewContextData`

```csharp
public class UnitPreviewContextData : IContextData
{
    public bool ShouldPlayUnitVO { get; }
    public static UnitPreviewContextData Get(bool shouldPlayUnitVO);
}
```

Passé aux labels de présentation (`TriggerTimelineSingleLabelEventWithContextData`) pour savoir si la voix de l'unité doit jouer.

---

## 8. Recette : scène d'aperçu + RT

### 8.1 Créer la scène

```text
PreviewScene.unity (additive)
├─ PreviewRoot (layer 10)
│   ├─ UnitRoot (position 0,-40,0)
│   ├─ CameraRotator
│   │   └─ RenderCamera (Camera, cullingMask = 1<<10,
│   │                     near 30, far 80, targetTexture = UnitPreviewRT)
│   └─ Lights / ReflectionProbe
└─ UnitPreviewScene (script)
```

### 8.2 Créer la RT

```csharp
var rt = new RenderTexture(1024, 1024, 24, RenderTextureFormat.ARGBHalf)
{
    antiAliasing = 4,
    useMipMap = false,
    autoGenerateMips = false,
    sRGB = false,
    useDynamicScale = true,
};
rt.Create();
camera.targetTexture = rt;
```

### 8.3 Charger la scène

```csharp
async Task<UnitPreviewScene> LoadAsync(AssetReference sceneRef)
{
    var handle = sceneRef.LoadSceneAsync(LoadSceneMode.Additive, activateOnLoad: true);
    await handle.Task;
    var scene = handle.Result.Scene;
    var root = FindRoot<UnitPreviewScene>(scene);
    root.InjectAndCreate(scene, menuDeps, gameDeps);
    return root;
}
```

### 8.4 Charger l'unité

```csharp
void Show(UnitPreviewParameters p)
{
    AssetMemoryExtension.LoadUnitAsset(
        p.UnitType, staticData, bucket, p.UnitCosmeticEvents,
        p.ArmyColors, cache, _ => scene.RenderUnit(p));
    AssetMemoryManager.CheckDone(bucket, () => scene.RenderUnit(p));
}
```

### 8.5 Afficher

```csharp
rawImage.texture = rt;
```

---

## 9. Pièges

| Piège | Réalité |
|---|---|
| charger la scène Hangar à chaque preview | `_unitPreviewScene` est réutilisé |
| oublier `InjectAndCreate` | `UnitPreviewScene` non initialisé |
| oublier `CheckDone` | course entre chargement et rendu |
| confondre GUID export/catalogue de la RT | `86f2a700…` (export) ≠ `39e9649b…` (catalogue) |
| mettre la caméra sur un autre layer | mask 1024 = layer 10 |
| oublier `_lookAtLabel` | `CalculateViewParams` échoue |
| utiliser `UseDynamicScale` sans support | RT 1024² dynamique |
| réutiliser la même RT pour plusieurs previews simultanées | une seule image correcte |
| compter sur le cockpit | scène absente du catalogue Addressables ; repli `UIMenuCanvas` (reconstruction §5.9) |

---

## 10. Voir aussi

- Rendu 3D dans le deck : [08_apercu_3d_dans_ui.md](08_apercu_3d_dans_ui.md)
- Chargement de l'unité : [10_chargement_unites_3d.md](10_chargement_unites_3d.md)
- Mémoire/Addressables : [`../ui_menus/services/03_addressables_et_memoire.md`](../ui_menus/services/03_addressables_et_memoire.md)
- Canvas : [`../ui_menus/services/12_canvas_et_rendu.md`](../ui_menus/services/12_canvas_et_rendu.md)
- RenderTexture : [14_ecrans](../ui_menus/14_ecrans_deck_shop_battlepass.md) §5.6