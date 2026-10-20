namespace Grpc.Core.Internal;

internal interface IPooledObject : IDisposable
{

	public void SetReturnToPoolAction(Action<T> returnAction) { }

}

