namespace Steamworks;

public class SteamServer : SteamServerClass<SteamServer>
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Action<ValidateAuthTicketResponse_t> <>9__5_0; //Field offset: 0x8
		public static Action<SteamServersConnected_t> <>9__5_1; //Field offset: 0x10
		public static Action<SteamServerConnectFailure_t> <>9__5_2; //Field offset: 0x18
		public static Action<SteamServersDisconnected_t> <>9__5_3; //Field offset: 0x20
		public static Action<SteamNetAuthenticationStatus_t> <>9__5_4; //Field offset: 0x28

		private static <>c() { }

		public <>c() { }

		internal void <InstallEvents>b__5_0(ValidateAuthTicketResponse_t x) { }

		internal void <InstallEvents>b__5_1(SteamServersConnected_t x) { }

		internal void <InstallEvents>b__5_2(SteamServerConnectFailure_t x) { }

		internal void <InstallEvents>b__5_3(SteamServersDisconnected_t x) { }

		internal void <InstallEvents>b__5_4(SteamNetAuthenticationStatus_t x) { }

	}

	[CompilerGenerated]
	private static Action<SteamId, SteamId, AuthResponse> OnValidateAuthTicketResponse; //Field offset: 0x0
	[CompilerGenerated]
	private static Action OnSteamServersConnected; //Field offset: 0x8
	[CompilerGenerated]
	private static Action<Result, Boolean> OnSteamServerConnectFailure; //Field offset: 0x10
	[CompilerGenerated]
	private static Action<Result> OnSteamServersDisconnected; //Field offset: 0x18
	[CompilerGenerated]
	private static Action<SteamNetworkingAvailability> OnSteamNetAuthenticationStatus; //Field offset: 0x20
	private static readonly List<SteamClass> openInterfaces; //Field offset: 0x28
	private static bool _dedicatedServer; //Field offset: 0x30
	private static int _maxplayers; //Field offset: 0x34
	private static int _botcount; //Field offset: 0x38
	private static string _mapname; //Field offset: 0x40
	private static string _modDir; //Field offset: 0x48
	private static string _product; //Field offset: 0x50
	private static string _gameDescription; //Field offset: 0x58
	private static string _serverName; //Field offset: 0x60
	private static bool _passworded; //Field offset: 0x68
	private static string _gametags; //Field offset: 0x70
	private static Dictionary<String, String> KeyValue; //Field offset: 0x78

	public static event Action<SteamNetworkingAvailability> OnSteamNetAuthenticationStatus
	{
		[CompilerGenerated]
		 add { } //Length: 454
		[CompilerGenerated]
		 remove { } //Length: 454
	}

	public static event Action<Result, Boolean> OnSteamServerConnectFailure
	{
		[CompilerGenerated]
		 add { } //Length: 454
		[CompilerGenerated]
		 remove { } //Length: 454
	}

	public static event Action OnSteamServersConnected
	{
		[CompilerGenerated]
		 add { } //Length: 335
		[CompilerGenerated]
		 remove { } //Length: 335
	}

	public static event Action<Result> OnSteamServersDisconnected
	{
		[CompilerGenerated]
		 add { } //Length: 454
		[CompilerGenerated]
		 remove { } //Length: 454
	}

	public static event Action<SteamId, SteamId, AuthResponse> OnValidateAuthTicketResponse
	{
		[CompilerGenerated]
		 add { } //Length: 439
		[CompilerGenerated]
		 remove { } //Length: 439
	}

	public static bool AdvertiseServer
	{
		 set { } //Length: 99
	}

	[Obsolete("Renamed to AdvertiseServer in 1.52")]
	public static bool AutomaticHeartbeats
	{
		 set { } //Length: 99
	}

	public static int BotCount
	{
		 get { } //Length: 83
		 set { } //Length: 264
	}

	public static bool DedicatedServer
	{
		 get { } //Length: 84
		 set { } //Length: 266
	}

	public internal static string GameDescription
	{
		 get { } //Length: 84
		internal set { } //Length: 449
	}

	public static string GameTags
	{
		 get { } //Length: 84
		 set { } //Length: 449
	}

	internal static ISteamGameServer Internal
	{
		internal get { } //Length: 153
	}

	public static bool IsValid
	{
		 get { } //Length: 126
	}

	public static bool LoggedOn
	{
		 get { } //Length: 208
	}

	public static string MapName
	{
		 get { } //Length: 84
		 set { } //Length: 449
	}

	public static int MaxPlayers
	{
		 get { } //Length: 83
		 set { } //Length: 264
	}

	public internal static string ModDir
	{
		 get { } //Length: 84
		internal set { } //Length: 449
	}

	public static bool Passworded
	{
		 get { } //Length: 84
		 set { } //Length: 266
	}

	public internal static string Product
	{
		 get { } //Length: 84
		internal set { } //Length: 449
	}

	public static IPAddress PublicIp
	{
		 get { } //Length: 448
	}

	public static string ServerName
	{
		 get { } //Length: 84
		 set { } //Length: 449
	}

	public static SteamId SteamId
	{
		 get { } //Length: 199
	}

	private static SteamServer() { }

	public SteamServer() { }

	[CompilerGenerated]
	public static void add_OnSteamNetAuthenticationStatus(Action<SteamNetworkingAvailability> value) { }

	[CompilerGenerated]
	public static void add_OnSteamServerConnectFailure(Action<Result, Boolean> value) { }

	[CompilerGenerated]
	public static void add_OnSteamServersConnected(Action value) { }

	[CompilerGenerated]
	public static void add_OnSteamServersDisconnected(Action<Result> value) { }

	[CompilerGenerated]
	public static void add_OnValidateAuthTicketResponse(Action<SteamId, SteamId, AuthResponse> value) { }

	internal static void AddInterface() { }

	public static bool BeginAuthSession(Byte[] data, SteamId steamid) { }

	public static void ClearKeys() { }

	public static void EndSession(SteamId steamid) { }

	[Obsolete("No longer used")]
	public static void ForceHeartbeat() { }

	public static int get_BotCount() { }

	public static bool get_DedicatedServer() { }

	public static string get_GameDescription() { }

	public static string get_GameTags() { }

	internal static ISteamGameServer get_Internal() { }

	public static bool get_IsValid() { }

	public static bool get_LoggedOn() { }

	public static string get_MapName() { }

	public static int get_MaxPlayers() { }

	public static string get_ModDir() { }

	public static bool get_Passworded() { }

	public static string get_Product() { }

	public static IPAddress get_PublicIp() { }

	public static string get_ServerName() { }

	public static SteamId get_SteamId() { }

	public static bool GetOutgoingPacket(out OutgoingPacket packet) { }

	public static void HandleIncomingPacket(IntPtr ptr, int size, uint address, ushort port) { }

	public static void HandleIncomingPacket(Byte[] data, int size, uint address, ushort port) { }

	public static void Init(AppId appid, SteamServerInit init, bool asyncCallbacks = true) { }

	internal virtual bool InitializeInterface(bool server) { }

	internal static void InstallEvents() { }

	public static void LogOff() { }

	public static void LogOnAnonymous() { }

	[CompilerGenerated]
	public static void remove_OnSteamNetAuthenticationStatus(Action<SteamNetworkingAvailability> value) { }

	[CompilerGenerated]
	public static void remove_OnSteamServerConnectFailure(Action<Result, Boolean> value) { }

	[CompilerGenerated]
	public static void remove_OnSteamServersConnected(Action value) { }

	[CompilerGenerated]
	public static void remove_OnSteamServersDisconnected(Action<Result> value) { }

	[CompilerGenerated]
	public static void remove_OnValidateAuthTicketResponse(Action<SteamId, SteamId, AuthResponse> value) { }

	public static void RunCallbacks() { }

	public static void set_AdvertiseServer(bool value) { }

	public static void set_AutomaticHeartbeats(bool value) { }

	public static void set_BotCount(int value) { }

	public static void set_DedicatedServer(bool value) { }

	internal static void set_GameDescription(string value) { }

	public static void set_GameTags(string value) { }

	public static void set_MapName(string value) { }

	public static void set_MaxPlayers(int value) { }

	internal static void set_ModDir(string value) { }

	public static void set_Passworded(bool value) { }

	internal static void set_Product(string value) { }

	public static void set_ServerName(string value) { }

	public static void SetKey(string Key, string Value) { }

	public static void Shutdown() { }

	internal static void ShutdownInterfaces() { }

	public static void UpdatePlayer(SteamId steamid, string name, int score) { }

	public static UserHasLicenseForAppResult UserHasLicenseForApp(SteamId steamid, AppId appid) { }

}

