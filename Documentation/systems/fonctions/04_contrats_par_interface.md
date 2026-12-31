# 04 — Contrats par interface

**Rôle** : comportement attendu de chaque interface et de `ResetMode`, avec les
systèmes concernés.

**Niveau** : **prouvé** (signatures + implémentations).

---

## 1. `IGameplaySystem`

```csharp
public interface IGameplaySystem
{
    void Reset(ResetMode resetMode);
}
```

- appelé **une fois** par `ResetSystems`, sur les 31 systèmes ;
- **doit** vider les caches et remettre les collections à zéro ;
- **ne doit pas** libérer la mémoire native réutilisée (sauf hard reset) ;
- certains systèmes **ignorent** le mode (voir tableau §5).

---

## 2. `IUpdateGameSystem`

```csharp
public interface IUpdateGameSystem : IGameplaySystem
{
    void Update();
}
```

- appelé **après** la présentation de la frame et les jobs ;
- ordre = ordre d'insertion dans `InitSystems` ;
- **ne doit pas** modifier `_gameplaySystems`.

Systèmes : `HealthSystem`, `FixedRotationSystem`, `LargeGroupAudioSystem`,
`DeathSpawnPrefabSystem`, `DynamicResolutionSystem`, `FrameRateLimiterSystem`,
`ProfilingSystem`.

---

## 3. `ILateUpdateGameSystem`

```csharp
public interface ILateUpdateGameSystem : IGameplaySystem
{
    void LateUpdate();
}
```

- appelé après `SelectionCircleSystem.UpdateSelectionAndPreviewCircleVisuals` ;
- **peut** être vide (`DirectionalSectorSystem`, `RepresentativeSystem`,
  `LargeGroupAudioSystem`).

Systèmes : `DirectionalSectorSystem`, `RepresentativeSystem`, `TimelineSystem`,
`TracerSystem`, `LightSystem`, `InstancedVFXSystem`, `LargeGroupAudioSystem`.

---

## 4. `IJobUpdate`

```csharp
public interface IJobUpdate : IGameplaySystem
{
    int MaxSteps { get; }
    void UpdateSteps(int stepIndex, int lastStep);
}
```

- la boucle est **externe par pas** ;
- `_maxJobSteps = max(MaxSteps)` sur **tous** les `IJobUpdate` ;
- un système avec `MaxSteps` plus petit reçoit des pas « vides » (`step >
  MaxSteps`) : il doit **retourner** sans rien faire.

Implémentations enregistrées : `DirectionalSectorSystem` (3 pas),
`UnitInterpolationSystem` (1 pas utile). Non enregistré : `DebugDrawSystem`.

---

## 5. `ResetMode`

```csharp
public enum ResetMode { SoftReset = 0, HardReset = 1 }
```

| Système | Lit le mode ? | Comportement |
|---|---|---|
| `MapSystem` | non | vide tout |
| `FundSystem` | non | vide le buffer |
| `SpawnWorkerSystem` | non | vide positions/couleurs |
| `ExpansionCreatedSystem` | non | vide les sets |
| `ActivationSystem` | non | vide le buffer |
| `HealthSystem` | non | vide les buffers |
| `UnitFadeSystem` | non | remet les fondus à 1 |
| `TechSystem` | non | réabonne `InitBuffer` |
| `SelectionCircleSystem` | non | vide le buffer |
| `KillStreakSystem` | non | vide les dictionnaires |
| `UnitInterpolationSystem` | non | libère les transforms |
| `TimeSystem` | non | vide les présentateurs |
| `TimelineSystem` | non | vide la liste |
| `RangePreviewSystem` | non | `CleanAllPreviews` |
| `BalanceOfPowerSystem` | **corps vide** | ne fait rien |
| `FixedRotationSystem` | non | vide la liste |
| `CapacitySystem` | non | vide la liste |
| `TracerSystem` | non | vide les listes |
| `LightSystem` | non | désactive les lumières |
| `InstancedVFXSystem` | non | vide et libère |
| `LargeGroupAudioSystem` | non | libère les owners |
| `EmoteSystem` | non | vide les états |
| `SpraySystem` | non | libère les sprays |
| `ConditionStatsTrackingSystem` | **oui** | soft = contexte seulement |
| `LightLimiterSystem` | non | vide les structures |
| `DeathSpawnPrefabSystem` | non | libère les prefabs |
| `DynamicResolutionSystem` | **corps vide** | ne fait rien |
| `PresentationLabelsSystem` | non | vide le cache |
| `FrameRateLimiterSystem` | non | réapplique les réglages |
| `DebugDrawSystem` | non | vide les popups |
| `ProfilingSystem` | **corps vide** | ne fait rien |

> **Seul** `ConditionStatsTrackingSystem` distingue réellement `SoftReset` et
> `HardReset`.

---

## 6. Interfaces de requête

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
    uint GetRepSituationHash(uint entityId, IReadOnlySimFrameComponentBuffers frame);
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

Ces interfaces sont exposées par `IGameDependenciesProvider` :
`RepresentativeQuery`, `DirectionalSectorQuery`.

---

## 7. Vérifications

```powershell
python -u _audit_roadmap_types.py Uncapped.Systems
```

Attendu : `0 absents` (les 4 interfaces + `ResetMode` sont cités).

---

## 8. Voir aussi

- [`../02_contrat_et_ordre.md`](../02_contrat_et_ordre.md)
- [`../07_pieges_et_limites.md`](../07_pieges_et_limites.md)