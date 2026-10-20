namespace Uncapped;

public class DebugModifyDamageCommand : ICommand
{
	private bool _enableDamage; //Field offset: 0x10

	public DebugModifyDamageCommand(bool enableDamage) { }

	public override InputAction ToProto() { }

}

