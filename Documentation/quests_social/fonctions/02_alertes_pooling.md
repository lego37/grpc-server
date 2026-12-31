# fonctions/02 — Alertes et pooling

**Rôle** : prouver la création d'alerte et l'abonnement de l'`AlertEventCreator`.
**État** : **complet**.

---

## 1. `AlertContext.Create(AlertEvent, Vector3)` — `0x183B24450`

```text
1. TypeInfo:GenericPool<AlertContext> (0x186AED6D0)
2. Get() -> instance recyclée
3. remplit Type/Priority/Position/... depuis l'AlertEvent + position
4. retourne l'AlertContext
```

## 2. `AlertEventCreator.Initialize` — `0x183B220F0`

```text
1. add_GameCreatedEvent          (0x183E5FA90)
2. add_SimulationShutdownEvent   (0x183E60230)
```

`AlertEventCreator` s'abonne ainsi à la création de partie et à l'arrêt de la
simulation pour gérer les alertes contextuelles (welcome back, game won/lost,
sudden death, tech, ressources insuffisantes, ...).

## 3. Réimplémentation

```csharp
// AlertContext.Create — 0x183B24450
public static AlertContext Create(AlertEvent alertEvent, Vector3 position)
{
    var ctx = GenericPool<AlertContext>.Get();
    ctx.Type = alertEvent.Type;
    ctx.Priority = alertEvent.Priority;
    ctx.Position = position;
    // ... radius / flags ...
    return ctx;
}
```

```csharp
// AlertEventCreator — 0x183B220F0
public override void Initialize()
{
    simulation.GameCreatedEvent += OnGameCreated;
    simulation.SimulationShutdownEvent += OnSimulationShutdown;
}

public override void Release()
{
    simulation.GameCreatedEvent -= OnGameCreated;
    simulation.SimulationShutdownEvent -= OnSimulationShutdown;
}
```

## 4. Preuves

| Affirmation | Niveau | Preuve |
|---|---|---|
| pooling `AlertContext` | prouvé | `0x183B24450` |
| abonnements | prouvé | `0x183B220F0` |
| 24 requirements | prouvé | `_quest_api.txt` |

**État** : complet.

---

## 5. Voir aussi

- [`../02_alertes_et_pings.md`](../02_alertes_et_pings.md)
- [`../services/02_alertes_et_pings.md`](../services/02_alertes_et_pings.md)