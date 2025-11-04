namespace Uncapped.Systems;

public class DynamicResolutionSystem : IUpdateGameSystem, IGameplaySystem
{
	private DynamicResolutionSettings _settings; //Field offset: 0x10
	private PerformanceDataKey _gpuKey; //Field offset: 0x18
	private float _currentResolutionPercentage; //Field offset: 0x30
	private PIDController _pidResolutionController; //Field offset: 0x38

	public DynamicResolutionSystem(IGameDependenciesProvider deps) { }

	private float GetTargetGpuFrameTimeSeconds(float targetFrameRate) { }

	private float OnGetDynamicResolutionScale() { }

	private void OnToggleTuning(ToggleDynamicResolutionTuningSignal toggleEvent) { }

	private override void Uncapped.Systems.IGameplaySystem.Reset(ResetMode resetMode) { }

	private override void Uncapped.Systems.IUpdateGameSystem.Update() { }

	private void UpdateTuningLogs(float gpuTimingSeconds, float desiredResolutionPercentage) { }

}

