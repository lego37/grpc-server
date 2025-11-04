namespace Steamworks;

public class SteamUser : SteamClientClass<SteamUser>
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Action<SteamServersConnected_t> <>9__4_0; //Field offset: 0x8
		public static Action<SteamServerConnectFailure_t> <>9__4_1; //Field offset: 0x10
		public static Action<SteamServersDisconnected_t> <>9__4_2; //Field offset: 0x18
		public static Action<ClientGameServerDeny_t> <>9__4_3; //Field offset: 0x20
		public static Action<LicensesUpdated_t> <>9__4_4; //Field offset: 0x28
		public static Action<ValidateAuthTicketResponse_t> <>9__4_5; //Field offset: 0x30
		public static Action<MicroTxnAuthorizationResponse_t> <>9__4_6; //Field offset: 0x38
		public static Action<GameWebCallback_t> <>9__4_7; //Field offset: 0x40
		public static Action<GetAuthSessionTicketResponse_t> <>9__4_8; //Field offset: 0x48
		public static Action<DurationControl_t> <>9__4_9; //Field offset: 0x50

		private static <>c() { }

		public <>c() { }

		internal void <InstallEvents>b__4_0(SteamServersConnected_t x) { }

		internal void <InstallEvents>b__4_1(SteamServerConnectFailure_t x) { }

		internal void <InstallEvents>b__4_2(SteamServersDisconnected_t x) { }

		internal void <InstallEvents>b__4_3(ClientGameServerDeny_t x) { }

		internal void <InstallEvents>b__4_4(LicensesUpdated_t x) { }

		internal void <InstallEvents>b__4_5(ValidateAuthTicketResponse_t x) { }

		internal void <InstallEvents>b__4_6(MicroTxnAuthorizationResponse_t x) { }

		internal void <InstallEvents>b__4_7(GameWebCallback_t x) { }

		internal void <InstallEvents>b__4_8(GetAuthSessionTicketResponse_t x) { }

		internal void <InstallEvents>b__4_9(DurationControl_t x) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass54_0
	{
		public AuthTicket ticket; //Field offset: 0x10
		public Result result; //Field offset: 0x18

		public <>c__DisplayClass54_0() { }

		internal void <GetAuthSessionTicketAsync>g__f|0(GetAuthSessionTicketResponse_t t) { }

	}

	[CompilerGenerated]
	private struct <GetAuthSessionTicketAsync>d__54 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncTaskMethodBuilder<AuthTicket> <>t__builder; //Field offset: 0x8
		public double timeoutSeconds; //Field offset: 0x20
		private <>c__DisplayClass54_0 <>8__1; //Field offset: 0x28
		private Stopwatch <stopwatch>5__2; //Field offset: 0x30
		private TaskAwaiter <>u__1; //Field offset: 0x38

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <GetDurationControl>d__72 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncTaskMethodBuilder<DurationControl> <>t__builder; //Field offset: 0x8
		private CallResult<DurationControl_t> <>u__1; //Field offset: 0x20

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <GetStoreAuthUrlAsync>d__61 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncTaskMethodBuilder<String> <>t__builder; //Field offset: 0x8
		public string url; //Field offset: 0x20
		private CallResult<StoreAuthURLResponse_t> <>u__1; //Field offset: 0x28

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <RequestEncryptedAppTicketAsync>d__70 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncTaskMethodBuilder<Byte[]> <>t__builder; //Field offset: 0x8
		public Byte[] dataToInclude; //Field offset: 0x20
		private IntPtr <dataPtr>5__2; //Field offset: 0x28
		private CallResult<EncryptedAppTicketResponse_t> <>u__1; //Field offset: 0x30

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <RequestEncryptedAppTicketAsync>d__71 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncTaskMethodBuilder<Byte[]> <>t__builder; //Field offset: 0x8
		private CallResult<EncryptedAppTicketResponse_t> <>u__1; //Field offset: 0x20

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	private static Dictionary<String, String> richPresence; //Field offset: 0x0
	[CompilerGenerated]
	private static Action OnSteamServersConnected; //Field offset: 0x8
	[CompilerGenerated]
	private static Action OnSteamServerConnectFailure; //Field offset: 0x10
	[CompilerGenerated]
	private static Action OnSteamServersDisconnected; //Field offset: 0x18
	[CompilerGenerated]
	private static Action OnClientGameServerDeny; //Field offset: 0x20
	[CompilerGenerated]
	private static Action OnLicensesUpdated; //Field offset: 0x28
	[CompilerGenerated]
	private static Action<SteamId, SteamId, AuthResponse> OnValidateAuthTicketResponse; //Field offset: 0x30
	[CompilerGenerated]
	private static Action<GetAuthSessionTicketResponse_t> OnGetAuthSessionTicketResponse; //Field offset: 0x38
	[CompilerGenerated]
	private static Action<AppId, UInt64, Boolean> OnMicroTxnAuthorizationResponse; //Field offset: 0x40
	[CompilerGenerated]
	private static Action<String> OnGameWebCallback; //Field offset: 0x48
	[CompilerGenerated]
	private static Action<DurationControl> OnDurationControl; //Field offset: 0x50
	private static bool _recordingVoice; //Field offset: 0x58
	private static Byte[] readBuffer; //Field offset: 0x60
	private static uint sampleRate; //Field offset: 0x68

	public static event Action OnClientGameServerDeny
	{
		[CompilerGenerated]
		 add { } //Length: 335
		[CompilerGenerated]
		 remove { } //Length: 335
	}

	public static event Action<DurationControl> OnDurationControl
	{
		[CompilerGenerated]
		 add { } //Length: 454
		[CompilerGenerated]
		 remove { } //Length: 454
	}

	public static event Action<String> OnGameWebCallback
	{
		[CompilerGenerated]
		 add { } //Length: 454
		[CompilerGenerated]
		 remove { } //Length: 454
	}

	internal static event Action<GetAuthSessionTicketResponse_t> OnGetAuthSessionTicketResponse
	{
		[CompilerGenerated]
		internal add { } //Length: 454
		[CompilerGenerated]
		internal remove { } //Length: 454
	}

	public static event Action OnLicensesUpdated
	{
		[CompilerGenerated]
		 add { } //Length: 335
		[CompilerGenerated]
		 remove { } //Length: 335
	}

	public static event Action<AppId, UInt64, Boolean> OnMicroTxnAuthorizationResponse
	{
		[CompilerGenerated]
		 add { } //Length: 454
		[CompilerGenerated]
		 remove { } //Length: 454
	}

	public static event Action OnSteamServerConnectFailure
	{
		[CompilerGenerated]
		 add { } //Length: 335
		[CompilerGenerated]
		 remove { } //Length: 335
	}

	public static event Action OnSteamServersConnected
	{
		[CompilerGenerated]
		 add { } //Length: 335
		[CompilerGenerated]
		 remove { } //Length: 335
	}

	public static event Action OnSteamServersDisconnected
	{
		[CompilerGenerated]
		 add { } //Length: 335
		[CompilerGenerated]
		 remove { } //Length: 335
	}

	public static event Action<SteamId, SteamId, AuthResponse> OnValidateAuthTicketResponse
	{
		[CompilerGenerated]
		 add { } //Length: 454
		[CompilerGenerated]
		 remove { } //Length: 454
	}

	public static bool HasVoiceData
	{
		 get { } //Length: 243
	}

	internal static ISteamUser Internal
	{
		internal get { } //Length: 153
	}

	public static bool IsBehindNAT
	{
		 get { } //Length: 208
	}

	public static bool IsPhoneIdentifying
	{
		 get { } //Length: 208
	}

	public static bool IsPhoneRequiringVerification
	{
		 get { } //Length: 208
	}

	public static bool IsPhoneVerified
	{
		 get { } //Length: 208
	}

	public static bool IsTwoFactorEnabled
	{
		 get { } //Length: 208
	}

	public static uint OptimalSampleRate
	{
		 get { } //Length: 199
	}

	public static uint SampleRate
	{
		 get { } //Length: 83
		 set { } //Length: 364
	}

	public static int SteamLevel
	{
		 get { } //Length: 199
	}

	public static bool VoiceRecord
	{
		 get { } //Length: 84
		 set { } //Length: 389
	}

	private static SteamUser() { }

	public SteamUser() { }

	[CompilerGenerated]
	public static void add_OnClientGameServerDeny(Action value) { }

	[CompilerGenerated]
	public static void add_OnDurationControl(Action<DurationControl> value) { }

	[CompilerGenerated]
	public static void add_OnGameWebCallback(Action<String> value) { }

	[CompilerGenerated]
	internal static void add_OnGetAuthSessionTicketResponse(Action<GetAuthSessionTicketResponse_t> value) { }

	[CompilerGenerated]
	public static void add_OnLicensesUpdated(Action value) { }

	[CompilerGenerated]
	public static void add_OnMicroTxnAuthorizationResponse(Action<AppId, UInt64, Boolean> value) { }

	[CompilerGenerated]
	public static void add_OnSteamServerConnectFailure(Action value) { }

	[CompilerGenerated]
	public static void add_OnSteamServersConnected(Action value) { }

	[CompilerGenerated]
	public static void add_OnSteamServersDisconnected(Action value) { }

	[CompilerGenerated]
	public static void add_OnValidateAuthTicketResponse(Action<SteamId, SteamId, AuthResponse> value) { }

	public static BeginAuthResult BeginAuthSession(Byte[] ticketData, SteamId steamid) { }

	public static int DecompressVoice(Byte[] from, Stream output) { }

	public static int DecompressVoice(IntPtr from, int length, IntPtr to, int bufferSize) { }

	public static int DecompressVoice(Stream input, int length, Stream output) { }

	public static void EndAuthSession(SteamId steamid) { }

	public static bool get_HasVoiceData() { }

	internal static ISteamUser get_Internal() { }

	public static bool get_IsBehindNAT() { }

	public static bool get_IsPhoneIdentifying() { }

	public static bool get_IsPhoneRequiringVerification() { }

	public static bool get_IsPhoneVerified() { }

	public static bool get_IsTwoFactorEnabled() { }

	public static uint get_OptimalSampleRate() { }

	public static uint get_SampleRate() { }

	public static int get_SteamLevel() { }

	public static bool get_VoiceRecord() { }

	public static AuthTicket GetAuthSessionTicket() { }

	[AsyncStateMachine(typeof(<GetAuthSessionTicketAsync>d__54))]
	public static Task<AuthTicket> GetAuthSessionTicketAsync(double timeoutSeconds = 10) { }

	[AsyncStateMachine(typeof(<GetDurationControl>d__72))]
	public static Task<DurationControl> GetDurationControl() { }

	[AsyncStateMachine(typeof(<GetStoreAuthUrlAsync>d__61))]
	public static Task<String> GetStoreAuthUrlAsync(string url) { }

	internal virtual bool InitializeInterface(bool server) { }

	internal static void InstallEvents() { }

	public static int ReadVoiceData(Stream stream) { }

	public static Byte[] ReadVoiceDataBytes() { }

	[CompilerGenerated]
	public static void remove_OnClientGameServerDeny(Action value) { }

	[CompilerGenerated]
	public static void remove_OnDurationControl(Action<DurationControl> value) { }

	[CompilerGenerated]
	public static void remove_OnGameWebCallback(Action<String> value) { }

	[CompilerGenerated]
	internal static void remove_OnGetAuthSessionTicketResponse(Action<GetAuthSessionTicketResponse_t> value) { }

	[CompilerGenerated]
	public static void remove_OnLicensesUpdated(Action value) { }

	[CompilerGenerated]
	public static void remove_OnMicroTxnAuthorizationResponse(Action<AppId, UInt64, Boolean> value) { }

	[CompilerGenerated]
	public static void remove_OnSteamServerConnectFailure(Action value) { }

	[CompilerGenerated]
	public static void remove_OnSteamServersConnected(Action value) { }

	[CompilerGenerated]
	public static void remove_OnSteamServersDisconnected(Action value) { }

	[CompilerGenerated]
	public static void remove_OnValidateAuthTicketResponse(Action<SteamId, SteamId, AuthResponse> value) { }

	[AsyncStateMachine(typeof(<RequestEncryptedAppTicketAsync>d__70))]
	public static Task<Byte[]> RequestEncryptedAppTicketAsync(Byte[] dataToInclude) { }

	[AsyncStateMachine(typeof(<RequestEncryptedAppTicketAsync>d__71))]
	public static Task<Byte[]> RequestEncryptedAppTicketAsync() { }

	public static void set_SampleRate(uint value) { }

	public static void set_VoiceRecord(bool value) { }

}

