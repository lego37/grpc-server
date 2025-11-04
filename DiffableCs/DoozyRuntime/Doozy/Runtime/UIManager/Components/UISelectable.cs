namespace Doozy.Runtime.UIManager.Components;

[AddComponentMenu("UI/Components/UISelectable")]
[DisallowMultipleComponent]
[SelectionBase]
public class UISelectable : Selectable, ICanvasElement, IUseMultiplayerInfo
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Func<Selectable, Boolean> <>9__29_0; //Field offset: 0x8

		private static <>c() { }

		public <>c() { }

		internal bool <get_allUISelectablesArray>b__29_0(Selectable selectable) { }

	}

	[CompilerGenerated]
	private sealed class <ConnectBehaviours>d__136 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public UISelectable <>4__this; //Field offset: 0x20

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
		public <ConnectBehaviours>d__136(int <>1__state) { }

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
	private sealed class <CooldownRoutine>d__150 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public UISelectable <>4__this; //Field offset: 0x20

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
		public <CooldownRoutine>d__150(int <>1__state) { }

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

	internal enum SelectableType
	{
		Button = 0,
		Toggle = 1,
	}

	public const string k_StreamCategory = "UISelectable"; //Field offset: 0x0
	public const float k_DefaultAnimationDuration = 0,2; //Field offset: 0x0
	private static IEnumerable<UISelectionState> s_uiSelectionStates; //Field offset: 0x0
	[SerializeField]
	private MultiplayerInfo MultiplayerInfo; //Field offset: 0x100
	[SerializeField]
	internal bool IsOn; //Field offset: 0x108
	private RectTransform m_RectTransform; //Field offset: 0x110
	[SerializeField]
	private UISelectionState CurrentUISelectionState; //Field offset: 0x118
	[SerializeField]
	private bool DeselectAfterPress; //Field offset: 0x11C
	public UISelectionStateEvent OnSelectionStateChangedCallback; //Field offset: 0x120
	[SerializeField]
	private string CurrentStateName; //Field offset: 0x128
	[SerializeField]
	private UISelectableState NormalState; //Field offset: 0x130
	[SerializeField]
	private UISelectableState HighlightedState; //Field offset: 0x140
	[SerializeField]
	private UISelectableState PressedState; //Field offset: 0x150
	[SerializeField]
	private UISelectableState SelectedState; //Field offset: 0x160
	[SerializeField]
	private UISelectableState DisabledState; //Field offset: 0x170
	[SerializeField]
	private UIBehaviours Behaviours; //Field offset: 0x180
	public float Cooldown; //Field offset: 0x188
	public bool DisableWhenInCooldown; //Field offset: 0x18C
	[CompilerGenerated]
	private Coroutine <cooldownRoutine>k__BackingField; //Field offset: 0x190
	[CompilerGenerated]
	private bool <inCooldown>k__BackingField; //Field offset: 0x198
	[CompilerGenerated]
	private bool <selectableInitialized>k__BackingField; //Field offset: 0x199

	public static UISelectable[] allUISelectablesArray
	{
		 get { } //Length: 571
	}

	public UIBehaviours behaviours
	{
		 get { } //Length: 8
	}

	private Coroutine cooldownRoutine
	{
		[CompilerGenerated]
		private get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 82
	}

	public string currentStateName
	{
		 get { } //Length: 8
	}

	public UISelectionState currentUISelectionState
	{
		 get { } //Length: 7
	}

	public bool deselectAfterPress
	{
		 get { } //Length: 8
		 set { } //Length: 7
	}

	public UISelectableState disabledState
	{
		 get { } //Length: 14
	}

	public override bool hasMultiplayerInfo
	{
		 get { } //Length: 205
	}

	public UISelectableState highlightedState
	{
		 get { } //Length: 14
	}

	public bool inCooldown
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 7
	}

	public static UIManagerInputSettings inputSettings
	{
		 get { } //Length: 53
	}

	public bool isButton
	{
		 get { } //Length: 33
	}

	public override bool isOn
	{
		 get { } //Length: 3
		 set { } //Length: 8
	}

	public bool isToggle
	{
		 get { } //Length: 34
	}

	public override MultiplayerInfo multiplayerInfo
	{
		 get { } //Length: 8
	}

	public static bool multiplayerMode
	{
		 get { } //Length: 68
	}

	public UISelectableState normalState
	{
		 get { } //Length: 14
	}

	public UIBehaviour onClickBehaviour
	{
		 get { } //Length: 37
	}

	public UnityEvent onClickEvent
	{
		 get { } //Length: 47
	}

	public UIBehaviour onDeselectedBehaviour
	{
		 get { } //Length: 37
	}

	public UnityEvent onDeselectedEvent
	{
		 get { } //Length: 47
	}

	public UIBehaviour onDoubleClickBehaviour
	{
		 get { } //Length: 37
	}

	public UnityEvent onDoubleClickEvent
	{
		 get { } //Length: 47
	}

	public UIBehaviour onLeftClickBehaviour
	{
		 get { } //Length: 37
	}

	public UnityEvent onLeftClickEvent
	{
		 get { } //Length: 47
	}

	public UIBehaviour onLongClickBehaviour
	{
		 get { } //Length: 37
	}

	public UnityEvent onLongClickEvent
	{
		 get { } //Length: 47
	}

	public UIBehaviour onMiddleClickBehaviour
	{
		 get { } //Length: 37
	}

	public UnityEvent onMiddleClickEvent
	{
		 get { } //Length: 47
	}

	public UIBehaviour onPointerDownBehaviour
	{
		 get { } //Length: 37
	}

	public UnityEvent onPointerDownEvent
	{
		 get { } //Length: 47
	}

	public UIBehaviour onPointerEnterBehaviour
	{
		 get { } //Length: 35
	}

	public UnityEvent onPointerEnterEvent
	{
		 get { } //Length: 45
	}

	public UIBehaviour onPointerExitBehaviour
	{
		 get { } //Length: 37
	}

	public UnityEvent onPointerExitEvent
	{
		 get { } //Length: 47
	}

	public UIBehaviour onPointerUpBehaviour
	{
		 get { } //Length: 37
	}

	public UnityEvent onPointerUpEvent
	{
		 get { } //Length: 47
	}

	public UIBehaviour onRightClickBehaviour
	{
		 get { } //Length: 37
	}

	public UnityEvent onRightClickEvent
	{
		 get { } //Length: 47
	}

	public UIBehaviour onSelectedBehaviour
	{
		 get { } //Length: 37
	}

	public UnityEvent onSelectedEvent
	{
		 get { } //Length: 47
	}

	public UIBehaviour onSubmitBehaviour
	{
		 get { } //Length: 37
	}

	public UnityEvent onSubmitEvent
	{
		 get { } //Length: 47
	}

	public int playerIndex
	{
		 get { } //Length: 366
	}

	public UISelectableState pressedState
	{
		 get { } //Length: 14
	}

	public RectTransform rectTransform
	{
		 get { } //Length: 340
	}

	private bool selectableInitialized
	{
		[CompilerGenerated]
		private get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 7
	}

	public override SelectableType selectableType
	{
		 get { } //Length: 3
	}

	public UISelectableState selectedState
	{
		 get { } //Length: 14
	}

	public static IEnumerable<UISelectionState> uiSelectionStates
	{
		 get { } //Length: 486
	}

	public UISelectable() { }

	public UIBehaviour AddBehaviour(Name behaviourName) { }

	protected virtual void Awake() { }

	[IteratorStateMachine(typeof(<ConnectBehaviours>d__136))]
	private IEnumerator ConnectBehaviours() { }

	[IteratorStateMachine(typeof(<CooldownRoutine>d__150))]
	protected IEnumerator CooldownRoutine() { }

	protected virtual void DoStateTransition(SelectionState state, bool instant) { }

	public static UISelectable[] get_allUISelectablesArray() { }

	public UIBehaviours get_behaviours() { }

	[CompilerGenerated]
	private Coroutine get_cooldownRoutine() { }

	public string get_currentStateName() { }

	public UISelectionState get_currentUISelectionState() { }

	public bool get_deselectAfterPress() { }

	public UISelectableState get_disabledState() { }

	public override bool get_hasMultiplayerInfo() { }

	public UISelectableState get_highlightedState() { }

	[CompilerGenerated]
	public bool get_inCooldown() { }

	public static UIManagerInputSettings get_inputSettings() { }

	public bool get_isButton() { }

	public override bool get_isOn() { }

	public bool get_isToggle() { }

	public override MultiplayerInfo get_multiplayerInfo() { }

	public static bool get_multiplayerMode() { }

	public UISelectableState get_normalState() { }

	public UIBehaviour get_onClickBehaviour() { }

	public UnityEvent get_onClickEvent() { }

	public UIBehaviour get_onDeselectedBehaviour() { }

	public UnityEvent get_onDeselectedEvent() { }

	public UIBehaviour get_onDoubleClickBehaviour() { }

	public UnityEvent get_onDoubleClickEvent() { }

	public UIBehaviour get_onLeftClickBehaviour() { }

	public UnityEvent get_onLeftClickEvent() { }

	public UIBehaviour get_onLongClickBehaviour() { }

	public UnityEvent get_onLongClickEvent() { }

	public UIBehaviour get_onMiddleClickBehaviour() { }

	public UnityEvent get_onMiddleClickEvent() { }

	public UIBehaviour get_onPointerDownBehaviour() { }

	public UnityEvent get_onPointerDownEvent() { }

	public UIBehaviour get_onPointerEnterBehaviour() { }

	public UnityEvent get_onPointerEnterEvent() { }

	public UIBehaviour get_onPointerExitBehaviour() { }

	public UnityEvent get_onPointerExitEvent() { }

	public UIBehaviour get_onPointerUpBehaviour() { }

	public UnityEvent get_onPointerUpEvent() { }

	public UIBehaviour get_onRightClickBehaviour() { }

	public UnityEvent get_onRightClickEvent() { }

	public UIBehaviour get_onSelectedBehaviour() { }

	public UnityEvent get_onSelectedEvent() { }

	public UIBehaviour get_onSubmitBehaviour() { }

	public UnityEvent get_onSubmitEvent() { }

	public int get_playerIndex() { }

	public UISelectableState get_pressedState() { }

	public RectTransform get_rectTransform() { }

	[CompilerGenerated]
	private bool get_selectableInitialized() { }

	public override SelectableType get_selectableType() { }

	public UISelectableState get_selectedState() { }

	public static IEnumerable<UISelectionState> get_uiSelectionStates() { }

	public UIBehaviour GetBehaviour(Name behaviourName) { }

	public UISelectableState GetCurrentUISelectableState() { }

	public UISelectableState GetUISelectableState(UISelectionState state) { }

	private static UISelectionState GetUISelectionState(SelectionState selectionState) { }

	public override void GraphicUpdateComplete() { }

	public bool HasBehaviour(Name behaviourName) { }

	protected virtual void InstantClearState() { }

	public override void LayoutComplete() { }

	protected virtual void OnDisable() { }

	protected virtual void OnEnable() { }

	public override void Rebuild(CanvasUpdate executing) { }

	public UISelectable RefreshState() { }

	public void RemoveBehaviour(Name behaviourName) { }

	[CompilerGenerated]
	private void set_cooldownRoutine(Coroutine value) { }

	public void set_deselectAfterPress(bool value) { }

	[CompilerGenerated]
	protected void set_inCooldown(bool value) { }

	public override void set_isOn(bool value) { }

	[CompilerGenerated]
	private void set_selectableInitialized(bool value) { }

	public override void SetMultiplayerInfo(MultiplayerInfo reference) { }

	public UISelectable SetState(UISelectionState state) { }

	protected virtual void Start() { }

	protected void StartCooldown() { }

	protected void StopCooldown() { }

	private override Transform UnityEngine.UI.ICanvasElement.get_transform() { }

}

