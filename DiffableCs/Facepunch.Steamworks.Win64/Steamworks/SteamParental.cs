namespace Steamworks;

public class SteamParental : SteamSharedClass<SteamParental>
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Action<SteamParentalSettingsChanged_t> <>9__3_0; //Field offset: 0x8

		private static <>c() { }

		public <>c() { }

		internal void <InstallEvents>b__3_0(SteamParentalSettingsChanged_t x) { }

	}

	[CompilerGenerated]
	private static Action OnSettingsChanged; //Field offset: 0x0

	public static event Action OnSettingsChanged
	{
		[CompilerGenerated]
		 add { } //Length: 266
		[CompilerGenerated]
		 remove { } //Length: 266
	}

	internal static ISteamParentalSettings Internal
	{
		internal get { } //Length: 149
	}

	public static bool IsParentalLockEnabled
	{
		 get { } //Length: 154
	}

	public static bool IsParentalLockLocked
	{
		 get { } //Length: 154
	}

	public SteamParental() { }

	[CompilerGenerated]
	public static void add_OnSettingsChanged(Action value) { }

	public static bool BIsAppInBlockList(AppId app) { }

	public static bool BIsFeatureInBlockList(ParentalFeature feature) { }

	internal static ISteamParentalSettings get_Internal() { }

	public static bool get_IsParentalLockEnabled() { }

	public static bool get_IsParentalLockLocked() { }

	internal virtual bool InitializeInterface(bool server) { }

	internal static void InstallEvents(bool server) { }

	public static bool IsAppBlocked(AppId app) { }

	public static bool IsFeatureBlocked(ParentalFeature feature) { }

	[CompilerGenerated]
	public static void remove_OnSettingsChanged(Action value) { }

}

