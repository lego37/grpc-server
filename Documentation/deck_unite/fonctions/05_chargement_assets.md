# 05 — Chargement des assets d'unité

**Rôle de la fiche** : décrire chaque méthode d'`AssetMemoryExtension` (le seul
chargeur d'assets d'unité), son rôle, son algorithme et une réimplémentation
propre. C'est la couche Addressables qui précède l'instanciation par le pool
([06](06_pools_et_unite.md)).

Preuves : `0x183B1CB60`, `0x183B1D350`, `0x183B1D5E0`, `0x183B1D8B0`,
`0x183B1D940`, `0x183B1DC70`, `0x183B1E0F0`, `0x183B1E1D0`, `0x183B1E5E0`,
`0x183B1E8B0`, `0x183B1E950`, `0x183B1ECF0`, `0x183B1EEF0`, `0x183B1D280`.

---

## 1. Pipeline

```text
IntKey<UnitType>
  └─ StaticTables.GetElement<UnitType>().UnitDefinition
       └─ PrefabAsset (AssetReference)
            │
            ▼
AssetMemoryExtension.LoadUnitAsset(unitType, data, bucket, events, armyColors, cache, onDone)
  ├─ LoadUnitAsset_Internal  → charge le prefab + sous-meshes + matériaux + audio
  ├─ (récursion sur les unités référencées par les événements)
  └─ CheckDone(bucket, onDone)  → attend la fin de TOUS les chargements du bucket
            │
            ▼
UnitPoolManager.UIPresentationTake  (voir [06](06_pools_et_unite.md))
```

---

## 2. Buckets

Le chargement est regroupé par `uint bucket`. L'énumération prouvée :

```csharp
internal enum AssetMemoryBucket
{
    Global = 0, Game = 1, PreGameMenu = 2, MapMeta = 3,
    DebugUI = 4, Announcer = 5, Persistent = 6, FTUE = 7,
}
```

`CheckDone(bucket, cb)` appelle `cb` quand **tous** les assets du bucket sont
terminés (prefab + sous-meshes + matériaux + audio). C'est ce qui garantit que
`UIPresentationTake` ne travaille jamais sur un prefab partiellement chargé.

> **Valeur prouvée pour le deck et le Hangar : `Game = 1`.** Dans
> `UIUnit3DRenderer.LoadUnitAndCosmetics` (`0x183D3BF64`–`0x183D3BF79`) et
> `MenuSceneManager.LoadUnitAndCosmetics` (`0x183B70FD4`–`0x183B70FE9`), le
> bucket est calculé par `xor ecx, ecx` puis `lea r8d, [rcx + 1]` avant
> `LoadUnitAsset` : c'est **1**, pas `PreGameMenu (2)`.

> Le détail d'`AssetMemoryManager` (buckets, `IsDone`, priorités) est dans
> [`../../ui_menus/services/03_addressables_et_memoire.md`](../../ui_menus/services/03_addressables_et_memoire.md).

---

## 3. `LoadUnitAsset(...)` — VA `0x183B1CB60`

**Signature** :

```csharp
public static void LoadUnitAsset(
    IntKey<UnitType> unitType,
    StaticGameData staticGameData,
    uint bucket,
    IntKey<EventCollection>[] unitCosmeticEvents,
    IntKey<CosmeticItem> armyColors,
    UnitLoadedResultCache resultCache,
    Action<IntKey<UnitType>> onUnitFinishLoading);
```

**Rôle** : point d'entrée public. Vérifie la table, évite les doubles
chargements, lance `LoadUnitAsset_Internal`, puis attend le bucket.

**Algorithme prouvé** :

```text
unitElement = staticGameData.GetElement<UnitType>(unitType)   // 0x18121CCB0
si unitElement == null : return

si !resultCache.UnitFullyLoaded.Contains(unitType) :
    LoadUnitAsset_Internal(unitElement, bucket, events, armyColors, cache)

// dépendances : les EventCollection peuvent référencer d'autres unités ;
// elles sont chargées récursivement avec la même cache.
CheckDone(bucket, () => onUnitFinishLoading(unitType))         // 0x183B21360
```

