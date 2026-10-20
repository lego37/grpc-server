namespace Uncapped.Systems;

public class TechSystem : IGameplaySystem
{
	internal class TechResearchEventArgs : EventArgs
	{
		[CompilerGenerated]
		private readonly uint <ArmyId>k__BackingField; //Field offset: 0x10
		[CompilerGenerated]
		private readonly TechBuilding <TechBuilding>k__BackingField; //Field offset: 0x14
		[CompilerGenerated]
		private readonly TechTier <TechTier>k__BackingField; //Field offset: 0x18
		[CompilerGenerated]
		private readonly Vector3 <Position>k__BackingField; //Field offset: 0x1C

		public uint ArmyId
		{
			[CompilerGenerated]
			 get { } //Length: 112
		}

		public Vector3 Position
		{
			[CompilerGenerated]
			 get { } //Length: 19
		}

		public TechBuilding TechBuilding
		{
			[CompilerGenerated]
			 get { } //Length: 4
		}

		public TechTier TechTier
		{
			[CompilerGenerated]
			 get { } //Length: 5
		}

		public TechResearchEventArgs(uint armyId, TechBuilding techBuilding, TechTier techTier, Vector3 position) { }

		[CompilerGenerated]
		public uint get_ArmyId() { }

		[CompilerGenerated]
		public Vector3 get_Position() { }

		[CompilerGenerated]
		public TechBuilding get_TechBuilding() { }

		[CompilerGenerated]
		public TechTier get_TechTier() { }

	}

	private ProgressBarCustomPass _progressBarCustomPass; //Field offset: 0x10
	private int _progressBarCount; //Field offset: 0x18
	private RenderData[] _progressBarRenderData; //Field offset: 0x20
	private SparseDataSet<HeadQuarters> _hqBuffer; //Field offset: 0x28
	private MapSystem _mapSystem; //Field offset: 0x30
	private Simulation _simulation; //Field offset: 0x38
	private GlobalProgressBarConfig _progressBarConfig; //Field offset: 0x40
	public Action<TechResearchEventArgs> ResearchStarted; //Field offset: 0x68
	public Action<TechResearchEventArgs> ResearchCompleted; //Field offset: 0x70

	public TechSystem(IGameDependenciesProvider deps) { }

	private void InitBuffer(object sender, FrameUpdatedEventArgs e) { }

	public override void Reset(ResetMode resetMode) { }

	private void Sim_FrameUpdatedEvent(object sender, FrameUpdatedEventArgs args) { }

}

