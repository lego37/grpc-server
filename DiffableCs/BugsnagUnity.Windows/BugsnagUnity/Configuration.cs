namespace BugsnagUnity;

public class Configuration : IMetadataEditor, IFeatureFlagStore
{
	public SwitchCacheType SwitchCacheType; //Field offset: 0x10
	public string SwitchCacheMountName; //Field offset: 0x18
	public int SwitchCacheIndex; //Field offset: 0x20
	public int SwitchCacheMaxSize; //Field offset: 0x24
	public string AppType; //Field offset: 0x28
	public string BundleVersion; //Field offset: 0x30
	public int VersionCode; //Field offset: 0x38
	public long LaunchDurationMillis; //Field offset: 0x40
	public ThreadSendPolicy SendThreads; //Field offset: 0x48
	public bool SendLaunchCrashesSynchronously; //Field offset: 0x4C
	public bool GenerateAnonymousId; //Field offset: 0x4D
	public bool PersistUser; //Field offset: 0x4E
	public string HostName; //Field offset: 0x50
	private User _user; //Field offset: 0x58
	internal Metadata Metadata; //Field offset: 0x60
	internal OrderedDictionary FeatureFlags; //Field offset: 0x68
	public List<Regex> RedactedKeys; //Field offset: 0x70
	public List<Regex> DiscardClasses; //Field offset: 0x78
	public string PersistenceDirectory; //Field offset: 0x80
	public bool ReportExceptionLogsAsHandled; //Field offset: 0x88
	public TimeSpan MaximumLogsTimePeriod; //Field offset: 0x90
	public Dictionary<LogType, Int32> MaximumTypePerTimePeriod; //Field offset: 0x98
	public TimeSpan SecondsPerUniqueLog; //Field offset: 0xA0
	public LogType BreadcrumbLogLevel; //Field offset: 0xA8
	[CompilerGenerated]
	private BreadcrumbType[] <EnabledBreadcrumbTypes>k__BackingField; //Field offset: 0xB0
	[CompilerGenerated]
	private string <ApiKey>k__BackingField; //Field offset: 0xB8
	private int _maximumBreadcrumbs; //Field offset: 0xC0
	public int MaxReportedThreads; //Field offset: 0xC4
	public string ReleaseStage; //Field offset: 0xC8
	public String[] EnabledReleaseStages; //Field offset: 0xD0
	public String[] ProjectPackages; //Field offset: 0xD8
	public string AppVersion; //Field offset: 0xE0
	public EndpointConfiguration Endpoints; //Field offset: 0xE8
	[CompilerGenerated]
	private readonly string <PayloadVersion>k__BackingField; //Field offset: 0xF0
	[CompilerGenerated]
	private readonly string <SessionPayloadVersion>k__BackingField; //Field offset: 0xF8
	public string Context; //Field offset: 0x100
	public LogType NotifyLogLevel; //Field offset: 0x108
	public bool AutoDetectErrors; //Field offset: 0x10C
	public bool AutoTrackSessions; //Field offset: 0x10D
	[CompilerGenerated]
	private readonly LogTypeSeverityMapping <LogTypeSeverityMapping>k__BackingField; //Field offset: 0x110
	public string ScriptingBackend; //Field offset: 0x118
	public string DotnetScriptingRuntime; //Field offset: 0x120
	public string DotnetApiCompatibility; //Field offset: 0x128
	public EnabledErrorTypes EnabledErrorTypes; //Field offset: 0x130
	private ulong _appHangThresholdMillis; //Field offset: 0x138
	public int MaxPersistedEvents; //Field offset: 0x140
	public int MaxPersistedSessions; //Field offset: 0x144
	public int MaxStringValueLength; //Field offset: 0x148
	private readonly object _onErrorLock; //Field offset: 0x150
	private List<Func`2<IEvent, Boolean>> _onErrorCallbacks; //Field offset: 0x158
	private readonly object _onSendErrorLock; //Field offset: 0x160
	private List<Func`2<IEvent, Boolean>> _onSendErrorCallbacks; //Field offset: 0x168
	private readonly object _onSessionLock; //Field offset: 0x170
	private List<Func`2<ISession, Boolean>> _onSessionCallbacks; //Field offset: 0x178
	public List<TelemetryType> Telemetry; //Field offset: 0x180

	public string ApiKey
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 82
	}

	public ulong AppHangThresholdMillis
	{
		 get { } //Length: 8
		 set { } //Length: 179
	}

	public BreadcrumbType[] EnabledBreadcrumbTypes
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 82
	}

	public LogTypeSeverityMapping LogTypeSeverityMapping
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public int MaximumBreadcrumbs
	{
		 get { } //Length: 7
		 set { } //Length: 175
	}

	internal string PayloadVersion
	{
		[CompilerGenerated]
		internal get { } //Length: 8
	}

	internal string SessionPayloadVersion
	{
		[CompilerGenerated]
		internal get { } //Length: 8
	}

	public Configuration(string apiKey) { }

	public override void AddFeatureFlag(string name, string variant = null) { }

	public override void AddFeatureFlags(FeatureFlag[] featureFlags) { }

	public override void AddMetadata(string section, IDictionary<String, Object> metadata) { }

	public override void AddMetadata(string section, string key, object value) { }

	public void AddOnError(Func<IEvent, Boolean> callback) { }

	public void AddOnSendError(Func<IEvent, Boolean> callback) { }

	public void AddOnSession(Func<ISession, Boolean> callback) { }

	public override void ClearFeatureFlag(string name) { }

	public override void ClearFeatureFlags() { }

	public override void ClearMetadata(string section, string key) { }

	public override void ClearMetadata(string section) { }

	internal Configuration Clone() { }

	internal bool ErrorClassIsDiscarded(string className) { }

	[CompilerGenerated]
	public string get_ApiKey() { }

	public ulong get_AppHangThresholdMillis() { }

	[CompilerGenerated]
	public BreadcrumbType[] get_EnabledBreadcrumbTypes() { }

	[CompilerGenerated]
	public LogTypeSeverityMapping get_LogTypeSeverityMapping() { }

	public int get_MaximumBreadcrumbs() { }

	[CompilerGenerated]
	internal string get_PayloadVersion() { }

	[CompilerGenerated]
	internal string get_SessionPayloadVersion() { }

	public static AssemblyName GetAssemblyName() { }

	public override object GetMetadata(string section, string key) { }

	public override IDictionary<String, Object> GetMetadata(string section) { }

	internal List<Func`2<IEvent, Boolean>> GetOnErrorCallbacks() { }

	internal List<Func`2<IEvent, Boolean>> GetOnSendErrorCallbacks() { }

	internal List<Func`2<ISession, Boolean>> GetOnSessionCallbacks() { }

	public User GetUser() { }

	public bool IsBreadcrumbTypeEnabled(BreadcrumbType breadcrumbType) { }

	private bool IsRunningInEditor() { }

	public bool KeyIsRedacted(string key) { }

	public void RemoveOnError(Func<IEvent, Boolean> callback) { }

	public void RemoveOnSendError(Func<IEvent, Boolean> callback) { }

	public void RemoveOnSession(Func<ISession, Boolean> callback) { }

	[CompilerGenerated]
	public void set_ApiKey(string value) { }

	public void set_AppHangThresholdMillis(ulong value) { }

	[CompilerGenerated]
	public void set_EnabledBreadcrumbTypes(BreadcrumbType[] value) { }

	public void set_MaximumBreadcrumbs(int value) { }

	public void SetUser(string id, string email, string name) { }

	public bool ShouldLeaveLogBreadcrumb(LogType logType) { }

}

