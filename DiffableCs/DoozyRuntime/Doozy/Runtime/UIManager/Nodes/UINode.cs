namespace Doozy.Runtime.UIManager.Nodes;

[NodyMenuPath("UI Manager", "UI")]
public sealed class UINode : SimpleNode
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Action<StreamNodyListener> <>9__42_0; //Field offset: 0x8

		private static <>c() { }

		public <>c() { }

		internal void <StopListeners>b__42_0(StreamNodyListener listener) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass39_0
	{
		public UINode <>4__this; //Field offset: 0x10
		public FlowPort targetPort; //Field offset: 0x18

		public <>c__DisplayClass39_0() { }

		internal void <StartTimer>b__0() { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass41_0
	{
		public FlowPort port; //Field offset: 0x10
		public UINode <>4__this; //Field offset: 0x18

		public <>c__DisplayClass41_0() { }

		internal void <StartListeners>b__0() { }

	}

	public List<UIViewShowHideOption> OnEnterShowViews; //Field offset: 0xB0
	public List<UIViewShowHideOption> OnEnterHideViews; //Field offset: 0xB8
	public List<UIViewShowHideOption> OnExitShowViews; //Field offset: 0xC0
	public List<UIViewShowHideOption> OnExitHideViews; //Field offset: 0xC8
	public bool OnEnterHideAllViews; //Field offset: 0xD0
	public bool OnExitHideAllViews; //Field offset: 0xD1
	[CompilerGenerated]
	private List<StreamNodyListener> <streamListeners>k__BackingField; //Field offset: 0xD8
	[CompilerGenerated]
	private BackButtonNodyListener <backButtonListener>k__BackingField; //Field offset: 0xE0
	[CompilerGenerated]
	private UIButtonNodyListener <uiButtonListener>k__BackingField; //Field offset: 0xE8
	[CompilerGenerated]
	private UIToggleNodyListener <uiToggleListener>k__BackingField; //Field offset: 0xF0
	[CompilerGenerated]
	private UIViewNodyListener <uiViewListener>k__BackingField; //Field offset: 0xF8
	[CompilerGenerated]
	private FloatReaction <timerReaction>k__BackingField; //Field offset: 0x100

	private BackButtonNodyListener backButtonListener
	{
		[CompilerGenerated]
		private get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 82
	}

	public bool canGoBack
	{
		 get { } //Length: 131
	}

	public virtual bool showClearGraphHistoryInEditor
	{
		 get { } //Length: 3
	}

	public virtual bool showPassthroughInEditor
	{
		 get { } //Length: 3
	}

	private List<StreamNodyListener> streamListeners
	{
		[CompilerGenerated]
		private get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 82
	}

	private FloatReaction timerReaction
	{
		[CompilerGenerated]
		private get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 82
	}

	private UIButtonNodyListener uiButtonListener
	{
		[CompilerGenerated]
		private get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 82
	}

	private UIToggleNodyListener uiToggleListener
	{
		[CompilerGenerated]
		private get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 82
	}

	private UIViewNodyListener uiViewListener
	{
		[CompilerGenerated]
		private get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 82
	}

	public UINode() { }

	[CompilerGenerated]
	private void <OnEnter>b__37_0(UIViewShowHideOption v) { }

	[CompilerGenerated]
	private void <OnEnter>b__37_1(UIViewShowHideOption v) { }

	[CompilerGenerated]
	private void <OnExit>b__38_0(UIViewShowHideOption v) { }

	[CompilerGenerated]
	private void <OnExit>b__38_1(UIViewShowHideOption v) { }

	public virtual FlowPort AddOutputPort(PortCapacity capacity = 0) { }

	[CompilerGenerated]
	private BackButtonNodyListener get_backButtonListener() { }

	public bool get_canGoBack() { }

	public virtual bool get_showClearGraphHistoryInEditor() { }

	public virtual bool get_showPassthroughInEditor() { }

	[CompilerGenerated]
	private List<StreamNodyListener> get_streamListeners() { }

	[CompilerGenerated]
	private FloatReaction get_timerReaction() { }

	[CompilerGenerated]
	private UIButtonNodyListener get_uiButtonListener() { }

	[CompilerGenerated]
	private UIToggleNodyListener get_uiToggleListener() { }

	[CompilerGenerated]
	private UIViewNodyListener get_uiViewListener() { }

	private void OnBackButton(Signal signal) { }

	public virtual void OnEnter(FlowNode previousNode = null, FlowPort previousPort = null) { }

	public virtual void OnExit(bool goingBackwards) { }

	private void OnUIButtonSignal(UIButtonSignalData data) { }

	private void OnUIToggleSignal(UIToggleSignalData data) { }

	private void OnUIViewSignal(UIViewSignalData data) { }

	[CompilerGenerated]
	private void set_backButtonListener(BackButtonNodyListener value) { }

	[CompilerGenerated]
	private void set_streamListeners(List<StreamNodyListener> value) { }

	[CompilerGenerated]
	private void set_timerReaction(FloatReaction value) { }

	[CompilerGenerated]
	private void set_uiButtonListener(UIButtonNodyListener value) { }

	[CompilerGenerated]
	private void set_uiToggleListener(UIToggleNodyListener value) { }

	[CompilerGenerated]
	private void set_uiViewListener(UIViewNodyListener value) { }

	private void StartListeners() { }

	private void StartTimer() { }

	private void StopListeners() { }

	private void StopTimer() { }

}

