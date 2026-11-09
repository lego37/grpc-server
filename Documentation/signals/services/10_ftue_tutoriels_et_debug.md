# services/10 — FTUE, tutoriels et debug (5 types)

**Namespace** : `Uncapped.Signals`.
**État** : **complet**.

---

## 1. `StartFTUESignal`

- **Champs** : vide.
- **Post** : `UIOptionsMenu.OnPlayFTUEButtonClicked()` (`0x183D66B90`).
- **Add** : `RGameSingleton+RGameMainMenuState.TransitionIn()` (`0x183DECF20`).
- **Rmv** : `RGameSingleton+RGameMainMenuState.TransitionOut()` (`0x183DED3F0`).
- **Note** : lancé depuis les options ; la FSM du menu principal écoute pour
  basculer vers l'état tutoriel.

## 2. `QuitFTUESignal`

- **Champs** : vide.
- **Post** : `UIFTUEQuitButton.QuitToMainMenu()` (`0x183D4F320`).
- **Add** : `ConcedeFlowUIController.IInitializeHandler.Initialize()` (`0x183B43590`).
- **Rmv** : `ConcedeFlowUIController.IReleaseHandler.Release()` (`0x183B43E40`).

## 3. `UITutorialBotMatchDialogDismissSignal`

- **Champs** : vide.
- **Post** : `TutorialBotMatchScreenVM.OnContinue()` (`0x183B866D0`).
- **Add** : `RGameSingleton+RGameTutorial02State.ShowTutorial2Dialog()` (`0x183DF1910`),
  `RGameSingleton+RGameLegacyTutorial02State.ShowBotMatchDialog()` (`0x183DF3710`).
- **Rmv** : `RGameTutorial02State.HandleDialogContinue(UITutorialBotMatchDialogDismissSignal)` (`0x183DF1B20`),
  `RGameLegacyTutorial02State.HandleDialogContinue(UITutorialBotMatchDialogDismissSignal)` (`0x183DF39C0`).
- **Note** : deux variantes de tutoriel (Tutorial02 et LegacyTutorial02) ;
  chacune s'abonne avant d'afficher, se retire en traitant.

## 4. `DebugDrawPopupTextSignal`

- **Champs** : `Text` string @0x0, `StartPos` `Vector3` @0x8.
- **Post** : **aucun** `PostSignal` dans le binaire scanné.
- **Add** : `DebugDrawSystem.DebugDrawSystem(IGameDependenciesProvider)` (`0x183C1A110`).
- **Statut** : **abonné sans producteur** (voir
  [`09_postgame_progression_et_boutique.md`](09_postgame_progression_et_boutique.md) §13).
- **Note (limite)** : `DebugDrawSystem` est l'un des 2 systèmes **non
  enregistrés** de LOT-01 ; ce signal n'a pas de producteur en jeu — usage
  debug.

## 5. `ToggleDynamicResolutionTuningSignal`

- **Champs** : vide.
- **Post** : **aucun** `PostSignal` dans le binaire scanné.
- **Add** : `DynamicResolutionSystem.DynamicResolutionSystem(IGameDependenciesProvider)` (`0x183C21970`).
- **Statut** : **abonné sans producteur**.
- **Note** : permet de basculer le tuning de résolution dynamique (debug/perf) ;
  aucun émetteur compilé dans `RGame*`.

---

## Réimplémentation (code propre)

```csharp
public readonly struct StartFTUESignal { }
public readonly struct QuitFTUESignal { }
public readonly struct UITutorialBotMatchDialogDismissSignal { }
public readonly struct DebugDrawPopupTextSignal
{
    public readonly string Text;
    public readonly Vector3 StartPos;
}
public readonly struct ToggleDynamicResolutionTuningSignal { }
```

FSM tutoriel (reconstruction fidèle) :

```csharp
// RGameTutorial02State.ShowTutorial2Dialog
_router.AddSignalReceiver<UITutorialBotMatchDialogDismissSignal>(HandleDialogContinue);
// HandleDialogContinue
_router.RemoveSignalReceiver<UITutorialBotMatchDialogDismissSignal>(HandleDialogContinue);
```

---

## Preuves et état

| Affirmation | Niveau | Preuve |
|---|---|---|
| `StartFTUE` / `QuitFTUE` producteurs | prouvé | `0x183D66B90`, `0x183D4F320` |
| dialogue bot-match : 2 variantes de tutoriel | prouvé | `0x183DF1910`, `0x183DF3710` |
| debug : 2 signaux sans producteur | prouvé | `_signals_map.tsv` (0 ligne `post`) |

État : **complet**.

---

## Voir aussi

- [`../../systems/services/32_debugdrawsystem.md`](../../systems/services/32_debugdrawsystem.md)
- [`../../systems/services/29_dynamicresolutionsystem.md`](../../systems/services/29_dynamicresolutionsystem.md)
- [`09_postgame_progression_et_boutique.md`](09_postgame_progression_et_boutique.md) §13