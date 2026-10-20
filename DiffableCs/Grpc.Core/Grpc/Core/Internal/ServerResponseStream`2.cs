namespace Grpc.Core.Internal;

internal class ServerResponseStream : IServerStreamWriter<TResponse>, IAsyncStreamWriter<TResponse>, IServerResponseStream
{
	private readonly AsyncCallServer<TRequest, TResponse> call; //Field offset: 0x0
	private WriteOptions writeOptions; //Field offset: 0x0

	public override WriteOptions WriteOptions
	{
		 get { } //Length: 5
		 set { } //Length: 82
	}

	public ServerResponseStream`2(AsyncCallServer<TRequest, TResponse> call) { }

	public override WriteOptions get_WriteOptions() { }

	private WriteFlags GetWriteFlags() { }

	public override void set_WriteOptions(WriteOptions value) { }

	public override Task WriteAsync(TResponse message) { }

	public override Task WriteResponseHeadersAsync(Metadata responseHeaders) { }

}

