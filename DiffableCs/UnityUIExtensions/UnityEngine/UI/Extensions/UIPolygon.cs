namespace UnityEngine.UI.Extensions;

[AddComponentMenu("UI/Extensions/Primitives/UI Polygon")]
public class UIPolygon : UIPrimitiveBase
{
	public bool fill; //Field offset: 0x108
	public float thickness; //Field offset: 0x10C
	[Range(3, 360)]
	public int sides; //Field offset: 0x110
	[Range(0, 360)]
	public float rotation; //Field offset: 0x114
	[Range(0, 1)]
	public Single[] VerticesDistances; //Field offset: 0x118
	private float size; //Field offset: 0x120

	public UIPolygon() { }

	public void DrawPolygon(int _sides) { }

	public void DrawPolygon(int _sides, Single[] _VerticesDistances) { }

	public void DrawPolygon(int _sides, Single[] _VerticesDistances, float _rotation) { }

	protected virtual void OnPopulateMesh(VertexHelper vh) { }

	private void Update() { }

}

