namespace Uncapped;

public class DebugKillAllCombatUnitCommand : ICommand
{
	private uint _armyId; //Field offset: 0x10

	public DebugKillAllCombatUnitCommand(uint armyId) { }

	public override InputAction ToProto() { }

}

