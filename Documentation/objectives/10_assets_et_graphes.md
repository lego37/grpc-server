# 10 — Assets et graphes

**Rôle** : où sont les 207 assets, comment ils sont sérialisés, et comment lire
les graphes.

---

## 1. Localisation des assets

| Type | Dossier | Nombre |
|---|---|---:|
| `ObjectiveDefinition` | `Assets/MonoBehaviour/` | 136 |
| `DynamicTutorialTipDefinition` | idem | 26 |
| `MenuObjectiveStepDefinition` | idem | 22 |
| `DynamicTutorialTipGroupDefinition` | idem | 16 |
| `ProvingGroundsDefinition` | `Assets/` | 2 |
| `OpponentObjectiveDefinition` | `Assets/MonoBehaviour/` | 1 |
| `MissionDefinition` | `Assets/MonoBehaviour/` | 1 |
| `ObjectiveController` | `Assets/RGame/Content/FTUE/` | 1 |
| **StateGraph** | `Assets/MonoBehaviour/` | 2 |
| **Macros** | `Assets/MonoBehaviour/` | 2 |

Noms d'exemples : `0_AttackFailure`, `0_IntelligenceBarHide`,
`10_BuildAnArmy_1_BigArmy_SelectHQ`, `11_AttackCore_3_Target`,
`PG00_Tip_Expand`, `DeckEdit_GuardianShield_01_UnitSlotStep`,
`2_8_OpponentBuildCounter`, `DefaultFTUETutorialMission`.

---

## 2. `ObjectiveDefinition` — sérialisation

Un asset type (`0_AttackFailure`) :

```yaml
m_Script: {fileID: 868490889, guid: dd44eea...}
Title: { m_TableReference..., m_TableEntryReference... }
Description: { ... }
Dependency: {fileID: 0}
SkipIfObjectiveComplete: {fileID: 0}
CleanUpTaskHistory_OnEnter: 0
ShouldShowPointer: 0
MetaDataArray:
- rid: 2482092632116559885
Conditions:
- rid: 4072602535880818697
references:
  RefIds:
  - rid: 2482092632116559885
    type: {class: UIElementFlag, ns: Uncapped.ObjectiveFramework, asm: RGame.ObjectiveFramework}
    data: { ShowObjective: 0, ShowHighlight: 0, ... }
  - rid: 4072602535880818697
    type: {class: AllUnitsKilledCondition, ns: Uncapped, asm: RGame}
    data: { LogicOperator: 0, ArmyId: 0, Exclude: [...] }
```

**Conséquence** : les `MetaDataArray` et `Conditions` sont des objets
**polymorphes** sérialisés par `rid` + `type` ; il faut le nom de classe pour
savoir ce qu'ils font. Le `data` porte les champs.

---

## 3. StateGraph `FTUEtutorial`

- 3 états (`FlowState`) et 3 transitions (`FlowStateTransition`).
- État `3` (départ) : 1 unité (`OnEnterState`).
- État `15` : **202 unités** — séquence FTUE :
  - `SetArmyResources` (13), `SpawnUnitTypeOnMarker` (9),
    `CleanUpHistory` (7), `TogglePlayerInputState` (5), `CleanUpStats` (5),
    `HighlightResourcesUI` (5), `SetAbilityButtonStateOverrides` (4),
    `FindAbilityButton` (4), `ArmyTechUp` (2), `CameraToMapMarker` (2),
    `ArmyBuildExpansion` (2), `SpawnUIGameObject`, `DestroyGameObject`,
    `FindBuildUnitButton`, `ZipTie`, + unités Visual Scripting génériques.
- État `825` : **141 unités** — tutoriel combat :
  - `SpawnUnitTypeOnMarker` (12), `SetArmyResources` (10),
    `CleanUpHistory` (5), `HideCounterSquare` (5), `CleanUpStats` (4),
    `HighlightCounterSquare` (3), `ArmyBuildExpansion` (2),
    `TogglePlayerInputState` (2), `ConditionPrewarm`, `ArmyTechUp`,
    `AttackMoveArmyToMarker`, `CameraToMapMarker`, ...
- Transitions :
  - `3 → 15` sur **`Tutorial1`** ;
  - `3 → 825` sur **`Tutorial2`** ;
  - `15 → 825` sur **`Tutorial2`**.

## 4. StateGraph `MainMenuTutorial`

6 états, 10 transitions :

| Transition | Événement |
|---|---|
| `3 → 15` | `StartProvingGroundsTutorial` |
| `15 → 3` | `EndTutorial` |
| `3 → 86` | `StartDeckBuildingTutorial` |
| `86 → 3` | `EndTutorial` |
| `3 → 292` | `StartDeckBuildingGuardianShieldTutorial` |
| `292 → 3` | `EndTutorial` |
| `3 → 450` | `HighlightPractiveVAI` |
| `450 → 3` | `EndTutorial` |
| `3 → 482` | `StartDeckRecommendationTutorial` |
| `482 → 3` | `EndTutorial` |

Contenu des états :

| État | Unités |
|---:|---|
| `3` | `OnEnterState` |
| `15` | `HighlightMainMenuButton`, `HighlightProvingGroundsReward`, `UnloadUIObject`, `WaitForScreenTransition`, `WaitForAnyScreenTransition`, `MarkMainMenuTutorialComplete`, `EndMainMenuTutorial` |
| `86` | `HighlightDeckEdit`, `HighlightEquipFromUnitSelect`, `HighlightDeckAbilitySlot`, `SelectUnitFromUnitSelect`, `HighlightAbilityFromUnitSelect`, `Wait*`, `UnloadUIObject`, `EndMainMenuTutorial` |
| `292` | idem + `TogglePlayerInputState`, `MarkMainMenuTutorialComplete` |
| `450` | `HighlightMainMenuButton`, `WaitForAnyScreenTransition`, `UnloadUIObject`, `WaitForSecondsUnit`, `EndMainMenuTutorial` |
| `482` | `HighlightDeckRecommendationUIElement`, `WaitForAnyRecommendedDeckSelected`, `HighlightMainMenuButton`, `MarkMainMenuTutorialComplete`, `EndMainMenuTutorial` |

## 5. Macros

### `AttackMissionCommon` (40 éléments)

- `ConditionCheck` × 2 (avec `ObjectiveDefinition` index 1 et 4) ;
- `If` × 2 ;
- `SubgraphUnit` × 4 (macros imbriquées).

### `ObjectiveStage` (52 éléments)

- `EnterObjective` (1), `ObjectiveUpdateNode` (1), `ExitObjective` (1) ;
- `SwitchOnEnum` × 2, `If` × 2, `InvokeMember` × 6, `GetVariable`, `Expose`.

C'est la **séquence de base** d'un objectif : entrer → attendre le statut →
sortir.

---

## 6. Lecture des `_objectReferences`

Les `Literal` des graphes référencent les assets par **index** dans
`_objectReferences` (liste de `{fileID, guid}`), pas par nom. Pour retrouver un
`ObjectiveDefinition` précis :

1. lire l'index dans l'unité (`"value":{"$content":<index>}`) ;
2. prendre `_objectReferences[index]` ;
3. résoudre le GUID (asset correspondant).

Outils : `_objectives_graph.py` (résumé) + inspection manuelle du YAML.

---

## 7. Voir aussi

- [`annexes/graphes.md`](annexes/graphes.md)
- [`00_sources_et_preuves.md`](00_sources_et_preuves.md)
- [`06_recettes.md`](06_recettes.md) §2