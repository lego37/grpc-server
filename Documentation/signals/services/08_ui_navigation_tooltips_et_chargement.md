# services/08 — UI, navigation, tooltips et chargement (11 types)

**Namespace** : `Uncapped.Signals`.
**État** : **complet**.

---

## 1. `UIBackSignal`

- **Champs** : vide.
- **Post** :
  `NavigationStack.OnCancel(Signal)` (`0x183B76B90`),
  `SelectDeckUnitVM.Back()` (`0x183CE7EA0`),
  `SelectDeckUnitVM.OnRemoveButton()` (`0x183CE7F00`),
  `SelectDeckUnitVM.PerformConfirm()` (`0x183CE7FA0`),
  `ShowUIObjectNode.OnUIButtonSignal(UIButtonSignalData)` (`0x183D56BF0`).
- **Add** (8) :
  `UIBackListenerComponent.Initialize()` (`0x183D4E2F0`),
  `ShowUIObjectNode.StartListeners()` (`0x183D55DF0`),
  `HighlightAbilityFromUnitSelect+<Await>d__30.MoveNext()` (`0x183D8D550`),
  `HighlightDeckAbilitySlot+<Await>d__22.MoveNext()` (`0x183D8EF90`),
  `HighlightEquipFromUnitSelect+<Await>d__25.MoveNext()` (`0x183D924B0`),
  `HighlightProvingGroundsReward+<Await>d__16.MoveNext()` (`0x183D94620`),
  `SelectUnitFromUnitSelect+<Await>d__20.MoveNext()` (`0x183D96B50`),
  `WaitForAnyScreenTransition+<Await>d__1.MoveNext()` (`0x183D9B570`).
- **Rmv** (8) : mêmes classes (`0x183D4E3F0`, `0x183D56570`, puis
  `0x183D8D550`, `0x183D8EF90`, `0x183D924B0`, `0x183D94620`, `0x183D96B50`,
  `0x183D9B570` — les objectifs s'abonnent puis se retirent dans la même
  coroutine `Await`).
- **Note** : signal de navigation le plus utilisé ; `NavigationStack` le poste
  sur `OnCancel`, les objectifs l'attendent pour avancer dans un tutoriel.

## 2. `UIModalPopupDisplay`

- **Champs** : `Visible` bool @0x0.
- **Post** : `ConcedeFlowUIController.ShowConfirmationModal()` (`0x183B45800`),
  `ConcedeFlowUIController.HideConfirmationModal()` (`0x183B45850`).
- **Add** : `ObjectiveOwner.Init(Camera, IMenuDependenciesProvider, IGameDependenciesProvider, IObjectiveController)` (`0x183D76670`).
- **Rmv** : `ObjectiveOwner.CleanUp()` (`0x183D77CC0`).
- **Note** : bloque/débloque la progression d'objectif tant qu'un modal est
  visible.

## 3. `HideAbilityTooltipSignal`

- **Champs** : vide.
- **Post** :
  `ControlGroupButtonAction.OnPointerExit(PointerEventData)` (`0x183B465D0`),
  `SelectHQButton.OnPointerExit(PointerEventData)` (`0x183B486C0`),
  `AbilityButtonAction.OnDisable()` (`0x183EB0B60`),
  `AbilityButtonAction.UpdateTooltip()` (`0x183EB12C0`),
  `AbilityButtonAction.OnPointerExit(PointerEventData)` (`0x183EB1C10`).
- **Add** : `AbilityTooltip.Initialize()` (`0x183B83AF0`),
  `AbilityButtonAction.ICreateHandler.Create()` (`0x183EB05F0`).
- **Rmv** : `AbilityTooltip.Release()` (`0x183B83E00`).

## 4. `ShowAbilityTooltipSignal`

- **Champs** : `AbilityGroup` @0x0, `HotKeyName` string @0x8,
  `ArmyId` uint @0x10, `EntityId` uint @0x14,
  `UnitType` `IntKey<UnitType>` @0x18 (propriétés get-only).
