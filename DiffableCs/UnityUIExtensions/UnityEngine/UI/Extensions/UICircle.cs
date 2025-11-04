namespace UnityEngine.UI.Extensions;

[AddComponentMenu("UI/Extensions/Primitives/UI Circle")]
public class UICircle : UIPrimitiveBase
{
	[Tooltip("The Arc Invert property will invert the construction of the Arc.")]
	public bool ArcInvert; //Field offset: 0x108
	[Range(0, 1)]
	[Tooltip("The Arc property is a percentage of the entire circumference of the circle.")]
	public float Arc; //Field offset: 0x10C
	[Range(0, 1000)]
	[Tooltip("The Arc Steps property defines the number of segments that the Arc will be divided into.")]
	public int ArcSteps; //Field offset: 0x110
	[Range(0, 360)]
	[Tooltip("The Arc Rotation property permits adjusting the geometry orientation around the Z axis.")]
	public int ArcRotation; //Field offset: 0x114
	[Range(0, 1)]
	[Tooltip("The Progress property allows the primitive to be used as a progression indicator.")]
	public float Progress; //Field offset: 0x118
	private float _progress; //Field offset: 0x11C
	public Color ProgressColor; //Field offset: 0x120
	public bool Fill; //Field offset: 0x130
	public float Thickness; //Field offset: 0x134
	public int Padding; //Field offset: 0x138
	private List<Int32> indices; //Field offset: 0x140
	private List<UIVertex> vertices; //Field offset: 0x148
	private Vector2 uvCenter; //Field offset: 0x150

	public UICircle() { }

	protected virtual void OnPopulateMesh(VertexHelper vh) { }

	public void SetArc(float arc) { }

	public void SetArcRotation(int rotation) { }

	public void SetArcSteps(int steps) { }

	public void SetBaseColor(Color color) { }

	public void SetFill(bool fill) { }

	public void SetInvertArc(bool invert) { }

	public void SetPadding(int padding) { }

	public void SetProgress(float progress) { }

	public void SetProgressColor(Color color) { }

	public void SetThickness(int thickness) { }

	public void UpdateBaseAlpha(float value) { }

	public void UpdateProgressAlpha(float value) { }

}

