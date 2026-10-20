namespace Uncapped.UI;

public class SelectDeckUnitVM : ViewModel<SelectDeckUnitModel>, IInjectMenuDependencies, IUINodeHandler
{
	internal enum EquipErrorState
	{
		None = 0,
		RemoveInMatchmaking = 1,
		HasSentPendingCustomGameInvite = 2,
		RemoveInCustomGameLobby = 3,
		RemoveInParty = 4,
	}

	internal enum EquipState
	{
		Equip = 0,
		Swap = 1,
	}

	[SerializeField]
	private SelectDeckUnitItemVM _selectedUnitItem; //Field offset: 0x58
	[SerializeField]
	private AbilityVM _abilityVM; //Field offset: 0x60
	[SerializeField]
	private RectTransform _slotsLayout; //Field offset: 0x68
	[SerializeField]
	private UIFunds _cost; //Field offset: 0x70
	[SerializeField]
	[Tooltip("Responses to trigger when a unit is equipped.")]
	[UIEventConfig]
	private UIEventConfigList _onEquipUnit; //Field offset: 0x78
	[SerializeField]
	[Tooltip("Responses to trigger when an equipped unit is swapped to a different slot.")]
	[UIEventConfig]
	private UIEventConfigList _onSwapUnit; //Field offset: 0x80
	[SerializeField]
	[Tooltip("Responses to trigger when an equipped unit is removed.")]
	[UIEventConfig]
	private UIEventConfigList _onRemoveUnit; //Field offset: 0x88
	private EquipState _currentEquipState; //Field offset: 0x90
	private EquipErrorState _currentEquipErrorState; //Field offset: 0x94
	private bool _confirmButtonInteractable; //Field offset: 0x98
	private bool _removeButtonInteractable; //Field offset: 0x99
	private LocalizedString _slotName; //Field offset: 0xA0
	private Sprite _slotSprite; //Field offset: 0xA8
	private EntityConfig _selectedUnit; //Field offset: 0xB0
	private List<SelectDeckUnitSlotGridVM> _slots; //Field offset: 0xB8
	private IntKey<UnitType> _keepSelectedUnit; //Field offset: 0xC0
	private SelectDeckUnitModel _keepModel; //Field offset: 0xC8
	private IMenuDependenciesProvider _menuDeps; //Field offset: 0xD0
	private IUIObjectPool _pool; //Field offset: 0xD8
	private IStaticGameDataProvider _staticGameDataProvider; //Field offset: 0xE0
	private ClientGlobalConfigDefinition _clientGlobalConfig; //Field offset: 0xE8
	private AccountService _accountService; //Field offset: 0xF0
	private FrontServerIntegration _frontServerIntegration; //Field offset: 0xF8
	private CustomGameLobbyManager _customGameLobbyManager; //Field offset: 0x100
	private SignalRouter _signalRouter; //Field offset: 0x108
	private Cosmetics _cosmetics; //Field offset: 0x110
	private IMenuSceneManager _menuSceneManager; //Field offset: 0x118
	private IMenuFlowController _menuFlowController; //Field offset: 0x120
	private IAudioManager _audioManager; //Field offset: 0x128
	private TailoredUXManager _tailoredUXManager; //Field offset: 0x130

	public private bool ConfirmButtonInteractable
	{
		 get { } //Length: 8
		private set { } //Length: 149
	}

	public private EquipErrorState CurrentEquipErrorState
	{
		 get { } //Length: 7
		private set { } //Length: 147
	}

	public private EquipState CurrentEquipState
	{
		 get { } //Length: 7
		private set { } //Length: 147
	}

	public private bool RemoveButtonInteractable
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
		 get { } //Length: 8
		private set { } //Length: 148
	}

	public SelectDeckUnitVM() { }

	private void AddSlot(DeckSlotFlags slotType, DeckSlotFlags parentSlotType) { }

	public void Back() { }

	private void ClearGrid() { }

	public IntKey<UnitType> CurrentSelectedUnitType() { }

	private void EquipUnit(IntKey<UnitType> equipUnitType, int selectedDeckIndex, bool skipAudio = false) { }

	public bool get_ConfirmButtonInteractable() { }

	public EquipErrorState get_CurrentEquipErrorState() { }

	public EquipState get_CurrentEquipState() { }

	public bool get_RemoveButtonInteractable() { }

	public LocalizedString get_SlotName() { }

	public Sprite get_SlotSprite() { }

	public virtual void Initialize() { }

	private void OnBuildReleaseChanged(BuildRelease _) { }

	public void OnConfirmButton() { }

	private void OnHandleNewUnitSeen(IntKey<UnitType> newSeenUnitToMark) { }

	private void OnMatchmakingStatusChanged(MatchmakingStatusSignal signal) { }

	public void OnRemoveButton() { }

	private void OnSteamInventoryUpdated(SteamInventoryUpdatedSignal signal) { }

	private void OnUnitSelected(IntKey<UnitType> unitType) { }

	private void OnUnitSelectionConfirmed(IntKey<UnitType> unitType) { }

	private void PerformConfirm() { }

	private void PopulateUnitGrid() { }

	protected virtual void RefreshViewModel() { }

	public virtual void Release() { }

	private void RemoveUnit(int selectedDeckIndex) { }

	private void set_ConfirmButtonInteractable(bool value) { }

	private void set_CurrentEquipErrorState(EquipErrorState value) { }

	private void set_CurrentEquipState(EquipState value) { }

	private void set_RemoveButtonInteractable(bool value) { }

	private void set_SlotName(LocalizedString value) { }

	private void set_SlotSprite(Sprite value) { }

	private void SwapUnit(IntKey<UnitType> equipUnitType, int selectedDeckIndex) { }

	public bool TryFindAbilityTextLocation(out RectTransform transform) { }

	public bool TryFindUnitLocation(IntKey<UnitType> unitType, out RectTransform transform) { }

	private override void Uncapped.UI.IInjectMenuDependencies.Inject(IMenuDependenciesProvider dependencies) { }

	private override void Uncapped.UI.IUINodeHandler.EntertNode(bool isGoingBackwards) { }

	private override void Uncapped.UI.IUINodeHandler.ExitNode(bool isGoingBackwards) { }

	private void UpdateSelectedUnit() { }

	private void UpdateUnitDetails() { }

	private void UpdateUnitsGrid() { }

}

