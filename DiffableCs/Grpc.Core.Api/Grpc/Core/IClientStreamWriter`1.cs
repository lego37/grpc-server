namespace Grpc.Core;

public interface IClientStreamWriter : IAsyncStreamWriter<T>
{

	public Task CompleteAsync() { }

}

