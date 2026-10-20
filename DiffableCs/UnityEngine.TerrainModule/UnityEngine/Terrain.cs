namespace UnityEngine;

[NativeHeader("Runtime/Interfaces/ITerrainManager.h")]
[NativeHeader("Modules/Terrain/Public/Terrain.h")]
[NativeHeader("TerrainScriptingClasses.h")]
[StaticAccessor("GetITerrainManager()", StaticAccessorType::Arrow (1))]
[UsedByNativeCode]
public sealed class Terrain : Behaviour
{

	[NativeProperty("ActiveTerrainsScriptingArray")]
	public static Terrain[] activeTerrains
	{
		 get { } //Length: 69
	}

	public bool allowAutoConnect
	{
		 get { } //Length: 78
	}

	public int groupingID
	{
		 get { } //Length: 78
	}

	public TerrainData terrainData
	{
		 get { } //Length: 78
	}

	public Terrain() { }

	public static Terrain[] get_activeTerrains() { }

	public bool get_allowAutoConnect() { }

	public int get_groupingID() { }

	public TerrainData get_terrainData() { }

	public static void GetActiveTerrains(List<Terrain> terrainList) { }

	private static void Internal_FillActiveTerrainList(object terrainList) { }

	public void SetKeepUnusedCameraRenderingResources(int cameraInstanceID, bool keepUnused) { }

	public void SetNeighbors(Terrain left, Terrain top, Terrain right, Terrain bottom) { }

}

