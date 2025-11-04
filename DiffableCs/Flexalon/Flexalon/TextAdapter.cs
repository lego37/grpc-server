namespace Flexalon;

internal class TextAdapter : InternalAdapter, Adapter
{
	private TMP_Text _text; //Field offset: 0x10
	private string _lastFont; //Field offset: 0x18
	private FontWeight _lastFontWeight; //Field offset: 0x20
	private float _lastFontSize; //Field offset: 0x24
	private FontStyles _lastFontStyle; //Field offset: 0x28
	private string _lastText; //Field offset: 0x30

	public TextAdapter(TMP_Text text) { }

	public override bool IsValid() { }

	public override Bounds Measure(FlexalonNode node, Vector3 size, Vector3 min, Vector3 max) { }

	public override bool SizeChanged() { }

	public override bool TryGetRectSize(FlexalonNode node, out Vector2 rectSize) { }

	public override bool TryGetScale(FlexalonNode node, out Vector3 scale) { }

}

