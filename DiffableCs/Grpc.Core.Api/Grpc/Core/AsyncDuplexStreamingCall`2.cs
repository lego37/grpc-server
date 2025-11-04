namespace Grpc.Core;

public sealed class AsyncDuplexStreamingCall : IDisposable
{
	private readonly IClientStreamWriter<TRequest> requestStream; //Field offset: 0x0
	private readonly IAsyncStreamReader<TResponse> responseStream; //Field offset: 0x0
	private readonly AsyncCallState callState; //Field offset: 0x0

	public IClientStreamWriter<TRequest> RequestStream
	{
		 get { } //Length: 5
	}

	public Task<Metadata> ResponseHeadersAsync
	{
		 get { } //Length: 50
	}

	public IAsyncStreamReader<TResponse> ResponseStream
	{
		 get { } //Length: 5
	}

	public AsyncDuplexStreamingCall`2(IClientStreamWriter<TRequest> requestStream, IAsyncStreamReader<TResponse> responseStream, Task<Metadata> responseHeadersAsync, Func<Status> getStatusFunc, Func<Metadata> getTrailersFunc, Action disposeAction) { }

	public AsyncDuplexStreamingCall`2(IClientStreamWriter<TRequest> requestStream, IAsyncStreamReader<TResponse> responseStream, Func<Object, Task`1<Metadata>> responseHeadersAsync, Func<Object, Status> getStatusFunc, Func<Object, Metadata> getTrailersFunc, Action<Object> disposeAction, object state) { }

	public override void Dispose() { }

	public IClientStreamWriter<TRequest> get_RequestStream() { }

	public Task<Metadata> get_ResponseHeadersAsync() { }

	public IAsyncStreamReader<TResponse> get_ResponseStream() { }

	public Status GetStatus() { }

	public Metadata GetTrailers() { }

}

