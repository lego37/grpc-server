namespace Grpc.Core.Internal;

internal static class CommonPlatformDetection
{
	internal enum CpuArchitecture
	{
		Unknown = 0,
		X86 = 1,
		X64 = 2,
		Arm64 = 3,
	}

	internal enum OSKind
	{
		Unknown = 0,
		Windows = 1,
		Linux = 2,
		MacOSX = 3,
	}


	public static OSKind GetOSKind() { }

	public static CpuArchitecture GetProcessArchitecture() { }

	private static string GetUname() { }

	private static int uname(IntPtr buf) { }

}

