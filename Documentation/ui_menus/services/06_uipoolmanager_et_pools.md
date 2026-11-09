# 06 — `UIPoolManager` et pools

**Rôle** : gérer la réutilisation des instances de prefabs UI. Le service prend un `IntKey<UIPrefabType>`, trouve le canvas ou le parent, puis rend une instance prête à être initialisée. C'est le seul point d'entrée normal pour créer un écran.

**Ce que cette fiche n'est pas** : le catalogue des 131 prefabs (voir [05](05_uiprefabtable_et_catalogue.md)) ni le cycle de vie d'une instance (voir [07](07_uilifecycleowner_et_viewmodels.md)).

---

## 1. Contrat

### 1.1 `IUIObjectPool`

```csharp
public interface IUIObjectPool
{
    IntKey<UIPrefabType> GetPrefabKeyForType<T>();
    void Release(UIObject uiObject);
    T Take<T>(CanvasType canvasLayer = 0);
    T Take<T>(Transform parent);
    UIObject TakeByKey(IntKey<UIPrefabType> key, CanvasType canvasLayer = 0);
    UIObject TakeByKey(IntKey<UIPrefabType> key, Transform parent = null);
}
```

Deux familles d'appel :

| Appel | Quand l'utiliser |
|---|---|
| `Take<T>()` | quand on connaît le **type** du ViewModel racine (`TakeByType = true`) |
| `TakeByKey(key, …)` | quand on connaît l'`id` du catalogue (cas des `ShowUIObject`) |

### 1.2 `UIPoolManager`

`ScriptableObject` qui implémente `IUIObjectPool`.

| Offset | Champ | Type |
|---:|---|---|
| `0x18` | `_uiPrefabTypeCache` | `Dictionary<Type, IntKey<UIPrefabType>>` |
| `0x20` | `_pools` | `Dictionary<IntKey<UIPrefabType>, UIObjectPool>` |
| `0x28` | `_gameDeps` | `IGameDependenciesProvider` |
| `0x30` | `_menuDeps` | `IMenuDependenciesProvider` |

Méthodes : `Init(gameDeps, menuDeps)`, `GetPool()`, `GetPool(Type)`, `GetPool(IntKey)`, `Take<T>` (canvas / parent), `TakeByKey` (canvas / parent), `Release(UIObject)`, `CleanUp()`, `CleanUpByKey(key)`, `GetPrefabKeyForType<T>()`.

### 1.3 Résolution du canvas

```text
TakeByKey(key, CanvasType layer)
  → _menuDeps.GetCanvasRoot(layer)      // IUIRoot
  → root.Root                           // Transform
  → TakeByKey(key, parent)

TakeByKey(key, Transform parent)
  → GetPool(key)
  → pool.Take(parent)
```

Pour `WorldCenter`/`WorldLeft`/`WorldRight`, `GetCanvasRoot` passe par `IMenuSceneManager.GetWorldUIRoot`. Sans cockpit, repli sur `CanvasType.Menu`. Détail : [12_canvas_et_rendu.md](12_canvas_et_rendu.md).

### 1.4 Messages d'erreur réels

Le désassemblage de `UIPoolManager.GetPool(Type)` (`0x183D5D030`) et
`GetPool(IntKey)` (`0x183D5D130`) donne deux chaînes distinctes :

```text
UIPoolConfig does not exist for type {0}.            // GetPool(Type), type absent du cache
UIPoolConfig does not exist for prefab type {0}.     // GetPool(IntKey), clé absente de _pools
```

`GetPool(Type)` fait un `TryGetValue` dans `_uiPrefabTypeCache` puis **tail-call**
vers `GetPool(IntKey)`. `GetPool(IntKey)` fait un `TryGetValue` dans `_pools` et
lève l'exception si la clé manque. **Aucun des deux ne crée le pool** : la
création est faite dans `Init`.

### 1.5 `Take<T>()` : la voie par type

Beaucoup d'écrans ne sont pas ouverts par un `id` sérialisé mais par le
**type de leur ViewModel** :

```csharp
_pool.Take<UIBattlepassPurchaseLevelsVM>(CanvasType.Popup);
```

Résolution :