**Code propre** :

```csharp
public static void LoadUnitAsset(
    IntKey<UnitType> unitType, StaticGameData data, uint bucket,
    IntKey<EventCollection>[] cosmeticEvents, IntKey<CosmeticItem> armyColors,
    UnitLoadedResultCache cache, Action<IntKey<UnitType>> onDone)
{
    var unit = data.GetElement<UnitType>(unitType);
    if (unit == null) return;

    if (!cache.UnitFullyLoaded.Contains(unitType))
        LoadUnitAsset_Internal(unit, bucket, cosmeticEvents, armyColors, cache);

    AssetMemoryManager.CheckDone(bucket, () => onDone?.Invoke(unitType));
}
```

**Piège** : `onDone` est appelé **une fois par appel**, même si l'asset est déjà
en cache. Pour un usage « une seule fois », utiliser `UnitLoadedResultCache`
comme barrière.

---

## 4. `LoadUnitAsset_Internal(...)` — VA `0x183B1D350`

**Rôle** : charger le prefab puis tous ses sous-assets, et marquer l'unité comme
complète.

**Algorithme prouvé** :

```text
prefabRef = unitElement.UnitDefinition.PrefabAsset
AssetMemoryManager.LoadAsset<GameObject>(prefabRef, bucket, onLoaded)   // callback

onLoaded(handle) :
    cache.UnitFullyLoaded.Add(unitType)
    LoadFallbackSubmesh(bucket, null, unitElement, armyColors, cache)
    LoadEventCollections(cosmeticEvents, armyColors, bucket, onSubmeshes)
    // les sous-meshes sont chargés dans le MÊME bucket
```

**Code propre** :

```csharp
private static void LoadUnitAsset_Internal(
    UnitType unit, uint bucket, IntKey<EventCollection>[] events,
    IntKey<CosmeticItem> armyColors, UnitLoadedResultCache cache)
{
    var prefab = unit.UnitDefinition.PrefabAsset;

    AssetMemoryManager.LoadAsset<GameObject>(prefab, bucket, _ =>
    {
        cache.UnitFullyLoaded.Add(unit.UnitType);
        LoadFallbackSubmesh(bucket, null, unit, armyColors, cache);
        LoadEventCollections(events, armyColors, bucket, _ => { });
    });
}
```

---

## 5. `LoadFallbackSubmesh(...)` — VA `0x183B1D5E0`

**Rôle** : charger le sous-mesh de secours déclaré dans l'`EventConfigAsset` de
l'unité (quand aucun `EventCollection` cosmétique n'est fourni).

```text
cfgRef = unitElement.UnitDefinition.EventConfig (ou équivalent)
AssetMemoryManager.LoadAsset<EventConfigAsset>(cfgRef, bucket, onLoaded)

onLoaded(cfg) :
    GatherSubmeshPrefabReference(cfg, list)
    OnEventConfigAssetLoaded(cfg, armyColors, bucket, onSubmeshes)
```

**Code propre** :

```csharp
private static void LoadFallbackSubmesh(
    uint bucket, Unit instance, UnitType unit,
    IntKey<CosmeticItem> armyColors, UnitLoadedResultCache cache)
{
    var cfgRef = unit.UnitDefinition.EventConfig;
    if (cfgRef == null || !cfgRef.RuntimeKeyIsValid()) return;

    AssetMemoryManager.LoadAsset<EventConfigAsset>(cfgRef, bucket,
        cfg => OnEventConfigAssetLoaded(cfg, armyColors, bucket, null));
}
```

---

## 6. `LoadEventCollections(...)` / `LoadEventCollection(...)`

**Signatures** :

