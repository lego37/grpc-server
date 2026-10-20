namespace Grpc.Core.Internal;

internal static class DefaultSslRootsOverride
{
	private const string RootsPemResourceName = "Grpc.Core.roots.pem"; //Field offset: 0x0
	private static object staticLock; //Field offset: 0x0

	private static DefaultSslRootsOverride() { }

	public static void Override(NativeMethods native) { }

}

