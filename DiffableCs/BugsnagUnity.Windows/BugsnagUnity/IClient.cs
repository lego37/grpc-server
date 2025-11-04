namespace BugsnagUnity;

internal interface IClient : IMetadataEditor, IFeatureFlagStore
{

	public IBreadcrumbs Breadcrumbs
	{
		 get { } //Length: 0
	}

	public Configuration Configuration
	{
		 get { } //Length: 0
	}

	public LastRunInfo LastRunInfo
	{
		 get { } //Length: 0
	}

	public ISessionTracker SessionTracking
	{
		 get { } //Length: 0
	}

	public void AddOnError(Func<IEvent, Boolean> callback) { }

	public void AddOnSession(Func<ISession, Boolean> callback) { }

	public IBreadcrumbs get_Breadcrumbs() { }

	public Configuration get_Configuration() { }

	public LastRunInfo get_LastRunInfo() { }

	public ISessionTracker get_SessionTracking() { }

	public string GetContext() { }

	public User GetUser() { }

	public bool IsUsingFallback() { }

	public void MarkLaunchCompleted() { }

	public void Notify(Exception exception, Func<IEvent, Boolean> callback) { }

	public void Notify(Exception exception, Severity severity, Func<IEvent, Boolean> callback) { }

	public void Notify(Exception exception, string stacktrace, Func<IEvent, Boolean> callback) { }

	public void Notify(string name, string message, string stackTrace, Func<IEvent, Boolean> callback) { }

	public void RemoveOnError(Func<IEvent, Boolean> callback) { }

	public void RemoveOnSession(Func<ISession, Boolean> callback) { }

	public void Send(IPayload payload) { }

	public void SetApplicationState(bool inFocus) { }

	public void SetContext(string context) { }

	public void SetUser(string id, string email, string name) { }

}

