namespace Uncapped.Signals;

public struct UIIntelligenceBarVisibilitySignal
{
	[CompilerGenerated]
	private readonly SimPlayer <Player>k__BackingField; //Field offset: 0x0
	[CompilerGenerated]
	private readonly bool <IsVisible>k__BackingField; //Field offset: 0x8

	public bool IsVisible
	{
		[CompilerGenerated]
		[IsReadOnly]
		 get { } //Length: 5
	}

	public SimPlayer Player
	{
		[CompilerGenerated]
		[IsReadOnly]
		 get { } //Length: 4
	}

	public UIIntelligenceBarVisibilitySignal(SimPlayer player, bool isVisible) { }

	[CompilerGenerated]
	[IsReadOnly]
	public bool get_IsVisible() { }

	[CompilerGenerated]
	[IsReadOnly]
	public SimPlayer get_Player() { }

}

