namespace BugsnagUnity;

internal class NativeClient : INativeClient, IFeatureFlagStore
{
	private class MEMORYSTATUSEX
	{
		public uint dwLength; //Field offset: 0x10
		public uint dwMemoryLoad; //Field offset: 0x14
		public ulong ullTotalPhys; //Field offset: 0x18
		public ulong ullAvailPhys; //Field offset: 0x20
		public ulong ullTotalPageFile; //Field offset: 0x28
		public ulong ullAvailPageFile; //Field offset: 0x30
		public ulong ullTotalVirtual; //Field offset: 0x38
		public ulong ullAvailVirtual; //Field offset: 0x40
		public ulong ullAvailExtendedVirtual; //Field offset: 0x48

		public MEMORYSTATUSEX() { }

	}

	[CompilerGenerated]
	private readonly Configuration <Configuration>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private readonly IBreadcrumbs <Breadcrumbs>k__BackingField; //Field offset: 0x18
	private bool _launchMarkedAsCompleted; //Field offset: 0x20
	private bool _hasReceivedLowMemoryWarning; //Field offset: 0x21
	private Metadata _fallbackMetadata; //Field offset: 0x28

	public override IBreadcrumbs Breadcrumbs
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public override Configuration Configuration
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public NativeClient(Configuration configuration) { }

	[CompilerGenerated]
	private void <.ctor>b__9_0() { }

	public override void AddFeatureFlag(string name, string variant = null) { }

	public override void AddFeatureFlags(FeatureFlag[] featureFlags) { }

	private void AddIsLaunching(AppWithState app) { }

	public override void AddNativeMetadata(string section, IDictionary<String, Object> data) { }

	public override void ClearFeatureFlag(string name) { }

	public override void ClearFeatureFlags() { }

	public override void ClearNativeMetadata(string section, string key) { }

	public override void ClearNativeMetadata(string section) { }

	[CompilerGenerated]
	public override IBreadcrumbs get_Breadcrumbs() { }

	[CompilerGenerated]
	public override Configuration get_Configuration() { }

	public override Session GetCurrentSession() { }

	private static bool GetDiskFreeSpaceEx(string lpDirectoryName, out ulong lpFreeBytesAvailable, out ulong lpTotalNumberOfBytes, out ulong lpTotalNumberOfFreeBytes) { }

	public override LastRunInfo GetLastRunInfo() { }

	public override IDictionary<String, Object> GetNativeMetadata() { }

	private static bool GlobalMemoryStatusEx(out MEMORYSTATUSEX lpBuffer) { }

	public override void MarkLaunchCompleted() { }

	public override void PauseSession() { }

	public override void PopulateApp(App app) { }

	public override void PopulateAppWithState(AppWithState app) { }

	public override void PopulateDevice(Device device) { }

	public override void PopulateDeviceWithState(DeviceWithState device) { }

	public void PopulateMetadata(Metadata metadata) { }

	public override void PopulateUser(User user) { }

	public override void RegisterForOnSessionCallbacks() { }

	public override bool ResumeSession() { }

	public void SetAutoDetectAnrs(bool autoDetectAnrs) { }

	public void SetAutoDetectErrors(bool autoDetectErrors) { }

	public override void SetContext(string context) { }

	public void SetMetadata(string section, Dictionary<String, Object> metadata) { }

	public void SetSession(Session session) { }

	public override void SetUser(User user) { }

	public override bool ShouldAttemptDelivery() { }

	public override void StartSession() { }

	public override void UpdateSession(Session session) { }

}

