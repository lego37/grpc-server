namespace Uncapped;

public struct ControlGroupChangedSignal
{
	[CompilerGenerated]
	private readonly int <ControlGroupId>k__BackingField; //Field offset: 0x0
	[CompilerGenerated]
	private readonly bool <IsPlayerInitiatedChange>k__BackingField; //Field offset: 0x4

	public int ControlGroupId
	{
		[CompilerGenerated]
		[IsReadOnly]
		 get { } //Length: 3
	}

	public bool IsPlayerInitiatedChange
	{
		[CompilerGenerated]
		[IsReadOnly]
		 get { } //Length: 5
	}

	public ControlGroupChangedSignal(int controlGroupId, bool playerInitiated) { }

	[CompilerGenerated]
	[IsReadOnly]
	public int get_ControlGroupId() { }

	[CompilerGenerated]
	[IsReadOnly]
	public bool get_IsPlayerInitiatedChange() { }

}

