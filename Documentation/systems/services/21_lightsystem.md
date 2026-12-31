# 21 — `LightSystem`

**Identité** : `Uncapped.Systems.LightSystem`, `RGame`,
`DiffableCs/RGame/Uncapped/Systems/LightSystem.cs`.
**Niveau** : **prouvé**.

**Interfaces** : `IGameplaySystem`, `ILateUpdateGameSystem`.

**Adresses** : constructeur `0x183C35650`, `LateUpdate` `0x183C35D80`,
`Reset` `0x183C35AA0`, `OnLightEvent` `0x183C364D0`.

**État** : **complet**.

---

## 1. Rôle et frontière

Il joue les **lumières ponctuelles validées** (`ValidatedLightSignal`) :
position, couleur, durée de vie, propriétaire, puis extinction.

Il **possède** : `_lightSignals`, `_activeLights` (`Light` + `TimeLeft` +
`OwnerId`).
Il **ne possède pas** : la validation/budget des lumières
(`LightLimiterSystem`), les prefabs de lumière.

---

## 2. Cartographie

| Offset | Champ | Type |
|---:|---|---|
| `+0x10` | `_lightSignals` | `List<ValidatedLightSignal>` |
| `+0x18` | `_activeLights` | `List<ActiveLight>` |
| `+0x20` | `_simulation` | `Simulation` |
| `+0x28` | `_presentationTime` | `IPresentationTime` |

`ActiveLight` : `{ Light Light; float? TimeLeft; uint OwnerId; }`.

Constante : `MaxExpectedLightSignals = 2048`.

---

## 3. Flux d'exécution

### 3.1 Constructeur — `0x183C35650`

```text
LightSystem(deps):
    _simulation       = deps.Simulation
    _presentationTime = deps.PresentationTime
    _lightSignals     = new List<ValidatedLightSignal>(2048)
    _activeLights     = new List<ActiveLight>()
    _router.Subscribe<ValidatedLightSignal>(OnLightEvent)
```

### 3.2 `OnLightEvent` — `0x183C364D0`

Ajoute le signal à `_lightSignals` (file d'attente pour la frame).

### 3.3 `LateUpdate` — `0x183C35D80`

```text
LateUpdate():
    now = _presentationTime.Now
    pour chaque signal en attente:
        light = pool/instance
        light.transform.position = signal.position
        light.enabled = true
        _activeLights.Add(new ActiveLight { Light = light,
                          TimeLeft = signal.duration, OwnerId = signal.owner })
    pour chaque ActiveLight:
        si TimeLeft a une valeur: TimeLeft -= dt
        si TimeLeft <= 0: light.enabled = false; retirer
        si l'owner n'existe plus (frame): retirer
```

**Preuves** : `IPresentationTime`, `IReadOnlySimFrameCollection`,
`IReadOnlySparseDataSet_Common<Vector3>` (positions), `set_enabled`
(`0x1850846B0`).

### 3.4 `Reset` — `0x183C35AA0`

Désactive (`set_enabled(false)`) toutes les lumières actives, vide les listes.

---

## 4. Dépendances

`Simulation` (validité de l'owner), `IPresentationTime` (durée de vie),
`SignalRouter` (`ValidatedLightSignal`), `Light` (Unity).

---

## 5. Points d'entrée

| Objectif | Point |
|---|---|
| émettre une lumière | publier `ValidatedLightSignal` (après `LightLimiterSystem`) |
| changer la durée | `signal.Duration` |
| couper toutes les lumières | `Reset` |

---

## 6. Contraintes

- **Validation obligatoire** : le signal doit venir de
  `LightLimiterSystem.ValidatedLightSignal` ; un signal forgé n'est pas limité.
- **Pas de pooling visible** : les `Light` viennent des prefabs ; leur cycle de
  vie est géré par `enabled` (pas de destruction).
- **Capacité** : 2048 signaux attendus.

---

## 7. Exemples techniques

```csharp
// via le limiteur, jamais en direct
signalRouter.PostSignal(new LightRequestSignal { /* ... */ });
```

---

## 8. Recettes

**Observer** : un impact lumineux apparaît puis s'éteint après `Duration`.

**Reproduire** : file de signaux → instancier/activer → décrémenter → désactiver.

---

## 9. Preuves et état

| Affirmation | Niveau | Preuve |
|---|---|---|
| `LateUpdate` actif | prouvé | `0x183C35D80` |
| extinction par `set_enabled(false)` | prouvé | `0x1850846B0` |
| `Reset` désactive tout | prouvé | `0x183C35AA0` |
| source des `Light` | prouvé | `ValidatedLightSignal.Light` (struct) → `OnLightEvent` → `ActiveLight` |

**État** : complet.