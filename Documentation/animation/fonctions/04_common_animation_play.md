# fonctions/04 — `CommonAnimationComponent.Play` (choix et sync)

**Rôle** : prouver le point unique qui crée le runtime et applique la synchro.

**État** : **complet**.

---

## 1. Signature

`AnimationEventRunTime Play(IEventRequirementMonitor eventRequirement,
AnimationEventConfig eventConfig, EventContext context)` — `0x183B9C0F0`.

## 2. Algorithme prouvé

```text
1. vérifier les pré-conditions (eventOwner, animancer)
2. nettoyer l'état (UnpauseGraph 0x180707580)
3. choisir la classe :
      if (eventConfig.Clip is ClipSelectionRandom)
          rt = new AnimationEventRandomRunTime(context, config, animancer, this)   // 0x183BA2960
      else
          rt = new AnimationEventSingleRunTime(context, config, animancer, this)   // 0x183BA56E0
4. rt.Play(eventRequirement)                 // 0x183BA3B30
5. switch (eventConfig.SimSyncMode):
      SetupTime  : progression de setup      -> sinon log "Could not find expected sim setup time! Animation: {0}"
      Activation : progression d'activation  -> sinon log "Could not find expected activation progress! Animation: {0}"
      TechTimer  : progression de tech       -> sinon log "Could not find expected tech progress! Animation: {0}"
      default    : log "No logic specified for sync mechanism: {0}"
6. mettre en cache (_runTimeCache) et retourner rt
```

Preuves : `TypeInfo:AnimationEventRandomRunTime` (`0x186B02A50`),
`AnimationEventSingleRunTime` (`0x186B02A40`), `AnimationSimSyncMode`
(`0x186B02A48`), chaînes `0x186B02970`/`0x186B02998`/`0x186B029A0`/`0x186B02990`.

## 3. Autres méthodes

| Méthode | VA |
|---|---|
| `Inject(IGameDependenciesProvider)` | `0x183B9B770` |
| `Inject(IEventOwner)` | `0x183B9B920` |
| `Initialize()` / `PerformLifetimeInitialization()` | `0x183B9BA20` / `0x183B9BA40` |
| `Release()` | `0x183B9BAE0` |
| `AnimancerTimelineEventTrigger(int)` | `0x183B9CEB0` |
| `StopPlaying()` | `0x183B9D070` |
| `SetTimeScale(float)` | `0x183B9CF10` |

## 4. Réimplémentation

```csharp
public AnimationEventRunTime Play(IEventRequirementMonitor req,
                                  AnimationEventConfig config, EventContext ctx)
{
    AnimationEventRunTime rt = config.Clip is ClipSelectionRandom
        ? new AnimationEventRandomRunTime(ctx, config, _animancer, this)
        : new AnimationEventSingleRunTime(ctx, config, _animancer, this);
    rt.Play(req);

    switch (config.SimSyncMode)
    {
        case AnimationSimSyncMode.SetupTime:  SyncSetup(rt); break;
        case AnimationSimSyncMode.Activation: SyncActivation(rt); break;
        case AnimationSimSyncMode.TechTimer:  SyncTech(rt); break;
        case AnimationSimSyncMode.None: break;
        default: Debug.Log($"No logic specified for sync mechanism: {config.SimSyncMode}"); break;
    }
    _runTimeCache[config] = rt;
    _activeRunTime = rt;
    return rt;
}
```

## 5. Preuves

| Affirmation | Niveau | Preuve |
|---|---|---|
| choix single/random | prouvé | `0x183B9C0F0` |
| modes de sync | prouvé | `AnimationSimSyncMode` + chaînes |
| cache runtime | prouvé | `_runTimeCache` `+0x50` |

**État** : complet.

---

## 6. Voir aussi

- [`../services/03_animancer_bridge.md`](../services/03_animancer_bridge.md)
- [`../10_animancer_et_bridge.md`](../10_animancer_et_bridge.md)