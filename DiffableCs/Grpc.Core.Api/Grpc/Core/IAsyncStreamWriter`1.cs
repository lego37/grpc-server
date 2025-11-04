namespace Grpc.Core;

public interface IAsyncStreamWriter
{

	public WriteOptions WriteOptions
	{
		 get { } //Length: 0
		 set { } //Length: 0
	}

	public WriteOptions get_WriteOptions() { }

	public void set_WriteOptions(WriteOptions value) { }

	public Task WriteAsync(T message) { }

}

