# 06 — Écran d'édition du deck (`EditDeckScreen`)

**Rôle** : documenter la structure et le runtime de l'écran d'édition : `EditDeckVM`, `DeckVM`, les 8 slots d'unité, les 4 slots de capacité, le drag & drop, la sélection et le bouton de lancement.

**Ce que cette fiche n'est pas** : le détail Bindy de chaque liaison (voir [`../ui_menus/14_ecrans_deck_shop_battlepass.md`](../ui_menus/14_ecrans_deck_shop_battlepass.md) §3). Ici : les types, les champs, l'ordre des appels et la recette.

---

## 1. Identité

| Élément | Valeur |
|---|---|
| `UIPrefabTable` | id `3` |
| Type racine | `Uncapped.UI.EditDeckVM` |
| Prefab | `Assets/RGame/Content/UI/Prefabs/Menu/EditDeck/EditDeckScreen.prefab` |
| Taille | 3 650 119 o |
| Canvas | `WorldLeft` (`5`), repli `UIMenuCanvas` sans cockpit |
| Pool | modal (1 instance) |
| Nœud flow graph | `LoadoutScreen` |

Le mot « loadout » n'existe pas dans les assets : c'est un nom de nœud, pas un prefab.

---

## 2. Structure du prefab

```text
EditDeckScreen (EditDeckVM)
├─ 2DBackground
├─ FeatureToggleVM                 Is3DUIEnabled → 2DBackground.active
├─ GameFeatureUnlockVM             DeckRecommendation.active, TrainingButtonContainer.active
├─ Watermarks (WatermarkVM)
├─ Slot 1 … Slot 8
│   ├─ UnitDeckSlotVM
│   ├─ UnitVM
│   ├─ AbilityVM
│   ├─ BindableBoolLogicOperator
│   └─ 3DUnit (layer 5, z = -100) + UIUnit3DRenderer
├─ DeckAbility1 … DeckAbility4
│   ├─ AbilityDeckSlotVM
│   ├─ DraggableVM
│   ├─ DropTargetVM
│   ├─ AbilityVM
│   └─ InputActionLocalizationVM
└─ 1vAIButton
    ├─ ValidateDeckVM
    ├─ GameActivityVM
    └─ 3 × BindableBoolLogicOperator
```

Chaque `3DUnit` est un `RectTransform` **layer 5**, `localPosition.z = -100`, parenté au slot. Le canvas world-space est à `z = 100` : l'unité se retrouve donc au plan `z = 0` de la caméra UI.

---

## 3. `EditDeckVM`

```csharp
public class EditDeckVM : ViewModel<Deck>,
    IInjectMenuDependencies, IInjectGameDependencies, ICreateHandler
```

### 3.1 Champs

| Offset | Champ | Type | Rôle |
|---:|---|---|---|
| `0x58` | `_deckVM` | `DeckVM` | 8+4 slots |
| `0x60` | `_dragAndDropVM` | `DragAndDropVM` | drag & drop |
| `0x68` | `_deckSelector` | `IDeckSelector` | deck courant |
| `0x70` | `_pool` | `IUIObjectPool` | prefabs |
| `0x78` | `_menuFlowController` | `IMenuFlowController` | navigation |
| `0x80` | `_signalRouter` | `SignalRouter` | signaux |
| `0x88` | `_cosmetics` | `Cosmetics` | couleurs d'armée |
| `0x90` | `_clientConfig` | `ClientGlobalConfigDefinition` | config |
| `0x98` | `_featureToggles` | `FeatureToggles` | UI 3D |
| `0xA0` | `_hdUICamera` | `HDCameraUI` | caméra HDRP UI |
| `0xA8` | `_menuSceneManager` | `IMenuSceneManager` | Hangar |
| `0xB0` | `_cameraController` | `CameraController` | caméra |
| `0xB8` | `_unit3dRenderers` | `UIUnit3DRenderer[]` | 8 rendus 3D |

### 3.2 Méthodes

| Méthode | Rôle |
|---|---|
| `Initialize()` | abonnements + bindings + `Render3DUnits` + caméra |
| `Create()` | création (handler) |
| `RefreshViewModel()` | vide (les slots gèrent) |
| `OnDeckChanged()` | `Render3DUnits()` |
| `Render3DUnits()` | met à jour les 8 `UIUnit3DRenderer` |
| `InitializeCameraFor3DUnitsIn2DUI()` | active la caméra UI pour le layer 5 |
| `UpdateCameraFor3DUnitsIn2DUI()` | bascule selon `FeatureToggles` |
| `ReleaseCameraFor3DUnitsIn2DUI()` | restaure |
| `On3dUIChanged(...)` | `UpdateCameraFor3DUnitsIn2DUI()` |
| `OnDragAndDropCompleted(preview, target)` | déplace une capacité |
| `OnSelectUnitDeckSlot(signal)` | ouvre `SelectDeckUnitScreen` |
| `RegisterDragDropCallbacks(...)` | câble start/complete/cancel |
| `GetDeckSlotTransform(int)` | RectTransform d'un slot |
| `GetAbilitySlotTransform(int)` | RectTransform d'une capacité |
| `FindFirstEmptyAbilitySlot()` | premier slot libre |
| `FindSlotForAbility(AbilityGroup)` | slot d'une ability |
| `MoveAbilityToEmptySlot(int)` | déplacement |
| `Release()` | désabonnements + release caméra |

