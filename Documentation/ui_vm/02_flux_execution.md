# 02 — Flux d'exécution

**Rôle** : cycle de vie d'un ViewModel, d'un model observé et d'un réglage.

---

## 1. Vue d'ensemble

```text
[écran ouvert]
  UIMenuController / UILifecycleOwner (ui_menus/)
    -> ViewModel.Initialize()
    -> ViewModel.Inject(IMenuDependenciesProvider / IGameDependenciesProvider)
    -> ViewModel.RefreshViewModel()          (à chaque changement)
    -> bindings Bindy (opérateurs + convertisseurs) -> vues

[model observé]
  Model.Observe(IModelObserver)
    -> IModelObserver.OnModelChanged(...)
    -> VM.RefreshViewModel()

[réglages]
  SettingModel.CreateModel()   (lit la config source)
  SettingModel.LoadSetting()   (valeur courante)
  SettingModel.ApplyChange(..) (écrit + OptionSettingChanged)
  SettingModel.ResetSetting()  / RevertSetting()
```

---

## 2. Cycle de vie d'un ViewModel

| Étape | Méthode | Remarque |
|---|---|---|
| init | `Initialize()` | présent sur `ABExperimentsVM`, `FriendCountVM`, `NavigationStackEventListenerVM`, ... |
| injection | `Inject(IMenuDependenciesProvider)` / `Inject(IGameDependenciesProvider)` | présent sur `ActiveBindingHotkeyVM`, `InGamePlayerProfileVM`, `MatchVSAIButtonVM`, `UIRestartFTUEButton` |
| rafraîchissement | `RefreshViewModel()` | `protected virtual`, appelé sur changement |
| libération | `Release()` | désabonne les signaux |

VMs typiques :

| VM | Spécificité |
|---|---|
| `ActiveBindingHotkeyVM` | bind de touche, `DoBindingWhenReady` (coroutine) |
| `HotkeyBindingResultVM` | `StartCountdown` (coroutine), confirmation de bind |
| `InGamePlayerProfileVM` | injecte menu **et** jeu ; `_deckVM`, portraits |
| `ProvingGroundsButtonVM` | `OnProvingGroundsButtonClicked`, `_progressBar` |
| `TimerBoolVM` | `TriggerActivation`/`TriggerCompletion` (bool temporisé) |
| `NavigationStackEventListenerVM` | `_isStackEmpty` (état de pile) |
| `OptionSettingVM<T>` | `ResetSetting`/`RevertSetting`/`RequiresClientRestart` |

---

## 3. Models observés

```text
MatchmakingStateModel.Observe(observer)
  get_CurrentlyInQueue      0x183D23500
  get_MatchmakingStatus     0x183D236A0
  get_CurrentServerTime / get_Party / get_PartyMembers / ...
  -> _modelChanged()        (sur signal)
```

`MatchmakingStateModel(FrontServerIntegration frontend, SignalRouter router)`
(`+0x10`/`+0x18`) notifie via `_modelChanged` (`+0x20`).

Autres models observables : `DigitalCurrencyModel` (`_count`, `_modelChanged`),
`DailyLoginRewardItemRuntime` (`Observe`/`Unobserve`, `RuntimeUpdated`),
`SocialLinkRewardItemRuntime`.

---

## 4. Models de réglages

Chaque option a un `*SettingModel` :

```text
CreateModel()   -> construit l'état (valeurs disponibles, défauts)
LoadSetting()   -> lit la valeur courante
ApplyChange(v)  -> écrit la valeur + déclenche OptionSettingChanged
ResetSetting()  -> repasse au défaut (IResetOptionItem)
RevertSetting() -> revient à la valeur précédente (IRevertOptionItem)
```

