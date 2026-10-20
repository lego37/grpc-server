namespace Uncapped;

public class SimMap
{
	private MapFrame _mapData; //Field offset: 0x10

	public float CellSize
	{
		 get { } //Length: 204
	}

	public SimMap(Byte[] buffer) { }

	public Vector2 ClosestContainedPositionTo(Vector2 position) { }

	public float get_CellSize() { }

	public Vector2 GetClosestCellCenterTo(Vector2 position) { }

	public bool PositionRadiusWithinBounds(Vector2 position, float radius) { }

}

