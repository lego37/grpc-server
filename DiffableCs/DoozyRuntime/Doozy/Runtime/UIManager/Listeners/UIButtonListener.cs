namespace Doozy.Runtime.UIManager.Listeners;

[AddComponentMenu("UI/Components/UIButton Listener")]
public class UIButtonListener : BaseListener, IUseMultiplayerInfo
{
	[SerializeField]
	private UIButtonId ButtonId; //Field offset: 0x38
	[CompilerGenerated]
	private readonly UnityAction<UIButtonSignalData> <signalCallback>k__BackingField; //Field offset: 0x40
	[SerializeField]
	private MultiplayerInfo MultiplayerInfo; //Field offset: 0x48

	public UIButtonId buttonId
	{
		 get { } //Length: 5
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

	public UnityAction<UIButtonSignalData> signalCallback
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public UIButtonListener() { }

	protected virtual void ConnectReceiver() { }

	protected virtual void DisconnectReceiver() { }

	public UIButtonId get_buttonId() { }

	public override bool get_hasMultiplayerInfo() { }

	public static UIManagerInputSettings get_inputSettings() { }

	public override MultiplayerInfo get_multiplayerInfo() { }

	public static bool get_multiplayerMode() { }

	public int get_playerIndex() { }

	[CompilerGenerated]
	public UnityAction<UIButtonSignalData> get_signalCallback() { }

	private void OnDisable() { }

	private void OnEnable() { }

	protected virtual void ProcessSignal(Signal signal) { }

	public override void SetMultiplayerInfo(MultiplayerInfo reference) { }

}

