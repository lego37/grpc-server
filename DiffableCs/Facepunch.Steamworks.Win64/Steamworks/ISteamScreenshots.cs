namespace Steamworks;

internal class ISteamScreenshots : SteamInterface
{

	private static ScreenshotHandle _AddScreenshotToLibrary(IntPtr self, string pchFilename, string pchThumbnailFilename, int nWidth, int nHeight) { }

	private static ScreenshotHandle _AddVRScreenshotToLibrary(IntPtr self, VRScreenshotType eType, string pchFilename, string pchVRFilename) { }

	private static void _HookScreenshots(IntPtr self, bool bHook) { }

	private static bool _IsScreenshotsHooked(IntPtr self) { }

	private static bool _SetLocation(IntPtr self, ScreenshotHandle hScreenshot, string pchLocation) { }

	private static bool _TagPublishedFile(IntPtr self, ScreenshotHandle hScreenshot, PublishedFileId unPublishedFileID) { }

	private static bool _TagUser(IntPtr self, ScreenshotHandle hScreenshot, SteamId steamID) { }

	private static void _TriggerScreenshot(IntPtr self) { }

	private static ScreenshotHandle _WriteScreenshot(IntPtr self, IntPtr pubRGB, uint cubRGB, int nWidth, int nHeight) { }

	internal ISteamScreenshots(bool IsGameServer) { }

	internal ScreenshotHandle AddScreenshotToLibrary(string pchFilename, string pchThumbnailFilename, int nWidth, int nHeight) { }

	internal ScreenshotHandle AddVRScreenshotToLibrary(VRScreenshotType eType, string pchFilename, string pchVRFilename) { }

	public virtual IntPtr GetUserInterfacePointer() { }

	internal void HookScreenshots(bool bHook) { }

	internal bool IsScreenshotsHooked() { }

	internal bool SetLocation(ScreenshotHandle hScreenshot, string pchLocation) { }

	internal static IntPtr SteamAPI_SteamScreenshots_v003() { }

	internal bool TagPublishedFile(ScreenshotHandle hScreenshot, PublishedFileId unPublishedFileID) { }

	internal bool TagUser(ScreenshotHandle hScreenshot, SteamId steamID) { }

	internal void TriggerScreenshot() { }

	internal ScreenshotHandle WriteScreenshot(IntPtr pubRGB, uint cubRGB, int nWidth, int nHeight) { }

}

