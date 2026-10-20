namespace Doozy.Runtime.UIManager.Listeners;

[AddComponentMenu("UI/Containers/Listeners/UIView Listener")]
public class UIViewListener : BaseListener, IUseMultiplayerInfo
{
	[SerializeField]
	private UIViewId ViewId; //Field offset: 0x38
	[SerializeField]
	private CommandShowHide Command; //Field offset: 0x40
	[CompilerGenerated]
	private readonly UnityAction<UIViewSignalData> <signalCallback>k__BackingField; //Field offset: 0x48
	[SerializeField]
	private MultiplayerInfo MultiplayerInfo; //Field offset: 0x50

	public CommandShowHide command
	{
		 get { } //Length: 4
	}

	public override bool hasMultiplayerInfo
	{
		 get { } //Length: 202
	}

	public static UIManagerInputSettings inputSettings
	{
		 get { } //Length: 53
	}

	public override MultiplayerInfo multiplayerInfo
	{
		 get { } //Length: 5
	}

	public static bool multiplayerMode
	{
		 get { } //Length: 68
	}

	public int playerIndex
	{
		 get { } //Length: 360
	}

	public UnityAction<UIViewSignalData> signalCallback
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public UIViewId viewId
	{
		 get { } //Length: 5
	}

	public UIViewListener() { }

	protected virtual void ConnectReceiver() { }

	protected virtual void DisconnectReceiver() { }

	public CommandShowHide get_command() { }

	public override bool get_hasMultiplayerInfo() { }

	public static UIManagerInputSettings get_inputSettings() { }

	public override MultiplayerInfo get_multiplayerInfo() { }

	public static bool get_multiplayerMode() { }

	public int get_playerIndex() { }

	[CompilerGenerated]
	public UnityAction<UIViewSignalData> get_signalCallback() { }

	public UIViewId get_viewId() { }

	private void OnDisable() { }

	private void OnEnable() { }

	protected virtual void ProcessSignal(Signal signal) { }

	public override void SetMultiplayerInfo(MultiplayerInfo reference) { }

}

