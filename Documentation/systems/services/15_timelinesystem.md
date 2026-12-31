# 15 — `TimelineSystem`

**Identité** : `Uncapped.Systems.TimelineSystem`, `RGame`,
`DiffableCs/RGame/Uncapped/Systems/TimelineSystem.cs`.
**Niveau** : **prouvé**.

**Interfaces** : `IGameplaySystem`, `ILateUpdateGameSystem`.

**Adresses** : constructeur `0x183C50350`, `LateUpdate` `0x183C506F0`,
`Reset` `0x183C50690`, `OnRegisterTimeline` `0x183C50860`,
`TrySyncTimelineSpeedToTimeScale` `0x183C50AF0`,
`IsValidTimelineForTimeScaling` `0x183C50D20`.

**État** : **complet**.

---

## 1. Rôle et frontière

Il synchronise la **vitesse des `PlayableDirector`** (timelines Unity) avec le
`TimeScale` de présentation : quand le jeu est en pause ou accéléré, les
timelines suivent.

Il **possède** : `_activeTimelines` (liste de `ActiveTimeline`), la vitesse
initiale et l'`EventOwnerId` de chaque timeline.
Il **ne possède pas** : les timelines elles-mêmes (assets), leur contenu.

---

## 2. Cartographie

| Offset | Champ | Type |
|---:|---|---|
| `+0x10` | `_activeTimelines` | `List<ActiveTimeline>` |
| `+0x18` | `_eventHandleManager` | `EventHandleManager` |
| `+0x20` | `_presentationTime` | `IPresentationTime` |

`ActiveTimeline` (imbriqué) :

```csharp
public struct ActiveTimeline
{
    public Id     EventOwnerId;   // +0x00
    public double InitialSpeed;   // +0x08
}
```

Constante : `MaxExpectedTimelines = 4`.

---

## 3. Flux d'exécution

### 3.1 Constructeur — `0x183C50350`

```text
TimelineSystem(deps):
    _eventHandleManager = deps.EventHandleManager
    _presentationTime   = deps.PresentationTime
    _activeTimelines    = new List<ActiveTimeline>(MaxExpectedTimelines)
    _router.Subscribe<RegisterTimelineSignal>(OnRegisterTimeline)
```

### 3.2 `OnRegisterTimeline` — `0x183C50860`

```text
OnRegisterTimeline(signal):
    owner = signal.EventOwner            // IEventOwner
    director = owner.PlayableDirector
    if (!IsValidTimelineForTimeScaling(director)) return
    _activeTimelines.Add(new ActiveTimeline {
        EventOwnerId = owner.EventOwnerId,
        InitialSpeed = director.playableGraph.GetRootPlayable(0).GetSpeed(),
    })
```

`IsValidTimelineForTimeScaling` (`0x183C50D20`) vérifie :
`director != null`, `director.playableAsset != null`,
`director.timeUpdateMode == DirectorUpdateMode.GameTime` (preuve :
`get_timeUpdateMode`), et que la piste n'est pas déjà contrôlée.

### 3.3 `LateUpdate` — `0x183C506F0`

```text
LateUpdate():
    pour i de _activeTimelines.Count-1 à 0:
        if (!TrySyncTimelineSpeedToTimeScale(_activeTimelines[i]))
            _activeTimelines.RemoveAt(i)
```

`TrySyncTimelineSpeedToTimeScale` (`0x183C50AF0`) :

```text
owner = _eventHandleManager.EventOwners[timeline.EventOwnerId]
director = owner.PlayableDirector
if (!IsValidTimelineForTimeScaling(director)) return false
speed = timeline.InitialSpeed * _presentationTime.TimeScale
director.playableGraph.GetRootPlayable(0).SetSpeed(speed)
return true
```

**Preuves** : `IReadOnlySparseDataSet<IEventOwner>`,
`IPresentationTime`, `PlayableDirector`.

### 3.4 `Reset` — `0x183C50690`

Vide `_activeTimelines` ; les timelines doivent se ré-enregistrer.

---

## 4. Dépendances

`EventHandleManager` (retrouver l'`IEventOwner` par `Id`), `IPresentationTime`,
`PlayableDirector` (Unity), `RegisterTimelineSignal`.

---

## 5. Points d'entrée

| Objectif | Point |
|---|---|
| enregistrer une timeline | `PostSignal(new RegisterTimelineSignal { ... })` |
| changer la vitesse | `RGameInstance.SetTimeScale` / `GameSpeedChangedSignal` |
| retirer | la timeline sort de la liste quand l'owner disparaît |

---

## 6. Contraintes

- **`DirectorUpdateMode.GameTime` obligatoire** : une timeline en
  `UnscaledGameTime` est ignorée.
- **Owner vivant** : si `EventHandleManager` ne connaît plus l'`Id`, la timeline
  est retirée.
- **Capacité** : `MaxExpectedTimelines = 4` (indicatif) ; la liste est dynamique.
- **Ordre** : le sync se fait en `LateUpdate`, après les changements de
  `TimeScale` de la frame.

---

## 7. Exemples techniques

```csharp
signalRouter.PostSignal(new RegisterTimelineSignal {
    EventOwner = unit,           // IEventOwner portant le PlayableDirector
});
```

---

## 8. Recettes

**Observer** : lancer une cinématique d'unité, mettre le jeu en pause ; la
timeline se fige.

**Reproduire** : enregistrer le director, stocker sa vitesse initiale, et à
chaque `LateUpdate` appliquer `initialSpeed * TimeScale`.

---

## 9. Preuves et état

| Affirmation | Niveau | Preuve |
|---|---|---|
| `DirectorUpdateMode.GameTime` requis | prouvé | `get_timeUpdateMode` |
| vitesse = initiale × TimeScale | prouvé | `0x183C50AF0` |
| retrait si owner absent | prouvé | `TrySync...` faux → `RemoveAt` |
| valeur exacte de `MaxExpectedTimelines` | prouvé (constante) | `DiffableCs` |

**État** : complet.