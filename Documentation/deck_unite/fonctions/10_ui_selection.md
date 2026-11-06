# 10 — Écran de sélection d'unité

**Rôle de la fiche** : décrire `SelectDeckUnitVM`, `SelectDeckUnitItemVM` et
`SelectDeckUnitSlotGridVM` : grille par catégorie, sélection, équipement/swap/
retrait, erreurs de matchmaking.

Preuves : `0x183CE7640`, `0x183CE7EF0`, `0x183CE7F00`, `0x183CE7FA0`,
`0x183CE80B0`, `0x183CE83F0`, `0x183CE86C0`, `0x183CE8E80`, `0x183CE9230`,
`0x183CE9DF0`, `0x183CEA070`, `0x183CE44C0`, `0x183CE4530`, `0x183CE45A0`,
`0x183CE5290`, `0x183CE5E80`, `0x183CE6430`, `0x183CE66B0`, `0x183CE66D0`,
`0x183CE66F0`, `0x183CE68A0`, `0x183CE9830`, `0x183CE9390`.

---

## 1. `SelectDeckUnitVM`

```csharp
public class SelectDeckUnitVM : ViewModel<SelectDeckUnitModel>,
    IInjectMenuDependencies, IUINodeHandler
```

### 1.1 Modèle

```csharp
public sealed class SelectDeckUnitModel
{
    public int DeckSlotIndex { get; }
    public Deck Deck { get; }
}
```

Créé par `EditDeckVM.OnSelectUnitDeckSlot` (voir [09](09_ui_deck.md) §1.8).

### 1.2 Enums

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

### 1.3 `Initialize()` — VA `0x183CE7640`

**Algorithme prouvé** :

```text
_signalRouter.Subscribe<MatchmakingStatusSignal>(...)
_signalRouter.Subscribe<SteamInventoryUpdatedSignal>(...)
VariableRegister.Instance.BuildRelease.OnChanged += OnBuildReleaseChanged
SteamInventory.Updated += ...
InitializeBindings(false)
UpdateSelectedUnit()
```

```csharp
public void Initialize()
{
    _signalRouter.Subscribe<MatchmakingStatusSignal>(OnMatchmakingStatus);
    _signalRouter.Subscribe<SteamInventoryUpdatedSignal>(OnSteamInventoryUpdated);
    VariableRegister.Instance.BuildRelease.OnChanged += OnBuildReleaseChanged;

    InitializeBindings(false);
    UpdateSelectedUnit();
}
```

> Le réabonnement sur `BuildRelease` est important : une unité peut devenir
> invalide (rotation de saison) et la grille doit se reconstruire.

### 1.4 `PopulateUnitGrid()` — VA `0x183CE8E80`

**Algorithme prouvé** (arguments réels des `AddSlot`) :

```text
ClearGrid()

F = GlobalConfig.DeckConfiguration.Deck[Model.DeckSlotIndex]

si F == DeckSlotWildAnyFoundry (128) :
    AddSlot(DeckSlotFoundry (4),        parent: 128)
    AddSlot(DeckSlotAdvancedFoundry (8), parent: 128)
sinon si F == DeckSlotWildAnyStarforge (256) :
    AddSlot(DeckSlotStarforge (16),        parent: 256)
    AddSlot(DeckSlotAdvancedStarforge (32), parent: 256)
sinon :
    AddSlot(F, parent: 0)                  // une seule colonne

LayoutRebuilder.ForceRebuildLayoutImmediate(_slotsLayout)
OnUnitSelected(_slots[0].FirstAvailableUnitForSlot)
```

> **Correction importante** : la grille n'a **pas** trois colonnes
> `Core`/`Foundry`/`Starforge`. Elle a **une** colonne pour un slot normal, et
> **deux** colonnes pour un wildcard (`128` → Foundry + AdvancedFoundry ;
> `256` → Starforge + AdvancedStarforge). Les arguments `edx`/`r8d` sont lus
> aux VA `0x183CE8FF7`, `0x183CE9010` et `0x183CE9027`.

```csharp
public void PopulateUnitGrid()
{
    ClearGrid();

    var flag = _staticData.StaticGameData.Global.DeckConfiguration
        .Deck[Model.DeckSlotIndex];
    switch (flag)
    {
        case DeckSlotFlags.DeckSlotWildAnyFoundry:
            AddSlot(DeckSlotFlags.DeckSlotFoundry, flag);
            AddSlot(DeckSlotFlags.DeckSlotAdvancedFoundry, flag);
            break;
        case DeckSlotFlags.DeckSlotWildAnyStarforge:
            AddSlot(DeckSlotFlags.DeckSlotStarforge, flag);
            AddSlot(DeckSlotFlags.DeckSlotAdvancedStarforge, flag);
            break;
        default:
            AddSlot(flag, DeckSlotFlags.DeckSlotNone);
            break;
    }

    LayoutRebuilder.ForceRebuildLayoutImmediate(_slotsLayout);
    OnUnitSelected(_slots[0].FirstAvailableUnitForSlot);
}
```

