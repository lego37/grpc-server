namespace Uncapped;

public class DebugTeleportCommand : ICommand
{
	private List<UInt32> _units; //Field offset: 0x10
	private float _x; //Field offset: 0x18
	private float _y; //Field offset: 0x1C
	private float _z; //Field offset: 0x20

	public DebugTeleportCommand(List<UInt32> units, float x, float y, float z) { }

	public override InputAction ToProto() { }

}

