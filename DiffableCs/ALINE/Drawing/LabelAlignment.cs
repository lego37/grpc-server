namespace Drawing;

public struct LabelAlignment
{
	public static readonly LabelAlignment TopLeft; //Field offset: 0x0
	public static readonly LabelAlignment MiddleLeft; //Field offset: 0x10
	public static readonly LabelAlignment BottomLeft; //Field offset: 0x20
	public static readonly LabelAlignment BottomCenter; //Field offset: 0x30
	public static readonly LabelAlignment BottomRight; //Field offset: 0x40
	public static readonly LabelAlignment MiddleRight; //Field offset: 0x50
	public static readonly LabelAlignment TopRight; //Field offset: 0x60
	public static readonly LabelAlignment TopCenter; //Field offset: 0x70
	public static readonly LabelAlignment Center; //Field offset: 0x80
	public float2 relativePivot; //Field offset: 0x0
	public float2 pixelOffset; //Field offset: 0x8

	private static LabelAlignment() { }

}

