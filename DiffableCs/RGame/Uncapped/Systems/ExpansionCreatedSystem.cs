namespace Uncapped.Systems;

public class ExpansionCreatedSystem : IGameplaySystem
{
	private SignalRouter _signalRouter; //Field offset: 0x10
	private EntityIdSet _trackedJustBuiltExpansions; //Field offset: 0x18
	private List<UInt32> _expansionIdsToRemove; //Field offset: 0x20

	public ExpansionCreatedSystem(IGameDependenciesProvider deps) { }

	private void OnFrameUpdated(object sender, FrameUpdatedEventArgs args) { }

	private void OnUnitsInitialized(object sender, UnitEventArgs args) { }

	private void OnUnitsReleased(object sender, UnitEventArgs args) { }

	private override void Uncapped.Systems.IGameplaySystem.Reset(ResetMode resetMode) { }

}

