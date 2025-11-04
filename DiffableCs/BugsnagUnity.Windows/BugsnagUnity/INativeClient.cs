namespace BugsnagUnity;

internal interface INativeClient : IFeatureFlagStore
{

	public IBreadcrumbs Breadcrumbs
	{
		 get { } //Length: 0
	}

	public Configuration Configuration
	{
		 get { } //Length: 0
	}

	public void AddNativeMetadata(string section, IDictionary<String, Object> data) { }

	public void ClearNativeMetadata(string section, string key) { }

	public void ClearNativeMetadata(string section) { }

	public IBreadcrumbs get_Breadcrumbs() { }

	public Configuration get_Configuration() { }

	public Session GetCurrentSession() { }

	public LastRunInfo GetLastRunInfo() { }

	public IDictionary<String, Object> GetNativeMetadata() { }

	public void MarkLaunchCompleted() { }

	public void PauseSession() { }

	public void PopulateApp(App app) { }

	public void PopulateAppWithState(AppWithState app) { }

	public void PopulateDevice(Device device) { }

	public void PopulateDeviceWithState(DeviceWithState device) { }

	public void PopulateUser(User user) { }

	public void RegisterForOnSessionCallbacks() { }

	public bool ResumeSession() { }

	public void SetContext(string context) { }

	public void SetUser(User user) { }

	public bool ShouldAttemptDelivery() { }

	public void StartSession() { }

	public void UpdateSession(Session session) { }

}

