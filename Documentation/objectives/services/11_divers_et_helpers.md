# services/11 — Divers, helpers et clavier

**Namespace** : `Uncapped.ObjectiveFramework`. **État** : **complet**.

| Type | Champs / signature | Rôle |
|---|---|---|
| `IObjectiveController` | `BuildExpansionAbilityGroup`, `FTUEIntroAnnouncerEvent`, `TaskColor`, `TaskCompleteColor`, `TaskCompleteSFX`, `UIController`, `StartMission(string)` | contrat du contrôleur |
| `MarkFTUEFullyComplete` | — (unité) | marque le FTUE terminé |
| `MarkMainMenuTutorialComplete` | `TutorialFlag`@0x90, `Enter`@0x98, `Exit`@0xA0 | marque un tutoriel menu |
| `EndMainMenuTutorial` | `Enter`@0x90, `Exit`@0x98 | termine le tutoriel menu |
| `PlayAudio` | `VoiceOver`@0x10, `AudioChannel`@0x18, `SoundEventType`@0x1C | exécutable audio |
| `PlayAudioContainer` | `AudioContainer`@0x90, `Enter`@0x98, `Exit`@0xA0 | unité audio |
| `TriggerAnnouncerEvent` | — | déclenche un announcer |
| `ZipTie` | `Enter`@0x90, `Exit`@0x98 | jonction de branches |
| `TutorialTargetPopup` | — | popup de cible de tutoriel |
| `ShowFloatingKeyboardState` | — | état « clavier affiché » |
| `UIFloatingKeyboardDisplay` | — | affichage du clavier |
| `FloatingKeyboardKeyModel` | `KeyControlPath`@0x10 | modèle de touche |
| `FloatingKeyboardKeyVM` | `_keyControlPath`@0x58, `KeyControlPath`@0x60, `_highLight`@0x68, `_displayName`@0x70 | VM de touche |

---

## Comportement

- `MarkFTUEFullyComplete` / `MarkMainMenuTutorialComplete` écrivent les flags de
  progression (`MainMenuTutorialFlags`) ; `EndMainMenuTutorial` clôt le
  tutoriel.
- `PlayAudio` implémente `IExectuableMeta` (voix off / SFX) ; `PlayAudioContainer`
  est l'unité équivalente.
- `ZipTie` permet de rejoindre plusieurs branches de contrôle.
- `FloatingKeyboardKeyVM.HighlightIfMatches(InputActionReference)` met en
  évidence la touche correspondant à l'action.

## Preuves

| Affirmation | Niveau | Preuve |
|---|---|---|
| `IObjectiveController.StartMission` | prouvé | `DiffableCs` + `0x183D73AD0` |
| `FloatingKeyboardKeyVM.HighlightIfMatches` | prouvé | signature |
| `MarkMainMenuTutorialComplete` | prouvé | `TutorialFlag` `+0x90` |

**État** : complet.

---

## Voir aussi

- [`../13_ui_et_popups.md`](../13_ui_et_popups.md)
- [`../12_unites_visual_scripting.md`](../12_unites_visual_scripting.md)