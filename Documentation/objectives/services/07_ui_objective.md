# services/07 — UI d'objectif

**Namespace** : `Uncapped.ObjectiveFramework`. **État** : **complet**.

| Type | Champs (offset) | Rôle |
|---|---|---|
| `ObjectiveUIController` | `FaderContainer`@0x20, `PointerContainer`@0x30, `_pointerLineRenderer`@0x38, `_elementFlag`@0x50, `_enableFader`@0x58, `UIOnLocationRoot`@0x60, `ObjectiveBox`@0x68, `ObjectiveRefreshAnimation`@0x70, `Title`@0x78, `Pointer`@0x80, `TaskPrefab`@0x88, `TaskStackTarget`@0x90, `ReadyButton`@0x98, `Director`@0xA8, `CounterUI`@0xB0, `_counterUIController`@0xB8, `ResourceUIHighlight`@0xC0, `HighlightArrow*`@0xC8..0xE0, `TutorialTipController`@0xE8, `UIIndicator`@0xF8 | UI principale |
| `RGameObjectiveUIController` | `_gameDeps`@0x110, `IntroAudioContainerSource`@0x118, `UIFloatingKeyboardDisplay`@0x120 | UI de jeu |
| `CounterUIController` | `HighlightSmallAntiBig`@0x20, `HighlightBigSplash`@0x28, `HighlightSplashSmall`@0x30, `HighlightAntiBigBig`@0x38 | carrés de contre |
| `TutorialTipHighlight` | — | élément de highlight |
| `UITutorialTipController` | — | affichage des tips |
| `UIElementFlag` | `ShowObjective`@0x10, `ShowHighlight`@0x11, `ShowPointer`@0x12, `ShowTutorialTip`@0x13, `ShowPointerArrows`@0x14, `ShowKeyboardHelper`@0x15 | flags d'affichage |

---

## Comportement

- `ObjectiveUIController` affiche/cache : objectif, pointeur, tips, fader,
  compteur, flèches, bouton « prêt », surbrillance ressources.
- `RGameObjectiveUIController` ajoute le **clavier flottant** et l'audio
  d'intro ; `BindFTUEIntroToDirector(AudioContainer)`.
- `UIElementFlag` (implémente `IObjectiveMeta`) est appliqué à l'entrée d'un
  objectif : il pilote quels éléments sont visibles.
- `CounterUIController.Highlight(side)` / `ResetAll()`.

## Preuves

| Affirmation | Niveau | Preuve |
|---|---|---|
| champs/offsets | prouvé | `_objectives_api.txt` |
| `UIElementFlag` = `IObjectiveMeta` | prouvé | `class UIElementFlag : IObjectiveMeta` |
| `BindFTUEIntroToDirector` | prouvé | signature |

**État** : complet.

---

## Voir aussi

- [`../13_ui_et_popups.md`](../13_ui_et_popups.md)
- [`../09_modele_de_donnees.md`](../09_modele_de_donnees.md) §10