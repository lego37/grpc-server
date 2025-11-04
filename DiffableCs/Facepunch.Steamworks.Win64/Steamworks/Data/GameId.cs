namespace Steamworks.Data;

public struct GameId
{
	public ulong Value; //Field offset: 0x0

	public static GameId op_Implicit(ulong value) { }

	public static ulong op_Implicit(GameId value) { }

}

