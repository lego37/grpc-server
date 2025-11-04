namespace Steamworks;

public class SteamUGC : SteamSharedClass<SteamUGC>
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Action<DownloadItemResult_t> <>9__3_0; //Field offset: 0x8
		public static Action<RemoteStoragePublishedFileSubscribed_t> <>9__3_1; //Field offset: 0x10
		public static Action<RemoteStoragePublishedFileUnsubscribed_t> <>9__3_2; //Field offset: 0x18
		public static Action<ItemInstalled_t> <>9__3_3; //Field offset: 0x20

		private static <>c() { }

		public <>c() { }

		internal void <InstallEvents>b__3_0(DownloadItemResult_t x) { }

		internal void <InstallEvents>b__3_1(RemoteStoragePublishedFileSubscribed_t x) { }

		internal void <InstallEvents>b__3_2(RemoteStoragePublishedFileUnsubscribed_t x) { }

		internal void <InstallEvents>b__3_3(ItemInstalled_t x) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass18_0
	{
		public bool downloadStarted; //Field offset: 0x10

		public <>c__DisplayClass18_0() { }

		internal void <DownloadAsync>b__0(Result r) { }

	}

	[CompilerGenerated]
	private struct <DeleteFileAsync>d__16 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncTaskMethodBuilder<Boolean> <>t__builder; //Field offset: 0x8
		public PublishedFileId fileId; //Field offset: 0x20
		private CallResult<DeleteItemResult_t> <>u__1; //Field offset: 0x28

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <DownloadAsync>d__18 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncTaskMethodBuilder<Boolean> <>t__builder; //Field offset: 0x8
		public PublishedFileId fileId; //Field offset: 0x20
		public CancellationToken ct; //Field offset: 0x28
		public Action<Single> progress; //Field offset: 0x30
		public int milisecondsUpdateDelay; //Field offset: 0x38
		private <>c__DisplayClass18_0 <>8__1; //Field offset: 0x40
		private Item <item>5__2; //Field offset: 0x48
		private Action<Result> <onDownloadStarted>5__3; //Field offset: 0x180
		private TaskAwaiter <>u__1; //Field offset: 0x188

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <GetWorkshopEulaStatus>d__26 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncTaskMethodBuilder<Nullable`1<Boolean>> <>t__builder; //Field offset: 0x8
		private CallResult<WorkshopEULAStatus_t> <>u__1; //Field offset: 0x20

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <QueryFileAsync>d__19 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncTaskMethodBuilder<Nullable`1<Item>> <>t__builder; //Field offset: 0x8
		public PublishedFileId fileId; //Field offset: 0x20
		private TaskAwaiter<Nullable`1<ResultPage>> <>u__1; //Field offset: 0x28

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <StartPlaytimeTracking>d__20 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncTaskMethodBuilder<Boolean> <>t__builder; //Field offset: 0x8
		public PublishedFileId fileId; //Field offset: 0x20
		private CallResult<StartPlaytimeTrackingResult_t> <>u__1; //Field offset: 0x28

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <StopPlaytimeTracking>d__21 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncTaskMethodBuilder<Boolean> <>t__builder; //Field offset: 0x8
		public PublishedFileId fileId; //Field offset: 0x20
		private CallResult<StopPlaytimeTrackingResult_t> <>u__1; //Field offset: 0x28

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <StopPlaytimeTrackingForAllItems>d__22 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncTaskMethodBuilder<Boolean> <>t__builder; //Field offset: 0x8
		private CallResult<StopPlaytimeTrackingResult_t> <>u__1; //Field offset: 0x20

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private static Action<Result> OnDownloadItemResult; //Field offset: 0x0
	[CompilerGenerated]
	private static Action<AppId, PublishedFileId> OnItemSubscribed; //Field offset: 0x8
	[CompilerGenerated]
	private static Action<AppId, PublishedFileId> OnItemUnsubscribed; //Field offset: 0x10
	[CompilerGenerated]
	private static Action<AppId, PublishedFileId> OnItemInstalled; //Field offset: 0x18

	public static event Action<Result> OnDownloadItemResult
	{
		[CompilerGenerated]
		 add { } //Length: 391
		[CompilerGenerated]
		 remove { } //Length: 391
	}

	public static event Action<AppId, PublishedFileId> OnItemInstalled
	{
		[CompilerGenerated]
		 add { } //Length: 395
		[CompilerGenerated]
		 remove { } //Length: 395
	}

	public static event Action<AppId, PublishedFileId> OnItemSubscribed
	{
		[CompilerGenerated]
		 add { } //Length: 395
		[CompilerGenerated]
		 remove { } //Length: 395
	}

	public static event Action<AppId, PublishedFileId> OnItemUnsubscribed
	{
		[CompilerGenerated]
		 add { } //Length: 395
		[CompilerGenerated]
		 remove { } //Length: 395
	}

	internal static ISteamUGC Internal
	{
		internal get { } //Length: 149
	}

	public SteamUGC() { }

	[CompilerGenerated]
	public static void add_OnDownloadItemResult(Action<Result> value) { }

	[CompilerGenerated]
	public static void add_OnItemInstalled(Action<AppId, PublishedFileId> value) { }

	[CompilerGenerated]
	public static void add_OnItemSubscribed(Action<AppId, PublishedFileId> value) { }

	[CompilerGenerated]
	public static void add_OnItemUnsubscribed(Action<AppId, PublishedFileId> value) { }

	[AsyncStateMachine(typeof(<DeleteFileAsync>d__16))]
	public static Task<Boolean> DeleteFileAsync(PublishedFileId fileId) { }

	public static bool Download(PublishedFileId fileId, bool highPriority = false) { }

	[AsyncStateMachine(typeof(<DownloadAsync>d__18))]
	public static Task<Boolean> DownloadAsync(PublishedFileId fileId, Action<Single> progress = null, int milisecondsUpdateDelay = 60, CancellationToken ct = null) { }

	internal static ISteamUGC get_Internal() { }

	[AsyncStateMachine(typeof(<GetWorkshopEulaStatus>d__26))]
	public static Task<Nullable`1<Boolean>> GetWorkshopEulaStatus() { }

	internal virtual bool InitializeInterface(bool server) { }

	internal static void InstallEvents(bool server) { }

	[AsyncStateMachine(typeof(<QueryFileAsync>d__19))]
	public static Task<Nullable`1<Item>> QueryFileAsync(PublishedFileId fileId) { }

	[CompilerGenerated]
	public static void remove_OnDownloadItemResult(Action<Result> value) { }

	[CompilerGenerated]
	public static void remove_OnItemInstalled(Action<AppId, PublishedFileId> value) { }

	[CompilerGenerated]
	public static void remove_OnItemSubscribed(Action<AppId, PublishedFileId> value) { }

	[CompilerGenerated]
	public static void remove_OnItemUnsubscribed(Action<AppId, PublishedFileId> value) { }

	public static void ResumeDownloads() { }

	public static bool ShowWorkshopEula() { }

	[AsyncStateMachine(typeof(<StartPlaytimeTracking>d__20))]
	public static Task<Boolean> StartPlaytimeTracking(PublishedFileId fileId) { }

	[AsyncStateMachine(typeof(<StopPlaytimeTracking>d__21))]
	public static Task<Boolean> StopPlaytimeTracking(PublishedFileId fileId) { }

	[AsyncStateMachine(typeof(<StopPlaytimeTrackingForAllItems>d__22))]
	public static Task<Boolean> StopPlaytimeTrackingForAllItems() { }

	public static void SuspendDownloads() { }

}

