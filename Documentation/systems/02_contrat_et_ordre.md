# 02 — Contrat et ordre d'exécution

**Rôle** : décrire **exactement** le contrat des systèmes, l'ordre de création,
la boucle d'update et le reset, avec les preuves natives. C'est la fiche à lire
avant d'écrire un système ou de reproduire une partie.

Preuves : `RGameInstance.InitSystems` `0x183DE1510`,
`RGameInstance.ProcessUpdate` `0x183DE3A20`,
`RGameInstance.ProcessLateUpdate` `0x183DE3CC0`,
`RGameInstance.ResetSystems` `0x183DE2810`,
`RGameInstance.Init` `0x183DE1390`, `Dispose` `0x183DE2A30`,
`SetTimeScale` `0x183DE3A00`, `GetSystem<T>` `0x181583420`.

---

## 1. Le contrat

### 1.1 `IGameplaySystem`

```csharp
namespace Uncapped.Systems;

public interface IGameplaySystem
{
    void Reset(ResetMode resetMode);
}

public enum ResetMode { SoftReset = 0, HardReset = 1 }
```

**Tout** système enregistré implémente `IGameplaySystem`. C'est le seul membre
obligatoire.

### 1.2 Les trois dérivés

```csharp
public interface IUpdateGameSystem : IGameplaySystem
{
    void Update();                       // appelé une fois par ProcessUpdate
}

public interface ILateUpdateGameSystem : IGameplaySystem
{
    void LateUpdate();                   // appelé une fois par ProcessLateUpdate
}

public interface IJobUpdate : IGameplaySystem
{
    int MaxSteps { get; }                // nombre de sous-pas souhaités
    void UpdateSteps(int stepIndex, int lastStep);
}
```

### 1.3 Les interfaces de requête

```csharp
public interface IRepresentativeQuery
{
    bool IsRepresentative(IEventOwner eventOwner);
}

public interface IDirectionalSectorQuery
{
    float2   GetSectorCenter { get; }
    float2[] GetSectorDirections { get; }
    void AddGroupingFilter(IDirectionalSectorRequirement filter);
    void GetReps(uint unitType, ComponentBuffer<Rep> repsEntityId,
                 IntKey<Ability>[] requiredAbilities);
    uint GetSectorSituationHash(uint entityId, IReadOnlySimFrameComponentBuffers frame);
    uint GetSectorFilterHash(uint entityId);
    int GetSectorInfoStateCount(IDirectionalSectorRequirement filter,
                                int sector, out float2 avgPosition);
}

public interface IDirectionalSectorRequirement
{
    uint[] PossibleSituationHashs { get; }
    bool GetSituationHashForEntityInstance(
        Simulation sim, PresentationComponentBuffers presentationBuffers,
        Unit unit, uint entityId, out uint hash);
}
```

`IRepresentativeQuery` et `IDirectionalSectorQuery` sont exposés par
`IGameDependenciesProvider` : d'autres systèmes y accèdent sans connaître les
classes concrètes.

### 1.4 Qui implémente quoi (prouvé)

| Interface | Systèmes |
|---|---|
| `IUpdateGameSystem` | `DeathSpawnPrefabSystem`, `DynamicResolutionSystem`, `FixedRotationSystem`, `HealthSystem`, `LargeGroupAudioSystem`, `FrameRateLimiterSystem`, `ProfilingSystem` |
| `ILateUpdateGameSystem` | `DirectionalSectorSystem`, `InstancedVFXSystem`, `LargeGroupAudioSystem`, `LightSystem`, `RepresentativeSystem`, `TimelineSystem`, `TracerSystem` |
| `IJobUpdate` | `DirectionalSectorSystem`, `UnitInterpolationSystem`, `DebugDrawSystem` |
| `IGameplaySystem` seul | les 18 autres (pilotés par événements) |

> `LargeGroupAudioSystem` implémente **les deux** : il présente en `Update` et
> en `LateUpdate`.

---

## 2. `RGameInstance` : champs et offsets