```text
IUIObjectPool.Take<T>(CanvasType)
  → UIPoolManager.GetPool(Type)
  → _uiPrefabTypeCache[typeof(T)]        // Dictionary<Type, IntKey<UIPrefabType>>
  → TakeByKey(key, parent)
```

`_uiPrefabTypeCache` est construit par `UIPoolManager.Init` en indexant
`UIPrefabType.UIObjectType` (`_typeName`) des 131 entrées. Le message
`UIPoolConfig does not exist for type {0}.` est levé quand le type n'est pas
indexé.

Conditions :

1. `TakeByType = 1` sur l'entrée ;
2. le type doit être **unique** dans le catalogue.

Sur 131 entrées, **93 types** sont uniques et 13 sont partagés
(`UIMenuTutorialText` ×15, `QuestItemVM` ×6, `SelectCosmeticItemVM` ×5,
`ModalConfirmVM`/`CosmeticItemVM`/`UnitVM`/`CurrencyPreviewVM`/`LobbyMemberVM`
×3, etc.). Pour un type partagé, `Take<T>()` est ambigu : il faut un
`ShowUIObject` explicite.

**Conséquence** : un écran peut n'avoir **aucun** `_prefabKey` sérialisé et
être parfaitement utilisé. C'est le cas des dialogues `33`, `35`, `37` et `41`
(voir [`../15_dialogues_secondaires.md`](../15_dialogues_secondaires.md) § 8.5).
Inversement, être présent dans `UIPrefabTable` ne prouve pas qu'un écran est
ouvert.

---

## 2. Les pools

### 2.1 Inventaire

`UIObjectPool` est **abstrait**. Le dump n'en montre que **deux** implémentations concrètes :

| Classe | Rôle | Réglage |
|---|---|---|
| `UIObjectModalPool` | un seul objet actif | `PoolInfo.IsModal = true` |
| `UIObjectCollectionPool` | collection d'objets simultanés | `PoolInfo.IsModal = false` |

Le type de pool est choisi d'après `PoolInfo.IsModal`, **à l'initialisation** :
`UIPoolManager.Init` (`0x183D5C410`) parcourt `UIPrefabTable` (via
`StaticTables`) et construit un `UIObjectCollectionPool`
(`0x183D5C6F3`) ou un `UIObjectModalPool` (`0x183D5C71E`) par entrée.
`Init` journalise aussi deux erreurs de configuration :

```text
UIObject Pool config is trying to prewarm {0} prefabs than max pool size {1} for type <{2}> ...
Multiple prefabs specified for UIObject type <{0}>. Duplicate prefab type <{1}>
```

La première signale `PrewarmAmount > MaxSize` ; la seconde un type partagé par
plusieurs entrées (ce qui rend `Take<T>()` ambigu). Le branchement entre
les deux constructeurs est **prouvé** : `UIPrefabType.PoolInfo.IsModal`
(offset `0x2C`) sélectionne `UIObjectModalPool`, sinon
`UIObjectCollectionPool` (`UIPoolManager.Init`, `0x183D5C410`).

### 2.2 `UIObjectPool` (base)

| Offset | Champ | Type |
|---:|---|---|
| `0x10` | `_menuDeps` | `IMenuDependenciesProvider` |
| `0x18` | `_gameDeps` | `IGameDependenciesProvider` |
| `0x20` | `_assetReference` | `AssetReferenceGameObject` |
| `0x28` | `_prefab` | `UIObject` |
| `0x30` | `_prefabType` | `IntKey<UIPrefabType>` |
| `0x38` | `_initializeToParent` | `Transform` |
| `0x40` | `_hasJustCreatedPoolItem` | `bool` |

Hooks et méthodes : `CreatePooledItem()`, `OnTakeFromPool(UIObject)`, `OnReturnedToPool(UIObject)`, `OnDestroyPoolObject(UIObject)`, `Take(Transform)`, `Take()` (abstrait), `Release(UIObject)` (abstrait), `CleanUp()` (abstrait).

### 2.3 `UIObjectModalPool`

```csharp
public class UIObjectModalPool : UIObjectPool
{
    protected UIObject _modalObject;   // +0x48

    public override void CleanUp();           // vide la référence
    public override void Release(UIObject);   // détruit/désactive l'objet
    protected override UIObject Take();       // retourne _modalObject s'il existe
}
```

