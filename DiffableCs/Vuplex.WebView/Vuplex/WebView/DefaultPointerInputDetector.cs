namespace Vuplex.WebView;

[HelpURL("https://developer.vuplex.com/webview/IPointerInputDetector")]
public class DefaultPointerInputDetector : MonoBehaviour, IPointerInputDetector, IBeginDragHandler, IEventSystemHandler, IDragHandler, IPointerClickHandler, IPointerDownHandler, IPointerEnterHandler, IPointerExitHandler, IPointerMoveHandler, IPointerUpHandler, IScrollHandler
{
	[CompilerGenerated]
	private EventHandler<EventArgs`1<Vector2>> BeganDrag; //Field offset: 0x20
	[CompilerGenerated]
	private EventHandler<EventArgs`1<Vector2>> Dragged; //Field offset: 0x28
	[CompilerGenerated]
	private EventHandler<PointerEventArgs> PointerDown; //Field offset: 0x30
	[CompilerGenerated]
	private EventHandler PointerEntered; //Field offset: 0x38
	[CompilerGenerated]
	private EventHandler<EventArgs`1<Vector2>> PointerExited; //Field offset: 0x40
	[CompilerGenerated]
	private EventHandler<EventArgs`1<Vector2>> PointerMoved; //Field offset: 0x48
	[CompilerGenerated]
	private EventHandler<PointerEventArgs> PointerUp; //Field offset: 0x50
	[CompilerGenerated]
	private EventHandler<ScrolledEventArgs> Scrolled; //Field offset: 0x58
	[CompilerGenerated]
	private bool <PointerMovedEnabled>k__BackingField; //Field offset: 0x60
	private int _clickCount; //Field offset: 0x64
	private DateTime _lastPointerDownDateTime; //Field offset: 0x68
	private bool _isHovering; //Field offset: 0x70
	private Vector2 _previousPointerMovedPoint; //Field offset: 0x74

	public override event EventHandler<EventArgs`1<Vector2>> BeganDrag
	{
		[CompilerGenerated]
		 add { } //Length: 358
		[CompilerGenerated]
		 remove { } //Length: 358
	}

	public override event EventHandler<EventArgs`1<Vector2>> Dragged
	{
		[CompilerGenerated]
		 add { } //Length: 358
		[CompilerGenerated]
		 remove { } //Length: 358
	}

	public override event EventHandler<PointerEventArgs> PointerDown
	{
		[CompilerGenerated]
		 add { } //Length: 358
		[CompilerGenerated]
		 remove { } //Length: 358
	}

	public override event EventHandler PointerEntered
	{
		[CompilerGenerated]
		 add { } //Length: 235
		[CompilerGenerated]
		 remove { } //Length: 235
	}

	public override event EventHandler<EventArgs`1<Vector2>> PointerExited
	{
		[CompilerGenerated]
		 add { } //Length: 358
		[CompilerGenerated]
		 remove { } //Length: 358
	}

	public override event EventHandler<EventArgs`1<Vector2>> PointerMoved
	{
		[CompilerGenerated]
		 add { } //Length: 358
		[CompilerGenerated]
		 remove { } //Length: 358
	}

	public override event EventHandler<PointerEventArgs> PointerUp
	{
		[CompilerGenerated]
		 add { } //Length: 358
		[CompilerGenerated]
		 remove { } //Length: 358
	}

	public override event EventHandler<ScrolledEventArgs> Scrolled
	{
		[CompilerGenerated]
		 add { } //Length: 358
		[CompilerGenerated]
		 remove { } //Length: 358
	}

	public override bool PointerMovedEnabled
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 4
	}

	private EventArgs<Vector2> _convertToEventArgs(Vector3 worldPosition) { }

	private EventArgs<Vector2> _convertToEventArgs(PointerEventData pointerEventData) { }

	protected override Vector2 _convertToNormalizedPoint(PointerEventData pointerEventData) { }

	protected override Vector2 _convertToNormalizedPoint(Vector3 worldPosition) { }

	private PointerEventArgs _convertToPointerEventArgs(PointerEventData eventData) { }

	private PointerEventData _getLastPointerEventData() { }

	protected override bool _positionIsZero(PointerEventData eventData) { }

	private void _processLegacyPointerMoveHandler() { }

	protected void _raiseBeganDragEvent(EventArgs<Vector2> eventArgs) { }

	protected void _raiseDraggedEvent(EventArgs<Vector2> eventArgs) { }

	protected void _raisePointerDownEvent(PointerEventArgs eventArgs) { }

	protected void _raisePointerEnteredEvent(EventArgs eventArgs) { }

	protected void _raisePointerExitedEvent(EventArgs<Vector2> eventArgs) { }

	protected void _raisePointerMovedEvent(EventArgs<Vector2> eventArgs) { }

	protected void _raisePointerUpEvent(PointerEventArgs eventArgs) { }

	protected void _raiseScrolledEvent(ScrolledEventArgs eventArgs) { }

	public DefaultPointerInputDetector() { }

	[CompilerGenerated]
	public override void add_BeganDrag(EventHandler<EventArgs`1<Vector2>> value) { }

	[CompilerGenerated]
	public override void add_Dragged(EventHandler<EventArgs`1<Vector2>> value) { }

	[CompilerGenerated]
	public override void add_PointerDown(EventHandler<PointerEventArgs> value) { }

	[CompilerGenerated]
	public override void add_PointerEntered(EventHandler value) { }

	[CompilerGenerated]
	public override void add_PointerExited(EventHandler<EventArgs`1<Vector2>> value) { }

	[CompilerGenerated]
	public override void add_PointerMoved(EventHandler<EventArgs`1<Vector2>> value) { }

	[CompilerGenerated]
	public override void add_PointerUp(EventHandler<PointerEventArgs> value) { }

	[CompilerGenerated]
	public override void add_Scrolled(EventHandler<ScrolledEventArgs> value) { }

	[CompilerGenerated]
	public override bool get_PointerMovedEnabled() { }

	public override void OnBeginDrag(PointerEventData eventData) { }

	public override void OnDrag(PointerEventData eventData) { }

	public override void OnPointerClick(PointerEventData eventData) { }

	public override void OnPointerDown(PointerEventData eventData) { }

	public override void OnPointerEnter(PointerEventData eventData) { }

	public override void OnPointerExit(PointerEventData eventData) { }

	public override void OnPointerMove(PointerEventData eventData) { }

	public override void OnPointerUp(PointerEventData eventData) { }

	public override void OnScroll(PointerEventData eventData) { }

	[CompilerGenerated]
	public override void remove_BeganDrag(EventHandler<EventArgs`1<Vector2>> value) { }

	[CompilerGenerated]
	public override void remove_Dragged(EventHandler<EventArgs`1<Vector2>> value) { }

	[CompilerGenerated]
	public override void remove_PointerDown(EventHandler<PointerEventArgs> value) { }

	[CompilerGenerated]
	public override void remove_PointerEntered(EventHandler value) { }

	[CompilerGenerated]
	public override void remove_PointerExited(EventHandler<EventArgs`1<Vector2>> value) { }

	[CompilerGenerated]
	public override void remove_PointerMoved(EventHandler<EventArgs`1<Vector2>> value) { }

	[CompilerGenerated]
	public override void remove_PointerUp(EventHandler<PointerEventArgs> value) { }

	[CompilerGenerated]
	public override void remove_Scrolled(EventHandler<ScrolledEventArgs> value) { }

	[CompilerGenerated]
	public override void set_PointerMovedEnabled(bool value) { }

	protected override void Update() { }

}

