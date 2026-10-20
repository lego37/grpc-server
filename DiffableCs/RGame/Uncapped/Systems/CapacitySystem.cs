namespace Uncapped.Systems;

public class CapacitySystem : IGameplaySystem
{
	private List<CapacityBarView> _capacityBarViews; //Field offset: 0x10

	public CapacitySystem(IGameDependenciesProvider deps) { }

	private void Add(CapacityInitializedSignal signal) { }

	private void Remove(CapacityReleaseSignal signal) { }

	private void Simulation_FrameUpdatedEvent(object sender, FrameUpdatedEventArgs args) { }

	private override void Uncapped.Systems.IGameplaySystem.Reset(ResetMode resetMode) { }

}

