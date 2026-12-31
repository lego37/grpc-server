# annexes/graphes — dump des graphes Visual Scripting

**Rôle** : dump **complet** produit par `_objectives_graph.py` : états,
transitions, unités et valeurs par défaut des 4 graphes.

**État** : **complet**.

```powershell
python -u _objectives_graph.py > _objectives_graph.txt
```

---

## Dump

```text
// 4 assets de graphe
## AttackMissionCommon.asset (macro, 40 elements, 15 unites)
      4  VS.SubgraphUnit
      4  VS.GraphGroup
      2  OF.ConditionCheck
      2  VS.If
      1  VS.GraphInput
      1  VS.GraphOutput
      1  VS.StickyNote
   -- unites et valeurs par defaut (hors VS generiques) --
   OF.ConditionCheck                              {'ObjectiveDefinition': 1, 'DefaultBehavior': False}
   OF.ConditionCheck                              {'ObjectiveDefinition': 4, 'DefaultBehavior': False}

## FTUEtutorial.asset (StateGraph, 3 etats, 3 transitions)
   - etat 3 : 1 unites
          1  VS.OnEnterState
   - etat 15 : 202 unites
         61  VS.Literal
         44  VS.SubgraphUnit
         22  VS.GraphGroup
         13  OF.SetArmyResources
          9  OF.SpawnUnitTypeOnMarker
          7  OF.CleanUpHistory
          5  OF.TogglePlayerInputState
          5  OF.CleanUpStats
          5  OF.HighlightResourcesUI
          4  OF.SetAbilityButtonStateOverrides
          4  OF.FindAbilityButton
          3  VS.WaitForSecondsUnit
          3  VS.StickyNote
          2  OF.ArmyTechUp
          2  VS.WaitForNextFrameUnit
          2  OF.CameraToMapMarker
          2  OF.ArmyBuildExpansion
          1  VS.OnEnterState
          1  VS.Expose
          1  OF.SpawnUIGameObject
          1  Uncapped.WaitSimSeconds
          1  OF.DestroyGameObject
          1  OF.FindBuildUnitButton
          1  VS.GetVariable
          1  OF.ZipTie
          1  VS.InvokeMember
   - etat 825 : 141 unites
         43  VS.Literal
         31  VS.SubgraphUnit
         15  VS.WaitForNextFrameUnit
         12  OF.SpawnUnitTypeOnMarker
         10  OF.SetArmyResources
          5  OF.CleanUpHistory
          5  OF.HideCounterSquare
          4  OF.CleanUpStats
          3  OF.HighlightCounterSquare
          2  OF.ArmyBuildExpansion
          2  OF.TogglePlayerInputState
          1  VS.OnEnterState
          1  VS.GetVariable
          1  OF.ConditionPrewarm
          1  VS.InvokeMember
          1  VS.Expose
          1  OF.ArmyTechUp
          1  OF.AttackMoveArmyToMarker
          1  OF.CameraToMapMarker
          1  VS.GraphGroup
   -- transitions --
   3 -> 15  [Tutorial1]
   3 -> 825  [Tutorial2]
   15 -> 825  [Tutorial2]

## MainMenuTutorial.asset (StateGraph, 6 etats, 10 transitions)
   - etat 3 : 1 unites
          1  VS.OnEnterState
   - etat 15 : 13 unites
          3  VS.If
          2  OF.HighlightMainMenuButton
          2  OF.UnloadUIObject
          1  VS.OnEnterState
          1  OF.HighlightProvingGroundsReward
          1  OF.MarkMainMenuTutorialComplete
          1  OF.EndMainMenuTutorial
          1  OF.WaitForScreenTransition
          1  OF.WaitForAnyScreenTransition
   - etat 86 : 36 unites
         13  VS.If
          5  OF.UnloadUIObject
          3  OF.HighlightDeckEdit
          3  OF.WaitForScreenTransition
          2  OF.MarkMainMenuTutorialComplete
          2  OF.WaitForAnyScreenTransition
          2  OF.HighlightMainMenuButton
          1  VS.OnEnterState
          1  OF.EndMainMenuTutorial
          1  OF.HighlightEquipFromUnitSelect
          1  OF.HighlightDeckAbilitySlot
          1  OF.SelectUnitFromUnitSelect
          1  OF.HighlightAbilityFromUnitSelect
   - etat 292 : 28 unites
          9  VS.If
          4  OF.UnloadUIObject
          3  OF.WaitForScreenTransition
          2  OF.HighlightMainMenuButton
          2  OF.HighlightDeckEdit
          2  OF.TogglePlayerInputState
          1  VS.OnEnterState
          1  OF.EndMainMenuTutorial
          1  OF.HighlightEquipFromUnitSelect
          1  OF.SelectUnitFromUnitSelect
          1  OF.MarkMainMenuTutorialComplete
          1  OF.WaitForAnyScreenTransition
   - etat 450 : 6 unites
          1  VS.OnEnterState
          1  OF.WaitForAnyScreenTransition
          1  OF.UnloadUIObject
          1  OF.HighlightMainMenuButton
          1  OF.EndMainMenuTutorial
          1  VS.WaitForSecondsUnit
   - etat 482 : 17 unites
          5  VS.If
          3  OF.UnloadUIObject
          2  OF.HighlightDeckRecommendationUIElement
          2  OF.WaitForScreenTransition
          1  VS.OnEnterState
          1  OF.MarkMainMenuTutorialComplete
          1  OF.HighlightMainMenuButton
          1  OF.EndMainMenuTutorial
          1  OF.WaitForAnyRecommendedDeckSelected
   -- transitions --
   3 -> 15  [StartProvingGroundsTutorial]
   15 -> 3  [EndTutorial]
   3 -> 86  [StartDeckBuildingTutorial]
   86 -> 3  [EndTutorial]
   3 -> 292  [StartDeckBuildingGuardianShieldTutorial]
   292 -> 3  [EndTutorial]
   3 -> 450  [HighlightPractiveVAI]
   450 -> 3  [EndTutorial]
   3 -> 482  [StartDeckRecommendationTutorial]
   482 -> 3  [EndTutorial]

## ObjectiveStage.asset (macro, 52 elements, 18 unites)
      6  VS.InvokeMember
      2  VS.If
      2  VS.SwitchOnEnum
      1  VS.GetVariable
      1  OF.ObjectiveUpdateNode
      1  VS.GraphOutput
      1  VS.GraphInput
      1  OF.EnterObjective
      1  VS.Expose
      1  OF.ExitObjective
      1  VS.StickyNote
   -- unites et valeurs par defaut (hors VS generiques) --
   OF.ObjectiveUpdateNode                         
   OF.EnterObjective                              {'ObjectiveDefinition': None}
   OF.ExitObjective
```

---

## Lecture

- `## <asset> (StateGraph, N états, M transitions)` : état courant.
- `- état <id> : K unités` puis le décompte par type.
- `-- transitions --` : `source -> destination [événement]`.
- `## <asset> (macro, N elements, K unites)` : macro et unités non génériques.

---

## Voir aussi

- [`../10_assets_et_graphes.md`](../10_assets_et_graphes.md)
- [`../fonctions/06_graph_loading_et_etats.md`](../fonctions/06_graph_loading_et_etats.md)
