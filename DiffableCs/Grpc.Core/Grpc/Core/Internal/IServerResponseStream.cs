namespace Grpc.Core.Internal;

internal interface IServerResponseStream
{

	public WriteOptions WriteOptions
	{
		 get { } //Length: 0
		 set { } //Length: 0
	}

	public WriteOptions get_WriteOptions() { }

	public void set_WriteOptions(WriteOptions value) { }

	public Task WriteResponseHeadersAsync(Metadata responseHeaders) { }

}

