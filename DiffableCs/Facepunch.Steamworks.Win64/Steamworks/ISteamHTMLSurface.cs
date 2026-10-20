namespace Steamworks;

internal class ISteamHTMLSurface : SteamInterface
{

	private static void _AddHeader(IntPtr self, HHTMLBrowser unBrowserHandle, string pchKey, string pchValue) { }

	private static void _AllowStartRequest(IntPtr self, HHTMLBrowser unBrowserHandle, bool bAllowed) { }

	private static void _CopyToClipboard(IntPtr self, HHTMLBrowser unBrowserHandle) { }

	private static SteamAPICall_t _CreateBrowser(IntPtr self, string pchUserAgent, string pchUserCSS) { }

	private static void _ExecuteJavascript(IntPtr self, HHTMLBrowser unBrowserHandle, string pchScript) { }

	private static void _FileLoadDialogResponse(IntPtr self, HHTMLBrowser unBrowserHandle, string pchSelectedFiles) { }

	private static void _Find(IntPtr self, HHTMLBrowser unBrowserHandle, string pchSearchStr, bool bCurrentlyInFind, bool bReverse) { }

	private static void _GetLinkAtPosition(IntPtr self, HHTMLBrowser unBrowserHandle, int x, int y) { }

	private static void _GoBack(IntPtr self, HHTMLBrowser unBrowserHandle) { }

	private static void _GoForward(IntPtr self, HHTMLBrowser unBrowserHandle) { }

	private static bool _Init(IntPtr self) { }

	private static void _JSDialogResponse(IntPtr self, HHTMLBrowser unBrowserHandle, bool bResult) { }

	private static void _KeyChar(IntPtr self, HHTMLBrowser unBrowserHandle, uint cUnicodeChar, IntPtr eHTMLKeyModifiers) { }

	private static void _KeyDown(IntPtr self, HHTMLBrowser unBrowserHandle, uint nNativeKeyCode, IntPtr eHTMLKeyModifiers, bool bIsSystemKey) { }

	private static void _KeyUp(IntPtr self, HHTMLBrowser unBrowserHandle, uint nNativeKeyCode, IntPtr eHTMLKeyModifiers) { }

	private static void _LoadURL(IntPtr self, HHTMLBrowser unBrowserHandle, string pchURL, string pchPostData) { }

	private static void _MouseDoubleClick(IntPtr self, HHTMLBrowser unBrowserHandle, IntPtr eMouseButton) { }

	private static void _MouseDown(IntPtr self, HHTMLBrowser unBrowserHandle, IntPtr eMouseButton) { }

	private static void _MouseMove(IntPtr self, HHTMLBrowser unBrowserHandle, int x, int y) { }

	private static void _MouseUp(IntPtr self, HHTMLBrowser unBrowserHandle, IntPtr eMouseButton) { }

	private static void _MouseWheel(IntPtr self, HHTMLBrowser unBrowserHandle, int nDelta) { }

	private static void _OpenDeveloperTools(IntPtr self, HHTMLBrowser unBrowserHandle) { }

	private static void _PasteFromClipboard(IntPtr self, HHTMLBrowser unBrowserHandle) { }

	private static void _Reload(IntPtr self, HHTMLBrowser unBrowserHandle) { }

	private static void _RemoveBrowser(IntPtr self, HHTMLBrowser unBrowserHandle) { }

	private static void _SetBackgroundMode(IntPtr self, HHTMLBrowser unBrowserHandle, bool bBackgroundMode) { }

	private static void _SetCookie(IntPtr self, string pchHostname, string pchKey, string pchValue, string pchPath, RTime32 nExpires, bool bSecure, bool bHTTPOnly) { }

	private static void _SetDPIScalingFactor(IntPtr self, HHTMLBrowser unBrowserHandle, float flDPIScaling) { }

	private static void _SetHorizontalScroll(IntPtr self, HHTMLBrowser unBrowserHandle, uint nAbsolutePixelScroll) { }

	private static void _SetKeyFocus(IntPtr self, HHTMLBrowser unBrowserHandle, bool bHasKeyFocus) { }

	private static void _SetPageScaleFactor(IntPtr self, HHTMLBrowser unBrowserHandle, float flZoom, int nPointX, int nPointY) { }

	private static void _SetSize(IntPtr self, HHTMLBrowser unBrowserHandle, uint unWidth, uint unHeight) { }

	private static void _SetVerticalScroll(IntPtr self, HHTMLBrowser unBrowserHandle, uint nAbsolutePixelScroll) { }

