namespace Steamworks;

public static class Dispatch
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Func<FieldInfo, Int32> <>9__20_0; //Field offset: 0x8
		public static Predicate<Callback> <>9__30_3; //Field offset: 0x10
		public static Func<KeyValuePair`2<UInt64, ResultCallback>, Boolean> <>9__30_0; //Field offset: 0x18
		public static Func<KeyValuePair`2<UInt64, ResultCallback>, UInt64> <>9__30_1; //Field offset: 0x20
		public static Func<KeyValuePair`2<UInt64, ResultCallback>, ResultCallback> <>9__30_2; //Field offset: 0x28
		public static Predicate<Callback> <>9__31_3; //Field offset: 0x30
		public static Func<KeyValuePair`2<UInt64, ResultCallback>, Boolean> <>9__31_0; //Field offset: 0x38
		public static Func<KeyValuePair`2<UInt64, ResultCallback>, UInt64> <>9__31_1; //Field offset: 0x40
		public static Func<KeyValuePair`2<UInt64, ResultCallback>, ResultCallback> <>9__31_2; //Field offset: 0x48

		private static <>c() { }

		public <>c() { }

		internal int <CallbackToString>b__20_0(FieldInfo x) { }

		internal bool <ShutdownClient>b__31_0(KeyValuePair<UInt64, ResultCallback> x) { }

		internal ulong <ShutdownClient>b__31_1(KeyValuePair<UInt64, ResultCallback> x) { }

		internal ResultCallback <ShutdownClient>b__31_2(KeyValuePair<UInt64, ResultCallback> x) { }

		internal bool <ShutdownClient>b__31_3(Callback x) { }

		internal bool <ShutdownServer>b__30_0(KeyValuePair<UInt64, ResultCallback> x) { }

		internal ulong <ShutdownServer>b__30_1(KeyValuePair<UInt64, ResultCallback> x) { }

		internal ResultCallback <ShutdownServer>b__30_2(KeyValuePair<UInt64, ResultCallback> x) { }

		internal bool <ShutdownServer>b__30_3(Callback x) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass29_0
	{
		public Action<T> p; //Field offset: 0x0

		public <>c__DisplayClass29_0`1() { }

		internal void <Install>b__0(IntPtr x) { }

	}

	[CompilerGenerated]
	private struct <LoopClientAsync>d__22 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncVoidMethodBuilder <>t__builder; //Field offset: 0x8
		private TaskAwaiter <>u__1; //Field offset: 0x28

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <LoopServerAsync>d__23 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncVoidMethodBuilder <>t__builder; //Field offset: 0x8
		private TaskAwaiter <>u__1; //Field offset: 0x28

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	private struct Callback
	{
		public Action<IntPtr> action; //Field offset: 0x0
		public bool server; //Field offset: 0x8

	}

	public struct CallbackMsg_t
	{
		public HSteamUser m_hSteamUser; //Field offset: 0x0
		public CallbackType Type; //Field offset: 0x4
		public IntPtr Data; //Field offset: 0x8
		public int DataSize; //Field offset: 0x10

	}

	private struct ResultCallback
	{
		public Action continuation; //Field offset: 0x0
		public bool server; //Field offset: 0x8

	}

	public static Action<CallbackType, String, Boolean> OnDebugCallback; //Field offset: 0x0
	public static Action<Exception> OnException; //Field offset: 0x8
	[CompilerGenerated]
	private static HSteamPipe <ClientPipe>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private static HSteamPipe <ServerPipe>k__BackingField; //Field offset: 0x14
	private static bool runningFrame; //Field offset: 0x18
	private static List<Action`1<IntPtr>> actionsToCall; //Field offset: 0x20
	private static Dictionary<UInt64, ResultCallback> ResultCallbacks; //Field offset: 0x28
	private static Dictionary<CallbackType, List`1<Callback>> Callbacks; //Field offset: 0x30

	internal static HSteamPipe ClientPipe
	{
		[CompilerGenerated]
		internal get { } //Length: 83
		[CompilerGenerated]
		internal set { } //Length: 88
	}

	internal static HSteamPipe ServerPipe
	{
		[CompilerGenerated]
		internal get { } //Length: 83
		[CompilerGenerated]
		internal set { } //Length: 88
	}

	private static Dispatch() { }

	internal static string CallbackToString(CallbackType type, IntPtr data, int expectedsize) { }

	internal static void Frame(HSteamPipe pipe) { }

	[CompilerGenerated]
	internal static HSteamPipe get_ClientPipe() { }

	[CompilerGenerated]
	internal static HSteamPipe get_ServerPipe() { }

	internal static void Init() { }

	internal static void Install(Action<T> p, bool server = false) { }

	[AsyncStateMachine(typeof(<LoopClientAsync>d__22))]
	internal static void LoopClientAsync() { }

	[AsyncStateMachine(typeof(<LoopServerAsync>d__23))]
	internal static void LoopServerAsync() { }

	internal static void OnCallComplete(SteamAPICall_t call, Action continuation, bool server) { }

	private static void ProcessCallback(CallbackMsg_t msg, bool isServer) { }

	private static void ProcessResult(CallbackMsg_t msg) { }

	[CompilerGenerated]
	internal static void set_ClientPipe(HSteamPipe value) { }

	[CompilerGenerated]
	internal static void set_ServerPipe(HSteamPipe value) { }

	internal static void ShutdownClient() { }

	internal static void ShutdownServer() { }

	internal static bool SteamAPI_ManualDispatch_FreeLastCallback(HSteamPipe pipe) { }

	internal static bool SteamAPI_ManualDispatch_GetNextCallback(HSteamPipe pipe, out CallbackMsg_t msg) { }

	internal static void SteamAPI_ManualDispatch_Init() { }

	internal static void SteamAPI_ManualDispatch_RunFrame(HSteamPipe pipe) { }

}

