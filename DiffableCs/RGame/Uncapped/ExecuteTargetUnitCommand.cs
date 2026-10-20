namespace Uncapped;

public class ExecuteTargetUnitCommand : IExecuteAbilityCommand, ICommand
{
	[CompilerGenerated]
	private readonly IEnumerable<ExecuteCommandEntityTypeData> <CastersByType>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private readonly uint <TargetId>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private readonly bool <Queued>k__BackingField; //Field offset: 0x1C
	[CompilerGenerated]
	private readonly bool <IsFocusFire>k__BackingField; //Field offset: 0x1D
	[CompilerGenerated]
	private readonly bool <IsStickyPriorityTarget>k__BackingField; //Field offset: 0x1E

	public override IEnumerable<ExecuteCommandEntityTypeData> CastersByType
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public bool IsFocusFire
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public bool IsStickyPriorityTarget
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public override bool Queued
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public uint TargetId
	{
		[CompilerGenerated]
		 get { } //Length: 4
	}

	public ExecuteTargetUnitCommand(IEnumerable<ExecuteCommandEntityTypeData> castersByType, uint targetId, bool queued, bool isFocusFire, bool isStickyPriorityTarget) { }

	[CompilerGenerated]
	public override IEnumerable<ExecuteCommandEntityTypeData> get_CastersByType() { }

	[CompilerGenerated]
	public bool get_IsFocusFire() { }

	[CompilerGenerated]
	public bool get_IsStickyPriorityTarget() { }

	[CompilerGenerated]
	public override bool get_Queued() { }

	[CompilerGenerated]
	public uint get_TargetId() { }

	public override InputAction ToProto() { }

}

