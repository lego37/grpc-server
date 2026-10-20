namespace Steamworks;

public class SteamNetworkingUtils : SteamSharedClass<SteamNetworkingUtils>
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Action<SteamRelayNetworkStatus_t> <>9__3_0; //Field offset: 0x8

		private static <>c() { }

		public <>c() { }

		internal void <InstallCallbacks>b__3_0(SteamRelayNetworkStatus_t x) { }

	}

	[CompilerGenerated]
	private struct <WaitForPingDataAsync>d__15 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncTaskMethodBuilder <>t__builder; //Field offset: 0x8
		public float maxAgeInSeconds; //Field offset: 0x20
		private SteamRelayNetworkStatus_t <status>5__2; //Field offset: 0x28
		private TaskAwaiter <>u__1; //Field offset: 0x40

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	private struct DebugMessage
	{
		public NetDebugOutput Type; //Field offset: 0x0
		public string Msg; //Field offset: 0x8

	}

	[CompilerGenerated]
	private static Action<NetDebugOutput, String> OnDebugOutput; //Field offset: 0x0
	[CompilerGenerated]
	private static SteamNetworkingAvailability <Status>k__BackingField; //Field offset: 0x8
	private static NetDebugOutput _debugLevel; //Field offset: 0xC
	private static NetDebugFunc _debugFunc; //Field offset: 0x10
	private static ConcurrentQueue<DebugMessage> debugMessages; //Field offset: 0x18

	public static event Action<NetDebugOutput, String> OnDebugOutput
	{
		[CompilerGenerated]
		 add { } //Length: 439
		[CompilerGenerated]
		 remove { } //Length: 439
	}

	public static int AllowWithoutAuth
	{
		 get { } //Length: 72
		 set { } //Length: 81
	}

	public static int ConnectionTimeout
	{
		 get { } //Length: 72
		 set { } //Length: 81
	}

	public static NetDebugOutput DebugLevel
	{
		 get { } //Length: 83
		 set { } //Length: 634
	}

	public static int DebugLevelAckRTT
	{
		 get { } //Length: 72
		 set { } //Length: 81
	}

	public static int DebugLevelMessage
	{
		 get { } //Length: 72
		 set { } //Length: 81
	}

	public static int DebugLevelP2PRendezvous
	{
		 get { } //Length: 72
		 set { } //Length: 81
	}

	public static int DebugLevelPacketDecode
	{
		 get { } //Length: 72
		 set { } //Length: 81
	}

	public static int DebugLevelPacketGaps
	{
		 get { } //Length: 72
		 set { } //Length: 81
	}

	public static int DebugLevelSDRRelayPings
	{
		 get { } //Length: 72
		 set { } //Length: 81
	}

	public static float FakeRecvPacketLag
	{
		 get { } //Length: 72
		 set { } //Length: 90
	}

	public static float FakeRecvPacketLoss
	{
		 get { } //Length: 72
		 set { } //Length: 90
	}

	public static float FakeSendPacketLag
	{
		 get { } //Length: 72
		 set { } //Length: 90
	}

	public static float FakeSendPacketLoss
	{
		 get { } //Length: 72
		 set { } //Length: 90
	}

	internal static ISteamNetworkingUtils Internal
	{
		internal get { } //Length: 149
	}

	public static Nullable<NetPingLocation> LocalPingLocation
	{
		 get { } //Length: 633
	}

	public static long LocalTimestamp
	{
		 get { } //Length: 199
	}

	public static int NagleTime
	{
		 get { } //Length: 72
		 set { } //Length: 81
	}

	public static int SendBufferSize
	{
		 get { } //Length: 72
		 set { } //Length: 81
	}

	public static int SendRateMax
	{
		 get { } //Length: 72
		 set { } //Length: 81
	}

	public static int SendRateMin
	{
		 get { } //Length: 72
		 set { } //Length: 81
	}

	public private static SteamNetworkingAvailability Status
	{
		[CompilerGenerated]
		 get { } //Length: 83
		[CompilerGenerated]
		private set { } //Length: 88
	}

	public static int Timeout
	{
		 get { } //Length: 72
		 set { } //Length: 81
	}

	public static int Unencrypted
	{
		 get { } //Length: 72
		 set { } //Length: 81
	}

	private static SteamNetworkingUtils() { }

	public SteamNetworkingUtils() { }

	[CompilerGenerated]
	public static void add_OnDebugOutput(Action<NetDebugOutput, String> value) { }

	internal static NetMsg* AllocateMessage() { }

	public static int EstimatePingTo(NetPingLocation target) { }

	public static int get_AllowWithoutAuth() { }

	public static int get_ConnectionTimeout() { }

	public static NetDebugOutput get_DebugLevel() { }

	public static int get_DebugLevelAckRTT() { }

	public static int get_DebugLevelMessage() { }

	public static int get_DebugLevelP2PRendezvous() { }

	public static int get_DebugLevelPacketDecode() { }

	public static int get_DebugLevelPacketGaps() { }

	public static int get_DebugLevelSDRRelayPings() { }

	public static float get_FakeRecvPacketLag() { }

	public static float get_FakeRecvPacketLoss() { }

	public static float get_FakeSendPacketLag() { }

	public static float get_FakeSendPacketLoss() { }

	internal static ISteamNetworkingUtils get_Internal() { }

	public static Nullable<NetPingLocation> get_LocalPingLocation() { }

	public static long get_LocalTimestamp() { }

	public static int get_NagleTime() { }

	public static int get_SendBufferSize() { }

	public static int get_SendRateMax() { }

	public static int get_SendRateMin() { }

	[CompilerGenerated]
	public static SteamNetworkingAvailability get_Status() { }

	public static int get_Timeout() { }

	public static int get_Unencrypted() { }

	internal static float GetConfigFloat(NetConfig type) { }

	internal static int GetConfigInt(NetConfig type) { }

	internal virtual bool InitializeInterface(bool server) { }

	public static void InitRelayNetworkAccess() { }

	private static void InstallCallbacks(bool server) { }

	internal static void LogDebugMessage(NetDebugOutput type, string message) { }

	[MonoPInvokeCallback]
	private static void OnDebugMessage(NetDebugOutput nType, IntPtr str) { }

	internal static void OutputDebugMessages() { }

	[CompilerGenerated]
	public static void remove_OnDebugOutput(Action<NetDebugOutput, String> value) { }

	public static void set_AllowWithoutAuth(int value) { }

	public static void set_ConnectionTimeout(int value) { }

	public static void set_DebugLevel(NetDebugOutput value) { }

	public static void set_DebugLevelAckRTT(int value) { }

	public static void set_DebugLevelMessage(int value) { }

	public static void set_DebugLevelP2PRendezvous(int value) { }

	public static void set_DebugLevelPacketDecode(int value) { }

	public static void set_DebugLevelPacketGaps(int value) { }

	public static void set_DebugLevelSDRRelayPings(int value) { }

	public static void set_FakeRecvPacketLag(float value) { }

	public static void set_FakeRecvPacketLoss(float value) { }

	public static void set_FakeSendPacketLag(float value) { }

	public static void set_FakeSendPacketLoss(float value) { }

	public static void set_NagleTime(int value) { }

	public static void set_SendBufferSize(int value) { }

	public static void set_SendRateMax(int value) { }

	public static void set_SendRateMin(int value) { }

	[CompilerGenerated]
	private static void set_Status(SteamNetworkingAvailability value) { }

	public static void set_Timeout(int value) { }

	public static void set_Unencrypted(int value) { }

	internal static bool SetConfigFloat(NetConfig type, float value) { }

	internal static bool SetConfigInt(NetConfig type, int value) { }

	internal static bool SetConfigString(NetConfig type, string value) { }

	[AsyncStateMachine(typeof(<WaitForPingDataAsync>d__15))]
	public static Task WaitForPingDataAsync(float maxAgeInSeconds = 300) { }

}

