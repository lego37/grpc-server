namespace Grpc.Core.Internal;

internal interface IOpCompletionCallback
{

	public void OnComplete(bool success) { }

}

