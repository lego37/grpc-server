namespace Grpc.Core;

public struct Status
{
	public static readonly Status DefaultSuccess; //Field offset: 0x0
	public static readonly Status DefaultCancelled; //Field offset: 0x18
	[CompilerGenerated]
	private readonly StatusCode <StatusCode>k__BackingField; //Field offset: 0x0
	[CompilerGenerated]
	private readonly string <Detail>k__BackingField; //Field offset: 0x8
	[CompilerGenerated]
	private readonly Exception <DebugException>k__BackingField; //Field offset: 0x10

	public Exception DebugException
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public string Detail
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public StatusCode StatusCode
	{
		[CompilerGenerated]
		 get { } //Length: 3
	}

	private static Status() { }

	public Status(StatusCode statusCode, string detail) { }

	public Status(StatusCode statusCode, string detail, Exception debugException) { }

	[CompilerGenerated]
	public Exception get_DebugException() { }

	[CompilerGenerated]
	public string get_Detail() { }

	[CompilerGenerated]
	public StatusCode get_StatusCode() { }

	public virtual string ToString() { }

}