| Offset | Champ | Type |
|---:|---|---|
| `+0x10` | `Simulation` | `Simulation` |
| `+0x18` | `ServerManager` | `ServiceManager` |
| `+0x20` | `UnitManager` | `UnitManager` |
| `+0x28` | `MapSystem` | `MapSystem` |
| `+0x30` | `TechSystem` | `TechSystem` |
| `+0x38` | `_selectionCircleSystem` | `SelectionCircleSystem` |
| `+0x40` | `KillStreakSystem` | `KillStreakSystem` |
| `+0x48` | `SpraySystem` | `SpraySystem` |
| `+0x50` | `EmoteSystem` | `EmoteSystem` |
| `+0x58` | `_rangePreviewSystem` | `RangePreviewSystem` |
| `+0x60` | `_unitInterpolationSystem` | `UnitInterpolationSystem` |
| `+0x68` | `DirectionalSectorSystem` | `DirectionalSectorSystem` |
| `+0x70` | `RepresentativeSystem` | `RepresentativeSystem` |
| `+0x78` | `_framerateLimiterSystem` | `FrameRateLimiterSystem` |
| `+0x80` | `_simFrames` | `IReadOnlySimFrameCollection` |
| `+0x88` | `_gameplaySystems` | `List<IGameplaySystem>` |
| `+0x90` | `_jobUpdateSteps` | `IJobUpdate[]` |
| `+0x98` | `_maxJobSteps` | `int` |
| `+0xA0` | `_updateSystems` | `IUpdateGameSystem[]` |
| `+0xA8` | `_lateUpdateSystems` | `ILateUpdateGameSystem[]` |
| `+0xB0` | `_presentationTime` | `PresentationTime` |

`RGameInstance` implémente `ISystemAccessor` : `GetSystem<T>()` parcourt
`_gameplaySystems` et renvoie le **premier** élément qui est `T`.

---

## 3. `Init` — `0x183DE1390`

```csharp
public void Init(UnitManager unitManager, Simulation simulation,
                 ServiceManager serverManager)
{
    UnitManager   = unitManager;                 // +0x20
    Simulation    = simulation;                  // +0x10
    ServerManager = serverManager;               // +0x18
    _simFrames    = simulation.SimFrames;        // +0x80  (Simulation +0x148)
}
```

Prouvé : trois stores `[r11+0x10/0x18/0x20]` et la lecture de `[simulation+0x148]`.

---

## 4. `InitSystems` — `0x183DE1510`

### 4.1 Algorithme

```csharp
public void InitSystems(IGameDependenciesProvider deps)
{
    _gameplaySystems = new List<IGameplaySystem>(capacity: 32);

    // 31 constructions, dans l'ordre exact du tableau §4.2
    DirectionalSectorSystem = new DirectionalSectorSystem(deps);  _gameplaySystems.Add(...);
    RepresentativeSystem    = new RepresentativeSystem(deps);     _gameplaySystems.Add(...);
    MapSystem               = new MapSystem(deps);                _gameplaySystems.Add(...);
    // ... (voir tableau)
    FrameRateLimiterSystem  = new FrameRateLimiterSystem(deps);   _gameplaySystems.Add(...);

    var jobUpdates = _gameplaySystems.OfType<IJobUpdate>();
    _jobUpdateSteps = jobUpdates.OrderBy(x => x.MaxSteps).ToArray();  // +0x90
    _maxJobSteps    = jobUpdates.Select(x => x.MaxSteps).Max();       // +0x98

    _updateSystems     = _gameplaySystems.OfType<IUpdateGameSystem>().ToArray();     // +0xA0
    _lateUpdateSystems = _gameplaySystems.OfType<ILateUpdateGameSystem>().ToArray(); // +0xA8
}
```

**Preuves** :

- `Enumerable.OfType<IJobUpdate>` `0x181416770` sur `[_gameplaySystems]` ;
- lambda `RGameInstance+<>c.<InitSystems>b__59_0(IJobUpdate)` `0x183DE4080`
  qui renvoie `IJobUpdate.MaxSteps` ;
- `ActiveLinqExtensions.Max<int,...>` `0x1813A2650` → store `[+0x98]` ;
- `_jobUpdateSteps` (`+0x90`) construit par `ToArray` juste avant ;
- `OfType<IUpdateGameSystem>` puis `OfType<ILateUpdateGameSystem>` pour `+0xA0`
  et `+0xA8`.

> **Conséquence importante** : `OfType` **conserve l'ordre** de
> `_gameplaySystems`. L'ordre d'exécution est donc exactement l'ordre
> d'insertion du tableau §4.2, filtré par interface.

