namespace Doozy.Runtime.UIManager.Components;

[AddComponentMenu("UI/Components/UIToggle Group")]
[RequireComponent(typeof(RectTransform))]
[SelectionBase]
public class UIToggleGroup : UIToggle
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Func<UIToggle, Boolean> <>9__35_0; //Field offset: 0x8
		public static Func<UIToggle, Boolean> <>9__37_0; //Field offset: 0x10
		public static Func<UIToggle, Boolean> <>9__39_0; //Field offset: 0x18
		public static Func<UIToggle, Boolean> <>9__41_0; //Field offset: 0x20
		public static Func<UIToggle, Boolean> <>9__43_0; //Field offset: 0x28
		public static Func<UIToggle, Boolean> <>9__45_0; //Field offset: 0x30
		public static Func<UIToggle, Boolean> <>9__47_0; //Field offset: 0x38
		public static Func<UIToggle, Boolean> <>9__49_0; //Field offset: 0x40
		public static Func<UIToggle, Boolean> <>9__51_0; //Field offset: 0x48
		public static Func<UIToggle, Boolean> <>9__53_0; //Field offset: 0x50
		public static Func<UIToggle, Boolean> <>9__55_0; //Field offset: 0x58
		public static Func<UIToggle, Boolean> <>9__57_0; //Field offset: 0x60
		public static Func<UIToggle, Boolean> <>9__77_0; //Field offset: 0x68
		public static Func<UIToggle, Int32> <>9__79_0; //Field offset: 0x70
		public static Func<UIToggle, String> <>9__79_1; //Field offset: 0x78
		public static Func<UIToggle, String> <>9__79_2; //Field offset: 0x80
		public static Func<UIToggle, Boolean> <>9__84_0; //Field offset: 0x88

		private static <>c() { }

		public <>c() { }

		internal bool <CleanToggles>b__77_0(UIToggle toggle) { }

		internal bool <get_allTogglesAreOff>b__45_0(UIToggle toggle) { }

		internal bool <get_allTogglesAreOn>b__43_0(UIToggle toggle) { }

		internal bool <get_anyOfTogglesOff>b__41_0(UIToggle toggle) { }

		internal bool <get_anyOfTogglesOn>b__39_0(UIToggle toggle) { }

		internal bool <get_firstToggleOff>b__53_0(UIToggle toggle) { }

		internal bool <get_firstToggleOn>b__51_0(UIToggle toggle) { }

		internal bool <get_lastToggleOff>b__57_0(UIToggle toggle) { }

		internal bool <get_lastToggleOn>b__55_0(UIToggle toggle) { }

		internal bool <get_numberOfTogglesOff>b__37_0(UIToggle toggle) { }

		internal bool <get_numberOfTogglesOn>b__35_0(UIToggle toggle) { }

		internal bool <get_togglesOff>b__49_0(UIToggle toggle) { }

		internal bool <get_togglesOn>b__47_0(UIToggle toggle) { }

		internal bool <RefreshAllToggleValues>b__84_0(UIToggle t) { }

		internal int <SortToggles>b__79_0(UIToggle t) { }

		internal string <SortToggles>b__79_1(UIToggle t) { }

		internal string <SortToggles>b__79_2(UIToggle t) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass82_0
	{
		public UIToggle toggle; //Field offset: 0x10
		public Func<UIToggle, Boolean> <>9__0; //Field offset: 0x18
		public Func<UIToggle, Boolean> <>9__1; //Field offset: 0x20

		public <>c__DisplayClass82_0() { }

		internal bool <ToggleChangedValue>b__0(UIToggle t) { }

		internal bool <ToggleChangedValue>b__1(UIToggle t) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass83_0
	{
		public UIToggle firstToggle; //Field offset: 0x10
		public Func<UIToggle, Boolean> <>9__0; //Field offset: 0x18

		public <>c__DisplayClass83_0() { }

		internal bool <UpdateValueFromGroup>b__0(UIToggle t) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass84_0
	{
		public UIToggle firstToggle; //Field offset: 0x10
		public Func<UIToggle, Boolean> <>9__1; //Field offset: 0x18

		public <>c__DisplayClass84_0() { }

		internal bool <RefreshAllToggleValues>b__1(UIToggle t) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass87_0
	{
		public UIToggle firstToggle; //Field offset: 0x10
		public Func<UIToggle, Boolean> <>9__0; //Field offset: 0x18

		public <>c__DisplayClass87_0() { }

		internal bool <ToggleValue>b__0(UIToggle item) { }

	}

	[CompilerGenerated]
	private sealed class <RefreshAllTogglesWithDelay>d__73 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public UIToggleGroup <>4__this; //Field offset: 0x20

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
		public <RefreshAllTogglesWithDelay>d__73(int <>1__state) { }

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

	internal enum ControlMode
	{
		Passive = 0,
		OneToggleOn = 1,
		OneToggleOnEnforced = 2,
		AnyToggleOnEnforced = 3,
	}

	internal enum SortMode
	{
		Disabled = 0,
		Hierarchy = 1,
		GameObjectName = 2,
		ToggleName = 3,
	}

	internal enum Value
	{
		Off = 0,
		On = 1,
		MixedValues = 2,
	}

	[SerializeField]
	private bool OverrideInteractabilityForToggles; //Field offset: 0x1E8
	[SerializeField]
	private Value ToggleGroupValue; //Field offset: 0x1EC
	[SerializeField]
	private ControlMode Mode; //Field offset: 0x1F0
	[SerializeField]
	private bool HasMixedValues; //Field offset: 0x1F4
	[SerializeField]
	private SortMode AutoSort; //Field offset: 0x1F8
	public ModyEvent OnToggleGroupMixedValuesCallback; //Field offset: 0x200
	public UIToggleEvent OnToggleAddedCallback; //Field offset: 0x208
	public UIToggleEvent OnToggleRemovedCallback; //Field offset: 0x210
	public UIToggleEvent OnToggleTriggeredCallback; //Field offset: 0x218
	public UIToggle FirstToggle; //Field offset: 0x220
	[CompilerGenerated]
	private List<UIToggle> <toggles>k__BackingField; //Field offset: 0x228
	[CompilerGenerated]
	private bool <toggleGroupInitialized>k__BackingField; //Field offset: 0x230

	public bool allTogglesAreOff
	{
		 get { } //Length: 412
	}

	public bool allTogglesAreOn
	{
		 get { } //Length: 412
	}

	public bool anyOfTogglesOff
	{
		 get { } //Length: 490
	}

	public bool anyOfTogglesOn
	{
		 get { } //Length: 490
	}

	public SortMode autoSort
	{
		 get { } //Length: 7
		 set { } //Length: 14
	}

	public UIToggle firstToggleOff
	{
		 get { } //Length: 565
	}

	public int firstToggleOffIndex
	{
		 get { } //Length: 320
	}

	public UIToggle firstToggleOn
	{
		 get { } //Length: 565
	}

	public int firstToggleOnIndex
	{
		 get { } //Length: 320
	}

	public private bool hasMixedValues
	{
		 get { } //Length: 8
		private set { } //Length: 50
	}

	public UIToggle lastToggleOff
	{
		 get { } //Length: 481
	}

	public int lastToggleOffIndex
	{
		 get { } //Length: 781
	}

	public UIToggle lastToggleOn
	{
		 get { } //Length: 481
	}

	public int lastToggleOnIndex
	{
		 get { } //Length: 781
	}

	public ControlMode mode
	{
		 get { } //Length: 7
		 set { } //Length: 19
	}

	public int numberOfToggles
	{
		 get { } //Length: 69
	}

	public int numberOfTogglesOff
	{
		 get { } //Length: 383
	}

	public int numberOfTogglesOn
	{
		 get { } //Length: 496
	}

	public bool overrideInteractabilityForToggles
	{
		 get { } //Length: 8
		 set { } //Length: 7
	}

	private bool toggleGroupInitialized
	{
		[CompilerGenerated]
		private get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 7
	}

	public private Value toggleGroupValue
	{
		 get { } //Length: 7
		private set { } //Length: 7
	}

	public private List<UIToggle> toggles
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 82
	}

	public IEnumerable<UIToggle> togglesOff
	{
		 get { } //Length: 383
	}

	public IEnumerable<UIToggle> togglesOn
	{
		 get { } //Length: 383
	}

	protected UIToggleGroup() { }

	public void AddToggle(UIToggle toggle) { }

	public void AutoSortToggles() { }

	protected virtual void Awake() { }

	public UIToggleGroup CleanToggles() { }

	public bool get_allTogglesAreOff() { }

	public bool get_allTogglesAreOn() { }

	public bool get_anyOfTogglesOff() { }

	public bool get_anyOfTogglesOn() { }

	public SortMode get_autoSort() { }

	public UIToggle get_firstToggleOff() { }

	public int get_firstToggleOffIndex() { }

	public UIToggle get_firstToggleOn() { }

	public int get_firstToggleOnIndex() { }

	public bool get_hasMixedValues() { }

	public UIToggle get_lastToggleOff() { }

	public int get_lastToggleOffIndex() { }

	public UIToggle get_lastToggleOn() { }

	public int get_lastToggleOnIndex() { }

	public ControlMode get_mode() { }

	public int get_numberOfToggles() { }

	public int get_numberOfTogglesOff() { }

	public int get_numberOfTogglesOn() { }

	public bool get_overrideInteractabilityForToggles() { }

	[CompilerGenerated]
	private bool get_toggleGroupInitialized() { }

	public Value get_toggleGroupValue() { }

	[CompilerGenerated]
	public List<UIToggle> get_toggles() { }

	public IEnumerable<UIToggle> get_togglesOff() { }

	public IEnumerable<UIToggle> get_togglesOn() { }

	public UIToggle GetFirstToggle() { }

	protected virtual void InitializeToggle() { }

	private void LateUpdate() { }

	protected virtual void OnDisable() { }

	protected virtual void OnEnable() { }

	[IteratorStateMachine(typeof(<RefreshAllTogglesWithDelay>d__73))]
	private IEnumerator RefreshAllTogglesWithDelay() { }

	public void RefreshAllToggleValues(bool animateChange = true, bool triggerValueChanged = true) { }

	public void RemoveToggle(UIToggle toggle) { }

	public void set_autoSort(SortMode value) { }

	private void set_hasMixedValues(bool value) { }

	public void set_mode(ControlMode value) { }

	public void set_overrideInteractabilityForToggles(bool value) { }

	[CompilerGenerated]
	private void set_toggleGroupInitialized(bool value) { }

	private void set_toggleGroupValue(Value value) { }

	[CompilerGenerated]
	private void set_toggles(List<UIToggle> value) { }

	private void SetAllTogglesOff(bool animateChange = false, bool triggerValueChanged = true) { }

	public void SortToggles(SortMode toggleSortMode) { }

	public void ToggleChangedValue(UIToggle toggle, bool animateChange = false, bool triggerValueChanged = true) { }

	protected virtual void ToggleValue() { }

	public void UpdateGroupValue(bool animateChange, bool triggerValueChanged = true) { }

	protected private virtual void UpdateValueFromGroup(bool newValue, bool animateChange, bool triggerValueChanged = true) { }

}

