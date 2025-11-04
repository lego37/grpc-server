namespace Uncapped;

[IsReadOnly]
public struct SteamGameRichPresenceJoinRequestedSignal
{
	public readonly PlayerHandle PlayerHandle; //Field offset: 0x0
	public readonly ServiceHandle FrontHandle; //Field offset: 0x8
	public readonly GameMode GameMode; //Field offset: 0x10

	public SteamGameRichPresenceJoinRequestedSignal(PlayerHandle playerHandle, ServiceHandle frontHandle, GameMode gameMode) { }

}

