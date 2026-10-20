namespace Grpc.Core.Internal;

internal interface ISendStatusFromServerCompletionCallback
{

	public void OnSendStatusFromServerCompletion(bool success) { }

}

