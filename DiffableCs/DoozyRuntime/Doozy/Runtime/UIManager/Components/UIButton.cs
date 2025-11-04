namespace Doozy.Runtime.UIManager.Components;

[AddComponentMenu("UI/Components/UI Button")]
[RequireComponent(typeof(RectTransform))]
[SelectionBase]
public class UIButton : UISelectable, IPointerClickHandler, IEventSystemHandler, ISubmitHandler
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Func<UIButton, Boolean> <>9__9_0; //Field offset: 0x8
		public static Func<UIButton, Boolean> <>9__28_0; //Field offset: 0x10
		public static Func<UIButton, Boolean> <>9__29_0; //Field offset: 0x18

		private static <>c() { }

		public <>c() { }

		internal bool <get_availableButtons>b__9_0(UIButton item) { }

		internal bool <GetAvailableButtons>b__28_0(UIButton button) { }

		internal bool <GetSelectedButton>b__29_0(UIButton button) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass26_0
	{
		public string category; //Field offset: 0x10
		public string name; //Field offset: 0x18

		public <>c__DisplayClass26_0() { }

		internal bool <GetButtons>b__0(UIButton button) { }

		internal bool <GetButtons>b__1(UIButton button) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass27_0
	{
		public string category; //Field offset: 0x10

		public <>c__DisplayClass27_0() { }

		internal bool <GetAllButtonsInCategory>b__0(UIButton button) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass30_0
	{
		public string category; //Field offset: 0x10
		public string name; //Field offset: 0x18

		public <>c__DisplayClass30_0() { }

		internal bool <SelectButton>b__0(UIButton b) { }

	}

	[CompilerGenerated]
	private sealed class <RefreshSelectionState>d__22 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public UIButton <>4__this; //Field offset: 0x20
		private float <elapsedTime>5__2; //Field offset: 0x28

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
		public <RefreshSelectionState>d__22(int <>1__state) { }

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
	private static HashSet<UIButton> <database>k__BackingField; //Field offset: 0x0
	[ClearOnReload]
	private static SignalStream s_stream; //Field offset: 0x8
	public UIButtonId Id; //Field offset: 0x1A0

	public static IEnumerable<UIButton> availableButtons
	{
		 get { } //Length: 461
	}

	public private static HashSet<UIButton> database
	{
		[CompilerGenerated]
		 get { } //Length: 83
		[CompilerGenerated]
		private set { } //Length: 167
	}

	public bool isSelected
	{
		 get { } //Length: 434
	}

	public virtual SelectableType selectableType
	{
		 get { } //Length: 3
	}

	public static SignalStream stream
	{
		 get { } //Length: 334
	}

	private static UIButton() { }

	protected UIButton() { }

	protected virtual void Awake() { }

	public void Click() { }

	public void Click(bool forced) { }

	public void ClickWithAnimation() { }

	public static IEnumerable<UIButton> get_availableButtons() { }

	[CompilerGenerated]
	public static HashSet<UIButton> get_database() { }

	public bool get_isSelected() { }

	public virtual SelectableType get_selectableType() { }

	public static SignalStream get_stream() { }

	public static IEnumerable<UIButton> GetAllButtonsInCategory(string category) { }

	public static IEnumerable<UIButton> GetAvailableButtons() { }

	public static IEnumerable<UIButton> GetButtons(ShopScreen id) { }

	public static IEnumerable<UIButton> GetButtons(MainMenu id) { }

	public static IEnumerable<UIButton> GetButtons(Game id) { }

	public static IEnumerable<UIButton> GetButtons(CosmeticMainScreen id) { }

	public static IEnumerable<UIButton> GetButtons(Concede id) { }

	public static IEnumerable<UIButton> GetButtons(string category, string name) { }

	public static IEnumerable<UIButton> GetButtons(BattlePassScreen id) { }

	public static UIButton GetSelectedButton() { }

	protected virtual void OnDestroy() { }

	protected virtual void OnDisable() { }

	protected virtual void OnEnable() { }

	public override void OnPointerClick(PointerEventData eventData) { }

	[ExecuteOnReload]
	private static void OnReload() { }

	public override void OnSubmit(BaseEventData eventData) { }

	[IteratorStateMachine(typeof(<RefreshSelectionState>d__22))]
	private IEnumerator RefreshSelectionState() { }

	public static bool SelectButton(BattlePassScreen id) { }

	public static bool SelectButton(ShopScreen id) { }

	public static bool SelectButton(Concede id) { }

	public static bool SelectButton(CosmeticMainScreen id) { }

	public static bool SelectButton(Game id) { }

	public static bool SelectButton(MainMenu id) { }

	public static bool SelectButton(string category, string name) { }

	[CompilerGenerated]
	private static void set_database(HashSet<UIButton> value) { }

}

