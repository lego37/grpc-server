namespace Uncapped;

public class PingMapCommand : ICommand
{
	private Perspective _mapPerspective; //Field offset: 0x10
	private IntKey<PingType> _pingType; //Field offset: 0x14
	[CompilerGenerated]
	private Vector3 <Location>k__BackingField; //Field offset: 0x18

	public private Vector3 Location
	{
		[CompilerGenerated]
		 get { } //Length: 19
		[CompilerGenerated]
		private set { } //Length: 16
	}

	public PingMapCommand(Vector3 location, Perspective mapPerspective, IntKey<PingType> pingType) { }

	[CompilerGenerated]
	public Vector3 get_Location() { }

	[CompilerGenerated]
	private void set_Location(Vector3 value) { }

	public override InputAction ToProto() { }

}

