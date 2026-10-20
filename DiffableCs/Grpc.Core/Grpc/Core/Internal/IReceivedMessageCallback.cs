namespace Grpc.Core.Internal;

internal interface IReceivedMessageCallback
{

	public void OnReceivedMessage(bool success, IBufferReader receivedMessageReader) { }

}

