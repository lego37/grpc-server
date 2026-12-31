# 05 — Contraintes

**Rôle** : ce que la pile UI restante impose.

---

## 1. Contraintes Unity

| Contrainte | Détail |
|---|---|
| `MonoBehaviour` | composants UI, accessors, receivers (`UICanvasOverride`, `UIShowTooltip`, `UIAudioComponent`, ...) |
| `UnityEngine.UI` | `Canvas`, `GraphicRaycaster`, `Image`, `AspectRatioFitter`, `Selectable`, `LayoutGroup` |
| `TextMeshPro` | `TMP_Text`, `TMP_Dropdown`, `TextMeshProUGUI` |
| `RectTransform` | `BetterContentSizeFitter`, `CheckOverlappingRectTransforms` |
| `AssetReference` / `AsyncOperationHandle<GameObject>` | `UIGameCompletedContent` (chargement d'UI View) |
| `CoroutineHandle` | VMs asynchrones (`TimerBoolVM`, `HotkeyBindingResultVM`) |

## 2. Contraintes Doozy UI / Bindy

| Contrainte | Détail |
|---|---|
| base VM | les VMs dérivent d'une base : champs propres à `+0x50`/`+0x58` |
| `BindableOperator` | opérateurs via `PerformOperation` (pur) |
| `ConverterRegistry` | un convertisseur doit `registerToConverterRegistry` |
| `UIView` / `UIContainer` | conteneurs d'écran |
| `TMP_Dropdown` | receivers d'enum/strings |

## 3. Contraintes de dépendances

| Contrainte | Détail |
|---|---|
| injection | `IMenuDependenciesProvider`/`IGameDependenciesProvider` (jamais `FindObjectOfType`) |
| signaux | `SignalRouter` pour toute action inter-écrans |
| model | observer via `IModelObserver`, ne pas sonder |
| audio | `IAudioManager` injecté |
| options | les `*SettingModel` dépendent du schéma d'options (`ui_menus/services/02`) |

## 4. Contraintes de réglages

| Contrainte | Détail |
|---|---|
| cycle | `CreateModel` → `LoadSetting` → `ApplyChange` → `ResetSetting` |
| reset/revert | `IResetOptionItem.RequiresClientRestart` peut exiger un redémarrage |
| conversion | `FullScreenModeSettingModel` convertit `UncappedScreenMode` ↔ `FullScreenMode` |
| audio | les volumes utilisent une courbe (`_transferFunctionCurvature`) + `_exposedParameter` |

## 5. Limites connues

- Les **écrans principaux** (boot, navigation, écrans deck/shop/battlepass) sont
  dans [`../ui_menus/`](../ui_menus/README.md) : LOT-12 ne couvre que les types
  restants.
- Le **drag & drop** (`Uncapped.UI.DragAndDrop`) est couvert par `ui_menus/`.
- Les **corps `RGame.dll`** exportés sont vides : comportement prouvé par
  désassemblage.
- Les VMs asynchrones (`<...>d__N`) sont des machines d'état générées : le
  comportement est décrit par la méthode publique appelante.
- Les champs d'une **enum imbriquée** apparaissent parfois dans le même fichier
  que son type parent ; `_uivm_common.py` découpe par type pour l'éviter.

## 6. Voir aussi

- [`07_pieges_et_limites.md`](07_pieges_et_limites.md)
- [`../ui_menus/services/02_tables_de_donnees.md`](../ui_menus/services/02_tables_de_donnees.md)
