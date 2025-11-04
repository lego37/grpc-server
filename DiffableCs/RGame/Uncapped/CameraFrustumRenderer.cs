namespace Uncapped;

public class CameraFrustumRenderer : Graphic
{
	public Vector3 BottomLeft; //Field offset: 0xA8
	public Vector3 BottomRight; //Field offset: 0xB4
	public Vector3 TopLeft; //Field offset: 0xC0
	public Vector3 TopRight; //Field offset: 0xCC
	public Color FrustumColor; //Field offset: 0xD8
	public float Thickness; //Field offset: 0xE8

	public CameraFrustumRenderer() { }

	protected virtual void OnPopulateMesh(VertexHelper vh) { }

	public void SetDirty() { }

}

