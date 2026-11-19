# 10 — Chargement des unités 3D

**Rôle** : documenter la chaîne complète qui va d'un `IntKey<UnitType>` à une instance `Unit` visible : chargement Addressables, sous-meshes, événements, matériaux, audio, pool, initialisation de présentation.

C'est la fiche la plus importante pour « charger un objet 3D » lié au deck.

---

## 1. Pipeline

```text
IntKey<UnitType>
   │
   ▼
StaticTables.GetElement<UnitType>(key).UnitDefinition
   │  PrefabAsset : AssetReference
   ▼
AssetMemoryExtension.LoadUnitAsset(...)
   ├─ LoadUnitAsset_Internal
   │    ├─ AssetMemoryManager.LoadAsset(prefab, bucket)
   │    ├─ GatherSubmeshPrefabReference(events / eventConfig)
   │    ├─ LoadEventCollection(s)      → sous-meshes + matériaux + audio
   │    ├─ LoadFallbackSubmesh
   │    └─ UnitLoadedResultCache.UnitFullyLoaded.Add(unitType)
   └─ CheckDone(bucket, callback)
   │
   ▼
UnitPoolManager.UIPresentationTake(unitType, cosmeticEvents)
   └─ PoolByKey(unitType)
        └─ new UnitPool() + AssetMemoryExtension.GetLoadedUnitAsset(unitType)
             └─ CreatePooledItem → Instantiate(prefab) + Inject(deps)
   │
   ▼
Unit
   ├─ Initialize(EntityConfig)
   ├─ RegisterEvents(template, cosmeticEvents)
   ├─ SetCosmeticArmyColors(armyColors)
   └─ TriggerAnimationsForState(EntityState)
```

---

## 2. `AssetMemoryExtension`

```csharp
public static class AssetMemoryExtension
{
    public static void LoadUnitAsset(
        IntKey<UnitType> unitType,
        StaticGameData staticGameData,
        uint bucket,
        IntKey<EventCollection>[] unitCosmeticEvents,
        IntKey<CosmeticItem> armyColors,
        UnitLoadedResultCache resultCache,
        Action<IntKey<UnitType>> onUnitFinishLoading);

    public static GameObject GetLoadedUnitAsset(UnitType unitType);
    public static T GetLoadedAsset<T>(AssetReference assetRef, uint bucket);
    public static bool TryGetLoadedAsset<T>(AssetReference assetRef, uint bucket, out T asset);
    public static void LoadEventCollections(IntKey<EventCollection>[] keys, CosmeticItem armyColors,
                                            uint bucket, Action<List<GameObject>> onSubmeshLoaded);
    public static void LoadEventCollection(IntKey<EventCollection> key, CosmeticItem armyColors,
                                           uint bucket, Action<List<GameObject>> onSubmeshLoaded);
    public static void GatherSubmeshPrefabReference(UnitStateEvent[] events, List<GameObject> append);
    public static void GatherSubmeshPrefabReference(EventConfigAsset cfg, List<GameObject> append);
    public static void GatherSubmeshPrefabReference(IUnitEventData data, List<GameObject> append);
    public static void LoadLocalizedAudio(AudioContainer container);
    public static void PreloadLocalizedSoundCollectionWithCallback(...);
}
```

### 2.1 `LoadUnitAsset` (`0x183B1CB60`)

```text
LoadUnitAsset(...)
  ├─ si unitType absent de StaticTables : sortie
  ├─ si !resultCache.UnitFullyLoaded.Contains(unitType) :
  │     LoadUnitAsset_Internal(unitDefinition, bucket, events, armyColors, cache)
  ├─ dépendances (récursif LoadUnitAsset) :
  │     unités liées par les cosmetic events / sous-meshes
  ├─ Timing.RunCoroutine(IsDoneInternal(bucket, onUnitFinishLoading))
  └─ retour
```

`IsDoneInternal(bucket, callback)` attend que le **bucket** soit terminé (`AssetMemoryManager.IsDone`), puis appelle le callback. C'est ce qui garantit que tous les assets sont chargés avant l'instanciation.

### 2.2 `LoadUnitAsset_Internal` (`0x183B1D350`)

```text
LoadUnitAsset_Internal(unitElement, bucket, events, armyColors, cache)
  prefabAsset = unitElement.UnitDefinition.PrefabAsset
  AssetMemoryManager.LoadAsset<GameObject>(prefabAsset, bucket, onLoaded)

onLoaded(handle) :
  resultCache.UnitFullyLoaded.Add(unitType)
  GatherSubmeshPrefabReference(unitElement.UnitDefinition events, list)
  LoadEventCollections(events, armyColors, bucket, onSubmeshes)
  LoadFallbackSubmesh(bucket, unit, unitType, armyColors, cache)
```

> Le prefab est chargé **en tant qu'asset**, pas instancié. L'instanciation est faite par `UnitPool`.

