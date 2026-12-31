# 05 — Écran de sélection cosmétique

**Rôle** : documenter `SelectCosmeticScreen`, ses catégories, ses cartes, ses
filtres et l'équipement. C'est le service qui transforme `CosmeticItemTable` en
grille navigable.

Preuves : `0x183CA3E70`, `0x183CA4AD0`, `0x183CA4910`, `0x183CA65E0`,
`0x183CA4840`, `0x183CA59A0`, `0x183CA5EF0`, `0x183CA5DE0`, `0x183CA6170`,
`0x183CA5690`, `0x183CA64E0`, `0x183CA69C0`, `0x183CA4A10`,
`0x183B69300`, `0x183B69540`, `0x183B69EA0`, `0x183B69F20`, `0x183B69FA0`.

---

## 1. Identité

| Élément | Valeur |
|---|---|
| `UIPrefabTable` | id `12` |
| Type racine | `Uncapped.UI.SelectCosmeticVM` |
| Prefab | `.../Menu/Cosmetics/SelectCosmeticScreen.prefab` |
| Script | `-1984774029` |
| Canvas | `Popup` |
| Modèle | `SelectCosmeticModel(slot, filter)` |
| Cartes | prefabs `30` (générique), `28` (bannière), `86` (avatar), `116` (emote) |

---

## 2. `SelectCosmeticVM`

```csharp
public class SelectCosmeticVM : ViewModel<SelectCosmeticModel>,
    IInjectMenuDependencies, ISerializableModelReceiver
{
    [SerializeField] private CosmeticItemVM _equippedCosmeticItemVM;      // +0x58
    [SerializeField] private CosmeticItemPreviewVM _selectedCosmeticItemPreviewVM; // +0x60
    [SerializeField] private DragAndDropVM _dragAndDrop;                   // +0x68
    [SerializeField] private UISelectCosmeticVMContainer[] _itemContainers; // +0x70
    [SerializeField] private UIEventConfigList _onEquipCosmetic;           // +0x78

    private SelectCosmeticPagerVM _selectCosmeticPagerVM;                  // +0x80
    private List<SelectCosmeticItemModel> _selectCosmeticItems;            // +0x88
    private SelectedContent _previousSelected;                             // +0x90
    private IUIObjectPool _pool;                                           // +0x98
    private Cosmetics _cosmetics;                                          // +0xA0
    private IMenuFlowController _menuFlowController;                       // +0xA8
    private SignalRouter _signalRouter;                                    // +0xB0
    private ClientGlobalConfigDefinition _clientConfig;                    // +0xB8
    private int _itemContainersIndex;                                      // +0xC0
    private IntKey<CosmeticSlotLabel> _slotLabel;                          // +0xC4
    private IntKey<CosmeticSlot> _slot;                                    // +0xC8
    private bool _hasSelectedItem;                                         // +0xCC
    private FilterCosmetics _filter;                                       // +0xD0
    private EquipState _currentEquipState;                                 // +0xD4
    private bool _isSelectedItemEquipped;                                  // +0xD8
}
```

### 2.1 Enums

```csharp
public enum FilterCosmetics { All = 0, Owned = 1, Unowned = 2 }

public enum EquipState { Equip = 0, Swap = 1 }
```

### 2.2 `SelectCosmeticModel`

```csharp
public class SelectCosmeticModel : ISerializableModel
{
    public IntKey<CosmeticSlot> Slot;   // +0x10
    public FilterCosmetics Filter;      // +0x14
    public SelectCosmeticModel(IntKey<CosmeticSlot> slot, FilterCosmetics filter = 0);
}
```

---

## 3. `Initialize` — VA `0x183CA3E70`

```text
_signalRouter.Subscribe<CosmeticChangedEvent>(OnCosmeticsChanged)
_signalRouter.Subscribe<SelectCosmeticItemSignal>(OnSelectItem)
_signalRouter.Subscribe<CosmeticSlotSelectedSignal>(OnCosmeticSlotSelected)
_signalRouter.Subscribe<ConfirmSelectCosmeticItemSignal>(OnSelectAndConfirm)
_dragAndDrop.RegisterCallbacks(OnDragAndDrop)
InitializeBindings(false)
```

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

---

