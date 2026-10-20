namespace Grpc.Core;

[Extension]
public static class AsyncStreamReaderExtensions
{

	[Extension]
	public static Task<Boolean> MoveNext(IAsyncStreamReader<T> streamReader) { }

}

