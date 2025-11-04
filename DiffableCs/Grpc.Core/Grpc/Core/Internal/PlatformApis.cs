namespace Grpc.Core.Internal;

internal static class PlatformApis
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Func<Assembly, Boolean> <>9__49_0; //Field offset: 0x8

		private static <>c() { }

		public <>c() { }

		internal bool <TryGetUnityApplicationPlatform>b__49_0(Assembly assembly) { }

	}

	private const string UnityEngineAssemblyName = "UnityEngine"; //Field offset: 0x0
	private const string UnityEngineApplicationClassName = "UnityEngine.Application"; //Field offset: 0x0
	private const string UnityIPhonePlayer = "IPhonePlayer"; //Field offset: 0x0
	private const string XamarinAndroidObjectClassName = "Java.Lang.Object, Mono.Android"; //Field offset: 0x0
	private const string XamarinIOSObjectClassName = "Foundation.NSObject, Xamarin.iOS"; //Field offset: 0x0
	private static readonly bool isLinux; //Field offset: 0x0
	private static readonly bool isMacOSX; //Field offset: 0x1
	private static readonly bool isWindows; //Field offset: 0x2
	private static readonly bool isMono; //Field offset: 0x3
	private static readonly bool isNet5OrHigher; //Field offset: 0x4
	private static readonly bool isNetCore; //Field offset: 0x5
	private static readonly string frameworkDescription; //Field offset: 0x8
	private static readonly string clrVersion; //Field offset: 0x10
	private static readonly string unityApplicationPlatform; //Field offset: 0x18
	private static readonly bool isXamarin; //Field offset: 0x20
	private static readonly bool isXamarinIOS; //Field offset: 0x21
	private static readonly bool isXamarinAndroid; //Field offset: 0x22

	public static string ClrVersion
	{
		 get { } //Length: 84
	}

	public static string FrameworkDescription
	{
		 get { } //Length: 84
	}

	public static bool Is64Bit
	{
		 get { } //Length: 3
	}

	public static bool IsLinux
	{
		 get { } //Length: 83
	}

	public static bool IsMacOSX
	{
		 get { } //Length: 84
	}

	public static bool IsMono
	{
		 get { } //Length: 84
	}

	public static bool IsNet5OrHigher
	{
		 get { } //Length: 84
	}

	public static bool IsNetCore
	{
		 get { } //Length: 84
	}

	public static bool IsUnity
	{
		 get { } //Length: 88
	}

	public static bool IsUnityIOS
	{
		 get { } //Length: 167
	}

	public static bool IsWindows
	{
		 get { } //Length: 84
	}

	public static bool IsXamarin
	{
		 get { } //Length: 84
	}

	public static bool IsXamarinAndroid
	{
		 get { } //Length: 84
	}

	public static bool IsXamarinIOS
	{
		 get { } //Length: 84
	}

	public static CpuArchitecture ProcessArchitecture
	{
		 get { } //Length: 8
	}

	private static PlatformApis() { }

	public static string get_ClrVersion() { }

	public static string get_FrameworkDescription() { }

	public static bool get_Is64Bit() { }

	public static bool get_IsLinux() { }

	public static bool get_IsMacOSX() { }

	public static bool get_IsMono() { }

	public static bool get_IsNet5OrHigher() { }

	public static bool get_IsNetCore() { }

	public static bool get_IsUnity() { }

	public static bool get_IsUnityIOS() { }

	public static bool get_IsWindows() { }

	public static bool get_IsXamarin() { }

	public static bool get_IsXamarinAndroid() { }

	public static bool get_IsXamarinIOS() { }

	public static CpuArchitecture get_ProcessArchitecture() { }

	public static string GetGrpcCoreTargetFrameworkMoniker() { }

	public static string GetUnityApplicationPlatform() { }

	private static string TryGetClrVersion() { }

	private static string TryGetFrameworkDescription() { }

	private static string TryGetUnityApplicationPlatform() { }

}

