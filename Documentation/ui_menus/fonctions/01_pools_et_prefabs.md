# Pools et prefabs — `UIPoolManager`, `UIObjectPool`, `UIPrefabTable`

**Niveau** : **prouvé** (désassemblage annoté).
**Sources** : `GameAssembly.dll`, `names_index.tsv`, `DiffableCs`.
**Renvoi** : [`../services/05_uiprefabtable_et_catalogue.md`](../services/05_uiprefabtable_et_catalogue.md),
[`../services/06_uipoolmanager_et_pools.md`](../services/06_uipoolmanager_et_pools.md).

---

## 1. Rôle et frontière

`UIPoolManager` possède un **pool par `UIPrefabType`**. `UIObjectPool` gère
l'instanciation, la prise et le retour des `UIObject`. `UIPrefabTable` résout
l'`AssetReference` et charge le prefab.

`ShowUIObject` **n'instancie pas** : il demande un `UIObject` au pool.

---

## 2. Cartographie

| Type | Rôle | Champs clés |
|---|---|---|
| `UIPoolManager` | dictionnaire `UIPrefabType → UIObjectPool` | configs de pool |
| `UIObjectPool` (base) | instancie / prend / rend | prefab, parent |
| `UIObjectModalPool` | pool modal (1 instance visible) | — |
| `UIObjectCollectionPool` | pool collection (plusieurs) | — |
| `UIPoolConfig` | config par type | prefab, capacité |
| `UIObject` | instance + `model` (`+0x28`) | prefab key |
| `UIPrefabTable` | catalogue `UIPrefabType → AssetReference` | 131 entrées |
| `UILifecycleOwner` | cycle de vie d'un `UIObject` | voir `02` |

---

## 3. Flux d'une prise

```text
ShowUIObject.Show(pool)                         0x3D628C0
  si modal: pool.Take<T>(type)                  0x180291EB0
  sinon   : pool.Take<T>(key)                   0x1804EA3C0
  uiObject = ...
  model = uiObject.model
  pour chaque ISerializableModelReceiver: receiver.UpdateSerializableModel(model)

UIObjectPool.Take<T>(key)                       0x125DCC0
  pool = GetPool(key)                           0x3D5D130
  si type de prefab != T: throw "Prefab in pool <{0}> is not of type <{1}>"
  item = CreatePooledItem()                     0x3D5B730
  OnTakeFromPool(item)                          0x3D5BC10
```

---

## 4. Comportement des méthodes

### 4.1 `UIPoolManager.GetPool(Type)` — `0x3D5D030`

```text
GetPool(type):
  return GetPool(new IntKey<UIPrefabType>(type))     # 0x3D5D130
  # si aucune UIPoolConfig:
  throw Exception(Format("UIPoolConfig does not exist for type {0}.", type))
```

### 4.2 `UIPoolManager.Release(UIObject)` — `0x3D5CF90`

```text
Release(uiObject):
  pool = GetPool(uiObject.prefabKey)     # 0x3D5D130
  pool.Release(uiObject)
```

### 4.3 `UIObjectPool.Take<T>(key)` — `0x125DCC0`

```text
Take<T>(key):
  pool = GetPool(key)
  if pool.prefabType != typeof(T):
      throw Exception(Format("Prefab in pool <{0}> is not of type <{1}>", ...))
  item = CreatePooledItem()
  OnTakeFromPool(item)
  return item
```

Validations observées dans l'instanciation générique (`0x125E1E0`) :

```text
"Cannot apply override sorting order to popup <name> because it is not active in the scene"
"Cannot apply override sorting order to popup <name> because its canvas is not enabled"
"Cannot set events for popup <name> because it has no button references"
"Cannot set sprites for popup <name> because it has no image references"
```

Puis : `RectTransform.SetParent(parent, false)` et
`ExpandToParentSize(rect, true)`.

### 4.4 `UIObjectPool.CreatePooledItem()` — `0x3D5B730`

```text
CreatePooledItem():
  asset = prefab.Instantiate()
  LoopAllField(asset, typeof(...), ...)          # 0x3B009A0 : parcourt les champs
  owner = new UILifecycleOwner(menuDeps, gameDeps, uiObject, prefabType)   # 0x3C8DFC0
  if asset == null: throw Exception(Format("UIPrefab asset was not loaded {0}", ...))
  return item
```