## 4. `RefreshViewModel` — VA `0x183CA4AD0`

**Algorithme prouvé** (voir [02](02_flux_execution.md) §7) :

```text
Slot = Model.Slot
SlotLabel = StaticTables.GetElement<CosmeticSlot>(Slot).Label
Filter = Model.Filter
_selectCosmeticItems.Clear()
pour chaque CosmeticItem :
    si !slot.FilterItem(item.Definition) : continuer
    si !PassesOwnershipFilter(item.Definition.EntitlementKey) : continuer
    model = new SelectCosmeticItemModel(item) ; model.CacheEntitlementData()
    _selectCosmeticItems.Add(model)
_selectCosmeticItems.Sort(SelectCosmeticItemComparer.GetInstance())
container = _itemContainers[_itemContainersIndex]
_selectCosmeticPagerVM.Model =
    new SelectCosmeticPagerModel(container, _selectCosmeticItems)
si TryGetEquippedCosmetic(Slot, out item) :
    _equippedCosmeticItemVM.Model = new CosmeticItemModel(item)
UpdateEquippedItem()
UpdateDraggableItems()
```

```csharp
protected override void RefreshViewModel()
{
    var slot = Model.Slot;
    Slot = slot;
    SlotLabel = StaticTables.GetElement<CosmeticSlot>(slot).Label;
    Filter = Model.Filter;

    _selectCosmeticItems.Clear();

    foreach (var item in StaticTables.GetTable<CosmeticItemTable>().Elements)
    {
        var def = item.Definition;
        if (!StaticTables.GetElement<CosmeticSlot>(slot).FilterItem(def)) continue;
        if (!PassesOwnershipFilter(def.EntitlementKey)) continue;

        var m = new SelectCosmeticItemModel(item);
        m.CacheEntitlementData();
        _selectCosmeticItems.Add(m);
    }

    _selectCosmeticItems.Sort(SelectCosmeticItemComparer.GetInstance());

    _selectCosmeticPagerVM.Model = new SelectCosmeticPagerModel(
        _itemContainers[_itemContainersIndex], _selectCosmeticItems);

    if (_cosmetics.TryGetEquippedCosmetic(slot, out var equipped))
        _equippedCosmeticItemVM.Model = new CosmeticItemModel(equipped);

    UpdateEquippedItem();
    UpdateDraggableItems();
}
```

### 4.1 `PassesOwnershipFilter` — VA `0x183CA5D00`

```csharp
private bool PassesOwnershipFilter(IntKey<Entitlement> key)
    => _filter switch
    {
        FilterCosmetics.All => true,
        FilterCosmetics.Owned => SteamInventory.IsOwned(key),
        FilterCosmetics.Unowned => !SteamInventory.IsOwned(key),
        _ => true
    };
```

---

## 5. Catégories → conteneurs

Le transformeur `Category->ItemContainersIndex` (asset
`Category-_ItemContainersIndex.asset`) mappe la catégorie vers le conteneur :

| Slot | Index | Prefab |
|---|---:|---|
| `7` ProfileBanner | 1 | 28 |
| `6` ProfileAvatar | 2 | 86 |
| `9`–`12` Emote | 3 | 116 |
| autres | 0 | 30 |

```csharp
private static int ContainerIndexFor(IntKey<CosmeticSlot> slot) => slot.Id switch
{
    7 => 1,
    6 => 2,
    9 or 10 or 11 or 12 => 3,
    _ => 0
};
```

---

## 6. `CosmeticsSlotItemVM` (liste des catégories)

```csharp
public class CosmeticsSlotItemVM : ViewModel<CosmeticsSlotItemModel>, IInjectMenuDependencies
{
    [SerializeField] private CosmeticItemVM _equippedItemVM;   // +0x70
    public UILinkWithModel SelectCosmeticScreenLink;           // +0x78
    private IntKey<CosmeticSlot> _category;                    // +0x80
    public IntKey<CosmeticSlot> Category { get; }

    public void GoToSelectCosmeticScreen();   // 0x183B69300
    public void Initialize();
    protected override void RefreshViewModel(); // 0x183B69540
}
```

`RefreshViewModel` :

