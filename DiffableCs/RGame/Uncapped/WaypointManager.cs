namespace Uncapped;

[RequireComponent(typeof(UnitSelector))]
public class WaypointManager : MonoBehaviour
{
	private static readonly Vector3 OffsetY; //Field offset: 0x0
	private static int UVScaleID; //Field offset: 0xC
	[FormerlySerializedAs("MaxWaypoints")]
	[SerializeField]
	private int _maxWaypoints; //Field offset: 0x20
	[FormerlySerializedAs("waypointMarkerPrefab")]
	[SerializeField]
	private GameObject _waypointMarkerPrefab; //Field offset: 0x28
	[FormerlySerializedAs("waypointPathPrefab")]
	[SerializeField]
	private GameObject _waypointPathPrefab; //Field offset: 0x30
	private Dictionary<Vector3, PoolObject`1<GameObject>> _activeWaypointMarkers; //Field offset: 0x38
	private Dictionary<ValueTuple`2<Vector3, Vector3>, PoolObject`1<GameObject>> _activeWaypointPaths; //Field offset: 0x40
	private EntityIdSet _targetedUnits; //Field offset: 0x48
	private bool _alreadyTriggeredWayPointLog; //Field offset: 0x50
	private MapManager _mapManager; //Field offset: 0x58
	private Simulation _simulation; //Field offset: 0x60
	private WaypointPoolManager _waypointPoolManager; //Field offset: 0x68

	public EntityIdSet TargetedUnits
	{
		 get { } //Length: 5
	}

	private static WaypointManager() { }

	public WaypointManager() { }

	public EntityIdSet get_TargetedUnits() { }

	private static float GetTargetWaypointScale(Unit targetUnit) { }

	public void Init(IGameDependenciesProvider gameDeps) { }

	private PoolObject<GameObject> PlaceWaypoint(Vector3 worldPosition, ConfirmationColor confirmationColor) { }

	private PoolObject<GameObject> PlaceWaypointPath(ValueTuple<Vector3, Vector3> pathData, ConfirmationColor confirmationColor) { }

	internal void ReleaseAll() { }

	internal void UpdateWaypoints(UnitSelectionSet selectedEntities, IReadOnlySimFrameComponentBuffers currentFrame, IReadOnlyUnitSet activeUnits) { }

}

