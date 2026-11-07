# services/09 — Post-game, progression et boutique (12 types)

**Namespace** : `Uncapped.Signals`.
**État** : **complet**.

---

## 1. `UIPostGameFlowSignal`

- **Champs** : `Next` `PostGameScreens` @0x0.
- **Post** (7) :
  `ProvingGroundsMatchResultVM.GetReward()` (`0x183C71850`),
  `ProvingGroundsMatchResultVM.OnContinue()` (`0x183C72A80`),
  `BattlepassPostGameVM.OnContinue()` (`0x183C94F20`),
  `RewardGrantedDialogVM.Continue()` (`0x183D37620`),
  `LeaguePromotionVM.OnContinue()` (`0x183D5D850`),
  `MatchResultVM.OnContinue()` (`0x183D610C0`),
  `QuestProgressVM.OnContinue()` (`0x183D627E0`).
- **Add** : `UIPostGameController+BasePostGameFSMState.TransitionIn()` (`0x183B7A040`).
- **Rmv** : `UIPostGameController+BasePostGameFSMState.TransitionOut()` (`0x183B7A110`).
- **Note** : Machine à états post-game ; chaque écran poste l'écran **suivant**
  en fin de « continue ».

## 2. `PostGameScreens` (enum imbriqué)

| Valeur | Nom |
|---:|---|
| 0 | `None` |
| 1 | `MatchResult` |
| 2 | `ProvingGroundsRewards` |
| 3 | `LeaguePromotion` |
| 4 | `QuestProgress` |
| 5 | `BattlePassRewards` |
| 6 | `AdditionalRewardsGranted` |
| 7 | `End` |

Preuve : `DiffableCs/RGame/Uncapped/Signals/UIPostGameFlowSignal.cs`.

## 3. `UIPostGameFlowEndSignal`

- **Champs** : vide.
- **Post** :
  `UIPostGameController.ProcessUpdate()` (`0x183B79B50`),
  `UIPostGameController.OnEnterCustomGameLobbySignal(EnterCustomGameLobbySignal)` (`0x183B79FE0`),
  `MatchPlayerProfileVM.ViewProfile()` (`0x183D5F400`),
  `RGameSingleton+<ProcessUpdate>d__315.MoveNext()` (`0x183DF8730`).
- **Add** : `RGameMainListenerStack.RegisterListeners()` (`0x183C11790`).
- **Rmv** : `RGameMainListenerStack.UnregisterListeners()` (`0x183C118F0`).
- **Note** : fin du flux post-game ; le listener global se désabonne.

## 4. `UIPostGamePopUpDismissSignal`

- **Champs** : `ShouldClaimReward` bool @0x0.
- **Post** : `PostGameLevelUpNoticeVM.OnCancel()` (`0x183D61880`),
  `PostGameLevelUpNoticeVM.OnOk()` (`0x183D618D0`).
- **Add / Rmv** : **aucun** dans le binaire (voir §13).
- **Statut** : **posté sans abonné**.

## 5. `UIPostGamePGUnitChoiceSelectedSignal`

- **Champs** : `SelectedUnit` `IntKey<UnitType>` @0x0.
- **Post** : `ProvingGroundsUnitChoiceDialogVM.OnSelectionConfirm()` (`0x183C73D40`).
- **Add / Rmv** : **aucun**.
- **Statut** : **posté sans abonné**.

## 6. `UIPostGamePGRewardDismissSignal`

- **Champs** : vide.
- **Post / Add / Rmv** : **aucun** ; **0 occurrence** dans `il2cpp.json`.
- **Statut** : **absent du binaire** (code mort).

## 7. `UIPostGamePGUnitChoicePopupSignal`

- **Champs** : `Unit1` `IntKey<UnitType>` @0x0, `Unit2` `IntKey<UnitType>` @0x4.
- **Post / Add / Rmv** : **aucun** ; **0 occurrence** dans `il2cpp.json`.
- **Statut** : **absent du binaire** (code mort).

## 8. `UIShopRewardUnlockContinueSignal`

- **Champs** : vide.
- **Post** : `UIShopRewardUnlockVM.OnContinueButtonClicked()` (`0x183D4E040`).
- **Add / Rmv** : **aucun**.
- **Statut** : **posté sans abonné**.

## 9. `UIShopRewardUnlockEquipSignal`

- **Champs** : vide.
- **Post** : `UIShopRewardUnlockVM.OnEquipButtonClicked()` (`0x183D4DFF0`).
- **Add / Rmv** : **aucun**.
- **Statut** : **posté sans abonné**.

## 10. `SelectedBundleItemChangedSignal`

- **Champs** : `SelectedModel` `BundleItemPreviewModel` @0x0 (propriété get-only).
- **Post** :
  `BundleItemPreviewVM.OnItemSelected()` (`0x183C96400`),
  `BundlePreviewVM.AutoSelectFirstItem()` (`0x183C97160`),
  `BundlePreviewVM.RefreshViewModel()` (`0x183C97FB0`).
- **Add** : `BundlePreviewVM.Initialize()` (`0x183C96D30`),
  `ProgressionVM.Initialize()` (`0x183D32AF0`).
- **Rmv** : `BundlePreviewVM.Release()` (`0x183C96E00`),
  `ProgressionVM.Release()` (`0x183D32C40`).

## 11. `SelectedProgressionRewardItemChangedSignal`

