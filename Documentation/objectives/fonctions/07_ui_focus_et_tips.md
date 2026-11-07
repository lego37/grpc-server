# fonctions/07 — Focus UI et tips

**Rôle** : prouver l'affichage des objectifs, le focus et les tips.

**État** : **complet**.

---

## 1. `ObjectiveUIController.StartFocus(UIFocusContextValues)` — `0x183AEE2E0`

Appelé par `ObjectiveOwner.EnterObjective` (`d__47.MoveNext` `0x183D7D500`).
Il cadre l'écran / met en avant les éléments décrits par le contexte.

## 2. `ObjectiveUIController.EndFocus()`

Termine le focus (cache fader/pointeur).

## 3. `SetTutorialTip(LocalizedString)` / `ShowTutorialTip` / `HideTutorialTip`

- affiche un tip (`UITutorialTipController`) ;
- position (`TutorialTipPosition`) et élément (`TutorialTipHighlightElement`) ;
- `TutorialTipHighlight` porte l'élément à mettre en avant.

## 4. `DisplayKeyboardOnDefaultBinding(UIFloatingKeyboardContextValue)` — `0x183D80840`

Appelé par `RGameObjectiveUIController` pendant `EnterObjective` pour afficher
le clavier flottant correspondant aux bindings par défaut.

## 5. `SetPointerPosition` / `SetPointerArrowDirection` / `SetPointerArrowPoisition`

Positionnent le pointeur et sa flèche (`HighlightArrowDirection`).

## 6. `SetHighLight(TutorialTipHighlightElement)` / `SetHighLight(AbilityButtonMapping)`

Deux surcharges : highlight d'un élément UI générique ou d'un bouton
d'aptitude (`AbilityButtonMapping`).

## 7. `CounterUIController.Highlight(UICounterSquareEnum side)` / `ResetAll()`

Affiche les carrés de contre (flags `SmallAntiBig`, `BigSplash`,
`SplashSmall`, `AntiBigBig`).

## 8. Preuves

| Affirmation | Niveau | Preuve |
|---|---|---|
| `StartFocus` appelé | prouvé | `0x183D7D957` (dans `EnterObjective`) |
| `DisplayKeyboardOnDefaultBinding` | prouvé | `0x183D80840` |
| `SetHighLight` 2 surcharges | prouvé | `_objectives_api.txt` |
| `CounterUIController` flags | prouvé | `[Flags] UICounterSquareEnum` |

**État** : complet.

---

## 9. Voir aussi

- [`../13_ui_et_popups.md`](../13_ui_et_popups.md)
- [`../services/07_ui_objective.md`](../services/07_ui_objective.md)