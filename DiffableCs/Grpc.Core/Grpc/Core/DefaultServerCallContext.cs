namespace Grpc.Core;

internal class DefaultServerCallContext : ServerCallContext
{
	private readonly CallSafeHandle callHandle; //Field offset: 0x18
	private readonly string method; //Field offset: 0x20
	private readonly string host; //Field offset: 0x28
	private readonly DateTime deadline; //Field offset: 0x30
	private readonly Metadata requestHeaders; //Field offset: 0x38
	private readonly CancellationToken cancellationToken; //Field offset: 0x40
	private readonly Metadata responseTrailers; //Field offset: 0x48
	private Status status; //Field offset: 0x50
	private readonly IServerResponseStream serverResponseStream; //Field offset: 0x68
	private AuthContext lazyAuthContext; //Field offset: 0x70

	protected virtual AuthContext AuthContextCore
	{
		 get { } //Length: 106
	}

	protected virtual CancellationToken CancellationTokenCore
	{
		 get { } //Length: 5
	}

	protected virtual DateTime DeadlineCore
	{
		 get { } //Length: 5
	}

	protected virtual string HostCore
	{
		 get { } //Length: 5
	}

	protected virtual string MethodCore
	{
		 get { } //Length: 5
	}

	protected virtual string PeerCore
	{
		 get { } //Length: 29
	}

	protected virtual Metadata RequestHeadersCore
	{
		 get { } //Length: 5
	}

	protected virtual Metadata ResponseTrailersCore
	{
		 get { } //Length: 5
	}

	protected virtual Status StatusCore
	{
		 get { } //Length: 21
		 set { } //Length: 98
	}

	protected virtual WriteOptions WriteOptionsCore
	{
		 get { } //Length: 202
		 set { } //Length: 192
	}

	internal DefaultServerCallContext(CallSafeHandle callHandle, string method, string host, DateTime deadline, Metadata requestHeaders, CancellationToken cancellationToken, IServerResponseStream serverResponseStream) { }

	protected virtual ContextPropagationToken CreatePropagationTokenCore(ContextPropagationOptions options) { }

	protected virtual AuthContext get_AuthContextCore() { }

	protected virtual CancellationToken get_CancellationTokenCore() { }

	protected virtual DateTime get_DeadlineCore() { }

	protected virtual string get_HostCore() { }

	protected virtual string get_MethodCore() { }

	protected virtual string get_PeerCore() { }

	protected virtual Metadata get_RequestHeadersCore() { }

	protected virtual Metadata get_ResponseTrailersCore() { }

	protected virtual Status get_StatusCore() { }

	protected virtual WriteOptions get_WriteOptionsCore() { }

	private AuthContext GetAuthContextEager() { }

	protected virtual void set_StatusCore(Status value) { }

	protected virtual void set_WriteOptionsCore(WriteOptions value) { }

	protected virtual Task WriteResponseHeadersAsyncCore(Metadata responseHeaders) { }

}

