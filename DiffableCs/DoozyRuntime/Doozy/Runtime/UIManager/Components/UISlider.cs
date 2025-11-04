namespace Doozy.Runtime.UIManager.Components;

[AddComponentMenu("UI/Components/UISlider")]
[RequireComponent(typeof(RectTransform))]
[SelectionBase]
public class UISlider : UISelectable, IDragHandler, IEventSystemHandler, IInitializePotentialDragHandler
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Func<UISlider, Boolean> <>9__10_0; //Field offset: 0x8
		public static Func<UISlider, Boolean> <>9__130_0; //Field offset: 0x10
		public static Func<UISlider, Boolean> <>9__131_0; //Field offset: 0x18

		private static <>c() { }

		public <>c() { }

		internal bool <get_availableSliders>b__10_0(UISlider item) { }

		internal bool <GetAvailableSliders>b__130_0(UISlider slider) { }

		internal bool <GetSelectedSlider>b__131_0(UISlider slider) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass128_0
	{
		public string category; //Field offset: 0x10
		public string name; //Field offset: 0x18

		public <>c__DisplayClass128_0() { }

		internal bool <GetSliders>b__0(UISlider slider) { }

		internal bool <GetSliders>b__1(UISlider slider) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass129_0
	{
		public string category; //Field offset: 0x10

		public <>c__DisplayClass129_0() { }

		internal bool <GetAllSlidersInCategory>b__0(UISlider slider) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass132_0
	{
		public string category; //Field offset: 0x10
		public string name; //Field offset: 0x18

		public <>c__DisplayClass132_0() { }

		internal bool <SelectSlider>b__0(UISlider b) { }

	}

	private const float TOLERANCE = 0,0001; //Field offset: 0x0
	[CompilerGenerated]
	private static HashSet<UISlider> <database>k__BackingField; //Field offset: 0x0
	[ClearOnReload]
	private static SignalStream s_stream; //Field offset: 0x8
	public UISliderId Id; //Field offset: 0x1A0
	[Obsolete("Use OnValueChanged instead")]
	public FloatEvent OnValueChangedCallback; //Field offset: 0x1A8
	public FloatEvent OnValueChanged; //Field offset: 0x1B0
	public FloatEvent OnValueIncremented; //Field offset: 0x1B8
	public FloatEvent OnValueDecremented; //Field offset: 0x1C0
	public ModyEvent OnValueReset; //Field offset: 0x1C8
	public ModyEvent OnValueReachedMin; //Field offset: 0x1D0
	public ModyEvent OnValueReachedMax; //Field offset: 0x1D8
	[SerializeField]
	private RectTransform FillRect; //Field offset: 0x1E0
	[SerializeField]
	private RectTransform HandleRect; //Field offset: 0x1E8
	[SerializeField]
	private SlideDirection Direction; //Field offset: 0x1F0
	[SerializeField]
	private float MinValue; //Field offset: 0x1F4
	[SerializeField]
	private float MaxValue; //Field offset: 0x1F8
	[SerializeField]
	private bool WholeNumbers; //Field offset: 0x1FC
	[SerializeField]
	protected float Value; //Field offset: 0x200
	[SerializeField]
	private float DefaultValue; //Field offset: 0x204
	[SerializeField]
	private TMP_Text ValueLabel; //Field offset: 0x208
	[SerializeField]
	private TMP_Text MinValueLabel; //Field offset: 0x210
	[SerializeField]
	private TMP_Text MaxValueLabel; //Field offset: 0x218
	[SerializeField]
	private Progressor TargetProgressor; //Field offset: 0x220
	public bool InstantProgressorUpdate; //Field offset: 0x228
	public bool ResetValueOnEnable; //Field offset: 0x229
	private Image m_FillImage; //Field offset: 0x230
	private Transform m_FillTransform; //Field offset: 0x238
	private RectTransform m_FillContainerRect; //Field offset: 0x240
	private Transform m_HandleTransform; //Field offset: 0x248
	private RectTransform m_HandleContainerRect; //Field offset: 0x250
	private Vector2 m_Offset; //Field offset: 0x258
	private DrivenRectTransformTracker m_Tracker; //Field offset: 0x260
	private bool m_DelayedUpdateVisuals; //Field offset: 0x261

	public static IEnumerable<UISlider> availableSliders
	{
		 get { } //Length: 461
	}

	private Axis axis
	{
		private get { } //Length: 157
	}

	public private static HashSet<UISlider> database
	{
		[CompilerGenerated]
		 get { } //Length: 83
		[CompilerGenerated]
		private set { } //Length: 167
	}

	public float defaultValue
	{
		 get { } //Length: 9
		 set { } //Length: 44
	}

	public SlideDirection direction
	{
		 get { } //Length: 7
		 set { } //Length: 13
	}

	public RectTransform fillRect
	{
		 get { } //Length: 8
		 set { } //Length: 399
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

	public float maxValue
	{
		 get { } //Length: 9
		 set { } //Length: 129
	}

	public private TMP_Text maxValueLabel
	{
		 get { } //Length: 8
		private set { } //Length: 196
	}

	public float minValue
	{
		 get { } //Length: 9
		 set { } //Length: 129
	}

	public private TMP_Text minValueLabel
	{
		 get { } //Length: 8
		private set { } //Length: 196
	}

	public float normalizedValue
	{
		 get { } //Length: 169
		 set { } //Length: 77
	}

	private bool reverseValue
	{
		private get { } //Length: 19
	}

	public virtual SelectableType selectableType
	{
		 get { } //Length: 3
	}

	private float stepSize
	{
		private get { } //Length: 43
	}

	public static SignalStream stream
	{
		 get { } //Length: 334
	}

	public private Progressor targetProgressor
	{
		 get { } //Length: 8
		private set { } //Length: 301
	}

	public override float value
	{
		 get { } //Length: 22
		 set { } //Length: 11
	}

	public private TMP_Text valueLabel
	{
		 get { } //Length: 8
		private set { } //Length: 196
	}

	public bool wholeNumbers
	{
		 get { } //Length: 8
		 set { } //Length: 234
	}

	private static UISlider() { }

	private UISlider() { }

	private bool AllowDrag(PointerEventData eventData) { }

	protected virtual void Awake() { }

	private float ClampValue(float input) { }

	public virtual Selectable FindSelectableOnDown() { }

	public virtual Selectable FindSelectableOnLeft() { }

	public virtual Selectable FindSelectableOnRight() { }

	public virtual Selectable FindSelectableOnUp() { }

	public static IEnumerable<UISlider> get_availableSliders() { }

	private Axis get_axis() { }

	[CompilerGenerated]
	public static HashSet<UISlider> get_database() { }

	public float get_defaultValue() { }

	public SlideDirection get_direction() { }

	public RectTransform get_fillRect() { }

	public RectTransform get_handleRect() { }

	public bool get_isSelected() { }

	public float get_maxValue() { }

	public TMP_Text get_maxValueLabel() { }

	public float get_minValue() { }

	public TMP_Text get_minValueLabel() { }

	public float get_normalizedValue() { }

	private bool get_reverseValue() { }

	public virtual SelectableType get_selectableType() { }

	private float get_stepSize() { }

	public static SignalStream get_stream() { }

	public Progressor get_targetProgressor() { }

	public override float get_value() { }

	public TMP_Text get_valueLabel() { }

	public bool get_wholeNumbers() { }

	public static IEnumerable<UISlider> GetAllSlidersInCategory(string category) { }

	public static IEnumerable<UISlider> GetAvailableSliders() { }

	private static Axis GetAxis(SlideDirection slideDirection) { }

	public static UISlider GetSelectedSlider() { }

	public static IEnumerable<UISlider> GetSliders(string category, string name) { }

	protected virtual void OnDestroy() { }

	protected virtual void OnDidApplyAnimationProperties() { }

	protected virtual void OnDisable() { }

	public override void OnDrag(PointerEventData eventData) { }

	protected virtual void OnEnable() { }

	public override void OnInitializePotentialDrag(PointerEventData eventData) { }

	public virtual void OnMove(AxisEventData eventData) { }

	public virtual void OnPointerDown(PointerEventData eventData) { }

	protected virtual void OnRectTransformDimensionsChange() { }

	[ExecuteOnReload]
	private static void OnReload() { }

	private void PlayTargetProgressorValue() { }

	public virtual void Rebuild(CanvasUpdate executing) { }

	public void ResetValue() { }

	public static bool SelectSlider(string category, string name) { }

	[CompilerGenerated]
	private static void set_database(HashSet<UISlider> value) { }

	public void set_defaultValue(float value) { }

	public void set_direction(SlideDirection value) { }

	public void set_fillRect(RectTransform value) { }

	public void set_handleRect(RectTransform value) { }

	public void set_maxValue(float value) { }

	private void set_maxValueLabel(TMP_Text value) { }

	public void set_minValue(float value) { }

	private void set_minValueLabel(TMP_Text value) { }

	public void set_normalizedValue(float value) { }

	private void set_targetProgressor(Progressor value) { }

	public override void set_value(float value) { }

	private void set_valueLabel(TMP_Text value) { }

	public void set_wholeNumbers(bool value) { }

	public T SetDefaultValue(float newResetValue) { }

	public void SetDirection(SlideDirection previousDirection, SlideDirection newDirection, bool includeRectLayouts) { }

	public T SetMaxValue(float newMaxValue) { }

	public T SetMaxValueLabel(TMP_Text label) { }

	public T SetMinValue(float newMinValue) { }

	public T SetMinValueLabel(TMP_Text label) { }

	public T SetTargetProgressor(Progressor progressor) { }

	public void SetValue(float newValue, bool sendCallback = true) { }

	public T SetValue(float newValue) { }

	public T SetValueLabel(TMP_Text label) { }

	public override void SetValueWithoutNotify(float input) { }

	private void Update() { }

	private void UpdateCachedReferences() { }

	private void UpdateDrag(PointerEventData eventData, Camera cam) { }

	private static void UpdateLabel(TMP_Text targetLabel, float displayValue) { }

	private void UpdateTargetProgressorMinMax() { }

	private void UpdateTargetProgressorValue() { }

	public void UpdateVisuals() { }

}