### 2.2.1 Le `PrefabAsset` est resolvable (64/64)

`UnitDefinition.PrefabAsset` est une `AssetReference` du catalogue. Vérification
sur les 64 `UnitDefinition_*.asset` de l'export 2026 :

| Résultat | Nombre |
|---|---:|
| `PrefabAsset` avec GUID | 64 |
| GUID présent dans `_catalog_guid_addr.tsv` | **63** (adresse Addressables) |
| GUID présent dans `_catalog_guid_path.tsv` | **1** : `Hunter` = `1983287f…` → `Assets/RGame/Content/Units/Combat Units/Hunter/Hunter_Prefab.prefab` |
| GUID absent des deux tables | **0** |

> Table **ligne par ligne** des 64 unités (GUID → adresse/chemin + `UnitType`
> id, avec les prefabs partagés) : [`../HDRP/13_unites_addressables.md`](../HDRP/13_unites_addressables.md).

Exemple : Gunbot `4f5624a4407d02a48a3add7c1a3075d8` → `Gunbot`.

```powershell
cd 'E:\Battle Aces (Beta)\work\serveur\analysis'
Select-String -Path _catalog_guid_addr.tsv -Pattern '4f5624a4407d02a48a3add7c1a3075d8'
# -> 4f5624a4407d02a48a3add7c1a3075d8    Gunbot
```

Donc, pour une reconstruction, **on charge le prefab d’une unité par son GUID**
via `Addressables.LoadAssetAsync<GameObject>(guid)` (ou `LoadAssetAsync` sur
l’adresse `Crab`, `Gunbot`, …). Pour `Hunter`, seul le **chemin** est disponible :
le charger par `Assets/RGame/Content/Units/Combat Units/Hunter/Hunter_Prefab.prefab`
(ou par l’adresse du bundle `b482ef54…`). Aucune unité n’est sans cible.

### 2.3 Sous-meshes et événements

`GatherSubmeshPrefabReference` parcourt :

- `UnitStateEvent[]` de `UnitDefinition` ;
- `EventConfigAsset` (événements) ;
- `IUnitEventData` (spawn prefab, matériaux, audio).

Il ajoute les `GameObject` référencés (sous-meshes) à une liste, puis `LoadEventCollection` charge chacun via Addressables dans le **même bucket**.

`OnEventConfigAssetLoaded` :

```text
pour chaque IUnitEventData :
    LoadEventMaterialReference(data, armyColors, bucket)
    LoadEventLocalizedAudio(data)
    GatherSubmeshPrefabReference(data, list)
```

`LoadEventMaterialReference` charge les matériaux et applique la couleur d'armée. `LoadLocalizedAudio` précharge les `AudioContainer` (voir aussi [`../ui_menus/shaders/08_tmp_sdf.md`](../ui_menus/shaders/08_tmp_sdf.md) pour l'audio localisé).

### 2.4 `UnitLoadedResultCache`

```csharp
public class UnitLoadedResultCache
{
    public HashSet<IntKey<UnitType>> UnitFullyLoaded;   // +0x10
}
```

Évite de recharger une unité déjà complète pendant la session. **Ne pas** le partager entre deux profils si les cosmétiques changent.

---

## 3. `UnitPoolManager`

```csharp
public class UnitPoolManager
    : ManagedLifecyclePoolManager<Unit, IntKey<UnitType>, UnitPool>
{
    protected override UnitPool PoolByKey(IntKey<UnitType> unitType);
    public Unit SimEntityTake(uint entityId, IReadOnlySimFrameComponentBuffers buffers);
    public Unit UIPresentationTake(IntKey<UnitType> unitType,
                                   IntKey<EventCollection>[] cosmeticEvents);
    public void Release(Unit unit);
}
```

### 3.1 `UIPresentationTake` (`0x183BE9650`)

```text
UIPresentationTake(unitType, cosmeticEvents)
  → UnitPool.UIPresentationTake(cosmeticEvents)
```

### 3.2 `PoolByKey` (`0x183BE9370`)

```text
PoolByKey(unitType)
  si _poolsByKey.TryGetValue(unitType, out pool) : retourner pool
  pool = new UnitPool()
  pool.Init(..., AssetMemoryExtension.GetLoadedUnitAsset(unitType))   // prefab déjà chargé
  _poolsByKey[unitType] = pool
  retourner pool
```

`GetLoadedUnitAsset(unitType)` retourne le prefab **asset** chargé par `LoadUnitAsset`. Si l'asset n'est pas chargé, le pool est vide/cassé.

### 3.3 `UnitPool.UIPresentationTake` (`0x183BE9090`)

```text
UIPresentationTake(cosmeticEvents)
  unit = Take()                       // instance du pool
  RegisterEvents(unit, cosmeticEvents)
  retourner unit
```

