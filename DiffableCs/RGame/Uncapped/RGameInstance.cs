namespace Uncapped;

[Inspectable]
public class RGameInstance : IGameInstance, IDisposable, ISystemAccessor
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Func<IJobUpdate, Int32> <>9__59_0; //Field offset: 0x8

		private static <>c() { }

		public <>c() { }

		internal int <InitSystems>b__59_0(IJobUpdate x) { }

	}

	[CompilerGenerated]
	private sealed class <>c__57
	{
		public static readonly <>c__57<T> <>9; //Field offset: 0x0
		public static Func<IGameplaySystem, Boolean> <>9__57_0; //Field offset: 0x0

		private static <>c__57`1() { }

		public <>c__57`1() { }

		internal bool <Uncapped.ISystemAccessor.GetSystem>b__57_0(IGameplaySystem x) { }

	}

	[CompilerGenerated]
	private Simulation <Simulation>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private ServiceManager <ServerManager>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private UnitManager <UnitManager>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private MapSystem <MapSystem>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	private TechSystem <TechSystem>k__BackingField; //Field offset: 0x30
	private SelectionCircleSystem _selectionCircleSystem; //Field offset: 0x38
	[CompilerGenerated]
	private KillStreakSystem <KillStreakSystem>k__BackingField; //Field offset: 0x40
	[CompilerGenerated]
	private SpraySystem <SpraySystem>k__BackingField; //Field offset: 0x48
	[CompilerGenerated]
	private EmoteSystem <EmoteSystem>k__BackingField; //Field offset: 0x50
	private RangePreviewSystem _rangePreviewSystem; //Field offset: 0x58
	private UnitInterpolationSystem _unitInterpolationSystem; //Field offset: 0x60
	[CompilerGenerated]
	private DirectionalSectorSystem <DirectionalSectorSystem>k__BackingField; //Field offset: 0x68
	[CompilerGenerated]
	private RepresentativeSystem <RepresentativeSystem>k__BackingField; //Field offset: 0x70
	private FrameRateLimiterSystem _framerateLimiterSystem; //Field offset: 0x78
	private IReadOnlySimFrameCollection _simFrames; //Field offset: 0x80
	private List<IGameplaySystem> _gameplaySystems; //Field offset: 0x88
	private IJobUpdate[] _jobUpdateSteps; //Field offset: 0x90
	private int _maxJobSteps; //Field offset: 0x98
	private IUpdateGameSystem[] _updateSystems; //Field offset: 0xA0
	private ILateUpdateGameSystem[] _lateUpdateSystems; //Field offset: 0xA8
	private PresentationTime _presentationTime; //Field offset: 0xB0

	public private DirectionalSectorSystem DirectionalSectorSystem
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 82
	}

	public private EmoteSystem EmoteSystem
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 82
	}

	public private KillStreakSystem KillStreakSystem
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 82
	}

	public private MapSystem MapSystem
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 82
	}

	public IPresentationTime PresentationTime
	{
		 get { } //Length: 8
	}

	public private RepresentativeSystem RepresentativeSystem
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 82
	}

	public private override ServiceManager ServerManager
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 82
	}

	public override IReadOnlySimFrameComponentBuffers SimFrame
	{
		 get { } //Length: 78
	}

	public private override Simulation Simulation
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 82
	}

	public private SpraySystem SpraySystem
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 82
	}

	public private TechSystem TechSystem
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 82
	}

	private override bool Uncapped.IGameInstance.IsOwnerOfSimulation
	{
		private get { } //Length: 3
	}

	public private override UnitManager UnitManager
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 82
	}

	public RGameInstance() { }

	public override void Dispose() { }

	[CompilerGenerated]
	public DirectionalSectorSystem get_DirectionalSectorSystem() { }

	[CompilerGenerated]
	public EmoteSystem get_EmoteSystem() { }

	[CompilerGenerated]
	public KillStreakSystem get_KillStreakSystem() { }

	[CompilerGenerated]
	public MapSystem get_MapSystem() { }

	public IPresentationTime get_PresentationTime() { }

	[CompilerGenerated]
	public RepresentativeSystem get_RepresentativeSystem() { }

	[CompilerGenerated]
	public override ServiceManager get_ServerManager() { }

	public override IReadOnlySimFrameComponentBuffers get_SimFrame() { }

	[CompilerGenerated]
	public override Simulation get_Simulation() { }

	[CompilerGenerated]
	public SpraySystem get_SpraySystem() { }

	[CompilerGenerated]
	public TechSystem get_TechSystem() { }

	[CompilerGenerated]
	public override UnitManager get_UnitManager() { }

	public override void HandleApplicationQuit() { }

	public void Init(UnitManager unitManager, Simulation simulation, ServiceManager serverManager) { }

	public void InitSystems(IGameDependenciesProvider deps) { }

	public void LoadPlayerAssets(SimPlayer player) { }

	public override void ProcessLateUpdate() { }

	public override void ProcessUpdate() { }

	public void ResetSystems(ResetMode resetMode) { }

	[CompilerGenerated]
	private void set_DirectionalSectorSystem(DirectionalSectorSystem value) { }

	[CompilerGenerated]
	private void set_EmoteSystem(EmoteSystem value) { }

	[CompilerGenerated]
	private void set_KillStreakSystem(KillStreakSystem value) { }

	[CompilerGenerated]
	private void set_MapSystem(MapSystem value) { }

	[CompilerGenerated]
	private void set_RepresentativeSystem(RepresentativeSystem value) { }

	[CompilerGenerated]
	private void set_ServerManager(ServiceManager value) { }

	[CompilerGenerated]
	private void set_Simulation(Simulation value) { }

	[CompilerGenerated]
	private void set_SpraySystem(SpraySystem value) { }

	[CompilerGenerated]
	private void set_TechSystem(TechSystem value) { }

	[CompilerGenerated]
	private void set_UnitManager(UnitManager value) { }

	public void SetTimeScale(float scale) { }

	private override bool Uncapped.IGameInstance.get_IsOwnerOfSimulation() { }

	private override T Uncapped.ISystemAccessor.GetSystem() { }

	public void UnloadPlayerAssets(SimPlayer player) { }

}