### 4.2 Ordre de construction (prouvé)

| # | Système | Constructeur (VA) | Champ dédié |
|---:|---|---:|---|
| 1 | `DirectionalSectorSystem` | `0x183C1AB10` | `+0x68` |
| 2 | `RepresentativeSystem` | `0x183C46190` | `+0x70` |
| 3 | `MapSystem` | `0x183C36540` | `+0x28` |
| 4 | `FundSystem` | `0x183C252C0` | — |
| 5 | `SpawnWorkerSystem` | `0x183C4B8E0` | — |
| 6 | `ExpansionCreatedSystem` | `0x183C235A0` | — |
| 7 | `ActivationSystem` | `0x183C11B40` | — |
| 8 | `HealthSystem` | `0x183C25D30` | — |
| 9 | `UnitFadeSystem` | `0x183C51CC0` | — |
| 10 | `TechSystem` | `0x183C4EB40` | `+0x30` |
| 11 | `SelectionCircleSystem` | `0x183C49CA0` | `+0x38` |
| 12 | `KillStreakSystem` | `0x183C2DB70` | `+0x40` |
| 13 | `UnitInterpolationSystem` | `0x183C53100` | `+0x60` |
| 14 | `TimeSystem` | `0x183C50E90` | — |
| 15 | `TimelineSystem` | `0x183C50350` | — |
| 16 | `RangePreviewSystem` | `0x183C40940` | `+0x58` |
| 17 | `BalanceOfPowerSystem` | `0x183C12B30` | — |
| 18 | `FixedRotationSystem` | `0x183C24440` | — |
| 19 | `CapacitySystem` | `0x183C13910` | — |
| 20 | `TracerSystem` | `0x183C5E090` | — |
| 21 | `LightSystem` | `0x183C35650` | — |
| 22 | `InstancedVFXSystem` | `0x183C28130` | — |
| 23 | `LargeGroupAudioSystem` | `0x183C2EB60` | — |
| 24 | `EmoteSystem` | `0x183C220E0` | `+0x50` |
| 25 | `SpraySystem` | `0x183C4D230` | `+0x48` |
| 26 | `ConditionStatsTrackingSystem` | `0x183C140D0` | — |
| 27 | `LightLimiterSystem` | `0x183C32DE0` | — |
| 28 | `DeathSpawnPrefabSystem` | `0x183C17480` | — |
| 29 | `DynamicResolutionSystem` | `0x183C21970` | — |
| 30 | `PresentationLabelsSystem` | `0x183C39DA0` | — |
| 31 | `FrameRateLimiterSystem` | `0x183C248B0` | `+0x78` |

### 4.3 Tableaux d'exécution résultants

| Tableau | Contenu (dans l'ordre d'insertion) |
|---|---|
| `_updateSystems` | `HealthSystem`, `FixedRotationSystem`, `LargeGroupAudioSystem`, `DeathSpawnPrefabSystem`, `DynamicResolutionSystem`, `FrameRateLimiterSystem` |
| `_lateUpdateSystems` | `DirectionalSectorSystem`, `RepresentativeSystem`, `TimelineSystem`, `TracerSystem`, `LightSystem`, `InstancedVFXSystem`, `LargeGroupAudioSystem` |
| `_jobUpdateSteps` | `DirectionalSectorSystem`, `UnitInterpolationSystem` (triés par `MaxSteps`) |
| `_gameplaySystems` | les 31, dans l'ordre ci-dessus |

> `ProfilingSystem` et `DebugDrawSystem` **ne sont pas** dans ces tableaux :
> `InitSystems` ne les construit pas.

---

## 5. `ProcessUpdate` — `0x183DE3A20`

```csharp
public void ProcessUpdate()
{
    float dt = Time.deltaTime;                 // appel sans argument, retour float
    PresentationTime t = _presentationTime;    // +0xB0

    t.DeltaUnmodified = dt;                    // +0x20
    t.Delta           = dt * t.TimeScale;      // +0x1C
    t.NowUnmodified  += dt;                    // +0x18
    t.Now            += t.Delta;               // +0x14

    ServerManager.GameServer.ProcessUpdate();  // [SM+0x18], vtable +0x228
    ServerManager.FrontServer.ProcessUpdate(); // [SM+0x10], vtable +0x228

    Simulation.PresentAvailableSimFrame();     // 0x183E65C70

    for (int step = 0; step < _maxJobSteps; step++)
    {
        for (int i = 0; i < _jobUpdateSteps.Length; i++)
            _jobUpdateSteps[i].UpdateSteps(step, _maxJobSteps - 1);
        JobHandle.ScheduleBatchedJobs();       // 0x18501C230
    }

    for (int i = 0; i < _updateSystems.Length; i++)
        _updateSystems[i].Update();
}
```

