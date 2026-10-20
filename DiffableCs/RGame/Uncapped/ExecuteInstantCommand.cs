namespace Uncapped;

public class ExecuteInstantCommand : IExecuteAbilityCommand, ICommand
{
	[CompilerGenerated]
	private readonly IEnumerable<ExecuteCommandEntityTypeData> <CastersByType>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private readonly bool <Queued>k__BackingField; //Field offset: 0x18

	public override IEnumerable<ExecuteCommandEntityTypeData> CastersByType
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public override bool Queued
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public ExecuteInstantCommand(IEnumerable<ExecuteCommandEntityTypeData> castersByType, bool queued) { }

	[CompilerGenerated]
	public override IEnumerable<ExecuteCommandEntityTypeData> get_CastersByType() { }

	[CompilerGenerated]
	public override bool get_Queued() { }

	public override InputAction ToProto() { }

}

