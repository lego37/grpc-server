namespace Uncapped.UI;

public class ProvingGroundsUnitChoiceDialogVM : ViewModel<ProvingGroundsUnitChoiceModel>, IInjectMenuDependencies
{
	[SerializeField]
	private UnitVM _unit1; //Field offset: 0x58
	[SerializeField]
	private UnitVM _unit2; //Field offset: 0x60
	[SerializeField]
	private UIPlayerFunds _cost; //Field offset: 0x68
	[SerializeField]
	private AbilityVM _abilityVM; //Field offset: 0x70
	[SerializeField]
	private UIUnitDetailsToggleField[] _toggles; //Field offset: 0x78
	private bool _unit1Selected; //Field offset: 0x80
	private bool _unit2Selected; //Field offset: 0x81
	private LocalizedString _selectedUnitName; //Field offset: 0x88
	private Sprite _slotSprite; //Field offset: 0x90
	private LocalizedString _slotName; //Field offset: 0x98
	private bool _canContinue; //Field offset: 0xA0
	private SignalRouter _signalRouter; //Field offset: 0xA8
	private Cosmetics _cosmetics; //Field offset: 0xB0
	private IMenuSceneManager _menuSceneManager; //Field offset: 0xB8
	private ClientGlobalConfigDefinition _clientGlobalConfig; //Field offset: 0xC0
	private IStaticGameDataProvider _staticGameDataProvider; //Field offset: 0xC8
	private IntKey<UnitType> _selectedUnit; //Field offset: 0xD0

	public private bool CanContinue
	{
		 get { } //Length: 8
		private set { } //Length: 149
	}

	public private LocalizedString SelectedUnitName
	{
		 get { } //Length: 8
		private set { } //Length: 128
	}

	public private LocalizedString SlotName
	{
		 get { } //Length: 8
		private set { } //Length: 128
	}

	public private Sprite SlotSprite
	{
		 get { } //Length: 8
		private set { } //Length: 148
	}

	public private bool Unit1Selected
	{
		 get { } //Length: 8
		private set { } //Length: 149
	}

	public private bool Unit2Selected
	{
		 get { } //Length: 8
		private set { } //Length: 149
	}

	public ProvingGroundsUnitChoiceDialogVM() { }

	public bool get_CanContinue() { }

	public LocalizedString get_SelectedUnitName() { }

	public LocalizedString get_SlotName() { }

	public Sprite get_SlotSprite() { }

	public bool get_Unit1Selected() { }

	public bool get_Unit2Selected() { }

	public override void Inject(IMenuDependenciesProvider dependencies) { }

	public void OnSelectionConfirm() { }

	public void OnUnit1Clicked() { }

	public void OnUnit2Clicked() { }

	protected virtual void RefreshViewModel() { }

	public virtual void Release() { }

	private void set_CanContinue(bool value) { }

	private void set_SelectedUnitName(LocalizedString value) { }

	private void set_SlotName(LocalizedString value) { }

	private void set_SlotSprite(Sprite value) { }

	private void set_Unit1Selected(bool value) { }

	private void set_Unit2Selected(bool value) { }

	private void UpdateUnitDetails(IntKey<UnitType> unit) { }

}

