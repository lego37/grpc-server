namespace Uncapped.Systems;

public class ActivationSystem : IGameplaySystem
{
	[IsReadOnly]
	private struct ActivationBarData
	{
		[CompilerGenerated]
		private readonly float3 <Offset>k__BackingField; //Field offset: 0x0
		[CompilerGenerated]
		private readonly float2 <HalfSize>k__BackingField; //Field offset: 0xC

		public float2 HalfSize
		{
			[CompilerGenerated]
			 get { } //Length: 19
		}

		public float3 Offset
		{
			[CompilerGenerated]
			 get { } //Length: 18
		}

		public ActivationBarData(ActivationComponent activationComponent) { }

		[CompilerGenerated]
		public float2 get_HalfSize() { }

		[CompilerGenerated]
		public float3 get_Offset() { }

	}

	private GlobalProgressBarConfig _progressBarConfig; //Field offset: 0x10
	private ProgressBarCustomPass _progressBarCustomPass; //Field offset: 0x38
	private int _progressBarCount; //Field offset: 0x40
	private RenderData[] _progressBarRenderData; //Field offset: 0x48
	private SparseDataSet<ActivationBarData> _activationBarBuffer; //Field offset: 0x50

	public ActivationSystem(IGameDependenciesProvider deps) { }

	private void GatherProgressBarData(uint entityId, ActivationComponent activationComponent) { }

	private void SetInitialAnimation(Unit unit) { }

	private void Sim_FrameUpdatedEvent(object sender, FrameUpdatedEventArgs args) { }

	private override void Uncapped.Systems.IGameplaySystem.Reset(ResetMode resetMode) { }

	private void UnitManager_UnitsInitialized(object sender, UnitEventArgs args) { }

	private void UnitManager_UnitsReleased(object sender, UnitEventArgs args) { }

}

