namespace Doozy.Runtime.UIManager;

public struct UIViewSignalData
{
	[CompilerGenerated]
	private string <viewCategory>k__BackingField; //Field offset: 0x0
	[CompilerGenerated]
	private string <viewName>k__BackingField; //Field offset: 0x8
	[CompilerGenerated]
	private ShowHideExecute <execute>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private int <playerIndex>k__BackingField; //Field offset: 0x14

	public bool categoryCommand
	{
		 get { } //Length: 21
	}

	public private ShowHideExecute execute
	{
		[CompilerGenerated]
		[IsReadOnly]
		 get { } //Length: 112
		[CompilerGenerated]
		private set { } //Length: 876
	}

	public bool globalCommand
	{
		 get { } //Length: 20
	}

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

	public private string viewCategory
	{
		[CompilerGenerated]
		[IsReadOnly]
		 get { } //Length: 4
		[CompilerGenerated]
		private set { } //Length: 82
	}

	public private string viewName
	{
		[CompilerGenerated]
		[IsReadOnly]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 82
	}

	public UIViewSignalData(string viewCategory, string viewName, ShowHideExecute execute, int playerIndex) { }

	public bool get_categoryCommand() { }

	[CompilerGenerated]
	[IsReadOnly]
	public ShowHideExecute get_execute() { }

	public bool get_globalCommand() { }

	public static UIManagerInputSettings get_inputSettings() { }

	public static bool get_multiplayerMode() { }

	[CompilerGenerated]
	[IsReadOnly]
	public int get_playerIndex() { }

	[CompilerGenerated]
	[IsReadOnly]
	public string get_viewCategory() { }

	[CompilerGenerated]
	[IsReadOnly]
	public string get_viewName() { }

	[CompilerGenerated]
	private void set_execute(ShowHideExecute value) { }

	[CompilerGenerated]
	private void set_playerIndex(int value) { }

	[CompilerGenerated]
	private void set_viewCategory(string value) { }

	[CompilerGenerated]
	private void set_viewName(string value) { }

	public virtual string ToString() { }

}