- **Post** : `AbilityButtonAction.UpdateTooltip()` (`0x183EB12C0`).
- **Add** : `AbilityTooltip.Initialize()` (`0x183B83AF0`),
  `AbilityButtonAction.ICreateHandler.Create()` (`0x183EB05F0`).
- **Rmv** : `AbilityTooltip.Release()` (`0x183B83E00`).

## 5. `ShowAbilityTooltipSignalSimple`

- **Champs** : `AbilityGroupNameText` string @0x0 (propriété get-only).
- **Post** :
  `ControlGroupButtonAction.OnStringLoadComplete(AsyncOperationHandle<string>)` (`0x183B464F0`),
  `SelectHQButton.OnStringLoadComplete(AsyncOperationHandle<string>)` (`0x183B485E0`).
- **Add / Rmv** : comme `ShowAbilityTooltipSignal` (`0x183B83AF0`, `0x183EB05F0`, `0x183B83E00`).
- **Note** : version sans `AbilityGroup`, utilisée quand seule la chaîne
  localisée est disponible (après chargement Addressables).

## 6. `UIIntelligenceBarVisibilitySignal`

- **Champs** : `Player` `SimPlayer` @0x0, `IsVisible` bool @0x8 (propriétés get-only).
- **Post** :
  `UIIntelligenceBar.OnShowDeckUIPeformed(InputAction.CallbackContext)` (`0x183C829A0`),
  `UIIntelligenceBar.OnShowDeckUICanceled(InputAction.CallbackContext)` (`0x183C82BC0`).
- **Add** : `GameServerIntegration.Init(...)` (`0x183E4CDB0`).

## 7. `DragAndDropStartedSignal`

- **Champs** : vide.
- **Post** : `DragAndDropVM.OnBeginDrag(DraggableVM, PointerEventData)` (`0x183D6B6B0`).
- **Add** : `UIShowContextMenu.IInitializeHandler.Initialize()` (`0x183D69130`).
- **Rmv** : `UIShowContextMenu.IReleaseHandler.Release()` (`0x183D69210`).

## 8. `CycleLoadingScreenTipSignal`

- **Champs** : `CycleForward` bool @0x0.
- **Post** : aucun producteur statique trouvé (voir note).
- **Add** : `OverlayCanvasController.ICreateHandler.Create()` (`0x183B55480`).
- **Note (limite)** : le producteur n'est pas trouvé statiquement ; il s'agit
  d'un bouton/timer du `OverlayCanvasController`. Aucune instantiation
  `PostSignal` n'apparaît dans `methodInfoPointers` pour ce type. Voir
  [`../07_pieges_et_limites.md`](../07_pieges_et_limites.md) §3 (limite de la
  méthode). Le type est bien **présent** dans le binaire (abonné prouvé).

## 9. `ShowLoadingScreenSignal`

- **Champs** : `LoadingScreenGameMode` `GameMode` @0x0 (propriété get-only).
- **Post** :
  `VideoPlayerCanvasController.PlayCinematic(PlayCinematicSignal)` (`0x183B8EA10`),
  `RGamePredictJoiningGameState.TransitionIn()` (`0x183DED710`),
  `RGameJoiningGameState.TransitionIn()` (`0x183DEDC10`),
  `RGameTutorial01State.StartFTUE()` (`0x183DEFA30`),
  `RGameTutorial02State.HandleDialogContinue(UITutorialBotMatchDialogDismissSignal)` (`0x183DF1B20`).
- **Add** : `AudioManager.Init(...)` (`0x183B343B0`),
  `OverlayCanvasController.ICreateHandler.Create()` (`0x183B55480`),
  `UIPostGameController.ICreateHandler.Create()` (`0x183B79730`).
- **Note** : cinq points d'entrée (chargement de partie, jonction, tutoriels,
  cinématique) ; l'écran de chargement est un overlay persistant.

