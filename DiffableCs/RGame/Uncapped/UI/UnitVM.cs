namespace Uncapped.UI;

public class UnitVM : ViewModel<UnitModel>, IInjectMenuDependencies
{
	[SerializeField]
	private UIUnitDetailsToggleField[] _toggles; //Field offset: 0x58
	[SerializeField]
	[Tooltip("Optional VM when entitlement data is necessary")]
	private EntitlementVM _entitlementVM; //Field offset: 0x60
	[SerializeField]
	[Tooltip("Optional VM when displaying unit trait data is necessary")]
	private UnitTraitsVM _unitTraitsVM; //Field offset: 0x68
	[SerializeField]
	[Tooltip("Optional VM when displaying unit counters/countered-by data is necessary")]
	private UnitCountersVM _unitCountersVM; //Field offset: 0x70
	[SerializeField]
	[Tooltip("Optional VM when displaying unit stats is necessary")]
	private UnitStatsVM _unitStatsVM; //Field offset: 0x78
	private IntKey<UnitType> _unitType; //Field offset: 0x80
	private Sprite _unitSprite; //Field offset: 0x88
	private Sprite _unitPreviewSprite; //Field offset: 0x90
	private LocalizedString _unitName; //Field offset: 0x98
	private LocalizedString _unitDescription; //Field offset: 0xA0
	private LocalizedString _unitLore; //Field offset: 0xA8
	private IntKey<FactionType> _unitFaction; //Field offset: 0xB0
	private bool _isRevealed; //Field offset: 0xB4
	private bool _isNew; //Field offset: 0xB5
	private bool _isInRotation; //Field offset: 0xB6
	private bool _isLocked; //Field offset: 0xB7
	private bool _isValid; //Field offset: 0xB8
	private DeckSlotFlags _deckSlot; //Field offset: 0xBC
	private LocalizedString _slotName; //Field offset: 0xC0
	private IStaticGameDataProvider _staticGameDataProvider; //Field offset: 0xC8
	private AccountService _accountService; //Field offset: 0xD0
	private IUIObjectPool _uiPool; //Field offset: 0xD8
	private IMenuFlowController _menuFlowController; //Field offset: 0xE0
	private TailoredUXManager _tailoredUX; //Field offset: 0xE8
	private SignalRouter _signalRouter; //Field offset: 0xF0
	private ClientGlobalConfigDefinition _clientGlobalConfig; //Field offset: 0xF8

	public private DeckSlotFlags DeckSlot
	{
		 get { } //Length: 7
		private set { } //Length: 147
	}

	public private bool IsInRotation
	{
		 get { } //Length: 8
		private set { } //Length: 149
	}

	public private bool IsLocked
	{
		 get { } //Length: 8
		private set { } //Length: 149
	}

	public private bool IsNew
	{
		 get { } //Length: 8
		private set { } //Length: 149
	}

	public private bool IsRevealed
	{
		 get { } //Length: 8
		private set { } //Length: 149
	}

	public private bool IsValid
	{
		 get { } //Length: 8
		private set { } //Length: 149
	}

	public private LocalizedString SlotName
	{
		 get { } //Length: 8
		private set { } //Length: 128
	}

	public private LocalizedString UnitDescription
	{
		 get { } //Length: 8
		private set { } //Length: 128
	}

	public private IntKey<FactionType> UnitFaction
	{
		 get { } //Length: 7
		private set { } //Length: 147
	}

	public private LocalizedString UnitLore
	{
		 get { } //Length: 8
		private set { } //Length: 128
	}

	public private LocalizedString UnitName
	{
		 get { } //Length: 8
		private set { } //Length: 128
	}

	public private Sprite UnitPreviewSprite
	{
		 get { } //Length: 8
		private set { } //Length: 148
	}

	public private Sprite UnitSprite
	{
		 get { } //Length: 8
		private set { } //Length: 148
	}

	public private IntKey<UnitType> UnitType
	{
		 get { } //Length: 7
		private set { } //Length: 147
	}

	public UnitVM() { }

	[CompilerGenerated]
	private bool <ResetIsNewDesignation>g__CanShowIsNew|75_0() { }

	public DeckSlotFlags get_DeckSlot() { }

	public bool get_IsInRotation() { }

	public bool get_IsLocked() { }

	public bool get_IsNew() { }

	public bool get_IsRevealed() { }

	public bool get_IsValid() { }

	public LocalizedString get_SlotName() { }

	public LocalizedString get_UnitDescription() { }

	public IntKey<FactionType> get_UnitFaction() { }

	public LocalizedString get_UnitLore() { }

	public LocalizedString get_UnitName() { }

	public Sprite get_UnitPreviewSprite() { }

	public Sprite get_UnitSprite() { }

	public IntKey<UnitType> get_UnitType() { }

	public virtual void Initialize() { }

	private void OnSteamInventoryUpdated(SteamInventoryUpdatedSignal signal) { }

	private void OnUXTailoringRequestReceived(UXTailoringStatusChangedSignal signal) { }

	protected virtual void RefreshViewModel() { }

	public virtual void Release() { }

	private void ResetIsNewDesignation() { }

	private void set_DeckSlot(DeckSlotFlags value) { }

	private void set_IsInRotation(bool value) { }

	private void set_IsLocked(bool value) { }

	private void set_IsNew(bool value) { }

	private void set_IsRevealed(bool value) { }

	private void set_IsValid(bool value) { }

	private void set_SlotName(LocalizedString value) { }

	private void set_UnitDescription(LocalizedString value) { }

	private void set_UnitFaction(IntKey<FactionType> value) { }

	private void set_UnitLore(LocalizedString value) { }

	private void set_UnitName(LocalizedString value) { }

	private void set_UnitPreviewSprite(Sprite value) { }

	private void set_UnitSprite(Sprite value) { }

	private void set_UnitType(IntKey<UnitType> value) { }

	private override void Uncapped.UI.IInjectMenuDependencies.Inject(IMenuDependenciesProvider deps) { }

	private void UpdateSubscription() { }

}

