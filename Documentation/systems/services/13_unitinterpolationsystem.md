# 13 — `UnitInterpolationSystem`

**Identité** : `Uncapped.Systems.UnitInterpolationSystem`, `RGame`,
`DiffableCs/RGame/Uncapped/Systems/UnitInterpolationSystem.cs`.
**Niveau** : **prouvé**.

**Interfaces** : `IGameplaySystem`, `IJobUpdate`, `IDisposable`.

**Adresses** : constructeur `0x183C53100`, `InitNativeMemory` `0x183C53590`,
`Dispose` `0x183C53B40`, `Reset` `0x183C53FC0`,
`ProcessSimulationUpdate` `0x183C56150`, `StartSimFrameUnitJobs` `0x183C54E10`,
`UpdateSteps` `0x183C56300`, `EnsureJobsComplete` `0x183C56040`,
`UnitManager_UnitsInitialized` `0x183C54830`,
`UnitManager_UnitsReleased` `0x183C54AC0`.

**État** : **complet**.

---

## 1. Rôle et frontière

C'est le système qui **lisse le rendu entre deux frames de simulation** :
positions, rotations, et orientation des tourelles (standard et visuelles). Il
tourne en jobs Burst sur `TransformAccessArray`.

Il **possède** : tous les buffers natifs (`_from*`, `_to*`, `_interpolated*`,
`StandardTurretsBuffer`, `VisualTurretBuffers`), le calcul d'angle.
Il **ne possède pas** : la simulation (positions/rotations source), les transforms
eux-mêmes (fournis par `Unit`).

---

## 2. Cartographie

### 2.1 Champs principaux

| Offset | Champ | Type |
|---:|---|---|
| `+0x10` | `_interpolatedPositions` | `NativeSparseDataSet<Vector3>` |
| `+0x18` | `_presentationComponentBuffers` | `PresentationComponentBuffers` |
| `+0x20` | `_trackedUnitTransformEntities` | `NativeEntityIdSet` |
| `+0x28` | `_unitTransformAccessArray` | `TransformAccessArray` |
| `+0x30` | `_fromPositionsBuffer` | `NativeArray<Vector3>` |
| `+0x40` | `_fromRotationsBuffer` | `NativeArray<Quaternion>` |
| `+0x50` | `_toPositionsBuffer` | `NativeArray<Vector3>` |
| `+0x60` | `_toRotationsBuffer` | `NativeArray<Quaternion>` |
| `+0x70` | `_interpolatedPositionsBuffer` | `NativeArray<Vector3>` |
| `+0x80` | `_interpolatedRotationsBuffer` | `NativeArray<Quaternion>` |
| `+0x90` | `_turretEntityRemoveLookup` | `NativeEntityIdSet` |
| `+0x98` | `_simUnitJobs` | `JobHandle` |
| `+0xA8` | `_simAimingJobs` | `JobHandle` |
| `+0xB8` | `_simVisualTurretJobs` | `JobHandle` |
| `+0xC8` | `_typeToUnitRadiusMap` | `NativeHashMap<uint, float>` |
| `+0xD0` | `_standardTurretsBuffer` | `StandardTurretsBuffer` |
| `+0xD8` | `_visualTurretBuffers` | `VisualTurretBuffers` |
| `+0xE0` | `_simulation` | `Simulation` |
| `+0xE8` | `_unitManager` | `UnitManager` |
| `+0xF0` | `_presentationTime` | `IPresentationTime` |
| `+0xF8` | `_serverManager` | `ServiceManager` |
| `+0x100` | `_interpolationStartTime` | `float` |
| `+0x104` | `_memoryIsInitialized` | `bool` |

Constantes : `ParallelForLoad = 256`, `TargetTransformJobs = 4`.

### 2.2 Jobs (Burst)

Le fichier contient **14 jobs** `[BurstCompile]`, dont :

