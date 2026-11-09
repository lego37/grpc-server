# 03 — Addressables et mémoire

**Rôle** : comprendre qui possède un asset chargé, comment le même prefab peut être demandé par plusieurs écrans, et quand le libérer. C'est le service qui évite les fuites et les `MissingReferenceException` après un retour au menu.

**Ce que cette fiche n'est pas** : l'inventaire du catalogue (voir [`../07_donnees_et_localisation.md`](../07_donnees_et_localisation.md)) ni le pooling d'instances (voir [06](06_uipoolmanager_et_pools.md)).

---

## 1. Le modèle mental

Addressables gère des **handles**, pas des assets. Un handle est un compteur de références :

```text
LoadAssetAsync(address)  ──►  handle #1  (refcount 1)
LoadAssetAsync(address)  ──►  handle #2  (refcount 2)
Release(handle #1)       ──►  refcount 1  (asset encore vivant)
Release(handle #2)       ──►  refcount 0  (asset déchargé)
```

Le retail ajoute **deux niveaux** au-dessus :

1. un **bucket** (`uint`) : un groupe d'assets libérés ensemble ;
2. un **verrou manuel** par bucket : empêche la libération tant qu'un écran critique l'utilise.

```text
AssetMemoryManager
  _assetMemoryMap : Dictionary<uint, List<IBucket>>
  _bucketLocks    : Dictionary<uint, uint>
```

---

## 2. `AssetMemoryManager`

`SimpleMonoBehaviourSingleton<AssetMemoryManager>`, donc accessible par `AssetMemoryManager.Instance`.

### 2.1 Buckets

`RGameConsts.AssetMemoryBucket` (énumération interne, `RGame.Const`) :

| Valeur | Nom | Usage attendu |
|---:|---|---|
| `0` | `Global` | assets partagés par tout le jeu |
| `1` | `Game` | partie en cours |
| `2` | `PreGameMenu` | **menus, prefabs UI, tables de menu** |
| `3` | `MapMeta` | métadonnées de carte |
| `4` | `DebugUI` | UI de debug |
| `5` | `Announcer` | voix |
| `6` | `Persistent` | managers, scènes persistantes |
| `7` | `FTUE` | tutoriel |

**Preuve** : l'énumération est dans `RGame.Const/Uncapped/RGameConsts.cs`. L'affectation concrète des chargements est une **limite de méthode** : la constante de bucket est inlinée au site d'appel `AssetMemoryManager.LoadAsset(..., UInt32 bucket)`, aucun appel nommé du type `AssetMemoryBucket.PreGameMenu` ne subsiste dans le dump.

> Conséquence pratique : dans une reconstruction, utiliser les mêmes **noms** et la même **granularité**, pas forcément les mêmes numéros.

### 2.2 API

```csharp
public class AssetMemoryManager : SimpleMonoBehaviourSingleton<AssetMemoryManager>
{
    // chargement
    AsyncOperationHandle<T> LoadAsset<T>(AssetReference toLoad, uint bucket,
                                         Action<AsyncOperationHandle<T>> onComplete);
    AsyncOperationHandle<T> LoadAssetHelper<T>(Func<AssetReference, AsyncOperationHandle<T>> loadFunction,
                                               AssetReference toLoad, uint bucket,
                                               Action<AsyncOperationHandle<T>> onComplete);
    AsyncOperationHandle<SceneInstance> LoadSceneAsset(AssetReference toLoad, uint bucket,
                                                       LoadSceneMode mode, bool activateSceneOnLoad,
                                                       Action<AsyncOperationHandle<SceneInstance>> onComplete);

    // lecture
    AsyncOperationHandle<T> GetAssetHandle<T>(AssetReference toLoad, uint bucket);
    T GetLoadedAsset<T>(AssetReference loadedAssetReference, uint bucket);
    bool TryGetLoadedAsset<T>(AssetReference toLoad, uint bucket, out T loadedAsset);

    // libération
    void UnloadAsset(AssetReference unload, uint bucket);
    AsyncOperationHandle UnloadSceneAsset(AssetReference reference, uint bucket);
    void ReleaseBucket(uint bucket);

    // verrous
    void AddManualBucketLock(uint bucket);
    void RemoveManualBucketLock(uint bucket);
    void ForceClearAllManualLockingReferences(uint bucket);

    // attente
    bool IsDone(uint bucket);
    void CheckDone(uint bucket, Action onComplete);
    float WaitUntilDone(uint bucket);          // coroutine
}
```

