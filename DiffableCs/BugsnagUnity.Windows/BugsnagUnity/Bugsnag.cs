namespace BugsnagUnity;

public static class Bugsnag
{
	private const string INIT_WARNING = "Bugsnag is already running and this call to Start() will be ignored. If this was unexpected please check whether Bugsnag is set to start automatically via the settings dialog."; //Field offset: 0x0
	private static object _clientLock; //Field offset: 0x0
	[CompilerGenerated]
	private static Client <InternalClient>k__BackingField; //Field offset: 0x8

	public static List<Breadcrumb> Breadcrumbs
	{
		 get { } //Length: 146
	}

	private static IClient Client
	{
		private get { } //Length: 148
	}

	public static string Context
	{
		 get { } //Length: 116
		 set { } //Length: 125
	}

	private static Client InternalClient
	{
		[CompilerGenerated]
		private get { } //Length: 84
		[CompilerGenerated]
		private set { } //Length: 183
	}

	private static Bugsnag() { }

	public static void AddFeatureFlag(string name, string variant = null) { }

	public static void AddFeatureFlags(FeatureFlag[] featureFlags) { }

	public static void AddMetadata(string section, IDictionary<String, Object> metadata) { }

	public static void AddMetadata(string section, string key, object value) { }

	public static void AddOnError(Func<IEvent, Boolean> bugsnagCallback) { }

	public static void AddOnSession(Func<ISession, Boolean> callback) { }

	public static void ClearFeatureFlag(string name) { }

	public static void ClearFeatureFlags() { }

	public static void ClearMetadata(string section, string key) { }

	public static void ClearMetadata(string section) { }

	public static List<Breadcrumb> get_Breadcrumbs() { }

	private static IClient get_Client() { }

	public static string get_Context() { }

	[CompilerGenerated]
	private static Client get_InternalClient() { }

	public static LastRunInfo GetLastRunInfo() { }

	public static object GetMetadata(string section, string key) { }

	public static IDictionary<String, Object> GetMetadata(string section) { }

	public static User GetUser() { }

	public static bool IsStarted() { }

	public static void LeaveBreadcrumb(UnityWebRequest request, Nullable<TimeSpan> duration) { }

	public static void LeaveBreadcrumb(string message, Dictionary<String, Object> metadata = null, BreadcrumbType type = 7) { }

	public static void MarkLaunchCompleted() { }

	public static void Notify(Exception exception, Severity severity, Func<IEvent, Boolean> callback = null) { }

	public static void Notify(Exception exception, Func<IEvent, Boolean> callback = null) { }

	public static void Notify(Exception exception, string stacktrace, Func<IEvent, Boolean> callback = null) { }

	public static void Notify(string name, string message, string stackTrace, Func<IEvent, Boolean> callback = null) { }

	public static void PauseSession() { }

	public static void RemoveOnError(Func<IEvent, Boolean> bugsnagCallback) { }

	public static void RemoveOnSession(Func<ISession, Boolean> callback) { }

	public static bool ResumeSession() { }

	public static void set_Context(string value) { }

	[CompilerGenerated]
	private static void set_InternalClient(Client value) { }

	public static void SetApplicationState(bool inFocus) { }

	public static void SetUser(string id, string email, string name) { }

	public static void Start(Configuration configuration) { }

	public static void Start(string apiKey) { }

	public static void StartSession() { }

}

