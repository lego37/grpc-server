namespace Uncapped;

public struct SimulationShutdownEventArgs
{
	[CompilerGenerated]
	private readonly SimulationShutdownReason <GameEndReason>k__BackingField; //Field offset: 0x0

	public SimulationShutdownReason GameEndReason
	{
		[CompilerGenerated]
		[IsReadOnly]
		 get { } //Length: 3
	}

	public SimulationShutdownEventArgs(SimulationShutdownReason gameEndReason) { }

	[CompilerGenerated]
	[IsReadOnly]
	public SimulationShutdownReason get_GameEndReason() { }

}

