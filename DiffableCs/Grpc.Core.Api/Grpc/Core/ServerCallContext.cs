namespace Grpc.Core;

public abstract class ServerCallContext
{
	private Dictionary<Object, Object> userState; //Field offset: 0x10

	public AuthContext AuthContext
	{
		 get { } //Length: 20
	}

	protected abstract AuthContext AuthContextCore
	{
		 get { } //Length: 0
	}

	public CancellationToken CancellationToken
	{
		 get { } //Length: 20
	}

	protected abstract CancellationToken CancellationTokenCore
	{
		 get { } //Length: 0
	}

	public DateTime Deadline
	{
		 get { } //Length: 20
	}

	protected abstract DateTime DeadlineCore
	{
		 get { } //Length: 0
	}

	public string Host
	{
		 get { } //Length: 20
	}

	protected abstract string HostCore
	{
		 get { } //Length: 0
	}

	public string Method
	{
		 get { } //Length: 20
	}

	protected abstract string MethodCore
	{
		 get { } //Length: 0
	}

	public string Peer
	{
		 get { } //Length: 20
	}

	protected abstract string PeerCore
	{
		 get { } //Length: 0
	}

	public Metadata RequestHeaders
	{
		 get { } //Length: 20
	}

	protected abstract Metadata RequestHeadersCore
	{
		 get { } //Length: 0
	}

	public Metadata ResponseTrailers
	{
		 get { } //Length: 20
	}

	protected abstract Metadata ResponseTrailersCore
	{
		 get { } //Length: 0
	}

	public Status Status
	{
		 get { } //Length: 58
		 set { } //Length: 49
	}

	protected abstract Status StatusCore
	{
		 get { } //Length: 0
		 set { } //Length: 0
	}

	public IDictionary<Object, Object> UserState
	{
		 get { } //Length: 20
	}

	protected override IDictionary<Object, Object> UserStateCore
	{
		 get { } //Length: 187
	}

	public WriteOptions WriteOptions
	{
		 get { } //Length: 20
		 set { } //Length: 17
	}

	protected abstract WriteOptions WriteOptionsCore
	{
		 get { } //Length: 0
		 set { } //Length: 0
	}

	protected ServerCallContext() { }

	public ContextPropagationToken CreatePropagationToken(ContextPropagationOptions options = null) { }

	protected abstract ContextPropagationToken CreatePropagationTokenCore(ContextPropagationOptions options) { }

	public AuthContext get_AuthContext() { }

	protected abstract AuthContext get_AuthContextCore() { }

	public CancellationToken get_CancellationToken() { }

	protected abstract CancellationToken get_CancellationTokenCore() { }

	public DateTime get_Deadline() { }

	protected abstract DateTime get_DeadlineCore() { }

	public string get_Host() { }

	protected abstract string get_HostCore() { }

	public string get_Method() { }

	protected abstract string get_MethodCore() { }

	public string get_Peer() { }

	protected abstract string get_PeerCore() { }

	public Metadata get_RequestHeaders() { }

	protected abstract Metadata get_RequestHeadersCore() { }

	public Metadata get_ResponseTrailers() { }

	protected abstract Metadata get_ResponseTrailersCore() { }

	public Status get_Status() { }

	protected abstract Status get_StatusCore() { }

	public IDictionary<Object, Object> get_UserState() { }

	protected override IDictionary<Object, Object> get_UserStateCore() { }

	public WriteOptions get_WriteOptions() { }

	protected abstract WriteOptions get_WriteOptionsCore() { }

	public void set_Status(Status value) { }

	protected abstract void set_StatusCore(Status value) { }

	public void set_WriteOptions(WriteOptions value) { }

	protected abstract void set_WriteOptionsCore(WriteOptions value) { }

	public Task WriteResponseHeadersAsync(Metadata responseHeaders) { }

	protected abstract Task WriteResponseHeadersAsyncCore(Metadata responseHeaders) { }

}

