namespace Uncapped.Systems;

public class SpawnWorkerSystem : IGameplaySystem
{
	private ComponentArrayBuffer<Vector3> _progressBarPositionBuffer; //Field offset: 0x10
	private ComponentBuffer<float4> _progressBarColorBuffer; //Field offset: 0x18
	private MapSystem _mapSystem; //Field offset: 0x20
	private ProgressBarCustomPass _radialProgressBarPass; //Field offset: 0x28
	private GlobalProgressBarConfig _progressBarConfig; //Field offset: 0x30
	private ArmyColorsManager _armyColorsManager; //Field offset: 0x58
	private int _progressBarCount; //Field offset: 0x60
	private RenderData[] _progressBarRenderData; //Field offset: 0x68

	public SpawnWorkerSystem(IGameDependenciesProvider deps) { }

	private void OnLocalArmyChanged(LocalArmyChangedSignal signal) { }

	public override void Reset(ResetMode resetMode) { }

	private void Sim_FrameUpdatedEvent(object sender, FrameUpdatedEventArgs args) { }

	private void UnitManager_UnitsReleased(object sender, UnitEventArgs e) { }

}

