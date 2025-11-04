namespace Flexalon;

internal class RectTransformAdapter : InternalAdapter, Adapter
{
	private RectTransform _rectTransform; //Field offset: 0x10

	public RectTransformAdapter(RectTransform rectTransform) { }

	public override bool IsValid() { }

	public override Bounds Measure(FlexalonNode node, Vector3 size, Vector3 min, Vector3 max) { }

	public override bool SizeChanged() { }

	public override bool TryGetRectSize(FlexalonNode node, out Vector2 rectSize) { }

	public override bool TryGetScale(FlexalonNode node, out Vector3 scale) { }

}

