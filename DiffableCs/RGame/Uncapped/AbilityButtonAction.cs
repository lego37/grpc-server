namespace Uncapped;

[RequireComponent(typeof(Toggle))]
public class AbilityButtonAction : BindToggleToInputAction, IPointerExitHandler, IEventSystemHandler, IInjectGameDependencies, ICreateHandler
{
	protected const int OutOfResourceTweenRunnerID = 1; //Field offset: 0x0
	[SerializeField]
	private GameObject _visualsRoot; //Field offset: 0x60
	[SerializeField]
	private UIUnitDetailsToggleField[] _traitToggles; //Field offset: 0x68
	[FormerlySerializedAs("slot")]
	[SerializeField]
	private AbilityButton _slot; //Field offset: 0x70
	[Tooltip("Use to display when the button is empty, if key is invalid, it will be hidden instead ")]
	public IntKey<ButtonElement> EmptyVisual; //Field offset: 0x74
	public Action<AbilityButtonAction> OnPointerEnterCB; //Field offset: 0x78
	public Action<AbilityButtonAction> OnPointerExitCB; //Field offset: 0x80
	private Image _targetGraphicImage; //Field offset: 0x88
	private Image _toggleButtonGraphicImage; //Field offset: 0x90
	private int _largestCurrentChargesSeen; //Field offset: 0x98
	private int _totalChargeSeen; //Field offset: 0x9C
	private float _shortestRemainingCooldown; //Field offset: 0xA0
	private int _largestMaxChargesSeen; //Field offset: 0xA4
	private Nullable<Single> _shortestRemainingStatusEffect; //Field offset: 0xA8
	private UnitSelectionSet _mappedCasters; //Field offset: 0xB0
	private AbilityGroup _mappedAbilityGroup; //Field offset: 0xB8
	[SerializeField]
	private TMP_Text _hotkeyText; //Field offset: 0xC0
	[SerializeField]
	private Image _glow; //Field offset: 0xC8
	[SerializeField]
	private Image _abilityIconImage; //Field offset: 0xD0
	[SerializeField]
	private Image _abilityIconImageShadow; //Field offset: 0xD8
	[Header("Single Charge Cooldown + HQ Tech")]
	[SerializeField]
	private Image _cooldownOverlayImage; //Field offset: 0xE0
	[Header("Multi Charge Cooldown")]
	[SerializeField]
	private Image _chargeCooldownBgImage; //Field offset: 0xE8
	[SerializeField]
	private Image _chargeCooldownProgressImage; //Field offset: 0xF0
	[Header("Charges")]
	[SerializeField]
	private TMP_Text _chargesText; //Field offset: 0xF8
	[SerializeField]
	private GameObject _fullChargesContent; //Field offset: 0x100
	[SerializeField]
	private Color _fullChargesColor; //Field offset: 0x108
	private Color _defaultChargesColor; //Field offset: 0x118
	[Header("Other")]
	[SerializeField]
	private GameObject _completedState; //Field offset: 0x128
	[SerializeField]
	private IntKey<ColorType> _cooldownActiveColor; //Field offset: 0x130
	[SerializeField]
	private IntKey<ColorType> _cooldownInactiveColor; //Field offset: 0x134
	[SerializeField]
	private UIContainer _readyHighlightContainer; //Field offset: 0x138
	[SerializeField]
	private UIContainer _notEnoughFundHighlightContainer; //Field offset: 0x140
	[SerializeField]
	private UIContainer _pressedHighlightContainer; //Field offset: 0x148
	private int _notEnoughResourcesTweenHandle; //Field offset: 0x150
	private int _buttonDisabledTweenHandle; //Field offset: 0x154
	[SerializeReference]
	private UITween _notEnoughResourcesTween; //Field offset: 0x158
	[SerializeReference]
	private UITween _buttonDisabledTween; //Field offset: 0x160
	private float _timeSinceLastRepeat; //Field offset: 0x168
	private float _repeatInvocationDuration; //Field offset: 0x16C
	private bool _buttonDown; //Field offset: 0x170
	private bool _isSelfDisplayingTooltip; //Field offset: 0x171
	private AbilityRepeatTimeElement _abilityRepeatTimeElement; //Field offset: 0x178
	private IAbilityInputHandler _abilityInputHandler; //Field offset: 0x180
	private ButtonActivationInfo _buttonActivatedInfo; //Field offset: 0x188
	private SignalRouter _signalRouter; //Field offset: 0x190
	private Simulation _simulation; //Field offset: 0x198
	private GlobalConfigDefinition _globalConfig; //Field offset: 0x1A0
	private AbilityRepeatTimeTable _abilityRepeatTimeTable; //Field offset: 0x1A8
	private bool _wasNotEnoughResources; //Field offset: 0x1B0
	private Nullable<AbilityButtonStateOverrides> _stateOverrides; //Field offset: 0x1B1

