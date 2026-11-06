# 07 — Écran de sélection d'unité (`SelectDeckUnitScreen`)

**Rôle** : documenter l'écran qui s'ouvre quand le joueur clique un slot du deck : grille d'unités par catégorie, détail, coût, équipement/swap/retrait, erreurs.

---

## 1. Identité

| Élément | Valeur |
|---|---|
| `UIPrefabTable` | id `7` |
| Type racine | `Uncapped.UI.SelectDeckUnitVM` |
| Prefab | `.../Menu/EditDeck/SelectDeckUnitScreen.prefab` |
| Canvas | `Popup` (`0`) |
| Modèle | `SelectDeckUnitModel(deckSlotIndex, deck)` |
| Cartes | `SelectDeckUnitItem.prefab` (id `8`, 20/50) |
| Colonnes | `SelectDeckUnitSlotGrid.prefab` (id `10`) |

Le modèle d'ouverture vient de `EditDeckVM.OnSelectUnitDeckSlot` :

```csharp
new SelectDeckUnitModel(deckSlotIndex, deck)
```

---

## 2. `SelectDeckUnitVM`

```csharp
public class SelectDeckUnitVM : ViewModel<SelectDeckUnitModel>,
    IInjectMenuDependencies, IUINodeHandler
```

### 2.1 Enums

```csharp
internal enum EquipState { Equip = 0, Swap = 1 }

internal enum EquipErrorState
{
    None = 0,
    RemoveInMatchmaking = 1,
    HasSentPendingCustomGameInvite = 2,
    RemoveInCustomGameLobby = 3,
    RemoveInParty = 4,
}
```

### 2.2 Champs

| Offset | Champ | Rôle |
|---:|---|---|
| `0x58` | `_selectedUnitItem` | carte sélectionnée |
| `0x60` | `_abilityVM` | ability affichée |
| `0x68` | `_slotsLayout` | layout des colonnes |
| `0x70` | `_cost` | `UIFunds` |
| `0x78` | `_onEquipUnit` | événement d'équipement |
| `0x80` | `_onSwapUnit` | événement de swap |
| `0x88` | `_onRemoveUnit` | événement de retrait |
| `0x90` | `_currentEquipState` | `EquipState` |
| `0x94` | `_currentEquipErrorState` | `EquipErrorState` |
| `0x98` | `_confirmButtonInteractable` | bouton confirmer |
| `0x99` | `_removeButtonInteractable` | bouton retirer |
| `0xA0` | `_slotName` | nom du slot |
| `0xA8` | `_slotSprite` | icône du slot |
| `0xB0` | `_selectedUnit` | `EntityConfig` |
| `0xB8` | `_slots` | `List<SelectDeckUnitSlotGridVM>` |
| `0xC0` | `_keepSelectedUnit` | unité à conserver |
| `0xC8` | `_keepModel` | modèle à conserver |
| `0xD0` | `_menuDeps` | dépendances |
| `0xD8` | `_pool` | prefabs |
| `0xE0` | `_staticGameDataProvider` | données |
| `0xE8` | `_clientGlobalConfig` | config |
| `0xF0` | `_accountService` | unlocks |
| `0xF8` | `_frontServerIntegration` | front |
| `0x100` | `_customGameLobbyManager` | lobby |
| `0x108` | `_signalRouter` | signaux |
| `0x110` | `_cosmetics` | cosmétiques |
| `0x118` | `_menuSceneManager` | Hangar |
| `0x120` | `_menuFlowController` | navigation |
| `0x128` | `_audioManager` | audio |
| `0x130` | `_tailoredUXManager` | UX |

### 2.3 Propriétés liées

`ConfirmButtonInteractable`, `RemoveButtonInteractable`, `CurrentEquipState`, `CurrentEquipErrorState`, `SlotName`, `SlotSprite`.

---

## 3. Flux

```text
SelectDeckUnitVM.Initialize()
  ├─ model = Model (SelectDeckUnitModel)
  ├─ PopulateUnitGrid()
  │    ├─ ClearGrid()
  │    ├─ F = GlobalConfig.DeckConfiguration.Deck[deckSlotIndex]
  │    │    128 (WildAnyFoundry)  → AddSlot(Foundry=4, 128) + AddSlot(AdvancedFoundry=8, 128)
  │    │    256 (WildAnyStarforge)→ AddSlot(Starforge=16, 256) + AddSlot(AdvancedStarforge=32, 256)
  │    │    sinon                 → AddSlot(F, parent=0)   // une seule colonne
  │    ├─ LayoutRebuilder.ForceRebuildLayoutImmediate(_slotsLayout)
  │    └─ pour chaque unité valide : carte SelectDeckUnitItemVM
  ├─ OnUnitSelected(premier)
  └─ UpdateSelectedUnit()
```

