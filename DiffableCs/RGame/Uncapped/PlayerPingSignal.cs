namespace Uncapped;

public struct PlayerPingSignal
{
	[CompilerGenerated]
	private readonly SimPlayer <Player>k__BackingField; //Field offset: 0x0
	[CompilerGenerated]
	private readonly Vector3 <Position>k__BackingField; //Field offset: 0x8
	[CompilerGenerated]
	private readonly IntKey<PingType> <Type>k__BackingField; //Field offset: 0x14

	public SimPlayer Player
	{
		[CompilerGenerated]
		[IsReadOnly]
		 get { } //Length: 4
	}

	public Vector3 Position
	{
		[CompilerGenerated]
		[IsReadOnly]
		 get { } //Length: 19
	}

	public IntKey<PingType> Type
	{
		[CompilerGenerated]
		[IsReadOnly]
		 get { } //Length: 4
	}

	public PlayerPingSignal(SimPlayer player, Vector3 position, IntKey<PingType> type) { }

	[CompilerGenerated]
	[IsReadOnly]
	public SimPlayer get_Player() { }

	[CompilerGenerated]
	[IsReadOnly]
	public Vector3 get_Position() { }

	[CompilerGenerated]
	[IsReadOnly]
	public IntKey<PingType> get_Type() { }

}

