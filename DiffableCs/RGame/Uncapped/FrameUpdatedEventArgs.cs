namespace Uncapped;

[IsReadOnly]
public struct FrameUpdatedEventArgs
{
	[CompilerGenerated]
	private readonly IReadOnlySimFrameCollection <Frames>k__BackingField; //Field offset: 0x0
	[CompilerGenerated]
	private readonly IReadOnlyUnitSet <ActiveUnits>k__BackingField; //Field offset: 0x8

	public IReadOnlyUnitSet ActiveUnits
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public IReadOnlySimFrameCollection Frames
	{
		[CompilerGenerated]
		 get { } //Length: 4
	}

	public FrameUpdatedEventArgs(IReadOnlySimFrameCollection frames, IReadOnlyUnitSet activeUnits) { }

	[CompilerGenerated]
	public IReadOnlyUnitSet get_ActiveUnits() { }

	[CompilerGenerated]
	public IReadOnlySimFrameCollection get_Frames() { }

}

