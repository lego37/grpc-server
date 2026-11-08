# 03 — Dépendances

**Rôle** : qui dépend de quoi dans les VMs, models, réglages et composants UI.

---

## 1. Sens des dépendances

```text
UnityEngine (MonoBehaviour, UnityEngine.UI, TextMeshPro, RectTransform)
      ▲
Doozy UI / Bindy (BindableOperator, ConverterRegistry, UIView, UIContainer, TMP_Dropdown)
      ▲
Uncapped (SignalRouter, SignalStream, NavigationStack, IModelObserver,
      IMenuDependenciesProvider, IGameDependenciesProvider, IAudioManager)
      ▲
Uncapped.UI (192 types)
      ▲
Services : MatchDataManager, AccountService, FrontServerIntegration,
      ProvingGroundsRuntime, ServiceManager, StaticGameData, Simulation,
      Cosmetics, ClientGlobalConfigDefinition, TutorialConfig
```

---

## 2. Dépendances par groupe

| Groupe | Dépend de | Utilisé par |
|---|---|---|
| ViewModels | base VM, `SignalRouter`, `IMenuDependenciesProvider` | écrans (`ui_menus/`) |
| Models | `IModelObserver`, services | VMs |
| `*SettingModel` | `OptionSettingModel`, `IAudioManager`, `AccountService` | écran Options |
| opérateurs de binding | Doozy `BindableOperator` | graphe Bindy |
| convertisseurs | `ConverterRegistry` | Bindy |
| composants UI | `IAudioManager`, Unity UI, `SignalRouter` | prefabs |
| Accessors | `SignalRouter`, écrans | prefabs |
| `UIGameCompletedContent` | `Simulation`, `ServiceManager`, `MatchDataManager`, `AsyncOperationHandle<GameObject>` | fin de partie |
| `MatchmakingStateModel` | `FrontServerIntegration`, `SignalRouter` | matchmaking UI |
| `InGamePlayerProfileVM` | `DeckVM`, `CosmeticItemVM`, `ProvingGroundsRuntime` | profil en partie |

---

## 3. Points de couplage

| Couplage | Détail | Fiche |
|---|---|---|
| VM ↔ écran | `UILifecycleOwner`/`UIMenuController` | [`../ui_menus/07`](../ui_menus/services/07_uilifecycleowner_et_viewmodels.md) |
| VM ↔ signaux | `SignalRouter` | LOT-03 (`signals/`) |
| model ↔ observateur | `IModelObserver.OnModelChanged` | [`02`](02_flux_execution.md) |
| réglages ↔ audio | `IAudioManager` | LOT-07 (`audio/`) |
| réglages ↔ config | `GlobalConfig`, `ClientGlobalConfigDefinition` | LOT-08 (`entity_config/`) |
| UI ↔ IA/partie | `Simulation`, `MatchDataManager` | LOT-01/LOT-10 |
| UI ↔ cosmétiques | `CosmeticItemVM`, `IntKey<CosmeticItem>` | `cosmetiques/` |
| UI ↔ FTUE/PG | `ProvingGroundsRuntime`, `TutorialConfig` | LOT-05 (`objectives/`) |
| composants ↔ audio | `UIAudioEventConfig` | LOT-07 |
| convertisseurs ↔ Bindy | `ConverterRegistry` | [`../ui_menus/06`](../ui_menus/06_viewmodels_bindy.md) |

---

## 4. Ce que LOT-12 ne duplique pas

| Domaine | Où |
|---|---|
| écrans principaux, boot, navigation | [`../ui_menus/`](../ui_menus/README.md) |
| shaders UI | [`../ui_menus/shaders/`](../ui_menus/shaders/README.md) |
| signaux | LOT-03 (`signals/`) |
| audio | LOT-07 (`audio/`) |
| config/données | LOT-08 (`entity_config/`) |
| drag and drop | [`../ui_menus/`](../ui_menus/README.md) (`Uncapped.UI.DragAndDrop`) |
| quand/quels événements | LOT-11 (`conditions/`) |

---

## 5. Dépendances de génération

- `TMPDropdownEnumBindReceiver` / `TMPDropdownStringListBindReceiver` dépendent
  de `TextMeshPro` (`TMP_Dropdown`).
- Les convertisseurs Bindy vivent dans l'assembly
  `RGame.UI.DoozyRuntime.Bindy` mais utilisent le namespace `Uncapped.UI`.
- `UncappedConverterRegistry` est le point d'enregistrement des convertisseurs.
- Les `*SettingModel` dépendent du schéma d'options de `ui_menus/services/02`.

---

## 6. Voir aussi

- [`02_flux_execution.md`](02_flux_execution.md)
- [`services/README.md`](services/README.md)
