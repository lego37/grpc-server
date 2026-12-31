# 12 — Unités de graphe Visual Scripting

**Rôle** : décrire les **45 unités** personnalisées (`Uncapped.ObjectiveFramework.*`,
catégorie `RGame`) qui composent les missions, et les unités Visual Scripting
génériques utilisées.

---

## 1. Contrat

- Les unités dérivent de `Unity.VisualScripting.Unit` (action) ou `WaitUnit`
  (attente asynchrone).
- Les ports sont des `ValueInput` / `ValueOutput` / `ControlInput` /
  `ControlOutput` déclarés dans `Definition()`.
- Les unités d'attente implémentent `protected override IEnumerator Await(Flow flow)`.
- Les unités « événement » (`WaitFor*`) attendent un événement du jeu puis
  sortent par `Exit`/`Finish`.

## 2. Catégories fonctionnelles

| Catégorie | Unités |
|---|---|
| Armée / économie | `ArmyBuildExpansion`, `ArmyTechUp`, `SetArmyResources`, `BuildExpansion` (via owner), `SetRallyPoint` |
| Production / spawn | `SpawnUnitTypeOnMarker`, `ExtractProductionUnit`, `SpawnUIGameObject` |
| Déplacement / caméra | `AttackMoveArmyToMarker`, `AttackMoveLastProducedUnitsToMarker`, `CameraToMapMarker`, `FocusOnLocation`, `FocusLastUnit` |
| Attente | `WaitForArmyWin`, `WaitForUnitSpawn`, `WaitForScreenTransition`, `WaitForAnyScreenTransition`, `WaitForInputState`, `WaitForAnyRecommendedDeckSelected` |
| Objectif | `EnterObjective`, `EnterOpponentObjective`, `ObjectiveUpdateNode`, `ExitObjective`, `ConditionCheck`, `ConditionPrewarm`, `CleanUpHistory`, `CleanUpStats` |
| UI / highlight | `FindAbilityButton`, `FindBuildUnitButton`, `HighlightCounterSquare`, `HideCounterSquare`, `HighlightDeckEdit`, `HighlightMainMenuButton`, `HighlightResourcesUI`, `HighlightDeckRecommendationUIElement`, `HighlightAbilityFromUnitSelect`, `HighlightDeckAbilitySlot`, `HighlightEquipFromUnitSelect`, `HighlightProvingGroundsReward`, `SelectUnitFromUnitSelect`, `UseHighlightArrowDirection` |
| Input | `TogglePlayerInputState` |
| Audio / objet | `PlayAudio`, `PlayAudioContainer`, `DestroyGameObject`, `UnloadUIObject`, `ReleasePopup` |
| Méta / flags | `MarkFTUEFullyComplete`, `MarkMainMenuTutorialComplete`, `EndMainMenuTutorial`, `SetAbilityButtonStateOverrides`, `SetAllowRangePreview`, `SetTrackUnitsProduced` |
| Divers | `ZipTie` |

## 3. Table des unités et de leurs ports

