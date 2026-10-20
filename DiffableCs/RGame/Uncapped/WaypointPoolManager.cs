namespace Uncapped;

public class WaypointPoolManager : PoolManager<GameObject, WaypointPool>
{
	private int _maxWaypoints; //Field offset: 0x28

	public WaypointPoolManager(int maxWaypoints) { }

	public WaypointPool PoolByType(WaypointObjectType type) { }

}

