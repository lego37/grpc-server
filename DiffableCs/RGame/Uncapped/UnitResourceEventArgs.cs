namespace Uncapped;

public struct UnitResourceEventArgs
{
	[CompilerGenerated]
	private readonly uint <EntityId>k__BackingField; //Field offset: 0x0
	[CompilerGenerated]
	private readonly uint <ExpansionOrder>k__BackingField; //Field offset: 0x4

	public uint EntityId
	{
		[CompilerGenerated]
		[IsReadOnly]
		 get { } //Length: 3
	}

	public uint ExpansionOrder
	{
		[CompilerGenerated]
		[IsReadOnly]
		 get { } //Length: 4
	}

	public UnitResourceEventArgs(uint entityId, uint order = 0) { }

	[CompilerGenerated]
	[IsReadOnly]
	public uint get_EntityId() { }

	[CompilerGenerated]
	[IsReadOnly]
	public uint get_ExpansionOrder() { }

}

