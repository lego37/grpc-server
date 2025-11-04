namespace Steamworks;

public class SteamUtils : SteamSharedClass<SteamUtils>
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Action<IPCountry_t> <>9__3_0; //Field offset: 0x8
		public static Action<LowBatteryPower_t> <>9__3_1; //Field offset: 0x10
		public static Action<SteamShutdown_t> <>9__3_2; //Field offset: 0x18
		public static Action<GamepadTextInputDismissed_t> <>9__3_3; //Field offset: 0x20

		private static <>c() { }

		public <>c() { }

		internal void <InstallEvents>b__3_0(IPCountry_t x) { }

		internal void <InstallEvents>b__3_1(LowBatteryPower_t x) { }

		internal void <InstallEvents>b__3_2(SteamShutdown_t x) { }

		internal void <InstallEvents>b__3_3(GamepadTextInputDismissed_t x) { }

	}

	[CompilerGenerated]
	private struct <CheckFileSignatureAsync>d__41 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncTaskMethodBuilder<CheckFileSignature> <>t__builder; //Field offset: 0x8
		public string filename; //Field offset: 0x20
		private CallResult<CheckFileSignature_t> <>u__1; //Field offset: 0x28

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private static Action OnIpCountryChanged; //Field offset: 0x0
	[CompilerGenerated]
	private static Action<Int32> OnLowBatteryPower; //Field offset: 0x8
	[CompilerGenerated]
	private static Action OnSteamShutdown; //Field offset: 0x10
	[CompilerGenerated]
	private static Action<Boolean> OnGamepadTextInputDismissed; //Field offset: 0x18
	private static NotificationPosition overlayNotificationPosition; //Field offset: 0x20

	public static event Action<Boolean> OnGamepadTextInputDismissed
	{
		[CompilerGenerated]
		 add { } //Length: 454
		[CompilerGenerated]
		 remove { } //Length: 454
	}

	public static event Action OnIpCountryChanged
	{
		[CompilerGenerated]
		 add { } //Length: 335
		[CompilerGenerated]
		 remove { } //Length: 335
	}

	public static event Action<Int32> OnLowBatteryPower
	{
		[CompilerGenerated]
		 add { } //Length: 454
		[CompilerGenerated]
		 remove { } //Length: 454
	}

	public static event Action OnSteamShutdown
	{
		[CompilerGenerated]
		 add { } //Length: 335
		[CompilerGenerated]
		 remove { } //Length: 335
	}

	public static Universe ConnectedUniverse
	{
		 get { } //Length: 199
	}

	public static float CurrentBatteryPower
	{
		 get { } //Length: 195
	}

	public static bool DoesOverlayNeedPresent
	{
		 get { } //Length: 208
	}

	internal static ISteamUtils Internal
	{
		internal get { } //Length: 149
	}

	public static string IpCountry
	{
		 get { } //Length: 212
	}

	public static bool IsOverlayEnabled
	{
		 get { } //Length: 208
	}

	public static bool IsRunningOnSteamDeck
	{
		 get { } //Length: 208
	}

	public static bool IsSteamChinaLauncher
	{
		 get { } //Length: 208
	}

	public static bool IsSteamInBigPictureMode
	{
		 get { } //Length: 208
	}

	public static bool IsSteamRunningInVR
	{
		 get { } //Length: 208
	}

	public static NotificationPosition OverlayNotificationPosition
	{
		 get { } //Length: 83
		 set { } //Length: 226
	}

	public static uint SecondsSinceAppActive
	{
		 get { } //Length: 199
	}

	public static uint SecondsSinceComputerActive
	{
		 get { } //Length: 199
	}

	public static DateTime SteamServerTime
	{
		 get { } //Length: 318
	}

	public static string SteamUILanguage
	{
		 get { } //Length: 212
	}

	public static bool UsingBatteryPower
	{
		 get { } //Length: 95
	}

	public static bool VrHeadsetStreaming
	{
		 get { } //Length: 208
		 set { } //Length: 213
	}

	private static SteamUtils() { }

	public SteamUtils() { }

	[CompilerGenerated]
	public static void add_OnGamepadTextInputDismissed(Action<Boolean> value) { }

	[CompilerGenerated]
	public static void add_OnIpCountryChanged(Action value) { }

	[CompilerGenerated]
	public static void add_OnLowBatteryPower(Action<Int32> value) { }

	[CompilerGenerated]
	public static void add_OnSteamShutdown(Action value) { }

	[AsyncStateMachine(typeof(<CheckFileSignatureAsync>d__41))]
	public static Task<CheckFileSignature> CheckFileSignatureAsync(string filename) { }

	public static string FilterText(TextFilteringContext context, SteamId sourceSteamID, string inputMessage) { }

	public static Universe get_ConnectedUniverse() { }

	public static float get_CurrentBatteryPower() { }

	public static bool get_DoesOverlayNeedPresent() { }

	internal static ISteamUtils get_Internal() { }

	public static string get_IpCountry() { }

	public static bool get_IsOverlayEnabled() { }

	public static bool get_IsRunningOnSteamDeck() { }

	public static bool get_IsSteamChinaLauncher() { }

	public static bool get_IsSteamInBigPictureMode() { }

	public static bool get_IsSteamRunningInVR() { }

	public static NotificationPosition get_OverlayNotificationPosition() { }

	public static uint get_SecondsSinceAppActive() { }

	public static uint get_SecondsSinceComputerActive() { }

	public static DateTime get_SteamServerTime() { }

	public static string get_SteamUILanguage() { }

	public static bool get_UsingBatteryPower() { }

	public static bool get_VrHeadsetStreaming() { }

	public static string GetEnteredGamepadText() { }

	public static Nullable<Image> GetImage(int image) { }

	public static bool GetImageSize(int image, out uint width, out uint height) { }

	public static bool InitFilterText() { }

	internal virtual bool InitializeInterface(bool server) { }

	internal static void InstallEvents(bool server) { }

	internal static bool IsCallComplete(SteamAPICall_t call, out bool failed) { }

	[CompilerGenerated]
	public static void remove_OnGamepadTextInputDismissed(Action<Boolean> value) { }

	[CompilerGenerated]
	public static void remove_OnIpCountryChanged(Action value) { }

	[CompilerGenerated]
	public static void remove_OnLowBatteryPower(Action<Int32> value) { }

	[CompilerGenerated]
	public static void remove_OnSteamShutdown(Action value) { }

	public static void set_OverlayNotificationPosition(NotificationPosition value) { }

	public static void set_VrHeadsetStreaming(bool value) { }

	public static void SetGameLauncherMode(bool mode) { }

	public static void SetOverlayNotificationInset(int x, int y) { }

	public static bool ShowGamepadTextInput(GamepadTextInputMode inputMode, GamepadTextInputLineMode lineInputMode, string description, int maxChars, string existingText = "") { }

	public static void StartVRDashboard() { }

	private static void SteamClosed() { }

}