### 2.3 `Bucket<T>`

Chaque bucket contient une liste de `IBucket` ; l'implémentation générique est :

```csharp
private class Bucket<T> : IBucket
{
    private Dictionary<string, AsyncOperationHandle<T>> _assetMap;
    private bool _cachedResult;

    public void Add(AssetReference ar, AsyncOperationHandle<T> handle);
    public void Remove(AssetReference ar);
    public AsyncOperationHandle RemoveScene(AssetReference ar);
    public bool TryGetValue(AssetReference ar, out AsyncOperationHandle<T> handle);
    bool IBucket.Done();      // tous les handles sont-ils terminés ?
    void IBucket.Release();   // libère tous les handles du bucket
}
```

La clé du dictionnaire est une **chaîne** (adresse ou `AssetReference.AssetGUID`), pas l'objet `AssetReference`. Deux `AssetReference` distincts pointant la même adresse sont donc dédupliqués.

### 2.4 Sémantique des verrous

| Situation | `IsDone(bucket)` | `ReleaseBucket(bucket)` |
|---|---|---|
| aucun verrou, handles en cours | `false` | libère les handles déjà chargés |
| verrou manuel > 0 | `false` | **ne libère pas** |
| verrou manuel = 0, handles terminés | `true` | libère tout |
| `ForceClearAllManualLockingReferences` | remet les verrous à 0 | libération possible |

