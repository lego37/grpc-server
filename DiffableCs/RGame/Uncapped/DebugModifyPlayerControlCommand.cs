namespace Uncapped;

public class DebugModifyPlayerControlCommand : ICommand
{
	private uint _enableArmyIdAllControl; //Field offset: 0x10

	public DebugModifyPlayerControlCommand(uint armyId) { }

	public override InputAction ToProto() { }

}