Conséquence documentée : **une deuxième modale remplace la première**. Il n'y a pas de pile de modales. Si un écran doit s'empiler, il faut le traiter hors du pool modal (ou gérer explicitement la libération avant d'ouvrir).

### 2.4 `UIObjectCollectionPool`

```csharp
public class UIObjectCollectionPool : UIObjectPool
{
    protected IObjectPool<UIObject> _pool;                              // +0x48
    private Dictionary<GameObject, UILifecycleOwner> _activeUILifecycleObjects; // +0x50

    protected override void OnTakeFromPool(UIObject obj);
    protected override void OnReturnedToPool(UIObject obj);
    public override void Release(UIObject obj);
    protected override UIObject Take();
}
```

Le dictionnaire `GameObject → UILifecycleOwner` permet de retrouver le propriétaire d'une instance active : c'est ce qui rend le `Release` sûr même si l'appelant n'a plus l'objet.

### 2.5 `UIObjectLocalPool`

Pool local, non centralisé : utile pour des sous-listes qui restent dans un écran.

```csharp
public class UIObjectLocalPool
{
    private RectTransform _uiObjectParentContainer;   // +0x10
    private IUIObjectPool _centralPool;               // +0x18
    private Dictionary<IntKey<UIPrefabType>, UIObject> _localPool; // +0x20

    public void Init(IUIObjectPool pool, RectTransform container);
    public void Release();
    public void ReleaseToLocalPool(IntKey<UIPrefabType> prefabKey);
    public UIObject TakeFromLocalPool(IntKey<UIPrefabType> prefabKey);
}
```

`ReleaseToLocalPool` ne rend pas au pool central : l'instance reste inactive dans le conteneur local pour être reprise plus vite. `Release()` vide le pool local.

---

## 3. Séquence d'une prise

```text
Init(gameDeps, menuDeps)                       // une fois, au démarrage
  ├─ UIPrefabTable ← StaticTables.GetTable<UIPrefabTable>()
  ├─ pour chaque entrée :
  │    ├─ new UIObjectCollectionPool  ou  new UIObjectModalPool  (selon IsModal)
  │    └─ _pools[key] = pool ; _uiPrefabTypeCache[type] = key
  └─ Debug.LogError si PrewarmAmount > MaxSize ou type dupliqué

TakeByKey(key, CanvasType)
  ├─ GetCanvasRoot(layer) → IUIRoot → Root (Transform)
  └─ TakeByKey(key, parent)
       ├─ GetPool(key)
       │    └─ _pools.TryGetValue(key)  ─ hit ─► pool existant
       │       (miss ⇒ exception « UIPoolConfig does not exist for prefab type »)
       └─ pool.Take(parent)
            ├─ _initializeToParent ??= parent
            ├─ instance disponible ?
            │    ├─ oui : OnTakeFromPool(obj)
            │    └─ non : CreatePooledItem()
            │             ├─ _assetReference.LoadAssetAsync<GameObject>()
            │             ├─ Instantiate(prefab, _initializeToParent)
            │             ├─ obj.Inject(UILifecycleOwner.Create(...))
            │             └─ _hasJustCreatedPoolItem = true
            └─ retourne UIObject
```

Le pool ne joue **pas** `Initialize()` : c'est `ShowUIObject.Show` (ou l'appelant) qui déclenche le cycle de vie. Voir [07](07_uilifecycleowner_et_viewmodels.md).

---

## 4. Recette de reconstruction

### 4.1 Interface et manager

```csharp
public interface IUiPool
{
    UiView Take(UiId id, CanvasType layer);
    UiView Take(UiId id, Transform parent);
    void Release(UiView view);
    void CleanUp(UiId id);
    void CleanUpAll();
}

public sealed class UiPoolManager
{
    readonly Dictionary<uint, IUiPoolBucket> _buckets = new();
    readonly UiCatalog _catalog;
    readonly ICanvasResolver _canvas;

    public UiView Take(UiId id, CanvasType layer)
        => Take(id, _canvas.GetRoot(layer));

    public UiView Take(UiId id, Transform parent)
    {
        if (!_catalog.TryGet(id, out var entry))
            throw new InvalidOperationException($"UIPoolConfig does not exist for {id}");

        if (!_buckets.TryGetValue((uint)id, out var bucket))
        {
            bucket = entry.IsModal
                ? new ModalBucket(entry)
                : new CollectionBucket(entry);
            _buckets[(uint)id] = bucket;
        }

        return bucket.Take(parent);
    }

    public void Release(UiView view)
    {
        if (view == null) return;
        if (_buckets.TryGetValue(view.PrefabId, out var bucket)) bucket.Release(view);
    }
}
```

