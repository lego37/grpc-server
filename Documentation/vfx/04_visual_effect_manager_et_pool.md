# 04 — `VisualEffectManager` et `VisualEffectPool`

**Rôle** : documenter le manager qui instancie, attache et recycle les
`VisualEffect` (VFX Graph) pour les événements non instanciés.

Preuves : `VisualEffectManager.cs`, `VisualEffectPool.cs`,
`ActiveVisualEffect.cs`, `LoopVFXHandle.cs`, VA `0x183C0DCC0`, `0x183C0E280`,
`0x183C0E4B0`, `0x183C0E800`, `0x183C0FBA0`, `0x183C0E090`, `0x183C0D740`,
`0x183C0DB50`.

---

## 1. Champs

```csharp
public class VisualEffectManager : ITimePresenter
{
    private IVisualEffectPool _visualEffectPool;                 // +0x10
    private ClientGlobalConfigDefinition _clientGlobalConfigDefinition; // +0x18
    private GameServerIntegration _gameServerIntegration;        // +0x20
    private List<ActiveVisualEffect> _pendingReclaimList;        // +0x28
    private Dictionary<int, ActiveVisualEffect> _visualEffectHandle; // +0x30
    private int _handleIdGenerator;                              // +0x38
    private float _playrate;                                     // +0x3C
    private CoroutineHandle _processUpdateHandle;                // +0x40
}
```

`RGameSingleton` expose ce manager via
`IGameDependenciesProvider.VisualEffectManager` (champ `+0x188`).

**Création** : `RGameSingleton..ctor` (`0x183DEA900`) crée
`PoolManager<VisualEffect, VisualEffectPool>` (le `IVisualEffectPool`),
`VisualEffectManager` et `EventHandleManager` (`+0x210`). `Init` est ensuite
appelé pour câbler le pool et démarrer `ProcessUpdate`.

---

## 2. `Init` — `0x183C0DCC0`

```text
Init(deps):
    _visualEffectPool             = deps[...]
    _clientGlobalConfigDefinition = deps[...]
    _gameServerIntegration        = deps[...]
    _pendingReclaimList.Clear()
    _visualEffectHandle.Clear()
    KillCoroutine(_processUpdateHandle)
    _processUpdateHandle = Timing.RunCoroutine(ProcessUpdate())
```

Aucun VFX n'est créé ici : c'est un **cache** + une **boucle de recyclage**.

---

## 3. `PlayGlobalVisualEffect` — `0x183C0E4B0`

### 3.1 Surcharge « owner »

```csharp
public int PlayGlobalVisualEffect(VisualEffect vfx, IEventOwner unit,
                                  Transform attachTo, Action onComplete = null)
{
    var colors = StaticTables.GetElement<CosmeticItem>(unit.ArmyColorsKey)?.ArmyColors;
    return PlayGlobalVisualEffect(vfx, unit.Transform.position, unit.Transform.rotation,
                                  colors, attachTo, true, onComplete);
}
```

### 3.2 Surcharge « monde »

```csharp
public int PlayGlobalVisualEffect(VisualEffect vfx, Vector3 position, Quaternion rotation,
                                  CosmeticArmyColors armyColors, Transform attachTo,
                                  bool worldPositionStays, Action onComplete = null)
{
    var pooled = _visualEffectPool.Take(vfx);              // PoolObject<VisualEffect>
    var active = UnsafeGenericPool<ActiveVisualEffect>.Get();
    int handleId = _handleIdGenerator++;
    active.Init(pooled, handleId, onComplete);
    PlayVisualEffectInstance(active, position, rotation, armyColors, attachTo, worldPositionStays);
    _visualEffectHandle[handleId] = active;
    return handleId;
}
```

### 3.3 `PlayVisualEffectInstance` — `0x183C0E800`

```text
AssignArmyColors(vfx, armyColors)
vfx.transform.SetParent(attachTo, worldPositionStays)
vfx.transform.SetPositionAndRotation(position, rotation)
vfx.Play()
```

### 3.4 `PlayLocalVisualEffect` — `0x183C0FBA0`

```text
AssignArmyColors(vfx, armyColors)
vfx.Play()
```

Pas de pool ni de handle : le VFX est déjà dans le prefab (émetteur local,
éclair, etc.).

---

## 4. Cycle de vie

```text
PlayGlobalVisualEffect
  -> Take(vfx)                 // pool
  -> ActiveVisualEffect.Init   // handle + onComplete
  -> Play()
  -> _visualEffectHandle[id]

ProcessUpdate (coroutine)
  -> ReclaimVisualEffects(false)
       pour i de _pendingReclaimList.Count-1 à 0:
           if active.IsFinished():
               _visualEffectHandle.Remove(handleId)
               active.Release()          // rend le VFX au pool
               _pendingReclaimList.RemoveAt(i)
```

