namespace Uncapped;

public class PlaceUnitAbilityCaster : TargetGroundAbilityCaster
{
	private struct BestPositionResult
	{
		public Nullable<Vector2> BestPosition; //Field offset: 0x0
		public Vector2 NearestExpansion; //Field offset: 0xC

	}

	private struct PlacementCircle2
	{
		public Vector2 Center; //Field offset: 0x0
		public float Radius; //Field offset: 0x8

	}

	private static int WireColorPropertyId; //Field offset: 0x0
	private const int SearchWidth = 15; //Field offset: 0x0
	private bool _isActive; //Field offset: 0x68
	private Simulation _simulation; //Field offset: 0x70
	private AnnouncerManager _announcerManager; //Field offset: 0x78
	private SimMap _simMap; //Field offset: 0x80
	private UnitLabelCache _unitLabelCache; //Field offset: 0x88
	private IReadOnlySimFrameComponentBuffers _currentFrame; //Field offset: 0x90
	private UnitSelector _unitSelector; //Field offset: 0x98
	private PoolObject<GameObject> _placeUnitPreviewTracker; //Field offset: 0xA0
	private GameObject _placeUnitPreview; //Field offset: 0xB0
	private List<Renderer> _previewRenderers; //Field offset: 0xB8
	private List<Material> _previewSharedMaterials; //Field offset: 0xC0
	private List<PoolObject`1<Material>> _previewMaterialInstances; //Field offset: 0xC8
	private uint _casterEntity; //Field offset: 0xD0
	private int _currentPrimaryResource; //Field offset: 0xD4
	private int _currentSecondaryResource; //Field offset: 0xD8
	private int _currentAvailableSupply; //Field offset: 0xDC
	private List<Vector2> _searchOffsets; //Field offset: 0xE0
	private bool _forcePrefabPosition; //Field offset: 0xE8
	private List<Vector2> _filteredPlacementPositions; //Field offset: 0xF0
	private List<PlacementCircle2> _potentialPlacementObstacles; //Field offset: 0xF8
	private CasterInputResult _invalidPlacementResult; //Field offset: 0x100
	private SignalRouter _signalRouter; //Field offset: 0x120
	private IGameObjectPool _gameObjectPool; //Field offset: 0x128
	private IMaterialInstancePool _materialInstancePool; //Field offset: 0x130

	private bool HasEnoughPrimaryResource
	{
		private get { } //Length: 162
	}

	private bool HasEnoughResources
	{
		private get { } //Length: 57
	}

	private bool HasEnoughSecondaryResource
	{
		private get { } //Length: 162
	}

	private bool HasEnoughSupply
	{
		private get { } //Length: 178
	}

	private static PlaceUnitAbilityCaster() { }

	public PlaceUnitAbilityCaster(AbilityGroup abilityGroup, ConfirmationWidgetPool confirmationPool, CursorManager cursorProvider, SignalRouter signalRouter, Simulation simulation, UnitManager unitManager, UnitSelector unitSelector, IGameObjectPool gameObjectPool, IMaterialInstancePool materialInstancePool) { }

	[CompilerGenerated]
	internal static int <.ctor>g__Comparer|27_0(Vector2 a, Vector2 b) { }

	public virtual void Activate(bool queueCast, UnitSelectionSet selectionSet, bool contextual, Perspective mapPerspective) { }

	public virtual void Deactivate() { }

	private void DestroyExistingPreview() { }

	private uint FilterByNearestExpansion(Vector2 targetPlacement, EntityConfig placeableConfig, uint castingArmy) { }

	private BestPositionResult FindBestPlacePosition(Vector2 gridLockedCenter, EntityConfig placeableConfig, uint castingArmy) { }

	private bool get_HasEnoughPrimaryResource() { }

	private bool get_HasEnoughResources() { }

	private bool get_HasEnoughSecondaryResource() { }

	private bool get_HasEnoughSupply() { }

	private void PopulateOverlappingUnits(Vector2 targetPlacement, UnitPlacementRules placementRules) { }

	private void PopulateOverlappingWorkers(Vector2 targetPlacement, uint enablingExpansion, UnitPlacementRules placeableRules) { }

	private bool PositionIsVisible(Vector2 flatPosition, out Vector2 closestVisiblePosition) { }

	public virtual CasterInputResult ProcessMapInput(UnitSelectionSet selectionSet, Vector3 mapPosition, bool previewOnly) { }

	private uint SearchForNearestExpansion(Vector2 targetPlacement, uint castingArmy, bool skipInactive, out float nearestDistanceSq, out Vector2 nearestExpansionFlatPosition) { }

	private void Simulation_FrameUpdated(object sender, FrameUpdatedEventArgs args) { }

	private bool TryResolveUnitPlacementAbility(AbilityConfig abilityConfig, out IUnitPlacementAbility placementAbility) { }

	public virtual void Update() { }

	private bool ValidateAndLockGridPosition(ref Vector3 mouseHitPosition) { }

}

