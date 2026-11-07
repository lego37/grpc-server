# services/06 — Unités menu, highlights, input et contrôles

**Namespace** : `Uncapped.ObjectiveFramework`. **État** : **complet**.

| Unité | Base | Ports / champs | Effet |
|---|---|---|---|
| `FindAbilityButton` | `Unit` | `Ability`, `AbilityButtonAction`, `UITransform` | trouve un bouton d'aptitude |
| `FindBuildUnitButton` | `WaitUnit` | `Unit`, `UITransform` | trouve un bouton de build |
| `HighlightAbilityFromUnitSelect` | `WaitUnit` | `UnitType`, `AbilityStepDefinition`, `WaitTime`, `Success`, `BackToUnitSelect`, `TargetUnitEquipped` | highlight d'aptitude |
| `HighlightDeckAbilitySlot` | `WaitUnit` | `UnitType`, `Slot`, `StepDefinition`, `Success` | highlight slot d'aptitude |
| `HighlightDeckEdit` | `Unit` | `Target` (`HighlightTarget`), `Slot`, `StepDefinition`, `Mandatory`, `HighlighterInstance`, `Success` | highlight deck |
| `HighlightDeckRecommendationUIElement` | `Unit` | `Target` (`DeckRecommendationUIEnum`) | highlight recommandation |
| `HighlightEquipFromUnitSelect` | `WaitUnit` | `UnitType`, `StepDefinition`, `Mandatory` | highlight équipement |
| `HighlightMainMenuButton` | `Unit` | `Target` (`MainMenuButtonEnum`), `StepDefinition` | highlight menu |
| `HighlightProvingGroundsReward` | `WaitUnit` | `StepDefinition` | highlight récompense PG |
| `HighlightResourcesUI` | `Unit` | `Active` | highlight ressources |
| `HighlightCounterSquare` | `Unit` | `SmallVsAntiBig`, `BigVsSplash`, `SplashVsSmall`, `AntiBigVsBig` | carré de contre |
| `HideCounterSquare` | `Unit` | `Enter`, `Exit` | cache le carré |
| `SelectUnitFromUnitSelect` | `WaitUnit` | `UnitType`, `UnitStepDefinition`, `Mandatory`, `Success` | sélectionne une unité |
| `TogglePlayerInputState` | `Unit` | `Enabled` | (dé)bloque l'input |
| `UseHighlightArrowDirection` | `Unit` | `Direction` | flèche de pointeur |
| `SetAbilityButtonStateOverrides` | `Unit` | `Overrides` (`AbilityButtonStateOverrides`) | force l'état d'un bouton |
| `SetAllowRangePreview` | `Unit` | `Allow` | active le preview de portée |
| `SetTrackUnitsProduced` | `Unit` | `Track` | active le suivi de production |

---

## Comportement

- **Highlights** : chaque unité instancie un `ShowUIObject`
  (`MenuObjectiveStepDefinition.Highlighter`), l'attache à la cible et attend
  la fin (`Success`), puis décharge l'objet (sinon fuite).
- **Menu** : `HighlightMainMenuButton` utilise `MainMenuButtonEnum`
  (`ProvingGrounds`, `Loadout`, `PracticeVAI`).
- **Deck** : `HighlightDeckEdit` cible `HighlightTarget` (`UnitSlot`,
  `AbilitySlot`, `PracticeButton`, `BackButton`).
- **Input** : `TogglePlayerInputState` → `ObjectiveOwner.SetPlayerInputEnabled`
  (`0x183D7B1D0`) ; utilisé pour bloquer le joueur pendant une explication.
- **Compteur** : `HighlightCounterSquare` / `HideCounterSquare` →
  `ObjectiveOwner.HighlightCounter` / `HideCounterUIHighlight`.

## Preuves

| Affirmation | Niveau | Preuve |
|---|---|---|
| ports/offsets | prouvé | `_objectives_api.txt` |
| `HighlightCounterSquare` utilisé 3× dans l'état 825 | prouvé | `_objectives_graph.txt` |
| `SetPlayerInputEnabled` `0x183D7B1D0` | prouvé | `names_index.tsv` |

**État** : complet.

---

## Voir aussi

- [`../12_unites_visual_scripting.md`](../12_unites_visual_scripting.md)
- [`../13_ui_et_popups.md`](../13_ui_et_popups.md)