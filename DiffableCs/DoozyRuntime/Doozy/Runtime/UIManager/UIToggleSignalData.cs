namespace Doozy.Runtime.UIManager;

public struct UIToggleSignalData
{
	[CompilerGenerated]
	private string <toggleCategory>k__BackingField; //Field offset: 0x0
	[CompilerGenerated]
	private string <toggleName>k__BackingField; //Field offset: 0x8
	[CompilerGenerated]
	private CommandToggle <state>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private int <playerIndex>k__BackingField; //Field offset: 0x14
	[CompilerGenerated]
	private UIToggle <toggle>k__BackingField; //Field offset: 0x18

	public static UIManagerInputSettings inputSettings
	{
		 get { } //Length: 53
	}

	public static bool multiplayerMode
	{
		 get { } //Length: 68
	}

	public private int playerIndex
	{
		[CompilerGenerated]
		[IsReadOnly]
		 get { } //Length: 4
		[CompilerGenerated]
		private set { } //Length: 4
	}

	public private CommandToggle state
	{
		[CompilerGenerated]
		[IsReadOnly]
		 get { } //Length: 112
		[CompilerGenerated]
		private set { } //Length: 876
	}

	public private UIToggle toggle
	{
		[CompilerGenerated]
		[IsReadOnly]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 82
	}

	public private string toggleCategory
	{
		[CompilerGenerated]
		[IsReadOnly]
		 get { } //Length: 4
		[CompilerGenerated]
		private set { } //Length: 82
	}

	public private string toggleName
	{
		[CompilerGenerated]
		[IsReadOnly]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 82
	}

	public UIToggleSignalData(string toggleCategory, string toggleName, CommandToggle state, int playerIndex, UIToggle toggle) { }

	public static UIManagerInputSettings get_inputSettings() { }

	public static bool get_multiplayerMode() { }

	[CompilerGenerated]
	[IsReadOnly]
	public int get_playerIndex() { }

	[CompilerGenerated]
	[IsReadOnly]
	public CommandToggle get_state() { }

	[CompilerGenerated]
	[IsReadOnly]
	public UIToggle get_toggle() { }

	[CompilerGenerated]
	[IsReadOnly]
	public string get_toggleCategory() { }

	[CompilerGenerated]
	[IsReadOnly]
	public string get_toggleName() { }

	[CompilerGenerated]
	private void set_playerIndex(int value) { }

	[CompilerGenerated]
	private void set_state(CommandToggle value) { }

	[CompilerGenerated]
	private void set_toggle(UIToggle value) { }

	[CompilerGenerated]
	private void set_toggleCategory(string value) { }

	[CompilerGenerated]
	private void set_toggleName(string value) { }

	public virtual string ToString() { }

}

