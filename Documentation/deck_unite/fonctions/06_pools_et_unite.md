# 06 — Pools et `Unit`

**Rôle de la fiche** : décrire `UnitPoolManager`, `UnitPool`, le pool générique
`ManagedLifecyclePool<T>` et les méthodes de `Unit` utilisées par l'aperçu 3D.
C'est la couche qui transforme un prefab chargé ([05](05_chargement_assets.md))
en instance `Unit` réutilisable.

Preuves : `0x183BE9370`, `0x183BE9090`, `0x183BE9650`, `0x183BE89A0`,
`0x183BE9770`, `0x183BE8740`, `0x181C7EAC0`, `0x181C7F260`, `0x181C7F520`,
`0x183BFB780`, `0x183BFC860`, `0x183C01700`, `0x183C01A00`, `0x183BFDB50`,
`0x183BFDC90`, `0x183BFAEF0`.

---

## 1. Hiérarchie

```text
ManagedLifecyclePoolManager<Unit, IntKey<UnitType>, UnitPool>
  └─ UnitPoolManager
       ├─ PoolByKey(unitType)                 // get-or-create
       ├─ UIPresentationTake(unitType, events) // usage UI
       ├─ SimEntityTake(entityId, buffers)     // usage simulation
       └─ Release(unit)

ManagedLifecyclePool<Unit>
  └─ UnitPool
       ├─ UIPresentationTake(events)
       ├─ TakeForSim(entityId, buffers)
       └─ ReleaseAll()
```

- `UnitPoolManager` est le **gestionnaire** : un pool par `UnitType` ;
- `UnitPool` est le **pool d'un type** : il instancie à la demande et recycle ;
- `Unit` est l'**objet** de présentation (prefab instancié).

---

## 2. `UnitPoolManager.PoolByKey(IntKey<UnitType>)` — VA `0x183BE9370`

**Rôle** : retourner le pool du type, en le créant si nécessaire.

**Algorithme prouvé** :

```text
si _poolsByKey.TryGetValue(unitType, out existing) : retourner existing
pool = new UnitPool()
template = AssetMemoryExtension.GetLoadedUnitAsset(unitType)   // 0x183B1D280
pool.Init(template, unitType, allocator)                       // contrat
_poolsByKey[unitType] = pool
retourner pool
```

**Code propre** :

```csharp
protected override UnitPool PoolByKey(IntKey<UnitType> unitType)
{
    if (_poolsByKey.TryGetValue(unitType, out var existing))
        return existing;

    var template = AssetMemoryExtension.GetLoadedUnitAsset(
        _staticData.GetElement<UnitType>(unitType));

    var pool = new UnitPool();
    pool.Init(template, $"UnitPool_{unitType.Id}", this);
    _poolsByKey[unitType] = pool;
    return pool;
}
```

**Piège** : `GetLoadedUnitAsset` retourne `null` si `LoadUnitAsset` n'a pas
terminé. Le pool instancie alors du vide : toujours appeler `LoadUnitAsset` puis
`CheckDone` avant le premier `UIPresentationTake`.

---

## 3. `UnitPoolManager.UIPresentationTake(...)` — VA `0x183BE9650`

**Rôle** : emprunter une instance `Unit` pour l'UI (deck, aperçu).

```text
return PoolByKey(unitType).UIPresentationTake(cosmeticEvents)
```

```csharp
public Unit UIPresentationTake(IntKey<UnitType> unitType,
                               IntKey<EventCollection>[] cosmeticEvents)
    => PoolByKey(unitType).UIPresentationTake(cosmeticEvents);
```

---

## 4. `UnitPool.UIPresentationTake(...)` — VA `0x183BE9090`

**Rôle** : sortir une instance du pool et lui appliquer les événements
cosmétiques.

**Algorithme prouvé** :

```text
unit = Take()                                  // pool générique
unit.RegisterEvents(template, cosmeticEvents)  // 0x183BFC860
retourner unit
```

```csharp
internal Unit UIPresentationTake(IntKey<EventCollection>[] cosmeticEvents)
{
    var unit = Take();
    unit.RegisterEvents(Template, cosmeticEvents);
    return unit;
}
```

