namespace Grpc.Core.Internal;

internal interface IReceivedResponseHeadersCallback
{

	public void OnReceivedResponseHeaders(bool success, Metadata responseHeaders) { }

}

