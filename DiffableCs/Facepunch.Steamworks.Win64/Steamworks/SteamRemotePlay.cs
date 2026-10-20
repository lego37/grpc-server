namespace Steamworks;

public class SteamRemotePlay : SteamClientClass<SteamRemotePlay>
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Action<SteamRemotePlaySessionConnected_t> <>9__3_0; //Field offset: 0x8
		public static Action<SteamRemotePlaySessionDisconnected_t> <>9__3_1; //Field offset: 0x10

		private static <>c() { }

		public <>c() { }

		internal void <InstallEvents>b__3_0(SteamRemotePlaySessionConnected_t x) { }

		internal void <InstallEvents>b__3_1(SteamRemotePlaySessionDisconnected_t x) { }

	}

	[CompilerGenerated]
	private static Action<RemotePlaySession> OnSessionConnected; //Field offset: 0x0
	[CompilerGenerated]
	private static Action<RemotePlaySession> OnSessionDisconnected; //Field offset: 0x8

	public static event Action<RemotePlaySession> OnSessionConnected
	{
		[CompilerGenerated]
		 add { } //Length: 391
		[CompilerGenerated]
		 remove { } //Length: 391
	}

	public static event Action<RemotePlaySession> OnSessionDisconnected
	{
		[CompilerGenerated]
		 add { } //Length: 395
		[CompilerGenerated]
		 remove { } //Length: 395
	}

	internal static ISteamRemotePlay Internal
	{
		internal get { } //Length: 153
	}

	public static int SessionCount
	{
		 get { } //Length: 145
	}

	public SteamRemotePlay() { }

	[CompilerGenerated]
	public static void add_OnSessionConnected(Action<RemotePlaySession> value) { }

	[CompilerGenerated]
	public static void add_OnSessionDisconnected(Action<RemotePlaySession> value) { }

	internal static ISteamRemotePlay get_Internal() { }

	public static int get_SessionCount() { }

	public static RemotePlaySession GetSession(int index) { }

	internal virtual bool InitializeInterface(bool server) { }

	internal void InstallEvents(bool server) { }

	[CompilerGenerated]
	public static void remove_OnSessionConnected(Action<RemotePlaySession> value) { }

	[CompilerGenerated]
	public static void remove_OnSessionDisconnected(Action<RemotePlaySession> value) { }

	public static bool SendInvite(SteamId steamid) { }

}

