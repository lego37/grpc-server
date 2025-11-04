namespace Flexalon;

internal class MeshRendererAdapter : InternalAdapter, Adapter
{
	private MeshRenderer _renderer; //Field offset: 0x10
	private MeshFilter _meshFilter; //Field offset: 0x18
	private Bounds _lastRendererBounds; //Field offset: 0x20

	public MeshRendererAdapter(MeshRenderer renderer, MeshFilter meshFilter) { }

	public override bool IsValid() { }

	public override Bounds Measure(FlexalonNode node, Vector3 size, Vector3 min, Vector3 max) { }

	public override bool SizeChanged() { }

	public override bool TryGetRectSize(FlexalonNode node, out Vector2 rectSize) { }

	public override bool TryGetScale(FlexalonNode node, out Vector3 scale) { }

}

