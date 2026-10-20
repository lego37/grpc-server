namespace Doozy.Runtime.UIManager.Containers;

[AddComponentMenu("UI/Containers/UIContainer")]
[RequireComponent(typeof(RectTransform))]
[RequireComponent(typeof(Canvas))]
[SelectionBase]
public class UIContainer : MonoBehaviour, ICanvasElement, IUseMultiplayerInfo
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Action<Progressor> <>9__165_0; //Field offset: 0x8
		public static Action<Progressor> <>9__165_1; //Field offset: 0x10
		public static Action<Progressor> <>9__165_2; //Field offset: 0x18
		public static Action<Progressor> <>9__165_3; //Field offset: 0x20
		public static Action<Progressor> <>9__165_4; //Field offset: 0x28
		public static Action<Progressor> <>9__165_5; //Field offset: 0x30
		public static Action<Progressor> <>9__165_6; //Field offset: 0x38
		public static Action<Progressor> <>9__165_7; //Field offset: 0x40
		public static Action<Progressor> <>9__165_8; //Field offset: 0x48
		public static Action<Progressor> <>9__165_9; //Field offset: 0x50
		public static Action<Progressor> <>9__165_10; //Field offset: 0x58
		public static Action<Progressor> <>9__165_11; //Field offset: 0x60
		public static Action<Progressor> <>9__165_12; //Field offset: 0x68
		public static Action<Progressor> <>9__165_13; //Field offset: 0x70
		public static Action<Progressor> <>9__165_14; //Field offset: 0x78
		public static Action<Progressor> <>9__165_15; //Field offset: 0x80
		public static Action<Progressor> <>9__165_16; //Field offset: 0x88
		public static Action<Progressor> <>9__165_17; //Field offset: 0x90
		public static Action<Progressor> <>9__165_18; //Field offset: 0x98
		public static Action<Progressor> <>9__165_19; //Field offset: 0xA0
		public static Action<Progressor> <>9__165_20; //Field offset: 0xA8
		public static Action<Progressor> <>9__165_21; //Field offset: 0xB0
		public static Func<Progressor, FloatReaction> <>9__199_0; //Field offset: 0xB8
		public static Func<Progressor, FloatReaction> <>9__199_1; //Field offset: 0xC0
		public static Func<Progressor, FloatReaction> <>9__200_0; //Field offset: 0xC8
		public static Func<Progressor, FloatReaction> <>9__200_1; //Field offset: 0xD0

		private static <>c() { }

		public <>c() { }

		internal FloatReaction <CalculateTotalHideDuration>b__200_0(Progressor p) { }

		internal FloatReaction <CalculateTotalHideDuration>b__200_1(Progressor p) { }

		internal FloatReaction <CalculateTotalShowDuration>b__199_0(Progressor p) { }

		internal FloatReaction <CalculateTotalShowDuration>b__199_1(Progressor p) { }

		internal void <ExecutedCommand>b__165_0(Progressor p) { }

		internal void <ExecutedCommand>b__165_1(Progressor p) { }

		internal void <ExecutedCommand>b__165_10(Progressor p) { }

		internal void <ExecutedCommand>b__165_11(Progressor p) { }

		internal void <ExecutedCommand>b__165_12(Progressor p) { }

		internal void <ExecutedCommand>b__165_13(Progressor p) { }

		internal void <ExecutedCommand>b__165_14(Progressor p) { }

		internal void <ExecutedCommand>b__165_15(Progressor p) { }

		internal void <ExecutedCommand>b__165_16(Progressor p) { }

		internal void <ExecutedCommand>b__165_17(Progressor p) { }

		internal void <ExecutedCommand>b__165_18(Progressor p) { }

		internal void <ExecutedCommand>b__165_19(Progressor p) { }

		internal void <ExecutedCommand>b__165_2(Progressor p) { }

		internal void <ExecutedCommand>b__165_20(Progressor p) { }

		internal void <ExecutedCommand>b__165_21(Progressor p) { }

		internal void <ExecutedCommand>b__165_3(Progressor p) { }

		internal void <ExecutedCommand>b__165_4(Progressor p) { }

		internal void <ExecutedCommand>b__165_5(Progressor p) { }

		internal void <ExecutedCommand>b__165_6(Progressor p) { }

		internal void <ExecutedCommand>b__165_7(Progressor p) { }

		internal void <ExecutedCommand>b__165_8(Progressor p) { }

		internal void <ExecutedCommand>b__165_9(Progressor p) { }

	}

	[CompilerGenerated]
	private sealed class <AutoHideEnumerator>d__197 : IEnumerator<Single>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private float <>2__current; //Field offset: 0x14
		public UIContainer <>4__this; //Field offset: 0x18

		private override float System.Collections.Generic.IEnumerator<System.Single>.Current
		{
			[DebuggerHidden]
			private get { } //Length: 6
		}

		private override object System.Collections.IEnumerator.Current
		{
			[DebuggerHidden]
			private get { } //Length: 76
		}

		[DebuggerHidden]
		public <AutoHideEnumerator>d__197(int <>1__state) { }

		private override bool MoveNext() { }

		[DebuggerHidden]
		private override float System.Collections.Generic.IEnumerator<System.Single>.get_Current() { }

		[DebuggerHidden]
		private override object System.Collections.IEnumerator.get_Current() { }

		[DebuggerHidden]
		private override void System.Collections.IEnumerator.Reset() { }

		[DebuggerHidden]
		private override void System.IDisposable.Dispose() { }

	}

	[CompilerGenerated]
	private sealed class <DisableGameObjectWithDelay>d__194 : IEnumerator<Single>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private float <>2__current; //Field offset: 0x14
		public UIContainer <>4__this; //Field offset: 0x18

		private override float System.Collections.Generic.IEnumerator<System.Single>.Current
		{
			[DebuggerHidden]
			private get { } //Length: 6
		}

		private override object System.Collections.IEnumerator.Current
		{
			[DebuggerHidden]
			private get { } //Length: 76
		}

		[DebuggerHidden]
		public <DisableGameObjectWithDelay>d__194(int <>1__state) { }

		private override bool MoveNext() { }

		[DebuggerHidden]
		private override float System.Collections.Generic.IEnumerator<System.Single>.get_Current() { }

		[DebuggerHidden]
		private override object System.Collections.IEnumerator.get_Current() { }

		[DebuggerHidden]
		private override void System.Collections.IEnumerator.Reset() { }

		[DebuggerHidden]
		private override void System.IDisposable.Dispose() { }

	}

	[CompilerGenerated]
	private sealed class <IsHiding>d__184 : IEnumerator<Single>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private float <>2__current; //Field offset: 0x14
		public UIContainer <>4__this; //Field offset: 0x18
		public bool triggerCallbacks; //Field offset: 0x20

		private override float System.Collections.Generic.IEnumerator<System.Single>.Current
		{
			[DebuggerHidden]
			private get { } //Length: 6
		}

		private override object System.Collections.IEnumerator.Current
		{
			[DebuggerHidden]
			private get { } //Length: 76
		}

		[DebuggerHidden]
		public <IsHiding>d__184(int <>1__state) { }

		private override bool MoveNext() { }

		[DebuggerHidden]
		private override float System.Collections.Generic.IEnumerator<System.Single>.get_Current() { }

		[DebuggerHidden]
		private override object System.Collections.IEnumerator.get_Current() { }

		[DebuggerHidden]
		private override void System.Collections.IEnumerator.Reset() { }

		[DebuggerHidden]
		private override void System.IDisposable.Dispose() { }

	}

	[CompilerGenerated]
	private sealed class <IsShowing>d__178 : IEnumerator<Single>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private float <>2__current; //Field offset: 0x14
		public UIContainer <>4__this; //Field offset: 0x18
		public bool triggerCallbacks; //Field offset: 0x20

		private override float System.Collections.Generic.IEnumerator<System.Single>.Current
		{
			[DebuggerHidden]
			private get { } //Length: 6
		}

		private override object System.Collections.IEnumerator.Current
		{
			[DebuggerHidden]
			private get { } //Length: 76
		}

		[DebuggerHidden]
		public <IsShowing>d__178(int <>1__state) { }

		private override bool MoveNext() { }

		[DebuggerHidden]
		private override float System.Collections.Generic.IEnumerator<System.Single>.get_Current() { }

		[DebuggerHidden]
		private override object System.Collections.IEnumerator.get_Current() { }

		[DebuggerHidden]
		private override void System.Collections.IEnumerator.Reset() { }

		[DebuggerHidden]
		private override void System.IDisposable.Dispose() { }

	}

	public const string k_StreamCategory = "UIContainer"; //Field offset: 0x0
	public const float k_DefaultAnimationDuration = 0,3; //Field offset: 0x0
	[SerializeField]
	private MultiplayerInfo MultiplayerInfo; //Field offset: 0x20
	private Canvas m_Canvas; //Field offset: 0x28
	private CanvasGroup m_CanvasGroup; //Field offset: 0x30
	private GraphicRaycaster m_GraphicRaycaster; //Field offset: 0x38
	private RectTransform m_RectTransform; //Field offset: 0x40
	[CompilerGenerated]
	private bool <hasCanvas>k__BackingField; //Field offset: 0x48
	[CompilerGenerated]
	private bool <hasGraphicRaycaster>k__BackingField; //Field offset: 0x49
	[CompilerGenerated]
	private bool <hasCanvasGroup>k__BackingField; //Field offset: 0x4A
	public ContainerBehaviour OnStartBehaviour; //Field offset: 0x4C
	private int m_LastFrameVisibilityStateChanged; //Field offset: 0x50
	protected VisibilityState VisibilityState; //Field offset: 0x54
	public ModyEvent OnShowCallback; //Field offset: 0x58
	public ModyEvent OnVisibleCallback; //Field offset: 0x60
	public ModyEvent OnHideCallback; //Field offset: 0x68
	public ModyEvent OnHiddenCallback; //Field offset: 0x70
	public VisibilityStateEvent OnVisibilityChangedCallback; //Field offset: 0x78
	[SerializeField]
	private List<Progressor> ShowProgressors; //Field offset: 0x80
	[SerializeField]
	private List<Progressor> HideProgressors; //Field offset: 0x88
	[SerializeField]
	private List<Progressor> ShowHideProgressors; //Field offset: 0x90
	[CompilerGenerated]
	private UnityAction<ShowHideExecute> <showHideExecute>k__BackingField; //Field offset: 0x98
	private bool _hasAwoken; //Field offset: 0xA0
	[CompilerGenerated]
	private Nullable<ShowHideExecute> <previouslyExecutedCommand>k__BackingField; //Field offset: 0xA4
	[CompilerGenerated]
	private Nullable<ShowHideExecute> <oppositeExecutedCommand>k__BackingField; //Field offset: 0xAC
	public Vector3 CustomStartPosition; //Field offset: 0xB4
	public bool UseCustomStartPosition; //Field offset: 0xC0
	public bool AutoHideAfterShow; //Field offset: 0xC1
	public float AutoHideAfterShowDelay; //Field offset: 0xC4
	public bool DisableGameObjectWhenHidden; //Field offset: 0xC8
	public bool DisableCanvasWhenHidden; //Field offset: 0xC9
	public bool DisableGraphicRaycasterWhenHidden; //Field offset: 0xCA
	public bool HandleCanvasGroupBlockRaycasts; //Field offset: 0xCB
	public bool ClearSelectedOnShow; //Field offset: 0xCC
	public bool ClearSelectedOnHide; //Field offset: 0xCD
	public bool AutoSelectAfterShow; //Field offset: 0xCE
	public GameObject AutoSelectTarget; //Field offset: 0xD0
	private HashSet<Reaction> m_ShowReactions; //Field offset: 0xD8
	private HashSet<Reaction> m_HideReactions; //Field offset: 0xE0
	private CoroutineHandle m_AutoHideCoroutine; //Field offset: 0xE8
	private CoroutineHandle m_CoroutineIsShowing; //Field offset: 0xEC
	private CoroutineHandle m_CoroutineIsHiding; //Field offset: 0xF0
	private CoroutineHandle m_DisableGameObjectWithDelayCoroutine; //Field offset: 0xF4
	private CoroutineHandle m_DelayedShowCoroutine; //Field offset: 0xF8
	private CoroutineHandle m_DelayedHideCoroutine; //Field offset: 0xFC
	protected MultiplayerEventSystem MultiplayerEventSystem; //Field offset: 0x100

	public bool anyAnimationIsActive
	{
		 get { } //Length: 74
	}

	public bool anyHideAnimationIsActive
	{
		 get { } //Length: 35
	}

	public bool anyHideProgressorIsActive
	{
		 get { } //Length: 35
	}

	public bool anyProgressorIsActive
	{
		 get { } //Length: 114
	}

	public bool anyShowAnimationIsActive
	{
		 get { } //Length: 35
	}

	public bool anyShowHideProgressorIsActive
	{
		 get { } //Length: 35
	}

	public bool anyShowProgressorIsActive
	{
		 get { } //Length: 35
	}

	public Canvas canvas
	{
		 get { } //Length: 340
	}

	public CanvasGroup canvasGroup
	{
		 get { } //Length: 340
	}

	public GraphicRaycaster graphicRaycaster
	{
		 get { } //Length: 340
	}

	public bool hasCallbacks
	{
		 get { } //Length: 290
	}

	public private bool hasCanvas
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 4
	}

	public private bool hasCanvasGroup
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 4
	}

	public private bool hasGraphicRaycaster
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 4
	}

	public bool hasHideProgressors
	{
		 get { } //Length: 75
	}

	public bool hasHideReactions
	{
		 get { } //Length: 96
	}

	public override bool hasMultiplayerInfo
	{
		 get { } //Length: 202
	}

	public bool hasOnHiddenCallbacks
	{
		 get { } //Length: 32
	}

	public bool hasOnHideCallbacks
	{
		 get { } //Length: 32
	}

	public bool hasOnShowCallbacks
	{
		 get { } //Length: 32
	}

	public bool hasOnVisibilityChangedCallbacks
	{
		 get { } //Length: 92
	}

	public bool hasOnVisibleCallbacks
	{
		 get { } //Length: 32
	}

	public bool hasProgressors
	{
		 get { } //Length: 195
	}

	public bool hasShowHideProgressors
	{
		 get { } //Length: 75
	}

	public bool hasShowProgressors
	{
		 get { } //Length: 75
	}

	public bool hasShowReactions
	{
		 get { } //Length: 96
	}

	public List<Progressor> hideProgressors
	{
		 get { } //Length: 191
	}

	internal HashSet<Reaction> hideReactions
	{
		internal get { } //Length: 191
	}

	public static UIManagerInputSettings inputSettings
	{
		 get { } //Length: 53
	}

	public bool inTransition
	{
		 get { } //Length: 18
	}

	public bool isHidden
	{
		 get { } //Length: 8
	}

	public bool isHiding
	{
		 get { } //Length: 8
	}

	public bool isShowing
	{
		 get { } //Length: 8
	}

	public bool isVisible
	{
		 get { } //Length: 8
	}

	public override MultiplayerInfo multiplayerInfo
	{
		 get { } //Length: 5
	}

	public static bool multiplayerMode
	{
		 get { } //Length: 68
	}

	public private Nullable<ShowHideExecute> oppositeExecutedCommand
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 8
	}

	public int playerIndex
	{
		 get { } //Length: 172
	}

	public private Nullable<ShowHideExecute> previouslyExecutedCommand
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 8
	}

	public RectTransform rectTransform
	{
		 get { } //Length: 340
	}

	public UnityAction<ShowHideExecute> showHideExecute
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 82
	}

	public List<Progressor> showHideProgressors
	{
		 get { } //Length: 191
	}

	public List<Progressor> showProgressors
	{
		 get { } //Length: 191
	}

	internal HashSet<Reaction> showReactions
	{
		internal get { } //Length: 191
	}

	public float totalDurationForHide
	{
		 get { } //Length: 7
	}

	public float totalDurationForShow
	{
		 get { } //Length: 7
	}

	public private VisibilityState visibilityState
	{
		 get { } //Length: 4
		private set { } //Length: 11
	}

	public UIContainer() { }

	private bool AnyActive(HashSet<Reaction> reactions) { }

	private bool AnyProgressorsActive(List<Progressor> progressors) { }

	[IteratorStateMachine(typeof(<AutoHideEnumerator>d__197))]
	private IEnumerator<Single> AutoHideEnumerator() { }

	protected override void Awake() { }

	private static float CalculateTotalDurationForReactions(IEnumerable<Reaction> reactions, Reaction[] others) { }

	private float CalculateTotalHideDuration() { }

	private float CalculateTotalShowDuration() { }

	[IteratorStateMachine(typeof(<DisableGameObjectWithDelay>d__194))]
	private IEnumerator<Single> DisableGameObjectWithDelay() { }

	private void ExecutedCommand(ShowHideExecute command) { }

	private void ExecuteOnHidden(bool triggerCallbacks) { }

	private void ExecuteOnHide(bool triggerCallbacks) { }

	private void ExecuteOnShow(bool triggerCallbacks) { }

	private void ExecuteOnVisible(bool triggerCallbacks) { }

	public void ForceInvalidateVisibilityState() { }

	public bool get_anyAnimationIsActive() { }

	public bool get_anyHideAnimationIsActive() { }

	public bool get_anyHideProgressorIsActive() { }

	public bool get_anyProgressorIsActive() { }

	public bool get_anyShowAnimationIsActive() { }

	public bool get_anyShowHideProgressorIsActive() { }

	public bool get_anyShowProgressorIsActive() { }

	public Canvas get_canvas() { }

	public CanvasGroup get_canvasGroup() { }

	public GraphicRaycaster get_graphicRaycaster() { }

	public bool get_hasCallbacks() { }

	[CompilerGenerated]
	public bool get_hasCanvas() { }

	[CompilerGenerated]
	public bool get_hasCanvasGroup() { }

	[CompilerGenerated]
	public bool get_hasGraphicRaycaster() { }

	public bool get_hasHideProgressors() { }

	public bool get_hasHideReactions() { }

	public override bool get_hasMultiplayerInfo() { }

	public bool get_hasOnHiddenCallbacks() { }

	public bool get_hasOnHideCallbacks() { }

	public bool get_hasOnShowCallbacks() { }

	public bool get_hasOnVisibilityChangedCallbacks() { }

	public bool get_hasOnVisibleCallbacks() { }

	public bool get_hasProgressors() { }

	public bool get_hasShowHideProgressors() { }

	public bool get_hasShowProgressors() { }

	public bool get_hasShowReactions() { }

	public List<Progressor> get_hideProgressors() { }

	internal HashSet<Reaction> get_hideReactions() { }

	public static UIManagerInputSettings get_inputSettings() { }

	public bool get_inTransition() { }

	public bool get_isHidden() { }

	public bool get_isHiding() { }

	public bool get_isShowing() { }

	public bool get_isVisible() { }

	public override MultiplayerInfo get_multiplayerInfo() { }

	public static bool get_multiplayerMode() { }

	[CompilerGenerated]
	public Nullable<ShowHideExecute> get_oppositeExecutedCommand() { }

	public int get_playerIndex() { }

	[CompilerGenerated]
	public Nullable<ShowHideExecute> get_previouslyExecutedCommand() { }

	public RectTransform get_rectTransform() { }

	[CompilerGenerated]
	public UnityAction<ShowHideExecute> get_showHideExecute() { }

	public List<Progressor> get_showHideProgressors() { }

	public List<Progressor> get_showProgressors() { }

	internal HashSet<Reaction> get_showReactions() { }

	public float get_totalDurationForHide() { }

	public float get_totalDurationForShow() { }

	public VisibilityState get_visibilityState() { }

	public override void GraphicUpdateComplete() { }

	public override void Hide(bool triggerCallbacks) { }

	public override void Hide() { }

	public override void InstantHide() { }

	public override void InstantHide(bool triggerCallbacks) { }

	public override void InstantShow() { }

	public override void InstantShow(bool triggerCallbacks) { }

	public override void InstantToggle(bool triggerCallbacks) { }

	public override void InstantToggle() { }

	public override bool IsDestroyed() { }

	[IteratorStateMachine(typeof(<IsHiding>d__184))]
	private IEnumerator<Single> IsHiding(bool triggerCallbacks) { }

	private static bool IsShow(ShowHideExecute command) { }

	[IteratorStateMachine(typeof(<IsShowing>d__178))]
	private IEnumerator<Single> IsShowing(bool triggerCallbacks) { }

	public override void LayoutComplete() { }

	protected override void OnDestroy() { }

	protected override void OnDisable() { }

	protected override void OnEnable() { }

	public override void Rebuild(CanvasUpdate executing) { }

	protected void RecordExecutedCommand(ShowHideExecute command) { }

	protected override void RunBehaviour(ContainerBehaviour behaviour) { }

	[CompilerGenerated]
	private void set_hasCanvas(bool value) { }

	[CompilerGenerated]
	private void set_hasCanvasGroup(bool value) { }

	[CompilerGenerated]
	private void set_hasGraphicRaycaster(bool value) { }

	[CompilerGenerated]
	private void set_oppositeExecutedCommand(Nullable<ShowHideExecute> value) { }

	[CompilerGenerated]
	private void set_previouslyExecutedCommand(Nullable<ShowHideExecute> value) { }

	[CompilerGenerated]
	public void set_showHideExecute(UnityAction<ShowHideExecute> value) { }

	private void set_visibilityState(VisibilityState value) { }

	public override void SetCustomStartPosition(Vector3 startPosition, bool jumpToPosition = true) { }

	public override void SetMultiplayerInfo(MultiplayerInfo reference) { }

	protected override void SetSelected(GameObject selectable) { }

	internal void SetVisibility(VisibilityState state, bool triggerCallbacks) { }

	public override void Show() { }

	public override void Show(bool triggerCallbacks) { }

	protected override void Start() { }

	private void StartAutoHide() { }

	private void StartDelayedHideCoroutine(bool triggerCallbacks) { }

	private void StartDelayedShowCoroutine(bool triggerCallbacks) { }

	private void StartDisableGameObject() { }

	private void StopAutoHide() { }

	private void StopDelayedHideCoroutine() { }

	private void StopDelayedShowCoroutine() { }

	private void StopDisableGameObject() { }

	private void StopIsHidingCoroutine() { }

	private void StopIsShowingCoroutine() { }

	public override void Toggle() { }

	public override void Toggle(bool triggerCallbacks) { }

	private void Uncapped_StopAllCoroutine() { }

	private override Transform UnityEngine.UI.ICanvasElement.get_transform() { }

}

