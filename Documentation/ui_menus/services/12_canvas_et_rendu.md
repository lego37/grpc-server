# 12 — Canvas et rendu

**Rôle** : décrire la hiérarchie de canvas, la résolution `CanvasType → racine`, la caméra UI et l'ordre de tri. C'est ce qui détermine **où** un écran apparaît et **par-dessus quoi**.

**Ce que cette fiche n'est pas** : les shaders et la composition HDRP (voir [`../shaders/01_pipeline_et_compositing.md`](../shaders/01_pipeline_et_compositing.md)). Ici, on documente la structure des canvas, pas le pixel.

---

## 1. `CanvasType`

```csharp
public enum CanvasType
{
    Popup        = 0,
    Menu         = 1,
    Dialog       = 2,
    Notification = 3,
    WorldCenter  = 4,
    WorldLeft    = 5,
    WorldRight   = 6,
}
```

`CanvasType` est un **choix logique**, pas un `Canvas` Unity. La résolution passe par `IMenuDependenciesProvider.GetCanvasRoot(CanvasType)`.

---

## 2. Résolution `CanvasType → racine`

### 2.1 Contrôleurs `IUIRoot`

Six contrôleurs implémentent `IUIRoot`, chacun posé sur son canvas. `RGameSingleton` les référence tous.

| Champ de `RGameSingleton` | Offset | Type | Canvas |
|---|---:|---|---|
| `UIMenuController` | `0xC8` | `UIMenuController` | `UIMenuCanvas` |
| `UIDialogController` | `0xD0` | `UIDialogController` | `UIDialogCanvasLayer` |
| `UIGameController` | `0xD8` | `UIGameController` | `UIGameCanvas` |
| `UIPostGameController` | `0xE0` | `UIPostGameController` | `UIPostGameCanvas` |
| `UIPopupController` | `0xE8` | `UIPopupController` | `UIPopupCanvas` |
| `UINotificationController` | `0xF0` | `UINotificationController` | `UINotificationCanvas` |

### 2.2 Mapping

| `CanvasType` | Racine |
|---|---|
| `Popup = 0` | `UIPopupController.Root` |
| `Menu = 1` | `UIMenuController.Root` |
| `Dialog = 2` | `UIDialogController.Root` |
| `Notification = 3` | `UINotificationController.Root` |
| `WorldCenter = 4` | `MenuSceneManager.GetWorldUIRoot(4)` → repli `Menu` |
| `WorldLeft = 5` | `MenuSceneManager.GetWorldUIRoot(5)` → repli `Menu` |
| `WorldRight = 6` | `MenuSceneManager.GetWorldUIRoot(6)` → repli `Menu` |

Le corps IL de `RGameSingleton.GetCanvasRoot` est **illisible** (`Invalid instruction: 35`), mais le **désassemblage natif** tranche : la méthode fait un `switch` sur `CanvasType` (0..6) et retourne directement le champ contrôleur correspondant.

Preuve (`0x183DEA760`, table de saut à `0x183DEA890`) :

| `CanvasType` | Branche | Champ lu | Contrôleur |
|---:|---|---:|---|
| `0` `Popup` | `0x183DEA7AD` | `[this+0xE8]` | `UIPopupController` |
| `1` `Menu` | `0x183DEA7BF` | `[this+0xC8]` | `UIMenuController` |
| `2` `Dialog` | `0x183DEA7D1` | `[this+0xD0]` | `UIDialogController` |
| `3` `Notification` | `0x183DEA7E3` | `[this+0xF0]` | `UINotificationController` |
| `4` `WorldCenter` | `0x183DEA7F5` | `[this+0xF8]` | `IMenuSceneManager.GetWorldUIRoot(4)` |
| `5` `WorldLeft` | `0x183DEA80D` | `[this+0xF8]` | `IMenuSceneManager.GetWorldUIRoot(5)` |
| `6` `WorldRight` | `0x183DEA821` | `[this+0xF8]` | `IMenuSceneManager.GetWorldUIRoot(6)` |
| `> 6` | `0x183DEA84F` | — | `NotImplementedException` |

