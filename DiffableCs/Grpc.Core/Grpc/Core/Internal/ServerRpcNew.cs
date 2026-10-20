namespace Grpc.Core.Internal;

internal struct ServerRpcNew
{
	private readonly Server server; //Field offset: 0x0
	private readonly CallSafeHandle call; //Field offset: 0x8
	private readonly string method; //Field offset: 0x10
	private readonly string host; //Field offset: 0x18
	private readonly Timespec deadline; //Field offset: 0x20
	private readonly Metadata requestMetadata; //Field offset: 0x30

	public CallSafeHandle Call
	{
		 get { } //Length: 5
	}

	public Timespec Deadline
	{
		 get { } //Length: 11
	}

	public string Host
	{
		 get { } //Length: 5
	}

	public string Method
	{
		 get { } //Length: 5
	}

	public Metadata RequestMetadata
	{
		 get { } //Length: 5
	}

	public Server Server
	{
		 get { } //Length: 4
	}

	public ServerRpcNew(Server server, CallSafeHandle call, string method, string host, Timespec deadline, Metadata requestMetadata) { }

	public CallSafeHandle get_Call() { }

	public Timespec get_Deadline() { }

	public string get_Host() { }

	public string get_Method() { }

	public Metadata get_RequestMetadata() { }

	public Server get_Server() { }

}

