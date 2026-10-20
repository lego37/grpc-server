namespace Uncapped;

public struct UnitEventArgs
{
	[CompilerGenerated]
	private readonly IReadOnlyUnitSet <Units>k__BackingField; //Field offset: 0x0
	[CompilerGenerated]
	private readonly IReadOnlySimFrameComponentBuffers <CurrentFrame>k__BackingField; //Field offset: 0x8

	public IReadOnlySimFrameComponentBuffers CurrentFrame
	{
		[CompilerGenerated]
		[IsReadOnly]
		 get { } //Length: 5
	}

	public IReadOnlyUnitSet Units
	{
		[CompilerGenerated]
		[IsReadOnly]
		 get { } //Length: 4
	}

	public UnitEventArgs(IReadOnlyUnitSet units, IReadOnlySimFrameComponentBuffers currentFrame) { }

	[CompilerGenerated]
	[IsReadOnly]
	public IReadOnlySimFrameComponentBuffers get_CurrentFrame() { }

	[CompilerGenerated]
	[IsReadOnly]
	public IReadOnlyUnitSet get_Units() { }

}

