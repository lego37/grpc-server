# 04 — Points d'entrée et extensions

**Rôle** : dire **où intervenir** pour modifier, étendre, désactiver ou
instrumenter les systèmes, sans casser l'ordre ni les contrats.

---

## 1. Modifier un système existant

| Objectif | Point d'entrée | Risque |
|---|---|---|
| changer l'ordre d'exécution | `RGameInstance.InitSystems` (ordre d'ajout) | l'ordre est **global** ; déplacer un système change le comportement de tous les suivants |
| changer le contrat | `IGameplaySystem` et dérivés | 31 implémentations + `RGameInstance` |
| changer le pas de simulation | `Simulation` (`SimTimeStepSeconds`, `ProcessSimulationUpdate`) | hors périmètre systèmes |
| changer le time scale | `RGameInstance.SetTimeScale` + `GameSpeedChangedSignal` | les présentateurs non réinscrits ignorent le changement |
| changer la limite de frame | `FrameRateLimiterSystem` ou `VariableRegister` | global au processus |
| changer la résolution | `DynamicResolutionSettings` | global au rendu |

---

## 2. Ajouter un système

### 2.1 Système piloté par événements (le plus simple)

```csharp
public class MySystem : IGameplaySystem
{
    public MySystem(IGameDependenciesProvider deps)
    {
        deps.Simulation.FrameUpdatedEvent += OnFrame;
        deps.SignalRouter.Subscribe<MySignal>(OnSignal);
    }

    void OnFrame(object sender, FrameUpdatedEventArgs e) { /* ... */ }
    void OnSignal(MySignal s) { /* ... */ }

    public void Reset(ResetMode mode) { /* vider les caches */ }
}
```

Puis dans `InitSystems`, après les 31 constructions :

```csharp
var mine = new MySystem(deps);
_gameplaySystems.Add(mine);
```

**Attention** : `InitSystems` est compilé ; pour ajouter sans patcher, utiliser
un hook Harmony sur `InitSystems` (postfix) et `_gameplaySystems.Add`.

### 2.2 Système avec `Update`

Implémenter `IUpdateGameSystem` ; il sera automatiquement ajouté à
`_updateSystems` par le `OfType` d'`InitSystems`.

### 2.3 Système avec `LateUpdate`

Implémenter `ILateUpdateGameSystem`. **Sauf** si l'ordre avant les autres est
critique : dans ce cas, suivre le modèle de `SelectionCircleSystem` (appel
explicite dans `ProcessLateUpdate`).

### 2.4 Système avec jobs

Implémenter `IJobUpdate` :

```csharp
public int MaxSteps => 3;
public void UpdateSteps(int step, int lastStep)
{
    if (step == 0) { /* ... */ }
    else if (step == 1) { /* ... */ }
    else if (step == lastStep) { /* ... */ }
}
```

`_maxJobSteps` est calculé comme `max(MaxSteps)` sur **tous** les `IJobUpdate` :
un `MaxSteps` plus grand que les autres fait tourner les autres systèmes en
« pas vides ».

---

## 3. Désactiver un système

| Système | Méthode la moins invasive |
|---|---|
| `FundSystem`, `CapacitySystem`, `KillStreakSystem` | vider les signaux (aucune entrée) |
| `MapSystem`, `TechSystem` | ne pas émettre `FrameUpdatedEvent` (impossible) → patcher `InitSystems` |
| `DirectionalSectorSystem` | `SectorCount = 1`, `_groupingRequirement.Clear()` |
| `RangePreviewSystem` | `GlobalConfig.RangePreviewSystemSettings.FullScreenDecalCompute = null` |
| `DynamicResolutionSystem` | `DynamicResolutionHandler.SetActive(false)` |
| `FrameRateLimiterSystem` | `Application.targetFrameRate = -1` |
| `InstancedVFXSystem`, `TracerSystem` | vider les listes de signaux |
| `PresentationLabelsSystem` | ne pas émettre `AddPresentationLabelSignal` |

**Retirer un système de `_gameplaySystems`** est possible à chaud, mais
`ProcessUpdate`/`ProcessLateUpdate` utilisent des **tableaux** construits à
l'init : il faut aussi reconstruire `_updateSystems`/`_lateUpdateSystems`
(champs privés, accès par réflexion).

---

## 4. Étendre un système

### 4.1 Ajouter un filtre de secteur

```csharp
public class MySectorRequirement : IDirectionalSectorRequirement
{
    public uint[] PossibleSituationHashs => ...;
    public bool GetSituationHashForEntityInstance(
        Simulation sim, PresentationComponentBuffers buffers,
        Unit unit, uint entityId, out uint hash) { ... }
}

deps.DirectionalSectorQuery.AddGroupingFilter(new MySectorRequirement());
```

### 4.2 Ajouter une statistique de condition

`ConditionStatsTrackingSystem` n'a pas d'API d'extension : il faut ajouter un
dictionnaire et un case dans `Simulation_FrameUpdatedEvent`, ou consommer
`UnitManager` events dans un système séparé.

### 4.3 Ajouter une barre HUD

Suivre le modèle de `CapacitySystem` : un `ComponentBuffer` ou une
`CapacityBarView`-like, un pass `ProgressBarCustomPass` dédié, et un
`SetData` par frame.

### 4.4 Ajouter un type de lumière

Émettre `LightRequestSignal` avec une priorité ; `LightLimiterSystem` valide,
`LightSystem` joue.

---

## 5. Instrumenter

| Objectif | Point |
|---|---|
| tracer l'ordre d'update | hook sur `IUpdateGameSystem.Update` / `ILateUpdateGameSystem.LateUpdate` |
| compter les appels | `Harmony` prefix sur les méthodes des fiches |
| voir les secteurs | `DebugDrawUpdateByClusterMemeber` (dev) |
| voir les représentants | `DebugDrawUpdate` (dev) |
| voir les lumières | `ValidateLightLimiter` (editor) |
| profiling CSV | instancier `ProfilingSystem` manuellement |

---

## 6. Ce qu'il ne faut **pas** faire

| Interdit | Pourquoi |
|---|---|
| modifier `_gameplaySystems` pendant `ProcessUpdate` | itération sur un tableau figé ; désynchronisation |
| ajouter un `IJobUpdate` avec `MaxSteps > 3` sans vérifier les autres | pas vides, coût |
| appeler `Update()` d'un système manuellement | double exécution |
| libérer un `TransformAccessArray` pendant un job | crash Unity |
| remplacer `_presentationTime` | tous les systèmes le cachent au constructeur |
| changer `Reset` pour ne rien faire | les caches ne sont plus vidés entre parties |

---

## 7. Vérifications

```powershell
cd 'E:\Battle Aces (Beta)\work\serveur\analysis'
python -u il2cpp_disasm.py 0x183DE1510     # InitSystems
python -u _method_index.py RGameInstance.
```

---

## 8. Voir aussi

- [`02_contrat_et_ordre.md`](02_contrat_et_ordre.md)
- [`05_contraintes.md`](05_contraintes.md)
- [`06_recettes.md`](06_recettes.md)