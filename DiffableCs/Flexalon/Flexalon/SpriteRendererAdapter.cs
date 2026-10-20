namespace Flexalon;

internal class SpriteRendererAdapter : InternalAdapter, Adapter
{
	private SpriteRenderer _renderer; //Field offset: 0x10
	private Bounds _lastRendererBounds; //Field offset: 0x18

	public SpriteRendererAdapter(SpriteRenderer renderer) { }

	private Bounds GetBounds() { }

	public override bool IsValid() { }

	public override Bounds Measure(FlexalonNode node, Vector3 size, Vector3 min, Vector3 max) { }

	public override bool SizeChanged() { }

	public override bool TryGetRectSize(FlexalonNode node, out Vector2 rectSize) { }

	public override bool TryGetScale(FlexalonNode node, out Vector3 scale) { }

}

