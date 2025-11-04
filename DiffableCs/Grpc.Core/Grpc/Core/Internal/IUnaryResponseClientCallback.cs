namespace Grpc.Core.Internal;

internal interface IUnaryResponseClientCallback
{

	public void OnUnaryResponseClient(bool success, ClientSideStatus receivedStatus, IBufferReader receivedMessageReader, Metadata responseHeaders) { }

}