### 3.1 `AddSlot(DeckSlotFlags slotType, DeckSlotFlags parentSlotType)`

Crée un `SelectDeckUnitSlotGridVM` avec `SelectDeckUnitSlotGridModel(index, deck, slotType, parentSlotType)`.

- `slotType` : type réel de la colonne (le flag du slot, ou Foundry/AdvancedFoundry pour un wildcard Foundry, ou Starforge/AdvancedStarforge pour un wildcard Starforge) ;
- `parentSlotType` : flag du slot d'origine pour les wildcards (`128` ou `256`), sinon `0`.

### 3.2 `PopulateUnitGrid`

- `ClearGrid()` détruit les cartes existantes ;
- **1 ou 2** `AddSlot` selon le flag du slot (voir ci-dessus), pas 3 ;
- `ForceRebuildLayoutImmediate` ;
- pour chaque unité : `SelectDeckUnitItemVM` avec `SelectDeckUnitItemModel(deck, replaceSlotIndex, unit)`.

### 3.3 Sélection

```text
SelectDeckUnitItemVM.OnSelect()
  → UnitSelected(unitType)
  → SelectDeckUnitSlotGridVM.OnUnitSelected
  → SelectDeckUnitVM.OnUnitSelected(unitType)
      ├─ _selectedUnit = StaticGameData.GetEntityConfig(unitType)
      ├─ UpdateSelectedUnit()
      └─ UpdateUnitDetails()
```

`OnUnitSelected` met à jour l'icône, le nom, le coût, l'ability et la validité.

### 3.4 Confirmation

```text
SelectDeckUnitItemVM.OnSelectAndConfirm()
  → UnitSelectionConfirmed(unitType)
  → SelectDeckUnitVM.OnUnitSelectionConfirmed
  → PerformConfirm()
      ├─ si slot vide : EquipUnit(unitType, deckSlotIndex)
      └─ sinon        : SwapUnit(unitType, deckSlotIndex)
```

`EquipUnit` (`0x183CE83F0`) :

```text
Deck.ClearDuplicatesForUnitSlot(slotIndex)
Deck.UpdateUnitSlot(slotIndex, unitType)
Deck.AutoAssignAbilities(staticGameData, accountService)
DeckSelector.SetDeck(Deck)
Trigger(_onEquipUnit, UIEventContextData)
```

`SwapUnit` : équivalent avec l'unité remplacée, plus `_onSwapUnit`.

### 3.5 Retrait

```text
OnRemoveButton()
  → EquipErrorState.None ? RemoveUnit(slotIndex) : bloqué
RemoveUnit(slotIndex)
  → Deck.ClearDuplicatesForUnitSlot(slotIndex)
  → Deck.UpdateUnitSlot(slotIndex, default)
  → Deck.AutoAssignAbilities(...)
  → DeckSelector.SetDeck(Deck)
  → Trigger(_onRemoveUnit)
```

Erreurs de retrait : `RemoveInMatchmaking`, `HasSentPendingCustomGameInvite`, `RemoveInCustomGameLobby`, `RemoveInParty`.

---

## 4. `SelectDeckUnitItemVM`

```csharp
public class SelectDeckUnitItemVM : ViewModel<SelectDeckUnitItemModel>
{
    [SerializeField] private UnitVM _unitViewModel;
    [SerializeField] private UIUnitDetailsToggleField[] _toggles;
    [SerializeField] private InputActionLocalizationVM _inputActionLocalizationVM;

    private bool _isSelectedDeckSlotUnit;
    private LocalizedString _deckEquippedSlotName;
    private bool _hasError;
    private bool _exceedsMaxAbilities;
    private bool _isSelected;
    private bool _isDeckEquipped;

    public Action<IntKey<UnitType>> UnitSelected;
    public Action<IntKey<UnitType>> UnitSelectionConfirmed;

    public void OnSelect();
    public void OnSelectAndConfirm();
}
```

Propriétés : `IsSelected`, `IsDeckEquipped`, `IsSelectedDeckSlotUnit`, `DeckEquippedSlotName`, `HasError`, `ExceedsMaxAbilities`.

Le prefab `SelectDeckUnitItem.prefab` contient : `Icon`, `UnitImage`, `UnitImage_Locked`, `UnrevealedUnitImage`, `EquippedToDeckBorder`, `SelectedBorder`, `Hotkey`, `NewTagUnitSelect`, `LockedHoverImage`, `UnitUnlockText`, `TraitContainer`.

---

