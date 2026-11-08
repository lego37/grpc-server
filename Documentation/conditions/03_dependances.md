# 03 — Dépendances

**Rôle** : qui dépend de quoi dans les conditions, exigences et labels.

---

## 1. Sens des dépendances

```text
UnityEngine (ScriptableObject, LocalizedString, MonoBehaviour)
      ▲
Uncapped : EventContext, IContextValue, EntityState, EntityOwner,
      LabelFilter, PresentationLabelFilter, CachedLabelSet<T>, LabelSetCache<T>
      ▲
Conditions (55) + Exigences (25) + Labels (26) + Filtres de quête (6)
      ▲
Services : Simulation, IGameDependenciesProvider, IEventOwner, EventRunner,
      CommandPanel, UIIntelligenceBar, ControlGroupPanel, TailoredUXManager
      ▲
EventOwner / EventRunner (déclenchement, voir vfx/03)
Moteur natif IA (AIProgram) via AIManager.UpdateLabelBufferFromSim
```

---

## 2. Dépendances par groupe

| Groupe | Dépend de | Utilisé par |
|---|---|---|
| `Condition` | `IEvaluateContextConditional`, `EventContext`, `LogicOperator` | `GroupCondition`, `NotCondition`, `EventRequirementElement.Conditions` |
| `IEvaluateContextConditional` | `IEvaluateContext`, `LogicOperator` | `EvaluateRequirement` |
| `IEventRequirement` | `IEvaluateContext` | `EventRequirementElement`, `RequirementList` |
| `IEventRequirementMonitor` | `IEventRequirement`, `EventContext` | `EventRequirementElement`, `RequirementContextData` |
| conditions de label | `LabelFilter`, `PresentationLabelFilter`, `CheckCurrentSimFrameLabelRequirement` | événements unité/UI |
| `LabelFilter` | `GenericLabelFilter<EntityLabel>` | `Prerequisite`, `EntityStatePrereq`, `TotalOfUnitTypeInPlay`, ... |
| `PresentationLabelFilter` | `GenericLabelFilter<PresentationLabel>` | `SelfLabelCondition`, `TargetLabelCondition`, `StateLabelRequirement` |
| `PresentationLabelCache` | `LabelSetCache<SimPresentationLabelType>`, `LabelSetCache<PresentationLabelType>`, `SparseSet` | `CheckCurrentSimFrameLabelRequirement` |
| `EventRequirementConditional` | `IntKey<EventRequirementElement>`, `StaticTables`, `EventRequirementElement` | `RequirementList` |
| conditions combat | `IReadOnlySimFrameCollection`, `IReadOnlySimFrameComponentBuffers`, `TotalUnitTypeProduced` counters | `EventRequirementElement` |
| filtres de quête | `QuestRuntimeState`, `TailoredUXManager` | `QuestFilterManager` |
| `IEventRequirementMonitor` | `EventCheckUtil.PassesSimFrameLabels` | `EventRequirementElement` |

---

## 3. Points de couplage

| Couplage | Détail | Fiche |
|---|---|---|
| conditions ↔ événements | `EventRequirementElement.Conditions` | [`12`](12_exigences_evenement.md), vfx/03 |
| conditions ↔ labels | `LabelFilter`/`PresentationLabelFilter` | [`11`](11_labels_et_caches.md) |
| labels ↔ IA | `AIManager.UpdateLabelBufferFromSim` | [`../ai_managed/11`](../ai_managed/11_lien_natif.md) |
| conditions ↔ aptitudes | `AbilityGroup`, `AbilityButton` | LOT-04 (`abilities/`) |
| conditions ↔ objectifs | `ObjectiveDefinition` | LOT-05 (`objectives/`) |
| conditions ↔ quêtes | `QuestRuntimeState`, `TailoredUXManager` | LOT-14 (`quests/`, à venir) |
| conditions ↔ unités | `UnitType`, `IntKey<UnitType>` | LOT-04/LOT-08 |
| conditions ↔ carte | `MapMarkerDef`, `MapMarker` | LOT-13 (`map/`, à venir) |
| conditions ↔ UI | `CommandPanel`, `UIIntelligenceBar`, `ControlGroupPanel` | LOT-12 (à venir) |

---

## 4. Ce que LOT-11 ne duplique pas

| Domaine | Où |
|---|---|
| pipeline d'événements (`EventOwner`, `EventRunner`, `EventContext`) | [`../vfx/03`](../vfx/03_evenements_et_eventowner.md) |
| moteur flou natif | [`../IA_Navigation_Collisions/`](../IA_Navigation_Collisions/README.md) |
| IA managée (consommation des labels) | [`../ai_managed/`](../ai_managed/README.md) |
| `EntityConfig` (prédicats, valeurs) | [`../entity_config/`](../entity_config/README.md) |
| aptitudes | LOT-04 (`abilities/`) |
| objectifs | LOT-05 (`objectives/`) |
| UI | LOT-12 (à venir) |

---

## 5. Dépendances de génération

- `CachedLabelSet<T>` / `LabelSetCache<T>` sont **générés** (`RGame.Generated`) :
  ne pas les éditer.
- `GenericLabelFilter<TElement>` est **générique** : son corps n'est pas indexé ;
  comportement prouvé par `CheckCurrentSimFrameLabelRequirement`.
- `IntKey<EventRequirementElement>`, `IntKey<EntityLabel>`, ... nécessitent la
  table correspondante chargée (`EntityLabelTable`, `PresentationLabelTable`,
  `EventRequirementTable`).
- Les conditions économiques (`FundCondition`, `SupplyCondition`) lisent les
  buffers via `IGameDependenciesProvider` → `Simulation`.

---

## 6. Voir aussi

- [`02_flux_execution.md`](02_flux_execution.md)
- [`services/README.md`](services/README.md)
