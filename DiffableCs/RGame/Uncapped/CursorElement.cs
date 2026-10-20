namespace Uncapped;

public class CursorElement : IntegerElement<CursorElement, CursorTable>
{
	public Texture2D Cursor; //Field offset: 0x18
	public Vector2 HotSpot; //Field offset: 0x20

	public CursorElement() { }

	public Vector2 GetHotspotInPixels() { }

	public virtual string GetName() { }

}