### 4.2 Bucket modal

```csharp
sealed class ModalBucket : IUiPoolBucket
{
    UiView _modal;

    public UiView Take(Transform parent)
    {
        if (_modal != null && !_modal.IsActive) { _modal.SetActive(true); return _modal; }
        if (_modal != null) Release(_modal);          // remplacement
        _modal = Create(parent);
        return _modal;
    }

    public void Release(UiView view)
    {
        if (_modal != view) return;
        _modal.SetActive(false);
    }
}
```

### 4.3 Bucket collection

```csharp
sealed class CollectionBucket : IUiPoolBucket
{
    readonly ObjectPool<UiView> _pool;
    readonly Dictionary<GameObject, UiView> _active = new();

    public UiView Take(Transform parent)
    {
        var view = _pool.Get();
        view.transform.SetParent(parent, worldPositionStays: false);
        view.SetActive(true);
        _active[view.gameObject] = view;
        return view;
    }

    public void Release(UiView view)
    {
        if (!_active.Remove(view.gameObject)) return;
        view.SetActive(false);
        if (_pool.CountInactive < _entry.MaxSize) _pool.Release(view);
        else Object.Destroy(view.gameObject);
    }
}
```

### 4.4 Règles

| Règle | Raison |
|---|---|
| Ne jamais `Instantiate` un prefab UI hors du pool | sinon deux propriétaires |
| Ne pas dépasser `MaxSize` | au-delà, détruire au lieu d'empiler |
| `PrewarmAmount = 0` pour les écrans | évite de créer des instances inutiles |
| `Release` doit être idempotent | un écran peut être libéré deux fois lors d'une transition |
| Le `parent` initial est mémorisé, pas figé | un bucket peut changer de canvas entre deux prises |

---

## 5. Points de panne

| Symptôme | Cause | Correctif |
|---|---|---|
| `UIPoolConfig does not exist for type` | `Take<T>()` sans entrée de cache | utiliser `TakeByKey` ou remplir le cache |
| instance au mauvais endroit | `_initializeToParent` d'une prise précédente | passer le parent à chaque prise |
| modale qui disparaît | remplacée par une seconde modale | libérer avant d'ouvrir |
| objet toujours actif après `Release` | `OnReturnedToPool` incomplet | désactiver dans le hook |
| fuite d'instances | `Release` jamais appelé | instrumenter les prises actives |
| item de liste dupliqué dans la hiérarchie | `SetParent(worldPositionStays: true)` | forcer `false` |
| pool vide après nettoyage | `CleanUp` détruit les instances | re-créer à la prochaine prise |

---

## 6. Vérification

1. Prendre deux fois le **même** écran modal : la seconde prise doit remplacer la première, pas en créer deux.
2. Prendre `N` items non modaux : le pool doit réutiliser les instances rendues.
3. Appeler `Release` deux fois sur le même objet : pas d'exception, pas de double remise au pool.
4. Vérifier que `TakeByKey(id, WorldLeft)` retombe sur `UIMenuCanvas` sans cockpit.
5. Vérifier qu'aucune instance ne reste active après `CleanUpAll()`.

---

## Liens

- Catalogue : [05_uiprefabtable_et_catalogue.md](05_uiprefabtable_et_catalogue.md)
- Cycle de vie : [07_uilifecycleowner_et_viewmodels.md](07_uilifecycleowner_et_viewmodels.md)
- Navigation : [09_flow_graph_service.md](09_flow_graph_service.md)
- Canvas : [12_canvas_et_rendu.md](12_canvas_et_rendu.md)
- Runtime (fiche générale) : [`../05_runtime.md`](../05_runtime.md)
