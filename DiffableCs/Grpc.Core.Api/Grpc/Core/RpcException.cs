namespace Grpc.Core;

public class RpcException : Exception
{
	private readonly Status status; //Field offset: 0x90
	private readonly Metadata trailers; //Field offset: 0xA8

	public Status Status
	{
		 get { } //Length: 27
	}

	public StatusCode StatusCode
	{
		 get { } //Length: 85
	}

	public Metadata Trailers
	{
		 get { } //Length: 8
	}

	public RpcException(Status status) { }

	public RpcException(Status status, string message) { }

	public RpcException(Status status, Metadata trailers) { }

	public RpcException(Status status, Metadata trailers, string message) { }

	public Status get_Status() { }

	public StatusCode get_StatusCode() { }

	public Metadata get_Trailers() { }

}