```text
Category = Model.Category
si _cosmetics.TryGetEquippedCosmetic(Category, out item) :
    _equippedItemVM.Model = new CosmeticItemModel(item)
```

`GoToSelectCosmeticScreen` navigue vers l'écran `12` avec
`SelectCosmeticScreenLink` (modèle `SelectCosmeticModel(Category, filter)`).

---

## 7. Cartes

### 7.1 `SelectCosmeticItemVM`

```csharp
public class SelectCosmeticItemVM : ViewModel<SelectCosmeticItemModel>, IInjectMenuDependencies
{
    [SerializeField] private CosmeticItemVM _cosmeticItemVM;      // +0x58
    [SerializeField] private EntitlementVM _entitlementVM;        // +0x60
    [SerializeField] private UIEventConfigList _onEquipCosmetic;  // +0x68
    private SignalRouter _signalRouter;                           // +0x70
    private Cosmetics _cosmetics;                                 // +0x78
    private bool _isSelected;                                     // +0x80
    private bool _isEquipped;                                     // +0x81
}
```

| Méthode | VA | Effet |
|---|---:|---|
| `OnSelect` | `0x183B69F20` | publie `SelectCosmeticItemSignal(item)` |
| `OnSelectAndConfirm` | `0x183B69EA0` | publie `ConfirmSelectCosmeticItemSignal(item)` |
| `RefreshViewModel` | `0x183B69FA0` | `CosmeticItemVM.Model`, `EntitlementVM.Model`, `IsEquipped`, `IsSelected` |
| `OnCosmeticsChanged` | `0x183B6A340` | met à jour `IsEquipped` |

```csharp
public void OnSelect() => _signalRouter.Publish(
    new SelectCosmeticItemSignal(Model.Item));

public void OnSelectAndConfirm() => _signalRouter.Publish(
    new ConfirmSelectCosmeticItemSignal(Model.Item));
```

### 7.2 `CosmeticItemVM`

```csharp
public class CosmeticItemVM : ViewModel<CosmeticItemModel>, IInjectMenuDependencies
{
    [SerializeField] private GraphicMaterialOverride _materialOverride; // +0x60
    private string _devName;                       // +0x68
    private LocalizedString _cosmeticItemName;     // +0x70
    private LocalizedString _cosmeticItemDesc;     // +0x78
    private Color _color;                          // +0x80
    private Sprite _sprite;                        // +0x90
    private Material _material;                    // +0x98
    private AnimationClip _animation;              // +0xA0
    private IntKey<CosmeticSlotLabel> _cosmeticType; // +0xA8
    private ClientGlobalConfigDefinition _clientConfig; // +0xB0
    private IAudioManager _audioManager;           // +0xB8
    private Cosmetics _cosmetics;                  // +0xC0
}
```

`RefreshViewModel` (`0x183B68300`) remplit :
- `CosmeticItemName` / `CosmeticItemDesc` depuis `Definition.Name/Description` ;
- `CosmeticType` depuis `Definition.Label` ;
- `EntitlementVM.Model` depuis `Definition.EntitlementKey` ;
- `Sprite` / `Material` / `Animation` / `Color` selon les métadonnées
  (`TryGetSpriteAssetReference`, `TryGetMaterialAssetReference`,
  `TryGetAnimationAssetReference`, `TryGetEmoteAssetReference`,
  `TryGetPortraitEmotionMaterialAssetReference`, `ArmyColors`).

`OnPlayItemPreview` (`0x183B67C90`) charge un `AudioContainer` (demo annonceur)
et le joue.

---

## 8. Équipement

### 8.1 `OnEquipSelectedItem` — VA `0x183CA4840`

```csharp
if (SteamInventory.IsOwned(_selectedCosmeticItem.Definition.EntitlementKey))
    EquipCosmetic(_selectedCosmeticItem, Slot);
```

### 8.2 `EquipCosmetic` — VA `0x183CA65E0`

```text
si TryGetEquippedCosmetic(slot, out current) et current == item : return
// slots partageant le même label (emotes 9..12)
si un autre slot du même label équipe item : EquipCosmeticAsset(autreSlot, default)
EquipCosmeticAsset(slot, item)
Trigger(_onEquipCosmetic)
```