### 3.3 `Initialize` (prouvé)

```text
Initialize()
  ├─ abonnement SelectUnitDeckSlotSignal
  ├─ abonnement ValueChangedArgs<bool> (3D UI)
  ├─ RegisterDragDropCallbacks(OnDragAndDropCompleted)
  ├─ abonnement IDeckSelector.DeckChanged
  ├─ InitializeBindings(false)
  ├─ Render3DUnits()
  └─ UpdateCameraFor3DUnitsIn2DUI()
```

---

## 4. `DeckVM`

```csharp
public class DeckVM : ViewModel<Deck>
{
    private UnitDeckSlotVM[] _unitDeckSlotVMs;      // +0x58
    private AbilityDeckSlotVM[] _abilityDeckSlotVMs; // +0x60

    public UnitDeckSlotVM[] UnitDeckSlotVMs { get; }
    public AbilityDeckSlotVM[] AbilitySlotVMs { get; }

    public void Create();
    public void CopyDeck();
    public void UpdateUnitDeckSlotsCounterStatus(EntityConfig sourceUnit);
}
```

`Create` appelle la base puis `RefreshViewModel`, qui construit les modèles de slot :

```text
RefreshViewModel()
  → new UnitDeckSlotModel(i, Deck) ×8
  → new AbilityDeckSlotModel(i, Deck) ×4
```

Les ViewModels de slot sont **sérialisés dans le prefab** (`DeckVM._unitDeckSlotVMs`), pas créés dynamiquement.

---

## 5. `UnitDeckSlotVM`

```csharp
public class UnitDeckSlotVM : ViewModel<UnitDeckSlotModel>, IInjectMenuDependencies
```

| Offset | Champ | Rôle |
|---:|---|---|
| `0x58` | `_toggles` | `UIUnitDetailsToggleField[]` |
| `0x60` | `_unitVM` | `UnitVM` |
| `0x68` | `_abilityVM` | `AbilityVM` |
| `0x70` | `_inputActionLocalizationVM` | hotkey |
| `0x78` | `_slotSprite` | icône du slot |
| `0x80` | `_slotName` | nom du slot |
| `0x88` | `_buttonName` | nom du bouton |
| `0x90`…`0x96` | booléens | `HasUnit`, `IsUnitValidForSlot`, `IsHoveringActiveAbility`, `SlotHasNewUnits`, `IsCounterUnit`, `IsCounteredByUnit`, `ShowUnitToolTip` |
| `0x98` | `_staticGameDataProvider` | données |
| `0xA0` | `_clientConfig` | config |
| `0xA8` | `_inputActionPanelMappingTable` | hotkeys |
| `0xB0` | `_signalRouter` | signaux |
| `0xB8` | `_accountService` | unlocks |
| `0xC0` | `_pool` | prefabs |
| `0xC8` | `_tailoredUX` | personnalisation |
| `0xD0` | `_unitCountersConfig` | counters |

Propriétés liées : `SlotSprite`, `ButtonName`, `HasUnit`, `SlotName`, `IsHoveringActiveAbility`, `SlotHasNewUnits`, `IsUnitValidForSlot`, `IsCounterUnit`, `IsCounteredByUnit`, `ShowUnitToolTip`.

Séquence `RefreshViewModel` : voir [02](02_flux_execution.md) §7.

### 5.1 Interactions

```text
OnPointerEnterDeckSlot() → ShowUnitToolTip / hover
OnPointerExitDeckSlot()  → hide
OnSelectSlot() / OnUnitDeckSlotClicked()
  → SelectUnitDeckSlotSignal
  → EditDeckVM.OnSelectUnitDeckSlot
```

---

## 6. `AbilityDeckSlotVM` et drag & drop

```csharp
public class AbilityDeckSlotVM : ViewModel<AbilityDeckSlotModel>
{
    public bool HasAbility { get; }
    public void Initialize();
}
```

Le prefab `AbilityDeckSlotDragPreview` (id `25`) sert d'aperçu de drag.

```text
DragAndDropVM
  ├─ DraggableVM  (CanDrag, IsDragging)
  └─ DropTargetVM (IsDragPreviewOverlapping)

EditDeckVM.RegisterDragDropCallbacks(start, complete, cancel)
  start    : crée l'aperçu
  complete : OnDragAndDropCompleted(preview, target)
               → Deck.MoveAbilityToEmptySlot / SwapAbilities
               → DeckSelector.SetDeck(Deck)
  cancel   : détruit l'aperçu
```

