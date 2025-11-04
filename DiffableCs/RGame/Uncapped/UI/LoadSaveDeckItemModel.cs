namespace Uncapped.UI;

public class LoadSaveDeckItemModel
{
	[CompilerGenerated]
	private readonly Deck <Deck>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private readonly int <ButtonIndex>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private readonly ModeType <Mode>k__BackingField; //Field offset: 0x1C
	[CompilerGenerated]
	private readonly bool <IsSelected>k__BackingField; //Field offset: 0x20

	public int ButtonIndex
	{
		[CompilerGenerated]
		 get { } //Length: 4
	}

	public Deck Deck
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public bool IsSelected
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public ModeType Mode
	{
		[CompilerGenerated]
		 get { } //Length: 4
	}

	public LoadSaveDeckItemModel(Deck deck, int buttonIndex, ModeType mode, bool isSelected) { }

	[CompilerGenerated]
	public int get_ButtonIndex() { }

	[CompilerGenerated]
	public Deck get_Deck() { }

	[CompilerGenerated]
	public bool get_IsSelected() { }

	[CompilerGenerated]
	public ModeType get_Mode() { }

}

