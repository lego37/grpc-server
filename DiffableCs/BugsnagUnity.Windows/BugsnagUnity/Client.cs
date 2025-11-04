namespace BugsnagUnity;

internal class Client : IClient, IMetadataEditor, IFeatureFlagStore
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass56_0
	{
		public Client <>4__this; //Field offset: 0x10
		public Error[] exceptions; //Field offset: 0x18
		public HandledState handledState; //Field offset: 0x20
		public Func<IEvent, Boolean> callback; //Field offset: 0x28
		public Nullable<LogType> logType; //Field offset: 0x30
		public Correlation correlation; //Field offset: 0x38

		public <>c__DisplayClass56_0() { }

		internal void <Notify>b__0() { }

	}

	private class BugsnagLogHandler : ILogHandler
	{
		private ILogHandler _oldLogHandler; //Field offset: 0x10
		private Client _client; //Field offset: 0x18

		private Configuration _config
		{
			private get { } //Length: 29
		}

		public BugsnagLogHandler(ILogHandler oldLogHandler, Client client) { }

		private Configuration get__config() { }

		public override void LogException(Exception exception, object context) { }

		public override void LogFormat(LogType logType, object context, string format, Object[] args) { }

	}

	private static double AutoCaptureSessionThresholdSeconds; //Field offset: 0x0
	private static object autoSessionLock; //Field offset: 0x8
	[CompilerGenerated]
	private readonly ISessionTracker <SessionTracking>k__BackingField; //Field offset: 0x10
	private User _cachedUser; //Field offset: 0x18
	private Metadata _storedMetadata; //Field offset: 0x20
	private UniqueLogThrottle _uniqueCounter; //Field offset: 0x28
	private MaximumLogTypeCounter _logTypeCounter; //Field offset: 0x30
	internal CacheManager CacheManager; //Field offset: 0x38
	internal PayloadManager PayloadManager; //Field offset: 0x40
	private Delivery _delivery; //Field offset: 0x48
	[CompilerGenerated]
	private readonly object <CallbackLock>k__BackingField; //Field offset: 0x50
	[CompilerGenerated]
	private readonly INativeClient <NativeClient>k__BackingField; //Field offset: 0x58
	private Stopwatch _foregroundStopwatch; //Field offset: 0x60
	private Stopwatch _backgroundStopwatch; //Field offset: 0x68
	private Thread MainThread; //Field offset: 0x70
	private OrderedDictionary _featureFlags; //Field offset: 0x78
	private bool _isUnity2019OrHigher; //Field offset: 0x80
	private readonly Dictionary<BugsnagUnityWebRequest, DateTimeOffset> _requestStartTimes; //Field offset: 0x88

	public override IBreadcrumbs Breadcrumbs
	{
		 get { } //Length: 78
	}

	private object CallbackLock
	{
		[CompilerGenerated]
		private get { } //Length: 5
	}

	public override Configuration Configuration
	{
		 get { } //Length: 197
	}

	private bool InForeground
	{
		private get { } //Length: 27
	}

	public override LastRunInfo LastRunInfo
	{
		 get { } //Length: 78
	}

	internal INativeClient NativeClient
	{
		[CompilerGenerated]
		internal get { } //Length: 5
	}

	public override ISessionTracker SessionTracking
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	private static Client() { }

	public Client(INativeClient nativeClient) { }

	[CompilerGenerated]
	private void <InitUserObject>b__43_0() { }

	[CompilerGenerated]
	private void <ListenForSceneLoad>b__47_0(Scene scene, LoadSceneMode loadSceneMode) { }

	private void AddBugsnagLoadedBreadcrumb() { }

	public override void AddFeatureFlag(string name, string variant = null) { }

	public override void AddFeatureFlags(FeatureFlag[] featureFlags) { }

	public override void AddMetadata(string section, IDictionary<String, Object> metadata) { }

	public override void AddMetadata(string section, string key, object value) { }

	public override void AddOnError(Func<IEvent, Boolean> bugsnagCallback) { }

	public override void AddOnSession(Func<ISession, Boolean> callback) { }

	private void CheckForMisconfiguredEndpointsWarning() { }

	public override void ClearFeatureFlag(string name) { }

	public override void ClearFeatureFlags() { }

	public override void ClearMetadata(string section, string key) { }

	public override void ClearMetadata(string section) { }

	private bool EventContainsDiscardedClass(Error[] exceptions) { }

	private Dictionary<String, String> ExtractUrlParams(Uri uri) { }

	public override IBreadcrumbs get_Breadcrumbs() { }

	[CompilerGenerated]
	private object get_CallbackLock() { }

	public override Configuration get_Configuration() { }

	private bool get_InForeground() { }

	public override LastRunInfo get_LastRunInfo() { }

	[CompilerGenerated]
	internal INativeClient get_NativeClient() { }

	[CompilerGenerated]
	public override ISessionTracker get_SessionTracking() { }

	public override string GetContext() { }

	public override object GetMetadata(string section, string key) { }

	public override IDictionary<String, Object> GetMetadata(string section) { }

	public override User GetUser() { }

	private void InitCounters() { }

	private void InitFeatureFlags() { }

	private void InitLogHandlers() { }

	private void InitMainthreadDispatcher() { }

	private void InitMetadata() { }

	private void InitStopwatches() { }

	private void InitTimingTracker() { }

	private void InitUserObject() { }

	private bool IsUnity2019OrHigher() { }

	public override bool IsUsingFallback() { }

	public void LeaveNetworkBreadcrumb(UnityWebRequest request, Nullable<TimeSpan> duration) { }

	private void ListenForSceneLoad() { }

	public override void MarkLaunchCompleted() { }

	private void MultiThreadedNotify(string condition, string stackTrace, LogType logType) { }

	public override void Notify(string name, string message, string stackTrace, Func<IEvent, Boolean> callback) { }

	public override void Notify(Exception exception, string stacktrace, Func<IEvent, Boolean> callback) { }

	private void Notify(Error[] exceptions, HandledState handledState, Func<IEvent, Boolean> callback, Nullable<LogType> logType) { }

	private void Notify(Exception exception, HandledState handledState, Func<IEvent, Boolean> callback) { }

	public override void Notify(Exception exception, Severity severity, Func<IEvent, Boolean> callback) { }

	public override void Notify(Exception exception, Func<IEvent, Boolean> callback) { }

	private void NotifyFromUnityLog(string condition, string stackTrace, LogType logType) { }

	private void NotifyOnMainThread(Error[] exceptions, HandledState handledState, Func<IEvent, Boolean> callback, Nullable<LogType> logType, Correlation correlation) { }

	private void OnWebRequestAbort(BugsnagUnityWebRequest request) { }

	private void OnWebRequestComplete(BugsnagUnityWebRequest request) { }

	private void OnWebRequestSend(BugsnagUnityWebRequest request) { }

	public override void RemoveOnError(Func<IEvent, Boolean> bugsnagCallback) { }

	public override void RemoveOnSession(Func<ISession, Boolean> callback) { }

	public override void Send(IPayload payload) { }

	public override void SetApplicationState(bool inFocus) { }

	public override void SetContext(string context) { }

	private void SetupAdvancedExceptionInterceptor() { }

	private void SetupNetworkListeners() { }

	public override void SetUser(string id, string email, string name) { }

	private bool ShouldAddProjectPackagesToEvent(Event theEvent) { }

	private bool ShouldSendRequests() { }

	private void StartInitialSession() { }

}

