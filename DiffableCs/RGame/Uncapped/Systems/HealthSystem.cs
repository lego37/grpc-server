namespace Uncapped.Systems;

public class HealthSystem : IGameplaySystem, IUpdateGameSystem
{
	[IsReadOnly]
	private struct HealthbarComponentData
	{
		[CompilerGenerated]
		private readonly Vector3 <Offset>k__BackingField; //Field offset: 0x0
		[CompilerGenerated]
		private readonly float4 <Color>k__BackingField; //Field offset: 0xC
		[CompilerGenerated]
		private readonly float2 <HalfSize>k__BackingField; //Field offset: 0x1C

		public float4 Color
		{
			[CompilerGenerated]
			 get { } //Length: 11
		}

		public float2 HalfSize
		{
			[CompilerGenerated]
			 get { } //Length: 19
		}

		public Vector3 Offset
		{
			[CompilerGenerated]
			 get { } //Length: 18
		}

		public HealthbarComponentData(HealthComponent healthComponent) { }

		[CompilerGenerated]
		public float4 get_Color() { }

		[CompilerGenerated]
		public float2 get_HalfSize() { }

		[CompilerGenerated]
		public Vector3 get_Offset() { }

	}

	[IsReadOnly]
	private struct PresentedHealth
	{
		[CompilerGenerated]
		private readonly int <Health>k__BackingField; //Field offset: 0x0
		[CompilerGenerated]
		private readonly float <Percent>k__BackingField; //Field offset: 0x4

		public int Health
		{
			[CompilerGenerated]
			 get { } //Length: 3
		}

		public float Percent
		{
			[CompilerGenerated]
			 get { } //Length: 6
		}

		public PresentedHealth(int health, float percent) { }

		[CompilerGenerated]
		public int get_Health() { }

		[CompilerGenerated]
		public float get_Percent() { }

	}

	private ProgressBarCustomPass _healthbarCustomPass; //Field offset: 0x10
	private PresentationComponentBuffers _presentationComponentBuffers; //Field offset: 0x18
	private int _healthbarCount; //Field offset: 0x20
	private RenderData[] _healthbarRenderData; //Field offset: 0x28
	private ComponentBuffer<HealthbarComponentData> _healthbarComponentDataBuffer; //Field offset: 0x30
	private ComponentBuffer<PresentedHealth> _presentedHealthBuffer; //Field offset: 0x38
	private SparseDataSet<HealthComponent> _healthComponentBuffer; //Field offset: 0x40
	private SparseDataSet<HealthPresentationLabelCondition[]> _healthTimelinesBuffer; //Field offset: 0x48
	private SparseDataSet<CachedLabel`1<PresentationLabelType>> _immunityLabelsCache; //Field offset: 0x50
	private SparseDataSet<CachedLabel`1<PresentationLabelType>> _hitLabelsCache; //Field offset: 0x58
	private SignalRouter _router; //Field offset: 0x60

	public HealthSystem(IGameDependenciesProvider deps) { }

	private void OnHealthComponentInitialized(HealthComponentInitializedSignal signal) { }

	private void OnHealthPresenterInitialized(HealthPresenterInitializedSignal signal) { }

	private void OnPerspectiveArmyColorsChanged(PerspectiveArmyColorsChangedSignal _) { }

	private void Sim_FrameUpdatedEvent(object sender, FrameUpdatedEventArgs args) { }

	private override void Uncapped.Systems.IGameplaySystem.Reset(ResetMode resetMode) { }

	private override void Uncapped.Systems.IUpdateGameSystem.Update() { }

	private void UnitManager_UnitsReleased(object sender, UnitEventArgs args) { }

}