### 5.1 Détail du temps

`PresentationTime` (offsets prouvés dans `PresentationTime.cs`) :

| Offset | Champ | Sens |
|---:|---|---|
| `+0x10` | `TimeScale` | facteur appliqué au delta |
| `+0x14` | `Now` | temps présenté, mis à l'échelle |
| `+0x18` | `NowUnmodified` | temps réel cumulé |
| `+0x1C` | `Delta` | delta présenté (`dt * TimeScale`) |
| `+0x20` | `DeltaUnmodified` | delta brut |

L'ordre des opérations est prouvé par la séquence
`movss [rbx+0x20]` → `mulss` → `addss` → stores.

### 5.2 Ordre des deux services

Le code charge d'abord `ServiceManager+0x18` (`GameServer`), puis
`ServiceManager+0x10` (`FrontServer`).

**Prouvé à l'exécution** (Frida, `ba_vtable.js`, journal
`serveur/frontemu/frida_vtable3.log`) : le slot vtable `+0x228` des deux classes
contient exactement le pointeur de code de `ProcessUpdate` :

| Classe | Pointeur à `klass+0x228` | Attendu |
|---|---|---|
| `FrontServerIntegration` | `base+0x3E38240` | `FrontServerIntegration.ProcessUpdate` |
| `GameServerIntegration` | `base+0x3E4E020` | `GameServerIntegration.ProcessUpdate` |

Les méthodes concurrentes sont à d'autres slots (`CleanupServiceConnection`
`+0x1E8`, `ProcessRequestStream` `+0x238`, `HandleApplicationQuit` `+0x218`),
donc le slot `+0x228` **est** `ProcessUpdate`.

### 5.3 Boucle de jobs

Point contre-intuitif **prouvé** : la boucle **externe** est le numéro de pas,
la boucle **interne** est la liste des systèmes. Autrement dit :

```text
step 0 : DirectionalSector.UpdateSteps(0, max-1) ; UnitInterpolation.UpdateSteps(0, max-1) ; Schedule
step 1 : DirectionalSector.UpdateSteps(1, max-1) ; UnitInterpolation.UpdateSteps(1, max-1) ; Schedule
...
```

`ScheduleBatchedJobs()` est appelé **après chaque pas**, pas une fois à la fin.

### 5.4 Pas de `Update` si la partie n'est pas active ?

Aucune garde n'est visible dans `ProcessUpdate` : c'est l'appelant
(`RGameInstance.ProcessUpdate` est lui-même appelé par la présentation) qui
décide. Voir [`05_contraintes.md`](05_contraintes.md).

---

## 6. `ProcessLateUpdate` — `0x183DE3CC0`

```csharp
public void ProcessLateUpdate()
{
    if (_selectionCircleSystem != null)                       // +0x38
        _selectionCircleSystem.UpdateSelectionAndPreviewCircleVisuals();

    for (int i = 0; i < _lateUpdateSystems.Length; i++)
        _lateUpdateSystems[i].LateUpdate();
}
```

`UpdateSelectionAndPreviewCircleVisuals` = `0x183C4A970`. C'est le **seul**
système appelé hors de la boucle d'interface : il est traité en premier, avant
tous les `ILateUpdateGameSystem`.

---

## 7. `ResetSystems` — `0x183DE2810`

```csharp
public void ResetSystems(ResetMode resetMode)
{
    foreach (IGameplaySystem system in _gameplaySystems)      // +0x88
        system.Reset(resetMode);

    UnitManager.Reset();                                      // 0x183C05BC0
}
```

- l'itération utilise l'énumérateur de `List<T>` (`0x182E77FC0`) ;
- `UnitManager.Reset()` est appelé **après** les systèmes, sans paramètre ;
- `Reset` est appelé sur les **31** systèmes, pas seulement sur ceux qui sont
  dans `_updateSystems`.

