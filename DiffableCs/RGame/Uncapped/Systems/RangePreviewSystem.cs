namespace Uncapped.Systems;

public class RangePreviewSystem : IGameplaySystem, IDisposable
{
	private struct TrackedRangePreview
	{
		public float CachedRange; //Field offset: 0x0
		public RangePreview ActivePreview; //Field offset: 0x8
		public bool RenderCombinedPreview; //Field offset: 0x10

	}

	public const int MaxRangePreviewCountPerAlliance = 400; //Field offset: 0x0
	private static readonly int DBufferTextureId; //Field offset: 0x0
	private const float ThreadGroupDimention = 8; //Field offset: 0x0
	private static readonly int UnitCountId; //Field offset: 0x4
	private static readonly int UnitRangePreviewBufferId; //Field offset: 0x8
	private static readonly int DecalColorId; //Field offset: 0xC
	private static readonly int DecalLayerMaskId; //Field offset: 0x10
	private static readonly int BorderColorId; //Field offset: 0x14
	private static readonly int OuterBorderWidthId; //Field offset: 0x18
	private static readonly int InnerCircleWidthId; //Field offset: 0x1C
	private static readonly int InnerCircleColorId; //Field offset: 0x20
	private static readonly int InnerRadialTextureId; //Field offset: 0x24
	private static readonly int OuterRadialTextureId; //Field offset: 0x28
	private static readonly int RotationSpeedId; //Field offset: 0x2C
	private static readonly int RadialTilingId; //Field offset: 0x30
	private static readonly int RenderingWorldSpaceYRangeId; //Field offset: 0x34
	private static readonly int AngleFadeId; //Field offset: 0x38
	private static readonly int GlobalFadeId; //Field offset: 0x3C
	private ComponentBuffer<CachedLabelSet`1<UnitLabelType>> _cachedUnitLabels; //Field offset: 0x10
	private ComponentBuffer<TrackedRangePreview> _attackPreviews; //Field offset: 0x18
	private ComponentBuffer<TrackedRangePreview> _placeEnablePreviews; //Field offset: 0x20
	private ComponentBuffer<TrackedRangePreview> _placeBlockPreviews; //Field offset: 0x28
	private List<Vector3> _friendlyRangePreviewPreCull; //Field offset: 0x30
	private List<Vector3> _enemyRangePreviewPreCull; //Field offset: 0x38
	private Vector3[] _friendlyRangePreviews; //Field offset: 0x40
	private Vector3[] _enemyRangePreviews; //Field offset: 0x48
	private int _friendlyPreviewCount; //Field offset: 0x50
	private int _enemyPreviewCount; //Field offset: 0x54
	private Plane[] _frustumPlanes; //Field offset: 0x58
	private RangePreviewSystemSettings _settings; //Field offset: 0x60
	private ComputeBuffer _unitRangePreviewBuffer; //Field offset: 0x68
	private RangePreviewPool _previewPool; //Field offset: 0x70
	private Simulation _simulation; //Field offset: 0x78
	private UnitManager _unitManager; //Field offset: 0x80
	private GlobalConfigDefinition _globalConfig; //Field offset: 0x88
	private PresentationComponentBuffers _presentationBuffers; //Field offset: 0x90

	private static RangePreviewSystem() { }

	public RangePreviewSystem(IGameDependenciesProvider deps) { }

	private Vector2 CalculateAngleFadeParameters() { }

	private void CleanAllPreviews() { }

	private void CleanPreviewSet(RangeViewTypes type) { }

	private void CleanupRangePreviewVisual(uint entityId) { }

	private void CleanupRangePreviewVisuals(object sender, UnitEventArgs args) { }

	private void CullRangePreviews() { }

	public override void Dispose() { }

	private SparseDataSet<TrackedRangePreview> GetTypePreviewSet(RangeViewTypes type) { }

	private bool IsRangePreviewVisible(Vector3 packagedPreview) { }

	private void OnPlacingPreviewChanged(IUnitPlacementAbility placingPreview) { }

	private void RenderCombinedDecal(RenderGraphContext ctx, TextureHandle dbuffer0) { }

	private void Simulation_FrameUpdatedEvent(object sender, FrameUpdatedEventArgs args) { }

	private void Simulation_GameCreatedEvent(object sender, GameCreatedEventArgs args) { }

	private void Simulation_SimulationShutdown(object sender, SimulationShutdownEventArgs args) { }

	private void TryRemovePreview(uint entityId, RangeViewTypes type) { }

	private override void Uncapped.Systems.IGameplaySystem.Reset(ResetMode resetMode) { }

	private void UnitManager_UnitsInitialized(object sender, UnitEventArgs args) { }

	private void UpdateBlockLabelChange(uint entityId, CachedLabelSet<UnitLabelType> oldLabelSet, CachedLabelSet<UnitLabelType> newLabelSet) { }

	private void UpdateBlockPreviews(IUnitPlacementAbility placingPreview) { }

	private void UpdateEnablePreviews(IUnitPlacementAbility placingPreview) { }

}

