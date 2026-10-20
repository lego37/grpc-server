namespace Uncapped.UI;

public class SelectDeckUnitSlotGridVM : ViewModel<SelectDeckUnitSlotGridModel>, IInjectMenuDependencies
{
	[SerializeField]
	private RectTransform _unitsGrid; //Field offset: 0x58
	private bool _showSubSlotHeader; //Field offset: 0x60
	private Sprite _subSlotSprite; //Field offset: 0x68
	private LocalizedString _subSlotName; //Field offset: 0x70
	public Action<IntKey`1<UnitType>> UnitSelected; //Field offset: 0x78
	public Action<IntKey`1<UnitType>> UnitSelectionConfirmed; //Field offset: 0x80
	private List<SelectDeckUnitItemVM> _unitCards; //Field offset: 0x88
	private List<IntKey`1<UnitType>> _availableUnitsForSlot; //Field offset: 0x90
	private IUIObjectPool _pool; //Field offset: 0x98
	private IStaticGameDataProvider _staticGameDataProvider; //Field offset: 0xA0
	private ClientGlobalConfigDefinition _clientGlobalConfig; //Field offset: 0xA8
	private IUIObjectPool _uiObjectPool; //Field offset: 0xB0
	private ProvingGroundsRuntime _provingGrounds; //Field offset: 0xB8
	private AccountService _accountService; //Field offset: 0xC0

	public IntKey<UnitType> FirstAvailableUnitForSlot
	{
		 get { } //Length: 66
	}

	public private bool ShowSubSlotHeader
	{
		 get { } //Length: 5
		private set { } //Length: 146
	}

	public private LocalizedString SubSlotName
	{
		 get { } //Length: 5
		private set { } //Length: 125
	}

	public private Sprite SubSlotSprite
	{
		 get { } //Length: 5
		private set { } //Length: 145
	}

	public SelectDeckUnitSlotGridVM() { }

	private void ClearGrid() { }

	public void Close() { }

	public IntKey<UnitType> get_FirstAvailableUnitForSlot() { }

	public bool get_ShowSubSlotHeader() { }

	public LocalizedString get_SubSlotName() { }

	public Sprite get_SubSlotSprite() { }

	private void OnUnitSelected(IntKey<UnitType> unitType) { }

	private void OnUnitSelectionConfirmed(IntKey<UnitType> unitType) { }

	protected virtual void RefreshViewModel() { }

	private void set_ShowSubSlotHeader(bool value) { }

	private void set_SubSlotName(LocalizedString value) { }

	private void set_SubSlotSprite(Sprite value) { }

	public bool TryFindUnitCardLocation(IntKey<UnitType> unitType, out RectTransform transform) { }

	private override void Uncapped.UI.IInjectMenuDependencies.Inject(IMenuDependenciesProvider dependencies) { }

	public void UpdateSelectedUnit(IntKey<UnitType> unitType) { }

	private void UpdateUnitsGrid() { }

}

