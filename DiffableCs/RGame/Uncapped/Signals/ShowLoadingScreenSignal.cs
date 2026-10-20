namespace Uncapped.Signals;

[IsReadOnly]
public struct ShowLoadingScreenSignal
{
	[CompilerGenerated]
	private readonly GameMode <LoadingScreenGameMode>k__BackingField; //Field offset: 0x0

	public GameMode LoadingScreenGameMode
	{
		[CompilerGenerated]
		 get { } //Length: 3
	}

	public ShowLoadingScreenSignal(GameMode gameMode) { }

	[CompilerGenerated]
	public GameMode get_LoadingScreenGameMode() { }

}

