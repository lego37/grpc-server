namespace Steamworks;

public static class SteamClient
{
	private static bool initialized; //Field offset: 0x0
	private static readonly List<SteamClass> openInterfaces; //Field offset: 0x8
	[CompilerGenerated]
	private static AppId <AppId>k__BackingField; //Field offset: 0x10

	public internal static AppId AppId
	{
		[CompilerGenerated]
		 get { } //Length: 83
		[CompilerGenerated]
		internal set { } //Length: 88
	}

	public static bool IsLoggedOn
	{
		 get { } //Length: 208
	}

	public static bool IsValid
	{
		 get { } //Length: 83
	}

	public static string Name
	{
		 get { } //Length: 158
	}

	public static FriendState State
	{
		 get { } //Length: 145
	}

	public static SteamId SteamId
	{
		 get { } //Length: 199
	}

	private static SteamClient() { }

	internal static void AddInterface() { }

	internal static void Cleanup() { }

	[CompilerGenerated]
	public static AppId get_AppId() { }

	public static bool get_IsLoggedOn() { }

	public static bool get_IsValid() { }

	public static string get_Name() { }

	public static FriendState get_State() { }

	public static SteamId get_SteamId() { }

	public static void Init(uint appid, bool asyncCallbacks = true) { }

	public static bool RestartAppIfNecessary(uint appid) { }

	public static void RunCallbacks() { }

	[CompilerGenerated]
	internal static void set_AppId(AppId value) { }

	public static void Shutdown() { }

	internal static void ShutdownInterfaces() { }

	internal static void ValidCheck() { }

}

