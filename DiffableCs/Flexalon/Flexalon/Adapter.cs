namespace Flexalon;

public interface Adapter
{

	public Bounds Measure(FlexalonNode node, Vector3 size, Vector3 min, Vector3 max) { }

	public bool TryGetRectSize(FlexalonNode node, out Vector2 rectSize) { }

	public bool TryGetScale(FlexalonNode node, out Vector3 scale) { }

}