`RegisterEvents(Unit templateUnit, IntKey<EventCollection>[] cosmeticEvents)` copie les événements de cosmétique sur l'instance.

### 3.4 `ManagedLifecyclePool<Unit>`

| Membre | Rôle |
|---|---|
| `CreatePooledItem()` | instancie le prefab et injecte les dépendances |
| `OnTakeFromPool(Unit)` | active, réinitialise |
| `OnReleasedToPool(Unit)` | désactive, nettoie |
| `ReleaseAll()` | vide le pool |
| `Reserve(int)` | pré-instanciation |

Le pool gère aussi les `ComponentTracker` (activation/désactivation) et les `LOD` (`MeshLodComponent`).

---

## 4. `Unit`

```csharp
public class Unit : AbstractEventOwnerComponent, IEquatable<Unit>, IComparable<Unit>,
    IEventOwnerComponent, IInjectGameDependencies, IReleaseHandler,
    IEventOwner, IMultipleTransformsProvider, ITransformProvider
{
    private GameObject _initialRootMeshModel;          // +0x98
    private List<PoolObject<GameObject>> _trackingSubmeshes; // +0xA0
    public GameObject CurrentRootMeshModel { get; }    // +0xA8
    public UnitStateEvent[] Events;                    // +0xD8
    public IntKey<EventCollection>[] EventCollections; // +0xE0
    private EntityComponentBuffers _componentData;     // +0x158
    private EntityConfig _entityConfig;                // +0x168
    private MaterialPropertyEffectComponent _materialEffectComponent; // +0x118

    public void Initialize(EntityConfig entityConfig);
    public void RegisterEvents(Unit templateUnit, IntKey<EventCollection>[] cosmeticEvents);
    public virtual void SetCosmeticArmyColors(IntKey<CosmeticItem> armyColors);
    public void TriggerAnimationsForState(EntityState initialAnimationState);
    public void AddSubmesh(GameObject subMesh);
    public void AddSubmesh(PoolObject<GameObject> subMesh);
    public void ResetShaderParams();
}
```

### 4.1 `Initialize(EntityConfig)`

Applique les données de simulation à la présentation : composant de sélection, colliders, events, matériaux.

### 4.2 `RegisterEvents`

Copie les événements de cosmétique (spawn de sous-meshes, VFX) de l'unité modèle vers l'instance.

### 4.3 `SetCosmeticArmyColors`

Applique la couleur d'armée aux `MaterialPropertyEffectComponent` et aux renderers.

### 4.4 `TriggerAnimationsForState`

Joue l'état d'animation initial (`Idle` pour un aperçu).

---

## 5. `Unit3DRenderer.RenderUnit`

Voir le détail en [08](08_apercu_3d_dans_ui.md) §4. Ordre résumé :

```text
CleanupUnit()
Unit = UnitPoolManager.UIPresentationTake(...)
Unit.Initialize(StaticGameData.GetEntityConfig(unitType))
Unit.TriggerAnimationsForState(...)
si PresentationLabel != 0 : TriggerTimelineSingleLabelEventWithContextData(...)
appliquer Layer / RenderingLayerMask / HologramMaterialSwaps / HideLabels
positionner sous _unitRoot
```

`CleanupUnit` : `ResetShaderParams`, restaure les matériaux, `UnitPoolManager.Release`, vide les listes.

---

## 6. Matériaux et cosmétiques

| Élément | Rôle |
|---|---|
| `MaterialPropertyEffectComponent` | porte l'état des matériaux (base, overlay, cosmétique) |
| `MaterialPropertyEffectComponent.ActiveRendererMaterialState` | état actif |
| `ChangeRendererMaterial(state, material)` | applique un matériau |
| `CopyCustomShaderProperties(src, dst, exclude)` | copie les propriétés custom sauf la liste d'exclusion |
| `SetCosmeticArmyColors(IntKey<CosmeticItem>)` | couleur d'armée |
| `ArmyColorsManager` | résolution des couleurs par armée |
| `Cosmetics` | cosmétiques équipés (`TryGetEquippedCosmetic`) |
| `Render3DUnitConfig.HologramMaterialSwaps` | swaps hologramme par `TransformLabel` |
| `Render3DUnitConfig.ExcludeCopyMaterialPropertySet` | propriétés non copiées |

### 6.1 Couleur d'armée dans le deck

```text
EditDeckVM.Render3DUnits
  → _cosmetics.TryGetEquippedCosmetic(cosmeticSlot, out armyColors)
  → UnitPreviewParameters.ArmyColors
  → Unit3DRenderer.RenderUnit
  → Unit.SetCosmeticArmyColors(armyColors)
```

Si `TryGetEquippedCosmetic` échoue, `ArmyColors = 0` et l'unité garde sa couleur de factory (`UnitDefinition._factoryArmyColors`).

---

