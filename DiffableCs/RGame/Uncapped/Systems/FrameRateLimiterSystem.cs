namespace Uncapped.Systems;

public class FrameRateLimiterSystem : IUpdateGameSystem, IGameplaySystem, IDisposable
{
	private const int MenuTargetFrameRate = 60; //Field offset: 0x0
	private const int ExternalVSyncDetectionDelayAfterFrameRateChangeSeconds = 3; //Field offset: 0x0
	private const int UnlimitedTargetFrameRate = -1; //Field offset: 0x0
	private Simulation _simulation; //Field offset: 0x10
	private float _restartVsyncDetectionTime; //Field offset: 0x18
	private PerformanceDataKey _gpuKey; //Field offset: 0x20

	public FrameRateLimiterSystem(IGameDependenciesProvider deps) { }

	private void ApplyFrameRateSettings(bool limitFrameRate) { }

	public override void Dispose() { }

	private void OnCapFrameRateInMenusChanged(Variable capFrameRateInMenusVariable) { }

	private void OnVSyncCountChanged(Variable vsyncCountVariable) { }

	private void Simulation_GameCreatedEvent(object sender, GameCreatedEventArgs _) { }

	private void Simulation_SimulationShutdownEvent(object sender, SimulationShutdownEventArgs _) { }

	private override void Uncapped.Systems.IGameplaySystem.Reset(ResetMode resetMode) { }

	private override void Uncapped.Systems.IUpdateGameSystem.Update() { }

}