## 10. `HideLoadingScreenSignal`

- **Champs** : vide.
- **Post** :
  `VideoPlayerCanvasController.OnVideoReadyToPlay(VideoPlayer)` (`0x183B8ECF0`),
  `ObjectiveController+<Init>d__27.MoveNext()` (`0x183D73E30`),
  `RGamePredictJoiningGameState.TransitionOut()` (`0x183DED9D0`),
  `RGameJoiningGameState.Update()` (`0x183DEDC90`),
  `RGameLoadingGameState.Simulation_SimulationShutdownUIFlow(...)` (`0x183DEE1B0`),
  `RGameLoadingGameUIState.TransitionOut()` (`0x183DEE570`).
- **Add** : `AudioManager.Init(...)` (`0x183B343B0`),
  `OverlayCanvasController.ICreateHandler.Create()` (`0x183B55480`).

## 11. `UIObjectRequestSignal<T>`

- **Champs** : `Callback` `Action<T>` @0x0.
- **Usage** : `UIObjectAccessorComponent<T>.HandleUIObjectRequest(UIObjectRequestSignal<T>)`
  et `UIObjectInstanceAccessorComponent<T>` ; `HandlerCollection<UIObjectRequestSignal<object>>`
  est présent dans `il2cpp.json` (678 occurrences du nom).
- **Note** : signal **générique** ; voir
  [`12_signaux_morts_et_generiques.md`](12_signaux_morts_et_generiques.md).

---

## Réimplémentation (code propre)

```csharp
public readonly struct UIBackSignal { }
public readonly struct UIModalPopupDisplay { public readonly bool Visible; }
public readonly struct HideAbilityTooltipSignal { }
public readonly struct ShowAbilityTooltipSignal
{
    public AbilityGroup AbilityGroup { get; }
    public string HotKeyName { get; }
    public uint ArmyId { get; }
    public uint EntityId { get; }
    public IntKey<UnitType> UnitType { get; }
}
public readonly struct ShowAbilityTooltipSignalSimple { public string AbilityGroupNameText { get; } }
public readonly struct UIIntelligenceBarVisibilitySignal
{
    public SimPlayer Player { get; }
    public bool IsVisible { get; }
}
public readonly struct DragAndDropStartedSignal { }
public readonly struct CycleLoadingScreenTipSignal { public readonly bool CycleForward; }
public readonly struct ShowLoadingScreenSignal { public GameMode LoadingScreenGameMode { get; } }
public readonly struct HideLoadingScreenSignal { }
public readonly struct UIObjectRequestSignal<T> { public readonly Action<T> Callback; }
```

Navigation (reconstruction) :

```csharp
// NavigationStack.OnCancel
if (canGoBack) _router.PostSignal(new UIBackSignal());

// UIBackListenerComponent.Initialize
_router.AddSignalReceiver<UIBackSignal>(OnBack);
// ... Release
_router.RemoveSignalReceiver<UIBackSignal>(OnBack);
```

---

## Preuves et état

| Affirmation | Niveau | Preuve |
|---|---|---|
| `UIBackSignal` : 5 producteurs, 8 abonnés | prouvé | `_signals_map.tsv` |
| tooltips : 3 signaux, même paire abonné/désabonné | prouvé | `0x183B83AF0` / `0x183B83E00` |
| `CycleLoadingScreenTip` sans producteur `MethodInfo` | prouvé (absence) | `_signals_map.tsv` (0 ligne `post`) + limite §3 de `07` |

État : **complet**.

---

## Voir aussi

- [`../../ui_menus/README.md`](../../ui_menus/README.md)
- [`../../ui_menus/services/08_uimenucontroller_et_navigation.md`](../../ui_menus/services/08_uimenucontroller_et_navigation.md)
- [`12_signaux_morts_et_generiques.md`](12_signaux_morts_et_generiques.md)