| Model | `ApplyChange` | `IReset`/`IRevert` |
|---|---|---|
| `MasterVolumeSettingModel` | `float` | `ResetSetting` |
| `MusicVolumeSettingModel` | `float` | `ResetSetting` |
| `SFXVolumeSettingModel` | `float` | `ResetSetting` |
| `DialogueVolumeSettingModel` | `float` | `ResetSetting` |
| `EnvironmentVolumeSettingModel` | `float` | `ResetSetting` |
| `UnitVolumeSettingModel` | `float` | `ResetSetting` |
| `UnitMovementVolumeSettingModel` | `float` | `ResetSetting` |
| `ScreenResolutionSettingModel` | `int` | `Reset`+`Revert` |
| `GraphicsPresetSettingModel` | `int` | `Reset` |
| `FullScreenModeSettingModel` | `int` | `Reset` |
| `MouseSensitivitySettingModel` | `float` | `Reset` |
| `RefreshRateSettingModel` | `int` | `Reset` |
| `VSyncSettingModel` / `UpscaleMethodSettingModel` | `int` | `Reset` |
| `EnableFocusFireSettingModel` / `EnableAudioInBackgroundModel` | `bool` | `Reset` |
| `MenuFrameCapSettingModel` | `bool` | `Reset` |
| `InvertMousePanSettingModel` | `bool` | `Reset` |
| `OptionSettingEnumModel` / `OptionSettingStringListModel` | enum / string | — |

`OptionSettingModel` (`0x…`) est la base : `OptionSettingChanged` (`+0x10`),
`LoadSetting` (`0x1806AF170`), `RevertSetting` (`0x183D19B10`).

---

## 5. Opérateurs de binding et convertisseurs

```text
BindableIntSumOperator.PerformOperation(a,b)        0x183C7AAA0  -> a + b
BindableIntDifferenceOperator.PerformOperation(a,b) 0x183C7AA50  -> a - b
BindableIntComaprisonOperator.PerformOperation(a,b) 0x183C7A9B0  -> EqualityOperator
TagTextWithColorOperator.PerformOperation(text, c)  0x183C7AAF0  -> "<color=#HEX>text</color>"
```

Convertisseurs : `CanConvert(source, target)` puis `Convert(value, target)`,
enregistrés découverte par `UncappedConverterRegistry`.

---

## 6. Composants UI

| Composant | Rôle | Cycle |
|---|---|---|
| `UIAudioComponent` | joue un `UIAudioEventConfig` | `Play()` |
| `UIOnEnableAudioComponent` | joue à l'`OnEnable` | `OnEnable()` |
| `UIButtonAudioComponent` / `UIContainerAudioComponent` / `UIDragAndDropAudioComponent` | audio contextuel | événements UI |
| `UICanvasOverride` | canvas/raycaster/render order | `UpdateCanvas(bool)` |
| `UIMouseScrollHandler` | molette → `UnityEvent` | coroutine `CheckScroll` |
| `UIShowTooltip` | tooltip au survol | `OnPointerEnter`/`Exit` |
| `UIMenuScreenInputBlocker` | bloque l'input d'écran | `SetEnableBlocking(bool)` |
| `UICropImage` | sprite rogné (`AspectRatioFitter`) | `get/set_CroppedSprite` |
| `UIQuitButton` | quitte l'app | `Quit()` |
| `UIReleaseTrigger` | `UnityEvent` au relâchement | — |

---

## 7. Accessors d'écran

Un accessor est un pont mince : `SignalRouter` → écran. Types : `EditDeckBack`,
`EditDeckButton`, `EditDeckPractice`, `EditDeckScreen`,
`PracticeVAIButton`, `ProvingGroundsButton`, `ProvingGroundsScreen`,
`ProvingGroundsScreenBack`, `RecommendedDeckContainer`,
`SelectUnitsScreen`, `UIIntelligenceBar`, `UnitOverviewTab`.

```text
[clic UI] -> UIAccessor (MonoBehaviour) -> SignalRouter.Emit(signal)
          -> écran/navigation (ui_menus/)
```

---

## 8. Ordre d'exécution (prouvé)

```text
1. écran ouvert -> VM.Initialize -> VM.Inject(...)
2. VM.Observe(models) ; models notifient OnModelChanged
3. VM.RefreshViewModel -> bindings Bindy -> vues
4. réglages : CreateModel -> LoadSetting -> ApplyChange -> Reset/Revert
5. écran fermé -> VM.Release (désabonnement)
```

---

## 9. Voir aussi

- [`09_viewmodels.md`](09_viewmodels.md)
- [`10_models_et_reglages.md`](10_models_et_reglages.md)
- [`../ui_menus/05_runtime.md`](../ui_menus/05_runtime.md)
