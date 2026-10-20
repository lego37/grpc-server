namespace Uncapped.Signals;

public struct PingStartInputSignal
{
	[CompilerGenerated]
	private readonly IntKey<PingType> <PingType>k__BackingField; //Field offset: 0x0

	public IntKey<PingType> PingType
	{
		[CompilerGenerated]
		[IsReadOnly]
		 get { } //Length: 3
	}

	public PingStartInputSignal(IntKey<PingType> pingType) { }

	[CompilerGenerated]
	[IsReadOnly]
	public IntKey<PingType> get_PingType() { }

}

