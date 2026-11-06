# 03 — UI de sélection cosmétique

**Rôle** : comportement de `SelectCosmeticVM`, `CosmeticsSlotItemVM`,
`SelectCosmeticItemVM` et `CosmeticItemVM`.

Vue d'ensemble : [`../05_ui_selection_cosmetic.md`](../05_ui_selection_cosmetic.md).

---

## 1. `SelectCosmeticVM`

### 1.1 `Initialize` — VA `0x183CA3E70`

```csharp
public void Initialize()
{
    _signalRouter.Subscribe<CosmeticChangedEvent>(OnCosmeticsChanged);
    _signalRouter.Subscribe<SelectCosmeticItemSignal>(OnSelectItem);
    _signalRouter.Subscribe<CosmeticSlotSelectedSignal>(OnCosmeticSlotSelected);
    _signalRouter.Subscribe<ConfirmSelectCosmeticItemSignal>(OnSelectAndConfirm);
    _dragAndDrop.RegisterCallbacks(OnDragAndDrop);
    InitializeBindings(false);
}
```

### 1.2 `RefreshViewModel` — VA `0x183CA4AD0`

```csharp
protected override void RefreshViewModel()
{
    Slot = Model.Slot;
    SlotLabel = StaticTables.GetElement<CosmeticSlot>(Slot).Label;
    Filter = Model.Filter;

    _selectCosmeticItems.Clear();
    var slot = StaticTables.GetElement<CosmeticSlot>(Slot);

    foreach (var item in StaticTables.GetTable<CosmeticItemTable>().Elements)
    {
        var def = item.Definition;
        if (!slot.FilterItem(def)) continue;
        if (!PassesOwnershipFilter(def.EntitlementKey)) continue;
        var m = new SelectCosmeticItemModel(item);
        m.CacheEntitlementData();
        _selectCosmeticItems.Add(m);
    }

    _selectCosmeticItems.Sort(SelectCosmeticItemComparer.GetInstance());
    _selectCosmeticPagerVM.Model = new SelectCosmeticPagerModel(
        _itemContainers[_itemContainersIndex], _selectCosmeticItems);

    if (_cosmetics.TryGetEquippedCosmetic(Slot, out var equipped))
        _equippedCosmeticItemVM.Model = new CosmeticItemModel(equipped);

    UpdateEquippedItem();
    UpdateDraggableItems();
}
```

`_itemContainersIndex` est dérivé de la catégorie :

```csharp
static int ContainerIndex(int slotId) => slotId switch
{
    7 => 1, 6 => 2, 9 or 10 or 11 or 12 => 3, _ => 0
};
```

### 1.3 `OnCosmeticSlotSelected` — VA `0x183CA4910`

```text
si signal.Slot == _slot : return
Model = new SelectCosmeticModel(signal.Slot, Model.Filter)
RefreshViewModel()
```

```csharp
private void OnCosmeticSlotSelected(CosmeticSlotSelectedSignal s)
{
    if (s.Slot.Id == _slot.Id) return;
    Model = new SelectCosmeticModel(s.Slot, Model.Filter);
    RefreshViewModel();
}
```

### 1.4 `OnSelectItem` — VA `0x183CA5EF0`

```csharp
private void OnSelectItem(SelectCosmeticItemSignal s)
{
    _selectedCosmeticItem = s.Item;
    HasSelectedItem = true;
    UpdateSelectedItem();
}
```

`UpdateSelectedItem` (`0x183CA6170`) marque `IsSelected` sur la carte
correspondante et appelle `UpdateCurrentEquipState`.

### 1.5 `OnSelectAndConfirm` — VA `0x183CA5DE0`

```csharp
private void OnSelectAndConfirm(ConfirmSelectCosmeticItemSignal s)
{
    var def = StaticTables.GetElement<CosmeticItem>(s.Item).Definition;
    if (SteamInventory.IsOwned(def.EntitlementKey))
        EquipCosmetic(s.Item, Slot);
}
```

### 1.6 `OnEquipSelectedItem` — VA `0x183CA4840`

```csharp
public void OnEquipSelectedItem()
{
    if (_selectedCosmeticItem.Id == 0) return;
    var def = StaticTables.GetElement<CosmeticItem>(_selectedCosmeticItem).Definition;
    if (!SteamInventory.IsOwned(def.EntitlementKey)) return;
    EquipCosmetic(_selectedCosmeticItem, Slot);
}
```

### 1.7 `EquipCosmetic` — VA `0x183CA65E0`

```csharp
private void EquipCosmetic(IntKey<CosmeticItem> item, IntKey<CosmeticSlot> slot)
{
    if (_cosmetics.TryGetEquippedCosmetic(slot, out var current) && current.Id == item.Id)
        return;

    foreach (var other in StaticTables.GetTable<CosmeticSlotTable>().Elements)
    {
        if (other.Id == slot.Id || other.Label.Id != _slotLabel.Id) continue;
        if (_cosmetics.TryGetEquippedCosmetic(other, out var it) && it.Id == item.Id)
            _cosmetics.EquipCosmeticAsset(other, other.DefaultItem);
    }

    _cosmetics.EquipCosmeticAsset(slot, item);
    _signalRouter.Publish(new UIEventContextData("CosmeticEquipped"));
}
```

### 1.8 `UpdateCurrentEquipState` — VA `0x183CA59A0`

```csharp
private void UpdateCurrentEquipState()
{
    bool equippedHere = _cosmetics.TryGetEquippedCosmetic(Slot, out var equipped)
                        && equipped.Id == _selectedCosmeticItem.Id;

    IsSelectedItemEquipped = equippedHere;
    CurrentEquipState = equippedHere ? EquipState.Swap : EquipState.Equip;
}
```

