namespace Doozy.Runtime.UIManager.Input;

[AddComponentMenu("Input/Multiplayer Info")]
public class MultiplayerInfo : MonoBehaviour
{
	[SerializeField]
	private bool AutoUpdate; //Field offset: 0x20
	[SerializeField]
	private int CustomPlayerIndex; //Field offset: 0x24
	[SerializeField]
	private bool UseCustomPlayerIndex; //Field offset: 0x28
	[SerializeField]
	private PlayerInput PlayerInput; //Field offset: 0x30

	public bool autoUpdate
	{
		 get { } //Length: 5
		 set { } //Length: 4
	}

	public int customPlayerIndex
	{
		 get { } //Length: 4
		 set { } //Length: 8
	}

	public bool hasPlayerInput
	{
		 get { } //Length: 202
	}

	public bool ignorePlayerIndex
	{
		 get { } //Length: 82
	}

	public static UIManagerInputSettings inputSettings
	{
		 get { } //Length: 53
	}

	public static bool multiplayerMode
	{
		 get { } //Length: 68
	}

	public int playerIndex
	{
		 get { } //Length: 302
	}

	public PlayerInput playerInput
	{
		 get { } //Length: 5
		 set { } //Length: 82
	}

	public bool useCustomPlayerIndex
	{
		 get { } //Length: 5
		 set { } //Length: 4
	}

	public MultiplayerInfo() { }

	private void Awake() { }

	public bool get_autoUpdate() { }

	public int get_customPlayerIndex() { }

	public bool get_hasPlayerInput() { }

	public bool get_ignorePlayerIndex() { }

	public static UIManagerInputSettings get_inputSettings() { }

	public static bool get_multiplayerMode() { }

	public int get_playerIndex() { }

	public PlayerInput get_playerInput() { }

	public bool get_useCustomPlayerIndex() { }

	private void GetReferences() { }

	private void Reset() { }

	public void set_autoUpdate(bool value) { }

	public void set_customPlayerIndex(int value) { }

	public void set_playerInput(PlayerInput value) { }

	public void set_useCustomPlayerIndex(bool value) { }

	public MultiplayerInfo SetAutoUpdate(bool value) { }

	public MultiplayerInfo SetCustomPlayerIndex(int value) { }

	public MultiplayerInfo SetPlayerInput(PlayerInput value) { }

	public MultiplayerInfo SetUseCustomPlayerIndex(bool value) { }

	public void UpdateReferences() { }

}

