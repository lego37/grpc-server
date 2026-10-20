namespace Uncapped;

public interface ICastPositionResolver
{

	public Nullable<Vector3> ResolveCastPosition(Simulation simulation, MapSystem mapSystem, Vector3 mapInputPosition) { }

}