| Unite | Base | Ports (offset) | Await |
|---|---|---|---|
| `ArmyBuildExpansion` | `Unit` | ValueInput ArmyId@144 ; ControlInput Enter@152 ; ControlOutput Exit@160 | non |
| `ArmyTechUp` | `Unit` | ValueInput ArmyId@144 ; ValueInput TechUpAbility@152 ; ControlInput Enter@160 ; ControlOutput Exit@168 | non |
| `AttackMoveArmyToMarker` | `Unit` | ValueInput MapMarker@144 ; ValueInput ArmyId@152 ; ValueInput PerspectiveArmyId@160 ; ControlInput Enter@168 ; ControlOutput Exit@176 | non |
| `AttackMoveLastProducedUnitsToMarker` | `Unit` | ValueInput TargetMapMarker@144 ; ValueInput ArmyId@152 ; ValueInput PerspectiveArmyId@160 ; ControlInput Enter@168 ; ControlOutput Exit@176 | non |
| `CameraToMapMarker` | `WaitUnit` | ValueInput MapMarker@160 | oui |
| `CleanUpHistory` | `WaitUnit` | ValueInput CleanUpTask@160 ; ValueInput CleanUpStats@168 ; ValueInput Seconds@176 | oui |
| `CleanUpStats` | `Unit` | ValueInput StatsType@144 ; ControlInput Enter@152 ; ControlOutput Exit@160 | non |
| `ConditionCheck` | `Unit` | ValueInput DefaultBehavior@152 ; ValueOutput Result@160 ; ControlInput Enter@168 ; ControlOutput Exit@176 | non |
| `ConditionPrewarm` | `Unit` | ControlInput Enter@152 ; ControlOutput Exit@160 | non |
| `DestroyGameObject` | `WaitUnit` | ÔÇö | oui |
| `EndMainMenuTutorial` | `Unit` | ControlInput Enter@144 ; ControlOutput Exit@152 | non |
| `EnterObjective` | `WaitUnit` | ÔÇö | oui |
| `EnterOpponentObjective` | `WaitUnit` | ÔÇö | oui |
| `ExitObjective` | `WaitUnit` | ÔÇö | oui |
| `ExtractProductionUnit` | `WaitUnit` | ÔÇö | oui |
| `FindAbilityButton` | `Unit` | ValueInput Ability@144 ; ValueOutput AbilityButtonAction@152 ; ValueOutput UITransform@160 ; ControlInput Enter@168 ; ControlOutput Exit@176 | non |
| `FindBuildUnitButton` | `WaitUnit` | ÔÇö | oui |
| `HideCounterSquare` | `Unit` | ControlInput Enter@144 ; ControlOutput Exit@152 | non |
| `HighlightAbilityFromUnitSelect` | `WaitUnit` | ValueInput UnitType@160 ; ValueInput AbilityStepDefinition@168 ; ValueInput WaitTime@176 ; ValueOutput Success@184 ; ValueOutput BackToUnitSelect@192 ; ValueOutput TargetUnitEquipped@200 | oui |
| `HighlightCounterSquare` | `Unit` | ValueInput SmallVsAntiBig@144 ; ValueInput BigVsSplash@152 ; ValueInput SplashVsSmall@160 ; ValueInput AntiBigVsBig@168 ; ControlInput Enter@176 ; ControlOutput Exit@184 | non |
| `HighlightDeckAbilitySlot` | `WaitUnit` | ValueInput Ability@160 ; ValueInput StepDefinition@168 ; ValueInput DragStepDefinition@176 ; ValueOutput Success@184 | oui |
| `HighlightDeckEdit` | `Unit` | ValueInput Target@144 ; ValueInput Slot@152 ; ValueInput StepDefinition@160 ; ValueInput Mandatory@168 ; ValueOutput HighlighterInstance@176 ; ValueOutput Success@184 ; ControlInput Enter@208 ; ControlOutput Exit@216 | non |
| `HighlightDeckRecommendationUIElement` | `WaitUnit` | ValueInput HighlightTarget@160 ; ValueInput StepDefinition@168 ; ValueInput Mandatory@176 | oui |
| `HighlightEquipFromUnitSelect` | `WaitUnit` | ValueInput UnitType@160 ; ValueInput EquipStepDefinition@168 ; ValueInput Mandatory@176 ; ValueOutput Success@184 ; ValueOutput BackToUnitSelect@192 | oui |
| `HighlightMainMenuButton` | `WaitUnit` | ValueInput Button@160 ; ValueInput StepDefinition@168 ; ValueInput Mandatory@176 | oui |
| `HighlightProvingGroundsReward` | `WaitUnit` | ValueInput WaitTime@160 ; ValueInput RewardHighlightDefinition@168 ; ValueInput BackHighlightDefinition@176 | oui |
| `HighlightResourcesUI` | `Unit` | ValueInput Visible@144 ; ControlInput Enter@152 ; ControlOutput Exit@160 | non |
| `MarkMainMenuTutorialComplete` | `Unit` | ValueInput TutorialFlag@144 ; ControlInput Enter@152 ; ControlOutput Exit@160 | non |
| `ObjectiveUpdateNode` | `WaitUnit` | ValueOutput Status@160 | oui |
| `PlayAudioContainer` | `Unit` | ControlInput Enter@152 ; ControlOutput Exit@160 | non |
| `SelectUnitFromUnitSelect` | `WaitUnit` | ValueInput UnitType@160 ; ValueInput UnitStepDefinition@168 ; ValueInput Mandatory@176 ; ValueOutput Success@184 | oui |
| `SetAbilityButtonStateOverrides` | `WaitUnit` | ValueInput AbilityButtonAction@160 ; ValueInput StateOverrides@168 | oui |
| `SetArmyResources` | `Unit` | ValueInput Primary@144 ; ValueInput Secondary@152 ; ValueInput ArmyId@160 ; ControlInput Enter@168 ; ControlOutput Exit@176 | non |
| `SetRallyPoint` | `WaitUnit` | ValueInput MapMarker@160 ; ValueInput AsArmyId@168 | oui |
| `SetTrackUnitsProduced` | `Unit` | ValueInput Enable@144 ; ControlInput Enter@152 ; ControlOutput Exit@160 | non |
| `SpawnUIGameObject` | `WaitUnit` | ÔÇö | oui |
| `SpawnUnitTypeOnMarker` | `Unit` | ValueInput MapMarker@144 ; ValueInput UnitDefinition@152 ; ValueInput Count@160 ; ValueInput SpawnAsArmyId@168 ; ControlInput Enter@176 ; ControlOutput Exit@184 | non |
| `TogglePlayerInputState` | `WaitUnit` | ValueInput Enabled@160 | oui |
| `UnloadUIObject` | `Unit` | ValueInput Instance@144 ; ControlInput Enter@152 ; ControlOutput Exit@160 | non |
| `WaitForAnyRecommendedDeckSelected` | `WaitUnit` | ValueInput MaximumWaitTime@160 ; ValueOutput AnyDeckSelected@168 | oui |
| `WaitForAnyScreenTransition` | `WaitUnit` | ÔÇö | oui |
| `WaitForArmyWin` | `Unit` | ControlInput Enter@168 ; ControlOutput Army0@176 ; ControlOutput Army1@184 | oui |
| `WaitForScreenTransition` | `WaitUnit` | ValueInput TargetScreen@160 ; ValueOutput HasReachedTarget@168 ; ValueOutput ScreenReached@176 | oui |
| `WaitForUnitSpawn` | `WaitUnit` | ÔÇö | oui |
| `ZipTie` | `Unit` | ControlInput Enter@144 ; ControlOutput Exit@152 | non |

