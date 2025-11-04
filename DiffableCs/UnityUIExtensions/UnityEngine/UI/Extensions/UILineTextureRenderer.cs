namespace UnityEngine.UI.Extensions;

[AddComponentMenu("UI/Extensions/Primitives/UILineTextureRenderer")]
public class UILineTextureRenderer : UIPrimitiveBase
{
	[SerializeField]
	private Rect m_UVRect; //Field offset: 0x108
	[SerializeField]
	private Vector2[] m_points; //Field offset: 0x118
	public float LineThickness; //Field offset: 0x120
	public bool UseMargins; //Field offset: 0x124
	public Vector2 Margin; //Field offset: 0x128
	public bool relativeSize; //Field offset: 0x130

	public Vector2[] Points
	{
		 get { } //Length: 8
		 set { } //Length: 102
	}

	public Rect uvRect
	{
		 get { } //Length: 14
		 set { } //Length: 104
	}

	public UILineTextureRenderer() { }

	public Vector2[] get_Points() { }

	public Rect get_uvRect() { }

	protected virtual void OnPopulateMesh(VertexHelper vh) { }

	public Vector3 RotatePointAroundPivot(Vector3 point, Vector3 pivot, Vector3 angles) { }

	public void set_Points(Vector2[] value) { }

	public void set_uvRect(Rect value) { }

}