Les quatre premiers champs sont exactement ceux de `RGameSingleton` (`0xC8`…`0xF0`). `World*` passe par `IMenuSceneManager` (`0xF8`) ; le repli éventuel vers `Menu` est donc **dans `MenuSceneManager.GetWorldUIRoot`**, pas dans `GetCanvasRoot`.

L'ancienne note « mapping inféré » est donc levée.

### 2.3 Repli `World*`

```text
GetWorldUIRoot(canvas)
  ├─ si cockpit chargé : chercher dans CockpitScene._uiConfigurations
  └─ sinon : GetCanvasRoot(CanvasType.Menu) → UIMenuCanvas
```

Dans ce build, `CockpitScene.asset` référence une scène absente (`b0e7222a4cba37e4db5597f48c5ec133`) : le cockpit n'est **jamais** chargé. `MainMenu` (canvas `4`) et `EditDeckScreen` (canvas `5`) atterrissent donc tous deux dans `UIMenuCanvas`.

**Conséquence pratique** : dans une reconstruction, prévoir le repli, et ne pas compter sur l'ordre « WorldLeft à gauche, WorldCenter au centre » : sans cockpit, il n'y a qu'un canvas.

---

## 3. Les dix canvas de `RGameManagers`

Valeurs lues dans `RGameManagers.unity` (export 2026). `m_SortingLayerID` est un `int32` signé ; la correspondance avec `TagManager` se fait en `uint32`.

| Canvas | `m_RenderMode` | Sorting layer | `m_SortingOrder` | Plane distance |
|---|---|---|---:|---:|
| `UIGameScreenInputCanvas` | `1` (ScreenSpaceCamera) | `Default` (`0`) | 0 | 100 |
| `UIOverlayCanvas` | `1` | `OverlayUI` | 1000 | 100 |
| `UIDebugCanvas` | `1` | `DebugUI` | 1000 | 50 |
| `UIPostGameCanvas` | `1` | `MenuUI` | 0 | 100 |
| `UIGameCanvas` | `1` | `GameUI` | 0 | 100 |
| `UIDialogCanvasLayer` | `1` | `DialogUI` | 25 | 100 |
| `UIMenuCanvas` | `2` (**World Space**) | `MenuUI` | 0 | 100 |
| `UIPopupCanvas` | `1` | `PopupUI` | 100 | 50 |
| `UINotificationCanvas` | `1` | `NotificationUI` | 25 | 100 |
| `UIVideoPlayerCanvas` | `0` (ScreenSpaceOverlay) | `OverlayUI` | 999 | 100 |

Tous : `m_Camera: UI Camera` (fileID `50`) et `m_AdditionalShaderChannelsFlag: 25`.

`25 = TexCoord1 (1) | Normal (8) | Tangent (16)` — requis par TMP et SSU. Détail : [`../shaders/08_tmp_sdf.md`](../shaders/08_tmp_sdf.md).

### 3.1 Scalers

Neuf canvas sur dix ont un `CanvasScaler` :

| Canvas | `m_UiScaleMode` | `m_ReferenceResolution` | `m_MatchWidthOrHeight` | `m_PresetInfoIsWorld` |
|---|---|---|---:|---:|
| tous sauf `UIMenuCanvas` | `1` (ScaleWithScreenSize) | `1920 × 1080` | `0,5` | `0` |
| `UIMenuCanvas` | `1` | `1920 × 1080` | `0,5` | **`1`** |

`UIMenuCanvas` est le seul world-space : ses `RectTransform` sont en unités monde, pas en pixels.

### 3.2 `UIMenuCanvas`

| Propriété | Valeur |
|---|---|
| `m_SizeDelta` | `2086,9565 × 1173,913` |
| `m_LocalScale` | `0,07319689` (×3) |
| `m_LocalPosition` | `(0, 0, 100)` |
| `m_AnchoredPosition` | `(-0,14639378, -0,5123776)` |
| `m_Pivot` | `(0,5, 0,5)` |
| parent | `MainCanvas` (`Transform` fileID `47`) |
| `m_SortingLayerID` | `-1836496699` → `MenuUI` (`2458470597`) |
| `m_PixelPerfect` | `1` |

