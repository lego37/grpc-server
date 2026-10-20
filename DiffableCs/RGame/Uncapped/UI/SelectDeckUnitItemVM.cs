namespace Uncapped.UI;

public class SelectDeckUnitItemVM : ViewModel<SelectDeckUnitItemModel>, IInjectMenuDependencies
{
	[SerializeField]
	private UnitVM _unitViewModel; //Field offset: 0x58
	[SerializeField]
	private UIUnitDetailsToggleField[] _toggles; //Field offset: 0x60
	[SerializeField]
	private InputActionLocalizationVM _inputActionLocalizationVM; //Field offset: 0x68
	private bool _isSelectedDeckSlotUnit; //Field offset: 0x70
	private LocalizedString _deckEquippedSlotName; //Field offset: 0x78
	private bool _hasError; //Field offset: 0x80
	private bool _exceedsMaxAbilities; //Field offset: 0x81
	private bool _isSelected; //Field offset: 0x82
	private bool _isDeckEquipped; //Field offset: 0x83
	public Action<IntKey`1<UnitType>> UnitSelected; //Field offset: 0x88
	public Action<IntKey`1<UnitType>> UnitSelectionConfirmed; //Field offset: 0x90
	private IStaticGameDataProvider _staticGameDataProvider; //Field offset: 0x98
	private ClientGlobalConfigDefinition _clientGlobalConfig; //Field offset: 0xA0
	private InputActionPanelMappingTable _inputActionPanelMappingTable; //Field offset: 0xA8

	public private LocalizedString DeckEquippedSlotName
	{
		 get { } //Length: 5
		private set { } //Length: 125
	}

	public private bool ExceedsMaxAbilities
	{
		 get { } //Length: 8
		private set { } //Length: 149
	}

	public private bool HasError
	{
		 get { } //Length: 8
		private set { } //Length: 149
	}

	public private bool IsDeckEquipped
	{
		 get { } //Length: 8
		private set { } //Length: 149
	}

	public bool IsSelected
	{
		 get { } //Length: 8
		 set { } //Length: 149
	}

	public private bool IsSelectedDeckSlotUnit
	{
		 get { } //Length: 5
		private set { } //Length: 146
	}

	public UnitVM UnitViewModel
	{
		 get { } //Length: 5
	}

	public SelectDeckUnitItemVM() { }

	public LocalizedString get_DeckEquippedSlotName() { }

	public bool get_ExceedsMaxAbilities() { }

	public bool get_HasError() { }

	public bool get_IsDeckEquipped() { }

	public bool get_IsSelected() { }

	public bool get_IsSelectedDeckSlotUnit() { }

	public UnitVM get_UnitViewModel() { }

	public void OnSelect() { }

	public void OnSelectAndConfirm() { }

	protected virtual void RefreshViewModel() { }

	private void set_DeckEquippedSlotName(LocalizedString value) { }

	private void set_ExceedsMaxAbilities(bool value) { }

	private void set_HasError(bool value) { }

	private void set_IsDeckEquipped(bool value) { }

	public void set_IsSelected(bool value) { }

	private void set_IsSelectedDeckSlotUnit(bool value) { }

	private override void Uncapped.UI.IInjectMenuDependencies.Inject(IMenuDependenciesProvider deps) { }

}

