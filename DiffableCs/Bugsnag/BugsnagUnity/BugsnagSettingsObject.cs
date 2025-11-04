namespace BugsnagUnity;

public class BugsnagSettingsObject : ScriptableObject
{
	internal class EditorBreadcrumbTypes
	{
		public bool Error; //Field offset: 0x10
		public bool Log; //Field offset: 0x11
		public bool Navigation; //Field offset: 0x12
		public bool Process; //Field offset: 0x13
		public bool Request; //Field offset: 0x14
		public bool State; //Field offset: 0x15
		public bool User; //Field offset: 0x16

		public EditorBreadcrumbTypes() { }

	}

	internal enum EditorLogLevel
	{
		Exception = 0,
		Error = 1,
		Assert = 2,
		Warning = 3,
		Log = 4,
	}

	public bool StartAutomaticallyAtLaunch; //Field offset: 0x18
	public bool AutoDetectErrors; //Field offset: 0x19
	public bool AutoTrackSessions; //Field offset: 0x1A
	public string ApiKey; //Field offset: 0x20
	public string AppType; //Field offset: 0x28
	public ulong AppHangThresholdMillis; //Field offset: 0x30
	public string AppVersion; //Field offset: 0x38
	public string BundleVersion; //Field offset: 0x40
	public EditorLogLevel BreadcrumbLogLevel; //Field offset: 0x48
	public string Context; //Field offset: 0x50
	public String[] DiscardClasses; //Field offset: 0x58
	public String[] EnabledReleaseStages; //Field offset: 0x60
	public EnabledErrorTypes EnabledErrorTypes; //Field offset: 0x68
	public EditorBreadcrumbTypes EnabledBreadcrumbTypes; //Field offset: 0x70
	public long LaunchDurationMillis; //Field offset: 0x78
	public int MaximumBreadcrumbs; //Field offset: 0x80
	public int MaxPersistedEvents; //Field offset: 0x84
	public int MaxPersistedSessions; //Field offset: 0x88
	public int MaxReportedThreads; //Field offset: 0x8C
	public int MaxStringValueLength; //Field offset: 0x90
	public string NotifyEndpoint; //Field offset: 0x98
	public EditorLogLevel NotifyLogLevel; //Field offset: 0xA0
	public bool PersistUser; //Field offset: 0xA4
	public string SessionEndpoint; //Field offset: 0xA8
	public ThreadSendPolicy SendThreads; //Field offset: 0xB0
	public String[] RedactedKeys; //Field offset: 0xB8
	public string ReleaseStage; //Field offset: 0xC0
	public bool ReportExceptionLogsAsHandled; //Field offset: 0xC8
	public bool SendLaunchCrashesSynchronously; //Field offset: 0xC9
	public double SecondsPerUniqueLog; //Field offset: 0xD0
	public List<TelemetryType> Telemetry; //Field offset: 0xD8
	public int VersionCode; //Field offset: 0xE0
	public bool GenerateAnonymousId; //Field offset: 0xE4
	public SwitchCacheType SwitchCacheType; //Field offset: 0xE8
	public string SwitchCacheMountName; //Field offset: 0xF0
	public int SwitchCacheIndex; //Field offset: 0xF8
	public int SwitchCacheMaxSize; //Field offset: 0xFC

	public BugsnagSettingsObject() { }

	public Configuration GetConfig() { }

	private BreadcrumbType[] GetEnabledBreadcrumbTypes() { }

	private LogType GetLogTypeFromLogLevel(EditorLogLevel editorLogLevel) { }

	public static Configuration LoadConfiguration() { }

}

