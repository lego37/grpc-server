namespace Doozy.Runtime.UIManager.Nodes;

[NodyMenuPath("UI Manager", "Portal")]
public sealed class PortalNode : GlobalNode
{
	internal enum TriggerCondition
	{
		Signal = 0,
		UIButton = 1,
		UIToggle = 2,
		UIView = 3,
	}

	public TriggerCondition Trigger; //Field offset: 0xB0
	public SignalPayload SignalPayload; //Field offset: 0xB8
	public UIButtonId ButtonId; //Field offset: 0xC0
	public UIToggleId ToggleId; //Field offset: 0xC8
	public CommandToggle CommandToggle; //Field offset: 0xD0
	public UIViewId ViewId; //Field offset: 0xD8
	public CommandShowHide CommandShowHide; //Field offset: 0xE0
	[CompilerGenerated]
	private StreamNodyListener <streamListener>k__BackingField; //Field offset: 0xE8
	[CompilerGenerated]
	private UIButtonNodyListener <uiButtonListener>k__BackingField; //Field offset: 0xF0
	[CompilerGenerated]
	private UIToggleNodyListener <uiToggleListener>k__BackingField; //Field offset: 0xF8
	[CompilerGenerated]
	private UIViewNodyListener <uiViewListener>k__BackingField; //Field offset: 0x100

	public bool allViews
	{
		 get { } //Length: 74
	}

	public bool isBackButton
	{
		 get { } //Length: 146
	}

	public virtual bool showClearGraphHistoryInEditor
	{
		 get { } //Length: 3
	}

	private StreamNodyListener streamListener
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

	public bool viewsCategory
	{
		 get { } //Length: 59
	}

	public PortalNode() { }

	public bool get_allViews() { }

	public bool get_isBackButton() { }

	public virtual bool get_showClearGraphHistoryInEditor() { }

	[CompilerGenerated]
	private StreamNodyListener get_streamListener() { }

	[CompilerGenerated]
	private UIButtonNodyListener get_uiButtonListener() { }

	[CompilerGenerated]
	private UIToggleNodyListener get_uiToggleListener() { }

	[CompilerGenerated]
	private UIViewNodyListener get_uiViewListener() { }

	public bool get_viewsCategory() { }

	public string InfoString() { }

	public virtual void OnEnter(FlowNode previousNode = null, FlowPort previousPort = null) { }

	public virtual void OnExit(bool goingBackwards) { }

	private void OnSignal() { }

	private void OnUIButtonSignal(UIButtonSignalData data) { }

	private void OnUIToggleSignal(UIToggleSignalData data) { }

	private void OnUIViewSignal(UIViewSignalData data) { }

	[CompilerGenerated]
	private void set_streamListener(StreamNodyListener value) { }

	[CompilerGenerated]
	private void set_uiButtonListener(UIButtonNodyListener value) { }

	[CompilerGenerated]
	private void set_uiToggleListener(UIToggleNodyListener value) { }

	[CompilerGenerated]
	private void set_uiViewListener(UIViewNodyListener value) { }

	public virtual void Start() { }

	private void StartListeners() { }

	public virtual void Stop() { }

	private void StopListeners() { }

}

