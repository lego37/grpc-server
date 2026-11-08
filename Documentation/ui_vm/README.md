# ViewModels et écrans restants

**But** : documenter les **192 types `Uncapped.UI`** qui n'étaient pas encore
couverts par [`../ui_menus/`](../ui_menus/README.md) : **ViewModels** de second
plan, **models** de données, **models de réglages**, **Accessors** d'écran,
**opérateurs de binding**, **convertisseurs Bindy**, **composants UI** et
**signaux** d'UI.

**Périmètre** : 192 types du namespace `Uncapped.UI` (+ les 4 de
`Uncapped.UI.DragAndDrop`, déjà couverts par `ui_menus/`) :

- **ViewModels** (20) : `ABExperimentsVM`, `ActiveBindingHotkeyVM`, `ColorVM`,
  `FriendCountVM`, `FriendPagerVM`, `HotkeyBindingItemVM`,
  `HotkeyBindingResultVM`, `InGamePlayerProfileVM`, `LoadingTooltipVM`,
  `MatchVSAIButtonVM`, `MenuPlayerVM`, `NavigationStackEventListenerVM`,
  `OptionPresetEnumDropdownVM`, `OptionSettingVM<T>`, `PostGameRewardItemVM`,
  `ProvingGroundsButtonVM`, `ShopMainScreenPreviewElementVM`, `TimerBoolVM`,
  `UIFriendVMContainer`, `UIProgressionRewardItemVMContainer`,
  `UISubscriptionVM`, `UnitDamageModifierVM` ;
- **Models** (38) : données d'écran (profils, achats, récompenses, quêtes) ;
- **Models de réglages** (26) : un model par option (`Volume`, `Resolution`, ...) ;
- **Accessors d'écran** (12) : ponts `SignalRouter` → écran ;
- **Composants UI** (23) : audio, canvas, drag, scroll, tooltip, quit ;
- **Convertisseurs Bindy** (6), **opérateurs de binding** (4) ;
- **Enums** (17), **interfaces** (6), **structs/signaux** (8), **mocks** (3).

**Ce que cette documentation n'est pas** :

- ce n'est pas la pile des écrans principaux ni le boot/navigation :
  voir [`../ui_menus/`](../ui_menus/README.md) (13 services) ;
- ce ne sont pas les shaders UI : voir
  [`../ui_menus/shaders/`](../ui_menus/shaders/README.md) ;
- ce n'est pas `Uncapped.UI.Signals` (LOT-03) ni `Uncapped.UI.DragAndDrop`
  (`ui_menus/`) ;
- ce n'est pas l'UI runtime d'unités/aptitudes (LOT-04/LOT-12→13).

**Avertissement de méthode** : `RGame.dll` exporté a des **corps IL vides**.
Toute affirmation de comportement vient du désassemblage de
`GameAssembly.dll`, de `il2cpp.json` ou des dumps managés. Voir
[`00_sources_et_preuves.md`](00_sources_et_preuves.md).

**Faits structurants** :

1. Les ViewModels (`VM`) dérivent d'une base commune et exposent
   `Initialize()`, `RefreshViewModel()`, `Inject(...)`, `Release()`.
2. Les **models** notifient via `IModelObserver` ; les modèles observables
   exposent `Observe`/`Unobserve`.
3. Les **models de réglages** (`*SettingModel`) partagent le cycle
   `CreateModel()` → `LoadSetting()` → `ApplyChange(...)` → `ResetSetting()` ;
   certains implémentent `IResetOptionItem`/`IRevertOptionItem`.
4. Les **opérateurs de binding** sont des opérations pures :
   `BindableIntSumOperator.PerformOperation` (`0x183C7AAA0`) = `a + b` ;
   `BindableIntDifferenceOperator` (`0x183C7AA50`) = `a - b` ;
   `BindableIntComaprisonOperator` (`0x183C7A9B0`) compare via `EqualityOperator`.
5. `TagTextWithColorOperator.PerformOperation` (`0x183C7AAF0`) produit
   `"<color=#" + ToHexString(color) + ">" + text + "</color>"`.
6. Les **convertisseurs Bindy** implémentent `CanConvert`/`Convert` et
   s'enregistrent dans `UncappedConverterRegistry`.

---

## 1. Index des fiches

