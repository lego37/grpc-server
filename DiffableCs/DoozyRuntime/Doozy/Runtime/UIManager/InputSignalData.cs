namespace Doozy.Runtime.UIManager;

public struct InputSignalData
{
	[CompilerGenerated]
	private readonly int <playerIndex>k__BackingField; //Field offset: 0x0
	[CompilerGenerated]
	private readonly CallbackContext <callbackContext>k__BackingField; //Field offset: 0x8
	[CompilerGenerated]
	private readonly PlayerInput <playerInput>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private readonly UIInputActionName <inputActionName>k__BackingField; //Field offset: 0x20

	public CallbackContext callbackContext
	{
		[CompilerGenerated]
		[IsReadOnly]
		 get { } //Length: 11
	}

	public bool hasPlayerInput
	{
		 get { } //Length: 202
	}

	public bool ignorePlayerIndex
	{
		 get { } //Length: 75
	}

	public UIInputActionName inputActionName
	{
		[CompilerGenerated]
		[IsReadOnly]
		 get { } //Length: 4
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
		[CompilerGenerated]
		[IsReadOnly]
		 get { } //Length: 3
	}

	public PlayerInput playerInput
	{
		[CompilerGenerated]
		[IsReadOnly]
		 get { } //Length: 5
	}

	public InputSignalData(UIInputActionName inputActionName, int playerIndex) { }

	public InputSignalData(UIInputActionName inputActionName, CallbackContext callbackContext, int playerIndex, PlayerInput playerInput = null) { }

	[CompilerGenerated]
	[IsReadOnly]
	public CallbackContext get_callbackContext() { }

	public bool get_hasPlayerInput() { }

	public bool get_ignorePlayerIndex() { }

	[CompilerGenerated]
	[IsReadOnly]
	public UIInputActionName get_inputActionName() { }

	public static UIManagerInputSettings get_inputSettings() { }

	public static bool get_multiplayerMode() { }

	[CompilerGenerated]
	[IsReadOnly]
	public int get_playerIndex() { }

	[CompilerGenerated]
	[IsReadOnly]
	public PlayerInput get_playerInput() { }

	public virtual string ToString() { }

}

