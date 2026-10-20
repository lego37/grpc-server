namespace UnityEngine.UI.Extensions;

[AddComponentMenu("UI/Extensions/Primitives/UILineRendererFIFO")]
[RequireComponent(typeof(RectTransform))]
public class UILineRendererFIFO : UIPrimitiveBase
{
	private static readonly Vector2[] middleUvs; //Field offset: 0x0
	private List<Vector2> addedPoints; //Field offset: 0x108
	private bool needsResize; //Field offset: 0x110
	[SerializeField]
	[Tooltip("Thickness of the line")]
	private float lineThickness; //Field offset: 0x114
	[SerializeField]
	[Tooltip("Points to draw lines between\n Can be improved using the Resolution Option")]
	private List<Vector2> points; //Field offset: 0x118
	[SerializeField]
	[Tooltip("Segments to be drawn\n This is a list of arrays of points")]
	private List<UIVertex[]> segments; //Field offset: 0x120

	public float LineThickness
	{
		 get { } //Length: 9
		 set { } //Length: 25
	}

	public List<Vector2> Points
	{
		 get { } //Length: 8
		 set { } //Length: 102
	}

	private static UILineRendererFIFO() { }

	public UILineRendererFIFO() { }

	public void AddPoint(Vector2 point) { }

	public void ClearPoints() { }

	private UIVertex[] CreateLineSegment(Vector2 start, Vector2 end, UIVertex[] previousVert = null) { }

	public float get_LineThickness() { }

	public List<Vector2> get_Points() { }

	protected virtual void OnPopulateMesh(VertexHelper vertexHelper) { }

	private void PopulateMesh(List<Vector2> pointsToDraw, VertexHelper vertexHelper) { }

	public void RemovePoint() { }

	public void Resize() { }

	public void set_LineThickness(float value) { }

	public void set_Points(List<Vector2> value) { }

}

