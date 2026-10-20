namespace Doozy.Runtime.UIManager.Listeners;

[AddComponentMenu("UI/Components/Listeners/UIToggle Listener")]
public class UIToggleListener : BaseListener, IUseMultiplayerInfo
{
	[SerializeField]
	private UIToggleId ToggleId; //Field offset: 0x38
	[SerializeField]
	private CommandToggle Command; //Field offset: 0x40
	[CompilerGenerated]
	private readonly UnityAction<UIToggleSignalData> <signalCallback>k__BackingField; //Field offset: 0x48
	[SerializeField]
	private MultiplayerInfo MultiplayerInfo; //Field offset: 0x50

	public CommandToggle command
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

	public UnityAction<UIToggleSignalData> signalCallback
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public UIToggleId toggleId
	{
		 get { } //Length: 5
	}

	public UIToggleListener() { }

	protected virtual void ConnectReceiver() { }

	protected virtual void DisconnectReceiver() { }

	public CommandToggle get_command() { }

	public override bool get_hasMultiplayerInfo() { }

	public static UIManagerInputSettings get_inputSettings() { }

	public override MultiplayerInfo get_multiplayerInfo() { }

	public static bool get_multiplayerMode() { }

	public int get_playerIndex() { }

	[CompilerGenerated]
	public UnityAction<UIToggleSignalData> get_signalCallback() { }

	public UIToggleId get_toggleId() { }

	private void OnDisable() { }

	private void OnEnable() { }

	protected virtual void ProcessSignal(Signal signal) { }

	public override void SetMultiplayerInfo(MultiplayerInfo reference) { }

}

