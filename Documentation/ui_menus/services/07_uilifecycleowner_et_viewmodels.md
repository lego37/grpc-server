# 07 — `UILifecycleOwner`, `UIObject` et injection de modèles

**Rôle** : décrire le cycle de vie d'une instance UI : qui appelle `Create`, `Initialize`, `TransitionIn`, `TransitionOut`, `Release`, `Destroy`, et comment un modèle (`ISerializableModel`) arrive dans les ViewModels. C'est le contrat que doit respecter tout écran reconstruit.

**Ce que cette fiche n'est pas** : la description des ViewModels Bindy (voir [`../06_viewmodels_bindy.md`](../06_viewmodels_bindy.md)) ni les animations Doozy (voir [`../shaders/11_animations_et_transitions.md`](../shaders/11_animations_et_transitions.md)).

---

## 1. `UIObject`

```csharp
public class UIObject : MonoBehaviour, IInjectUILifecycleOwner, IDestroyHandler, IInitializeHandler, IReleaseHandler
{
    protected bool _isInitialized;                        // +0x20
    private UILifecycleOwner <Owner>k__BackingField;      // +0x28
    private RectTransform _rectTransform;                 // +0x30

    public bool IsInitialized { get; }
    public UILifecycleOwner Owner { get; private set; }
    public RectTransform RectTransform { get; }           // cache de GetComponent

    public void Inject(UILifecycleOwner owner);
    public void Initialize();
    public void Release();
    public void Destroy();
}
```

Observations :

- `UIObject` implémente `IInitializeHandler`, `IReleaseHandler` et `IDestroyHandler`, **pas** `ICreateHandler` : la racine n'a pas de `Create`.
- `RectTransform` est mis en cache (`+0x30`) : éviter de refaire `GetComponent` dans les boucles.
- `Owner` est le pont vers tout le reste (`Owner.PrefabType`, `Owner.Root`).
- `Initialize()` et `Release()` sont des implémentations d'interface : elles peuvent être appelées par le `UILifecycleOwner` qui a collecté le composant.

---

## 2. Les quatre handlers

Les interfaces de cycle de vie sont dans `RGame.Interfaces/Uncapped/Lifecycle/` :

```csharp
public interface ICreateHandler    { void Create(); }
public interface IInitializeHandler{ void Initialize(); }
public interface IReleaseHandler   { void Release(); }
public interface IDestroyHandler   { void Destroy(); }
```

Interfaces d'injection :

```csharp
public interface IInjectMenuDependencies { void Inject(IMenuDependenciesProvider deps); }
public interface IInjectGameDependencies { void Inject(IGameDependenciesProvider deps); }
// IInjectUILifecycleOwner : Inject(UILifecycleOwner owner)
```

Un prefab peut donc déclarer plusieurs composants qui répondent au même handler. Le `UILifecycleOwner` collecte tous les composants du prefab et les appelle dans l'ordre du tableau.

---

## 3. `UILifecycleOwner`

```csharp
public sealed class UILifecycleOwner
{
    public bool IsInitialized { get; private set; }   // +0x10
    public Action ReleaseEvent;                       // +0x18
    public UIObject Root { get; private set; }        // +0x20
    public IntKey<UIPrefabType> PrefabType { get; }   // +0x28

    private UIContainer _uiContainer;                 // +0x30
    private IUIObjectPool _pool;                      // +0x38
    private ISerializableModelReceiver[] _serializableModelReceivers; // +0x40
    private ICreateHandler[] _createHandlers;         // +0x48
    private IInitializeHandler[] _initializeHandlers; // +0x50
    private IReleaseHandler[] _resetHandlers;         // +0x58
    private IDestroyHandler[] _destroyHandlers;       // +0x60

    public bool ContainerDeactivatesGameObject { get; }
    public bool IsTransitioningIn { get; }

    public static UILifecycleOwner Create(IMenuDependenciesProvider menuDeps,
                                          IGameDependenciesProvider gameDeps,
                                          UIObject root);
    public static UILifecycleOwner Create(IMenuDependenciesProvider menuDeps,
                                          IGameDependenciesProvider gameDeps,
                                          UIObject root,
                                          IntKey<UIPrefabType> prefabType);

    public void Initialize();
    public void TransitionIn();
    public void TransitionOut(bool isInstant);
    public void Release();
    public void Destroy();
    public void UpdateSerializableModel(ISerializableModel model);
    public void OnHiddenCompleted();
}
```