`AddSlot(DeckSlotFlags slotType, DeckSlotFlags parentSlotType)` crée un
`SelectDeckUnitSlotGridVM` avec
`SelectDeckUnitSlotGridModel(replacingIndex, deck, slotType, parentSlotType)`.

### 1.5 `UpdateUnitsGrid()` — VA `0x183CE9230`

Même chose que `PopulateUnitGrid` sans `OnUnitSelected` : reconstruit la ou les
colonnes et force le layout.

### 1.6 `OnUnitSelected(IntKey<UnitType>)` — VA `0x183CE9DF0`

```text
SelectedUnit = staticData.GetEntityConfig(unit)
UpdateSelectedUnit()
```

### 1.7 `UpdateSelectedUnit()` — VA `0x183CEA070`

**Algorithme prouvé** :

```text
unitType = _selectedUnit.UnitType
itemModel = new SelectDeckUnitItemModel(Deck, DeckSlotIndex, unitType)
pour chaque colonne : grid.UpdateSelectedUnit(unitType)
SteamRemoteStorageSync.RemoveNewUnitDesignation(unitType)
UXTailoring.Post(UXTailoringType...)
si HasSentPendingCustomGameInvite :
    CurrentEquipErrorState = HasSentPendingCustomGameInvite
    ConfirmButtonInteractable = false ; RemoveButtonInteractable = false
sinon :
    CurrentEquipState = (slot vide) ? Equip : Swap
    ConfirmButtonInteractable = validité
    RemoveButtonInteractable = slot non vide
UpdateUnitDetails()
```

```csharp
private void UpdateSelectedUnit()
{
    var unit = _selectedUnit.UnitType;
    var itemModel = new SelectDeckUnitItemModel(Model.Deck, Model.DeckSlotIndex, unit);

    foreach (var col in _slots) col.UpdateSelectedUnit(unit);
    SteamRemoteStorageSync.RemoveNewUnitDesignation(unit.Id);

    if (_frontServerIntegration.HasSentPendingCustomGameInvite)
    {
        CurrentEquipErrorState = EquipErrorState.HasSentPendingCustomGameInvite;
        ConfirmButtonInteractable = false;
        RemoveButtonInteractable = false;
    }
    else
    {
        bool slotEmpty = Model.Deck.Units[Model.DeckSlotIndex].Id == 0;
        CurrentEquipState = slotEmpty ? EquipState.Equip : EquipState.Swap;
        ConfirmButtonInteractable = true;
        RemoveButtonInteractable = !slotEmpty;
        CurrentEquipErrorState = EquipErrorState.None;
    }

    UpdateUnitDetails();
}
```

### 1.8 `OnConfirmButton()` / `PerformConfirm()` — VA `0x183CE7EF0` / `0x183CE7FA0`

```text
OnConfirmButton() → PerformConfirm()
PerformConfirm() :
    si slot vide : EquipUnit(unit, slotIndex, ...)
    sinon         : SwapUnit(unit, slotIndex)
```

```csharp
public void OnConfirmButton() => PerformConfirm();

private void PerformConfirm()
{
    bool slotEmpty = Model.Deck.Units[Model.DeckSlotIndex].Id == 0;
    if (slotEmpty) EquipUnit(_selectedUnit.UnitType, Model.DeckSlotIndex, false);
    else SwapUnit(_selectedUnit.UnitType, Model.DeckSlotIndex);
}
```

### 1.9 `EquipUnit(IntKey<UnitType>, int, bool)` — VA `0x183CE83F0`

**Algorithme prouvé** :

```text
Deck.ClearDuplicatesForUnitSlot(slotIndex)
Deck.UpdateUnitSlot(slotIndex, unit)
Deck.AutoAssignAbilities(staticData, account)     // 0x183CD28B0
DeckSelector.SetDeck(Deck)                        // -> sauvegarde
Trigger(_onEquipUnit, UIEventContextData)         // 0x183C7F720
```

