namespace Uncapped;

public class MinimapFootprint : IDisposable
{
	public Vector2 LocationOnMinimap; //Field offset: 0x10
	public float IconSize; //Field offset: 0x18
	public Color OriginalColor; //Field offset: 0x1C
	public Color SelectedColor; //Field offset: 0x2C
	public bool IsSelected; //Field offset: 0x3C
	public bool IsHit; //Field offset: 0x3D
	public bool IsBlinking; //Field offset: 0x3E
	public int CurrentBlink; //Field offset: 0x40
	public int MaxBlink; //Field offset: 0x44
	public float BlinkDuration; //Field offset: 0x48
	public float NextBlinkTime; //Field offset: 0x4C
	public MinimapElementComponent UIElement; //Field offset: 0x50

	public MinimapFootprint() { }

	private override void System.IDisposable.Dispose() { }

}

