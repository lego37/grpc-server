namespace Uncapped;

public class AbilityTooltip : UIObject, IInjectGameDependencies, ICreateHandler
{
	[SerializeField]
	private LocalizedString _buildingUnitDesc; //Field offset: 0x38
	[SerializeField]
	private TMP_Text _abilityGroupNameText; //Field offset: 0x40
	[SerializeField]
	[Tooltip("Container for the main info (requirements / casters / unlock info / unit traits) that is sandwiched between the resource (bottom) bar and the tooltip header/title (top) bar")]
	private GameObject _middleContent; //Field offset: 0x48
	[SerializeField]
	private TooltipRequirement _createUnitTechRequirement; //Field offset: 0x50
	[SerializeField]
	private TooltipUnitCasters _unitAbilityCasters; //Field offset: 0x58
	[SerializeField]
	private TooltipUnitUnlocks _unitUnlocks; //Field offset: 0x60
	[SerializeField]
	private TooltipTagline _taglineText; //Field offset: 0x68
	[SerializeField]
	private Material _notEnoughResourcesMaterial; //Field offset: 0x70
	[SerializeField]
	private GameObject _unitTraitsContainer; //Field offset: 0x78
	[SerializeField]
	private UnitTraitsVM _unitTraitsVM; //Field offset: 0x80
	[SerializeField]
	[Tooltip("Bottom bar for the primary/secondary resource cost, supply cost and duration (where relevant)")]
	private GameObject _bottomContent; //Field offset: 0x88
	[SerializeField]
	private GameObject _primaryResource; //Field offset: 0x90
	[SerializeField]
	private TMP_Text _primaryResourceCostText; //Field offset: 0x98
	[SerializeField]
	private GameObject _secondaryResource; //Field offset: 0xA0
	[SerializeField]
	private TMP_Text _secondaryResourceCostText; //Field offset: 0xA8
	[SerializeField]
	private GameObject _supplyCost; //Field offset: 0xB0
	[SerializeField]
	private TMP_Text _supplyCostText; //Field offset: 0xB8
	[SerializeField]
	private GameObject _durationContainer; //Field offset: 0xC0
	[SerializeField]
	private TMP_Text _durationText; //Field offset: 0xC8
	private ClientGlobalConfigDefinition _clientConfig; //Field offset: 0xD0
	private IDeckProvider _deckProvider; //Field offset: 0xD8
	private ResourceCost _resourceCost; //Field offset: 0xE0
	private Simulation _simulation; //Field offset: 0xE8
	private SignalRouter _signalRouter; //Field offset: 0xF0
	private Material _primaryResourceMaterial; //Field offset: 0xF8
	private Material _secondaryResourceMaterial; //Field offset: 0x100

	public AbilityTooltip() { }

	public void HideTooltip(HideAbilityTooltipSignal hide) { }

	public virtual void Initialize() { }

	private void OnDisplayDependenciesCreated(InGameUICreatedSignal signal) { }

	public virtual void Release() { }

	public void SetTooltipData(ShowAbilityTooltipSignal toolTipSignal) { }

	public void SetTooltipData(ShowAbilityTooltipSignalSimple toolTipSignal) { }

	private void Simulation_FrameUpdated(object sender, FrameUpdatedEventArgs args) { }

	private override void Uncapped.IInjectGameDependencies.Inject(IGameDependenciesProvider dependencies) { }

	private override void Uncapped.Lifecycle.ICreateHandler.Create() { }

}