```csharp
private void EquipUnit(IntKey<UnitType> unit, int slotIndex, bool isSwap)
{
    Model.Deck.ClearDuplicatesForUnitSlot(slotIndex);
    Model.Deck.UpdateUnitSlot(slotIndex, unit);
    Model.Deck.AutoAssignAbilities(_staticData.StaticGameData, _accountService);
    _deckSelector.SetDeck(Model.Deck);
    _signalRouter.Publish(new UIEventContextData(isSwap ? "Swap" : "Equip"));
}
```

### 1.10 `SwapUnit(IntKey<UnitType>, int)` — VA `0x183CE80B0`

**Algorithme prouvé** :

```text
si l'unité est déjà dans le deck :
    TryGetUnitIndex(unit, out existingIndex)        // 0x183DAA920
    ClearDuplicatesForUnitSlot(existingIndex)
EquipUnit(unit, slotIndex, isSwap: true)
Trigger(_onSwapUnit, ...)
```

```csharp
private void SwapUnit(IntKey<UnitType> unit, int slotIndex)
{
    if (DeckUtil.TryGetUnitIndex(Model.Deck, unit, out int existing))
        Model.Deck.ClearDuplicatesForUnitSlot(existing);

    EquipUnit(unit, slotIndex, isSwap: true);
}
```

### 1.11 `OnRemoveButton()` / `RemoveUnit(int)` — VA `0x183CE7F00` / `0x183CE86C0`

```text
OnRemoveButton() → RemoveUnit(Model.DeckSlotIndex)
RemoveUnit(slotIndex) :
    ClearDuplicatesForUnitSlot(slotIndex)
    UpdateUnitSlot(slotIndex, default)
    AutoAssignAbilities(data, account)
    DeckSelector.SetDeck(Deck)
    Trigger(_onRemoveUnit, ...)
```

```csharp
private void RemoveUnit(int slotIndex)
{
    Model.Deck.ClearDuplicatesForUnitSlot(slotIndex);
    Model.Deck.ResetUnitSlot(slotIndex);
    Model.Deck.AutoAssignAbilities(_staticData.StaticGameData, _accountService);
    _deckSelector.SetDeck(Model.Deck);
    _signalRouter.Publish(new UIEventContextData("Remove"));
}
```

### 1.12 Codes d'erreur de retrait

| État | Condition |
|---|---|
| `RemoveInMatchmaking` | file de matchmaking active |
| `HasSentPendingCustomGameInvite` | invitation custom game envoyée |
| `RemoveInCustomGameLobby` | lobby custom game |
| `RemoveInParty` | groupe |

`UpdateSelectedUnit` interroge `FrontServerIntegration` et positionne
`CurrentEquipErrorState` ; `ConfirmButtonInteractable`/`RemoveButtonInteractable`
sont désactivés en conséquence.

---

## 2. `SelectDeckUnitItemVM`

```csharp
public class SelectDeckUnitItemVM : ViewModel<SelectDeckUnitItemModel>,
    IInjectMenuDependencies
{
    [SerializeField] private UnitVM _unitViewModel;                    // +0x58
    [SerializeField] private UIUnitDetailsToggleField[] _toggles;      // +0x60
    [SerializeField] private InputActionLocalizationVM _inputActionLocalizationVM; // +0x68
    private bool _isSelectedDeckSlotUnit;      // +0x70
    private LocalizedString _deckEquippedSlotName; // +0x78
    private bool _hasError;                    // +0x80
    private bool _exceedsMaxAbilities;         // +0x81
    private bool _isSelected;                  // +0x82
    private bool _isDeckEquipped;              // +0x83
    public Action<IntKey<UnitType>> UnitSelected;            // +0x88
    public Action<IntKey<UnitType>> UnitSelectionConfirmed;  // +0x90
}
```

### 2.1 `OnSelect()` — VA `0x183CE44C0`

```csharp
public void OnSelect() => UnitSelected?.Invoke(Model.UnitType);
```

### 2.2 `OnSelectAndConfirm()` — VA `0x183CE4530`

```csharp
public void OnSelectAndConfirm() => UnitSelectionConfirmed?.Invoke(Model.UnitType);
```

### 2.3 `RefreshViewModel()` — VA `0x183CE45A0`

**Algorithme prouvé** :

```text
UnitModel = new UnitModel(Model.UnitType)               // 0x183CFAF90
entity    = staticData.GetEntityConfig(unit)            // 0x183E72100
IsDeckEquipped = TryGetUnitIndex(deck, unit, out i)     // 0x183DAA920
hotkey    = PanelSlotToInputActionIntKey(panel, slot)   // 0x183E1DB90
slotVisuals = UnitSlotClientConfig.GetSlotVisuals(parentFlag) // 0x183E23640
DeckEquippedSlotName = slotVisuals.Name
IsSelectedDeckSlotUnit = (deck.Units[replacingIndex] == unit)
ExceedsMaxAbilities = GetNumActiveAbilities(deck, data, entity, replaced) > 4
HasError = ...
UpdateToggle(entity)
```

