namespace Flexalon;

internal class CanvasAdapter : InternalAdapter, Adapter
{
	private Canvas _canvas; //Field offset: 0x10
	private RenderMode _lastRenderMode; //Field offset: 0x18
	private float _lastScaleFactor; //Field offset: 0x1C
	private RectTransformAdapter _rectTransformAdapter; //Field offset: 0x20

	public CanvasAdapter(Canvas canvas) { }

	public override bool IsValid() { }

	public override Bounds Measure(FlexalonNode node, Vector3 size, Vector3 min, Vector3 max) { }

	public override bool SizeChanged() { }

	public override bool TryGetRectSize(FlexalonNode node, out Vector2 rectSize) { }

	public override bool TryGetScale(FlexalonNode node, out Vector3 scale) { }

}