```csharp
private void EquipCosmetic(IntKey<CosmeticItem> item, IntKey<CosmeticSlot> slot)
{
    if (_cosmetics.TryGetEquippedCosmetic(slot, out var current) && current.Id == item.Id)
        return;

    foreach (var other in StaticTables.GetTable<CosmeticSlotTable>().Elements)
    {
        if (other.Id == slot.Id) continue;
        if (other.Label.Id != _slotLabel.Id) continue;
        if (_cosmetics.TryGetEquippedCosmetic(other, out var it) && it.Id == item.Id)
            _cosmetics.EquipCosmeticAsset(other, other.DefaultItem);
    }

    _cosmetics.EquipCosmeticAsset(slot, item);
    _signalRouter.Publish(new UIEventContextData("CosmeticEquipped"));
}
```

### 8.3 `UpdateCurrentEquipState` — VA `0x183CA59A0`

Positionne `CurrentEquipState` (`Equip`/`Swap`) et `IsSelectedItemEquipped` en
comparant l'item sélectionné à l'item équipé du slot.

### 8.4 `OnDragAndDrop` — VA `0x183CA64E0`

Dépose une `CosmeticItemModel` sur une `CosmeticsSlotItemModel` (catégorie) →
`EquipCosmetic(item, categorySlot)`.

---

## 9. `SelectCosmeticPagerVM`

```csharp
public class SelectCosmeticPagerVM
    : PagerVM<SelectCosmeticPagerModel, SelectCosmeticItemVM, SelectCosmeticItemModel>
```

`SelectCosmeticPagerModel(UIElementContainer<SelectCosmeticItemVM> container,
List<SelectCosmeticItemModel> items)` : prend les cartes dans le conteneur et
les distribue par page.

`OnPageChanged` (`0x183CA6140`) met à jour le pager.

---

## 10. Recette : écran minimal

```csharp
public sealed class CosmeticScreen : MonoBehaviour
{
    [SerializeField] RectTransform _grid;
    [SerializeField] CosmeticCard _cardPrefab;
    [SerializeField] TMP_Dropdown _filter;
    [SerializeField] Button _equip;

    Cosmetics _cosmetics;
    IntKey<CosmeticSlot> _slot;
    IntKey<CosmeticItem> _selected;

    public void Open(IntKey<CosmeticSlot> slot)
    {
        _slot = slot;
        Rebuild();
    }

    void Rebuild()
    {
        foreach (Transform t in _grid) Destroy(t.gameObject);
        var slot = StaticTables.GetElement<CosmeticSlot>(_slot);

        foreach (var item in StaticTables.GetTable<CosmeticItemTable>().Elements)
            if (slot.FilterItem(item.Definition))
                Instantiate(_cardPrefab, _grid).Bind(item, Select);

        _equip.interactable = _selected.Id != 0 &&
            SteamInventory.IsOwned(StaticTables.GetElement<CosmeticItem>(_selected)
                .Definition.EntitlementKey);
    }

    void Select(CosmeticItem item) => _selected = item.Key;

    public void Equip() => _cosmetics.EquipCosmeticAsset(_slot, _selected);
}
```

---

## 11. Pièges

| Piège | Réalité |
|---|---|
| filtrer par id de slot | filtrer par `slot.FilterItem(def)` |
| oublier le filtre de propriété | `Owned`/`Unowned` |
| oublier le tri | `SelectCosmeticItemComparer` |
| utiliser un seul conteneur | 4 prefabs selon la catégorie |
| oublier `UpdateEquippedItem` | aucune carte marquée équipée |
| équiper un item non possédé | `SteamInventory.IsOwned` |
| ne pas gérer les emotes 9–12 | doublons sur le même label |
| confondre `SelectCosmeticItemSignal` et `Confirm…` | sélection vs équipement |

## 12. Vérifications

```powershell
cd 'E:\Battle Aces (Beta)\work\serveur\analysis'
python -u il2cpp_disasm.py 0x183CA3E70 0x183CA4AD0 0x183CA65E0 0x183CA5D00
python -u il2cpp_disasm.py 0x183B69300 0x183B69540 0x183B69FA0
```

Voir aussi : [03](03_modele_de_donnees.md), [06](06_apercu_et_rendu.md),
`fonctions/03_ui_select_cosmetic.md`.