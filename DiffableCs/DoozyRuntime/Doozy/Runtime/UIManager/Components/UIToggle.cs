namespace Doozy.Runtime.UIManager.Components;

[AddComponentMenu("UI/Components/UIToggle")]
[RequireComponent(typeof(RectTransform))]
[SelectionBase]
public class UIToggle : UISelectable, IPointerClickHandler, IEventSystemHandler, ISubmitHandler
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Func<UIToggle, Boolean> <>9__9_0; //Field offset: 0x8
		public static Func<UIToggle, Boolean> <>9__56_0; //Field offset: 0x10
		public static Func<UIToggle, Boolean> <>9__57_0; //Field offset: 0x18

		private static <>c() { }

		public <>c() { }

		internal bool <get_availableToggles>b__9_0(UIToggle item) { }

		internal bool <GetAvailableToggles>b__56_0(UIToggle toggle) { }

		internal bool <GetSelectedToggle>b__57_0(UIToggle toggle) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass54_0
	{
		public string category; //Field offset: 0x10
		public string name; //Field offset: 0x18

		public <>c__DisplayClass54_0() { }

		internal bool <GetToggles>b__0(UIToggle toggle) { }

		internal bool <GetToggles>b__1(UIToggle toggle) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass55_0
	{
		public string category; //Field offset: 0x10

		public <>c__DisplayClass55_0() { }

		internal bool <GetAllTogglesInCategory>b__0(UIToggle toggle) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass58_0
	{
		public string category; //Field offset: 0x10
		public string name; //Field offset: 0x18

		public <>c__DisplayClass58_0() { }

		internal bool <SelectToggle>b__0(UIToggle b) { }

	}

	[CompilerGenerated]
	private static HashSet<UIToggle> <database>k__BackingField; //Field offset: 0x0
	[ClearOnReload]
	private static SignalStream s_stream; //Field offset: 0x8
	public UIToggleId Id; //Field offset: 0x1A0
	public ModyEvent OnToggleOnCallback; //Field offset: 0x1A8
	public ModyEvent OnInstantToggleOnCallback; //Field offset: 0x1B0
	public ModyEvent OnToggleOffCallback; //Field offset: 0x1B8
	public ModyEvent OnInstantToggleOffCallback; //Field offset: 0x1C0
	public BoolEvent OnValueChangedCallback; //Field offset: 0x1C8
	[CompilerGenerated]
	private UnityAction<ToggleValueChangedEvent> <onToggleValueChangedCallback>k__BackingField; //Field offset: 0x1D0
	[SerializeField]
	private UIToggleGroup ToggleGroup; //Field offset: 0x1D8
	[SerializeField]
	protected bool IsLocked; //Field offset: 0x1E0
	[CompilerGenerated]
	private bool <toggleInitialized>k__BackingField; //Field offset: 0x1E1

	public static IEnumerable<UIToggle> availableToggles
	{
		 get { } //Length: 461
	}

	public private static HashSet<UIToggle> database
	{
		[CompilerGenerated]
		 get { } //Length: 83
		[CompilerGenerated]
		private set { } //Length: 167
	}

	public bool inToggleGroup
	{
		 get { } //Length: 271
	}

	public bool isLocked
	{
		 get { } //Length: 8
		 set { } //Length: 7
	}

	public virtual bool isOn
	{
		 get { } //Length: 8
		 set { } //Length: 196
	}

	public bool isSelected
	{
		 get { } //Length: 434
	}

	public UnityAction<ToggleValueChangedEvent> onToggleValueChangedCallback
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 82
	}

	public virtual SelectableType selectableType
	{
		 get { } //Length: 6
	}

	public static SignalStream stream
	{
		 get { } //Length: 334
	}

	public internal UIToggleGroup toggleGroup
	{
		 get { } //Length: 8
		internal set { } //Length: 82
	}

	protected bool toggleInitialized
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 7
	}

	private static UIToggle() { }

	public UIToggle() { }

	public void AddToToggleGroup(UIToggleGroup targetToggleGroup) { }

	protected virtual void Awake() { }

	public static IEnumerable<UIToggle> get_availableToggles() { }

	[CompilerGenerated]
	public static HashSet<UIToggle> get_database() { }

	public bool get_inToggleGroup() { }

	public bool get_isLocked() { }

	public virtual bool get_isOn() { }

	public bool get_isSelected() { }

	[CompilerGenerated]
	public UnityAction<ToggleValueChangedEvent> get_onToggleValueChangedCallback() { }

	public virtual SelectableType get_selectableType() { }

	public static SignalStream get_stream() { }

	public UIToggleGroup get_toggleGroup() { }

	[CompilerGenerated]
	protected bool get_toggleInitialized() { }

	public static IEnumerable<UIToggle> GetAllTogglesInCategory(string category) { }

	public static IEnumerable<UIToggle> GetAvailableToggles() { }

	public static UIToggle GetSelectedToggle() { }

	public static IEnumerable<UIToggle> GetToggles(string category, string name) { }

	protected override void InitializeToggle() { }

	protected virtual void OnDestroy() { }

	protected virtual void OnDisable() { }

	protected virtual void OnEnable() { }

	public override void OnPointerClick(PointerEventData eventData) { }

	[ExecuteOnReload]
	private static void OnReload() { }

	public override void OnSubmit(BaseEventData eventData) { }

	public void RemoveFromToggleGroup() { }

	public static bool SelectToggle(string category, string name) { }

	internal void SendSignal(bool newValue) { }

	[CompilerGenerated]
	private static void set_database(HashSet<UIToggle> value) { }

	public void set_isLocked(bool value) { }

	public virtual void set_isOn(bool value) { }

	[CompilerGenerated]
	public void set_onToggleValueChangedCallback(UnityAction<ToggleValueChangedEvent> value) { }

	internal void set_toggleGroup(UIToggleGroup value) { }

	[CompilerGenerated]
	protected void set_toggleInitialized(bool value) { }

	protected override void ToggleValue() { }

	protected private override void UpdateValueFromGroup(bool newValue, bool animateChange, bool triggerValueChanged = true) { }

	internal override void ValueChanged(bool previousValue, bool newValue, bool animateChange, bool triggerValueChanged) { }

}

