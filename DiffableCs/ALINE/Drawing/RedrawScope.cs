namespace Drawing;

public struct RedrawScope
{
	private static int idCounter; //Field offset: 0x0
	internal DrawingData gizmos; //Field offset: 0x0
	internal int id; //Field offset: 0x8

	private static RedrawScope() { }

	public RedrawScope(DrawingData gizmos) { }

	public void Draw() { }

}

