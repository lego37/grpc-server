namespace Uncapped;

[IsReadOnly]
public struct AlertPingSignal
{
	[CompilerGenerated]
	private readonly AlertType <Type>k__BackingField; //Field offset: 0x0
	[CompilerGenerated]
	private readonly Vector3 <Position>k__BackingField; //Field offset: 0x4

	public Vector3 Position
	{
		[CompilerGenerated]
		 get { } //Length: 19
	}

	public AlertType Type
	{
		[CompilerGenerated]
		 get { } //Length: 3
	}

	public AlertPingSignal(AlertType type, Vector3 position) { }

	[CompilerGenerated]
	public Vector3 get_Position() { }

	[CompilerGenerated]
	public AlertType get_Type() { }

}

