namespace Grpc.Core.Internal;

internal struct ClientSideStatus
{
	private readonly Status status; //Field offset: 0x0
	private readonly Metadata trailers; //Field offset: 0x18

	public Status Status
	{
		 get { } //Length: 20
	}

	public Metadata Trailers
	{
		 get { } //Length: 5
	}

	public ClientSideStatus(Status status, Metadata trailers) { }

	public Status get_Status() { }

	public Metadata get_Trailers() { }

}

