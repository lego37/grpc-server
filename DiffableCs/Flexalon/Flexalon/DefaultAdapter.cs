namespace Flexalon;

internal class DefaultAdapter : Adapter
{
	private InternalAdapter _adapter; //Field offset: 0x10

	public DefaultAdapter(GameObject gameObject) { }

	public bool CheckComponent(GameObject gameObject) { }

	public void CreateAdapter(GameObject gameObject) { }

	public override Bounds Measure(FlexalonNode node, Vector3 size, Vector3 min, Vector3 max) { }

	public override bool TryGetRectSize(FlexalonNode node, out Vector2 rectSize) { }

	public override bool TryGetScale(FlexalonNode node, out Vector3 scale) { }

}

