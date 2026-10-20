namespace Flexalon;

internal class ColliderAdapter : InternalAdapter, Adapter
{
	private Collider _collider; //Field offset: 0x10
	private Bounds _lastBounds; //Field offset: 0x18

	public ColliderAdapter(Collider collider) { }

	public Bounds GetBounds() { }

	public override bool IsValid() { }

	public override Bounds Measure(FlexalonNode node, Vector3 size, Vector3 min, Vector3 max) { }

	public override bool SizeChanged() { }

	public override bool TryGetRectSize(FlexalonNode node, out Vector2 rectSize) { }

	public override bool TryGetScale(FlexalonNode node, out Vector3 scale) { }

}