### 1.9 `OnCosmeticsChanged` — VA `0x183CA69C0`

```csharp
private void OnCosmeticsChanged(CosmeticChangedEvent e)
{
    if (e.Slot.Id != Slot.Id) return;
    _equippedCosmeticItemVM.Model = new CosmeticItemModel(e.NewItem);
    UpdateEquippedItem();
}
```

### 1.10 `OnFilterValueChanged` — VA `0x183CA4A10`

```csharp
public void OnFilterValueChanged(int v)
{
    Model.Filter = (FilterCosmetics)v;
    RefreshViewModel();
}
```

### 1.11 `OnDragAndDrop` — VA `0x183CA64E0`

```csharp
private void OnDragAndDrop(DragPreviewVM preview, DropTargetVM target)
{
    var item = preview.GetComponent<CosmeticItemModel>();
    var slot = target.GetComponent<CosmeticsSlotItemModel>();
    if (item == null || slot == null) return;
    EquipCosmetic(item.Item, slot.Category);
}
```

---

## 2. `CosmeticsSlotItemVM`

### 2.1 `RefreshViewModel` — VA `0x183B69540`

```csharp
protected override void RefreshViewModel()
{
    Category = Model.Category;
    if (_cosmetics.TryGetEquippedCosmetic(Category, out var item))
        _equippedItemVM.Model = new CosmeticItemModel(item);
}
```

### 2.2 `GoToSelectCosmeticScreen` — VA `0x183B69300`

```csharp
public void GoToSelectCosmeticScreen()
    => _menuFlowController.TravelToScreen(SelectCosmeticScreenLink);
```

`SelectCosmeticScreenLink` = `PrefabKey 12` + `SelectCosmeticModel(Category, Filter)`.

---

## 3. `SelectCosmeticItemVM`

### 3.1 `OnSelect` — VA `0x183B69F20`

```csharp
public void OnSelect()
    => _signalRouter.Publish(new SelectCosmeticItemSignal(Model.Item));
```

### 3.2 `OnSelectAndConfirm` — VA `0x183B69EA0`

```csharp
public void OnSelectAndConfirm()
    => _signalRouter.Publish(new ConfirmSelectCosmeticItemSignal(Model.Item));
```

### 3.3 `RefreshViewModel` — VA `0x183B69FA0`

```csharp
private IntKey<CosmeticSlot> _slot; // affecté par le parent au bind

protected override void RefreshViewModel()
{
    _cosmeticItemVM.Model = new CosmeticItemModel(Model.Item);

    var def = StaticTables.GetElement<CosmeticItem>(Model.Item).Definition;
    _entitlementVM.Model = new EntitlementModel(def.EntitlementKey);

    IsEquipped = _cosmetics.TryGetEquippedCosmetic(_slot, out var it)
                 && it.Id == Model.Item.Id;
}
```

### 3.4 `OnCosmeticsChanged` — VA `0x183B6A340`

Met à jour `IsEquipped` quand le slot courant change.

---

## 4. `CosmeticItemVM`

### 4.1 `RefreshViewModel` — VA `0x183B68300`

```csharp
protected override void RefreshViewModel()
{
    var item = StaticTables.GetElement<CosmeticItem>(Model.Item);
    var def = item.Definition;

    CosmeticItemName = def.Name;
    CosmeticItemDesc = def.Description;
    CosmeticType = def.Label;
    DevName = def.GetDevName();
    EntitlementVM.Model = new EntitlementModel(def.EntitlementKey);

    if (def.TryGetSpriteAssetReference(out var sprite)) Sprite = ...;
    if (def.TryGetMaterialAssetReference(out var mat)) Material = ...;
    if (def.TryGetAnimationAssetReference(out var anim)) Animation = ...;
    if (def.TryGetPortraitEmotionMaterialAssetReference(Emotion.Default, out var emo))
        Material = ...;
    Color = def.ArmyColors != null ? def.ArmyColors.UIColor : Color.white;
}
```

### 4.2 `OnPlayItemPreview` — VA `0x183B67C90`

```csharp
public void OnPlayItemPreview()
{
    if (!StaticTables.GetElement<CosmeticItem>(Model.Item).Definition
            .TryGetAnnoucerAssetReference(out var ann)) return;

    ann.AnnouncerDemoAudioReference.LoadAssetAsync().Completed += h =>
    {
        if (h.Status == AsyncOperationStatus.Succeeded)
            _audioManager.Play(h.Result);
    };
}
```

---

## 5. Pièges

| Piège | Réalité |
|---|---|
| `RefreshViewModel` d'un seul conteneur | 4 conteneurs |
| `OnSelectItem` équipe | seulement sélectionne |
| `OnSelectAndConfirm` sans ownership | `SteamInventory.IsOwned` |
| oublier les emotes 9–12 | partage de label |
| `CosmeticItemVM` sans `Metadata` | champs vides |
| `OnPlayItemPreview` sans annonceur | no-op |

## 6. Vérifications

```powershell
cd 'E:\Battle Aces (Beta)\work\serveur\analysis'
python -u il2cpp_disasm.py 0x183CA3E70 0x183CA4AD0 0x183CA65E0 0x183CA5EF0
python -u il2cpp_disasm.py 0x183B69300 0x183B69540 0x183B69F20 0x183B68300
```

Voir aussi : `../05_ui_selection_cosmetic.md`.