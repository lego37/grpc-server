namespace Grpc.Core.Internal;

internal interface IServerCallHandler
{

	public Task HandleCall(ServerRpcNew newRpc, CompletionQueueSafeHandle cq) { }

}

