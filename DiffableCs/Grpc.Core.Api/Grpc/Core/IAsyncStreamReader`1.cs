namespace Grpc.Core;

public interface IAsyncStreamReader
{

	public T Current
	{
		 get { } //Length: 0
	}

	public T get_Current() { }

	public Task<Boolean> MoveNext(CancellationToken cancellationToken) { }

}