`RegisterEvents` est détaillé en §8.

---

## 5. `UnitPoolManager.SimEntityTake(...)` et `UnitPool.TakeForSim(...)`

**Rôle** : chemin **simulation** (pas UI). Il récupère l'armée du joueur
(`GetSimPlayerByArmyId`), les événements de skin (`FindSkinCosmeticEvents`),
les assets de fatality (`FindFatalityAssets` / `FindDefaultFatalityAsset`), puis
`RegisterEvents` + `RegisterRequirementEvents`.

```csharp
public Unit SimEntityTake(uint entityId, IReadOnlySimFrameComponentBuffers buffers)
    => PoolByKey(GetUnitType(entityId)).TakeForSim(entityId, buffers);
```

**Différence avec l'UI** :

| | UI (`UIPresentationTake`) | Sim (`TakeForSim`) |
|---|---|---|
| armée | `UnitPreviewParameters.ArmyColors` | `SimPlayer` de l'armée |
| skin | `UnitCosmeticEvents` fournis | `FindSkinCosmeticEvents` |
| fatality | non | `FindFatalityAssets` |
| état | `Idle` | état simulé |

> Le deck n'utilise **que** `UIPresentationTake`.

---

## 6. `UnitPoolManager.Release(Unit)` — VA `0x183BE9770`

**Rôle** : rendre une instance à son pool.

```text
pool = PoolByKey(unit.UnitType)   // 0x183BFF010
pool.Release(unit)
```

```csharp
public void Release(Unit unit)
{
    if (unit == null) return;
    PoolByKey(unit.UnitType).Release(unit);
}
```

`UnitPool.ReleaseAll()` (`0x183BE8740`) libère tout : désabonne
`VariableRegister.OnChanged`, vide les tableaux internes, appelle
`ReleaseAll` du pool générique.

---

## 7. `ManagedLifecyclePool<T>` — contrat

Le pool générique (méthodes partagées `0x181C7EAC0`, `0x181C7F260`,
`0x181C7F520`) suit ce cycle :

```text
Take() :
    si un objet est disponible : le sortir
    sinon : CreatePooledItem()
    OnTakeFromPool(obj)
    retourner obj

Release(obj) :
    OnReleasedToPool(obj)
    remettre dans la file

CreatePooledItem() :
    obj = Instantiate(template)
    exécuter ICreateHandler.Create() sur les composants
    injecter IGameDependencies
    enregistrer l'id d'event owner
    retourner obj

OnTakeFromPool(obj) :
    SetActive(true)
    réinitialiser transform / composants

OnReleasedToPool(obj) :
    ReleaseOwner(id) + ReleaseId(id)
    exécuter IReleaseHandler.Release()
    SetActive(false)
```

**Code propre** :

```csharp
public abstract class LifecyclePool<T> where T : Component
{
    private readonly Stack<T> _free = new();
    private readonly T _template;

    protected LifecyclePool(T template) => _template = template;

    public T Take()
    {
        var item = _free.Count > 0 ? _free.Pop() : CreatePooledItem();
        OnTakeFromPool(item);
        return item;
    }

    public void Release(T item)
    {
        OnReleasedToPool(item);
        _free.Push(item);
    }

    protected virtual T CreatePooledItem()
    {
        var item = Object.Instantiate(_template);
        foreach (var c in item.GetComponents<ICreateHandler>()) c.Create();
        foreach (var c in item.GetComponents<IGameDependenciesConsumer>()) c.Inject();
        return item;
    }

    protected virtual void OnTakeFromPool(T item) => item.gameObject.SetActive(true);
    protected virtual void OnReleasedToPool(T item) => item.gameObject.SetActive(false);
}
```

---

## 8. `Unit.RegisterEvents(Unit, IntKey<EventCollection>[])` — VA `0x183BFC860`

**Rôle** : brancher sur l'instance les événements locaux, cosmétiques, de
fallback et externes.

