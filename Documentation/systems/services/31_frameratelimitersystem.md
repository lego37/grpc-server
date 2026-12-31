# 31 — `FrameRateLimiterSystem`

**Identité** : `Uncapped.Systems.FrameRateLimiterSystem`, `RGame`,
`DiffableCs/RGame/Uncapped/Systems/FrameRateLimiterSystem.cs`.
**Niveau** : **prouvé**.

**Interfaces** : `IGameplaySystem`, `IUpdateGameSystem`, `IDisposable`.

**Adresses** : constructeur `0x183C248B0`, `Update` `0x183C25040`,
`ApplyFrameRateSettings` `0x183C24DB0`, `Dispose` `0x183C24C50`,
`OnVSyncCountChanged` `0x183C24D60`,
`OnCapFrameRateInMenusChanged` (même cible),
`Simulation_GameCreatedEvent` `0x183C25020`,
`Simulation_SimulationShutdownEvent` `0x183C25030`,
`Reset` `0x183C24D60` (corps partagé avec `OnVSyncCountChanged`).

**État** : **complet**.

---

## 1. Rôle et frontière

Il applique la **limite de frame rate** : 60 fps dans les menus, illimité en
partie, avec détection du VSync externe.

Il **possède** : `_simulation`, `_restartVsyncDetectionTime`, `_gpuKey`.
Il **ne possède pas** : les réglages (`VariableRegister`), `Application`.

---

## 2. Cartographie

| Offset | Champ | Type |
|---:|---|---|
| `+0x10` | `_simulation` | `Simulation` |
| `+0x18` | `_restartVsyncDetectionTime` | `float` |
| `+0x20` | `_gpuKey` | `PerformanceDataKey` |

Constantes :

| Constante | Valeur |
|---|---:|
| `MenuTargetFrameRate` | 60 |
| `UnlimitedTargetFrameRate` | -1 |
| `ExternalVSyncDetectionDelayAfterFrameRateChangeSeconds` | 3 |

---

## 3. Flux d'exécution

### 3.1 Constructeur — `0x183C248B0`

```text
FrameRateLimiterSystem(deps):
    _simulation = deps.Simulation
    _gpuKey     = new PerformanceDataKey("GPU Frame Time")
    _simulation.GameCreatedEvent          += Simulation_GameCreatedEvent
    _simulation.SimulationShutdownEvent   += Simulation_SimulationShutdownEvent
    VariableRegister.Instance["CapFrameRateInMenus"].OnChanged += OnCapFrameRateInMenusChanged
    VariableRegister.Instance["VSyncCount"].OnChanged          += OnVSyncCountChanged
    ApplyFrameRateSettings(limitFrameRate: ...)
```

**Preuves** : `VariableRegister.get_Instance` (`0x183B0A670`),
`add_OnChanged` (`0x183B08AB0`), `ApplyFrameRateSettings` (`0x183C24DB0`).

### 3.2 `ApplyFrameRateSettings` — `0x183C24DB0`

```text
ApplyFrameRateSettings(bool limitFrameRate):
    target = GetEffectiveTargetFrameRate(
                 Application.targetFrameRate,
                 variable "CapFrameRateInMenus" ? MenuTargetFrameRate : Unlimited)
    Application.targetFrameRate = target
    QualitySettings.vSyncCount  = ...        // selon "VSyncCount"
    _restartVsyncDetectionTime = now + 3s
```

**Preuves** : `GetEffectiveTargetFrameRate` (`0x183C10500`), `Application`,
`QualitySettings` (via `Variable`).

### 3.3 `Update` — `0x183C25040`

Détecte un **VSync externe** (le driver impose une limite) : après le délai de
3 s, si le frame rate effectif est bloqué, il ajuste le réglage.

**Preuve** : `VariableRegister.get_Instance` en fin de méthode.

### 3.4 `Simulation_GameCreatedEvent` / `ShutdownEvent`

Les deux `jmp` vers `ApplyFrameRateSettings` : entrer en partie passe en
« illimité », en sortir repasse à 60.

### 3.5 `Dispose` — `0x183C24C50`

Désabonne les deux `Variable.OnChanged` (`remove_OnChanged` `0x183B08C20`).

### 3.6 `Reset`

`0x183C24D60` est le **même corps** que `OnVSyncCountChanged` : il réapplique
les réglages (utile après un reset).

---

## 4. Dépendances

`Simulation` (game created/shutdown), `VariableRegister` (`Variable`),
`PerformanceDataKey`, `Application`, `QualitySettings`.

---

## 5. Points d'entrée

| Objectif | Point |
|---|---|
| changer la limite menu | `MenuTargetFrameRate` |
| désactiver | forcer `Application.targetFrameRate = -1` |
| réagir au VSync | `VSyncCount` |
| changer la marge de détection | `ExternalVSyncDetectionDelayAfterFrameRateChangeSeconds` |

---

## 6. Contraintes

- **VariableRegister obligatoire** : sans les variables
  `CapFrameRateInMenus` / `VSyncCount`, le système garde les valeurs par défaut.
- **VSync externe** : la détection prend 3 s ; un changement brutal peut être
  mal interprété.
- **Global** : affecte tout le processus (menu et partie).

---

## 7. Exemples techniques

```csharp
VariableRegister.Instance["CapFrameRateInMenus"].Set(true);
// -> ApplyFrameRateSettings(true) -> Application.targetFrameRate = 60
```

---

## 8. Recettes

**Observer** : menu à 60 fps, partie illimitée (ou VSync).

**Reproduire** : lire les deux variables, appliquer `targetFrameRate` et
`vSyncCount`, temporiser 3 s avant de conclure à un VSync externe.

---

## 9. Preuves et état

| Affirmation | Niveau | Preuve |
|---|---|---|
| 60 fps en menu | prouvé | constante |
| deux variables observées | prouvé | `add_OnChanged` |
| `Dispose` désabonne | prouvé | `remove_OnChanged` |
| détection VSync | prouvé | `Update` attend `_restartVsyncDetectionTime`, calcule `(valeur/delta)*0.001`, compare avec tolérance `0.004`, puis lit/écrit `VariableRegister` (`0x183C25040`) |

**État** : complet.