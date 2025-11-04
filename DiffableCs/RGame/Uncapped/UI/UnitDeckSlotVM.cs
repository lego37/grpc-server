namespace Uncapped.UI;

public class UnitDeckSlotVM : ViewModel<UnitDeckSlotModel>, IInjectMenuDependencies
{
	[SerializeField]
	private UIUnitDetailsToggleField[] _toggles; //Field offset: 0x58
	[SerializeField]
	private UnitVM _unitVM; //Field offset: 0x60
	[SerializeField]
	private AbilityVM _abilityVM; //Field offset: 0x68
	[SerializeField]
	private InputActionLocalizationVM _inputActionLocalizationVM; //Field offset: 0x70
	private Sprite _slotSprite; //Field offset: 0x78
	private LocalizedString _slotName; //Field offset: 0x80
	private LocalizedString _buttonName; //Field offset: 0x88
	private bool _hasUnit; //Field offset: 0x90
	private bool _isUnitValidForSlot; //Field offset: 0x91
	private bool _isHoveringActiveAbility; //Field offset: 0x92
	private bool _slotHasNewUnits; //Field offset: 0x93
	private bool _isCounterUnit; //Field offset: 0x94
	private bool _isCounteredByUnit; //Field offset: 0x95
	private bool _showUnitToolTip; //Field offset: 0x96
	private IStaticGameDataProvider _staticGameDataProvider; //Field offset: 0x98
	private ClientGlobalConfigDefinition _clientConfig; //Field offset: 0xA0
	private InputActionPanelMappingTable _inputActionPanelMappingTable; //Field offset: 0xA8
	private SignalRouter _signalRouter; //Field offset: 0xB0
	private AccountService _accountService; //Field offset: 0xB8
	private IUIObjectPool _pool; //Field offset: 0xC0
	private TailoredUXManager _tailoredUX; //Field offset: 0xC8
	private UnitCounterClientConfig _unitCountersConfig; //Field offset: 0xD0

	public private LocalizedString ButtonName
	{
		 get { } //Length: 8
		private set { } //Length: 128
	}

	public private bool HasUnit
	{
		 get { } //Length: 8
		private set { } //Length: 149
	}

	public private bool IsCounteredByUnit
	{
		 get { } //Length: 8
		private set { } //Length: 149
	}

	public private bool IsCounterUnit
	{
		 get { } //Length: 8
		private set { } //Length: 149
	}

	public private bool IsHoveringActiveAbility
	{
		 get { } //Length: 8
		private set { } //Length: 149
	}

	public private bool IsUnitValidForSlot
	{
		 get { } //Length: 8
		private set { } //Length: 149
	}

	public private bool ShowUnitToolTip
	{
		 get { } //Length: 8
		private set { } //Length: 149
	}

	public private bool SlotHasNewUnits
	{
		 get { } //Length: 8
		private set { } //Length: 149
	}

	public private LocalizedString SlotName
	{
		 get { } //Length: 8
		private set { } //Length: 128
	}

	public private Sprite SlotSprite
	{
		 get { } //Length: 5
		private set { } //Length: 145
	}

	public UnitDeckSlotVM() { }

	public LocalizedString get_ButtonName() { }

	public bool get_HasUnit() { }

	public bool get_IsCounteredByUnit() { }

	public bool get_IsCounterUnit() { }

	public bool get_IsHoveringActiveAbility() { }

	public bool get_IsUnitValidForSlot() { }

	public bool get_ShowUnitToolTip() { }

	public bool get_SlotHasNewUnits() { }

	public LocalizedString get_SlotName() { }

	public Sprite get_SlotSprite() { }

	public virtual void Initialize() { }

	private void OnPointerEndHoverUnitDeckSlot(PointerEndHoverUnitDeckSlotSignal _) { }

	public void OnPointerEnterDeckSlot() { }

	public void OnPointerExitDeckSlot() { }

	private void OnPointerStartHoverActiveAbility(PointerStartHoverActiveAbilitySignal signal) { }

	private void OnPointerStopHoverActiveAbility(PointerStopHoverActiveAbilitySignal _) { }

	public void OnSelectSlot() { }

	public void OnUnitDeckSlotClicked() { }

	protected virtual void RefreshViewModel() { }

	public virtual void Release() { }

	private void set_ButtonName(LocalizedString value) { }

	private void set_HasUnit(bool value) { }

	private void set_IsCounteredByUnit(bool value) { }

	private void set_IsCounterUnit(bool value) { }

	private void set_IsHoveringActiveAbility(bool value) { }

	private void set_IsUnitValidForSlot(bool value) { }

	private void set_ShowUnitToolTip(bool value) { }

	private void set_SlotHasNewUnits(bool value) { }

	private void set_SlotName(LocalizedString value) { }

	private void set_SlotSprite(Sprite value) { }

	private override void Uncapped.UI.IInjectMenuDependencies.Inject(IMenuDependenciesProvider deps) { }

	public void UpdateUnitCounterStatus(EntityConfig sourceUnit) { }

}

