namespace Uncapped;

public class DebugKillUnitsCommand : ICommand
{
	private IEnumerable<UInt32> _units; //Field offset: 0x10

	public DebugKillUnitsCommand(IEnumerable<UInt32> units) { }

	public override InputAction ToProto() { }

}

