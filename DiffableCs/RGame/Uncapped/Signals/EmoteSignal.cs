namespace Uncapped.Signals;

public struct EmoteSignal
{
	[CompilerGenerated]
	private readonly SimPlayer <Player>k__BackingField; //Field offset: 0x0
	[CompilerGenerated]
	private readonly uint <Index>k__BackingField; //Field offset: 0x8

	public uint Index
	{
		[CompilerGenerated]
		[IsReadOnly]
		 get { } //Length: 4
	}

	public SimPlayer Player
	{
		[CompilerGenerated]
		[IsReadOnly]
		 get { } //Length: 4
	}

	public EmoteSignal(SimPlayer player, uint emoteIndex) { }

	[CompilerGenerated]
	[IsReadOnly]
	public uint get_Index() { }

	[CompilerGenerated]
	[IsReadOnly]
	public SimPlayer get_Player() { }

}

