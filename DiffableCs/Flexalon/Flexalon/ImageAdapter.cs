namespace Flexalon;

internal class ImageAdapter : InternalAdapter, Adapter
{
	private Image _image; //Field offset: 0x10
	private Vector2 _lastImageSize; //Field offset: 0x18
	private bool _lastPreserveAspect; //Field offset: 0x20
	private RectTransformAdapter _rectTransformAdapter; //Field offset: 0x28

	public ImageAdapter(Image image) { }

	public override bool IsValid() { }

	public override Bounds Measure(FlexalonNode node, Vector3 size, Vector3 min, Vector3 max) { }

	public override bool SizeChanged() { }

	public override bool TryGetRectSize(FlexalonNode node, out Vector2 rectSize) { }

	public override bool TryGetScale(FlexalonNode node, out Vector3 scale) { }

}