| Job | Type | Rôle |
|---|---|---|
| `InterpolatePositionJob` | `IJobParallelFor` | `lerp(from, to, t)` de positions |
| `InterpolateRotationJob` | `IJobParallelFor` | `slerp` de rotations |
| `InterpolateAngleJob` | `IJobParallelFor` | interpolation d'angles avec wrap |
| `InterpolateVerticalAngleAndRotation` | `IJobParallelFor` | interpole l'angle vertical et la rotation ensemble |
| `ExtractRotationAngleWithFallbackJob` | `IJobParallelFor` | extrait un angle, avec valeur de repli si l'entité manque |
| `ConstructTurretLocalRotationJob` | `IJobParallelFor` | reconstruit la rotation locale d'une tourelle |
| `WriteToTransformsJob` | `IJobParallelForTransform` | écrit positions/rotations |
| `WriteTransformsLocalRotationJob` | `IJobParallelForTransform` | écrit rotations locales |
| `ExtractRotationAngleJob` | `IJobParallelFor` | quaternion → angle |
| `ComputeVisualTurretIdleRotationsJob` | `IJobParallelFor` | rotation de repos des tourelles |
| `ComputeVisualTurretTargetAnglesJob` | `IJobParallelFor` | angles cibles |
| `InterpolateVisualTurretAnglesJob` | `IJobParallelFor` | lissage tourelle |
| `PopulateAimFromPositionsJob` | `IJobParallelForTransform` | origine du tir |
| `PopulateTargetAimPositionsJob` | `IJobParallelFor` | point visé (avec `TypeToUnitRadiusMap`) |
| `CopyArrayJob` | `IJob` | copie de tableau |
| `SortBufferJob` / `SortBufferWithFallbackValuesJob` | `IJob` | tri des entités suivies |

### 2.3 Sous-buffers

| Type | Rôle |
|---|---|
| `StandardTurretsBuffer` | tourelles « standard » (rotation locale, angle vertical) |
| `VisualTurretBuffers` | tourelles visuelles (rotation monde, idle) |
| `StandardTurretData` | `UsesHorizontalAim`, `UsesVerticalAim`, `VerticalRotationSpeed`, `InitialLocalRotation` |
| `VisualTurretData` | `UsesVerticalAim`, `HalfAngle`, `HalfCos`, `RotationSpeed`, rotations initiales |
| `TargetData` | `ValidTarget`, `TargetPosition` |

---

## 3. Flux d'exécution

### 3.1 Constructeur — `0x183C53100`

```text
UnitInterpolationSystem(deps):
    _simulation    = deps.Simulation
    _unitManager   = deps.UnitManager
    _presentationTime = deps.PresentationTime
    _serverManager = deps.ServiceManager
    _standardTurretsBuffer = new StandardTurretsBuffer()
    _visualTurretBuffers   = new VisualTurretBuffers()
    _unitManager.UnitsInitialized += UnitManager_UnitsInitialized
    _unitManager.UnitsReleased    += UnitManager_UnitsReleased
    _simulation.FrameUpdatedEvent += <ctor>b__30_0   // force EnsureJobsComplete
    InitNativeMemory();
```

`InitNativeMemory` (`0x183C53590`) alloue les `NativeArray`/`NativeSparseSet`,
le `TransformAccessArray` (`Allocate(ParallelForLoad, TargetTransformJobs, ...)`)
et appelle `InitBuffers()` des deux buffers de tourelles.

### 3.2 `ProcessSimulationUpdate` — `0x183C56150`

Appelé quand une nouvelle frame de simulation est disponible :

```text
ProcessSimulationUpdate():
    EnsureJobsComplete()
    _simAimingJobs      = _standardTurretsBuffer.StartSimFrameJobs(frame, dt, radiusMap, dep)
    _simVisualTurretJobs = _visualTurretBuffers.StartSimFrameJobs(frame, dt, radiusMap, dep)
    StartSimFrameUnitJobs()
```

`StartSimFrameUnitJobs` (`0x183C54E10`) remplit `_from*`/`_to*` depuis
`IReadOnlyNativeSparseDataSet<Vector3>` et
`IReadOnlyNativeSparseDataSet<Quaternion>` et planifie les jobs.

### 3.3 `UpdateSteps(step, lastStep)` — `0x183C56300`

```text
UpdateSteps(step, lastStep):
    EnsureJobsComplete()
    if step == 0:
        _standardTurretsBuffer.StartInterpolatedFrameJobs(dt, dep)
        _visualTurretBuffers.StartInterpolatedFrameJobs(dt, simFrameTimePercentage, dep)
    // les autres pas n'ont pas de travail visible
```

**Preuve** : `GetScaledSimTimeStepSeconds` (`0x183E4FAA0`), appels
`StartInterpolatedFrameJobs` (`0x183C5BA40` et `0x183C591C0`).

`MaxSteps` : getter `0x1806F7C10` — **prouvé** : `mov eax, 2 ; ret`.

Répartition réelle des pas (prouvée par les branches de `0x183C56300`) :

| Pas | Travail |
|---:|---|
| 0 | calcule `t`, démarre l'interpolation (`StartInterpolatedFrameJobs`) |
| 1 | rien (retour immédiat) |
| 2 (= `lastStep`) | `EnsureJobsComplete()` puis finalisation de `_interpolatedPositions` |

Formule de `t` (prouvée, `0x183C56419` → `0x183C56507`) :

