namespace Uncapped.Systems;

public class BalanceOfPowerSystem : IGameplaySystem
{
	private bool _suddenDeathTriggered; //Field offset: 0x10
	private bool _balanceOfPowerTriggered; //Field offset: 0x11
	private AnnouncerManager _announcerManager; //Field offset: 0x18
	private Simulation _simulation; //Field offset: 0x20
	private UnitManager _unitManager; //Field offset: 0x28

	public BalanceOfPowerSystem(IGameDependenciesProvider deps) { }

	private bool IsWinningInSuddenDeath(BalanceOfPower balanceOfPower, uint allianceId) { }

	private void ProcessBalanceOfPower(Simulation simulation, BalanceOfPower balanceOfPower) { }

	private void Simulation_FrameUpdatedEvent(object sender, FrameUpdatedEventArgs args) { }

	private void Simulation_GameCreatedEvent(object sender, GameCreatedEventArgs e) { }

	private void TriggerBalanceOfPowerAlert(bool isWinning) { }

	[Conditional("ENABLE_SUDDEN_DEATH_ALERTS")]
	private void TriggerSuddenDeathAlert(bool isWinning) { }

	private override void Uncapped.Systems.IGameplaySystem.Reset(ResetMode resetMode) { }

}

