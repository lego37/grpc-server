namespace Uncapped.Signals;

[IsReadOnly]
public struct JoiningGameSignal
{
	[CompilerGenerated]
	private readonly GameMode <GameMode>k__BackingField; //Field offset: 0x0

	public GameMode GameMode
	{
		[CompilerGenerated]
		 get { } //Length: 3
	}

	public JoiningGameSignal(GameMode gameMode) { }

	[CompilerGenerated]
	public GameMode get_GameMode() { }

}

