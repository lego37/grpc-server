# 29 — `DynamicResolutionSystem`

**Identité** : `Uncapped.Systems.DynamicResolutionSystem`, `RGame`,
`DiffableCs/RGame/Uncapped/Systems/DynamicResolutionSystem.cs`.
**Niveau** : **prouvé**.

**Interfaces** : `IGameplaySystem`, `IUpdateGameSystem`. `Reset` est **vide**.

**Adresses** : constructeur `0x183C21970`, `Update` `0x183C21DF0`,
`GetTargetGpuFrameTimeSeconds` `0x183C220B0`,
`OnGetDynamicResolutionScale`, `OnToggleTuning`,
`UpdateTuningLogs`.

**État** : **complet**.

---

## 1. Rôle et frontière

Il pilote la **résolution dynamique HDRP** avec un **PID** : il compare le temps
GPU au temps cible et ajuste le pourcentage de résolution.

Il **possède** : `_settings` (`DynamicResolutionSettings`), `_pidResolutionController`,
`_currentResolutionPercentage`, `_gpuKey`.
Il **ne possède pas** : la mesure GPU (`PerformanceDataKey` /
`VariableRegister`), le pipeline HDRP.

---

## 2. Cartographie

| Offset | Champ | Type |
|---:|---|---|
| `+0x10` | `_settings` | `DynamicResolutionSettings` |
| `+0x18` | `_gpuKey` | `PerformanceDataKey` |
| `+0x30` | `_currentResolutionPercentage` | `float` |
| `+0x38` | `_pidResolutionController` | `PIDController` |

`DynamicResolutionSettings` :

| Champ | Sens |
|---|---|
| `ProportionalGain` | P |
| `IntegralGain` | I |
| `DerivativeGain` | D |
| `DerivativeFilterCoefficient` | filtre du terme D |
| `TargetGpuFrameTimeReservePercent` | marge sous la cible |

---

## 3. Flux d'exécution

### 3.1 Constructeur — `0x183C21970`

```text
DynamicResolutionSystem(deps):
    _settings = deps.GlobalConfig.GameSystemSettings.DynamicResolution
    _gpuKey   = new PerformanceDataKey("GPU Frame Time")     // 0x186ADAAA8
    _pidResolutionController = new PIDController(settings)
    _router.Subscribe<ToggleDynamicResolutionTuningSignal>(OnToggleTuning)
    // HDRP : DynamicResolutionHandler.SetDynamicResScaler(
    //            PerformDynamicRes, DynamicResScalePolicyType.ReturnsPercentage)
```

**Preuves** : `DynamicResolutionHandler.SetDynamicResScaler` (`0x184952810`),
`PerformDynamicRes` (délégué), `PIDController`, chaîne `"GPU Frame Time"`.

### 3.2 `Update` — `0x183C21DF0`

```text
Update():
    targetFrameRate = GetEffectiveTargetFrameRate(...)      // 0x183C10500
    targetSeconds   = GetTargetGpuFrameTimeSeconds(targetFrameRate)
    gpuSeconds      = PerformanceDataKey.Get("GPU Frame Time")
    desired = _pidResolutionController.Update(gpuSeconds, targetSeconds, dt)
    _currentResolutionPercentage = clamp(desired, min, max)
    UpdateTuningLogs(gpuSeconds, desired)                    // dev
```

`OnGetDynamicResolutionScale` renvoie `_currentResolutionPercentage` au
`DynamicResolutionHandler`.

### 3.3 `OnToggleTuning`

Active/désactive les logs de tuning (`UpdateTuningLogs`).

### 3.4 `Reset`

Corps **vide** (`0x186AF170`) — le système ne se réinitialise pas entre deux
parties ; c'est cohérent (le réglage est global au processus).

---

## 4. Dépendances

`GlobalConfigDefinition` (settings), `VariableRegister` (`PerformanceDataKey`),
HDRP `DynamicResolutionHandler`, `PIDController`, `Application.targetFrameRate`.

---

## 5. Points d'entrée

| Objectif | Point |
|---|---|
| changer les gains PID | `DynamicResolutionSettings` |
| changer la cible | `Application.targetFrameRate` / `GetEffectiveTargetFrameRate` |
| désactiver | `DynamicResolutionHandler.SetActive(false)` |
| instrumenter | `ToggleDynamicResolutionTuningSignal` |

---

## 6. Contraintes

- **HDRP uniquement** : `DynamicResolutionHandler` n'existe pas en built-in.
- **Mesure GPU** : dépend de `PerformanceDataKey` ; sans donnée, le PID dérive.
- **Global** : affecte tout le rendu, pas seulement la partie.
- **`Reset` vide** : normal, mais surprenant si on s'attend à un retour aux
  valeurs par défaut.

---

## 7. Exemples techniques

```csharp
// reproduction du calcul
float target = GetTargetGpuFrameTimeSeconds(Application.targetFrameRate);
float gpu    = Performance.Get("GPU Frame Time");
float scale  = pid.Update(gpu, target, Time.unscaledDeltaTime);
DynamicResolutionHandler.instance.SetDynamicResScaler(() => scale * 100f,
    DynamicResScalePolicyType.ReturnsPercentage);
```

---

## 8. Recettes

**Observer** : provoquer une charge GPU (résolution 4K) → le pourcentage baisse.

**Reproduire** : PID sur `(gpuTime, targetTime)`, clamp, appliquer au handler.

---

## 9. Preuves et état

| Affirmation | Niveau | Preuve |
|---|---|---|
| `SetDynamicResScaler` | prouvé | `0x184952810` |
| clé `"GPU Frame Time"` | prouvé | chaîne |
| PID | prouvé | `PIDController` |
| `Reset` vide | prouvé | `0x186AF170` |

**État** : complet.