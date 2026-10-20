namespace Uncapped.Signals;

[IsReadOnly]
public struct PredictJoiningGameSignal
{
	[CompilerGenerated]
	private readonly GameMode <GameMode>k__BackingField; //Field offset: 0x0

	public GameMode GameMode
	{
		[CompilerGenerated]
		 get { } //Length: 3
	}

	public PredictJoiningGameSignal(GameMode gameMode) { }

	[CompilerGenerated]
	public GameMode get_GameMode() { }

}

