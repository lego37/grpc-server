namespace Grpc.Core;

public struct CallOptions
{
	private Metadata headers; //Field offset: 0x0
	private Nullable<DateTime> deadline; //Field offset: 0x8
	private CancellationToken cancellationToken; //Field offset: 0x18
	private WriteOptions writeOptions; //Field offset: 0x20
	private ContextPropagationToken propagationToken; //Field offset: 0x28
	private CallCredentials credentials; //Field offset: 0x30
	private CallFlags flags; //Field offset: 0x38

	public CancellationToken CancellationToken
	{
		 get { } //Length: 5
	}

	public CallCredentials Credentials
	{
		 get { } //Length: 5
	}

	public Nullable<DateTime> Deadline
	{
		 get { } //Length: 11
	}

	internal CallFlags Flags
	{
		internal get { } //Length: 4
	}

	public Metadata Headers
	{
		 get { } //Length: 4
	}

	public bool IsWaitForReady
	{
		 get { } //Length: 9
	}

	public ContextPropagationToken PropagationToken
	{
		 get { } //Length: 5
	}

	public WriteOptions WriteOptions
	{
		 get { } //Length: 5
	}

	public CallOptions(Metadata headers = null, Nullable<DateTime> deadline = null, CancellationToken cancellationToken = null, WriteOptions writeOptions = null, ContextPropagationToken propagationToken = null, CallCredentials credentials = null) { }

	public CancellationToken get_CancellationToken() { }

	public CallCredentials get_Credentials() { }

	public Nullable<DateTime> get_Deadline() { }

	internal CallFlags get_Flags() { }

	public Metadata get_Headers() { }

	public bool get_IsWaitForReady() { }

	public ContextPropagationToken get_PropagationToken() { }

	public WriteOptions get_WriteOptions() { }

	public CallOptions WithCancellationToken(CancellationToken cancellationToken) { }

	public CallOptions WithCredentials(CallCredentials credentials) { }

	public CallOptions WithDeadline(DateTime deadline) { }

	internal CallOptions WithFlags(CallFlags flags) { }

	public CallOptions WithHeaders(Metadata headers) { }

	public CallOptions WithPropagationToken(ContextPropagationToken propagationToken) { }

	public CallOptions WithWaitForReady(bool waitForReady = true) { }

	public CallOptions WithWriteOptions(WriteOptions writeOptions) { }

}

