# 13 — UI et popups d'objectif

**Rôle** : décrire les composants UI qui affichent un objectif, les tips, le
compteur, le clavier flottant et les popups ciblés.

---

## 1. `ObjectiveUIController`

| Offset | Champ | Type |
|---:|---|---|
| `+0x20` | `FaderContainer` | `UIContainer` |
| `+0x30` | `PointerContainer` | `UIContainer` |
| `+0x38` | `_pointerLineRenderer` | `UILineRenderer` |
| `+0x50` | `_elementFlag` | `UIElementFlag` |
| `+0x58` | `_enableFader` | bool |
| `+0x60` | `UIOnLocationRoot` | `UIContainer` |
| `+0x68` | `ObjectiveBox` | `UIContainer` |
| `+0x70` | `ObjectiveRefreshAnimation` | `ReactorController` |
| `+0x78` | `Title` | `TextMeshProUGUI` |
| `+0x80` | `Pointer` | `RectTransform` |
| `+0x88` | `TaskPrefab` | `AssetReference` |
| `+0x90` | `TaskStackTarget` | `RectTransform` |
| `+0x98` | `ReadyButton` | `UIButton` |
| `+0xA8` | `Director` | `PlayableDirector` |
| `+0xB0` | `CounterUI` | `GameObject` |
| `+0xB8` | `_counterUIController` | `CounterUIController` |
| `+0xC0` | `ResourceUIHighlight` | `GameObject` |
| `+0xC8`..`+0xE0` | flèches `HighlightArrow*` | `GameObject` |
| `+0xE8` | `TutorialTipController` | `UITutorialTipController` |
| `+0xF8` | `UIIndicator` | `UIDirectionalIndicator` |

Méthodes : `Init`, `ShowObjective`, `HideObjective`, `SetTutorialTip`,
`ShowTutorialTip`/`HideTutorialTip`, `SetPointerPosition`, `SetPointerArrowDirection`,
`StartFocus`/`EndFocus`, `SetHighLight`, `HighlightCounter`/`HideCounterHighlight`,
`SetHighlightResources`, `EnableReadyButton`, `ShowFader`/`HideFader`,
`ForceHideAllElementsExceptFader`.

## 2. `RGameObjectiveUIController`

Ajoute :

- `AudioContainerSourceComponent IntroAudioContainerSource` (`+0x118`) ;
- `UIFloatingKeyboardDisplay UIFloatingKeyboardDisplay` (`+0x120`) ;
- `BindFTUEIntroToDirector(AudioContainer)` ;
- `DisplayKeyboardOnDefaultBinding(UIFloatingKeyboardContextValue)` (`0x183D80840`) ;
- `HideKeyboardDisplay()`.

## 3. `UITutorialTipController`, `TutorialTipHighlight`

- affiche un tip (`LocalizedString`), positionné (`TutorialTipPosition`) ;
- `TutorialTipHighlight` porte l'élément (`TutorialTipHighlightElement`) ;
- `SetTutorialTip` / `ShowTutorialTip` / `HideTutorialTip`.

## 4. `CounterUIController`

- `HighlightSmallAntiBig`, `HighlightBigSplash`, `HighlightSplashSmall`,
  `HighlightAntiBigBig` (GameObjects) ;
- `Highlight(UICounterSquareEnum side)`, `ResetAll()`.

## 5. Clavier flottant

| Type | Rôle |
|---|---|
| `UIFloatingKeyboardDisplay` | affiche les touches |
| `ShowFloatingKeyboardState` | état du clavier |
| `WaitForInputState` | attend une entrée |
| `FloatingKeyboardKeyModel` | modèle (`KeyControlPath`) |
| `FloatingKeyboardKeyVM` | VM (`KeyControlPath`, `DisplayName`, `HighlightIfMatches`) |
| `UIFloatingKeyboardContextValue` | contexte (binding par défaut) |

## 6. Popups ciblés

| Type | Rôle |
|---|---|
| `TargetPopupUIDefinition` | définition (type, texte, ancre) |
| `TargetPopupUITypeEnum` | `TargetingAbility`, `Conditional` |
| `TargetedPopupUIProperties` | propriétés d'instanciation |
| `TargetedPopupUIDependencies` | caméras, pools |
| `TargetedPopupUIBase` | base (`KeepAlive`, `Release`) |
| `TargetedPopupUITrigger` | base des déclencheurs (`Init`, `Release`, `TriggerPopup`) |
| `FocusFirePopupUI` / `FocusFirePopupUITrigger` | focus fire (`_refAbility`) |
| `GuardianShieldPopupUI` / `GuardianShieldPopupUITrigger` | bouclier (`_hqId`, `_unitInDeck`) |
| `ReleasePopup` | `Follow(uiCamera, worldCamera, popup, target, canvas)` |

## 7. Contextes

`IObjectiveContextProvider` expose quatre contextes :
`UIFocusContextValues`, `WorldFocusContextValue`,
`UIFloatingKeyboardContextValue`, `LocStringArgsContextValue`.
`UIFocusContextValue` (struct) décrit une cible UI (RectTransform + offset) ;
`WorldFocusContextValue` une cible monde.

## 8. Réimplémentation (affichage d'un objectif)

```csharp
public void ShowObjective(ObjectiveDefinition def)
{
    SetTutorialTip(def.Description);
    SetElementFlag(/* UIElementFlag issu de MetaDataArray */);
    StartFocus(_focusInfo);
    ShowObjective();
}
```

## 9. Voir aussi

- [`../ui_menus/`](../ui_menus/README.md)
- [`09_modele_de_donnees.md`](09_modele_de_donnees.md)
- [`services/07_ui_objective.md`](services/07_ui_objective.md)