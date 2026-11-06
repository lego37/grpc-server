# 07 — Collection et points d'entrée

**Rôle** : comportement des VMs de catégorie et des écrans qui exposent les
cosmétiques.

Vue d'ensemble : [`../09_collection_et_entrees.md`](../09_collection_et_entrees.md).

---

## 1. `CosmeticsSlotItemModel`

```csharp
public class CosmeticsSlotItemModel : IObservableModel
{
    private Cosmetics _cosmetics;                 // +0x10
    private IntKey<CosmeticSlot> _category;        // +0x18
    public IntKey<CosmeticSlot> Category { get; }
    public CosmeticsSlotItemModel(Cosmetics cosmetics, IntKey<CosmeticSlot> category);
}
```

Le modèle ne stocke que la catégorie ; l'état « équipé » est lu dans
`Cosmetics`.

---

## 2. `CosmeticsSlotItemVM.RefreshViewModel` — VA `0x183B69540`

```csharp
protected override void RefreshViewModel()
{
    Category = Model.Category;
    if (_cosmetics.TryGetEquippedCosmetic(Category, out var item))
        _equippedItemVM.Model = new CosmeticItemModel(item);
}
```

`_equippedItemVM` est un `CosmeticItemVM` qui affiche l'icône/nom de l'item
équipé.

---

## 3. `CosmeticsSlotItemVM.GoToSelectCosmeticScreen` — VA `0x183B69300`

```csharp
public void GoToSelectCosmeticScreen()
    => _menuFlowController.TravelToScreen(SelectCosmeticScreenLink);
```

`SelectCosmeticScreenLink` (prefab) :

```yaml
PrefabKey: {_id: 12}
Model:
  type: SelectCosmeticModel
  data:
    Slot: {_id: 6}   # ou 7, 9..12
    Filter: 0
```

---

## 4. Entrées réelles

| Écran | GameObject | Slot |
|---|---|---|
| `MainMenu` | `Avatar` | 6 |
| `PlayerProfileScreen` | `Avatar` | 6 |
| `SelectCosmeticScreen` | `EmoteItemSlot_1..4` | 9,10,11,12 |
| `CosmeticSlotItem.prefab` | `CosmeticSlotItem` | variable |
| `EmoteItemSlot.prefab` | `EmoteItemSlot` | variable |

---

## 5. `CollectionScreen` / `CollectionUnitInfoScreen`

Ces écrans listent les **unités**, pas les cosmétiques :

```csharp
public class UICollectionScreen : ViewModel, IInjectMenuDependencies
{
    [SerializeField] private UnitCollectionSlotAndTab[] _unitCollectionSlotAndTabs;
    private CollectionUnitsBySlot[] _unitCollectionSlots;
    private FilterCollectionUnits _filter;
    private IUIObjectPool _pool;
    private IStaticGameDataProvider _staticGameDataProvider;
    private SignalRouter _signalRouter;
}
```

`CollectionUnitInfoScreen` utilise `UnitPreviewVM` (Hangar → `UnitPreviewRT`)
pour l'aperçu 3D. Les skins d'unité y sont accessibles via le slot correspondant
(`CosmeticSlotUnitKey`).

---

## 6. Cartes de récompense

`CosmeticItemRewardPreview` (ids `81`, `120`, `130`) porte un `CosmeticItemVM`
et affiche l'icône/matériau de l'item.

```text
RewardItemPreview
  └─ CosmeticItemVM.Model = new CosmeticItemModel(item)
```

---

## 7. Recette : ajouter une entrée

```csharp
[SerializeField] private CosmeticsSlotItemVM _slotItem;
[SerializeField] private Button _button;

void Awake()
{
    _slotItem.Model = new CosmeticsSlotItemModel(cosmetics, slot);
    _button.onClick.AddListener(_slotItem.GoToSelectCosmeticScreen);
}
```

---

## 8. Pièges

| Piège | Réalité |
|---|---|
| `CollectionScreen` = cosmétiques | unités |
| pas de lien | `SelectCosmeticScreenLink` |
| mauvais `PrefabKey` | doit être `12` |
| mauvais slot | 6 avatar, 7 bannière, 9–12 emotes |
| oublier `CosmeticsSlotItemModel` | catégorie vide |

## 9. Vérifications

```powershell
cd 'E:\Battle Aces (Beta)\work\serveur\analysis'
python -u il2cpp_disasm.py 0x183B69300 0x183B69540 0x183B68CE0
```

Voir aussi : `../09_collection_et_entrees.md`.