`WaitUntilDone(bucket)` est une **coroutine** (`IEnumerator<float>` via MEC) qui attend `IsDone` puis appelle le callback. Elle retourne un `float` (temps d'attente), pas un `Task`.

---

## 3. `GameSceneSO` et le chargement de scène

```csharp
public class GameSceneSO : DescriptionBaseSO
{
    public enum GameSceneType { Map = 0, Menu = 1, Initialisation = 2, PersistentManagers = 3 }

    private GameSceneType _sceneType;   // +0x28
    public AssetReference SceneAddress; // +0x30
    public AssetReference MetaData;     // +0x38
    public AssetReferenceT<TimelineAsset> InGameUITimeline; // +0x40
}
```

`LoadSceneAsset` prend un `AssetReference` **brut** (pas `AssetReferenceT<SceneAsset>`), un `LoadSceneMode` et un booléen d'activation. Le `Bucket<T>` correspondant est `Bucket<SceneInstance>`.

Séquence du boot :

```text
_managersSceneSO.LoadAssetAsync<GameSceneSO>()
  → GameSceneSO.SceneAddress
  → AssetMemoryManager.LoadSceneAsset(
        sceneAddress, bucket, LoadSceneMode.Additive, activateSceneOnLoad: true, onComplete)
  → AsyncOperationHandle<SceneInstance>
```

**Piège** : `LoadSceneAsset` avec `activateSceneOnLoad: false` laisse la scène chargée mais inactive ; les `Awake`/`Start` ne tournent pas, et `UIMenuController` ne trouve aucun canvas. Toujours activer la scène managers.

---

## 4. Recette de reconstruction

### 4.1 Service de buckets

```csharp
public sealed class AssetBuckets : IDisposable
{
    sealed class Entry
    {
        public AsyncOperationHandle Handle;
        public int Refs;
    }

    readonly Dictionary<uint, Dictionary<string, Entry>> _buckets = new();
    readonly Dictionary<uint, int> _locks = new();

    public async Task<T> LoadAsync<T>(AssetReferenceT<T> reference, uint bucket) where T : Object
    {
        var map = GetMap(bucket);
        var key = reference.AssetGUID;

        if (map.TryGetValue(key, out var existing))
        {
            existing.Refs++;
            return await existing.Handle.Convert<T>().Task;
        }

        var handle = reference.LoadAssetAsync<T>();
        map[key] = new Entry { Handle = handle, Refs = 1 };
        return await handle.Task;
    }

    public void AddLock(uint bucket)
        => _locks[bucket] = _locks.GetValueOrDefault(bucket) + 1;

    public void RemoveLock(uint bucket)
    {
        if (!_locks.TryGetValue(bucket, out var n)) return;
        if (n <= 1) _locks.Remove(bucket); else _locks[bucket] = n - 1;
    }

    public void ReleaseBucket(uint bucket, bool force = false)
    {
        if (!force && _locks.ContainsKey(bucket)) return;
        if (!_buckets.TryGetValue(bucket, out var map)) return;

        foreach (var entry in map.Values)
            if (entry.Handle.IsValid()) Addressables.Release(entry.Handle);

        map.Clear();
        _buckets.Remove(bucket);
    }

    Dictionary<string, Entry> GetMap(uint bucket)
    {
        if (!_buckets.TryGetValue(bucket, out var map))
            _buckets[bucket] = map = new Dictionary<string, Entry>();
        return map;
    }

    public void Dispose()
    {
        foreach (var bucket in _buckets.Keys.ToArray()) ReleaseBucket(bucket, force: true);
        _locks.Clear();
    }
}
```

### 4.2 Scène additive

```csharp
public async Task<Scene> LoadAdditiveAsync(AssetReference sceneRef, uint bucket)
{
    var handle = sceneRef.LoadSceneAsync(LoadSceneMode.Additive, activateOnLoad: true);
    await handle.Task;
    var scene = handle.Result.Scene;
    _scenes[bucket] = (sceneRef, handle);
    return scene;
}

public async Task UnloadAsync(uint bucket)
{
    if (!_scenes.Remove(bucket, out var entry)) return;
    await entry.Handle.Result.UnloadScene().Task;
}
```

### 4.3 Règles d'usage

| Règle | Raison |
|---|---|
| un bucket par **famille** d'écrans | permet de tout libérer sans toucher au reste |
| verrou manuel pendant une transition | évite que le retour libère l'asset encore affiché |
| jamais `Release` un handle individuel hors du service | le compteur `Refs` devient faux |
| `ReleaseBucket` après la sortie, pas pendant | l'écran peut encore lire ses assets |
| `AssetGUID` comme clé, pas le nom | deux assets peuvent partager un basename |

---

## 5. Points de panne

| Symptôme | Cause probable | Correctif |
|---|---|---|
| `MissingReferenceException` après un retour | bucket libéré alors qu'un écran l'utilise | verrou manuel ou libération différée |
| asset chargé deux fois | clé de dictionnaire différente (adresse vs GUID) | normaliser la clé |
| `Release` ne libère rien | handle déjà released ou refs > 1 | vérifier le compteur |
| scène chargée mais invisible | `activateSceneOnLoad: false` | activer la scène |
| `WaitUntilDone` bloque indéfiniment | un handle n'a jamais terminé (erreur) | tester `handle.Status` |
| fuite au quit | `ReleaseBucket` jamais appelé | `Dispose` sur `Application.quitting` |
| `GetLoadedAsset` renvoie `null` | asset pas encore chargé, ou mauvais bucket | `TryGetLoadedAsset` avant |

---

## 6. Vérification

1. Charger deux fois le même prefab : le second `LoadAsync` doit réutiliser le handle (même `AssetGUID`).
2. Appeler `AddLock(2)`, puis `ReleaseBucket(2)` : le bucket doit rester chargé.
3. `RemoveLock(2)` puis `ReleaseBucket(2)` : le handle doit être invalidé.
4. Charger `RGameManagers` en additif et vérifier que `SceneManager.sceneCount` augmente de 1.
5. Au quit, aucun handle ne doit rester valide (`handle.IsValid() == false`).

---

## Liens

- Bootstrap : [01_bootstrap_et_ordre_de_chargement.md](01_bootstrap_et_ordre_de_chargement.md)
- Tables : [02_tables_de_donnees.md](02_tables_de_donnees.md)
- Catalogue et pools : [05_uiprefabtable_et_catalogue.md](05_uiprefabtable_et_catalogue.md), [06_uipoolmanager_et_pools.md](06_uipoolmanager_et_pools.md)
- Addressables (fiche générale) : [`../07_donnees_et_localisation.md`](../07_donnees_et_localisation.md)