```csharp
public override void RefreshViewModel()
{
    UnitModel = new UnitModel(Model.UnitType);
    var entity = _staticData.GetEntityConfig(Model.UnitType);

    IsDeckEquipped = DeckUtil.TryGetUnitIndex(Model.Deck, Model.UnitType, out _);
    Hotkey = _inputActionPanelMappingTable.PanelSlotToInputActionIntKey(
        InputActionPanelType, Model.ReplacingDeckSlotIndex);

    var visuals = _clientConfig.UnitSlotClientConfig
        .GetSlotVisuals(Model.ParentSlotType);
    DeckEquippedSlotName = visuals.Name;

    IsSelectedDeckSlotUnit =
        Model.Deck.Units[Model.ReplacingDeckSlotIndex].Id == Model.UnitType.Id;

    var replaced = _staticData.GetEntityConfig(
        Model.Deck.Units[Model.ReplacingDeckSlotIndex]);
    ExceedsMaxAbilities =
        DeckUtil.GetNumActiveAbilities(Model.Deck, _staticData.StaticGameData,
                                       entity, replaced) > 4;

    HasError = ExceedsMaxAbilities;
    foreach (var t in _toggles) t.UpdateToggle(entity);
}
```

---

## 3. `SelectDeckUnitSlotGridVM`

```csharp
public class SelectDeckUnitSlotGridVM : ViewModel<SelectDeckUnitSlotGridModel>
{
    [SerializeField] private RectTransform _unitsGrid;
    private bool _showSubSlotHeader;
    private Sprite _subSlotSprite;
    private LocalizedString _subSlotName;
    private List<SelectDeckUnitItemVM> _unitCards;
    private List<IntKey<UnitType>> _availableUnitsForSlot;
}
```

### 3.1 `UpdateUnitsGrid()` — VA `0x183CE5290`

**Algorithme prouvé** :

```text
ClearGrid()
pour chaque EntityConfig de la table :
    si !staticData.IsValidInBuildReleaseForSlot(slotFlag) : continuer
    si !(entity.DeckSlotFlags & Model.SlotType) : continuer
    carte = pool.Take(SelectDeckUnitItemVM)
    carte.Model = new SelectDeckUnitItemModel(Deck, ReplacingDeckSlotIndex, unit)
    carte.UnitSelected += OnUnitSelected
    carte.UnitSelectionConfirmed += OnUnitSelectionConfirmed
    _unitCards.Add(carte) ; _availableUnitsForSlot.Add(unit)
LayoutRebuilder.ForceRebuildLayoutImmediate(_unitsGrid)
```

```csharp
public void UpdateUnitsGrid()
{
    ClearGrid();

    foreach (var entity in _staticData.UnitTable.Elements)
    {
        if (!_staticData.IsValidInBuildReleaseForSlot(Model.SlotType)) continue;
        if ((entity.DeckSlotFlags & Model.SlotType) == 0) continue;

        var card = _pool.Take<SelectDeckUnitItemVM>(UiId.SelectDeckUnitItem);
        card.Model = new SelectDeckUnitItemModel(
            Model.Deck, Model.ReplacingDeckSlotIndex, entity.UnitType);
        card.UnitSelected += OnUnitSelected;
        card.UnitSelectionConfirmed += OnUnitSelectionConfirmed;

        _unitCards.Add(card);
        _availableUnitsForSlot.Add(entity.UnitType);
    }

    LayoutRebuilder.ForceRebuildLayoutImmediate(_unitsGrid);
}
```

### 3.2 `ClearGrid()` — VA `0x183CE5E80`

Désabonne les cartes, les rend au pool, vide `_unitCards` et
`_availableUnitsForSlot`.

```csharp
public void ClearGrid()
{
    foreach (var card in _unitCards)
    {
        card.UnitSelected -= OnUnitSelected;
        card.UnitSelectionConfirmed -= OnUnitSelectionConfirmed;
    }

    foreach (var card in _unitCards) _pool.Release(card);
    _unitCards.Clear();
    _availableUnitsForSlot.Clear();
}
```

### 3.3 `OnUnitSelected` / `OnUnitSelectionConfirmed` — VA `0x183CE66B0` / `0x183CE66D0`

