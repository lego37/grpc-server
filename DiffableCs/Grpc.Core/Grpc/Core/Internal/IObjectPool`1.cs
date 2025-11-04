namespace Grpc.Core.Internal;

internal interface IObjectPool : IDisposable
{

	public T Lease() { }

	public void Return(T item) { }

}