- **Champs** : `RewardItem` `ProgressionRewardItemRuntime` @0x0 (propriété get-only).
- **Post** :
  `ProgressionRewardItemVM.OnItemSelected()` (`0x183D2E3C0`),
  `ProgressionVM.SelectItemByLevel(uint, bool)` (`0x183D33300`).
- **Add** : `BattlepassFinalRewardVM.Initialize()` (`0x183C93490`),
  `ProgressionVM.Initialize()` (`0x183D32AF0`).
- **Rmv** : `BattlepassFinalRewardVM.Release()` (`0x183C935E0`),
  `ProgressionVM.Release()` (`0x183D32C40`).

## 12. `AnyRecommendedDeckSelectedSignal`

- **Champs** : vide.
- **Post** : `DeckRecommendationDialogVM.OnAnyRecommendedClicked()` (`0x183CDB4A0`).
- **Add** : `WaitForAnyRecommendedDeckSelected+<Await>d__10.MoveNext()` (`0x183D9ADE0`).
- **Rmv** : même méthode (`0x183D9ADE0`) — l'objectif s'abonne puis se retire
  dans la coroutine.

---

## 13. Bilan « posté sans abonné » (prouvé)

| Signal | `PostSignal` dans `il2cpp.json` | `AddSignalReceiver` | Verdict |
|---|---|---|---|
| `UIPostGamePopUpDismissSignal` | oui (`0x1811F3650`) | **non** | posté dans le vide |
| `UIPostGamePGUnitChoiceSelectedSignal` | oui (`0x1811F3A50`) | **non** | posté dans le vide |
| `UIShopRewardUnlockContinueSignal` | oui (`0x1811F3650`) | **non** | posté dans le vide |
| `UIShopRewardUnlockEquipSignal` | oui (`0x1811F3650`) | **non** | posté dans le vide |

Et « abonné sans producteur » :

| Signal | `AddSignalReceiver` | `PostSignal` | Verdict |
|---|---|---|---|
| `CycleLoadingScreenTipSignal` | oui (`0x1811F2090`) | **non** | écoute un signal jamais émis |
| `ToggleDynamicResolutionTuningSignal` | oui (`0x1811F2090`) | **non** | idem |
| `DebugDrawPopupTextSignal` | oui (`0x1811F2090`) | **non** | idem |

Aucun appelant de `PostSignal(Object)` (`0x183E57C80`) n'existe dans
`RGame*`/`Assembly-CSharp*`/`DoozyRuntime` : le chemin `object` n'explique pas
ces trois signaux. Ils sont donc **vestigiaux** dans ce build (ou émis par un
chemin non compilé).

> Ces constats sont des **preuves d'absence** limitées au périmètre scanné
> (assemblies de jeu). Voir [`../07_pieges_et_limites.md`](../07_pieges_et_limites.md) §3.

---

## Réimplémentation (code propre)

```csharp
public readonly struct UIPostGameFlowSignal { public readonly PostGameScreens Next; }
public enum PostGameScreens
{
    None = 0, MatchResult = 1, ProvingGroundsRewards = 2, LeaguePromotion = 3,
    QuestProgress = 4, BattlePassRewards = 5, AdditionalRewardsGranted = 6, End = 7
}
public readonly struct UIPostGameFlowEndSignal { }
public readonly struct UIPostGamePopUpDismissSignal { public readonly bool ShouldClaimReward; }
public readonly struct UIPostGamePGUnitChoiceSelectedSignal { public readonly IntKey<UnitType> SelectedUnit; }
public readonly struct UIPostGamePGRewardDismissSignal { }
public readonly struct UIPostGamePGUnitChoicePopupSignal
{
    public readonly IntKey<UnitType> Unit1;
    public readonly IntKey<UnitType> Unit2;
}
public readonly struct UIShopRewardUnlockContinueSignal { }
public readonly struct UIShopRewardUnlockEquipSignal { }
public readonly struct SelectedBundleItemChangedSignal { public BundleItemPreviewModel SelectedModel { get; } }
public readonly struct SelectedProgressionRewardItemChangedSignal { public ProgressionRewardItemRuntime RewardItem { get; } }
public readonly struct AnyRecommendedDeckSelectedSignal { }
```

Machine post-game (reconstruction fidèle au retail) :

```csharp
private void OnContinue()
{
    _router.PostSignal(new UIPostGameFlowSignal(NextScreenAfter(_current)));
}
// UIPostGameController+BasePostGameFSMState.TransitionIn
_router.AddSignalReceiver<UIPostGameFlowSignal>(OnNextScreen);
```

---

## Preuves et état

| Affirmation | Niveau | Preuve |
|---|---|---|
| 7 producteurs de `UIPostGameFlowSignal` | prouvé | `_signals_map.tsv` |
| 2 signaux absents du binaire | prouvé | 0 occurrence `il2cpp.json` |
| 4 signaux postés sans abonné | prouvé | instantiation `PostSignal` sans `AddSignalReceiver` |
| 3 signaux écoutés sans producteur | prouvé | inverse |

État : **complet**.

---

## Voir aussi

- [`12_signaux_morts_et_generiques.md`](12_signaux_morts_et_generiques.md)
- [`../warpath/README.md`](../../warpath/README.md)
- [`../../ui_menus/services/13_notifications_et_postgame.md`](../../ui_menus/services/13_notifications_et_postgame.md)