<!-- 45 unites -->

---

## 4. Comportements notables

### `ObjectiveUpdateNode` (`WaitUnit`)

- port `Status` (`ValueOutput`, `ObjectiveStatus`) ;
- `Await(Flow)` : boucle jusqu'à ce que `ObjectiveOwner.GetObjectiveStatus()`
  ne soit plus `Pending` ; expose le statut puis sort.
- Preuve : `GetStatus` (`0x180929E70`), `Await` (`0x183D95D40`),
  `d__7.MoveNext` (`0x183D95E40`).

### `EnterObjective` (`WaitUnit`)

- `ObjectiveDefinition` (`ValueInput`), `Status` / `ShouldShowPointer`
  (`ValueOutput`) ;
- `Await` : appelle `ObjectiveOwner.EnterObjective()` puis attend la fin ;
- Preuve : `Await` (`0x183D8A2E0`), `d__5.MoveNext` (`0x183D8A670`).

### `ExitObjective` (`WaitUnit`)

- `Status` (`ValueInput`) ; `Await` : `ObjectiveOwner.ExitObjective(status, skip)`.

### `ConditionCheck`

- `ObjectiveDefinition`, `DefaultBehavior`, `Result` (`ValueOutput<bool>`),
  `Enter`/`Exit` ;
- évalue les conditions de l'objectif ; `_checkResult` mémorise le résultat.

### `ConditionPrewarm`

- `ObjectiveDefinition` ; préchauffe les conditions (`PrewarmConditions`).

### `CleanUpHistory` (`WaitUnit`)

- `CleanUpTask`, `CleanUpStats`, `Seconds` ; nettoie l'historique (avec délai
  optionnel).

### `SetArmyResources`

- `Primary`, `Secondary`, `ArmyId` ; appelle `ObjectiveOwner.SetResources`.

### `SpawnUnitTypeOnMarker`

- `MapMarker`, `UnitDefinition`, `Count`, `SpawnAsArmyId` ; spawn.

### `ArmyBuildExpansion` / `ArmyTechUp`

- `ArmyId` (+ `TechUpAbility` pour `ArmyTechUp`) ; construisent/upgradent.

### `HighlightCounterSquare` / `HideCounterSquare`

- flags `SmallVsAntiBig`, `BigVsSplash`, `SplashVsSmall`, `AntiBigVsBig` ;
  affichent/cachent le carré de contre.

### `ZipTie`

- `Enter`/`Exit` ; point de jonction de branches.

### `WaitFor*`

- attendent un événement de jeu (`WaitForArmyWin`, `WaitForUnitSpawn`,
  `WaitForScreenTransition`, `WaitForAnyScreenTransition`,
  `WaitForAnyRecommendedDeckSelected`, `WaitForInputState`) et exposent un
  résultat (`Success`, `Unit`, ...).

---

## 5. Unités Visual Scripting génériques utilisées

Dans les graphes : `OnEnterState`, `WaitForNextFrameUnit`,
`WaitForSecondsUnit`, `If`, `SwitchOnEnum`, `GetVariable`, `Literal`,
`SubgraphUnit` (macro), `Expose`, `InvokeMember`, `GraphInput`, `GraphOutput`,
`BoltUnityEvent`, `TriggerStateTransition`, `GraphGroup`, `StickyNote`.

---

## 6. Réimplémentation minimale (unité d'attente)

```csharp
[TypeIcon(typeof(CustomEvent))]
[UnitCategory("RGame")]
public class WaitForArmyWin : Unit
{
    [DoNotSerialize] public ValueInput ArmyId;
    [DoNotSerialize] public ValueOutput Result;
    [DoNotSerialize] public ControlInput Enter;
    [DoNotSerialize] public ControlOutput Exit;

    protected override void Definition()
    {
        ArmyId = ValueInput<uint>("ArmyId", 0);
        Enter  = ControlInputCoroutine("Enter", Await);
        Exit   = ControlOutput("Exit");
        Result = ValueOutput<bool>("Result", flow => _won);
        Succession(Enter, Exit);
    }

    private IEnumerator Await(Flow flow)
    {
        uint army = flow.GetValue<uint>(ArmyId);
        _won = false;
        while (!CheckArmyWon(army)) yield return null;
        _won = true;
        yield return Exit;
    }
    private bool _won;
    private bool CheckArmyWon(uint army) => /* Simulation */ false;
}
```

---

## 7. Voir aussi

- [`10_assets_et_graphes.md`](10_assets_et_graphes.md)
- [`annexes/graphes.md`](annexes/graphes.md)
- [`services/05_unites_objectif_et_attente.md`](services/05_unites_objectif_et_attente.md)