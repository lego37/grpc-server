# 01 — `RGameInstance.InitSystems`

**VA** : `0x183DE1510` (RVA `3de1510`), taille max `0x1300`.
**Niveau** : **prouvé**.

---

## 1. Signature

```csharp
public void InitSystems(IGameDependenciesProvider deps);
```

Appelé une fois par instance de partie, après `Init(...)`.

---

## 2. Algorithme

```csharp
public void InitSystems(IGameDependenciesProvider deps)
{
    // 1. liste
    _gameplaySystems = new List<IGameplaySystem>(32);

    // 2. 31 constructions dans l'ordre exact
    DirectionalSectorSystem = new DirectionalSectorSystem(deps);
    _gameplaySystems.Add(DirectionalSectorSystem);

    RepresentativeSystem = new RepresentativeSystem(deps);
    _gameplaySystems.Add(RepresentativeSystem);

    MapSystem = new MapSystem(deps);
    _gameplaySystems.Add(MapSystem);

    _gameplaySystems.Add(new FundSystem(deps));
    _gameplaySystems.Add(new SpawnWorkerSystem(deps));
    _gameplaySystems.Add(new ExpansionCreatedSystem(deps));
    _gameplaySystems.Add(new ActivationSystem(deps));
    _gameplaySystems.Add(new HealthSystem(deps));
    _gameplaySystems.Add(new UnitFadeSystem(deps));

    TechSystem = new TechSystem(deps);
    _gameplaySystems.Add(TechSystem);

    _selectionCircleSystem = new SelectionCircleSystem(deps);
    _gameplaySystems.Add(_selectionCircleSystem);

    KillStreakSystem = new KillStreakSystem(deps);
    _gameplaySystems.Add(KillStreakSystem);

    _unitInterpolationSystem = new UnitInterpolationSystem(deps);
    _gameplaySystems.Add(_unitInterpolationSystem);

    _gameplaySystems.Add(new TimeSystem(deps));
    _gameplaySystems.Add(new TimelineSystem(deps));

    _rangePreviewSystem = new RangePreviewSystem(deps);
    _gameplaySystems.Add(_rangePreviewSystem);

    _gameplaySystems.Add(new BalanceOfPowerSystem(deps));
    _gameplaySystems.Add(new FixedRotationSystem(deps));
    _gameplaySystems.Add(new CapacitySystem(deps));
    _gameplaySystems.Add(new TracerSystem(deps));
    _gameplaySystems.Add(new LightSystem(deps));
    _gameplaySystems.Add(new InstancedVFXSystem(deps));
    _gameplaySystems.Add(new LargeGroupAudioSystem(deps));

    EmoteSystem = new EmoteSystem(deps);
    _gameplaySystems.Add(EmoteSystem);

    SpraySystem = new SpraySystem(deps);
    _gameplaySystems.Add(SpraySystem);

    _gameplaySystems.Add(new ConditionStatsTrackingSystem(deps));
    _gameplaySystems.Add(new LightLimiterSystem(deps));
    _gameplaySystems.Add(new DeathSpawnPrefabSystem(deps));
    _gameplaySystems.Add(new DynamicResolutionSystem(deps));
    _gameplaySystems.Add(new PresentationLabelsSystem(deps));

    _framerateLimiterSystem = new FrameRateLimiterSystem(deps);
    _gameplaySystems.Add(_framerateLimiterSystem);

    // 3. tableaux filtrés
    var jobs = _gameplaySystems.OfType<IJobUpdate>();
    _jobUpdateSteps = jobs.OrderBy(x => x.MaxSteps).ToArray();     // +0x90
    _maxJobSteps    = jobs.Select(x => x.MaxSteps).Max();          // +0x98

    _updateSystems     = _gameplaySystems.OfType<IUpdateGameSystem>().ToArray();     // +0xA0
    _lateUpdateSystems = _gameplaySystems.OfType<ILateUpdateGameSystem>().ToArray(); // +0xA8
}
```

---

## 3. Preuves

| Étape | Preuve |
|---|---|
| `List<IGameplaySystem>` allouée | `TypeInfo:List<IGameplaySystem>` en tête |
| 31 constructeurs | 31 `call ...System(IGameDependenciesProvider)` |
| champs dédiés | stores `[r14+0x28]` … `[r14+0x78]` |
| `OfType<IJobUpdate>` | `0x181416770` + `TypeInfo:IJobUpdate` |
| tri par `MaxSteps` | `ToRefLinq` (`0x1814E77C0`) + `Select` (`0x1814E4F60`) |
| `_maxJobSteps` | `ActiveLinqExtensions.Max` (`0x1813A2650`) → `[r14+0x98]` |
| `OfType<IUpdateGameSystem>` | `0x181416770` + `TypeInfo:IUpdateGameSystem` |
| `OfType<ILateUpdateGameSystem>` | `0x181416770` + `TypeInfo:ILateUpdateGameSystem` |

---

## 4. Pièges

| Piège | Réalité |
|---|---|
| croire que l'ordre des `TypeInfo` en tête est l'ordre de construction | non : ce sont les init de types ; l'ordre réel est celui des `call ...System(...)` |
| croire que `_jobUpdateSteps` est trié par ordre d'ajout | il est trié par `MaxSteps` |
| croire que `MaxSteps` est une constante par système | c'est le **max global** qui pilote la boucle |
| oublier `_gameplaySystems.Add` | beaucoup de systèmes n'ont pas de champ dédié ; seul `Add` les référence |

---

## 5. Vérification

```powershell
python -u il2cpp_disasm.py 0x183DE1510 > _dis_sys_init.txt
python -u -c "
t=open('_dis_sys_init.u8.txt',encoding='utf-8').read().splitlines()
print(sum(1 for l in t if 'System(IGameDependenciesProvider)' in l and 'call' in l))
"
```

Attendu : `31`.

---

## 6. Voir aussi

- [`../02_contrat_et_ordre.md`](../02_contrat_et_ordre.md) §4
- [`02_boucles.md`](02_boucles.md)