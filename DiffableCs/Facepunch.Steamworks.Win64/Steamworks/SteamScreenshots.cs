namespace Steamworks;

public class SteamScreenshots : SteamClientClass<SteamScreenshots>
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Action<ScreenshotRequested_t> <>9__3_0; //Field offset: 0x8
		public static Action<ScreenshotReady_t> <>9__3_1; //Field offset: 0x10

		private static <>c() { }

		public <>c() { }

		internal void <InstallEvents>b__3_0(ScreenshotRequested_t x) { }

		internal void <InstallEvents>b__3_1(ScreenshotReady_t x) { }

	}

	[CompilerGenerated]
	private static Action OnScreenshotRequested; //Field offset: 0x0
	[CompilerGenerated]
	private static Action<Screenshot> OnScreenshotReady; //Field offset: 0x8
	[CompilerGenerated]
	private static Action<Result> OnScreenshotFailed; //Field offset: 0x10

	public static event Action<Result> OnScreenshotFailed
	{
		[CompilerGenerated]
		 add { } //Length: 395
		[CompilerGenerated]
		 remove { } //Length: 395
	}

	public static event Action<Screenshot> OnScreenshotReady
	{
		[CompilerGenerated]
		 add { } //Length: 395
		[CompilerGenerated]
		 remove { } //Length: 395
	}

	public static event Action OnScreenshotRequested
	{
		[CompilerGenerated]
		 add { } //Length: 266
		[CompilerGenerated]
		 remove { } //Length: 266
	}

	public static bool Hooked
	{
		 get { } //Length: 154
		 set { } //Length: 159
	}

	internal static ISteamScreenshots Internal
	{
		internal get { } //Length: 153
	}

	public SteamScreenshots() { }

	[CompilerGenerated]
	public static void add_OnScreenshotFailed(Action<Result> value) { }

	[CompilerGenerated]
	public static void add_OnScreenshotReady(Action<Screenshot> value) { }

	[CompilerGenerated]
	public static void add_OnScreenshotRequested(Action value) { }

	public static Nullable<Screenshot> AddScreenshot(string filename, string thumbnail, int width, int height) { }

	public static bool get_Hooked() { }

	internal static ISteamScreenshots get_Internal() { }

	internal virtual bool InitializeInterface(bool server) { }

	internal static void InstallEvents() { }

	[CompilerGenerated]
	public static void remove_OnScreenshotFailed(Action<Result> value) { }

	[CompilerGenerated]
	public static void remove_OnScreenshotReady(Action<Screenshot> value) { }

	[CompilerGenerated]
	public static void remove_OnScreenshotRequested(Action value) { }

	public static void set_Hooked(bool value) { }

	public static void TriggerScreenshot() { }

	public static Nullable<Screenshot> WriteScreenshot(Byte[] data, int width, int height) { }

}

