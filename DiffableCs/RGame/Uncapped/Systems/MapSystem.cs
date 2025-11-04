namespace Uncapped.Systems;

public class MapSystem : IGameplaySystem
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Comparison<MapBaseFund> <>9__24_0; //Field offset: 0x8

		private static <>c() { }

		public <>c() { }

		internal int <InitializeBaseFundBuffers>b__24_0(MapBaseFund a, MapBaseFund b) { }

	}

	private SparseDataSet<MapBaseFund> _hqFundBuffer; //Field offset: 0x10
	private ComponentArrayBuffer<MapBaseFund> _expansionFundBuffer; //Field offset: 0x18
	private ComponentArrayBuffer<MapTechBuilding> _techBuildingAllianceBuffer; //Field offset: 0x20
	private ComponentArrayBuffer<MapExpansionActivation> _expansionActivationBuffer; //Field offset: 0x28
	private Simulation _simulation; //Field offset: 0x30
	private MapManager _mapManager; //Field offset: 0x38
	private ArmyColorsManager _armyColorsManager; //Field offset: 0x40
	private ClientGlobalConfigDefinition _clientGlobalConfig; //Field offset: 0x48
	private bool _hasUpdated; //Field offset: 0x50
	[CompilerGenerated]
	private int <MaxOreCount>k__BackingField; //Field offset: 0x54

	public private int MaxOreCount
	{
		[CompilerGenerated]
		 get { } //Length: 4
		[CompilerGenerated]
		private set { } //Length: 4
	}

	public MapSystem(IGameDependenciesProvider deps) { }

	public void ClearAllMapTechBuildingCachedInfo() { }

	[CompilerGenerated]
	public int get_MaxOreCount() { }

	public ReadOnlySpan<MapTechBuilding> GetAllianceMapTechBuildings(uint allianceId) { }

	private uint GetLocalAlliancePerspectiveAllianceId(IMapLocalAlliancePerspective mapPerspectiveFlip) { }

	private uint GetLocalAlliancePerspectiveArmyId(IMapLocalArmyPerspective mapPerspectiveFlip) { }

	public Perspective GetMapPerspective() { }

	private void InitializeArmyColors() { }

	private void InitializeBaseFundBuffers() { }

	private void InitializeExpansionActivationBuffer() { }

	private void InitializeTechBuildingBuffer() { }

	private void OnCosmeticArmyColorsLoaded(CosmeticArmyColorsLoadedSignal signal) { }

	private void OnExpansionBuilt(ExpansionBuiltSignal signal) { }

	private void OnGameSpeedChangedSignal(GameSpeedChangedSignal signal) { }

	private void OnLocalArmyChanged(LocalArmyChangedSignal signal) { }

	public override void Reset(ResetMode resetMode) { }

	[CompilerGenerated]
	private void set_MaxOreCount(int value) { }

	private void Sim_FrameUpdatedEvent(object sender, FrameUpdatedEventArgs args) { }

	public bool TryGetMapBaseFund(FrameUpdatedEventArgs args, uint entityId, uint expansionOrder, out MapBaseFund baseFund) { }

}

