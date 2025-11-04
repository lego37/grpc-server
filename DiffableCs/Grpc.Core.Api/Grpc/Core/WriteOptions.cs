namespace Grpc.Core;

public class WriteOptions
{
	public static readonly WriteOptions Default; //Field offset: 0x0
	private readonly WriteFlags flags; //Field offset: 0x10

	public WriteFlags Flags
	{
		 get { } //Length: 112
	}

	private static WriteOptions() { }

	public WriteOptions(WriteFlags flags = 0) { }

	public WriteFlags get_Flags() { }

}