## 7. Buckets et mémoire

Le chargement d'une unité utilise un **bucket** `uint`. L'énumération prouvée :

```csharp
internal enum AssetMemoryBucket
{
    Global = 0, Game = 1, PreGameMenu = 2, MapMeta = 3,
    DebugUI = 4, Announcer = 5, Persistent = 6, FTUE = 7,
}
```

Pour le deck **et** le Hangar, le bucket est **`Game = 1`** (prouvé :
`lea r8d, [rcx + 1]` avec `rcx = 0` avant `LoadUnitAsset`, dans
`UIUnit3DRenderer.LoadUnitAndCosmetics` `0x183D3BF79` et
`MenuSceneManager.LoadUnitAndCosmetics` `0x183B70FE9`). Le bucket garantit que
`CheckDone` attend **tous** les assets de l'unité (prefab + sous-meshes +
matériaux + audio).

Détail : [`../ui_menus/services/03_addressables_et_memoire.md`](../ui_menus/services/03_addressables_et_memoire.md).

---

## 8. `UnitPresentationFactory` (partie)

```csharp
public class UnitPresentationFactory
{
    public void Init(IGameDependenciesProvider deps, UnitPoolManager unitPool);
    public Unit CreateNewUnit(uint entityId, IReadOnlySimFrameComponentBuffers frameBuffers);
    public void PrewarmUnitPool(
        List<PrewarmInfo<Unit, IntKey<UnitType>, UnitPool>> unitAndProjectileInfo,
        List<PrewarmInfo<GameObject, GameObject, ManagedLifecyclePool<GameObject>>> childPrefabsInfo);
    public void ReleaseFromPool(Unit unit);
    public void AbortPrewarm();
}
```

Utilisé **en partie** pour préchauffer les unités. Le deck n'utilise pas ce préchauffage : il charge à la demande via `LoadUnitAsset`.

---

## 9. Recette : charger et afficher une unité

```csharp
public sealed class UnitLoader
{
    readonly IStaticGameDataProvider _data;
    readonly UnitPoolManager _pool;
    readonly AssetMemoryExtension.UnitLoadedResultCache _cache = new();

    public void Load(IntKey<UnitType> unitType, uint bucket,
                     IntKey<CosmeticItem> armyColors,
                     Action<Unit> onReady)
    {
        AssetMemoryExtension.LoadUnitAsset(
            unitType, _data.StaticGameData, bucket,
            unitCosmeticEvents: null,
            armyColors, _cache,
            _ =>
            {
                var unit = _pool.UIPresentationTake(unitType, null);
                unit.Initialize(_data.GetEntityConfig(unitType));
                unit.SetCosmeticArmyColors(armyColors);
                unit.TriggerAnimationsForState(EntityState.Idle);
                onReady(unit);
            });
    }

    public void Release(Unit unit) => _pool.Release(unit);
}
```

### 9.1 Préfab direct (sans pool)

Si on ne veut pas du pool :

```csharp
var handle = unitDef.PrefabAsset.InstantiateAsync(parent);
var go = await handle.Task;
var unit = go.GetComponent<Unit>();
unit.Initialize(entityConfig);
unit.SetCosmeticArmyColors(armyColors);
```

Mais on perd la réutilisation, les sous-meshes préchargés et les événements. **Préférer `LoadUnitAsset` + pool.**

---

## 10. Pièges

| Piège | Réalité |
|---|---|
| instancier `UnitDefinition.PrefabAsset` directement | les sous-meshes/événements ne sont pas chargés |
| appeler `UIPresentationTake` avant `LoadUnitAsset` | prefab absent, pool cassé |
| ignorer `CheckDone` | rendu avant la fin du chargement |
| partager `UnitLoadedResultCache` entre profils | cosmétiques erronés |
| oublier `RegisterEvents` | pas de VFX/cosmétique |
| oublier `SetCosmeticArmyColors` | couleur par défaut |
| libérer l'unité sans `Release` | fuite de pool |
| charger en masse le bundle `2fa2…` | `access violation` |
| confondre `UnitType` et `EntityConfig` | le premier porte le prefab, le second les stats |
| supposer que `PrefabAsset` est dans l'export | c'est une AssetReference catalogue |

---

## 11. Voir aussi

- 3D dans l'UI : [08_apercu_3d_dans_ui.md](08_apercu_3d_dans_ui.md)
- Hangar : [09_scene_hangar_et_preview_rt.md](09_scene_hangar_et_preview_rt.md)
- Modèle : [03_modele_de_donnees.md](03_modele_de_donnees.md)
- Addressables : [`../ui_menus/services/03_addressables_et_memoire.md`](../ui_menus/services/03_addressables_et_memoire.md)
- Unités (vue générale) : [`../HDRP/04_unites_et_donnees.md`](../HDRP/04_unites_et_donnees.md)