**Sémantique du mode** : `SoftReset` et `HardReset` sont passés tels quels.
Chaque fiche système précise ce que le système fait de ce paramètre ; quand il
l'ignore, c'est indiqué « ne lit pas le mode ».

---

## 8. `Dispose` — `0x183DE2A30`

Ordre prouvé :

```csharp
public void Dispose()
{
    if (Simulation != null)                     // +0x10
    {
        foreach (var x in Simulation.<liste +0xD0>) x.Dispose();
        Simulation.SimFrames.DisposeFrames();   // +0x148
        Simulation.<objet +0x160>.Dispose();    // vtable +0x188
    }

    _unitInterpolationSystem?.Dispose();        // +0x60, 0x183C53B40
    _directionalSectorSystem?.Dispose();        // +0x68, désabonne FrameUpdatedEvent
}
```

> Le `Dispose` de `DirectionalSectorSystem` est **inliné** dans
> `RGameInstance.Dispose` : désabonnement `FrameUpdatedEvent` + libération de
> ses collections internes (`+0x58`, `+0x78`, `+0x90`, `+0x98`).

---

## 9. `SetTimeScale` — `0x183DE3A00`

```csharp
public void SetTimeScale(float scale)
{
    _presentationTime.TimeScale = scale;        // +0xB0 -> +0x10
}
```

Aucune propagation directe : ce sont les `ITimePresenter` enregistrés dans
`TimeSystem` qui sont notifiés par `GameSpeedChangedSignal` (voir
[`services/14_timesystem.md`](services/14_timesystem.md)).

---

## 10. `GetSystem<T>` — `0x181583420`

```csharp
T ISystemAccessor.GetSystem<T>()
{
    foreach (IGameplaySystem s in _gameplaySystems)
        if (s is T t) return t;
    return default;   // ou throw selon le contrat appelant
}
```

Prouvé : le prédicat `<>c__57<T>.<GetSystem>b__57_0` teste `x is T` ; la boucle
parcourt `[_gameplaySystems]` (`+0x88`).

**Conséquence** : `GetSystem<T>` est en O(n) et renvoie la **première**
implémentation ; deux systèmes ne doivent pas partager la même interface de
requête sans conséquence (voir `IRepresentativeQuery`).

---

## 11. Cycle de vie complet

```text
[1] RGameSingleton crée RGameInstance
[2] Init(unitManager, simulation, serverManager)
[3] InitSystems(deps)            -> 31 systemes + 4 tableaux
[4] Simulation.CreateGame(...)   -> GameCreatedEvent
[5] par frame :
      ProcessUpdate   (temps, services, frame sim, jobs, Update)
      ProcessLateUpdate (cercles, LateUpdate)
[6] ResetSystems(mode)           -> Reset de tous + UnitManager.Reset()
[7] Dispose()                    -> frames sim, interpolation, secteur
```

---

## 12. Pièges

| Piège | Réalité |
|---|---|
| « tous les systèmes tournent dans `Update` » | 18 n'ont **que** `Reset` |
| « `Update` est appelé avant les jobs » | les jobs tournent **avant** `_updateSystems` |
| « les jobs itèrent les systèmes en externe » | c'est l'inverse : pas externe, systèmes internes |
| « `Reset` n'est appelé que sur les systèmes actifs » | il est appelé sur les 31 |
| « `SetTimeScale` notifie les présentateurs » | il écrit seulement `PresentationTime.TimeScale` |
| « `GetSystem<T>` est O(1) » | parcours linéaire, premier match |
| « l'ordre d'update est alphabétique » | c'est l'ordre d'insertion de `InitSystems` |

---

## 13. Vérifications

```powershell
cd 'E:\Battle Aces (Beta)\work\serveur\analysis'
python -u il2cpp_disasm.py 0x183DE1510 0x183DE3A20 0x183DE3CC0 0x183DE2810
python -u il2cpp_disasm.py 0x183DE4080 0x183DE3A00 0x181583420
python -u _method_index.py RGameInstance.
```

Attendu : 31 `call ...System(IGameDependenciesProvider)`, la boucle
`step`/`system`, `UnitManager.Reset`, `PresentationTime+0x10`.

Voir aussi : [`fonctions/01_initsystems.md`](fonctions/01_initsystems.md),
[`fonctions/02_boucles.md`](fonctions/02_boucles.md).