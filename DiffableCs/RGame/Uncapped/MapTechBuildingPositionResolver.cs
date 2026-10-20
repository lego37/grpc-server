namespace Uncapped;

public class MapTechBuildingPositionResolver : ICastPositionResolver
{
	[SerializeField]
	private TechBuilding _techBuilding; //Field offset: 0x10

	public MapTechBuildingPositionResolver() { }

	private override Nullable<Vector3> Uncapped.ICastPositionResolver.ResolveCastPosition(Simulation simulation, MapSystem mapSystem, Vector3 inputPosition) { }

}

