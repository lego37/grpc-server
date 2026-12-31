# 02 — Flux d'exécution

**Rôle** : du label de simulation à la décision d'événement, puis au moteur IA.

---

## 1. Vue d'ensemble

```text
[simulation]
  Simulation (frame N)
    -> UnitLabelCache          (labels unité, UnitLabelType)
    -> SimPresentationLabelBuffer (SimPresentationLabelType)
    -> LabelRegistry

[presentation]
  PresentationLabelCache.SyncSimFedLabels()        0x18377FCD0
    _simPresentationLabelsCache (LabelSetCache<SimPresentationLabelType>)
    -> _simToPresSetMap -> _presentationLabelsCache

[évaluation d'un événement]
  EventOwner / EventRunner
    -> EventTriggerRequirementCache.RegisterRequirementEvents(...)
    -> par événement : condition.Evaluate(EventContext)   (sous-classe)
         - GroupCondition/NotCondition -> EvaluateRequirement  0x183BD1650
         - conditions de label -> CheckCurrentSimFrameLabelRequirement 0x183BD0D30
              -> PassesSimFrameLabels                           0x183BD12B0

[exigence]
  EventRequirementElement (IEventRequirementMonitor)
    -> MeetRequirement(ctx) / IsRepresentativeRequirement(ctx)
  EventRequirementConditional.ResolveEventRequirement()  0x183BDA680

[lien IA natif]
  AIManager.UpdateLabelBufferFromSim(LabelRegistryType)  0x183B972B0
    -> Simulation.TryUpdateSimLabelsBuffer               0x183E626D0
    -> AIProgram.* (delegate natif)
```

---

## 2. Évaluation d'une condition

| Étape | Méthode | VA |
|---|---|---|
| combiner des conditions | `EvaluateRequirement(conditional[], ctx)` | `0x183BD1650` |
| `GroupCondition` | `Evaluate` | `0x183BC31F0` |
| `NotCondition` | `Evaluate` | `0x183BC4140` |
| condition de label (self) | `SelfLabelCondition.Evaluate` | `0x183BC6E10` |
| condition de label (cible) | `TargetLabelCondition.Evaluate` | `0x183BC6C50` |
| label courant de frame | `CheckCurrentSimFrameLabelRequirement` | `0x183BD0D30` |
| test effectif | `PassesSimFrameLabels` | `0x183BD12B0` |
| déclenchement label | `CheckLabelTriggerCondition` | `0x183BD0EE0` |

`EvaluateRequirement` (`0x183BD1650`) parcourt le tableau de
`IEvaluateContextConditional` et combine les résultats selon le `LogicOperator`
de chacun : `cmp r14d, 2` distingue `OR` (2) ; `AND` (1) exige que tous soient
vrais. `Default` (0) est traité comme `AND`.

---

## 3. Conditions par genre

| Genre | Exemple | VA |
|---|---|---|
| fonds | `FundCondition.Evaluate` | `0x183BC2DE0` |
| ravitaillement | `SupplyCondition.Evaluate` | `0x183BC63F0` |
| temps de jeu | `GameTimeCondition.Evaluate` | `0x183BC3150` |
| mode de jeu | `GameModeCondition.Evaluate` | `0x183BC3020` |
| attente | `WaitTimeCondition.Evaluate` | `0x183BCF9A0` |
| tech | `TechUpCondition.Evaluate` | `0x183BC70A0` |
| unités | `TotalOfUnitTypeInPlay.Evaluate` | `0x183BC9160` |
| unités produites | `UnitTypeProduced.Evaluate` | `0x183BCC380` |
| unités tuées | `UnitTypeKilled.Evaluate` | `0x183BCBA20` |
| état | `InStateCondition.Evaluate` | `0x183BC37C0` |
| sortie d'état | `ExitStateCondition.Evaluate` | `0x183BC2B10` |
| objectif | `ObjectiveCondition.Evaluate` | `0x183BC41F0` |

---

## 4. Exigences d'état

| Type | Comportement prouvé | VA |
|---|---|---|
| `FromToStateRequirement` | compare `PrevState`==`From` (`+0x10`) et `State`==`To` (`+0x14`) | `0x183BD9BA0` |
| `ToStateRequirement` | compare `State`==`State` (`+0x10`) | `0x183BE4A60` |
| `StateLabelRequirement` | vérifie `Prereq` (`AnyState`,`From`,`State`) puis `CheckCurrentSimFrameLabelRequirement` | `0x183BE3F20` |
| `LabelFilterPrereq` | `CheckLabelTriggerCondition` puis `CheckCurrentSimFrameLabelRequirement` | `0x183BDB120` |

`FromToStateRequirement.Evaluate` lit `IEventOwner.get_EventOwner()`
(`0x183BD1880`) puis `get_PrevState()` (`0x183C6F1E0`) / `get_State()`
(`0x183C6F130`).

---

## 5. Résolution d'exigence

`EventRequirementConditional.ResolveEventRequirement` (`0x183BDA680`) :

```text
si EventRequirementFromTable (+0x10) == -1 :
    return CustomRequirement (+0x18)
sinon :
    return StaticTables.Get(EventRequirementFromTable)   ; IntKey<EventRequirementElement>
```

Types `StaticTables` (`0x186B41368`) et `IntKey<EventRequirementElement>`
(`0x186B174A8`).

---

## 6. Sync des labels

`PresentationLabelCache.SyncSimFedLabels` (`0x18377FCD0`) parcourt
`_simPresentationLabelsCache` et met à jour `_workingLabelSet` et
`_simToPresSetMap` ; le cache présentation est ensuite lu par
`CheckCurrentSimFrameLabelRequirement`.

---

## 7. Lien IA natif

`AIManager.UpdateLabelBufferFromSim(LabelRegistryType)` (`0x183B972B0`) :

```text
1. Simulation.TryUpdateSimLabelsBuffer(LabelRegistryType)   0x183E626D0
   -> Nullable<NativeArray<byte>>
2. si présent : AIProgram.<delegate>(ptr, size)             (TypeInfo:AIProgram)
3. NativeArray dispose (Allocator)
```

Message d'erreur : `"The NativeArray can not be Disposed because it was not
allocated with a valid allocator."` (`0x186AD95D8`).

---

## 8. Ordre d'exécution (prouvé)

```text
1. Simulation met à jour les labels (Unit + SimPresentation)
2. PresentationLabelCache.SyncSimFedLabels
3. EventOwner.EventRunner construit EventTriggerRequirementCache
4. par événement : Condition.Evaluate -> (combineur / labels) -> bool
5. IEventRequirementMonitor.MeetRequirement décide
6. AIManager.UpdateLabelBufferFromSim pousse les labels au natif IA
```

---

## 9. Voir aussi

- [`09_contrat_conditions.md`](09_contrat_conditions.md)
- [`11_labels_et_caches.md`](11_labels_et_caches.md)
- [`12_exigences_evenement.md`](12_exigences_evenement.md)
- [`../vfx/03_evenements_et_eventowner.md`](../vfx/03_evenements_et_eventowner.md)