**Prouvé par IL** :

- `Create` est une fabrique statique qui appelle le constructeur `UILifecycleOwner(menuDeps, gameDeps, root, prefabType)` ;
- `UpdateSerializableModel` appelle `ISerializableModelReceiver.UpdateModel(model)` ;
- `TransitionIn` et `TransitionOut` délèguent à `Doozy.Runtime.UIManager.Containers.UIContainer` ;
- le tableau de handlers est collecté **à la construction** : un composant ajouté après n'est pas vu.

### 3.1 `TransitionIn`

IL de `UILifecycleOwner.TransitionIn` :

```text
si _uiContainer est null → retour
_uiContainer.InstantHide(false)
_uiContainer.m_LastFrameVisibilityStateChanged = -1
_uiContainer.Show()
```

`InstantHide(false)` remet l'écran à l'état caché sans animation, puis `Show()` déclenche l'affichage. C'est `Show()` qui active le `GameObject` et laisse les `UIAnimator` de `OnEnable` jouer l'entrée. Détails : [`../shaders/11_animations_et_transitions.md`](../shaders/11_animations_et_transitions.md).

### 3.2 `TransitionOut(bool isInstant)`

IL :

```text
si isInstant :
    _uiContainer.InstantHide(false)
sinon :
    _uiContainer.Hide(true)
    _uiContainer.OnHiddenCallback.Event.AddListener(OnHiddenCompleted)
si ContainerDeactivatesGameObject → ne pas désactiver tout de suite
```

`OnHiddenCompleted()` est le callback de fin de sortie : c'est lui qui rend l'objet au pool ou notifie l'appelant (`ReleaseEvent`).

### 3.3 `ContainerDeactivatesGameObject`

`true` quand le `UIContainer` gère lui-même la désactivation du `GameObject`. **Piège** : si on désactive à la main en plus, `OnHiddenCompleted` peut ne jamais être appelé et l'objet reste bloqué dans le pool.

---

## 4. Injection de modèle

```csharp
public interface ISerializableModel { }
public interface ISerializableModelReceiver
{
    void UpdateModel(ISerializableModel model);
}
```

### 4.1 `ShowUIObject.Show`

```csharp
UIObject Show(IUIObjectPool pool)
{
    UIObject obj = _overrideCanvasLayer
        ? pool.TakeByKey(_prefabKey, _parent)
        : pool.TakeByKey(_prefabKey, _canvasLayer);

    if (_model != null)
        obj.Owner.UpdateSerializableModel(_model);

    return obj;
}
```

`ShowUIObject` champs : `_prefabKey` (`+0x10`), `_model` (`+0x18`), `_overrideCanvasLayer` (`+0x20`), `_canvasLayer` (`+0x24`), `_parent` (`+0x28`).

### 4.2 Version typée `ShowUIObject<T>`

`ShowUIObject<T>` restreint le modèle à un `ISerializableModel` d'un type donné. C'est la forme utilisée par `UIMenuController._showComplianceDialog` (`ShowUIObject<KoreanComplianceDialogVM>`) et par `UIPostGameController`.

### 4.3 Ordre à respecter

```text
1. pool.TakeByKey(key, canvas|parent)
      → instance créée/prise
      → UIObject.Inject(owner) + UILifecycleOwner.Create
2. obj.Owner.UpdateSerializableModel(model)
      → ISerializableModelReceiver.UpdateModel sur chaque receiver
3. obj.Initialize()
      → UILifecycleOwner.Initialize() :
           ICreateHandler.Create()
           IInitializeHandler.Initialize()
           TransitionIn()
```

`Initialize()` n'est **pas** appelé par le pool : il est déclenché par l'appelant ou par le `ShowUIObject`. Ne pas supposer qu'une instance prise est initialisée : tester `obj.IsInitialized`.

---

## 5. Recette de reconstruction

### 5.1 Vue racine

