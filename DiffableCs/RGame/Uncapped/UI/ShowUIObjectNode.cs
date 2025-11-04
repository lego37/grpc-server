namespace Uncapped.UI;

[NodyMenuPath("RGame", "ShowUIObject")]
public sealed class ShowUIObjectNode : SimpleNode, IInjectMenuDependencies
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Action<StreamNodyListener> <>9__44_0; //Field offset: 0x8

		private static <>c() { }

		public <>c() { }

		internal void <StopListeners>b__44_0(StreamNodyListener listener) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass41_0
	{
		public ShowUIObjectNode <>4__this; //Field offset: 0x10
		public FlowPort targetPort; //Field offset: 0x18

		public <>c__DisplayClass41_0() { }

		internal void <StartTimer>b__0() { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass43_0
	{
		public FlowPort port; //Field offset: 0x10
		public ShowUIObjectNode <>4__this; //Field offset: 0x18

		public <>c__DisplayClass43_0() { }

		internal void <StartListeners>b__0() { }

	}

	public SignalPayload[] Payloads; //Field offset: 0xB0
	public ShowUIObject[] ShowUIObject; //Field offset: 0xB8
	public ClearBehaviour ClearBehaviour; //Field offset: 0xC0
	public bool SelfClearOnExit; //Field offset: 0xC4
	private IUIObjectPool _pool; //Field offset: 0xC8
	private SignalRouter _signalRouter; //Field offset: 0xD0
	private IMenuFlowController _flowController; //Field offset: 0xD8
	private string _fromPort; //Field offset: 0xE0
	private UIObject[] _uiObject; //Field offset: 0xE8
	[CompilerGenerated]
	private List<StreamNodyListener> <StreamListeners>k__BackingField; //Field offset: 0xF0
	[CompilerGenerated]
	private UIButtonNodyListener <UIButtonListener>k__BackingField; //Field offset: 0xF8
	[CompilerGenerated]
	private UIToggleNodyListener <UIToggleListener>k__BackingField; //Field offset: 0x100
	[CompilerGenerated]
	private UIViewNodyListener <UIViewListener>k__BackingField; //Field offset: 0x108
	[CompilerGenerated]
	private FloatReaction <TimerReaction>k__BackingField; //Field offset: 0x110

	public bool CanGoBack
	{
		 get { } //Length: 241
	}

	public virtual bool showClearGraphHistoryInEditor
	{
		 get { } //Length: 3
	}

	public virtual bool showPassthroughInEditor
	{
		 get { } //Length: 3
	}

	private List<StreamNodyListener> StreamListeners
	{
		[CompilerGenerated]
		private get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 82
	}

	private FloatReaction TimerReaction
	{
		[CompilerGenerated]
		private get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 82
	}

	private UIButtonNodyListener UIButtonListener
	{
		[CompilerGenerated]
		private get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 82
	}

	private UIToggleNodyListener UIToggleListener
	{
		[CompilerGenerated]
		private get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 82
	}

	private UIViewNodyListener UIViewListener
	{
		[CompilerGenerated]
		private get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 82
	}

	public ShowUIObjectNode() { }

	[CompilerGenerated]
	private bool <OnEnter>b__38_0(string x) { }

	public virtual FlowPort AddOutputPort(PortCapacity capacity = 0) { }

	public void CleanUp(bool goingBackwards, bool isInstant = false) { }

	public bool get_CanGoBack() { }

	public virtual bool get_showClearGraphHistoryInEditor() { }

	public virtual bool get_showPassthroughInEditor() { }

	[CompilerGenerated]
	private List<StreamNodyListener> get_StreamListeners() { }

	[CompilerGenerated]
	private FloatReaction get_TimerReaction() { }

	[CompilerGenerated]
	private UIButtonNodyListener get_UIButtonListener() { }

	[CompilerGenerated]
	private UIToggleNodyListener get_UIToggleListener() { }

	[CompilerGenerated]
	private UIViewNodyListener get_UIViewListener() { }

	public bool GoBack(bool isInstant) { }

	public virtual void OnEnter(FlowNode previousNode = null, FlowPort previousPort = null) { }

	public virtual void OnExit(bool goingBackwards) { }

	public void OnNavigationBack(UIBackSignal uiBackSignal) { }

	private void OnUIButtonSignal(UIButtonSignalData data) { }

	private void OnUIToggleSignal(UIToggleSignalData data) { }

	private void OnUIViewSignal(UIViewSignalData data) { }

	[CompilerGenerated]
	private void set_StreamListeners(List<StreamNodyListener> value) { }

	[CompilerGenerated]
	private void set_TimerReaction(FloatReaction value) { }

	[CompilerGenerated]
	private void set_UIButtonListener(UIButtonNodyListener value) { }

	[CompilerGenerated]
	private void set_UIToggleListener(UIToggleNodyListener value) { }

	[CompilerGenerated]
	private void set_UIViewListener(UIViewNodyListener value) { }

	public void SetModel(int index, object model) { }

	private void StartListeners() { }

	private void StartTimer() { }

	private void StopListeners() { }

	private void StopTimer() { }

	public virtual string ToString() { }

	private override void Uncapped.UI.IInjectMenuDependencies.Inject(IMenuDependenciesProvider dependencies) { }

}