Ces méthodes (taille `0x20`) relaient à la VM parente (`SelectDeckUnitVM`).

```csharp
private void OnUnitSelected(IntKey<UnitType> unit) => _owner.OnUnitSelected(unit);
private void OnUnitSelectionConfirmed(IntKey<UnitType> unit)
    => _owner.OnUnitSelectionConfirmed(unit);
```

### 3.4 `UpdateSelectedUnit(IntKey<UnitType>)` — VA `0x183CE6430`

Passe `IsSelected = true` sur la carte correspondante, `false` sur les autres.

```csharp
public void UpdateSelectedUnit(IntKey<UnitType> unit)
{
    foreach (var card in _unitCards)
        card.IsSelected = card.Model.UnitType.Id == unit.Id;
}
```

### 3.5 `RefreshViewModel()` — VA `0x183CE66F0`

```text
UpdateUnitsGrid()
ShowSubSlotHeader = (SlotType != ParentSlotType)
si ShowSubSlotHeader :
    visuals = GetSlotVisuals(SlotType)
    SubSlotSprite = visuals.Sprite ; SubSlotName = visuals.Name
sinon :
    visuals = GetSlotVisuals(ParentSlotType)
    SubSlotSprite = visuals.Sprite ; SubSlotName = visuals.Name
```

```csharp
public override void RefreshViewModel()
{
    UpdateUnitsGrid();

    ShowSubSlotHeader = Model.SlotType != Model.ParentSlotType;
    var visuals = _clientConfig.UnitSlotClientConfig
        .GetSlotVisuals(ShowSubSlotHeader ? Model.SlotType : Model.ParentSlotType);

    SubSlotSprite = visuals.Sprite;
    SubSlotName = visuals.Name;
}
```

### 3.6 `TryFindUnitCardLocation(IntKey<UnitType>, out RectTransform)` — VA `0x183CE68A0`

Parcourt les cartes et retourne la `RectTransform` de l'unité demandée (utilisé
par les tutoriels / objectifs).

```csharp
public bool TryFindUnitCardLocation(IntKey<UnitType> unit, out RectTransform rect)
{
    foreach (var card in _unitCards)
    {
        if (card.Model.UnitType.Id != unit.Id) continue;
        rect = card.RectTransform;
        return true;
    }
    rect = null;
    return false;
}
```

### 3.7 `FirstAvailableUnitForSlot`

Propriété calculée : premier élément de `_availableUnitsForSlot` (ou `0`).

---

## 4. Flux complet

```text
slot cliqué (EditDeckScreen)
  → SelectUnitDeckSlotSignal
  → EditDeckVM.OnSelectUnitDeckSlot
  → SelectDeckUnitScreen (id 7)
      → SelectDeckUnitVM.Initialize
          → PopulateUnitGrid
              → AddSlot(1 ou 2 colonnes selon le flag du slot)
                  → SelectDeckUnitSlotGridVM.UpdateUnitsGrid
                      → cartes SelectDeckUnitItemVM
          → OnUnitSelected(premier)
              → UpdateSelectedUnit
  → clic carte      → OnSelect            → VM.OnUnitSelected
  → double clic     → OnSelectAndConfirm  → VM.OnUnitSelectionConfirmed → PerformConfirm
      → Equip/Swap → Deck.UpdateUnitSlot → AutoAssignAbilities → SetDeck
  → bouton retirer  → RemoveUnit
```

---

## 5. Pièges

| Piège | Réalité |
|---|---|
| filtres = validité | ils ne changent que l'affichage |
| oublier `ClearDuplicatesForUnitSlot` | doublons |
| oublier `AutoAssignAbilities` | capacités incohérentes |
| `UpdateUnitSlot` sans `SetDeck` | pas de sauvegarde |
| confondre `EquipState` et `EquipErrorState` | deux enums |
| retirer une unité en matchmaking | `RemoveInMatchmaking` |
| `_selectedUnit` (EntityConfig) pour le 3D | le 3D utilise `UnitDefinition.PrefabAsset` |
| oublier `ForceRebuildLayoutImmediate` | grille vide/mal alignée |

## 6. Vérifications

```powershell
cd 'E:\Battle Aces (Beta)\work\serveur\analysis'
python -u il2cpp_disasm.py 0x183CE7FA0 0x183CE83F0 0x183CE80B0 0x183CE86C0
python -u il2cpp_disasm.py 0x183CE8E80 0x183CEA070 0x183CE5290 0x183CE66F0
```

Voir aussi : [09](09_ui_deck.md), [02](02_abilities_et_validation.md),
`../07_ui_selection_unite.md`.