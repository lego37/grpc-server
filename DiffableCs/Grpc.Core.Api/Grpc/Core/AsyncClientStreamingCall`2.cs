namespace Grpc.Core;

public sealed class AsyncClientStreamingCall : IDisposable
{
	private readonly IClientStreamWriter<TRequest> requestStream; //Field offset: 0x0
	private readonly Task<TResponse> responseAsync; //Field offset: 0x0
	private readonly AsyncCallState callState; //Field offset: 0x0

	public IClientStreamWriter<TRequest> RequestStream
	{
		 get { } //Length: 5
	}

	public Task<TResponse> ResponseAsync
	{
		 get { } //Length: 5
	}

	public Task<Metadata> ResponseHeadersAsync
	{
		 get { } //Length: 50
	}

	public AsyncClientStreamingCall`2(IClientStreamWriter<TRequest> requestStream, Task<TResponse> responseAsync, Task<Metadata> responseHeadersAsync, Func<Status> getStatusFunc, Func<Metadata> getTrailersFunc, Action disposeAction) { }

	public AsyncClientStreamingCall`2(IClientStreamWriter<TRequest> requestStream, Task<TResponse> responseAsync, Func<Object, Task`1<Metadata>> responseHeadersAsync, Func<Object, Status> getStatusFunc, Func<Object, Metadata> getTrailersFunc, Action<Object> disposeAction, object state) { }

	public override void Dispose() { }

	public IClientStreamWriter<TRequest> get_RequestStream() { }

	public Task<TResponse> get_ResponseAsync() { }

	public Task<Metadata> get_ResponseHeadersAsync() { }

	public TaskAwaiter<TResponse> GetAwaiter() { }

	public Status GetStatus() { }

	public Metadata GetTrailers() { }

}

