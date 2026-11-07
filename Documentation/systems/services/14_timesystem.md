# 14 — `TimeSystem`

**Identité** : `Uncapped.Systems.TimeSystem`, `RGame`,
`DiffableCs/RGame/Uncapped/Systems/TimeSystem.cs`.
**Niveau** : **prouvé**.

**Interfaces** : `IGameplaySystem` (seul).

**Adresses** : constructeur `0x183C50E90`, `Add` `0x183C518B0`,
`Remove` `0x183C51970`, `SetTimeScale` `0x183C514A0`,
`OnGameSpeedChanged` `0x183C518A0`, `OnLocalArmyChanged` `0x183C519D0`,
`Reset` `0x183C51A50`.

**État** : **complet**.

---

## 1. Rôle et frontière

Il centralise les **`ITimePresenter`** : tous les objets qui veulent suivre le
time scale (VFX, timelines, audio) s'enregistrent ici ; il leur pousse le
facteur courant.

Il **possède** : `_timePresenters` (`HashSet`), `_permanentTimePresenters`
(`List`), `_presentationTime`.
Il **ne possède pas** : la valeur du time scale (`RGameInstance.SetTimeScale`),
les présentateurs eux-mêmes.

---

## 2. Cartographie

| Offset | Champ | Type |
|---:|---|---|
| `+0x10` | `_timePresenters` | `HashSet<ITimePresenter>` |
| `+0x18` | `_permanentTimePresenters` | `List<ITimePresenter>` |
| `+0x20` | `_presentationTime` | `IPresentationTime` |

Signaux :

```csharp
public struct AddTimePresenterSignal    { public ITimePresenter TimePresenter; }
public struct RemoveTimePresenterSignal { public ITimePresenter TimePresenter; }
```

---

## 3. Flux d'exécution

### 3.1 Constructeur — `0x183C50E90`

```text
TimeSystem(deps):
    _timePresenters         = new HashSet<ITimePresenter>()
    _permanentTimePresenters = new List<ITimePresenter>()
    _presentationTime       = deps.PresentationTime
    _router.Subscribe<AddTimePresenterSignal>(Add)
    _router.Subscribe<RemoveTimePresenterSignal>(Remove)
    _router.Subscribe<GameSpeedChangedSignal>(OnGameSpeedChanged)
    _router.Subscribe<LocalArmyChangedSignal>(OnLocalArmyChanged)
```

### 3.2 `Add` — `0x183C518B0`

```text
Add(signal):
    si signal.TimePresenter est IPresentationTime:
        _permanentTimePresenters.Add(presenter)
    sinon:
        _timePresenters.Add(presenter)
    presenter.SetTimeScale(_presentationTime.TimeScale)
```

Le test `is IPresentationTime` est prouvé par `TypeInfo:IPresentationTime` dans
le corps.

### 3.3 `SetTimeScale` — `0x183C514A0`

```text
SetTimeScale(scale):
    pour chaque presenter de _timePresenters:         presenter.SetTimeScale(scale)
    pour chaque presenter de _permanentTimePresenters: presenter.SetTimeScale(scale)
```

**Preuve** : deux boucles sur `ITimePresenter` (`0x186B30990`).

### 3.4 `OnGameSpeedChanged` — `0x183C518A0`

```text
OnGameSpeedChanged(signal) => SetTimeScale(signal.GameSpeed)   // jmp direct
```

**Preuve** : `jmp 0x183C514A0`.

### 3.5 `OnLocalArmyChanged` / `Reset`

`OnLocalArmyChanged` (`0x183C519D0`) vide les deux collections (`Clear(Array,
int, int)`), donc les présentateurs doivent se ré-enregistrer.
`Reset` (`0x183C51A50`) fait de même et remet le time scale à 1 sur les
présentateurs restants (preuve : boucle `ITimePresenter` + `Clear`).

---

## 4. Dépendances

`IPresentationTime`, `SignalRouter`, `ITimePresenter` (implémenté par
`VisualEffectManager`, `TimelineSystem` et les tweens UI).

---

## 5. Points d'entrée

| Objectif | Point |
|---|---|
| enregistrer un présentateur | `PostSignal(new AddTimePresenterSignal { TimePresenter = x })` |
| le retirer | `RemoveTimePresenterSignal` |
| changer la vitesse | `RGameInstance.SetTimeScale` **puis** publier `GameSpeedChangedSignal` |
| lire le temps | `IPresentationTime.Now` / `.Delta` |

---

## 6. Contraintes

- **Double enregistrement** : `HashSet` pour les non-permanents, `List` pour les
  permanents ; un présentateur `IPresentationTime` va dans la liste.
- **`LocalArmyChanged` vide tout** : les présentateurs doivent se réinscrire,
  sinon ils ne suivent plus le time scale.
- **Ordre** : `RGameInstance.SetTimeScale` n'notifie personne ; c'est
  `GameSpeedChangedSignal` qui déclenche la propagation.

---

## 7. Exemples techniques

```csharp
signalRouter.PostSignal(new AddTimePresenterSignal { TimePresenter = myTween });
signalRouter.PostSignal(new GameSpeedChangedSignal(0.5f));   // champ `GameSpeed`
```

---

## 8. Recettes

**Observer** : mettre le jeu en pause (`TimeScale = 0`), les VFX et timelines
s'arrêtent (ils sont enregistrés).

**Reproduire** : implémenter `ITimePresenter.SetTimeScale`, s'enregistrer, et
appliquer le facteur à ses propres horloges.

---

## 9. Preuves et état

| Affirmation | Niveau | Preuve |
|---|---|---|
| deux collections | prouvé | champs `+0x10/+0x18` |
| `OnGameSpeedChanged` → `SetTimeScale` | prouvé | `jmp` |
| `LocalArmyChanged` vide | prouvé | `Clear` |
| sémantique « permanent » | prouvé | `Add` teste `is IPresentationTime` → `_permanentTimePresenters` (`0x183C518B0`) |

**État** : complet.