namespace Uncapped;

public class DebugModifyFogOfWarCommand : ICommand
{
	private bool _enableFogOfWar; //Field offset: 0x10

	public DebugModifyFogOfWarCommand(bool enableFogOfWar) { }

	public override InputAction ToProto() { }

}

