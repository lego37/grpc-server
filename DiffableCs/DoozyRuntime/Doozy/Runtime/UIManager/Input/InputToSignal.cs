namespace Doozy.Runtime.UIManager.Input;

[AddComponentMenu("Input/Input To Signal")]
public class InputToSignal : MonoBehaviour
{
	[CompilerGenerated]
	private static readonly HashSet<InputToSignal> <database>k__BackingField; //Field offset: 0x0
	[SerializeField]
	private bool AutoConnect; //Field offset: 0x20
	[SerializeField]
	private InputSystemUIInputModule UIInputModule; //Field offset: 0x28
	[SerializeField]
	private PlayerInput PlayerInput; //Field offset: 0x30
	[SerializeField]
	private int PlayerIndex; //Field offset: 0x38
	[SerializeField]
	private UIInputActionName InputActionName; //Field offset: 0x3C
	[SerializeField]
	private string CustomInputActionName; //Field offset: 0x40
	private InputAction m_Action; //Field offset: 0x48
	private bool m_IsConnected; //Field offset: 0x50

	public InputAction action
	{
		 get { } //Length: 5
	}

	public bool autoConnect
	{
		 get { } //Length: 5
	}

	[ClearOnReload(True)]
	public static HashSet<InputToSignal> database
	{
		[CompilerGenerated]
		 get { } //Length: 83
	}

	public bool hasCustomActionName
	{
		 get { } //Length: 8
	}

	public bool hasPlayerInput
	{
		 get { } //Length: 202
	}

	public bool hasUIInputModule
	{
		 get { } //Length: 202
	}

	public string inputActionName
	{
		 get { } //Length: 103
	}

	public static UIManagerInputSettings inputSettings
	{
		 get { } //Length: 53
	}

	public bool isConnected
	{
		 get { } //Length: 5
	}

	public int playerIndex
	{
		 get { } //Length: 236
	}

	public PlayerInput playerInput
	{
		 get { } //Length: 5
	}

	public InputSystemUIInputModule uiInputModule
	{
		 get { } //Length: 5
	}

	private static InputToSignal() { }

	public InputToSignal() { }

	private void Awake() { }

	public static void CleanDatabase() { }

	public InputToSignal Connect() { }

	public InputToSignal ConnectToAction(UIInputActionName actionName) { }

	public InputToSignal ConnectToCustomAction(InputAction inputAction) { }

	public InputToSignal ConnectToCustomAction(string actionName) { }

	public InputToSignal Disconnect() { }

	public InputAction get_action() { }

	public bool get_autoConnect() { }

	[CompilerGenerated]
	public static HashSet<InputToSignal> get_database() { }

	public bool get_hasCustomActionName() { }

	public bool get_hasPlayerInput() { }

	public bool get_hasUIInputModule() { }

	public string get_inputActionName() { }

	public static UIManagerInputSettings get_inputSettings() { }

	public bool get_isConnected() { }

	public int get_playerIndex() { }

	public PlayerInput get_playerInput() { }

	public InputSystemUIInputModule get_uiInputModule() { }

	private void GetReferences() { }

	private ValueTuple<Boolean, String> IsValid() { }

	private void OnActionPerformed(CallbackContext context) { }

	private void OnDestroy() { }

	private void OnDisable() { }

	private void OnEnable() { }

	private void Reset() { }

}

