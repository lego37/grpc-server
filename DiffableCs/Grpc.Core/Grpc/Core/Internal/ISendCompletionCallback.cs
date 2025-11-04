namespace Grpc.Core.Internal;

internal interface ISendCompletionCallback
{

	public void OnSendCompletion(bool success) { }

}

