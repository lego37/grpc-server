namespace Uncapped.UI;

[RequireComponent(typeof(SelectCosmeticPagerVM))]
public class SelectCosmeticVM : ViewModel<SelectCosmeticModel>, IInjectMenuDependencies, ISerializableModelReceiver
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass53_0
	{
		public CosmeticItem selectedCosmeticItem; //Field offset: 0x10
		public SelectCosmeticVM <>4__this; //Field offset: 0x18

		public <>c__DisplayClass53_0() { }

		internal bool <UpdateCurrentEquipState>b__0(SavedCosmetic savedCosmetic) { }

	}

	internal enum EquipState
	{
		Equip = 0,
		Swap = 1,
	}

	private struct SelectedContent
	{
		[CompilerGenerated]
		private readonly IntKey<CosmeticSlot> <Slot>k__BackingField; //Field offset: 0x0
		[CompilerGenerated]
		private readonly IntKey<CosmeticItem> <Item>k__BackingField; //Field offset: 0x4

		public IntKey<CosmeticItem> Item
		{
			[CompilerGenerated]
			[IsReadOnly]
			 get { } //Length: 4
			[CompilerGenerated]
			 set { } //Length: 4
		}

		public IntKey<CosmeticSlot> Slot
		{
			[CompilerGenerated]
			[IsReadOnly]
			 get { } //Length: 3
			[CompilerGenerated]
			 set { } //Length: 3
		}

		public SelectedContent(IntKey<CosmeticSlot> slot, IntKey<CosmeticItem> item) { }

		[CompilerGenerated]
		[IsReadOnly]
		public IntKey<CosmeticItem> get_Item() { }

		[CompilerGenerated]
		[IsReadOnly]
		public IntKey<CosmeticSlot> get_Slot() { }

		[CompilerGenerated]
		public void set_Item(IntKey<CosmeticItem> value) { }

		[CompilerGenerated]
		public void set_Slot(IntKey<CosmeticSlot> value) { }

	}

	[SerializeField]
	private CosmeticItemVM _equippedCosmeticItemVM; //Field offset: 0x58
	[SerializeField]
	private CosmeticItemPreviewVM _selectedCosmeticItemPreviewVM; //Field offset: 0x60
	[SerializeField]
	private DragAndDropVM _dragAndDrop; //Field offset: 0x68
	[SerializeField]
	private UISelectCosmeticVMContainer[] _itemContainers; //Field offset: 0x70
	[SerializeField]
	[Tooltip("Responses to trigger when a cosmetic is equipped.")]
	[UIEventConfig]
	private UIEventConfigList _onEquipCosmetic; //Field offset: 0x78
	private SelectCosmeticPagerVM _selectCosmeticPagerVM; //Field offset: 0x80
	private List<SelectCosmeticItemModel> _selectCosmeticItems; //Field offset: 0x88
	private SelectedContent _previousSelected; //Field offset: 0x90
	private IUIObjectPool _pool; //Field offset: 0x98
	private Cosmetics _cosmetics; //Field offset: 0xA0
	private IMenuFlowController _menuFlowController; //Field offset: 0xA8
	private SignalRouter _signalRouter; //Field offset: 0xB0
	private ClientGlobalConfigDefinition _clientConfig; //Field offset: 0xB8
	private int _itemContainersIndex; //Field offset: 0xC0
	private IntKey<CosmeticSlotLabel> _slotLabel; //Field offset: 0xC4
	private IntKey<CosmeticSlot> _slot; //Field offset: 0xC8
	private bool _hasSelectedItem; //Field offset: 0xCC
	private FilterCosmetics _filter; //Field offset: 0xD0
	private EquipState _currentEquipState; //Field offset: 0xD4
	private bool _isSelectedItemEquipped; //Field offset: 0xD8

	public private EquipState CurrentEquipState
	{
		 get { } //Length: 7
		private set { } //Length: 147
	}

	public private FilterCosmetics Filter
	{
		 get { } //Length: 7
		private set { } //Length: 147
	}

	public private bool HasSelectedItem
	{
		 get { } //Length: 8
		private set { } //Length: 149
	}

	public private bool IsSelectedItemEquipped
	{
		 get { } //Length: 8
		private set { } //Length: 149
	}

	public private int ItemContainersIndex
	{
		 get { } //Length: 7
		private set { } //Length: 147
	}

	public private IntKey<CosmeticSlot> Slot
	{
		 get { } //Length: 7
		private set { } //Length: 147
	}

	public private IntKey<CosmeticSlotLabel> SlotLabel
	{
		 get { } //Length: 7
		private set { } //Length: 147
	}

	public SelectCosmeticVM() { }

	public virtual void Create() { }

	private void EquipCosmetic(IntKey<CosmeticItem> equipCosmetic, IntKey<CosmeticSlot> targetSlot) { }

	public EquipState get_CurrentEquipState() { }

	public FilterCosmetics get_Filter() { }

	public bool get_HasSelectedItem() { }

	public bool get_IsSelectedItemEquipped() { }

	public int get_ItemContainersIndex() { }

	public IntKey<CosmeticSlot> get_Slot() { }

	public IntKey<CosmeticSlotLabel> get_SlotLabel() { }

	public virtual void Initialize() { }

	private void OnCosmeticsChanged(CosmeticChangedEvent cosmeticChangedEvent) { }

	private void OnCosmeticSlotSelected(CosmeticSlotSelectedSignal signal) { }

	private void OnCosmeticSlotSelected(IntKey<CosmeticSlot> slot) { }

	private void OnDragAndDrop(DragPreviewVM dragPreview, DropTargetVM dropTarget) { }

	public void OnEquipSelectedItem() { }

	public void OnFilterValueChanged(int filterValue) { }

	private void OnPageChanged() { }

	private void OnSelectAndConfirm(ConfirmSelectCosmeticItemSignal confirmSelectItem) { }

	private void OnSelectItem(SelectCosmeticItemSignal selectedItem) { }

	private bool PassesOwnershipFilter(IntKey<Entitlement> entitlementKey) { }

	protected virtual void RefreshViewModel() { }

	public virtual void Release() { }

	private void set_CurrentEquipState(EquipState value) { }

	private void set_Filter(FilterCosmetics value) { }

	private void set_HasSelectedItem(bool value) { }

	private void set_IsSelectedItemEquipped(bool value) { }

	private void set_ItemContainersIndex(int value) { }

	private void set_Slot(IntKey<CosmeticSlot> value) { }

	private void set_SlotLabel(IntKey<CosmeticSlotLabel> value) { }

	private override void Uncapped.UI.IInjectMenuDependencies.Inject(IMenuDependenciesProvider dependencies) { }

	private override void Uncapped.UI.ISerializableModelReceiver.UpdateModel(ISerializableModel iModel) { }

	private void UpdateCurrentEquipState() { }

	private void UpdateDraggableItems() { }

	private void UpdateEquippedItem() { }

	private void UpdateSelectedItem() { }

}

