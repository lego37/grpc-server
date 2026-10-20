namespace Grpc.Core.Internal;

internal interface IReceivedCloseOnServerCallback
{

	public void OnReceivedCloseOnServer(bool success, bool cancelled) { }

}