**Algorithme prouvé** (graphe d'appels + logs) :

```text
si template.Events contient des entrées nulles :
    Debug.LogWarning("{0} has null event data in local event list")
RegisterRequirementEvents(template.Events, this)          // 0x183BD6DD0
si échec : Debug.LogWarning("{0} failed to register local events")

RegisterRequirementEvents(cosmeticEvents)                 // 0x183BD54C0
si échec : Debug.LogWarning("{0} failed to register external event config asset references")

si HasSubmesh(template.Events) ou HasSubmesh(cosmeticEvents) :
    EnsureEventCacheIsSet()
    RegisterRequirementEvents(fallbackSubmeshEvents, this)
    si échec : Debug.LogWarning("{0} failed to register FallbackSubmesh events")

RegisterRequirementEvents(cosmeticEvents)
si échec : Debug.LogWarning("{0} failed to register cosmetic events")
```

**Code propre** :

```csharp
public void RegisterEvents(Unit template, IntKey<EventCollection>[] cosmeticEvents)
{
    if (template.Events.Any(e => e == null))
        Debug.LogWarning($"{name} has null event data in local event list");

    if (!RegisterRequirementEvents(template.Events, this))
        Debug.LogWarning($"{name} failed to register local events");

    if (!RegisterRequirementEvents(cosmeticEvents))
        Debug.LogWarning($"{name} failed to register external event config asset references");

    if (HasSubmesh(template.Events) || HasSubmesh(cosmeticEvents))
    {
        EnsureEventCacheIsSet();
        if (!RegisterRequirementEvents(fallbackSubmeshEvents, this))
            Debug.LogWarning($"{name} failed to register FallbackSubmesh events");
    }

    if (!RegisterRequirementEvents(cosmeticEvents))
        Debug.LogWarning($"{name} failed to register cosmetic events");
}
```

**Piège** : les événements sont **copiés** sur l'instance ; ne pas partager le
tableau entre deux instances.

---

## 9. `Unit.Initialize(EntityConfig)` — VA `0x183BFB780`

**Rôle** : initialiser la présentation d'une unité à partir de sa config de
simulation.

**Algorithme prouvé** (ordre exact) :

```text
SetRootModelMesh(rootMesh)                    // 0x183BFE110
TriggerAssetCreationEvents(EventRunner)       // 0x183BD8350
RebuildEventComponents()                      // 0x183BFE420
UpdateCosmeticArmyColors()                    // 0x183C01670
SetPerspectiveArmyColors(perspectiveId)       // 0x183C01420
TriggerStateEvents(null, EntityState, false)  // 0x183BD60F0
TriggerLabelEvents(false)                     // 0x183BD5AE0
```

```csharp
public void Initialize(EntityConfig entityConfig)
{
    SetRootModelMesh(entityConfig.RootMesh);
    TriggerAssetCreationEvents(EventRunner);
    RebuildEventComponents();
    UpdateCosmeticArmyColors();
    SetPerspectiveArmyColors(entityConfig.PerspectiveId);
    TriggerStateEvents(null, entityConfig.InitialState, false);
    TriggerLabelEvents(false);
}
```

`InitializeForUIPresentation(EntityConfig)` (`0x183BFB740`) et
`InitializeForPreviewPresentation()` (`0x183BFB760`) sont des **jumps** vers
`Initialize` : même comportement.

---

## 10. `Unit.SetCosmeticArmyColors(...)` — VA `0x183C01700`

**Rôle** : appliquer la couleur d'armée aux matériaux et déclencher les
événements de couleur.

**Algorithme prouvé** :

```text
TriggerArmyColorChangedEvents(EventRunner)          // 0x183BD8420
pour chaque IArmyColorsHandler : appliquer armyColors
SetPerspectiveArmyColors(...)
mettre à jour les MaterialPropertyEffectComponent
```

```csharp
public virtual void SetCosmeticArmyColors(IntKey<CosmeticItem> armyColors)
{
    TriggerArmyColorChangedEvents(EventRunner);
    foreach (var handler in GetComponents<IArmyColorsHandler>())
        handler.Apply(armyColors);
    UpdateCosmeticArmyColors();
}
```

---

## 11. `Unit.TriggerAnimationsForState(EntityState)` — VA `0x183C01A00`

**Rôle** : jouer les animations associées à un état (Idle pour un aperçu).

**Algorithme prouvé** : parcourt les `EventTriggerRequirementCache` et déclenche
les événements d'animation dont les prérequis sont satisfaits (méthode locale
`<TriggerAnimationsForState>g__TriggerAnimationEventData|24_0`, `0x183BD9530`).

