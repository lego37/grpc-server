namespace FTS;

internal static class SystemLibrary
{

	[DefaultDllImportSearchPaths(DllImportSearchPath::SafeDirectories (4096))]
	public static bool FreeLibrary(IntPtr hModule) { }

	[DefaultDllImportSearchPaths(DllImportSearchPath::SafeDirectories (4096))]
	public static uint GetLastError() { }

	[DefaultDllImportSearchPaths(DllImportSearchPath::SafeDirectories (4096))]
	public static IntPtr GetProcAddress(IntPtr hModule, string procedureName) { }

	[DefaultDllImportSearchPaths(DllImportSearchPath::SafeDirectories (4096))]
	public static IntPtr LoadLibrary(string lpFileName) { }

}

