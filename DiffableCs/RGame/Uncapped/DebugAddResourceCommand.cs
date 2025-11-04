namespace Uncapped;

public class DebugAddResourceCommand : ICommand
{
	private uint _armyId; //Field offset: 0x10
	private int _resourcePrimary; //Field offset: 0x14
	private int _resourceSecondary; //Field offset: 0x18

	public DebugAddResourceCommand(uint armyId, int resourcePrimary, int resourceSecondary) { }

	public override InputAction ToProto() { }

}

