namespace BugsnagUnity.Payload;

public class Event : PayloadContainer, IEvent, IMetadataEditor, IUserEditor, IFeatureFlagStore
{
	private OrderedDictionary _featureFlags; //Field offset: 0x18
	private HandledState _handledState; //Field offset: 0x20
	[CompilerGenerated]
	private readonly HandledState <OriginalSeverity>k__BackingField; //Field offset: 0x28
	private String[] _androidProjectPackages; //Field offset: 0x30
	[CompilerGenerated]
	private readonly Metadata <_metadata>k__BackingField; //Field offset: 0x38
	internal int PayloadVersion; //Field offset: 0x40
	[CompilerGenerated]
	private string <ApiKey>k__BackingField; //Field offset: 0x48
	public Correlation Correlation; //Field offset: 0x50
	private List<Breadcrumb> _breadcrumbs; //Field offset: 0x58
	[CompilerGenerated]
	private readonly ReadOnlyCollection<IBreadcrumb> <Breadcrumbs>k__BackingField; //Field offset: 0x60
	[CompilerGenerated]
	private readonly Session <Session>k__BackingField; //Field offset: 0x68
	[CompilerGenerated]
	private readonly Nullable<LogType> <LogType>k__BackingField; //Field offset: 0x70
	[CompilerGenerated]
	private string <Context>k__BackingField; //Field offset: 0x78
	private AppWithState _appWithState; //Field offset: 0x80
	private DeviceWithState _deviceWithState; //Field offset: 0x88
	private List<Error> _errors; //Field offset: 0x90
	[CompilerGenerated]
	private readonly List<IError> <Errors>k__BackingField; //Field offset: 0x98
	[CompilerGenerated]
	private string <GroupingHash>k__BackingField; //Field offset: 0xA0
	private User _user; //Field offset: 0xA8

	private Metadata _metadata
	{
		[CompilerGenerated]
		private get { } //Length: 5
	}

	public override string ApiKey
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 82
	}

	public override IAppWithState App
	{
		 get { } //Length: 8
	}

	public override ReadOnlyCollection<IBreadcrumb> Breadcrumbs
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public override string Context
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 82
	}

	public override IDeviceWithState Device
	{
		 get { } //Length: 8
	}

	public override List<IError> Errors
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public override ReadOnlyCollection<FeatureFlag> FeatureFlags
	{
		 get { } //Length: 1049
	}

	public override string GroupingHash
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 82
	}

	private HandledState HandledState
	{
		private set { } //Length: 549
	}

	internal bool IsHandled
	{
		internal get { } //Length: 149
	}

	internal Nullable<LogType> LogType
	{
		[CompilerGenerated]
		internal get { } //Length: 5
	}

	internal HandledState OriginalSeverity
	{
		[CompilerGenerated]
		internal get { } //Length: 5
	}

	internal Session Session
	{
		[CompilerGenerated]
		internal get { } //Length: 5
	}

	public override Severity Severity
	{
		 get { } //Length: 26
		 set { } //Length: 264
	}

	public override List<IThread> Threads
	{
		 get { } //Length: 3
	}

	public override bool Unhandled
	{
		 get { } //Length: 129
		 set { } //Length: 172
	}

	internal Event(string context, Metadata metadata, AppWithState app, DeviceWithState device, User user, Error[] errors, HandledState handledState, List<Breadcrumb> breadcrumbs, Session session, string apiKey, OrderedDictionary featureFlags, Correlation correlation, Nullable<LogType> logType = null) { }

	internal Event(Dictionary<String, Object> serialisedPayload) { }

	internal void AddAndroidProjectPackagesToEvent(String[] packages) { }

	public override void AddFeatureFlag(string name, string variant = null) { }

	public override void AddFeatureFlags(FeatureFlag[] featureFlags) { }

	public override void AddMetadata(string section, string key, object value) { }

	public override void AddMetadata(string section, IDictionary<String, Object> metadata) { }

	public override void ClearFeatureFlag(string name) { }

	public override void ClearFeatureFlags() { }

	public override void ClearMetadata(string section) { }

	public override void ClearMetadata(string section, string key) { }

	[CompilerGenerated]
	private Metadata get__metadata() { }

	[CompilerGenerated]
	public override string get_ApiKey() { }

	public override IAppWithState get_App() { }

	[CompilerGenerated]
	public override ReadOnlyCollection<IBreadcrumb> get_Breadcrumbs() { }

	[CompilerGenerated]
	public override string get_Context() { }

	public override IDeviceWithState get_Device() { }

	[CompilerGenerated]
	public override List<IError> get_Errors() { }

	public override ReadOnlyCollection<FeatureFlag> get_FeatureFlags() { }

	[CompilerGenerated]
	public override string get_GroupingHash() { }

	internal bool get_IsHandled() { }

	[CompilerGenerated]
	internal Nullable<LogType> get_LogType() { }

	[CompilerGenerated]
	internal HandledState get_OriginalSeverity() { }

	[CompilerGenerated]
	internal Session get_Session() { }

	public override Severity get_Severity() { }

	public override List<IThread> get_Threads() { }

	public override bool get_Unhandled() { }

	internal Dictionary<String, Object> GetEventPayload() { }

	public override object GetMetadata(string section, string key) { }

	public override IDictionary<String, Object> GetMetadata(string section) { }

	public override IUser GetUser() { }

	internal bool IsAndroidJavaError() { }

	internal void RedactMetadata(Configuration config) { }

	[CompilerGenerated]
	public override void set_ApiKey(string value) { }

	[CompilerGenerated]
	public override void set_Context(string value) { }

	[CompilerGenerated]
	public override void set_GroupingHash(string value) { }

	private void set_HandledState(HandledState value) { }

	public override void set_Severity(Severity value) { }

	public override void set_Unhandled(bool value) { }

	public override void SetUser(string id, string email, string name) { }

}