La combinaison « world-space + scaler 1920×1080 + match 0,5 » explique que les prefabs soient dessinés en unités locales tout en restant lisibles à l'écran.

---

## 4. Ordre de tri

Les sorting layers sont définies dans `ProjectSettings/TagManager.asset`, dans cet ordre :

| Ordre | Nom | `uniqueID` |
|---:|---|---:|
| 1 | `Default` | `0` |
| 2 | `GameUI` | `3319199507` |
| 3 | `WorldUI` | `3305153131` |
| 4 | `MenuUI` | `2458470597` |
| 5 | `OverlayUI` | `1350700415` |
| 6 | `NotificationUI` | `1849449731` |
| 7 | `DialogUI` | `2702142665` |
| 8 | `PopupUI` | `4084182053` |
| 9 | `DebugUI` | `1418010545` |

`WorldUI` existe mais aucun canvas ne l'utilise dans `RGameManagers` : elle sert au cockpit, absent.

**Ordre de dessin effectif** (layer puis `sortingOrder`) :

```text
GameUI (UIGameCanvas, 0)
  MenuUI (UIPostGameCanvas 0, UIMenuCanvas 0)   ← plus haut dans la même layer
    OverlayUI (UIVideoPlayerCanvas 999, UIOverlayCanvas 1000)
      NotificationUI (UINotificationCanvas 25)
        DialogUI (UIDialogCanvasLayer 25)
          PopupUI (UIPopupCanvas 100)
            DebugUI (UIDebugCanvas 1000)
```

Une popup (`PopupUI`) est donc **au-dessus** d'un dialogue (`DialogUI`) qui est **au-dessus** d'une notification. L'UI de jeu (`GameUI`) est la plus basse.

---

## 5. Caméra UI

| Élément | Valeur |
|---|---|
| Nom | `UI Camera` (fileID `50`) |
| Caméra principale | `Main Camera` (fileID `51`) |
| Utilisation | tous les canvas sauf `UIVideoPlayerCanvas` (overlay) |

Composition HDRP : le pipeline retail empile la caméra UI au-dessus de la caméra monde. Les réglages (`EnableBloom: 0`, custom passes) sont dans [`../shaders/01_pipeline_et_compositing.md`](../shaders/01_pipeline_et_compositing.md).

Pour un canvas `ScreenSpaceCamera`, la distance à la caméra = `planeDistance` (100 pour la plupart, 50 pour popup/debug). Une valeur trop faible peut faire passer le canvas **devant** la géométrie monde.

---

## 6. Recette de reconstruction

### 6.1 Hiérarchie

```text
MainCanvas
 └─ UIMenuCanvas          Canvas(WorldSpace, MenuUI, order 0, plane 100)
    ├─ CanvasScaler(1920×1080, match 0.5, presetWorld)
    └─ GraphicRaycaster
 └─ UIPostGameCanvas      Canvas(ScreenSpaceCamera, MenuUI, order 0)
 └─ UIGameCanvas          Canvas(ScreenSpaceCamera, GameUI, order 0)
 └─ UIOverlayCanvas       Canvas(ScreenSpaceCamera, OverlayUI, order 1000)
 └─ UINotificationCanvas  Canvas(ScreenSpaceCamera, NotificationUI, order 25)
 └─ UIDialogCanvasLayer   Canvas(ScreenSpaceCamera, DialogUI, order 25)
 └─ UIPopupCanvas         Canvas(ScreenSpaceCamera, PopupUI, order 100, plane 50)
 └─ UIVideoPlayerCanvas   Canvas(ScreenSpaceOverlay, OverlayUI, order 999)
 └─ UIDebugCanvas         Canvas(ScreenSpaceCamera, DebugUI, order 1000, plane 50)
 └─ UIGameScreenInputCanvas Canvas(ScreenSpaceCamera, Default, order 0)
```

### 6.2 Configuration par code