```csharp
public abstract class UiView : MonoBehaviour
{
    public UiId PrefabId { get; private set; }
    public bool IsInitialized { get; private set; }

    readonly List<ICreateHandler> _create = new();
    readonly List<IInitializeHandler> _init = new();
    readonly List<IReleaseHandler> _release = new();
    readonly List<IDestroyHandler> _destroy = new();
    readonly List<IModelReceiver> _models = new();

    public void Inject(UiId id, IUiDependencies deps)
    {
        PrefabId = id;
        foreach (var m in GetComponentsInChildren<IInjectDependencies>(true)) m.Inject(deps);
        Collect(GameObject);
    }

    void Collect(GameObject root)
    {
        foreach (var c in root.GetComponentsInChildren<Component>(true))
        {
            if (c is ICreateHandler a) _create.Add(a);
            if (c is IInitializeHandler b) _init.Add(b);
            if (c is IReleaseHandler d) _release.Add(d);
            if (c is IDestroyHandler e) _destroy.Add(e);
            if (c is IModelReceiver f) _models.Add(f);
        }
    }

    public void UpdateModel(ISerializableModel model)
    {
        foreach (var m in _models) m.UpdateModel(model);
    }

    public void Initialize()
    {
        foreach (var h in _create) h.Create();
        foreach (var h in _init) h.Initialize();
        IsInitialized = true;
        TransitionIn();
    }

    public void Release()
    {
        TransitionOut(isInstant: false);
    }

    protected virtual void TransitionIn() { }
    protected virtual void TransitionOut(bool isInstant) { }
}
```

### 5.2 Règles de publication

| Règle | Raison |
|---|---|
| collecter les handlers dans `Awake`/`Inject`, pas à l'usage | un composant ajouté plus tard ne serait pas vu |
| `UpdateModel` **avant** `Initialize` | les bindings de `Create`/`Initialize` peuvent lire le modèle |
| `TransitionOut` avant `Release` | laisser l'animation finir |
| `Release` idempotent | double libération possible |
| ne pas désactiver le `GameObject` si le conteneur le fait | `OnHiddenCompleted` perdu |

---

## 6. Points de panne

| Symptôme | Cause | Correctif |
|---|---|---|
| écran qui apparaît sans animation | `TransitionIn` court-circuité (`_uiContainer` null ou `InstantHide`) | vérifier le `UIContainer` |
| écran qui ne revient jamais dans le pool | `OnHiddenCompleted` jamais appelé | ne pas désactiver à la main |
| modèle ignoré | root sans `ISerializableModelReceiver` | ajouter un receiver |
| `Initialize` appelé deux fois | double appel par l'appelant | tester `IsInitialized` |
| `NullReferenceException` dans `UpdateModel` | receiver détruit par le pool | libérer avant de réutiliser |
| bindings vides à l'ouverture | `UpdateModel` après `Initialize` | inverser l'ordre |
| animation d'entrée jouée deux fois | `Show()` appelé sur un conteneur déjà visible | ne pas rappeler `TransitionIn` |

---

## 7. Vérification

1. Prendre une instance, appeler `UpdateModel` puis `Initialize` : les textes doivent être corrects dès la première frame visible.
2. Vérifier que `TransitionIn` appelle bien `InstantHide(false)` **puis** `Show()`.
3. Vérifier que `TransitionOut(false)` câble `OnHiddenCompleted` et que `TransitionOut(true)` ne le câble pas.
4. Ajouter un `IInitializeHandler` à l'exécution : il ne doit **pas** être appelé (comportement retail).
5. Vérifier `UIObject.RectTransform` non nul même sans `RectTransform` explicite (le composant en exige un).

---

## Liens

- Pools : [06_uipoolmanager_et_pools.md](06_uipoolmanager_et_pools.md)
- Navigation : [08_uimenucontroller_et_navigation.md](08_uimenucontroller_et_navigation.md), [09_flow_graph_service.md](09_flow_graph_service.md)
- ViewModels et Bindy : [`../06_viewmodels_bindy.md`](../06_viewmodels_bindy.md)
- Animations : [`../shaders/11_animations_et_transitions.md`](../shaders/11_animations_et_transitions.md)
- Runtime (fiche générale) : [`../05_runtime.md`](../05_runtime.md)
