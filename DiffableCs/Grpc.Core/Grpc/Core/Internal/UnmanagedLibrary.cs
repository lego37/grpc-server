namespace Grpc.Core.Internal;

internal class UnmanagedLibrary
{
	private static class CoreCLR
	{

		internal static IntPtr dlerror() { }

		internal static IntPtr dlopen(string filename, int flags) { }

		internal static IntPtr dlsym(IntPtr handle, string symbol) { }

	}

	private static class Linux
	{

		internal static IntPtr dlerror() { }

		internal static IntPtr dlopen(string filename, int flags) { }

		internal static IntPtr dlsym(IntPtr handle, string symbol) { }

	}

	private static class MacOSX
	{

		internal static IntPtr dlerror() { }

		internal static IntPtr dlopen(string filename, int flags) { }

		internal static IntPtr dlsym(IntPtr handle, string symbol) { }

	}

	private static class Mono
	{

		internal static IntPtr dlerror() { }

		internal static IntPtr dlopen(string filename, int flags) { }

		internal static IntPtr dlsym(IntPtr handle, string symbol) { }

	}

	private static class Windows
	{

		internal static IntPtr GetProcAddress(IntPtr hModule, string procName) { }

		internal static IntPtr LoadLibrary(string filename) { }

	}

	private static readonly ILogger Logger; //Field offset: 0x0
	private const int RTLD_LAZY = 1; //Field offset: 0x0
	private const int RTLD_GLOBAL = 8; //Field offset: 0x0
	private readonly string libraryPath; //Field offset: 0x10
	private readonly IntPtr handle; //Field offset: 0x18

	private static UnmanagedLibrary() { }

	public UnmanagedLibrary(String[] libraryPathAlternatives) { }

	private static string FirstValidLibraryPath(String[] libraryPathAlternatives) { }

	public T GetNativeMethodDelegate(string methodName) { }

	private static IntPtr LoadLibraryPosix(Func<String, Int32, IntPtr> dlopenFunc, Func<IntPtr> dlerrorFunc, string libraryPath, out string errorMsg) { }

	private IntPtr LoadSymbol(string symbolName) { }

	private static IntPtr PlatformSpecificLoadLibrary(string libraryPath, out string errorMsg) { }

}