Les instances actives sont suivies dans `_visualEffectHandle` ; les instances
arrêtées/terminées sont placées dans `_pendingReclaimList`, que
`ReclaimVisualEffects` vide.

`ActiveVisualEffect` :

```csharp
public class ActiveVisualEffect
{
    private PoolObject<VisualEffect> _visualEffect; // +0x10
    private int _handleId;                          // +0x20
    private Action _onComplete;                     // +0x28
    private bool _hadParticle;                      // +0x30
    private bool _stopRequested;                    // +0x31
    private float _stopRequestedTimeHack;           // +0x34

    public void Init(PoolObject<VisualEffect> vis, int handleId, Action onComplete);
    public bool IsFinished();       // aliveParticleCount + time
    public void RequestPendingStop();
    public void Release();
    private void Complete();        // _onComplete?.Invoke()
}
```

---

## 5. Autres méthodes

| Méthode | VA | Effet |
|---|---|---|
| `StopEffect(id)` | `0x183C0EE30` | demande l'arrêt |
| `ShowEffect(id)` | `0x183C0EEB0` | réaffiche |
| `HideEffect(id)` | `0x183C0F080` | masque |
| `RestartEffect(id, pos, rot, colors, attach, stays)` | `0x183C0F250` | repositionne + rejoue |
| `ReplayEffect(id)` | `0x183C0F950` | rejoue |
| `ResolveReference(id)` | `0x183C0FB20` | retourne l'`ActiveVisualEffect` |
| `IsActiveEffect(id)` | contrat | handle vivant |
| `AssignArmyColors(vfx, colors)` | `0x183C0FC80` | applique les couleurs d'armée |
| `SetTimeScale(float)` | `ITimePresenter` | règle `_playrate` |

### 5.1 `AssignArmyColors`

Parcourt les `Renderer`/`VisualEffect` et applique les propriétés de couleur
d'armée (`CosmeticArmyColors`) ; utilisé pour les équipes et les cosmétiques.

---

## 6. `VisualEffectPool`

```csharp
public class VisualEffectPool : Pool<VisualEffect>
{
    protected override VisualEffect CreatePooledItem();
    protected override void OnTakeFromPool(VisualEffect obj);
    protected override void OnReleasedToPool(VisualEffect obj);
    protected override void OnDestroyPoolObject(VisualEffect obj);
}
```

Contrat : `Take(vfx)` retourne un `PoolObject<VisualEffect>` inactif ;
`Release()` le remet au pool. Un VFX **ne doit pas** être joué deux fois en
même temps avec le même `PoolObject`.

---

## 7. `LoopVFXHandle`

```csharp
public class LoopVFXHandle : IEventHandle, IDisposable
{
    public VisualEffectEventConfig LoopVFXConfig; // +0x10
    private List<int> _activeVisualEffects;       // +0x18
    private VisualEffectManager _depsVEM;         // +0x20
}
```

- `Start` joue les VFX et mémorise les handles ;
- `IsDone` est faux tant que le looping est actif ;
- `EndAndRelease` appelle `StopAndClearActiveVisualEffects()`.

C'est le handle utilisé par `EventHandleManager` pour les événements
`LoopEventData` (VFX qui durent).

---

## 8. Recette minimale

```csharp
int handle = deps.VisualEffectManager.PlayGlobalVisualEffect(
    vfxPrefab,
    position,
    rotation,
    armyColors,
    attachTo: null,
    worldPositionStays: true,
    onComplete: () => Debug.Log("VFX terminé"));

// plus tard
if (deps.VisualEffectManager.IsActiveEffect(handle))
    deps.VisualEffectManager.StopEffect(handle);
```

Pour un VFX **déjà présent** dans un prefab (émetteur local) :

```csharp
deps.VisualEffectManager.PlayLocalVisualEffect(vfx, armyColors);
```

---

## 9. Pièges

| Piège | Réalité |
|---|---|
| instancier `vfxPrefab` soi-même | passer par le pool |
| oublier `Release` | fuite de `PoolObject` |
| jouer un VFX sans `AssignArmyColors` | couleurs d'équipe fausses |
| `PlayGlobalVisualEffect` = fire-and-forget | le handle permet stop/restart |
| `IsFinished` = `time > durée` | dépend de `aliveParticleCount` |
| `PlayLocalVisualEffect` crée un handle | non, il ne pool pas |

## 10. Vérifications

```powershell
cd 'E:\Battle Aces (Beta)\work\serveur\analysis'
python -u il2cpp_disasm.py 0x183C0DCC0 0x183C0E4B0 0x183C0E800 0x183C0FBA0
python -u il2cpp_disasm.py 0x183C0E090 0x183C0D740 0x183C0DB50 0x183C0FC80
```

Voir aussi : [02_flux_execution.md](02_flux_execution.md),
[fonctions/02_visual_effect_manager.md](fonctions/02_visual_effect_manager.md).