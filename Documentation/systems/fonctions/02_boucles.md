# 02 — Boucles et cycle de vie

**Rôle** : comportement exact de `ProcessUpdate`, `ProcessLateUpdate`,
`ResetSystems`, `Dispose`.

**Niveau** : **prouvé**.

---

## 1. `ProcessUpdate` — `0x183DE3A20`

```csharp
public void ProcessUpdate()
{
    float dt = Time.deltaTime;                  // appel sans argument, retour float

    PresentationTime t = _presentationTime;     // +0xB0
    t.DeltaUnmodified = dt;                     // +0x20
    t.Delta           = dt * t.TimeScale;       // +0x1C
    t.NowUnmodified  += dt;                     // +0x18
    t.Now            += t.Delta;                // +0x14

    ServerManager.GameServer.ProcessUpdate();   // [SM+0x18], vtable +0x228
    ServerManager.FrontServer.ProcessUpdate();  // [SM+0x10], vtable +0x228

    Simulation.PresentAvailableSimFrame();      // 0x183E65C70

    for (int step = 0; step < _maxJobSteps; step++)
    {
        for (int i = 0; i < _jobUpdateSteps.Length; i++)
            _jobUpdateSteps[i].UpdateSteps(step, _maxJobSteps - 1);
        JobHandle.ScheduleBatchedJobs();        // 0x18501C230
    }

    for (int i = 0; i < _updateSystems.Length; i++)
        _updateSystems[i].Update();
}
```

### 1.1 Détail du temps

Prouvé par l'ordre des instructions `movss [rbx+0x20]` → `mulss` → `addss` →
stores.

| Offset | Champ | Formule |
|---:|---|---|
| `+0x10` | `TimeScale` | réglé par `RGameInstance.SetTimeScale` |
| `+0x14` | `Now` | `+= Delta` |
| `+0x18` | `NowUnmodified` | `+= dt` |
| `+0x1C` | `Delta` | `dt * TimeScale` |
| `+0x20` | `DeltaUnmodified` | `dt` |

### 1.2 Deux appels de service

`GameServer` puis `FrontServer`. Les deux méthodes existent avec la signature
`void ProcessUpdate()` (`0x183E4E020`, `0x183E38240`). **Prouvé à l'exécution** :
le pointeur de code lu à `klass+0x228` vaut exactement `base+0x3E4E020`
(`GameServerIntegration`) et `base+0x3E38240` (`FrontServerIntegration`) —
voir `serveur/frontemu/frida_vtable3.log`.

### 1.3 Boucle de jobs

- **externe** : `step` de `0` à `_maxJobSteps - 1` ;
- **interne** : `_jobUpdateSteps` ;
- `UpdateSteps(step, _maxJobSteps - 1)` ;
- `ScheduleBatchedJobs()` **après chaque pas**.

### 1.4 `_updateSystems`

Ordre d'insertion filtré par `IUpdateGameSystem` : `HealthSystem`,
`FixedRotationSystem`, `LargeGroupAudioSystem`, `DeathSpawnPrefabSystem`,
`DynamicResolutionSystem`, `FrameRateLimiterSystem`.

---

## 2. `ProcessLateUpdate` — `0x183DE3CC0`

```csharp
public void ProcessLateUpdate()
{
    if (_selectionCircleSystem != null)                 // +0x38
        _selectionCircleSystem.UpdateSelectionAndPreviewCircleVisuals();  // 0x183C4A970

    for (int i = 0; i < _lateUpdateSystems.Length; i++)
        _lateUpdateSystems[i].LateUpdate();
}
```

Ordre : `DirectionalSectorSystem`, `RepresentativeSystem`, `TimelineSystem`,
`TracerSystem`, `LightSystem`, `InstancedVFXSystem`, `LargeGroupAudioSystem`
(dont le `LateUpdate` est vide).

---

## 3. `ResetSystems` — `0x183DE2810`

```csharp
public void ResetSystems(ResetMode resetMode)
{
    foreach (IGameplaySystem system in _gameplaySystems)   // +0x88
        system.Reset(resetMode);

    UnitManager.Reset();                                   // 0x183C05BC0
}
```

- énumération via `List<T>.Enumerator` (`0x182E77FC0`) ;
- `Reset` appelé sur les **31**, pas seulement sur les actifs ;
- `UnitManager.Reset()` **après**.

---

## 4. `Dispose` — `0x183DE2A30`

```csharp
public void Dispose()
{
    if (Simulation != null)                       // +0x10
    {
        foreach (var x in Simulation.<liste +0xD0>) x.Dispose();
        Simulation.SimFrames.DisposeFrames();     // +0x148
        Simulation.<objet +0x160>.Dispose();      // vtable +0x188
    }

    _unitInterpolationSystem?.Dispose();          // +0x60, 0x183C53B40
    _directionalSectorSystem?.Dispose();          // +0x68, inliné :
                                                  //   - FrameUpdatedEvent
                                                  //   - collections +0x58/+0x78/+0x90/+0x98
}
```

---

## 5. Tableau des no-ops prouvés

| Méthode | VA | Statut |
|---|---:|---|
| `DirectionalSectorSystem.LateUpdate` | `0x186AF170` | vide |
| `RepresentativeSystem.LateUpdate` | `0x186AF170` | vide |
| `LargeGroupAudioSystem.LateUpdate` | `0x186AF170` | vide |
| `BalanceOfPowerSystem.Reset` | `0x186AF170` | vide |
| `DynamicResolutionSystem.Reset` | `0x186AF170` | vide |
| `ProfilingSystem.Reset` | `0x186AF170` | vide |

**Conséquence** : `BalanceOfPowerSystem` ne réarme pas ses alertes ;
`DynamicResolutionSystem` garde son état entre parties.

---

## 6. Vérifications

```powershell
python -u il2cpp_disasm.py 0x183DE3A20 0x183DE3CC0 0x183DE2810 0x183DE2A30
```

---

## 7. Voir aussi

- [`../02_contrat_et_ordre.md`](../02_contrat_et_ordre.md)