### 4.5 `UIObjectPool.OnTakeFromPool(UIObject)` — `0x3D5BC10`

```text
OnTakeFromPool(item):
  parent = item.GetTransformByLabel(label, true)   # 0x180891420
  item.SetParent(parent, false)                     # 0x18509DC10
  item.transform.SetAsLastSibling()                 # 0x1850A12A0
  item.lifecycleOwner.Initialize()                  # 0x3C8E8A0
```

### 4.6 `UIObjectPool.OnReturnedToPool(UIObject)` — `0x3D5BB70`

```text
OnReturnedToPool(item):
  item.lifecycleOwner.Release()                     # 0x3C8E9B0
  if item.ContainerDeactivatesGameObject:
      item.gameObject.SetActive(false)              # 0x18508A5A0
```

### 4.7 `UIPrefabTable.LoadUIPrefabAssetAsync(AssetReferenceGameObject)` — `0x3E21A00`

```text
LoadUIPrefabAssetAsync(ref): return Addressables.LoadAssetAsync<GameObject>(ref)
```

Le catalogue (131 entrées) et la résolution `UIPrefabType → AssetReference`
sont dans [`../services/05`](../services/05_uiprefabtable_et_catalogue.md).

---

## 5. Dépendances

| Méthode | Dépend de |
|---|---|
| `GetPool` | `UIPoolConfig` par type |
| `Take<T>` | `GetPool`, `CreatePooledItem`, `OnTakeFromPool` |
| `CreatePooledItem` | `UIPrefabTable` (asset chargé), `UILifecycleOwner` |
| `Release` | `GetPool`, `OnReturnedToPool` |

---

## 6. Points d'entrée

- **Ajouter un écran** : une entrée `UIPrefabTable` + une `UIPoolConfig`.
- **Changer la capacité** : `UIPoolConfig`.
- **Instrumenter une prise** : `UIObjectPool.OnTakeFromPool` / `OnReturnedToPool`.

---

## 7. Contraintes

1. **Un pool par type** : `GetPool` lève si `UIPoolConfig` manque.
2. **Le type doit correspondre** : `Take<T>` vérifie `prefabType == typeof(T)`.
3. **`ContainerDeactivatesGameObject`** décide si le retour désactive l'objet.
4. **Unity** : `SetAsLastSibling` et `ExpandToParentSize` imposent l'ordre visuel
   et la taille.

---

## 8. Exemples techniques / réimplémentation

```csharp
public interface IUIObjectPool {
    T Take<T>(IntKey<UIPrefabType> key) where T : UIObject;
    void Release(UIObject obj);
    void CleanUp();
}

public T Take<T>(IntKey<UIPrefabType> key) where T : UIObject {
    var pool = GetPool(key);
    if (pool.PrefabType != typeof(T))
        throw new Exception($"Prefab in pool <{pool.Name}> is not of type <{typeof(T)}>");

    var item = pool.CreatePooledItem();
    item.transform.SetParent(parent, false);
    item.transform.SetAsLastSibling();
    item.Lifecycle.Initialize();
    return (T)item;
}

void OnReturnedToPool(UIObject item) {
    item.Lifecycle.Release();
    if (item.ContainerDeactivatesGameObject)
        item.gameObject.SetActive(false);
}
```

**Réimplémentation** : conserver `GetPool → CreatePooledItem → OnTakeFromPool`
et `Release → OnReturnedToPool` ; ne pas instancier dans `ShowUIObject`.

---

## 9. Preuves

| Affirmation | Preuve |
|---|---|
| `GetPool` lève si config absente | `il2cpp_disasm.py 0x3d5d030` (chaîne `UIPoolConfig does not exist...`) |
| Type vérifié | `0x125dcc0` (`Prefab in pool <{0}> is not of type <{1}>`) |
| Cycle de vie | `0x3d5bc10` (`Initialize`), `0x3d5bb70` (`Release`, `SetActive`) |
| Création | `0x3d5b730` (`UILifecycleOwner`, `UIPrefab asset was not loaded`) |

```powershell
cd 'E:\Battle Aces (Beta)\work\serveur\analysis'
python il2cpp_disasm.py 0x3d5d030 0x125dcc0 0x3d5b730 0x3d5bc10 0x3d5bb70
```