## 5. `SelectDeckUnitSlotGridVM`

```csharp
public class SelectDeckUnitSlotGridVM : ViewModel<SelectDeckUnitSlotGridModel>
{
    [SerializeField] private RectTransform _unitsGrid;
    private bool _showSubSlotHeader;
    private Sprite _subSlotSprite;
    private LocalizedString _subSlotName;
    private List<SelectDeckUnitItemVM> _unitCards;
    private List<IntKey<UnitType>> _availableUnitsForSlot;
    // ...
    public IntKey<UnitType> FirstAvailableUnitForSlot { get; }
    public void UpdateSelectedUnit(IntKey<UnitType> unitType);
    public bool TryFindUnitCardLocation(IntKey<UnitType> unitType, out RectTransform transform);
}
```

Chaque colonne liste les unités valides pour son `SlotType` via `Deck.GetValidUnitsForSlot`.

`TryFindUnitCardLocation` sert aux tutoriels/objectifs (highlight).

---

## 6. Filtres

Le prefab `SelectDeckUnitScreen.prefab` contient :

- `BuildingFilterDropDown` (TMP_Dropdown) ;
- `AirGrid`, `Building` ;
- `AttackModifiersList`, `UnitStatsPanel`.

Les filtres restreignent l'affichage mais **pas** la validité : une unité masquée reste équipable si elle est valide.

---

## 7. Recette : écran minimal

```csharp
public sealed class UnitSelectScreen : UiView
{
    [SerializeField] RectTransform _columnsRoot;
    [SerializeField] UnitCard _cardPrefab;
    [SerializeField] TMP_Text _name, _cost;
    [SerializeField] Button _confirm, _remove;

    Deck _deck; int _slot; UnitDefinition _selected;

    public void Open(Deck deck, int slot)
    {
        _deck = deck; _slot = slot;
        BuildColumns();
        Select(FirstValid());
    }

    void BuildColumns()
    {
        var flag = Layout()[_slot]; // GlobalConfig.DeckConfiguration.Deck[_slot]
        var columns = flag switch
        {
            DeckSlotFlags.WildAnyFoundry =>
                new[] { DeckSlotFlags.Foundry, DeckSlotFlags.AdvancedFoundry },
            DeckSlotFlags.WildAnyStarforge =>
                new[] { DeckSlotFlags.Starforge, DeckSlotFlags.AdvancedStarforge },
            _ => new[] { flag }
        };

        foreach (var columnFlag in columns)
        {
            var col = Instantiate(_columnPrefab, _columnsRoot);
            foreach (var unit in DeckUtil.Candidates(_slot, _deck, AllUnits(), Layout(), Unlocked))
            {
                if ((unit._deckSlotFlags & columnFlag) == 0) continue;
                var card = Instantiate(_cardPrefab, col);
                card.Bind(unit, onClick: () => Select(unit));
            }
        }
    }

    void Select(UnitDefinition unit)
    {
        _selected = unit;
        _name.text = unit.name;
        _cost.text = unit.Cost.ToString();
        _confirm.interactable = unit != null;
        _remove.interactable = _deck.Units[_slot]._id != 0;
    }

    public void Confirm()
    {
        if (_deck.Units[_slot]._id == 0) Equip(_selected);
        else Swap(_selected);
        Services.Get<IDeckSelector>().SetDeck(_deck);
    }
}
```

---

## 8. Pièges

| Piège | Réalité |
|---|---|
| croire que les colonnes sont Core/Foundry/Starforge fixes | **1 colonne** pour un slot normal, **2** pour un wildcard (Foundry+AdvancedFoundry ou Starforge+AdvancedStarforge) ; les flags viennent de `DeckConfiguration` |
| oublier `ClearDuplicatesForUnitSlot` | doublons |
| oublier `AutoAssignAbilities` | capacités incohérentes |
| appeler `Deck.UpdateUnitSlot` sans `SetDeck` | pas de sauvegarde |
| confondre `EquipState` et `EquipErrorState` | deux enums différents |
| retirer une unité en matchmaking | `RemoveInMatchmaking` |
| croire que les filtres changent la validité | ils ne changent que l'affichage |
| utiliser `_selectedUnit` (EntityConfig) pour le 3D | le 3D utilise `UnitDefinition.PrefabAsset` |

---

## 9. Voir aussi

- Écran de deck : [06_ui_edit_deck.md](06_ui_edit_deck.md)
- Validation : [05_selection_et_validation.md](05_selection_et_validation.md)
- Modèle : [03_modele_de_donnees.md](03_modele_de_donnees.md)
- 3D : [08_apercu_3d_dans_ui.md](08_apercu_3d_dans_ui.md)