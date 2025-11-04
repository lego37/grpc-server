namespace Flexalon;

internal class Collider2DAdapter : InternalAdapter, Adapter
{
	private Collider2D _collider; //Field offset: 0x10
	private Bounds _lastBounds; //Field offset: 0x18

	public Collider2DAdapter(Collider2D collider) { }

	public Bounds GetBounds() { }

	public override bool IsValid() { }

	public override Bounds Measure(FlexalonNode node, Vector3 size, Vector3 min, Vector3 max) { }

	public override bool SizeChanged() { }

	public override bool TryGetRectSize(FlexalonNode node, out Vector2 rectSize) { }

	public override bool TryGetScale(FlexalonNode node, out Vector3 scale) { }

}

