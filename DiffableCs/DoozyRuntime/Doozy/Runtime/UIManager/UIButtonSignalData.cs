namespace Doozy.Runtime.UIManager;

public struct UIButtonSignalData
{
	[CompilerGenerated]
	private string <buttonCategory>k__BackingField; //Field offset: 0x0
	[CompilerGenerated]
	private string <buttonName>k__BackingField; //Field offset: 0x8
	[CompilerGenerated]
	private ButtonTrigger <trigger>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private int <playerIndex>k__BackingField; //Field offset: 0x14
	[CompilerGenerated]
	private UIButton <button>k__BackingField; //Field offset: 0x18

	public private UIButton button
	{
		[CompilerGenerated]
		[IsReadOnly]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 82
	}

	public private string buttonCategory
	{
		[CompilerGenerated]
		[IsReadOnly]
		 get { } //Length: 4
		[CompilerGenerated]
		private set { } //Length: 82
	}

	public private string buttonName
	{
		[CompilerGenerated]
		[IsReadOnly]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 82
	}

	public static UIManagerInputSettings inputSettings
	{
		 get { } //Length: 53
	}

	public bool isBackButton
	{
		 get { } //Length: 125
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

	public private ButtonTrigger trigger
	{
		[CompilerGenerated]
		[IsReadOnly]
		 get { } //Length: 112
		[CompilerGenerated]
		private set { } //Length: 876
	}

	public UIButtonSignalData(string buttonCategory, string buttonName, ButtonTrigger trigger, UIButton button = null) { }

	public UIButtonSignalData(string buttonCategory, string buttonName, ButtonTrigger trigger, int playerIndex, UIButton button = null) { }

	[CompilerGenerated]
	[IsReadOnly]
	public UIButton get_button() { }

	[CompilerGenerated]
	[IsReadOnly]
	public string get_buttonCategory() { }

	[CompilerGenerated]
	[IsReadOnly]
	public string get_buttonName() { }

	public static UIManagerInputSettings get_inputSettings() { }

	public bool get_isBackButton() { }

	public static bool get_multiplayerMode() { }

	[CompilerGenerated]
	[IsReadOnly]
	public int get_playerIndex() { }

	[CompilerGenerated]
	[IsReadOnly]
	public ButtonTrigger get_trigger() { }

	[CompilerGenerated]
	private void set_button(UIButton value) { }

	[CompilerGenerated]
	private void set_buttonCategory(string value) { }

	[CompilerGenerated]
	private void set_buttonName(string value) { }

	[CompilerGenerated]
	private void set_playerIndex(int value) { }

	[CompilerGenerated]
	private void set_trigger(ButtonTrigger value) { }

	public virtual string ToString() { }

}

