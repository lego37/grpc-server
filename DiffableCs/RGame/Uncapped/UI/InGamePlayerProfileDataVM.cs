namespace Uncapped.UI;

public class InGamePlayerProfileDataVM : ViewModel<InGamePlayerProfileData>, IInjectGameDependencies
{
	[SerializeField]
	private AllianceProfileVMs _profiles; //Field offset: 0x58
	[SerializeField]
	private bool _showCountersOnHover; //Field offset: 0x68
	private Simulation _simulation; //Field offset: 0x70
	private SignalRouter _signalRouter; //Field offset: 0x78
	private UnitCounterClientConfig _unitCountersConfig; //Field offset: 0x80
	private MatchDataManager _matchData; //Field offset: 0x88

	public InGamePlayerProfileDataVM() { }

	public virtual void Initialize() { }

	public override void Inject(IGameDependenciesProvider dependencies) { }

	private void OnLocalArmyChanged(LocalArmyChangedSignal signal) { }

	private void OnPointerStartHoverUnitDeckSlot(PointerStartHoverUnitDeckSlotSignal signal) { }

	protected virtual void RefreshViewModel() { }

	public virtual void Release() { }

	public void Simulation_OnPlayerJoined(SimPlayer player) { }

	private void UpdatePlayerProfiles(AllianceProfileVMs profileVMs) { }

}

