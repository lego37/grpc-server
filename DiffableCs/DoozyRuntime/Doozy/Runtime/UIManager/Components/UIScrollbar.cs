namespace Doozy.Runtime.UIManager.Components;

[AddComponentMenu("UI/Components/UIScrollbar")]
[RequireComponent(typeof(RectTransform))]
[SelectionBase]
public class UIScrollbar : UISelectable, IBeginDragHandler, IEventSystemHandler, IDragHandler, IInitializePotentialDragHandler
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Func<UIScrollbar, Boolean> <>9__13_0; //Field offset: 0x8

		private static <>c() { }

		public <>c() { }

		internal bool <get_availableScrollbars>b__13_0(UIScrollbar item) { }

	}

	[CompilerGenerated]
	private sealed class <ClickRepeat>d__70 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public UIScrollbar <>4__this; //Field offset: 0x20
		public Vector2 screenPosition; //Field offset: 0x28
		public Camera sourceCamera; //Field offset: 0x30

		private override object System.Collections.Generic.IEnumerator<System.Object>.Current
		{
			[DebuggerHidden]
			private get { } //Length: 5
		}

		private override object System.Collections.IEnumerator.Current
		{
			[DebuggerHidden]
			private get { } //Length: 5
		}

		[DebuggerHidden]
		public <ClickRepeat>d__70(int <>1__state) { }

		private override bool MoveNext() { }

		[DebuggerHidden]
		private override object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

		[DebuggerHidden]
		private override object System.Collections.IEnumerator.get_Current() { }

		[DebuggerHidden]
		private override void System.Collections.IEnumerator.Reset() { }

		[DebuggerHidden]
		private override void System.IDisposable.Dispose() { }

	}

	public const float k_MINValue = 0; //Field offset: 0x0
	public const float k_MAXValue = 1; //Field offset: 0x0
	public const int k_MINNumberOfSteps = 0; //Field offset: 0x0
	public const int k_MAXNumberOfSteps = 20; //Field offset: 0x0
	[CompilerGenerated]
	private static HashSet<UIScrollbar> <database>k__BackingField; //Field offset: 0x0
	[ClearOnReload]
	private static SignalStream s_stream; //Field offset: 0x8
	public FloatEvent OnValueChangedCallback; //Field offset: 0x1A0
	[SerializeField]
	private RectTransform HandleRect; //Field offset: 0x1A8
	[SerializeField]
	private SlideDirection Direction; //Field offset: 0x1B0
	[SerializeField]
	protected float Value; //Field offset: 0x1B4
	[SerializeField]
	private float Size; //Field offset: 0x1B8
	[Range(0, 11)]
	[SerializeField]
	private int NumberOfSteps; //Field offset: 0x1BC
	private RectTransform m_ContainerRect; //Field offset: 0x1C0
	private Vector2 m_Offset; //Field offset: 0x1C8
	private DrivenRectTransformTracker m_Tracker; //Field offset: 0x1D0
	private Coroutine m_PointerDownRepeat; //Field offset: 0x1D8
	private bool m_IsPointerDownAndNotDragging; //Field offset: 0x1E0
	private bool m_DelayedUpdateVisuals; //Field offset: 0x1E1

	public static IEnumerable<UIScrollbar> availableScrollbars
	{
		 get { } //Length: 461
	}

	private Axis axis
	{
		private get { } //Length: 112
	}

	public private static HashSet<UIScrollbar> database
	{
		[CompilerGenerated]
		 get { } //Length: 83
		[CompilerGenerated]
		private set { } //Length: 167
	}

	public SlideDirection direction
	{
		 get { } //Length: 7
		 set { } //Length: 13
	}

	public RectTransform handleRect
	{
		 get { } //Length: 8
		 set { } //Length: 399
	}

	public bool isSelected
	{
		 get { } //Length: 434
	}

	public int numberOfSteps
	{
		 get { } //Length: 7
		 set { } //Length: 42
	}

	private bool reverseValue
	{
		private get { } //Length: 19
	}

	public virtual SelectableType selectableType
	{
		 get { } //Length: 3
	}

	public float size
	{
		 get { } //Length: 9
		 set { } //Length: 44
	}

	private float stepSize
	{
		private get { } //Length: 42
	}

	public static SignalStream stream
	{
		 get { } //Length: 334
	}

	public override float value
	{
		 get { } //Length: 80
		 set { } //Length: 11
	}

	private static UIScrollbar() { }

	private UIScrollbar() { }

	protected virtual void Awake() { }

	[IteratorStateMachine(typeof(<ClickRepeat>d__70))]
	protected IEnumerator ClickRepeat(Vector2 screenPosition, Camera sourceCamera) { }

	protected IEnumerator ClickRepeat(PointerEventData eventData) { }

	private void DoUpdateDrag(Vector2 handleCorner, float remainingSize) { }

	public virtual Selectable FindSelectableOnDown() { }

	public virtual Selectable FindSelectableOnLeft() { }

	public virtual Selectable FindSelectableOnRight() { }

	public virtual Selectable FindSelectableOnUp() { }

	public static IEnumerable<UIScrollbar> get_availableScrollbars() { }

	private Axis get_axis() { }

	[CompilerGenerated]
	public static HashSet<UIScrollbar> get_database() { }

	public SlideDirection get_direction() { }

	public RectTransform get_handleRect() { }

	public bool get_isSelected() { }

	public int get_numberOfSteps() { }

	private bool get_reverseValue() { }

	public virtual SelectableType get_selectableType() { }

	public float get_size() { }

	private float get_stepSize() { }

	public static SignalStream get_stream() { }

	public override float get_value() { }

	private bool MayDrag(PointerEventData eventData) { }

	public override void OnBeginDrag(PointerEventData eventData) { }

	protected virtual void OnDestroy() { }

	protected virtual void OnDisable() { }

	public override void OnDrag(PointerEventData eventData) { }

	protected virtual void OnEnable() { }

	public override void OnInitializePotentialDrag(PointerEventData eventData) { }

	public virtual void OnMove(AxisEventData eventData) { }

	public virtual void OnPointerDown(PointerEventData eventData) { }

	public virtual void OnPointerUp(PointerEventData eventData) { }

	protected virtual void OnRectTransformDimensionsChange() { }

	[ExecuteOnReload]
	private static void OnReload() { }

	public virtual void Rebuild(CanvasUpdate executing) { }

	private void Set(float input, bool sendCallback = true) { }

	[CompilerGenerated]
	private static void set_database(HashSet<UIScrollbar> value) { }

	public void set_direction(SlideDirection value) { }

	public void set_handleRect(RectTransform value) { }

	public void set_numberOfSteps(int value) { }

	public void set_size(float value) { }

	public override void set_value(float value) { }

	public void SetDirection(SlideDirection slideDirection, bool includeRectLayouts) { }

	public override void SetValueWithoutNotify(float input) { }

	private void Update() { }

	private void UpdateCachedReferences() { }

	private void UpdateDrag(PointerEventData eventData) { }

	public void UpdateVisuals() { }

}

