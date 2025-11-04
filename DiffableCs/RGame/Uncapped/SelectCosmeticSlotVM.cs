namespace Uncapped;

public class SelectCosmeticSlotVM : ViewModel, IInjectMenuDependencies
{
	private SignalRouter _signalRouter; //Field offset: 0x50
	private SelectCosmeticVM _selectCosmeticVM; //Field offset: 0x58
	[SerializeField]
	private IntKey<CosmeticSlot> _specificSlot; //Field offset: 0x60
	[SerializeField]
	[Tooltip("Optional param, if picked, then if any slot that shared this label is selected, this item will be marked as selected")]
	private IntKey<CosmeticSlotLabel> _selectSlotLabel; //Field offset: 0x64
	[SerializeField]
	[Tooltip("Optional params, if these are added, then if any of these slots are selected, this item will be marked as selected")]
	private IntKey<CosmeticSlot>[] _alternateSlots; //Field offset: 0x68
	private IntKey<CosmeticSlot> _slot; //Field offset: 0x70
	private bool _isSelected; //Field offset: 0x74

	public bool IsSelected
	{
		 get { } //Length: 5
		 set { } //Length: 146
	}

	public IntKey<CosmeticSlot> Slot
	{
		 get { } //Length: 4
		 set { } //Length: 144
	}

	public SelectCosmeticSlotVM() { }

	public virtual void Create() { }

	public bool get_IsSelected() { }

	public IntKey<CosmeticSlot> get_Slot() { }

	public virtual void Initialize() { }

	private void OnCosmeticSlotSelected(CosmeticSlotSelectedSignal signal) { }

	public void OnSelected() { }

	public virtual void Release() { }

	public void set_IsSelected(bool value) { }

	public void set_Slot(IntKey<CosmeticSlot> value) { }

	private override void Uncapped.UI.IInjectMenuDependencies.Inject(IMenuDependenciesProvider dependencies) { }

	private void UpdateIsSelected(IntKey<CosmeticSlot> slot) { }

}