```csharp
static Canvas MakeCanvas(string name, Transform parent, RenderMode mode,
                         string sortingLayer, int order, float planeDistance = 100)
{
    var go = new GameObject(name, typeof(RectTransform), typeof(Canvas),
                            typeof(CanvasScaler), typeof(GraphicRaycaster));
    go.transform.SetParent(parent, false);

    var canvas = go.GetComponent<Canvas>();
    canvas.renderMode = mode;
    if (mode != RenderMode.ScreenSpaceOverlay) canvas.worldCamera = UiCamera;
    canvas.sortingLayerName = sortingLayer;
    canvas.sortingOrder = order;
    canvas.planeDistance = planeDistance;
    canvas.additionalShaderChannels = AdditionalCanvasShaderChannels.TexCoord1
                                    | AdditionalCanvasShaderChannels.Normal
                                    | AdditionalCanvasShaderChannels.Tangent; // 25

    var scaler = go.GetComponent<CanvasScaler>();
    scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
    scaler.referenceResolution = new Vector2(1920, 1080);
    scaler.matchWidthOrHeight = 0.5f;
    return canvas;
}
```

### 6.3 Résolution

```csharp
public interface ICanvasResolver { Transform GetRoot(CanvasType type); }

public sealed class CanvasResolver : ICanvasResolver
{
    readonly Dictionary<CanvasType, Transform> _roots = new();

    public CanvasResolver(MenuControllers controllers, IMenuSceneManager scene)
    {
        _roots[CanvasType.Popup]        = controllers.Popup.Root;
        _roots[CanvasType.Menu]         = controllers.Menu.Root;
        _roots[CanvasType.Dialog]       = controllers.Dialog.Root;
        _roots[CanvasType.Notification] = controllers.Notification.Root;

        _roots[CanvasType.WorldCenter] = ResolveWorld(CanvasType.WorldCenter, scene);
        _roots[CanvasType.WorldLeft]   = ResolveWorld(CanvasType.WorldLeft,   scene);
        _roots[CanvasType.WorldRight]  = ResolveWorld(CanvasType.WorldRight,  scene);
    }

    Transform ResolveWorld(CanvasType type, IMenuSceneManager scene)
        => scene.IsCockpitLoaded ? scene.GetWorldUIRoot(type).Root : _roots[CanvasType.Menu];

    public Transform GetRoot(CanvasType type)
        => _roots.TryGetValue(type, out var t) ? t : _roots[CanvasType.Menu];
}
```

---

## 7. Points de panne

| Symptôme | Cause | Correctif |
|---|---|---|
| écran invisible | canvas `World*` sans cockpit ni repli | implémenter le repli `Menu` |
| texte avec facettes / couleurs fausses | canaux supplémentaires manquants | `additionalShaderChannels = 25` |
| sprite inactif | layer de tri inexistante | créer les 9 sorting layers dans `TagManager` |
| popup sous un dialogue | ordre de tri inversé | respecter l'ordre des layers |
| UI devant la géométrie monde | `planeDistance` trop petit | garder 100 (50 pour popup) |
| canvas world-space minuscule | `localScale` non appliqué | `0,07319689` |
| canvas world-space hors écran | `localPosition` non réglée | `(0, 0, 100)` |
| prefab déformé | scaler sans `m_PresetInfoIsWorld` | l'activer pour le world-space |

---

## 8. Vérification

1. Les 10 canvas existent, tous avec `additionalShaderChannels = 25`.
2. Chaque canvas (sauf overlay) référence `UI Camera`.
3. `GetCanvasRoot(WorldLeft)` retourne `UIMenuCanvas` quand le cockpit est absent.
4. L'ordre de tri suit l'ordre `TagManager`, pas l'ordre de création.
5. `UIMenuCanvas` a `renderMode = WorldSpace`, `localScale = 0,07319689`, `localPosition = (0,0,100)`.
6. `Popup` (order 100) est dessiné après `Dialog` (order 25).

---

## Liens

- Shaders et composition : [`../shaders/01_pipeline_et_compositing.md`](../shaders/01_pipeline_et_compositing.md)
- Canvas et catalogue des prefabs : [`../04_canvas_et_prefabs.md`](../04_canvas_et_prefabs.md)
- Pools (résolution du parent) : [06_uipoolmanager_et_pools.md](06_uipoolmanager_et_pools.md)
- Navigation : [08_uimenucontroller_et_navigation.md](08_uimenucontroller_et_navigation.md)
