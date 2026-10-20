namespace Uncapped;

public class CommandPanel : UIObject, IDeckProvider, IInjectGameDependencies, ICreateHandler
{
	[CompilerGenerated]
	private sealed class <ProcessUpdate>d__64 : IEnumerator<Single>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private float <>2__current; //Field offset: 0x14
		public CommandPanel <>4__this; //Field offset: 0x18

		private override float System.Collections.Generic.IEnumerator<System.Single>.Current
		{
			[DebuggerHidden]
			private get { } //Length: 6
		}

		private override object System.Collections.IEnumerator.Current
		{
			[DebuggerHidden]
			private get { } //Length: 76
		}

		[DebuggerHidden]
		public <ProcessUpdate>d__64(int <>1__state) { }

		private override bool MoveNext() { }

		[DebuggerHidden]
		private override float System.Collections.Generic.IEnumerator<System.Single>.get_Current() { }

		[DebuggerHidden]
		private override object System.Collections.IEnumerator.get_Current() { }

		[DebuggerHidden]
		private override void System.Collections.IEnumerator.Reset() { }

		[DebuggerHidden]
		private override void System.IDisposable.Dispose() { }

	}

	[SerializeField]
	private DeckPanelContainer _deckPanel; //Field offset: 0x38
	[SerializeField]
	private GameObject _corePanel; //Field offset: 0x40
	[SerializeField]
	private GameObject _commandPanel; //Field offset: 0x48
	[SerializeField]
	private GameObject _expansionHighlight; //Field offset: 0x50
	[Header("Research and Expand start/complete animations")]
	[SerializeField]
	private UIAnimator _fadeInTechAnimations; //Field offset: 0x58
	[SerializeField]
	private UIAnimator _fadeOutTechAnimations; //Field offset: 0x60
	[SerializeField]
	private PlayAnimancerClipsAutoHide _expansionAnim; //Field offset: 0x68
	[SerializeField]
	private PlayAnimancerClipsAutoHide _foundryAnim; //Field offset: 0x70
	[SerializeField]
	private PlayAnimancerClipsAutoHide _advancedFoundryAnim; //Field offset: 0x78
	[SerializeField]
	private PlayAnimancerClipsAutoHide _starforgeAnim; //Field offset: 0x80
	[SerializeField]
	private PlayAnimancerClipsAutoHide _advancedStarforgeAnim; //Field offset: 0x88
	private IAbilityGrid _activeGrid; //Field offset: 0x90
	private AbilityButtonAction[] _corePanelAbilityButtonActions; //Field offset: 0x98
	private AbilityButtonAction[] _commandPanelAbilityButtonActions; //Field offset: 0xA0
	private AbilityButtonAction[] _activeAbilityButtonActions; //Field offset: 0xA8
	private Simulation _simulation; //Field offset: 0xB0
	private GameServerIntegration _gameServerIntegration; //Field offset: 0xB8
	private UnitSelector _unitSelector; //Field offset: 0xC0
	private UnitManager _unitManager; //Field offset: 0xC8
	private MinimapManager _minimapManager; //Field offset: 0xD0
	private TechSystem _techSystem; //Field offset: 0xD8
	private SignalRouter _signalRouter; //Field offset: 0xE0
	private SimDeck _simDeck; //Field offset: 0xE8
	private CoroutineHandle _processUpdate; //Field offset: 0xF0
	private bool _hasTechTierChanged; //Field offset: 0xF4
	private GlobalConfigDefinition _globalConfig; //Field offset: 0xF8
	private ClientGlobalConfigDefinition _clientGlobalConfig; //Field offset: 0x100
	private List<AbilityButtonAction> _upgradeButtons; //Field offset: 0x108
	private List<AbilityButtonAction> _buildUnitButtons; //Field offset: 0x110
	private PoolObject<GameObject> _expansionHighlightInstance; //Field offset: 0x118
	private uint _highlightingExpansionEntityId; //Field offset: 0x128

	public BuildPanel BuildingGrid
	{
		 get { } //Length: 27
	}

	private DeckPanelContainer DeckPanel
	{
		private get { } //Length: 5
	}

	public bool IsBuildPanelActive
	{
		 get { } //Length: 90
	}

	public UnitAbilityPanel UnitGrid
	{
		 get { } //Length: 27
	}

	public CommandPanel() { }

	public AbilityButtonAction FindAbilityButton(AbilityButton findBtn) { }

	public AbilityButtonAction FindButton(AbilityGroup group) { }

	public AbilityButtonAction FindButtonAssociatedWithCreateUnitAbility(IntKey<UnitType> unitType) { }

	public AbilityButtonAction FindCoreButton(AbilityButton findBtn) { }

	public BuildPanel get_BuildingGrid() { }

	private DeckPanelContainer get_DeckPanel() { }

	public bool get_IsBuildPanelActive() { }

	public UnitAbilityPanel get_UnitGrid() { }

	public AbilityGroup GetAbilityGroup(AbilityButton button) { }

	public override AbilityButton GetTechBuildingAbilityButton(TechBuilding building) { }

	private bool HaveSelectedUnitsLabelsChanged() { }

	public virtual void Initialize() { }

	public bool IsValidButton(AbilityButton button) { }

	public void MatchCorePanelAbilityDo(LabelFilter labelFilter, UnitTypeLabelFilter unitTypeFilter, Action<AbilityButtonAction> doAction) { }

	private void OnExpansionBuilt(ExpansionBuiltSignal signal) { }

	private void OnExpansionWorkersCreated(ExpansionWorkersCreatedSignal signal) { }

	private void OnInGameUICreated(InGameUICreatedSignal signal) { }

	private void OnInsufficientResources(InsufficientResourcesSignal signal) { }

	public void OnPointerEnterAbilityButtonHighlight(AbilityButtonAction abilityButton) { }

	public void OnPointerEnterBuildUnitButtonHighlight(AbilityButtonAction abilityButton) { }

	public void OnPointerEnterExpansionHighlight(AbilityButtonAction abilityButton) { }

	public void OnPointerExitAbilityButtonHighlight(AbilityButtonAction abilityButton) { }

	public void OnPointerExitExpansionHighlight(AbilityButtonAction abilityButton) { }

	private void PickNextExpansionAndShowPreview() { }

	private void PlayTechResearchChangedAnim(TechResearchEventArgs args) { }

	[IteratorStateMachine(typeof(<ProcessUpdate>d__64))]
	private IEnumerator<Single> ProcessUpdate() { }

	private void RefreshPlayer(SimPlayer player) { }

	public void SetActiveAbilityButton(AbilityButton button, ButtonActivationInfo buttonActivatedInfo) { }

	private void SimEvent_PlayerJoined(SimPlayer player) { }

	private void SimEvent_SimulationShutdown(object sender, SimulationShutdownEventArgs e) { }

	private void Simulation_FrameUpdated(object sender, FrameUpdatedEventArgs e) { }

	private void TechSystem_ResearchCompleted(TechResearchEventArgs args) { }

	private void TechSystem_ResearchStarted(TechResearchEventArgs args) { }

	public override bool TryGetAbilityCasters(AbilityGroup abilityGroup, out List<ICreateUnitDeckAbility>& abilityCasters) { }

	public override bool TryGetTechAbility(TechBuilding techBuilding, TechTier techTier, out AbilityGroup abilityGroup) { }

	public override bool TryGetUnitUnlocks(TechBuilding techBuilding, TechTier techTier, out List<ICreateUnitDeckAbility>& unitUnlocks) { }

	private override void Uncapped.IInjectGameDependencies.Inject(IGameDependenciesProvider gameDeps) { }

	private override void Uncapped.Lifecycle.ICreateHandler.Create() { }

	private void UnitSelector_SelectionChanged(object sender, SelectionChangedArgs e) { }

	public void UnmapAll() { }

	private void UpdateAbilityButton(AbilityButtonAction buttonAction, AbilityGroup abilityGroup) { }

	private void UpdateAbilityButtons() { }

}

