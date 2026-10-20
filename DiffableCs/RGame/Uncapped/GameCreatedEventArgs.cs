namespace Uncapped;

public struct GameCreatedEventArgs
{
	[CompilerGenerated]
	private readonly GameConfig <GameConfig>k__BackingField; //Field offset: 0x0

	public GameConfig GameConfig
	{
		[CompilerGenerated]
		[IsReadOnly]
		 get { } //Length: 4
	}

	public GameCreatedEventArgs(GameConfig gameConfig) { }

	[CompilerGenerated]
	[IsReadOnly]
	public GameConfig get_GameConfig() { }

}