```csharp
public void TriggerAnimationsForState(EntityState state)
{
    var cache = GetRequirementCache(state);
    foreach (var evt in Events)
        if (evt is AnimationEventConfig anim && cache.Satisfied(anim.Requirements))
            anim.Trigger(this, state);
}
```

---

## 12. `Unit.AddSubmesh(...)` — VA `0x183BFDB50` / `0x183BFDC90`

**Rôle** : attacher un sous-mesh (VFX, pièce cosmétique) à l'unité.

```text
AddSubmesh(PoolObject<GameObject> po) :
    _trackingSubmeshes.Add(po)
    AddSubmesh(po.Object)

AddSubmesh(GameObject go) :
    parent = go.transform.SetParent(transform)
    réinitialiser position/rotation locales
    collecter les EventOwnerComponent
    RebuildEventComponents()
```

```csharp
public void AddSubmesh(PoolObject<GameObject> subMesh)
{
    _trackingSubmeshes.Add(subMesh);
    AddSubmesh(subMesh.Object);
}

public void AddSubmesh(GameObject subMesh)
{
    subMesh.transform.SetParent(transform, worldPositionStays: false);
    subMesh.transform.localPosition = Vector3.zero;
    subMesh.transform.localRotation = Quaternion.identity;
    RebuildEventComponents();
}
```

---

## 13. `Unit.InjectDependencies(IGameDependenciesProvider)` — VA `0x183BFAEF0`

**Rôle** : injecter les dépendances de jeu dans les composants de l'instance
(avant `Initialize`).

```csharp
public void InjectDependencies(IGameDependenciesProvider deps)
{
    foreach (var c in GetComponentsInChildren<IInjectGameDependencies>(true))
        c.Inject(deps);
}
```

`InjectOwner()` (`0x183BFB070`) enregistre l'unité comme `IEventOwner` dans le
registre d'ids.

---

## 14. Réimplémentation d'un pool d'unités (UI)

```csharp
public sealed class UiUnitPool
{
    private readonly GameObject _template;
    private readonly Stack<Unit> _free = new();
    private readonly Stack<Unit> _all = new();

    public UiUnitPool(GameObject template) => _template = template;

    public Unit Take(IntKey<EventCollection>[] cosmeticEvents)
    {
        var unit = _free.Count > 0 ? _free.Pop() : Create();
        unit.gameObject.SetActive(true);
        unit.RegisterEvents(_template.GetComponent<Unit>(), cosmeticEvents);
        return unit;
    }

    public void Release(Unit unit)
    {
        unit.gameObject.SetActive(false);
        _free.Push(unit);
    }

    private Unit Create()
    {
        var go = Object.Instantiate(_template);
        var unit = go.GetComponent<Unit>();
        foreach (var c in go.GetComponents<ICreateHandler>()) c.Create();
        _all.Push(unit);
        return unit;
    }
}
```

---

## 15. Pièges

| Piège | Réalité |
|---|---|
| `PoolByKey` avant `LoadUnitAsset` | template `null`, instances vides |
| oublier `Release` | fuite de pool et de matériaux |
| partager un `Unit` entre deux slots | état/animations mélangés |
| appeler `RegisterEvents` deux fois | événements dupliqués |
| `Initialize` avant injection | dépendances manquantes |
| `AddSubmesh` sans `RebuildEventComponents` | VFX non branchés |

## 16. Vérifications

```powershell
cd 'E:\Battle Aces (Beta)\work\serveur\analysis'
python -u il2cpp_disasm.py 0x183BE9370 0x183BE9090 0x183BE9650 0x183BE9770
python -u il2cpp_disasm.py 0x183BFB780 0x183BFC860 0x183C01700 0x183C01A00
```

Voir aussi : [05](05_chargement_assets.md), [07](07_rendu_3d_ui.md),
`../10_chargement_unites_3d.md`.