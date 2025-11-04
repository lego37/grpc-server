namespace Uncapped;

public class WaypointPoolAllocator : IPoolAllocator<WaypointPool>
{
	[CompilerGenerated]
	private IGameDependenciesProvider <Dependencies>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private GameObject <WaypointMarkerPrefab>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private GameObject <WaypointPathPrefab>k__BackingField; //Field offset: 0x20

	public IGameDependenciesProvider Dependencies
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 82
	}

	public GameObject WaypointMarkerPrefab
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 82
	}

	public GameObject WaypointPathPrefab
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 82
	}

	public WaypointPoolAllocator() { }

	[CompilerGenerated]
	public IGameDependenciesProvider get_Dependencies() { }

	[CompilerGenerated]
	public GameObject get_WaypointMarkerPrefab() { }

	[CompilerGenerated]
	public GameObject get_WaypointPathPrefab() { }

	[CompilerGenerated]
	public void set_Dependencies(IGameDependenciesProvider value) { }

	[CompilerGenerated]
	public void set_WaypointMarkerPrefab(GameObject value) { }

	[CompilerGenerated]
	public void set_WaypointPathPrefab(GameObject value) { }

	private override WaypointPool Uncapped.IPoolAllocator<Uncapped.WaypointPool>.Allocate(string poolName) { }

}