	private static bool _Shutdown(IntPtr self) { }

	private static void _StopFind(IntPtr self, HHTMLBrowser unBrowserHandle) { }

	private static void _StopLoad(IntPtr self, HHTMLBrowser unBrowserHandle) { }

	private static void _ViewSource(IntPtr self, HHTMLBrowser unBrowserHandle) { }

	internal ISteamHTMLSurface(bool IsGameServer) { }

	internal void AddHeader(HHTMLBrowser unBrowserHandle, string pchKey, string pchValue) { }

	internal void AllowStartRequest(HHTMLBrowser unBrowserHandle, bool bAllowed) { }

	internal void CopyToClipboard(HHTMLBrowser unBrowserHandle) { }

	internal CallResult<HTML_BrowserReady_t> CreateBrowser(string pchUserAgent, string pchUserCSS) { }

	internal void ExecuteJavascript(HHTMLBrowser unBrowserHandle, string pchScript) { }

	internal void FileLoadDialogResponse(HHTMLBrowser unBrowserHandle, string pchSelectedFiles) { }

	internal void Find(HHTMLBrowser unBrowserHandle, string pchSearchStr, bool bCurrentlyInFind, bool bReverse) { }

	internal void GetLinkAtPosition(HHTMLBrowser unBrowserHandle, int x, int y) { }

	public virtual IntPtr GetUserInterfacePointer() { }

	internal void GoBack(HHTMLBrowser unBrowserHandle) { }

	internal void GoForward(HHTMLBrowser unBrowserHandle) { }

	internal bool Init() { }

	internal void JSDialogResponse(HHTMLBrowser unBrowserHandle, bool bResult) { }

	internal void KeyChar(HHTMLBrowser unBrowserHandle, uint cUnicodeChar, IntPtr eHTMLKeyModifiers) { }

	internal void KeyDown(HHTMLBrowser unBrowserHandle, uint nNativeKeyCode, IntPtr eHTMLKeyModifiers, bool bIsSystemKey) { }

	internal void KeyUp(HHTMLBrowser unBrowserHandle, uint nNativeKeyCode, IntPtr eHTMLKeyModifiers) { }

	internal void LoadURL(HHTMLBrowser unBrowserHandle, string pchURL, string pchPostData) { }

	internal void MouseDoubleClick(HHTMLBrowser unBrowserHandle, IntPtr eMouseButton) { }

	internal void MouseDown(HHTMLBrowser unBrowserHandle, IntPtr eMouseButton) { }

	internal void MouseMove(HHTMLBrowser unBrowserHandle, int x, int y) { }

	internal void MouseUp(HHTMLBrowser unBrowserHandle, IntPtr eMouseButton) { }

	internal void MouseWheel(HHTMLBrowser unBrowserHandle, int nDelta) { }

	internal void OpenDeveloperTools(HHTMLBrowser unBrowserHandle) { }

	internal void PasteFromClipboard(HHTMLBrowser unBrowserHandle) { }

	internal void Reload(HHTMLBrowser unBrowserHandle) { }

	internal void RemoveBrowser(HHTMLBrowser unBrowserHandle) { }

	internal void SetBackgroundMode(HHTMLBrowser unBrowserHandle, bool bBackgroundMode) { }

	internal void SetCookie(string pchHostname, string pchKey, string pchValue, string pchPath, RTime32 nExpires, bool bSecure, bool bHTTPOnly) { }

	internal void SetDPIScalingFactor(HHTMLBrowser unBrowserHandle, float flDPIScaling) { }

	internal void SetHorizontalScroll(HHTMLBrowser unBrowserHandle, uint nAbsolutePixelScroll) { }

	internal void SetKeyFocus(HHTMLBrowser unBrowserHandle, bool bHasKeyFocus) { }

	internal void SetPageScaleFactor(HHTMLBrowser unBrowserHandle, float flZoom, int nPointX, int nPointY) { }

	internal void SetSize(HHTMLBrowser unBrowserHandle, uint unWidth, uint unHeight) { }

	internal void SetVerticalScroll(HHTMLBrowser unBrowserHandle, uint nAbsolutePixelScroll) { }

	internal bool Shutdown() { }

	internal static IntPtr SteamAPI_SteamHTMLSurface_v005() { }

	internal void StopFind(HHTMLBrowser unBrowserHandle) { }

	internal void StopLoad(HHTMLBrowser unBrowserHandle) { }

	internal void ViewSource(HHTMLBrowser unBrowserHandle) { }

}

