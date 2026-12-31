# 03 — Dépendances

**Rôle** : qui dépend de quoi dans le domaine objectifs.

---

## 1. Sens des dépendances

```text
Unity.VisualScripting (Unit, WaitUnit, StateGraph)
      ▲ (héritage)
Uncapped.ObjectiveFramework (unités, controller, owner, UI)
      ▲
RGame (conditions, capacités, signaux, UI, Simulation)
      ▲
Assets (ObjectiveDefinition, MissionDefinition, graphes)
```

- Les **unités de graphe** dérivent de `Unity.VisualScripting.Unit` /
  `WaitUnit` (attribut `[UnitCategory("RGame")]`).
- `ObjectiveController` / `ObjectiveOwner` dépendent des **services de jeu**
  (`IGameDependenciesProvider`, `IMenuDependenciesProvider`,
  `IObjectiveController`, `EventHandleManager`, `SignalRouter`).
- Les assets ne référencent que des `AssetReference` / `LocalizedString` /
  `IntKey<T>`.

---

## 2. Dépendances par groupe

| Types | Dépendent de | Utilisés par |
|---|---|---|
| `ObjectiveController`, `ObjectiveOwner`, `MenuObjectiveOwner` | `IGameDependenciesProvider`, `IMenuDependenciesProvider`, `SignalRouter`, `EventHandleManager`, `Addressables`, `Camera` | graphes, `RGameSingleton` |
| Unités de graphe | `ObjectiveOwner`, `IObjectiveContextProvider`, `IEventOwner`, `IGameDependenciesProvider` | StateGraph/macros |
| `ObjectiveDefinition` + dérivés | `LocalizedString`, `IObjectiveMeta`, `Condition`, `CadenceRules` | `ObjectiveController`, graphes |
| `MenuObjectiveStepDefinition`, `TargetPopupUIDefinition` | `ShowUIObject`, `LocalizedString` | unités menu |
| `ObjectiveUIController` | TMP, `UIContainer`, `UILineRenderer`, `PlayableDirector`, `UIButton`, `UITutorialTipController` | `ObjectiveOwner` |
| `RGameObjectiveUIController` | `AudioContainerSourceComponent`, `UIFloatingKeyboardDisplay` | FTUE |
| Contextes (`UIFocusContextValue(s)`, `WorldFocusContextValue`, ...) | `RectTransform`, `Transform`, `Condition` | `IObjectiveContextProvider` |
| Conditions (`Condition[]`) | LOT-11 | `ObjectiveDefinition` |

---

## 3. Points de couplage

| Couplage | Détail | Fiche |
|---|---|---|
| C# ↔ graphe | `ObjectiveController.StartMission` → `StateMachine.Trigger(eventName)` | [`02`](02_flux_execution.md) §2 |
| graphe ↔ C# | `EnterObjective`/`ObjectiveUpdateNode`/`ExitObjective` appellent `ObjectiveOwner` | [`12_unites_visual_scripting.md`](12_unites_visual_scripting.md) |
| objectifs ↔ capacités | `BuildExpansionAbilityGroup`, `ArmyTechUp`, `SpawnUnitTypeOnMarker` | [`../abilities/`](../abilities/README.md) |
| objectifs ↔ signaux | `GameIntroCompletedSignal`, `ReadyToPlaySignal`, `UITutorialBotMatchDialogDismissSignal` | [`../signals/`](../signals/README.md) |
| objectifs ↔ conditions | `ObjectiveDefinition.Conditions`, `ConditionCheck` | LOT-11 |
| objectifs ↔ UI | `ObjectiveUIController`, `Set*` UI | [`13_ui_et_popups.md`](13_ui_et_popups.md) |
| objectifs ↔ Proving Grounds | `ProvingGroundsDefinition` (2 assets) | [`09_modele_de_donnees.md`](09_modele_de_donnees.md) |

---

## 4. Ce que LOT-05 ne duplique pas

| Domaine | Où |
|---|---|
| Slots/ability groups | [`../abilities/`](../abilities/README.md) |
| Signaux | [`../signals/`](../signals/README.md) |
| Écrans / ViewModels | [`../ui_menus/`](../ui_menus/README.md) |
| Conditions concrètes | LOT-11 |
| Cartes/scènes | [`../HDRP/03_scenes_et_cartes.md`](../HDRP/03_scenes_et_cartes.md) |

---

## 5. Voir aussi

- [`02_flux_execution.md`](02_flux_execution.md)
- [`services/README.md`](services/README.md)