```csharp
public static void LoadEventCollections(
    IntKey<EventCollection>[] keys, CosmeticItem armyColors, uint bucket,
    Action<List<GameObject>> onSubmeshLoaded);          // 0x183B1D8B0

public static void LoadEventCollection(
    IntKey<EventCollection> key, CosmeticItem armyColors, uint bucket,
    Action<List<GameObject>> onSubmeshLoaded);          // 0x183B1D940
```

**Rôle** : charger les collections d'événements cosmétiques (VFX, sous-meshes,
matériaux, audio) d'une unité.

**Algorithme prouvé** :

```text
LoadEventCollections(keys, ...) :
    pour chaque key : LoadEventCollection(key, ...)

LoadEventCollection(key, ...) :
    element = StaticTables.GetElement<EventCollection>(key)
    si element == null :
        Debug.LogError($"something is using deleted eventcollectionkey: {key}, ...")
        return
    AssetMemoryManager.LoadAsset<EventConfigAsset>(element.Config, bucket, onLoaded)
    onLoaded(cfg) : OnEventConfigAssetLoaded(cfg, armyColors, bucket, onSubmeshLoaded)
```

**Code propre** :

```csharp
public static void LoadEventCollections(
    IntKey<EventCollection>[] keys, CosmeticItem armyColors, uint bucket,
    Action<List<GameObject>> onDone)
{
    if (keys == null || keys.Length == 0) { onDone?.Invoke(new List<GameObject>()); return; }
    foreach (var key in keys)
        LoadEventCollection(key, armyColors, bucket, onDone);
}

public static void LoadEventCollection(
    IntKey<EventCollection> key, CosmeticItem armyColors, uint bucket,
    Action<List<GameObject>> onDone)
{
    var element = StaticTables.GetElement<EventCollection>(key);
    if (element == null)
    {
        Debug.LogError($"something is using deleted eventcollectionkey: {key}, track down what is using it");
        return;
    }

    AssetMemoryManager.LoadAsset<EventConfigAsset>(element.Config, bucket,
        cfg => OnEventConfigAssetLoaded(cfg, armyColors, bucket, onDone));
}
```

---

## 7. `OnEventConfigAssetLoaded(...)` — VA `0x183B1DC70`

**Rôle** : à partir d'un `EventConfigAsset`, charger les matériaux et l'audio de
chaque événement, et collecter les sous-meshes.

**Algorithme prouvé** :

```text
list = CollectionPool<List<GameObject>>.Get()
pour chaque IUnitEventData data de cfg :
    LoadEventMaterialReference(data, armyColors, bucket)   // 0x183B1E950
    LoadEventLocalizedAudio(data)                          // 0x183B1EEF0
    GatherSubmeshPrefabReference(data, list)               // 0x183B1E5E0
LoadEventCollections(cfg.EventCollections, ...)            // 0x183B1D8B0 (récursif)
LoadEventsFromUnitStateEvents(cfg.UnitStateEvents, ...)    // 0x183B1E8B0
onSubmeshLoaded(list)
```

**Code propre** :

```csharp
private static void OnEventConfigAssetLoaded(
    EventConfigAsset cfg, IntKey<CosmeticItem> armyColors, uint bucket,
    Action<List<GameObject>> onDone)
{
    var list = new List<GameObject>();

    foreach (var data in cfg.Events)
    {
        LoadEventMaterialReference(data, armyColors, bucket);
        LoadEventLocalizedAudio(data);
        GatherSubmeshPrefabReference(data, list);
    }

    LoadEventCollections(cfg.EventCollections, armyColors, bucket, _ => { });
    LoadEventsFromUnitStateEvents(cfg.UnitStateEvents, armyColors, bucket);

    onDone?.Invoke(list);
}
```

---

## 8. `GatherSubmeshPrefabReference` (3 surcharges)

