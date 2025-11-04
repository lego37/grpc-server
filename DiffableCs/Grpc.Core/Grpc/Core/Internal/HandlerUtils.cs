namespace Grpc.Core.Internal;

internal static class HandlerUtils
{

	public static Status GetStatusFromExceptionAndMergeTrailers(Exception e, Metadata callContextResponseTrailers) { }

	public static WriteFlags GetWriteFlags(WriteOptions writeOptions) { }

	public static ServerCallContext NewContext(ServerRpcNew newRpc, IServerResponseStream serverResponseStream, CancellationToken cancellationToken) { }

}