```csharp
float step = simulation.GetScaledSimTimeStepSeconds();     // 0x183E4FAA0
float t;
if (step == 0f) t = 0f;
else t = (presentationTime.Now - _interpolationStartTime) / step;
t = Mathf.Clamp(t, 0f, 1f);                                // constante 1.0 (0x1864E44C8)
```

### 3.4 `UnitManager_UnitsInitialized` / `UnitsReleased`

À l'initialisation, le système ajoute l'unité au `TransformAccessArray` et
appelle `TryRegisterTurret` (`0x183C573E0`) /
`TryRegisterVisualTurret` (`0x183C5A150`) pour les unités avec
`AimingRotationComponent`.

À la libération, il marque l'entité dans `_turretEntityRemoveLookup` puis
`TryUnregisterTurret` / `TryUnregisterVisualTurrets` après
`EnsureJobsComplete()` (obligatoire : on ne peut pas modifier un
`TransformAccessArray` pendant qu'un job l'utilise).

### 3.5 `Reset` — `0x183C53FC0`

```text
Reset(mode):
    EnsureJobsComplete()
    ClearTransformAccessArray(_unitTransformAccessArray)
    ClearTransformAccessArray(_standardTurretsBuffer.AimingTransforms)
    ClearTransformAccessArray(_visualTurretBuffers.Transforms)
    vide _interpolatedPositions, les listes suivies
    reconstruit _typeToUnitRadiusMap depuis les EntityConfig
```

**Preuve** : `IReadOnlyCollection<KeyValuePair<IntKey<UnitType>, EntityConfig>>`
dans `0x183C53FC0`.

### 3.6 `Dispose` — `0x183C53B40`

`EnsureJobsComplete()` → `Dispose()` du `TransformAccessArray` → `DisposeBuffers()`
des deux buffers → libération des `NativeArray`.

---

## 4. Dépendances

`Simulation` (frames, positions/rotations), `UnitManager` (cycle de vie),
`PresentationComponentBuffers`, `IPresentationTime`, `ServiceManager`,
`EntityConfig` (rayons par type), `AimingRotationComponent`.

---

## 5. Points d'entrée

| Objectif | Point |
|---|---|
| changer le lissage | `PercentageOfTimeBetweenFrames` (dans les jobs) |
| changer la vitesse de tourelle | `StandardTurretData.VerticalRotationSpeed`, `VisualTurretData.RotationSpeed` |
| ajouter une tourelle | `AimingRotationComponent` sur le prefab |
| forcer l'arrêt des jobs | `EnsureJobsComplete()` |

---

## 6. Contraintes

- **Ne jamais modifier `TransformAccessArray` pendant un job** : toujours
  `EnsureJobsComplete()` avant.
- **Burst** : les jobs ne peuvent pas appeler d'API managée.
- **`TransformAccessArray`** : `Allocate(ParallelForLoad, TargetTransformJobs)`
  fixe la capacité ; au-delà, comportement indéfini (à surveiller).
- **Ordre** : `ProcessSimulationUpdate` doit être appelé **avant**
  `UpdateSteps` dans la frame ; sinon on interpole des données périmées.
- **Dispose** : obligatoire (containers `Persistent`).

---

## 7. Exemples techniques

```csharp
// forcer la synchronisation avant une lecture
interpolation.EnsureJobsComplete();

// récupérer la position lissée d'une entité
Vector3 p = interpolation.InterpolatedPosition(entityId);
```

---

## 8. Recettes

**Observer** : ralentir la simulation (`TimeScale < 1`) ; les unités glissent
entre les frames au lieu de sauter.

**Reproduire** :

1. par frame de simulation : copier `from` (frame N-1) et `to` (frame N) ;
2. calculer `t = clamp((Now - frameStart) / simStep, 0, 1)` ;
3. `lerp` positions / `slerp` rotations dans des jobs ;
4. écrire dans les transforms via `IJobParallelForTransform` ;
5. pour les tourelles, extraire l'angle cible, interpoler, écrire la rotation
   locale.

---

## 9. Preuves et état

| Affirmation | Niveau | Preuve |
|---|---|---|
| interpolation par jobs Burst | prouvé | 14 jobs `[BurstCompile]` |
| `TransformAccessArray` + `Allocate` | prouvé | `0x1850A7C00` |
| `EnsureJobsComplete` avant modification | prouvé | `UnitsReleased`, `Reset`, `Dispose` |
| `MaxSteps == 2` | prouvé | `mov eax, 2 ; ret` (`0x1806F7C10`) |
| formule de `t` | prouvé | `(Now - start) / simStep`, clamp `[0,1]` (`0x183C56419`→`0x183C56507`) |

**État** : complet.