| Fiche | Rôle | État |
|---|---|---|
| [00_sources_et_preuves.md](00_sources_et_preuves.md) | sources, outils, conventions | **complet** |
| [01_cartographie_stack.md](01_cartographie_stack.md) | 192 types, familles | **complet** |
| [02_flux_execution.md](02_flux_execution.md) | cycle VM, models, réglages | **complet** |
| [03_dependances.md](03_dependances.md) | qui dépend de quoi | **complet** |
| [04_points_entree_et_extensions.md](04_points_entree_et_extensions.md) | où intervenir | **complet** |
| [05_contraintes.md](05_contraintes.md) | Unity, Bindy, TMP, SignalRouter | **complet** |
| [06_recettes.md](06_recettes.md) | recettes reproductibles | **complet** |
| [07_pieges_et_limites.md](07_pieges_et_limites.md) | pièges vérifiés, limites | **complet** |
| [08_verifications.md](08_verifications.md) | commandes et résultats | **complet** |
| [09_viewmodels.md](09_viewmodels.md) | les VMs de second plan | **complet** |
| [10_models_et_reglages.md](10_models_et_reglages.md) | models + réglages | **complet** |
| [11_binding_et_convertisseurs.md](11_binding_et_convertisseurs.md) | opérateurs, convertisseurs | **complet** |
| [12_composants_ui_et_accessors.md](12_composants_ui_et_accessors.md) | composants, accessors, signaux | **complet** |
| [services/README.md](services/README.md) | index des 6 fiches de service | **complet** |
| [fonctions/README.md](fonctions/README.md) | index des 5 fiches de fonctions | **complet** |

---

## 2. Résumé en une page

```text
ViewModels (VM) — dérivent d'une base commune
  Initialize() ; RefreshViewModel() ; Inject(IMenu/IGameDependenciesProvider) ; Release()
  ABExperimentsVM, ActiveBindingHotkeyVM, ColorVM, FriendCountVM, ...
  OptionSettingVM<T> : RequiresClientRestart / ResetSetting / RevertSetting

Models (observables)
  IModelObserver.OnModelChanged(...) ; Observe/Unobserve
  MatchmakingStateModel (FrontServerIntegration) ; DigitalCurrencyModel ; ...

SettingModels (un par option)
  CreateModel() -> LoadSetting() -> ApplyChange(...) -> ResetSetting()
  IResetOptionItem.ResetSetting/RequiresClientRestart ; IRevertOptionItem.RevertSetting
  MasterVolume/Music/SFX/Dialogue/Environment/UnitMovement/Unit voices : IAudioManager

Binding (Bindy)
  BindableIntSumOperator.PerformOperation  0x183C7AAA0  (a + b)
  BindableIntDifferenceOperator            0x183C7AA50  (a - b)
  BindableIntComaprisonOperator            0x183C7A9B0  (EqualityOperator)
  TagTextWithColorOperator                 0x183C7AAF0  (<color=#..>text</color>)
  MyConverter : CanConvert/Convert, enregistré dans UncappedConverterRegistry

Composants UI
  audio (UIAudioComponent, UIButton/UIContainer/UIDragAndDropAudioComponent),
  canvas (UICanvasOverride), scroll, tooltip, quit, crop, drag-rotate

Accessors d'écran
  pont SignalRouter -> écran (EditDeck*, ProvingGrounds*, SelectUnits, ...)
```

---

## 3. Ordre de lecture conseillé

| Objectif | Chemin |
|---|---|
| Comprendre un VM | `09_viewmodels.md` |
| Comprendre les models/réglages | `10_models_et_reglages.md` |
| Ajouter un binding / un convertisseur | `11_binding_et_convertisseurs.md` |
| Ajouter un composant UI | `12_composants_ui_et_accessors.md` |
| Raccorder un écran | `04_points_entree_et_extensions.md` → `06_recettes.md` |
| Diagnostiquer un écran muet | `07_pieges_et_limites.md` |

---

## 4. Avancement

| Livrable | État |
|---|---|
| Index + 13 fiches transverses | **complet** |
| 6 fiches de service (192 types) | **complet** |
| 5 fiches de fonctions | **complet** |
| Audit de couverture (192 types, 0 absent) | **complet** |

Toute fiche dont l'état n'est pas « complet » est un **bug de documentation** :
voir [`../LEDGER/09_roadmap_documentation.md`](../LEDGER/09_roadmap_documentation.md)
(lot LOT-12).

---

## 5. Conventions

- `VA = 0x180000000 + RVA`.
- **prouvé** : lu dans un désassemblage, `il2cpp.json` ou un dump managé.
- **observé** : constaté au runtime.
- **inféré** : déduit sans observation ; à ce jour **aucune affirmation de ce
  dossier n'est « inférée »**.
- **reconstruction** : proposition, pas le retail.
- Les offsets (`+0x10`) sont ceux du dump managé (`Field offset`).
- Les VMs dérivent d'une base à champ `+0x50` : les champs propres commencent
  donc souvent à `+0x58`.
