namespace Uncapped;

public class ExecuteTargetGroundCommand : IExecuteAbilityCommand, ICommand
{
	[CompilerGenerated]
	private readonly IEnumerable<ExecuteCommandEntityTypeData> <CastersByType>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private readonly Vector3 <Position>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private readonly bool <Queued>k__BackingField; //Field offset: 0x24
	private Perspective _mapPerspective; //Field offset: 0x28

	public override IEnumerable<ExecuteCommandEntityTypeData> CastersByType
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public Vector3 Position
	{
		[CompilerGenerated]
		 get { } //Length: 19
	}

	public override bool Queued
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public ExecuteTargetGroundCommand(IEnumerable<ExecuteCommandEntityTypeData> castersByType, Vector3 position, Perspective mapPerspective, bool queued) { }

	[CompilerGenerated]
	public override IEnumerable<ExecuteCommandEntityTypeData> get_CastersByType() { }

	[CompilerGenerated]
	public Vector3 get_Position() { }

	[CompilerGenerated]
	public override bool get_Queued() { }

	public override InputAction ToProto() { }

}

