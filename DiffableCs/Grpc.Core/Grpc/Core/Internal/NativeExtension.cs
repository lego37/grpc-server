namespace Grpc.Core.Internal;

internal sealed class NativeExtension
{
	private const string CsharpExtOverrideLocationEnvVarName = "GRPC_CSHARP_EXT_OVERRIDE_LOCATION"; //Field offset: 0x0
	private static readonly ILogger Logger; //Field offset: 0x0
	private static readonly object staticLock; //Field offset: 0x8
	private static NativeExtension instance; //Field offset: 0x10
	private readonly NativeMethods nativeMethods; //Field offset: 0x10

	public NativeMethods NativeMethods
	{
		 get { } //Length: 5
	}

	private static NativeExtension() { }

	private NativeExtension() { }

	public static NativeExtension Get() { }

	public NativeMethods get_NativeMethods() { }

	private static string GetArchitectureString() { }

	private static string GetAssemblyDirectory() { }

	private static string GetNativeLibraryFilename() { }

	private static string GetRuntimeIdString() { }

	private static bool IsFileUri(string uri) { }

	private static bool IsNet5SingleFileApp() { }

	private static NativeMethods LoadNativeMethods() { }

	private static NativeMethods LoadNativeMethodsUnity() { }

	private static NativeMethods LoadNativeMethodsUsingDllImports() { }

	private static NativeMethods LoadNativeMethodsUsingExplicitLoad() { }

	private static NativeMethods LoadNativeMethodsXamarin() { }

}

