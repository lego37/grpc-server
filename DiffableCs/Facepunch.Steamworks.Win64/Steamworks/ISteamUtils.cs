namespace Steamworks;

internal class ISteamUtils : SteamInterface
{

	private static bool _BOverlayNeedsPresent(IntPtr self) { }

	private static SteamAPICall_t _CheckFileSignature(IntPtr self, string szFileName) { }

	private static bool _DismissFloatingGamepadTextInput(IntPtr self) { }

	private static int _FilterText(IntPtr self, TextFilteringContext eContext, SteamId sourceSteamID, string pchInputMessage, IntPtr pchOutFilteredText, uint nByteSizeOutFilteredText) { }

	private static SteamAPICallFailure _GetAPICallFailureReason(IntPtr self, SteamAPICall_t hSteamAPICall) { }

	private static bool _GetAPICallResult(IntPtr self, SteamAPICall_t hSteamAPICall, IntPtr pCallback, int cubCallback, int iCallbackExpected, ref bool pbFailed) { }

	private static uint _GetAppID(IntPtr self) { }

	private static Universe _GetConnectedUniverse(IntPtr self) { }

	private static byte _GetCurrentBatteryPower(IntPtr self) { }

	private static bool _GetEnteredGamepadTextInput(IntPtr self, IntPtr pchText, uint cchText) { }

	private static uint _GetEnteredGamepadTextLength(IntPtr self) { }

	private static bool _GetImageRGBA(IntPtr self, int iImage, out Byte[] pubDest, int nDestBufferSize) { }

	private static bool _GetImageSize(IntPtr self, int iImage, ref uint pnWidth, ref uint pnHeight) { }

	private static uint _GetIPCCallCount(IntPtr self) { }

	private static Utf8StringPointer _GetIPCountry(IntPtr self) { }

	private static SteamIPv6ConnectivityState _GetIPv6ConnectivityState(IntPtr self, SteamIPv6ConnectivityProtocol eProtocol) { }

	private static uint _GetSecondsSinceAppActive(IntPtr self) { }

	private static uint _GetSecondsSinceComputerActive(IntPtr self) { }

	private static uint _GetServerRealTime(IntPtr self) { }

	private static Utf8StringPointer _GetSteamUILanguage(IntPtr self) { }

	private static bool _InitFilterText(IntPtr self, uint unFilterOptions) { }

	private static bool _IsAPICallCompleted(IntPtr self, SteamAPICall_t hSteamAPICall, ref bool pbFailed) { }

	private static bool _IsOverlayEnabled(IntPtr self) { }

	private static bool _IsSteamChinaLauncher(IntPtr self) { }

	private static bool _IsSteamInBigPictureMode(IntPtr self) { }

	private static bool _IsSteamRunningInVR(IntPtr self) { }

	private static bool _IsSteamRunningOnSteamDeck(IntPtr self) { }

	private static bool _IsVRHeadsetStreamingEnabled(IntPtr self) { }

	private static void _SetGameLauncherMode(IntPtr self, bool bLauncherMode) { }

	private static void _SetOverlayNotificationInset(IntPtr self, int nHorizontalInset, int nVerticalInset) { }

	private static void _SetOverlayNotificationPosition(IntPtr self, NotificationPosition eNotificationPosition) { }

	private static void _SetVRHeadsetStreamingEnabled(IntPtr self, bool bEnabled) { }

	private static void _SetWarningMessageHook(IntPtr self, IntPtr pFunction) { }

	private static bool _ShowFloatingGamepadTextInput(IntPtr self, TextInputMode eKeyboardMode, int nTextFieldXPosition, int nTextFieldYPosition, int nTextFieldWidth, int nTextFieldHeight) { }

	private static bool _ShowGamepadTextInput(IntPtr self, GamepadTextInputMode eInputMode, GamepadTextInputLineMode eLineInputMode, string pchDescription, uint unCharMax, string pchExistingText) { }

	private static void _StartVRDashboard(IntPtr self) { }

	internal ISteamUtils(bool IsGameServer) { }

	internal bool BOverlayNeedsPresent() { }

	internal CallResult<CheckFileSignature_t> CheckFileSignature(string szFileName) { }

	internal bool DismissFloatingGamepadTextInput() { }

	internal int FilterText(TextFilteringContext eContext, SteamId sourceSteamID, string pchInputMessage, out string pchOutFilteredText) { }

	internal SteamAPICallFailure GetAPICallFailureReason(SteamAPICall_t hSteamAPICall) { }

	internal bool GetAPICallResult(SteamAPICall_t hSteamAPICall, IntPtr pCallback, int cubCallback, int iCallbackExpected, ref bool pbFailed) { }

	internal uint GetAppID() { }

	internal Universe GetConnectedUniverse() { }

	internal byte GetCurrentBatteryPower() { }

	internal bool GetEnteredGamepadTextInput(out string pchText) { }

	internal uint GetEnteredGamepadTextLength() { }

	internal bool GetImageRGBA(int iImage, out Byte[] pubDest, int nDestBufferSize) { }

	internal bool GetImageSize(int iImage, ref uint pnWidth, ref uint pnHeight) { }

	internal uint GetIPCCallCount() { }

	internal string GetIPCountry() { }

	internal SteamIPv6ConnectivityState GetIPv6ConnectivityState(SteamIPv6ConnectivityProtocol eProtocol) { }

	internal uint GetSecondsSinceAppActive() { }

	internal uint GetSecondsSinceComputerActive() { }

	public virtual IntPtr GetServerInterfacePointer() { }

	internal uint GetServerRealTime() { }

	internal string GetSteamUILanguage() { }

	public virtual IntPtr GetUserInterfacePointer() { }

	internal bool InitFilterText(uint unFilterOptions) { }

	internal bool IsAPICallCompleted(SteamAPICall_t hSteamAPICall, ref bool pbFailed) { }

	internal bool IsOverlayEnabled() { }

	internal bool IsSteamChinaLauncher() { }

	internal bool IsSteamInBigPictureMode() { }

	internal bool IsSteamRunningInVR() { }

	internal bool IsSteamRunningOnSteamDeck() { }

	internal bool IsVRHeadsetStreamingEnabled() { }

	internal void SetGameLauncherMode(bool bLauncherMode) { }

	internal void SetOverlayNotificationInset(int nHorizontalInset, int nVerticalInset) { }

	internal void SetOverlayNotificationPosition(NotificationPosition eNotificationPosition) { }

	internal void SetVRHeadsetStreamingEnabled(bool bEnabled) { }

	internal void SetWarningMessageHook(IntPtr pFunction) { }

	internal bool ShowFloatingGamepadTextInput(TextInputMode eKeyboardMode, int nTextFieldXPosition, int nTextFieldYPosition, int nTextFieldWidth, int nTextFieldHeight) { }

	internal bool ShowGamepadTextInput(GamepadTextInputMode eInputMode, GamepadTextInputLineMode eLineInputMode, string pchDescription, uint unCharMax, string pchExistingText) { }

	internal void StartVRDashboard() { }

	internal static IntPtr SteamAPI_SteamGameServerUtils_v010() { }

	internal static IntPtr SteamAPI_SteamUtils_v010() { }

}

