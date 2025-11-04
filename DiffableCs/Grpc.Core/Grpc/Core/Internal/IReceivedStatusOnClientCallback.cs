namespace Grpc.Core.Internal;

internal interface IReceivedStatusOnClientCallback
{

	public void OnReceivedStatusOnClient(bool success, ClientSideStatus receivedStatus) { }

}

