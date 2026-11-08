# fonctions/02 — Évaluation des labels

**Rôle** : prouver comment une condition décide à partir des labels.
**État** : **complet**.

---

## 1. `CheckCurrentSimFrameLabelRequirement` — `0x183BD0D30`

```csharp
static bool CheckCurrentSimFrameLabelRequirement(
    Simulation simulation,
    PresentationComponentBuffers presentationBuffers,
    uint entityId,
    LabelFilter labelFilter,
    PresentationLabelFilter presentationLabelFilter);
```

Séquence :

```text
1. lit IReadOnlySimFrameCollection (0x186B36F70)
2. lit IReadOnlySimFrameComponentBuffers (0x186B36F28)
3. si entityId == -1 (uint.MaxValue) : cas particulier (SparseSet)
4. frame = simulation.CurrentFrame
5. unitLabels = frame.LabelBuffer                    // CachedLabelSet<UnitLabelType>
6. presLabels = frame.PresentationLabelBuffer        // CachedLabelSet<PresentationLabelType>
7. return EventCheckUtil.PassesSimFrameLabels(...)   0x183BD12B0
```

## 2. `PassesSimFrameLabels` — `0x183BD12B0` (`EventCheckUtil`)

```csharp
static bool PassesSimFrameLabels(
    UnitLabelCache unitLabelCache,
    PresentationLabelCache presentationLabelCache,
    IReadOnlyNativeSparseDataSet<CachedLabelSet<UnitLabelType>> unitLabels,
    IReadOnlyComponentBuffer<CachedLabelSet<PresentationLabelType>> presLabels,
    uint entityId,
    LabelFilter labelFilter,
    PresentationLabelFilter presentationLabelFilter);
```

- lit `IReadOnlySparseDataSet_Common<CachedLabelSet<UnitLabelType>>`
  (`0x186AD29E8`) ;
- combine le filtre d'entité (`LabelFilter` = `GenericLabelFilter<EntityLabel>`)
  et le filtre de présentation (`PresentationLabelFilter`) ;
- renvoie `true` si l'entité passe les deux.

## 3. `CheckLabelTriggerCondition` — `0x183BD0EE0`

```csharp
static bool CheckLabelTriggerCondition(EventContext ctx,
                                       LabelFilter labelFilter,
                                       PresentationLabelFilter presFilter);
```

Séquence : `CheckCurrentSimFrameLabelRequirement` puis, si vrai,
relecture des buffers de frame → `PassesSimFrameLabels`. Utilisée par
`LabelFilterPrereq.Evaluate` (`0x183BDB120`).

## 4. Promoteurs

| Condition/Exigence | VA | Appel |
|---|---|---|
| `SelfLabelCondition.Evaluate` | `0x183BC6E10` | `CheckCurrentSimFrameLabelRequirement` |
| `TargetLabelCondition.Evaluate` | `0x183BC6C50` | idem (exige `IUnitTargetInputData`) |
| `LabelFilterPrereq.Evaluate` | `0x183BDB120` | `CheckLabelTriggerCondition` |
| `StateLabelRequirement.Evaluate` | `0x183BE3F20` | idem + prérequis d'état |

`TargetLabelCondition.Evaluate` loggue
`"no target input provided, talk with programmer to get those data provided to
use this condition"` (`0x186B0AB08`) si `IUnitTargetInputData`
(`0x186B0AAF8`) est absent.

## 5. Réimplémentation

```csharp
static bool CheckCurrentSimFrameLabelRequirement(Simulation sim,
    PresentationComponentBuffers pres, uint entityId,
    LabelFilter lf, PresentationLabelFilter plf)
{
    var frame = sim.CurrentFrame;
    return EventCheckUtil.PassesSimFrameLabels(
        frame.UnitLabelCache, sim.PresentationLabelCache,
        frame.LabelBuffer, frame.PresentationLabelBuffer,
        entityId, lf, plf);
}
```

## 6. Preuves

| Affirmation | Niveau | Preuve |
|---|---|---|
| `CheckCurrentSimFrameLabelRequirement` → `PassesSimFrameLabels` | prouvé | `0x183BD0D30` |
| buffers label unité + présentation | prouvé | `0x183BD12B0` |
| `CheckLabelTriggerCondition` | prouvé | `0x183BD0EE0` |
| message `TargetLabelCondition` | prouvé | `0x186B0AB08` |

**État** : complet.

---

## 7. Voir aussi

- [`../11_labels_et_caches.md`](../11_labels_et_caches.md)
- [`04_labels_cache.md`](04_labels_cache.md)
