namespace Uncapped.Systems;

public class FundSystem : IGameplaySystem
{
	private ComponentArrayBuffer<Ore> _oreBuffer; //Field offset: 0x10
	private MapSystem _mapSystem; //Field offset: 0x18
	private StaticGameData _staticGameData; //Field offset: 0x20

	public FundSystem(IGameDependenciesProvider deps) { }

	private void OnLocalArmyChanged(LocalArmyChangedSignal signal) { }

	public override void Reset(ResetMode resetMode) { }

	private void Sim_FrameUpdatedEvent(object sender, FrameUpdatedEventArgs args) { }

	private void UnitManager_UnitsReleased(object sender, UnitEventArgs e) { }

}