	public bool ButtonPressed
	{
		 get { } //Length: 46
	}

	public bool HasMappedAbilitySprite
	{
		 get { } //Length: 424
	}

	public bool HasMappedCasters
	{
		 get { } //Length: 38
	}

	public AbilityGroup MappedAbilityGroup
	{
		 get { } //Length: 8
	}

	public AbilityButton Slot
	{
		 get { } //Length: 4
	}

	public AbilityButtonAction() { }

	protected virtual bool CanPressTween() { }

	public bool get_ButtonPressed() { }

	public bool get_HasMappedAbilitySprite() { }

	public bool get_HasMappedCasters() { }

	public AbilityGroup get_MappedAbilityGroup() { }

	public AbilityButton get_Slot() { }

	public IntKey<ButtonElement> GetButtonDrawStyle() { }

	public AbilityConfig GetMappedAbilityConfig() { }

	private Nullable<UInt32> GetMappedCasterArmyId() { }

	public void MapAbilityCasters(AbilityGroup abilityGroup, UnitSelectionSet mainSelectionSet) { }

	protected virtual void OnDisable() { }

	private void OnHideTooltip(HideAbilityTooltipSignal signal) { }

	public virtual void OnPointerEnter(PointerEventData eventData) { }

	public override void OnPointerExit(PointerEventData eventData) { }

	private void OnShowAbilityTooltip(ShowAbilityTooltipSignal signal) { }

	private void OnShowAbilityTooltipSimple(ShowAbilityTooltipSignalSimple simple) { }

	private bool PassesClientPredictedResourceCheck(AbilityConfig ability, bool signalIfInsufficientResources) { }

	protected virtual void PerformButtonAction(ButtonActivationInfo buttonActivatedInfo) { }

	protected virtual void PerformButtonDown(ButtonActivationInfo buttonActivatedInfo) { }

	protected virtual void PerformButtonUp(ButtonActivationInfo buttonActivationInfo) { }

	public void ProcessUpdate() { }

	public virtual void Release() { }

	protected void ResetButtonState(IntKey<ButtonElement> buttonStyle) { }

	private void ResetUIContainerState(UIContainer container) { }

	public void SetButtonStateOverrides(Nullable<AbilityButtonStateOverrides> overrides) { }

	public void SetGlow(bool on) { }

	public void ShowNotEnoughResources() { }

	public void SimFrameUpdated() { }

	public void TryShowReadyHighlight(ArmyResources currentResources) { }

	private override void Uncapped.IInjectGameDependencies.Inject(IGameDependenciesProvider dependencies) { }

	private override void Uncapped.Lifecycle.ICreateHandler.Create() { }

	private void UpdateAbilityRepeatTimeElement() { }

	private void UpdateAllCasterCharges() { }

	protected void UpdateButtonHoldStatus(ButtonActivationInfo buttonActivatedInfo) { }

	private void UpdateButtonInteractiveState() { }

	private void UpdateChargeText() { }

	private void UpdateCompletedState() { }

	private void UpdateCooldown() { }

	private void UpdateCooldownOverlayImage(bool isCooldownActive, float fillAmount) { }

	private void UpdateTooltip() { }

}