| Surcharge | VA | Rôle |
|---|---:|---|
| `(EventConfigAsset, List<GameObject>)` | `0x183B1E0F0` | délègue à `UnitStateEvent[]` |
| `(UnitStateEvent[], List<GameObject>)` | `0x183B1E1D0` | parcourt les événements |
| `(IUnitEventData, List<GameObject>)` | `0x183B1E5E0` | collecte les `SpawnPrefabEventConfig` |

**Algorithme prouvé** : filtre les propriétés `ISpawnPrefabEventProperty` dont
le `SpawnPrefabEventConfig` est non nul, puis ajoute le `GameObject` à la liste.

```csharp
public static void GatherSubmeshPrefabReference(IUnitEventData data, List<GameObject> append)
{
    foreach (var prop in data.Properties.OfType<ISpawnPrefabEventProperty>())
    {
        var spawn = prop.SpawnPrefabEventConfig;
        if (spawn != null && spawn.Prefab != null)
            append.Add(spawn.Prefab);
    }
}
```

**Piège** : cette méthode **ne charge pas** ; elle ne fait que collecter les
références. Le chargement est fait par `AssetMemoryManager` avant.

---

## 9. `LoadEventMaterialReference(...)` — VA `0x183B1E950`

**Rôle** : charger et appliquer les matériaux de `MaterialSwapEventConfig`
(couleur d'armée, faction).

**Algorithme prouvé** :

```text
pour chaque MaterialSwapEventConfig swap de data :
    materialRef = swap.Material (AssetReference)
    AssetMemoryManager.LoadAsset<Material>(materialRef, bucket, onLoaded)
    onLoaded(mat) : appliquer mat avec armyColors
```

```csharp
public static void LoadEventMaterialReference(
    IUnitEventData data, CosmeticItem armyColors, uint bucket)
{
    foreach (var swap in data.Properties.OfType<MaterialSwapEventConfig>())
    {
        if (swap.Material == null) continue;
        AssetMemoryManager.LoadAsset<Material>(swap.Material, bucket,
            mat => ApplyArmyColor(mat, armyColors));
    }
}
```

---

## 10. `LoadLocalizedAudio(...)` — VA `0x183B1ECF0`

**Rôle** : précharger les collections audio localisées (`AudioContainer`),
récursivement pour `ParallelContainer`, `RandomContainer`, `SequenceContainer`,
`LoopContainer`.

```csharp
public static void LoadLocalizedAudio(AudioContainer container)
{
    switch (container)
    {
        case ParallelContainer p:
            foreach (var c in p.Children) LoadLocalizedAudio(c);
            break;
        case RandomContainer r:
            foreach (var c in r.Children) LoadLocalizedAudio(c);
            break;
        case SequenceContainer s:
            foreach (var c in s.Children) LoadLocalizedAudio(c);
            break;
        case LoopContainer l:
            l.Collection.Preload(null);
            break;
        case LocalizedSoundCollection c:
            c.Preload(null);
            break;
    }
}
```

**Prouvé** : le corps teste les types `ParallelContainer`, `RandomContainer`,
`SequenceContainer`, `LoopContainer` et appelle `Preload`.

---

## 11. `GetLoadedUnitAsset(UnitType)` — VA `0x183B1D280`

**Rôle** : retourner le prefab **déjà chargé** d'une unité, ou `null`.

**Algorithme prouvé** :

```text
si unit == null ou unit.UnitDefinition == null : null
prefabRef = unit.UnitDefinition.PrefabAsset           // +0x78
AssetMemoryManager.TryGet<GameObject>(prefabRef, out go)
retourner go
```

```csharp
public static GameObject GetLoadedUnitAsset(UnitType unit)
{
    var def = unit?.UnitDefinition;
    if (def == null) return null;
    return AssetMemoryManager.TryGet<GameObject>(def.PrefabAsset, out var go) ? go : null;
}
```

**Piège** : c'est ce que `UnitPoolManager.PoolByKey` utilise ; si `LoadUnitAsset`
n'a pas terminé, ce retourne `null` et le pool instancie du vide.

---

## 12. `GetLoadedAsset<T>` / `TryGetLoadedAsset<T>`

| Méthode | VA | Rôle |
|---|---:|---|
| `GetLoadedAsset<T>(AssetReference, uint)` | `0x18137D710` | `TryGet` + `null` si absent |
| `TryGetLoadedAsset<T>(AssetReference, uint, out T)` | `0x18137D7F0` | lookup Addressables |

Ce sont des wrappers génériques autour d'`AssetMemoryManager` ; ils prennent le
bucket pour vérifier la bonne génération.

---

## 13. `AssetMemoryExtension.UnitLoadedResultCache`

```csharp
public class UnitLoadedResultCache
{
    public HashSet<IntKey<UnitType>> UnitFullyLoaded;   // +0x10
}
```

- une seule instance par profil/écran ;
- **ne pas** partager entre deux comptes (cosmétiques différents) ;
- `LoadUnitAsset` ajoute l'unité quand prefab + sous-assets sont prêts.

---

## 14. Réimplémentation autonome

```csharp
public sealed class UnitAssetLoader
{
    private readonly IStaticGameDataProvider _data;
    private readonly UnitLoadedResultCache _cache = new();
    private readonly uint _bucket;

    public UnitAssetLoader(IStaticGameDataProvider data, uint bucket)
    { _data = data; _bucket = bucket; }

    public void Load(IntKey<UnitType> unitType,
                     IntKey<EventCollection>[] events,
                     IntKey<CosmeticItem> armyColors,
                     Action<IntKey<UnitType>> onDone)
    {
        var unit = _data.StaticGameData.GetElement<UnitType>(unitType);
        if (unit == null) return;

        if (!_cache.UnitFullyLoaded.Contains(unitType))
        {
            var prefab = unit.UnitDefinition.PrefabAsset;
            AssetMemoryManager.LoadAsset<GameObject>(prefab, _bucket, _ =>
            {
                _cache.UnitFullyLoaded.Add(unitType);
                LoadFallback(unit, armyColors);
                LoadCollections(events, armyColors);
            });
        }

        AssetMemoryManager.CheckDone(_bucket, () => onDone?.Invoke(unitType));
    }

    private void LoadFallback(UnitType unit, IntKey<CosmeticItem> armyColors) { /* §5 */ }
    private void LoadCollections(IntKey<EventCollection>[] e, IntKey<CosmeticItem> c) { /* §6 */ }
}
```

> En reconstruction, si vous n'avez pas `AssetMemoryManager`, utilisez
> `Addressables.LoadAssetAsync<GameObject>(prefab)` + `Addressables.LoadAssetsAsync`
> pour les sous-meshes, et attendez `handle.Completed` avant d'instancier.

---

## 15. Pièges

| Piège | Réalité |
|---|---|
| instancier `PrefabAsset` directement | sous-meshes/matériaux/audio absents |
| appeler `UIPresentationTake` avant `LoadUnitAsset` | prefab absent |
| ignorer `CheckDone` | rendu avant la fin du bucket |
| partager la cache entre comptes | cosmétiques erronés |
| oublier `LoadEventCollection` | pas de VFX/couleur d'armée |
| charger en masse le bundle `2fa2...` | `access violation` |
| croire `GetLoadedUnitAsset` instancie | il retourne l'asset, pas d'instance |

## 16. Vérifications

```powershell
cd 'E:\Battle Aces (Beta)\work\serveur\analysis'
python -u il2cpp_disasm.py 0x183B1CB60 0x183B1D350 0x183B1DC70 0x183B1D280
python -u il2cpp_disasm.py 0x183B1D8B0 0x183B1E1D0 0x183B1E950 0x183B1ECF0
```

Voir aussi : [06](06_pools_et_unite.md) (pool + `Unit`),
[07](07_rendu_3d_ui.md) (rendu), `../10_chargement_unites_3d.md` (vue d'ensemble).