Les slots de capacité sont les seules cibles de drag ; les unités ne se déplacent pas par drag dans ce build (elles passent par `SelectDeckUnitScreen`).

---

## 7. Sélection d'unité depuis un slot

```text
UnitDeckSlotVM.OnSelectSlot()
  → SelectUnitDeckSlotSignal { Deck, DeckSlotIndex }
  → EditDeckVM.OnSelectUnitDeckSlot
      → MenuFlowController.TravelToScreen(
            new UILinkWithModel {
                PrefabKey = 7,
                Model = new SelectDeckUnitModel(slotIndex, deck)
            })
  → SelectDeckUnitScreen (id 7, Popup)
```

Voir [07](07_ui_selection_unite.md).

---

## 8. Bouton de lancement

`1vAIButton` combine :

```text
ValidateDeckVM.IsDeckValid
GameActivityVM.IsInQueueOrActiveGameOrParty
        │
        └─ 3 × BindableBoolLogicOperator
              ├─ Icon.active / LockedIconContainer.active
              ├─ 1vAIButton.interactable
              └─ InvalidDeckTooltipContainer.active
```

La sortie exacte de chaque opérateur est décrite dans [`../ui_menus/14_ecrans_deck_shop_battlepass.md`](../ui_menus/14_ecrans_deck_shop_battlepass.md) §3.5.

---

## 9. Recette : écran minimal

### 9.1 Hiérarchie

```text
EditDeckScreen (RectTransform, CanvasGroup, EditDeckVM)
├─ Slots (HorizontalLayoutGroup)
│   ├─ Slot0 … Slot7  (UnitDeckSlotVM + UnitVM + 3DUnit)
├─ Abilities (HorizontalLayoutGroup)
│   └─ DeckAbility0 … DeckAbility3 (AbilityDeckSlotVM + DraggableVM + DropTargetVM)
└─ PlayButton (ValidateDeckVM + GameActivityVM)
```

### 9.2 Initialisation

```csharp
public sealed class EditDeckScreen : UiView
{
    [SerializeField] DeckView _deck;
    [SerializeField] ValidateDeck _validate;
    [SerializeField] Unit3DSlot[] _slots3D;

    IDeckSelector _selector;

    public override void Initialize()
    {
        _selector = Services.Get<IDeckSelector>();
        _selector.DeckChanged += OnDeckChanged;
        _deck.Bind(_selector.SelectedDeck);
        _validate.Bind(_selector.SelectedDeck);
        Render3D();
        base.Initialize();
    }

    void OnDeckChanged()
    {
        _deck.Refresh();
        _validate.Refresh();
        Render3D();
    }

    void Render3D()
    {
        for (int i = 0; i < 8; i++)
            _slots3D[i].SetUnit(_selector.SelectedDeck.Units[i],
                                Services.Get<Cosmetics>().EquippedArmyColors);
    }

    public override void Release()
    {
        _selector.DeckChanged -= OnDeckChanged;
        base.Release();
    }
}
```

### 9.3 Slot

```csharp
public sealed class UnitDeckSlot : MonoBehaviour
{
    [SerializeField] TMP_Text _name;
    [SerializeField] Image _icon;
    [SerializeField] GameObject _empty, _filled, _locked;

    public void Bind(Deck deck, int index, UnitDefinition unit, DeckSlotFlags flag)
    {
        bool has = unit != null;
        _filled.SetActive(has);
        _empty.SetActive(!has);
        _locked.SetActive(has && (unit._deckSlotFlags & flag) == 0);
        _name.text = has ? unit.name : "";
        _icon.enabled = has;
    }
}
```

---

## 10. Pièges

| Piège | Réalité |
|---|---|
| croire que `DeckVM` crée les slots | ils sont sérialisés dans le prefab |
| appeler `Render3DUnits` avant `InitializeBindings` | bindings pas prêts |
| oublier `UpdateCameraFor3DUnitsIn2DUI` | unités 3D invisibles |
| remplacer `SelectedDeck` | utiliser `CopyFromDeck` |
| déplacer une unité par drag | pas implémenté ; passer par `SelectDeckUnitScreen` |
| oublier `DeckSelector.SetDeck` après `UpdateUnitSlot` | pas de sauvegarde ni de rafraîchissement |
| croire que `EditDeckVM.RefreshViewModel` fait quelque chose | il est vide |

---

## 11. Voir aussi

- Bindy complet : [`../ui_menus/14_ecrans_deck_shop_battlepass.md`](../ui_menus/14_ecrans_deck_shop_battlepass.md)
- Sélection d'unité : [07_ui_selection_unite.md](07_ui_selection_unite.md)
- 3D dans l'UI : [08_apercu_3d_dans_ui.md](08_apercu_3d_dans_ui.md)
- Modèle : [03_modele_de_donnees.md](03_modele_de_donnees.md)
- Flux : [02_flux_execution.md](02_flux_execution.md)