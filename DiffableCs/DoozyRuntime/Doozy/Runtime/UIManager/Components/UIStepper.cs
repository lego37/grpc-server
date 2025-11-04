namespace Doozy.Runtime.UIManager.Components;

[AddComponentMenu("UI/Components/UI Stepper")]
public class UIStepper : MonoBehaviour, IBeginDragHandler, IEventSystemHandler, IEndDragHandler, IDragHandler
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Func<UIStepper, Boolean> <>9__15_0; //Field offset: 0x8

		private static <>c() { }

		public <>c() { }

		internal bool <get_availableSteppers>b__15_0(UIStepper item) { }

	}

	[CompilerGenerated]
	private sealed class <AutoDecrementValue>d__185 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public UIStepper <>4__this; //Field offset: 0x20
		private float <waitTime>5__2; //Field offset: 0x28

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
		public <AutoDecrementValue>d__185(int <>1__state) { }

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

	[CompilerGenerated]
	private sealed class <AutoIncrementValue>d__178 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public UIStepper <>4__this; //Field offset: 0x20
		private float <waitTime>5__2; //Field offset: 0x28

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
		public <AutoIncrementValue>d__178(int <>1__state) { }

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

	[CompilerGenerated]
	private sealed class <DragDecrementValue>d__188 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public UIStepper <>4__this; //Field offset: 0x20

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
		public <DragDecrementValue>d__188(int <>1__state) { }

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

	[CompilerGenerated]
	private sealed class <DragIncrementValue>d__181 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public UIStepper <>4__this; //Field offset: 0x20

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
		public <DragIncrementValue>d__181(int <>1__state) { }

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

	internal enum Direction
	{
		Horizontal = 0,
		Vertical = 1,
	}

	private const float TOLERANCE = 0,0001; //Field offset: 0x0
	private const float DRAG_DISTANCE = 20; //Field offset: 0x0
	private const float WAIT_BEFORE_STARTING = 0,6; //Field offset: 0x0
	private const float WAIT_TIME = 0,4; //Field offset: 0x0
	private const float WAIT_TIME_MIN = 0,04; //Field offset: 0x0
	private const float WAIT_TIME_REDUCTION = 0,4; //Field offset: 0x0
	[CompilerGenerated]
	private static HashSet<UIStepper> <database>k__BackingField; //Field offset: 0x0
	[ClearOnReload]
	private static SignalStream s_stream; //Field offset: 0x8
	public UIStepperId Id; //Field offset: 0x20
	public float AutoRepeatWaitTime; //Field offset: 0x28
	public float AutoRepeatWaitTimeReduction; //Field offset: 0x2C
	public float AutoRepeatMinWaitTime; //Field offset: 0x30
	[SerializeField]
	private UIButton MinusButton; //Field offset: 0x38
	[SerializeField]
	private UIButton PlusButton; //Field offset: 0x40
	[SerializeField]
	private UIButton ResetButton; //Field offset: 0x48
	[SerializeField]
	private TMP_Text TargetLabel; //Field offset: 0x50
	[SerializeField]
	private float MinValue; //Field offset: 0x58
	[SerializeField]
	private float MaxValue; //Field offset: 0x5C
	[SerializeField]
	private float Value; //Field offset: 0x60
	[SerializeField]
	private float DefaultValue; //Field offset: 0x64
	[SerializeField]
	private float Step; //Field offset: 0x68
	[SerializeField]
	private UISlider TargetSlider; //Field offset: 0x70
	[SerializeField]
	private Progressor TargetProgressor; //Field offset: 0x78
	public bool InstantProgressorUpdate; //Field offset: 0x80
	public bool ResetValueOnEnable; //Field offset: 0x81
	public int ValuePrecision; //Field offset: 0x84
	public bool DragEnabled; //Field offset: 0x88
	[SerializeField]
	private RectTransform DragHandle; //Field offset: 0x90
	[SerializeField]
	private Direction DragDirection; //Field offset: 0x98
	public float MaxDragDistance; //Field offset: 0x9C
	public FloatEvent OnValueChanged; //Field offset: 0xA0
	public FloatEvent OnValueIncremented; //Field offset: 0xA8
	public FloatEvent OnValueDecremented; //Field offset: 0xB0
	public ModyEvent OnValueReset; //Field offset: 0xB8
	public ModyEvent OnValueReachedMin; //Field offset: 0xC0
	public ModyEvent OnValueReachedMax; //Field offset: 0xC8
	[CompilerGenerated]
	private Coroutine <autoIncrementCoroutine>k__BackingField; //Field offset: 0xD0
	[CompilerGenerated]
	private Coroutine <autoDecrementCoroutine>k__BackingField; //Field offset: 0xD8
	[CompilerGenerated]
	private bool <autoIncrementing>k__BackingField; //Field offset: 0xE0
	[CompilerGenerated]
	private bool <autoDecrementing>k__BackingField; //Field offset: 0xE1
	private Vector2 m_DragHandleInitialPosition; //Field offset: 0xE4
	[CompilerGenerated]
	private Coroutine <dragIncrementCoroutine>k__BackingField; //Field offset: 0xF0
	[CompilerGenerated]
	private Coroutine <dragDecrementCoroutine>k__BackingField; //Field offset: 0xF8
	[CompilerGenerated]
	private bool <dragIncrementing>k__BackingField; //Field offset: 0x100
	[CompilerGenerated]
	private bool <dragDecrementing>k__BackingField; //Field offset: 0x101
	[CompilerGenerated]
	private bool <canDrag>k__BackingField; //Field offset: 0x102
	[CompilerGenerated]
	private bool <isDragging>k__BackingField; //Field offset: 0x103
	[CompilerGenerated]
	private bool <stepValueChanged>k__BackingField; //Field offset: 0x104

	private Coroutine autoDecrementCoroutine
	{
		[CompilerGenerated]
		private get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 82
	}

	private bool autoDecrementing
	{
		[CompilerGenerated]
		private get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 7
	}

	private Coroutine autoIncrementCoroutine
	{
		[CompilerGenerated]
		private get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 82
	}

	private bool autoIncrementing
	{
		[CompilerGenerated]
		private get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 7
	}

	public static IEnumerable<UIStepper> availableSteppers
	{
		 get { } //Length: 461
	}

	private bool canDrag
	{
		[CompilerGenerated]
		private get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 7
	}

	private bool cannotDrag
	{
		private get { } //Length: 23
	}

	public private static HashSet<UIStepper> database
	{
		[CompilerGenerated]
		 get { } //Length: 83
		[CompilerGenerated]
		private set { } //Length: 167
	}

	public float defaultValue
	{
		 get { } //Length: 6
		 set { } //Length: 32
	}

	private Coroutine dragDecrementCoroutine
	{
		[CompilerGenerated]
		private get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 82
	}

	private bool dragDecrementing
	{
		[CompilerGenerated]
		private get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 7
	}

	public private Direction dragDirection
	{
		 get { } //Length: 7
		private set { } //Length: 7
	}

	private float draggedDistance
	{
		private get { } //Length: 178
	}

	public RectTransform dragHandle
	{
		 get { } //Length: 8
		 set { } //Length: 351
	}

	private Coroutine dragIncrementCoroutine
	{
		[CompilerGenerated]
		private get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 82
	}

	private bool dragIncrementing
	{
		[CompilerGenerated]
		private get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 7
	}

	private float dragWaitTime
	{
		private get { } //Length: 123
	}

	private bool isDragging
	{
		[CompilerGenerated]
		private get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 7
	}

	public private float maxValue
	{
		 get { } //Length: 6
		private set { } //Length: 207
	}

	public private UIButton minusButton
	{
		 get { } //Length: 5
		private set { } //Length: 1261
	}

	public private float minValue
	{
		 get { } //Length: 6
		private set { } //Length: 203
	}

	public private UIButton plusButton
	{
		 get { } //Length: 5
		private set { } //Length: 1261
	}

	public private UIButton resetButton
	{
		 get { } //Length: 5
		private set { } //Length: 718
	}

	public private float step
	{
		 get { } //Length: 6
		private set { } //Length: 76
	}

	private bool stepValueChanged
	{
		[CompilerGenerated]
		private get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 7
	}

	public static SignalStream stream
	{
		 get { } //Length: 334
	}

	public private TMP_Text targetLabel
	{
		 get { } //Length: 5
		private set { } //Length: 91
	}

	public private Progressor targetProgressor
	{
		 get { } //Length: 5
		private set { } //Length: 301
	}

	public private UISlider targetSlider
	{
		 get { } //Length: 5
		private set { } //Length: 904
	}

	public float value
	{
		 get { } //Length: 6
		 set { } //Length: 8
	}

	private static UIStepper() { }

	protected UIStepper() { }

	[IteratorStateMachine(typeof(<AutoDecrementValue>d__185))]
	private IEnumerator AutoDecrementValue() { }

	[IteratorStateMachine(typeof(<AutoIncrementValue>d__178))]
	private IEnumerator AutoIncrementValue() { }

	protected override void Awake() { }

	private bool CanDecrementValue() { }

	private bool CanIncrementValue() { }

	public void DecrementValue() { }

	public void DecrementValue(float decrement) { }

	[IteratorStateMachine(typeof(<DragDecrementValue>d__188))]
	private IEnumerator DragDecrementValue() { }

	[IteratorStateMachine(typeof(<DragIncrementValue>d__181))]
	private IEnumerator DragIncrementValue() { }

	[CompilerGenerated]
	private Coroutine get_autoDecrementCoroutine() { }

	[CompilerGenerated]
	private bool get_autoDecrementing() { }

	[CompilerGenerated]
	private Coroutine get_autoIncrementCoroutine() { }

	[CompilerGenerated]
	private bool get_autoIncrementing() { }

	public static IEnumerable<UIStepper> get_availableSteppers() { }

	[CompilerGenerated]
	private bool get_canDrag() { }

	private bool get_cannotDrag() { }

	[CompilerGenerated]
	public static HashSet<UIStepper> get_database() { }

	public float get_defaultValue() { }

	[CompilerGenerated]
	private Coroutine get_dragDecrementCoroutine() { }

	[CompilerGenerated]
	private bool get_dragDecrementing() { }

	public Direction get_dragDirection() { }

	private float get_draggedDistance() { }

	public RectTransform get_dragHandle() { }

	[CompilerGenerated]
	private Coroutine get_dragIncrementCoroutine() { }

	[CompilerGenerated]
	private bool get_dragIncrementing() { }

	private float get_dragWaitTime() { }

	[CompilerGenerated]
	private bool get_isDragging() { }

	public float get_maxValue() { }

	public UIButton get_minusButton() { }

	public float get_minValue() { }

	public UIButton get_plusButton() { }

	public UIButton get_resetButton() { }

	public float get_step() { }

	[CompilerGenerated]
	private bool get_stepValueChanged() { }

	public static SignalStream get_stream() { }

	public TMP_Text get_targetLabel() { }

	public Progressor get_targetProgressor() { }

	public UISlider get_targetSlider() { }

	public float get_value() { }

	public void IncrementValue(float increment) { }

	public void IncrementValue() { }

	private void LateUpdate() { }

	private float NearestStep(float uncorrectedValue) { }

	public override void OnBeginDrag(PointerEventData eventData) { }

	protected override void OnDestroy() { }

	protected override void OnDisable() { }

	public override void OnDrag(PointerEventData eventData) { }

	protected override void OnEnable() { }

	public override void OnEndDrag(PointerEventData eventData) { }

	protected override void OnMinusButtonClicked() { }

	protected override void OnMinusButtonDown() { }

	protected override void OnMinusButtonUp() { }

	protected override void OnPlusButtonClicked() { }

	protected override void OnPlusButtonDown() { }

	protected override void OnPlusButtonUp() { }

	[ExecuteOnReload]
	private static void OnReload() { }

	protected override void OnResetButtonClicked() { }

	protected override void OnTargetSliderValueChanged(float sliderValue) { }

	protected override void OnValidate() { }

	private void PlayTargetProgressorValue() { }

	public void ResetValue() { }

	[CompilerGenerated]
	private void set_autoDecrementCoroutine(Coroutine value) { }

	[CompilerGenerated]
	private void set_autoDecrementing(bool value) { }

	[CompilerGenerated]
	private void set_autoIncrementCoroutine(Coroutine value) { }

	[CompilerGenerated]
	private void set_autoIncrementing(bool value) { }

	[CompilerGenerated]
	private void set_canDrag(bool value) { }

	[CompilerGenerated]
	private static void set_database(HashSet<UIStepper> value) { }

	public void set_defaultValue(float value) { }

	[CompilerGenerated]
	private void set_dragDecrementCoroutine(Coroutine value) { }

	[CompilerGenerated]
	private void set_dragDecrementing(bool value) { }

	private void set_dragDirection(Direction value) { }

	public void set_dragHandle(RectTransform value) { }

	[CompilerGenerated]
	private void set_dragIncrementCoroutine(Coroutine value) { }

	[CompilerGenerated]
	private void set_dragIncrementing(bool value) { }

	[CompilerGenerated]
	private void set_isDragging(bool value) { }

	private void set_maxValue(float value) { }

	private void set_minusButton(UIButton value) { }

	private void set_minValue(float value) { }

	private void set_plusButton(UIButton value) { }

	private void set_resetButton(UIButton value) { }

	private void set_step(float value) { }

	[CompilerGenerated]
	private void set_stepValueChanged(bool value) { }

	private void set_targetLabel(TMP_Text value) { }

	private void set_targetProgressor(Progressor value) { }

	private void set_targetSlider(UISlider value) { }

	public void set_value(float value) { }

	public T SetDefaultValue(float newResetValue) { }

	public T SetMaxValue(float newMaxValue) { }

	public T SetMinusButton(UIButton button) { }

	public T SetMinValue(float newMinValue) { }

	public T SetPlusButton(UIButton button) { }

	public T SetResetButton(UIButton button) { }

	public T SetStepperDirection(Direction direction) { }

	public T SetTargetProgressor(Progressor progressor) { }

	public void SetValue(float newValue) { }

	public T SetValueLabel(TMP_Text label) { }

	protected override void Start() { }

	private void StartAutoDecrement() { }

	private void StartAutoIncrement() { }

	private void StartDragDecrement() { }

	private void StartDragIncrement() { }

	private void StopAutoDecrement() { }

	private void StopAutoIncrement() { }

	private void StopDragDecrement() { }

	private void StopDragIncrement() { }

	private void UpdateTargetProgressorMinMax() { }

	private void UpdateTargetProgressorValue() { }

	private void UpdateTargetSliderMinMax() { }

	private void UpdateTargetSliderValue(float newValue) { }

	public void UpdateValueLabel() { }

}

