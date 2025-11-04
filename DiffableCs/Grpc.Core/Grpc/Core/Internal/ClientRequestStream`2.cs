namespace Grpc.Core.Internal;

internal class ClientRequestStream : IClientStreamWriter<TRequest>, IAsyncStreamWriter<TRequest>
{
	private readonly AsyncCall<TRequest, TResponse> call; //Field offset: 0x0
	private WriteOptions writeOptions; //Field offset: 0x0

	public override WriteOptions WriteOptions
	{
		 get { } //Length: 5
		 set { } //Length: 82
	}

	public ClientRequestStream`2(AsyncCall<TRequest, TResponse> call) { }

	public override Task CompleteAsync() { }

	public override WriteOptions get_WriteOptions() { }

	private WriteFlags GetWriteFlags() { }

	public override void set_WriteOptions(WriteOptions value) { }

	public override Task WriteAsync(TRequest message) { }

}

