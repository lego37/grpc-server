namespace Uncapped;

public struct GameCompletedEventArgs
{
	public int GameOverFrame; //Field offset: 0x0
	public uint WinningAllianceId; //Field offset: 0x4
	public uint ArmyConcededFlag; //Field offset: 0x8
	public ulong GameOverChecksum; //Field offset: 0x10
	public SimStats SimStats; //Field offset: 0x18

}

