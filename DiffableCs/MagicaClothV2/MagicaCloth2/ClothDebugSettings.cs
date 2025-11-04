namespace MagicaCloth2;

public class ClothDebugSettings
{
	internal enum DebugAxis
	{
		None = 0,
		Normal = 1,
		All = 2,
	}

	public bool enable; //Field offset: 0x10
	public bool ztest; //Field offset: 0x11
	public bool position; //Field offset: 0x12
	public DebugAxis axis; //Field offset: 0x14
	public bool shape; //Field offset: 0x18
	public bool baseLine; //Field offset: 0x19
	public bool depth; //Field offset: 0x1A
	public bool collider; //Field offset: 0x1B
	public bool animatedPosition; //Field offset: 0x1C
	public DebugAxis animatedAxis; //Field offset: 0x20
	public bool animatedShape; //Field offset: 0x24

	public ClothDebugSettings() { }

	public bool CheckParticleDrawing(int index) { }

	public bool CheckRadiusDrawing() { }

	public bool CheckTriangleDrawing(int index) { }

	public float GetInertiaCenterRadius() { }

	public float GetLineSize() { }

	public float GetPointSize() { }

	public bool IsReferOldPos() { }

}

