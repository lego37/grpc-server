namespace BugsnagUnity;

public interface IEvent : IMetadataEditor, IUserEditor, IFeatureFlagStore
{

	public string ApiKey
	{
		 get { } //Length: 0
		 set { } //Length: 0
	}

	public IAppWithState App
	{
		 get { } //Length: 0
	}

	public ReadOnlyCollection<IBreadcrumb> Breadcrumbs
	{
		 get { } //Length: 0
	}

	public string Context
	{
		 get { } //Length: 0
		 set { } //Length: 0
	}

	public IDeviceWithState Device
	{
		 get { } //Length: 0
	}

	public List<IError> Errors
	{
		 get { } //Length: 0
	}

	public ReadOnlyCollection<FeatureFlag> FeatureFlags
	{
		 get { } //Length: 0
	}

	public string GroupingHash
	{
		 get { } //Length: 0
		 set { } //Length: 0
	}

	public Severity Severity
	{
		 get { } //Length: 0
		 set { } //Length: 0
	}

	public List<IThread> Threads
	{
		 get { } //Length: 0
	}

	public bool Unhandled
	{
		 get { } //Length: 0
		 set { } //Length: 0
	}

	public string get_ApiKey() { }

	public IAppWithState get_App() { }

	public ReadOnlyCollection<IBreadcrumb> get_Breadcrumbs() { }

	public string get_Context() { }

	public IDeviceWithState get_Device() { }

	public List<IError> get_Errors() { }

	public ReadOnlyCollection<FeatureFlag> get_FeatureFlags() { }

	public string get_GroupingHash() { }

	public Severity get_Severity() { }

	public List<IThread> get_Threads() { }

	public bool get_Unhandled() { }

	public void set_ApiKey(string value) { }

	public void set_Context(string value) { }

	public void set_GroupingHash(string value) { }

	public void set_Severity(Severity value) { }

	public void set_Unhandled(bool value) { }

}

