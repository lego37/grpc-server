namespace Uncapped;

public class CameraCommand : ICommand
{
	private Perspective _mapPerspective; //Field offset: 0x10
	[CompilerGenerated]
	private Vector3 <Location>k__BackingField; //Field offset: 0x14

	public private Vector3 Location
	{
		[CompilerGenerated]
		 get { } //Length: 19
		[CompilerGenerated]
		private set { } //Length: 16
	}

	public CameraCommand() { }

	[CompilerGenerated]
	public Vector3 get_Location() { }

	public void Init(Vector3 location, Perspective mapPerspective) { }

	[CompilerGenerated]
	private void set_Location(Vector3 value) { }

	public override InputAction ToProto() { }

}

